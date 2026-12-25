using Backend.Application.Common.Interfaces;

namespace Backend.Infrastructure.Email;

public sealed class VerificationUrlProvider(EmailOptions options) : IVerificationUrlProvider
{
    public string BuildVerificationLink(string token)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);
        string baseUrl = options.VerificationBaseUrl.TrimEnd('?', '&');
        char separator = baseUrl.Contains('?') ? '&' : '?';
        return $"{baseUrl}{separator}token={Uri.EscapeDataString(token)}";
    }
}
