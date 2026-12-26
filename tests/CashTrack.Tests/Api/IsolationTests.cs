using System.Net;
using System.Text.Json;
using CashTrack.Api.Contracts.Budgets;
using CashTrack.Api.Contracts.Cards;
using CashTrack.Api.Contracts.Expenses;
using CashTrack.Core.Entities;
using CashTrack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CashTrack.Tests.Api;

[Collection(ApiCollection.Name)]
public class IsolationTests
{
    private readonly ApiFactory _factory;

    public IsolationTests(ApiFactory factory) => _factory = factory;

    private static void AssertNotFound(HttpResponseMessage response) =>
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

    private static object CashExpense() =>
        new { amount = 12.50, paymentMethod = "Cash", category = "Groceries", spentOn = TestHelpers.Day() };

    private static object CreditExpense(Guid cardId) =>
        new { amount = 10, paymentMethod = "Credit", category = "Gas", spentOn = TestHelpers.Day(), cardId };

    [Fact]
    public async Task Users_cannot_see_or_change_each_others_cards()
    {
        var a = await _factory.CreateUserAsync();
        var b = await _factory.CreateUserAsync();
        var card = await a.Client.CreateCardAsync("A private card");

        AssertNotFound(await b.Client.GetAsync($"/api/cards/{card.Id}"));
        AssertNotFound(await b.Client.PutAsJsonAsync($"/api/cards/{card.Id}", new { nickname = "Hacked" }));
        AssertNotFound(await b.Client.PostAsync($"/api/cards/{card.Id}/archive", null));
        AssertNotFound(await b.Client.PutAsJsonAsync($"/api/cards/{card.Id}/rules/Gas", new { ratePercent = 99 }));
        AssertNotFound(await b.Client.DeleteAsync($"/api/cards/{card.Id}/rules/Gas"));

        var bCards = await (await b.Client.GetAsync("/api/cards?includeArchived=true")).ReadAsync<List<CardResponse>>();
        Assert.Empty(bCards);

        //A's card is exactly as A left it.
        var fresh = await (await a.Client.GetAsync($"/api/cards/{card.Id}")).ReadAsync<CardResponse>();
        Assert.Equal("A private card", fresh.Nickname);
        Assert.False(fresh.IsArchived);
    }

    [Fact]
    public async Task Users_cannot_see_or_delete_each_others_expenses()
    {
        var a = await _factory.CreateUserAsync();
        var b = await _factory.CreateUserAsync();
        var expense = await (await a.Client.PostAsJsonAsync("/api/expenses", CashExpense()))
            .ReadAsync<ExpenseResponse>();

        AssertNotFound(await b.Client.GetAsync($"/api/expenses/{expense.Id}"));
        AssertNotFound(await b.Client.DeleteAsync($"/api/expenses/{expense.Id}"));

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var bList = await (await b.Client.GetAsync($"/api/expenses/{today.Year}/{today.Month}"))
            .ReadAsync<List<ExpenseResponse>>();
        Assert.Empty(bList);

        // A can still read it, so B's delete attempt changed nothing.
        Assert.Equal(HttpStatusCode.OK, (await a.Client.GetAsync($"/api/expenses/{expense.Id}")).StatusCode);
    }

    [Fact]
    public async Task Only_the_owner_can_restore_a_deleted_expense()
    {
        var a = await _factory.CreateUserAsync();
        var b = await _factory.CreateUserAsync();
        var expense = await (await a.Client.PostAsJsonAsync("/api/expenses", CashExpense()))
            .ReadAsync<ExpenseResponse>();
        Assert.Equal(HttpStatusCode.NoContent, (await a.Client.DeleteAsync($"/api/expenses/{expense.Id}")).StatusCode);

        // Restore lifts the soft-delete filter. It must NOT lift the tenant filter too.
        AssertNotFound(await b.Client.PostAsync($"/api/expenses/{expense.Id}/restore", null));

        var restored = await a.Client.PostAsync($"/api/expenses/{expense.Id}/restore", null);
        Assert.Equal(HttpStatusCode.OK, restored.StatusCode);
    }

    [Fact]
    public async Task Users_cannot_see_each_others_budgets_and_do_not_overwrite_them()
    {
        var a = await _factory.CreateUserAsync();
        var b = await _factory.CreateUserAsync();

        (await a.Client.PutAsJsonAsync("/api/budgets/2027/1", new { amount = 2000 })).EnsureSuccessStatusCode();
        AssertNotFound(await b.Client.GetAsync("/api/budgets/2027/1"));

        // B setting a budget for the same month must create B's own row, not touch A's.
        (await b.Client.PutAsJsonAsync("/api/budgets/2027/1", new { amount = 500 })).EnsureSuccessStatusCode();

        var aBudget = await (await a.Client.GetAsync("/api/budgets/2027/1")).ReadAsync<BudgetResponse>();
        Assert.Equal(2000m, aBudget.Amount);
    }

    [Fact]
    public async Task Using_someone_elses_card_gives_the_same_error_as_a_card_that_does_not_exist()
    {
        var a = await _factory.CreateUserAsync();
        var b = await _factory.CreateUserAsync();
        var aCard = await a.Client.CreateCardAsync();

        var usingOthersCard = await b.Client.PostAsJsonAsync("/api/expenses", CreditExpense(aCard.Id));
        var usingMissingCard = await b.Client.PostAsJsonAsync("/api/expenses", CreditExpense(Guid.NewGuid()));

        Assert.Equal(HttpStatusCode.BadRequest, usingOthersCard.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, usingMissingCard.StatusCode);
        Assert.Equal(await DetailAsync(usingOthersCard), await DetailAsync(usingMissingCard));
    }

    // The safety net: if someone adds a new user-owned table and forgets its tenant filter,
    // this test fails in CI before the code can be merged.
    [Fact]
    public void Every_user_owned_entity_has_a_tenant_filter()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CashTrackDbContext>();

        // Our own entities (not Identity's tables) that have a UserId property.
        var userOwned = db.Model.GetEntityTypes()
            .Where(t => t.ClrType.Namespace == typeof(Card).Namespace)
            .Where(t => t.FindProperty("UserId") is not null)
            .ToList();

        // Guard: if this list were empty, the loop below would pass without checking anything.
        Assert.NotEmpty(userOwned);

        var setMethod = typeof(DbContext).GetMethod(nameof(DbContext.Set), Type.EmptyTypes)!;

        foreach (var entityType in userOwned)
        {
            // db.Set<TheType>() through reflection, then ask EF for the SQL it would run.
            var set = setMethod.MakeGenericMethod(entityType.ClrType).Invoke(db, null)!;
            var sql = ((IQueryable)set).ToQueryString();

            var whereIndex = sql.IndexOf("WHERE", StringComparison.Ordinal);
            var hasTenantFilter = entityType.GetDeclaredQueryFilters()
            .Any(f => f.Key == QueryFilterNames.Tenant);


            Assert.True(hasTenantFilter,
                $"{entityType.ClrType.Name} has a UserId but no tenant filter. Generated SQL:\n{sql}");
        }
    }

    private static async Task<string?> DetailAsync(HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("detail").GetString();
}