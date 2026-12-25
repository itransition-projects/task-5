using Backend.Application.Common.Interfaces;
using Backend.Infrastructure.Email;
using Backend.Infrastructure.Persistence;
using Backend.Infrastructure.Persistence.Repositories;
using Backend.Infrastructure.Security;
using Dapper;
using Microsoft.Extensions.DependencyInjection;

namespace Backend.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString,
        JwtOptions jwtOptions,
        EmailOptions emailOptions)
    {
        ArgumentException.ThrowIfNullOrEmpty(connectionString);
        ArgumentException.ThrowIfNullOrWhiteSpace(jwtOptions.Secret);
        
        DefaultTypeMap.MatchNamesWithUnderscores = true;
        
        services.AddSingleton(jwtOptions);
        services.AddSingleton<IDbConnectionFactory>(_ => new 
            NpgsqlConnectionFactory(connectionString));
        services.AddSingleton<IPasswordHasher, Argon2PasswordHasher>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddSingleton(emailOptions);
        services.AddSingleton<IVerificationUrlProvider, VerificationUrlProvider>();
        services.AddSingleton<IPasswordResetUrlProvider, PasswordResetUrlProvider>();
        services.AddSingleton<ChannelEmailQueue>();
        services.AddSingleton<IEmailQueue>(sp => sp.GetRequiredService<ChannelEmailQueue>());
        services.AddScoped<IEmailSender, SmtpEmailSender>();
        services.AddHostedService<EmailBackgroundService>();
        return services;
    }
}