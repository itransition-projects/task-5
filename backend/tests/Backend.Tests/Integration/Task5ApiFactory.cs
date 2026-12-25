using System.Collections.Concurrent;
using System.Web;
using Backend.Application.Common.Interfaces;
using Backend.Application.Common.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql;

namespace Backend.Tests.Integration;

public sealed class InMemoryEmailSender : IEmailSender
{
    private readonly ConcurrentQueue<EmailMessage> _sent = new();

    public IReadOnlyCollection<EmailMessage> Sent => _sent.ToArray();

    public Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        _sent.Enqueue(message);
        return Task.CompletedTask;
    }

    public async Task<EmailMessage> WaitForEmailAsync(string recipient, TimeSpan timeout)
    {
        var deadline = DateTime.UtcNow + timeout;
        while (DateTime.UtcNow < deadline)
        {
            var match = _sent.FirstOrDefault(m =>
                m.To.Equals(recipient, StringComparison.OrdinalIgnoreCase));

            if (match is not null)
                return match;

            await Task.Delay(25);
        }

        throw new TimeoutException($"Email to {recipient} was not sent within {timeout}.");
    }

    public void Clear()
    {
        while (_sent.TryDequeue(out _))
        {
        }
    }

    public static string ExtractVerificationToken(string htmlBody)
    {
        const string marker = "token=";
        int start = htmlBody.IndexOf(marker, StringComparison.Ordinal);
        if (start < 0)
            throw new InvalidOperationException("Verification token not found in email body.");

        start += marker.Length;
        int end = htmlBody.IndexOfAny(['"', '&', '<'], start);
        string raw = end < 0 ? htmlBody[start..] : htmlBody[start..end];
        return HttpUtility.UrlDecode(raw);
    }
}

public sealed class Task5ApiFactory : WebApplicationFactory<Program>
{
    public const string TestConnectionString =
        "Host=localhost;Port=55432;Database=task5_test_db;Username=postgres;Password=super2015";

    public InMemoryEmailSender EmailSender { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.UseSetting("ConnectionStrings:DefaultConnection", TestConnectionString);
        builder.UseSetting("Jwt:Secret", "IntegrationTestSecretKeyMustBeAtLeast32CharsLong!");
        builder.UseSetting("Jwt:Issuer", "Task5TestBackend");
        builder.UseSetting("Jwt:Audience", "Task5TestFrontend");
        builder.UseSetting("Jwt:ExpiryMinutes", "60");
        builder.UseSetting("Email:SmtpHost", "localhost");
        builder.UseSetting("Email:SmtpPort", "587");
        builder.UseSetting("Email:Username", "test");
        builder.UseSetting("Email:Password", "test");
        builder.UseSetting("Email:FromEmail", "test@example.com");
        builder.UseSetting("Email:FromName", "Task 5 Test");
        builder.UseSetting("Email:VerificationBaseUrl", "https://localhost:7210/api/auth/verify-email");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IEmailSender>();
            services.AddSingleton<IEmailSender>(EmailSender);
        });
    }

    public async Task ResetDatabaseAsync()
    {
        EmailSender.Clear();
        await using var conn = new NpgsqlConnection(TestConnectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("TRUNCATE TABLE users;", conn);
        await cmd.ExecuteNonQueryAsync();
    }
}
