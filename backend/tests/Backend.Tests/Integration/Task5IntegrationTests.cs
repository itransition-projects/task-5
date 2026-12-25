using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Backend.Application.Common.Models;

namespace Backend.Tests.Integration;

public sealed class Task5IntegrationTests(Task5ApiFactory factory)
    : IClassFixture<Task5ApiFactory>, IAsyncLifetime
{
    private readonly HttpClient _client = factory.CreateClient();

    public Task InitializeAsync() => factory.ResetDatabaseAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    private async Task<AuthResponse> RegisterAsync(string name, string email, string password = "1")
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", new { name, email, password });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(auth);
        return auth;
    }

    private async Task<AuthResponse> LoginAsync(string email, string password = "1")
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new { email, password });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(auth);
        return auth;
    }

    private HttpRequestMessage CreateAuthorizedRequest(HttpMethod method, string url, string token, object? body = null)
    {
        var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (body is not null)
            request.Content = JsonContent.Create(body);
        return request;
    }

    private async Task<List<UserDto>> GetUsersAsync(string token, string query = "")
    {
        using var req = CreateAuthorizedRequest(HttpMethod.Get, $"/api/users{query}", token);
        var response = await _client.SendAsync(req);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var users = await response.Content.ReadFromJsonAsync<List<UserDto>>();
        Assert.NotNull(users);
        return users;
    }

    [Fact]
    public async Task GetUsers_WithoutToken_ReturnsUnauthorized()
    {
        var response = await _client.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Register_WithSingleCharPassword_CreatesUnverifiedAndSendsEmailAsynchronously()
    {
        var auth = await RegisterAsync("Alice", "alice@example.com", "1");

        Assert.Equal("Unverified", auth.User.Status);
        Assert.False(string.IsNullOrWhiteSpace(auth.Token));

        var email = await factory.EmailSender.WaitForEmailAsync("alice@example.com", TimeSpan.FromSeconds(5));
        string token = InMemoryEmailSender.ExtractVerificationToken(email.HtmlBody);
        Assert.False(string.IsNullOrWhiteSpace(token));
    }

    [Fact]
    public async Task Register_DuplicateEmailDifferentCase_ReturnsConflict()
    {
        await RegisterAsync("Alice", "alice@example.com");

        var duplicate = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new { name = "Alice 2", email = "ALICE@EXAMPLE.COM", password = "2" });

        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
    }

    [Fact]
    public async Task Register_ConcurrentDuplicateEmails_AllowsExactlyOne()
    {
        var tasks = Enumerable.Range(0, 10)
            .Select(i => _client.PostAsJsonAsync(
                "/api/auth/register",
                new { name = $"User {i}", email = i % 2 == 0 ? "race@example.com" : "RACE@EXAMPLE.COM", password = "1" }))
            .ToArray();

        var responses = await Task.WhenAll(tasks);

        Assert.Equal(1, responses.Count(r => r.StatusCode == HttpStatusCode.Created));
        Assert.Equal(9, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));
    }

    [Fact]
    public async Task UnverifiedUser_CanLoginAndAccessUsers()
    {
        await RegisterAsync("Alice", "alice@example.com");
        var login = await LoginAsync("alice@example.com");

        var users = await GetUsersAsync(login.Token);

        Assert.Single(users);
        Assert.Equal("Unverified", users[0].Status);
        Assert.NotNull(users[0].LastLoginAt);
    }

    [Fact]
    public async Task GetUsers_SupportsDefaultLastLoginSortAndNameSort()
    {
        var first = await RegisterAsync("Charlie", "charlie@example.com");
        var second = await RegisterAsync("Alice", "alice@example.com");
        var third = await RegisterAsync("Bob", "bob@example.com");

        await LoginAsync(first.User.Email);
        await Task.Delay(30);
        await LoginAsync(second.User.Email);

        var byLastLogin = await GetUsersAsync(third.Token);
        Assert.Equal(["alice@example.com", "charlie@example.com", "bob@example.com"], byLastLogin.Select(u => u.Email).ToArray());

        var byNameAsc = await GetUsersAsync(third.Token, "?sortBy=name&descending=false");
        Assert.Equal(["Alice", "Bob", "Charlie"], byNameAsc.Select(u => u.Name).ToArray());
    }

    [Fact]
    public async Task VerifyEmail_ChangesUnverifiedToActive()
    {
        var auth = await RegisterAsync("Alice", "alice@example.com");
        var email = await factory.EmailSender.WaitForEmailAsync("alice@example.com", TimeSpan.FromSeconds(5));
        string verificationToken = InMemoryEmailSender.ExtractVerificationToken(email.HtmlBody);

        var verifyResponse = await _client.GetAsync($"/api/auth/verify-email?token={Uri.EscapeDataString(verificationToken)}");
        Assert.Equal(HttpStatusCode.OK, verifyResponse.StatusCode);

        var users = await GetUsersAsync(auth.Token);
        Assert.Equal("Active", users.Single().Status);
    }

    [Fact]
    public async Task VerifyEmail_KeepsBlockedUserBlocked()
    {
        var admin = await RegisterAsync("Admin", "admin@example.com");
        var target = await RegisterAsync("Target", "target@example.com");
        var email = await factory.EmailSender.WaitForEmailAsync("target@example.com", TimeSpan.FromSeconds(5));
        string verificationToken = InMemoryEmailSender.ExtractVerificationToken(email.HtmlBody);

        using var blockReq = CreateAuthorizedRequest(
            HttpMethod.Post,
            "/api/users/block",
            admin.Token,
            new { ids = new[] { target.User.Id } });
        Assert.Equal(HttpStatusCode.OK, (await _client.SendAsync(blockReq)).StatusCode);

        var verifyResponse = await _client.GetAsync($"/api/auth/verify-email?token={Uri.EscapeDataString(verificationToken)}");
        Assert.Equal(HttpStatusCode.OK, verifyResponse.StatusCode);

        var users = await GetUsersAsync(admin.Token);
        Assert.Equal("Blocked", users.Single(u => u.Id == target.User.Id).Status);
    }

    [Fact]
    public async Task BlockSelf_NextRequestReturnsUnauthorizedAndLoginIsDenied()
    {
        var auth = await RegisterAsync("Alice", "alice@example.com");

        using var blockReq = CreateAuthorizedRequest(
            HttpMethod.Post,
            "/api/users/block",
            auth.Token,
            new { ids = new[] { auth.User.Id } });
        Assert.Equal(HttpStatusCode.OK, (await _client.SendAsync(blockReq)).StatusCode);

        using var getReq = CreateAuthorizedRequest(HttpMethod.Get, "/api/users", auth.Token);
        Assert.Equal(HttpStatusCode.Unauthorized, (await _client.SendAsync(getReq)).StatusCode);

        var loginResponse = await _client.PostAsJsonAsync(
            "/api/auth/login",
            new { email = "alice@example.com", password = "1" });
        Assert.Equal(HttpStatusCode.Unauthorized, loginResponse.StatusCode);
    }

    [Fact]
    public async Task UnblockUsers_RestoresActiveAndUnverified()
    {
        var admin = await RegisterAsync("Admin", "admin@example.com");
        var verified = await RegisterAsync("Verified", "verified@example.com");
        var unverified = await RegisterAsync("Unverified", "unverified@example.com");

        var verifiedEmail = await factory.EmailSender.WaitForEmailAsync("verified@example.com", TimeSpan.FromSeconds(5));
        string token = InMemoryEmailSender.ExtractVerificationToken(verifiedEmail.HtmlBody);
        Assert.Equal(HttpStatusCode.OK, (await _client.GetAsync($"/api/auth/verify-email?token={Uri.EscapeDataString(token)}")).StatusCode);

        using var blockReq = CreateAuthorizedRequest(
            HttpMethod.Post,
            "/api/users/block",
            admin.Token,
            new { ids = new[] { verified.User.Id, unverified.User.Id } });
        Assert.Equal(HttpStatusCode.OK, (await _client.SendAsync(blockReq)).StatusCode);

        using var unblockReq = CreateAuthorizedRequest(
            HttpMethod.Post,
            "/api/users/unblock",
            admin.Token,
            new { ids = new[] { verified.User.Id, unverified.User.Id } });
        Assert.Equal(HttpStatusCode.OK, (await _client.SendAsync(unblockReq)).StatusCode);

        var users = await GetUsersAsync(admin.Token);
        Assert.Equal("Active", users.Single(u => u.Id == verified.User.Id).Status);
        Assert.Equal("Unverified", users.Single(u => u.Id == unverified.User.Id).Status);
    }

    [Fact]
    public async Task DeleteSelf_NextRequestReturnsUnauthorizedAndAllowsReRegister()
    {
        var auth = await RegisterAsync("Alice", "alice@example.com");

        using var deleteReq = CreateAuthorizedRequest(
            HttpMethod.Post,
            "/api/users/delete",
            auth.Token,
            new { ids = new[] { auth.User.Id } });
        Assert.Equal(HttpStatusCode.OK, (await _client.SendAsync(deleteReq)).StatusCode);

        using var getReq = CreateAuthorizedRequest(HttpMethod.Get, "/api/users", auth.Token);
        Assert.Equal(HttpStatusCode.Unauthorized, (await _client.SendAsync(getReq)).StatusCode);

        var reRegistered = await RegisterAsync("Alice Again", "alice@example.com", "2");
        Assert.NotEqual(auth.User.Id, reRegistered.User.Id);
    }

    [Fact]
    public async Task DeleteUnverified_RemovesOnlyUnverifiedUsers()
    {
        var verified = await RegisterAsync("Verified", "verified@example.com");
        var unverified = await RegisterAsync("Unverified", "unverified@example.com");
        var blocked = await RegisterAsync("Blocked", "blocked@example.com");

        var verifiedEmail = await factory.EmailSender.WaitForEmailAsync("verified@example.com", TimeSpan.FromSeconds(5));
        string token = InMemoryEmailSender.ExtractVerificationToken(verifiedEmail.HtmlBody);
        Assert.Equal(HttpStatusCode.OK, (await _client.GetAsync($"/api/auth/verify-email?token={Uri.EscapeDataString(token)}")).StatusCode);

        using var blockReq = CreateAuthorizedRequest(
            HttpMethod.Post,
            "/api/users/block",
            verified.Token,
            new { ids = new[] { blocked.User.Id } });
        Assert.Equal(HttpStatusCode.OK, (await _client.SendAsync(blockReq)).StatusCode);

        using var deleteUnverifiedReq = CreateAuthorizedRequest(HttpMethod.Delete, "/api/users/unverified", verified.Token);
        Assert.Equal(HttpStatusCode.OK, (await _client.SendAsync(deleteUnverifiedReq)).StatusCode);

        var users = await GetUsersAsync(verified.Token);
        Assert.DoesNotContain(users, u => u.Id == unverified.User.Id);
        Assert.Contains(users, u => u.Id == verified.User.Id);
        Assert.Contains(users, u => u.Id == blocked.User.Id);
    }
}
