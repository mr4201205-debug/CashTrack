using System.Net;
using System.Net.Http.Json;
using CashTrack.Api.Contracts.Dashboard;
using CashTrack.Api.Contracts.Expenses;
using CashTrack.Core.Enums;
using Xunit;

namespace CashTrack.Tests.Api;

[Collection(ApiCollection.Name)]
public class DashboardApiTests
{
    private readonly ApiFactory _factory;

    public DashboardApiTests(ApiFactory factory) => _factory = factory;

    private static (int Year, int Month) ThisMonth()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return (today.Year, today.Month);
    }

    private static async Task<ExpenseResponse> AddAsync(
        HttpClient client, decimal amount, string method, string category, int daysAgo = 0, Guid? cardId = null)
    {
        var response = await client.PostAsJsonAsync("/api/expenses",
            new { amount, paymentMethod = method, category, spentOn = TestHelpers.Day(daysAgo), cardId });
        return await response.ReadAsync<ExpenseResponse>();
    }

    private static async Task<DashboardResponse> DashboardAsync(HttpClient client, int year, int month) =>
        await (await client.GetAsync($"/api/dashboard/{year}/{month}")).ReadAsync<DashboardResponse>();

    private static async Task SetRuleAsync(HttpClient client, Guid cardId, string category, decimal rate) =>
        (await client.PutAsJsonAsync($"/api/cards/{cardId}/rules/{category}", new { ratePercent = rate }))
            .EnsureSuccessStatusCode();

    [Fact]
    public async Task Dashboard_requires_login()
    {
        var response = await _factory.CreateApiClient().GetAsync("/api/dashboard/2027/1");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task An_empty_month_returns_zeros_and_nulls_without_failing()
    {
        var user = await _factory.CreateUserAsync();

        var d = await DashboardAsync(user.Client, 2030, 6);

        Assert.Null(d.Budget);
        Assert.Null(d.Remaining);
        Assert.Null(d.PercentUsed);
        Assert.False(d.IsOverBudget);
        Assert.Equal(0m, d.TotalSpent);
        Assert.Equal(0m, d.CashbackTotal);
        Assert.Equal(2, d.ByPaymentMethod.Count);   // Cash, Credit even when empty
        Assert.Empty(d.ByCategory);
        Assert.Empty(d.CreditCards);
    }

    [Fact]
    public async Task A_mixed_month_is_added_up_correctly()
    {
        var user = await _factory.CreateUserAsync();
        var (year, month) = ThisMonth();
        (await user.Client.PutAsJsonAsync($"/api/budgets/{year}/{month}", new { amount = 1000 })).EnsureSuccessStatusCode();

        var cardA = await user.Client.CreateCardAsync("Card A");
        await SetRuleAsync(user.Client, cardA.Id, "Gas", 5);
        await SetRuleAsync(user.Client, cardA.Id, "Other", 1);
        var cardB = await user.Client.CreateCardAsync("Card B");   // no rules, so no cashback

        await AddAsync(user.Client, 25m, "Cash", "Groceries");
        await AddAsync(user.Client, 40m, "Credit", "Gas", cardId: cardA.Id);         // 5% = 2.00
        await AddAsync(user.Client, 30m, "Credit", "Restaurant", cardId: cardB.Id); // no rule = 0

        var d = await DashboardAsync(user.Client, year, month);

        // Headline numbers
        Assert.Equal(1000m, d.Budget);
        Assert.Equal(95m, d.TotalSpent);
        Assert.Equal(905m, d.Remaining);
        Assert.Equal(9.5m, d.PercentUsed);
        Assert.False(d.IsOverBudget);
        Assert.Equal(2m, d.CashbackTotal);

        // By payment method
        Assert.Equal(25m, d.ByPaymentMethod.Single(m => m.PaymentMethod == PaymentMethod.Cash).Spent);
        var credit = d.ByPaymentMethod.Single(m => m.PaymentMethod == PaymentMethod.Credit);
        Assert.Equal(70m, credit.Spent);
        Assert.Equal(2, credit.Count);

        // Per card
        var a = d.CreditCards.Single(c => c.CardId == cardA.Id);
        Assert.Equal(40m, a.Spent);
        Assert.Equal(2m, a.Cashback);
        var gasOnA = a.Categories.Single(c => c.Category == Category.Gas);
        Assert.Equal(40m, gasOnA.Spent);
        Assert.Equal(2m, gasOnA.Cashback);

        var b = d.CreditCards.Single(c => c.CardId == cardB.Id);
        Assert.Equal(30m, b.Spent);
        Assert.Equal(0m, b.Cashback);

        // Overall categories (Gas = 40, Restaurant = 30, Groceries = 25)
        var gas = d.ByCategory.Single(c => c.Category == Category.Gas);
        Assert.Equal(40m, gas.Spent);
        Assert.Equal(2m, gas.Cashback);
        Assert.Equal(Category.Gas, d.ByCategory[0].Category);   // the biggest category comes first
    }

    [Fact]
    public async Task Only_expenses_from_the_requested_month_are_counted()
    {
        var user = await _factory.CreateUserAsync();
        var (thisYear, thisMonth) = ThisMonth();
        var older = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-40);   // always a different month

        await AddAsync(user.Client, 25m, "Cash", "Other");
        await AddAsync(user.Client, 999m, "Cash", "Other", daysAgo: 40);

        Assert.Equal(25m, (await DashboardAsync(user.Client, thisYear, thisMonth)).TotalSpent);
        Assert.Equal(999m, (await DashboardAsync(user.Client, older.Year, older.Month)).TotalSpent);
    }

    [Fact]
    public async Task Deleted_expenses_are_not_counted()
    {
        var user = await _factory.CreateUserAsync();
        var (year, month) = ThisMonth();

        await AddAsync(user.Client, 25m, "Cash", "Other");
        var toDelete = await AddAsync(user.Client, 75m, "Cash", "Other");
        Assert.Equal(100m, (await DashboardAsync(user.Client, year, month)).TotalSpent);

        (await user.Client.DeleteAsync($"/api/expenses/{toDelete.Id}")).EnsureSuccessStatusCode();

        Assert.Equal(25m, (await DashboardAsync(user.Client, year, month)).TotalSpent);
    }

    [Fact]
    public async Task Spending_over_budget_is_flagged()
    {
        var user = await _factory.CreateUserAsync();
        var (year, month) = ThisMonth();
        (await user.Client.PutAsJsonAsync($"/api/budgets/{year}/{month}", new { amount = 100 })).EnsureSuccessStatusCode();

        await AddAsync(user.Client, 150m, "Cash", "Other");

        var d = await DashboardAsync(user.Client, year, month);
        Assert.True(d.IsOverBudget);
        Assert.Equal(-50m, d.Remaining);
        Assert.Equal(150m, d.PercentUsed);
    }

    [Fact]
    public async Task One_users_spending_and_budget_never_appear_in_another_users_dashboard()
    {
        var a = await _factory.CreateUserAsync();
        var b = await _factory.CreateUserAsync();
        var (year, month) = ThisMonth();

        (await a.Client.PutAsJsonAsync($"/api/budgets/{year}/{month}", new { amount = 500 })).EnsureSuccessStatusCode();
        await AddAsync(a.Client, 80m, "Cash", "Groceries");

        var bDashboard = await DashboardAsync(b.Client, year, month);

        Assert.Null(bDashboard.Budget);
        Assert.Equal(0m, bDashboard.TotalSpent);
        Assert.Empty(bDashboard.ByCategory);
        Assert.Empty(bDashboard.CreditCards);
    }

    [Fact]
    public async Task Archived_cards_appear_only_when_they_had_spending_that_month()
    {
        var user = await _factory.CreateUserAsync();
        var (year, month) = ThisMonth();

        var active = await user.Client.CreateCardAsync("Active, unused");
        var archivedWithSpending = await user.Client.CreateCardAsync("Archived, used");
        var archivedUnused = await user.Client.CreateCardAsync("Archived, unused");

        await AddAsync(user.Client, 10m, "Credit", "Other", cardId: archivedWithSpending.Id);
        (await user.Client.PostAsync($"/api/cards/{archivedWithSpending.Id}/archive", null)).EnsureSuccessStatusCode();
        (await user.Client.PostAsync($"/api/cards/{archivedUnused.Id}/archive", null)).EnsureSuccessStatusCode();

        var d = await DashboardAsync(user.Client, year, month);
        var ids = d.CreditCards.Select(c => c.CardId).ToHashSet();

        Assert.Contains(active.Id, ids);
        Assert.Contains(archivedWithSpending.Id, ids);
        Assert.DoesNotContain(archivedUnused.Id, ids);
        Assert.Equal(0m, d.CreditCards.Single(c => c.CardId == active.Id).Spent);   // shown with zeros
    }
}