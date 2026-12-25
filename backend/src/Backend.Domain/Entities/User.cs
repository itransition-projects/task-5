using Backend.Domain.Enums;

namespace Backend.Domain.Entities;

public class User
{
    public static readonly TimeSpan VerificationResendCooldown = TimeSpan.FromSeconds(30);

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public UserStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? LastLoginAt { get; private set; }
    public string? EmailVerificationToken { get; private set; }
    public DateTime? EmailVerificationSentAt { get; private set; }
    public string? PasswordResetTokenHash { get; private set; }
    public DateTime? PasswordResetTokenExpiresAt { get; private set; }
    public string? JobTitle { get; private set; }
    public string? Company { get; private set; }

    private User() {}

    public static User Register(
        string name,
        string email,
        string passwordHash,
        string verificationToken,
        DateTime utcNow,
        string? jobTitle = null,
        string? company = null
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);
        ArgumentException.ThrowIfNullOrWhiteSpace(verificationToken);

        return new User
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHash,
            Status = UserStatus.Unverified,
            CreatedAt = utcNow,
            LastLoginAt = null,
            EmailVerificationToken = verificationToken,
            EmailVerificationSentAt = utcNow,
            JobTitle = NormalizeOptional(jobTitle),
            Company = NormalizeOptional(company)
        };
    }

    public void VerifyEmail()
    {
        if (Status == UserStatus.Unverified)
        {
            Status = UserStatus.Active;
        }
        
        EmailVerificationToken = null;
        EmailVerificationSentAt = null;
    }

    public int GetVerificationResendRetryAfterSeconds(DateTime utcNow)
    {
        if (EmailVerificationSentAt is null)
            return 0;

        var remaining = VerificationResendCooldown - (utcNow - EmailVerificationSentAt.Value);
        return remaining > TimeSpan.Zero ? (int)Math.Ceiling(remaining.TotalSeconds) : 0;
    }

    public void RefreshVerificationToken(string newToken, DateTime utcNow)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newToken);

        EmailVerificationToken = newToken;
        EmailVerificationSentAt = utcNow;
    }

    public void Block()
    {
        Status = UserStatus.Blocked;
    }

    public void Unblock()
    {
        if (Status == UserStatus.Blocked)
        {
            Status = EmailVerificationToken is null ? UserStatus.Active : UserStatus.Unverified;
        }
    }
    
    public void RecordLogin(DateTime utcNow) 
    {
        LastLoginAt = utcNow;
    }

    public void SetPasswordResetToken(string tokenHash, DateTime expiresAtUtc)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);

        PasswordResetTokenHash = tokenHash;
        PasswordResetTokenExpiresAt = expiresAtUtc;
    }

    public bool ResetPassword(string newPasswordHash, DateTime utcNow)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newPasswordHash);

        if (Status == UserStatus.Blocked ||
            PasswordResetTokenHash is null ||
            PasswordResetTokenExpiresAt is null ||
            PasswordResetTokenExpiresAt < utcNow)
        {
            return false;
        }

        PasswordHash = newPasswordHash;
        PasswordResetTokenHash = null;
        PasswordResetTokenExpiresAt = null;
        return true;
    }
    
    public void UpdateProfile(string name, string? jobTitle, string? company)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
        JobTitle = NormalizeOptional(jobTitle);
        Company = NormalizeOptional(company);
    }

    public bool CanLogin() => Status != UserStatus.Blocked;

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}