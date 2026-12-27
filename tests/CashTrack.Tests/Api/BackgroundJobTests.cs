using System.Net;
using System.Text.Json;
using CashTrack.Api.Contracts.Expenses;
using CashTrack.Api.Contracts.Summaries;
using CashTrack.Core.Entities;
using CashTrack.Core.Enums;
using CashTrack.Infrastructure.Jobs;
using CashTrack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CashTrack.Tests.Api;

[Collection(ApiCollection.Name)]
public class BackgroundJobTests
{
    private readonly ApiFactory _factory;

    public BackgroundJobTests(ApiFactory factory) => _factory = factory;

    // These run the job classes exactly as the worker does: in their own scope, with the clock we choose.
    private async Task<int> RunGeneratorAsync(DateTime nowUtc)
    {
        using var scope = _factory.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<MonthlySummaryGenerator>()
            .GenerateAsync(nowUtc, CancellationToken.None);
    }

    private async Task<PurgeResult> RunPurgeAsync(DateTime nowUtc)
    {
        using var scope = _factory.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<DataPurgeService>()
            .PurgeAsync(nowUtc, CancellationToken.None);
    }

    private static async Task<ExpenseResponse> AddAsync(
        HttpClient client, decimal amount, string method, string category, int daysAgo, Guid? cardId = null)
    {
        var response = await client.PostAsJsonAsync("/api/expenses",
            new { amount, paymentMethod = method, category, spentOn = TestHelpers.Day(daysAgo), cardId });
        return await response.ReadAsync<ExpenseResponse>();
    }

    private static async Task<Guid> UserIdAsync(HttpClient client)
    {
        var me = await client.GetFromJsonAsync<JsonElement>("/api/auth/me");
        return Guid.Parse(me.GetProperty("userId").GetString()!);
    }

    // Inserts straight into the database, bypassing the API on purpose: the API refuses
    // dates older than 2 years, but we need old rows to test the purge.
    private async Task<Guid> InsertExpenseDirectlyAsync(Guid userId, DateOnly spentOn, decimal amount)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CashTrackDbContext>();

        var expense = Expense.Create(userId, amount, PaymentMethod.Cash, Category.Other, spentOn, null, card: null);
        db.Expenses.Add(expense);
        await db.SaveChangesAsync();
        return expense.Id;
    }

    // Tests may lift the filters, because they need to see rows the API would hide.
    private async Task<bool> ExpenseRowExistsAsync(Guid id)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CashTrackDbContext>();
        return await db.Expenses.IgnoreQueryFilters().AnyAsync(e => e.Id == id);
    }

    [Fact]
    public async Task A_closed_month_gets_a_correct_summary_and_the_current_month_does_not()
    {
        var user = await _factory.CreateUserAsync();
        var closed = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-60);   // always a final month
        var current = DateOnly.FromDateTime(DateTime.UtcNow);

        (await user.Client.PutAsJsonAsync($"/api/budgets/{closed.Year}/{closed.Month}", new { amount = 500 }))
            .EnsureSuccessStatusCode();
        var card = await user.Client.CreateCardAsync("Rewards");
        (await user.Client.PutAsJsonAsync($"/api/cards/{card.Id}/rules/Gas", new { ratePercent = 5 }))
            .EnsureSuccessStatusCode();

        await AddAsync(user.Client, 40m, "Credit", "Gas", daysAgo: 60, cardId: card.Id);   // 2.00 cashback
        await AddAsync(user.Client, 10m, "Cash", "Other", daysAgo: 60);
        await AddAsync(user.Client, 15m, "Cash", "Other", daysAgo: 0);                     // current month

        await RunGeneratorAsync(DateTime.UtcNow);

        var summary = await (await user.Client.GetAsync($"/api/summaries/{closed.Year}/{closed.Month}"))
            .ReadAsync<SummaryResponse>();

        Assert.Equal(500m, summary.Budget);
        Assert.Equal(50m, summary.TotalSpent);
        Assert.Equal(450m, summary.Remaining);
        Assert.False(summary.IsOverBudget);
        Assert.Equal(2m, summary.CashbackTotal);
        Assert.Equal(2, summary.ExpenseCount);

        var cardSummary = Assert.Single(summary.Cards);
        Assert.Equal("Rewards", cardSummary.Nickname);
        Assert.Equal(40m, cardSummary.Spent);
        Assert.Equal(2m, cardSummary.Cashback);

        // The current month is not final, so it has no summary.
        var currentResponse = await user.Client.GetAsync($"/api/summaries/{current.Year}/{current.Month}");
        Assert.Equal(HttpStatusCode.NotFound, currentResponse.StatusCode);
    }

    [Fact]
    public async Task Running_the_generator_twice_creates_each_summary_only_once()
    {
        var user = await _factory.CreateUserAsync();
        await AddAsync(user.Client, 10m, "Cash", "Other", daysAgo: 60);

        await RunGeneratorAsync(DateTime.UtcNow);
        var secondRun = await RunGeneratorAsync(DateTime.UtcNow);

        Assert.Equal(0, secondRun);   // nothing left to do
        var list = await (await user.Client.GetAsync("/api/summaries")).ReadAsync<List<SummaryResponse>>();
        Assert.Single(list);
    }

    [Fact]
    public async Task Each_user_sees_only_their_own_summaries()
    {
        var a = await _factory.CreateUserAsync();
        var b = await _factory.CreateUserAsync();
        var c = await _factory.CreateUserAsync();   // never spends anything
        var month = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-60);

        await AddAsync(a.Client, 10m, "Cash", "Other", daysAgo: 60);
        await AddAsync(b.Client, 99m, "Cash", "Other", daysAgo: 60);

        await RunGeneratorAsync(DateTime.UtcNow);

        var aSummary = await (await a.Client.GetAsync($"/api/summaries/{month.Year}/{month.Month}")).ReadAsync<SummaryResponse>();
        var bSummary = await (await b.Client.GetAsync($"/api/summaries/{month.Year}/{month.Month}")).ReadAsync<SummaryResponse>();
        Assert.Equal(10m, aSummary.TotalSpent);
        Assert.Equal(99m, bSummary.TotalSpent);

        Assert.Empty(await (await c.Client.GetAsync("/api/summaries")).ReadAsync<List<SummaryResponse>>());
        Assert.Equal(HttpStatusCode.NotFound,
            (await c.Client.GetAsync($"/api/summaries/{month.Year}/{month.Month}")).StatusCode);
    }

    [Fact]
    public async Task A_month_with_a_summary_rejects_new_expenses_and_deletes_but_the_current_month_still_works()
    {
        var user = await _factory.CreateUserAsync();
        var existing = await AddAsync(user.Client, 10m, "Cash", "Other", daysAgo: 60);
        await RunGeneratorAsync(DateTime.UtcNow);

        var add = await user.Client.PostAsJsonAsync("/api/expenses",
            new { amount = 5, paymentMethod = "Cash", category = "Other", spentOn = TestHelpers.Day(60) });
        Assert.Equal(HttpStatusCode.BadRequest, add.StatusCode);
        var detail = (await add.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("detail").GetString();
        Assert.Contains("closed", detail);

        var delete = await user.Client.DeleteAsync($"/api/expenses/{existing.Id}");
        Assert.Equal(HttpStatusCode.BadRequest, delete.StatusCode);

        await AddAsync(user.Client, 5m, "Cash", "Other", daysAgo: 0);   // open month: fine
    }

    [Fact]
    public async Task The_purge_removes_expenses_deleted_more_than_7_days_ago_and_keeps_recent_deletes()
    {
        var user = await _factory.CreateUserAsync();
        var oldDelete = await AddAsync(user.Client, 5m, "Cash", "Other", daysAgo: 0);
        var recentDelete = await AddAsync(user.Client, 6m, "Cash", "Other", daysAgo: 0);
        (await user.Client.DeleteAsync($"/api/expenses/{oldDelete.Id}")).EnsureSuccessStatusCode();
        (await user.Client.DeleteAsync($"/api/expenses/{recentDelete.Id}")).EnsureSuccessStatusCode();

        // Pretend the first one was deleted 8 days ago.
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CashTrackDbContext>();
            await db.Expenses.IgnoreQueryFilters()
                .Where(e => e.Id == oldDelete.Id)
                .ExecuteUpdateAsync(s => s.SetProperty(e => e.DeletedAtUtc, (DateTime?)DateTime.UtcNow.AddDays(-8)));
        }

        var result = await RunPurgeAsync(DateTime.UtcNow);

        Assert.True(result.SoftDeletedRemoved >= 1);
        Assert.False(await ExpenseRowExistsAsync(oldDelete.Id));
        Assert.True(await ExpenseRowExistsAsync(recentDelete.Id));

        // The recent one can still be restored.
        var restore = await user.Client.PostAsync($"/api/expenses/{recentDelete.Id}/restore", null);
        Assert.Equal(HttpStatusCode.OK, restore.StatusCode);
    }

    [Fact]
    public async Task Old_expenses_are_purged_only_after_their_month_has_a_summary_and_the_summary_survives()
    {
        var user = await _factory.CreateUserAsync();
        var userId = await UserIdAsync(user.Client);
        var monthA = DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-3);
        var monthB = monthA.AddMonths(-2);

        var a = await InsertExpenseDirectlyAsync(userId, monthA, 20m);
        await RunGeneratorAsync(DateTime.UtcNow);                        // month A now has a summary
        var b = await InsertExpenseDirectlyAsync(userId, monthB, 30m);   // month B does NOT

        await RunPurgeAsync(DateTime.UtcNow);

        Assert.False(await ExpenseRowExistsAsync(a));   // old and summarized: removed
        Assert.True(await ExpenseRowExistsAsync(b));    // old but unsummarized: kept

        // The summary outlives the raw data it was built from.
        var summaryA = await (await user.Client.GetAsync($"/api/summaries/{monthA.Year}/{monthA.Month}"))
            .ReadAsync<SummaryResponse>();
        Assert.Equal(20m, summaryA.TotalSpent);

        // Once B has a summary too, it can go.
        await RunGeneratorAsync(DateTime.UtcNow);
        await RunPurgeAsync(DateTime.UtcNow);
        Assert.False(await ExpenseRowExistsAsync(b));
    }
}