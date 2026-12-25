using Backend.Application.Common.Interfaces;

namespace Backend.Infrastructure.Email;

public sealed class PasswordResetUrlProvider(EmailOptions options) : IPasswordResetUrlProvider
{
    public string BuildPasswordResetLink(string token)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);
        string baseUrl = options.PasswordResetBaseUrl.TrimEnd('?', '&');
        char separator = baseUrl.Contains('?') ? '&' : '?';
        return $"{baseUrl}{separator}token={Uri.EscapeDataString(token)}";
    }
}
