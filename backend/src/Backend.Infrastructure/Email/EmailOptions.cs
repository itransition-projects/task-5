namespace Backend.Infrastructure.Email;

public class EmailOptions
{
    public const string SectionName = "Email";

    public string SmtpHost { get; init; } = string.Empty;
    public int SmtpPort { get; init; } = 587;
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string FromEmail { get; init; } = string.Empty;
    public string FromName { get; init; } = "Task 5 App";
    public string VerificationBaseUrl { get; init; } = string.Empty;
    public string PasswordResetBaseUrl { get; init; } = string.Empty;
}