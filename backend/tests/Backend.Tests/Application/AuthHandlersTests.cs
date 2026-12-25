using Backend.Application.Common.Exceptions;
using Backend.Application.Features.Auth.Login;
using Backend.Application.Features.Auth.Register;
using Backend.Application.Features.Auth.VerifyEmail;
using Backend.Domain.Entities;
using Backend.Domain.Enums;
using Backend.Tests.Fakes;

namespace Backend.Tests.Application;

public sealed class AuthHandlersTests
{
    private readonly FakeUserRepository _repository = new();
    private readonly FakePasswordHasher _passwordHasher = new();
    private readonly FakeJwtTokenGenerator _jwtGenerator = new();
    private readonly FakeEmailQueue _emailQueue = new();
    private readonly FakeVerificationUrlProvider _urlProvider = new();

    private RegisterCommandHandler CreateRegisterHandler() =>
        new(_repository, _passwordHasher, _jwtGenerator, _emailQueue, _urlProvider, TestMapperFactory.Create());

    private LoginCommandHandler CreateLoginHandler() =>
        new(_repository, _passwordHasher, _jwtGenerator, TestMapperFactory.Create());

    private VerifyEmailCommandHandler CreateVerifyEmailHandler() =>
        new(_repository);

    [Fact]
    public async Task Register_CreatesUnverifiedUserEnqueuesEmailAndReturnsToken()
    {
        var handler = CreateRegisterHandler();

        var response = await handler.Handle(new RegisterCommand("  Alice  ", "ALICE@Example.com", "1"), CancellationToken.None);

        Assert.Single(_repository.Users);
        var saved = _repository.Users[0];
        Assert.Equal("Alice", saved.Name);
        Assert.Equal("alice@example.com", saved.Email);
        Assert.Equal(UserStatus.Unverified, saved.Status);
        Assert.NotNull(saved.EmailVerificationToken);
        Assert.Equal(_passwordHasher.Hash("1"), saved.PasswordHash);

        Assert.Equal(_jwtGenerator.GenerateToken(saved), response.Token);
        Assert.Equal(saved.Id, response.User.Id);
        Assert.Equal("Unverified", response.User.Status);

        Assert.Single(_emailQueue.Messages);
        var email = _emailQueue.Messages[0];
        Assert.Equal("alice@example.com", email.To);
        Assert.Contains(saved.EmailVerificationToken, email.HtmlBody);
    }

    [Fact]
    public async Task Register_ThrowsDuplicateEmailExceptionIgnoringCase()
    {
        var handler = CreateRegisterHandler();
        await handler.Handle(new RegisterCommand("Alice", "alice@example.com", "1"), CancellationToken.None);

        await Assert.ThrowsAsync<DuplicateEmailException>(() =>
            handler.Handle(new RegisterCommand("Alice 2", "ALICE@EXAMPLE.COM", "2"), CancellationToken.None));
    }

    [Fact]
    public async Task Login_AllowsUnverifiedUserAndRecordsLastLogin()
    {
        var user = User.Register("Alice", "alice@example.com", _passwordHasher.Hash("1"), "tok", DateTime.UtcNow);
        await _repository.AddAsync(user);
        var handler = CreateLoginHandler();

        var response = await handler.Handle(new LoginCommand("ALICE@example.com", "1"), CancellationToken.None);

        Assert.Equal(_jwtGenerator.GenerateToken(user), response.Token);
        Assert.Equal("Unverified", response.User.Status);
        Assert.NotNull(user.LastLoginAt);
    }

    [Fact]
    public async Task Login_ThrowsWhenPasswordIsWrong()
    {
        var user = User.Register("Alice", "alice@example.com", _passwordHasher.Hash("1"), "tok", DateTime.UtcNow);
        await _repository.AddAsync(user);
        var handler = CreateLoginHandler();

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.Handle(new LoginCommand("alice@example.com", "wrong"), CancellationToken.None));
    }

    [Fact]
    public async Task Login_ThrowsWhenUserDoesNotExist()
    {
        var handler = CreateLoginHandler();

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.Handle(new LoginCommand("missing@example.com", "1"), CancellationToken.None));
    }

    [Fact]
    public async Task Login_ThrowsWhenUserIsBlocked()
    {
        var user = User.Register("Alice", "alice@example.com", _passwordHasher.Hash("1"), "tok", DateTime.UtcNow);
        user.Block();
        await _repository.AddAsync(user);
        var handler = CreateLoginHandler();

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.Handle(new LoginCommand("alice@example.com", "1"), CancellationToken.None));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task VerifyEmail_ReturnsFalseForEmptyToken(string token)
    {
        var handler = CreateVerifyEmailHandler();

        bool result = await handler.Handle(new VerifyEmailCommand(token), CancellationToken.None);

        Assert.False(result);
    }

    [Fact]
    public async Task VerifyEmail_ReturnsFalseForUnknownToken()
    {
        var handler = CreateVerifyEmailHandler();

        bool result = await handler.Handle(new VerifyEmailCommand("unknown"), CancellationToken.None);

        Assert.False(result);
    }

    [Fact]
    public async Task VerifyEmail_ActivatesUnverifiedUser()
    {
        var user = User.Register("Alice", "alice@example.com", _passwordHasher.Hash("1"), "tok-1", DateTime.UtcNow);
        await _repository.AddAsync(user);
        var handler = CreateVerifyEmailHandler();

        bool result = await handler.Handle(new VerifyEmailCommand("tok-1"), CancellationToken.None);

        Assert.True(result);
        Assert.Equal(UserStatus.Active, user.Status);
        Assert.Null(user.EmailVerificationToken);
    }

    [Fact]
    public async Task VerifyEmail_KeepsBlockedUserBlocked()
    {
        var user = User.Register("Alice", "alice@example.com", _passwordHasher.Hash("1"), "tok-1", DateTime.UtcNow);
        user.Block();
        await _repository.AddAsync(user);
        var handler = CreateVerifyEmailHandler();

        bool result = await handler.Handle(new VerifyEmailCommand("tok-1"), CancellationToken.None);

        Assert.True(result);
        Assert.Equal(UserStatus.Blocked, user.Status);
        Assert.Null(user.EmailVerificationToken);
    }
}
