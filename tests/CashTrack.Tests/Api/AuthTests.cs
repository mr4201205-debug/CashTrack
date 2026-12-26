using System.Net;
using System.Text.Json;

namespace CashTrack.Tests.Api;

[Collection(ApiCollection.Name)]
public class AuthTests
{
    private readonly ApiFactory _factory;

    // xUnit hands the shared factory through the constructor.
    public AuthTests(ApiFactory factory) => _factory = factory;

    [Theory] //with FACT test runs only once, and with THEORY once for every InlineData. 
    [InlineData("GET", "/api/auth/me")]
    [InlineData("POST", "/api/auth/logout")]
    [InlineData("GET", "/api/cards")]
    [InlineData("GET", "/api/budgets/2027/1")]
    [InlineData("GET", "/api/expenses/2027/1")]
    [InlineData("POST", "/api/expenses")]
    public async Task Protected_endpoints_reject_anonymous_callers(string method, string url)
    {
        var client = _factory.CreateApiClient();

        var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), url));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Health_endpoint_is_public()
    {
        var response = await _factory.CreateApiClient().GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task A_registered_user_can_log_in_and_see_who_they_are()
    {
        var user = await _factory.CreateUserAsync();

        var me = await user.Client.GetAsync("/api/auth/me");
        var body = await me.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
        Assert.Equal(user.Email, body.GetProperty("email").GetString());
    }

    [Fact]
    public async Task Logging_out_ends_the_session()
    {
        var user = await _factory.CreateUserAsync();

        var logout = await user.Client.PostAsync("/api/auth/logout", null);
        var meAfter = await user.Client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, meAfter.StatusCode);
    }

    [Fact]
    public async Task Short_passwords_are_rejected()
    {
        var response = await _factory.CreateApiClient().PostAsJsonAsync("/api/auth/register",
            new { email = $"weak-{Guid.NewGuid():N}@example.com", password = "short" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task The_same_email_cannot_register_twice()
    {
        var client = _factory.CreateApiClient();
        var request = new { email = $"dup-{Guid.NewGuid():N}@example.com", password = TestHelpers.Password };

        var first = await client.PostAsJsonAsync("/api/auth/register", request);
        var second = await client.PostAsJsonAsync("/api/auth/register", request);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, second.StatusCode);
    }

    [Fact]
    public async Task Wrong_password_and_unknown_email_look_identical()
    {
        var user = await _factory.CreateUserAsync();   // makes sure a real account exists
        var anonymous = _factory.CreateApiClient();

        var wrongPassword = await anonymous.PostAsJsonAsync("/api/auth/login",
            new { email = user.Email, password = "definitely wrong password" });
        var unknownEmail = await anonymous.PostAsJsonAsync("/api/auth/login",
            new { email = $"nobody-{Guid.NewGuid():N}@example.com", password = "definitely wrong password" });

        Assert.Equal(HttpStatusCode.Unauthorized, wrongPassword.StatusCode);
        Assert.Equal(wrongPassword.StatusCode, unknownEmail.StatusCode);
        Assert.Equal(await TitleAsync(wrongPassword), await TitleAsync(unknownEmail));
    }

    [Fact]
    public async Task Five_wrong_passwords_lock_the_account_even_for_the_right_password()
    {
        var user = await _factory.CreateUserAsync();
        var anonymous = _factory.CreateApiClient();

        var statuses = new List<HttpStatusCode>();
        for (var attempt = 0; attempt < 5; attempt++)
        {
            var response = await anonymous.PostAsJsonAsync("/api/auth/login",
                new { email = user.Email, password = "wrong password here" });
            statuses.Add(response.StatusCode);
        }

        // Four plain failures, and the fifth one triggers the lockout (15 mins). 
        Assert.Equal(
            new[]
            {
                HttpStatusCode.Unauthorized, HttpStatusCode.Unauthorized,
                HttpStatusCode.Unauthorized, HttpStatusCode.Unauthorized,
                HttpStatusCode.TooManyRequests
            },
            statuses);

        // While locked, even the correct password is refused.
        var correct = await anonymous.PostAsJsonAsync("/api/auth/login",
            new { email = user.Email, password = TestHelpers.Password });
        Assert.Equal(HttpStatusCode.TooManyRequests, correct.StatusCode);
    }

    private static async Task<string?> TitleAsync(HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("title").GetString();
}