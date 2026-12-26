using System.Net;
using CashTrack.Api.Contracts.Expenses;

namespace CashTrack.Tests.Api;

[Collection(ApiCollection.Name)]
public class ExpenseApiTests
{
    private readonly ApiFactory _factory;

    public ExpenseApiTests(ApiFactory factory) => _factory = factory;

    private static async Task SetRuleAsync(HttpClient client, Guid cardId, string category, decimal rate) =>
        (await client.PutAsJsonAsync($"/api/cards/{cardId}/rules/{category}", new { ratePercent = rate }))
            .EnsureSuccessStatusCode();

    private static async Task<ExpenseResponse> AddCreditAsync(HttpClient client, Guid cardId, decimal amount, string category)
    {
        var response = await client.PostAsJsonAsync("/api/expenses",
            new { amount, paymentMethod = "Credit", category, spentOn = TestHelpers.Day(), cardId });
        return await response.ReadAsync<ExpenseResponse>();
    }

    private static async Task<List<ExpenseResponse>> ListThisMonthAsync(HttpClient client)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return await (await client.GetAsync($"/api/expenses/{today.Year}/{today.Month}"))
            .ReadAsync<List<ExpenseResponse>>();
    }

    [Fact]
    public async Task Cashback_uses_the_category_rate_then_the_Other_rate_and_rounds_to_cents()
    {
        var user = await _factory.CreateUserAsync();
        var card = await user.Client.CreateCardAsync("Rewards");
        await SetRuleAsync(user.Client, card.Id, "Gas", 5);
        await SetRuleAsync(user.Client, card.Id, "Restaurant", 3);
        await SetRuleAsync(user.Client, card.Id, "Other", 1);

        var gas = await AddCreditAsync(user.Client, card.Id, 40m, "Gas");
        var food = await AddCreditAsync(user.Client, card.Id, 10.99m, "Restaurant");   // 0.3297 rounds to 0.33
        var travel = await AddCreditAsync(user.Client, card.Id, 100m, "Groceries");        // no Travel rule, so Other

        Assert.Equal(2.00m, gas.CashbackAmount);
        Assert.Equal(0.33m, food.CashbackAmount);
        Assert.Equal(1.00m, travel.CashbackAmount);
        Assert.Equal(1m, travel.CashbackRatePercent);
    }

    [Fact]
    public async Task Changing_a_card_rate_does_not_rewrite_past_expenses()
    {
        var user = await _factory.CreateUserAsync();
        var card = await user.Client.CreateCardAsync("Rewards");
        await SetRuleAsync(user.Client, card.Id, "Gas", 5);

        var before = await AddCreditAsync(user.Client, card.Id, 40m, "Gas");
        await SetRuleAsync(user.Client, card.Id, "Gas", 2);
        var after = await AddCreditAsync(user.Client, card.Id, 40m, "Gas");

        var expenses = await ListThisMonthAsync(user.Client);

        Assert.Equal(5m, expenses.Single(e => e.Id == before.Id).CashbackRatePercent);
        Assert.Equal(2.00m, expenses.Single(e => e.Id == before.Id).CashbackAmount);
        Assert.Equal(2m, expenses.Single(e => e.Id == after.Id).CashbackRatePercent);
        Assert.Equal(0.80m, expenses.Single(e => e.Id == after.Id).CashbackAmount);
    }

    [Fact]
    public async Task A_deleted_expense_disappears_and_can_be_restored()
    {
        var user = await _factory.CreateUserAsync();
        var expense = await (await user.Client.PostAsJsonAsync("/api/expenses",
            new { amount = 25, paymentMethod = "Cash", category = "Groceries", spentOn = TestHelpers.Day() }))
            .ReadAsync<ExpenseResponse>();

        Assert.Equal(0m, expense.CashbackAmount);   // cash earns nothing

        Assert.Equal(HttpStatusCode.NoContent, (await user.Client.DeleteAsync($"/api/expenses/{expense.Id}")).StatusCode);
        Assert.DoesNotContain(await ListThisMonthAsync(user.Client), e => e.Id == expense.Id);

        // Deleting again finds nothing, because deleted rows are hidden.
        Assert.Equal(HttpStatusCode.NotFound, (await user.Client.DeleteAsync($"/api/expenses/{expense.Id}")).StatusCode);

        Assert.Equal(HttpStatusCode.OK, (await user.Client.PostAsync($"/api/expenses/{expense.Id}/restore", null)).StatusCode);
        Assert.Contains(await ListThisMonthAsync(user.Client), e => e.Id == expense.Id);
    }

    [Fact]
    public async Task A_credit_expense_without_a_card_is_rejected()
    {
        var user = await _factory.CreateUserAsync();

        var response = await user.Client.PostAsJsonAsync("/api/expenses",
            new { amount = 10, paymentMethod = "Credit", category = "Gas", spentOn = TestHelpers.Day() });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}