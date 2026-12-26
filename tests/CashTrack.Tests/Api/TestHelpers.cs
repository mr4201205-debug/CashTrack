using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using CashTrack.Api.Contracts.Cards;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CashTrack.Tests.Api;

public record TestUser(HttpClient Client, string Email);

public static class TestHelpers
{
    public const string Password = "correct horse battery";

    // Same JSON rules as the API: camelCase names, and enums written as text.
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    // An https address is required because the session cookie is marked Secure.
    // Each client created here has its own cookie jar, so each acts like a separate browser.
    public static HttpClient CreateApiClient(this ApiFactory factory) =>
        factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            HandleCookies = true,
            AllowAutoRedirect = false
        });

    // Registers a brand new user and logs them in. A unique email per call keeps tests independent.
    public static async Task<TestUser> CreateUserAsync(this ApiFactory factory)
    {
        var client = factory.CreateApiClient();
        var email = $"user-{Guid.NewGuid():N}@example.com";

        (await client.PostAsJsonAsync("/api/auth/register", new { email, password = Password }))
            .EnsureSuccessStatusCode();
        (await client.PostAsJsonAsync("/api/auth/login", new { email, password = Password }))
            .EnsureSuccessStatusCode();

        return new TestUser(client, email);
    }

    // Reads a JSON body into a typed object, and fails the test if the status was an error.
    public static async Task<T> ReadAsync<T>(this HttpResponseMessage response)
    {
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<T>(Json))!;
    }

    public static async Task<CardResponse> CreateCardAsync(this HttpClient client, string nickname = "Test card")
    {
        var response = await client.PostAsJsonAsync("/api/cards", new { nickname });
        return await response.ReadAsync<CardResponse>();
    }

    // "2027-01-05" style date, N days before today (UTC).
    public static string Day(int daysAgo = 0) =>
        DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-daysAgo).ToString("yyyy-MM-dd");
}