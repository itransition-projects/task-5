using Backend.Domain.Entities;
using Backend.Domain.Enums;

namespace Backend.Tests.Domain;

public sealed class UserTests
{
    private static readonly DateTime Now = new(2026, 12, 24, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Register_NormalizesFieldsAndSetsUnverifiedStatus()
    {
        var user = User.Register("  Alice  ", "  ALICE@Example.COM ", "hash", "tok-1", Now);

        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Equal("Alice", user.Name);
        Assert.Equal("alice@example.com", user.Email);
        Assert.Equal("hash", user.PasswordHash);
        Assert.Equal(UserStatus.Unverified, user.Status);
        Assert.Equal(Now, user.CreatedAt);
        Assert.Null(user.LastLoginAt);
        Assert.Equal("tok-1", user.EmailVerificationToken);
    }

    [Theory]
    [InlineData("", "a@b.com", "hash", "tok")]
    [InlineData("   ", "a@b.com", "hash", "tok")]
    [InlineData("Alice", "", "hash", "tok")]
    [InlineData("Alice", "a@b.com", "", "tok")]
    [InlineData("Alice", "a@b.com", "hash", "")]
    public void Register_ThrowsOnMissingRequiredValues(
        string name,
        string email,
        string passwordHash,
        string verificationToken)
    {
        Assert.Throws<ArgumentException>(() =>
            User.Register(name, email, passwordHash, verificationToken, Now));
    }

    [Fact]
    public void VerifyEmail_ChangesUnverifiedToActiveAndClearsToken()
    {
        var user = User.Register("Alice", "alice@example.com", "hash", "tok-1", Now);

        user.VerifyEmail();

        Assert.Equal(UserStatus.Active, user.Status);
        Assert.Null(user.EmailVerificationToken);
    }

    [Fact]
    public void VerifyEmail_KeepsBlockedStatusAndClearsToken()
    {
        var user = User.Register("Alice", "alice@example.com", "hash", "tok-1", Now);
        user.Block();

        user.VerifyEmail();

        Assert.Equal(UserStatus.Blocked, user.Status);
        Assert.Null(user.EmailVerificationToken);
    }

    [Fact]
    public void VerifyEmail_KeepsActiveStatus()
    {
        var user = User.Register("Alice", "alice@example.com", "hash", "tok-1", Now);
        user.VerifyEmail();

        user.VerifyEmail();

        Assert.Equal(UserStatus.Active, user.Status);
        Assert.Null(user.EmailVerificationToken);
    }

    [Fact]
    public void Block_SetsBlockedFromUnverifiedAndActive()
    {
        var unverified = User.Register("A", "a@example.com", "hash", "t1", Now);
        var active = User.Register("B", "b@example.com", "hash", "t2", Now);
        active.VerifyEmail();

        unverified.Block();
        active.Block();

        Assert.Equal(UserStatus.Blocked, unverified.Status);
        Assert.Equal(UserStatus.Blocked, active.Status);
    }

    [Fact]
    public void Unblock_RestoresActiveWhenVerificationTokenIsNull()
    {
        var user = User.Register("Alice", "alice@example.com", "hash", "tok-1", Now);
        user.VerifyEmail();
        user.Block();

        user.Unblock();

        Assert.Equal(UserStatus.Active, user.Status);
    }

    [Fact]
    public void Unblock_RestoresUnverifiedWhenVerificationTokenExists()
    {
        var user = User.Register("Alice", "alice@example.com", "hash", "tok-1", Now);
        user.Block();

        user.Unblock();

        Assert.Equal(UserStatus.Unverified, user.Status);
    }

    [Fact]
    public void Unblock_DoesNotChangeNonBlockedStatuses()
    {
        var unverified = User.Register("A", "a@example.com", "hash", "t1", Now);
        var active = User.Register("B", "b@example.com", "hash", "t2", Now);
        active.VerifyEmail();

        unverified.Unblock();
        active.Unblock();

        Assert.Equal(UserStatus.Unverified, unverified.Status);
        Assert.Equal(UserStatus.Active, active.Status);
    }

    [Fact]
    public void RecordLogin_UpdatesLastLoginAt()
    {
        var user = User.Register("Alice", "alice@example.com", "hash", "tok-1", Now);
        var loginTime = Now.AddMinutes(5);

        user.RecordLogin(loginTime);

        Assert.Equal(loginTime, user.LastLoginAt);
    }

    [Fact]
    public void CanLogin_AllowsUnverifiedAndActiveAndDeniesBlocked()
    {
        var user = User.Register("Alice", "alice@example.com", "hash", "tok-1", Now);
        Assert.True(user.CanLogin());

        user.VerifyEmail();
        Assert.True(user.CanLogin());

        user.Block();
        Assert.False(user.CanLogin());
    }
}
