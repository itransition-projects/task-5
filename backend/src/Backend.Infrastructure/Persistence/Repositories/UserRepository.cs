using System.Data;
using Backend.Application.Common.Exceptions;
using Backend.Application.Common.Interfaces;
using Backend.Domain.Entities;
using Backend.Domain.Enums;
using Dapper;
using Npgsql;

namespace Backend.Infrastructure.Persistence.Repositories;

public class UserRepository(IDbConnectionFactory connectionFactory) : IUserRepository
{
    private const string UserColumns =
        "id, name, email, password_hash, status, created_at, last_login_at, email_verification_token, email_verification_sent_at, password_reset_token_hash, password_reset_token_expires_at, job_title, company";

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        WithConnectionAsync(
            conn => conn.QuerySingleOrDefaultAsync<User>(
                new CommandDefinition(
                    $"SELECT {UserColumns} FROM users WHERE id = @Id;",
                    new { Id = id },
                    cancellationToken: cancellationToken
                )),
            cancellationToken
        );

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        WithConnectionAsync(
            conn => conn.QuerySingleOrDefaultAsync<User>(
                new CommandDefinition(
                    $"SELECT {UserColumns} FROM users WHERE LOWER(email) = LOWER(@Email);",
                    new { Email = email.Trim() },
                    cancellationToken: cancellationToken
                )),
            cancellationToken
        );

    public Task<User?> GetByVerificationTokenAsync(string token, CancellationToken cancellationToken = default) =>
        WithConnectionAsync(
            conn => conn.QuerySingleOrDefaultAsync<User>(
                new CommandDefinition(
                    $"SELECT {UserColumns} FROM users WHERE email_verification_token = @Token;",
                    new { Token = token  },
                    cancellationToken: cancellationToken
                )),
            cancellationToken
        );

    public Task<User?> GetByPasswordResetTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default) =>
        WithConnectionAsync(
            conn => conn.QuerySingleOrDefaultAsync<User>(
                new CommandDefinition(
                    $"SELECT {UserColumns} FROM users WHERE password_reset_token_hash = @TokenHash;",
                    new { TokenHash = tokenHash },
                    cancellationToken: cancellationToken
                )),
            cancellationToken
        );
    
    public async Task<IReadOnlyList<User>> GetAllAsync(
        string? sortBy = null,
        bool descending = true,
        CancellationToken cancellationToken = default)
    {
        string orderColumn = sortBy?.ToLowerInvariant() switch
        {
            "name" => "name",
            "email" => "email",
            "status" => "status",
            "created_at" => "created_at",
            "last_login_at" or _ => "last_login_at"
        };

        string direction = descending ? "DESC NULLS LAST" : "ASC NULLS FIRST";

        string sql = $"""
                      SELECT {UserColumns}
                      FROM users
                      ORDER BY {orderColumn} {direction}, created_at DESC;
                      """;

        var users = await WithConnectionAsync(
            conn => conn.QueryAsync<User>(
                new CommandDefinition(sql, cancellationToken: cancellationToken)),
            cancellationToken: cancellationToken);

        return users.AsList();
    }

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        try
        {
            await WithConnectionAsync(
                conn => conn.ExecuteAsync(
                    new CommandDefinition(
                        """
                        INSERT INTO users (id, name, email, password_hash, status, created_at, last_login_at, email_verification_token, email_verification_sent_at, job_title, company)
                        VALUES (@Id, @Name, @Email, @PasswordHash, @Status, @CreatedAt, @LastLoginAt, @EmailVerificationToken, @EmailVerificationSentAt, @JobTitle, @Company);
                        """,
                        new
                        {
                            user.Id,
                            user.Name,
                            user.Email,
                            user.PasswordHash,
                            Status = (short)user.Status,
                            user.CreatedAt,
                            user.LastLoginAt,
                            user.EmailVerificationToken,
                            user.EmailVerificationSentAt,
                            user.JobTitle,
                            user.Company
                        },
                        cancellationToken: cancellationToken
                    )),
                cancellationToken);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new DuplicateEmailException(user.Email);
        }
    }

    public Task UpdateAsync(User user, CancellationToken cancellationToken = default) =>
        WithConnectionAsync(
            conn => conn.ExecuteAsync(
                new CommandDefinition(
                    """
                    UPDATE users
                    SET name = @Name,
                        email = @Email,
                        password_hash = @PasswordHash,
                        status = @Status,
                        last_login_at = @LastLoginAt,
                        email_verification_token = @EmailVerificationToken,
                        email_verification_sent_at = @EmailVerificationSentAt,
                        password_reset_token_hash = @PasswordResetTokenHash,
                        password_reset_token_expires_at = @PasswordResetTokenExpiresAt,
                        job_title = @JobTitle,
                        company = @Company
                    WHERE id = @Id;
                    """,
                    new
                    {
                        user.Id,
                        user.Name,
                        user.Email,
                        user.PasswordHash,
                        Status = (short)user.Status,
                        user.LastLoginAt,
                        user.EmailVerificationToken,
                        user.EmailVerificationSentAt,
                        user.PasswordResetTokenHash,
                        user.PasswordResetTokenExpiresAt,
                        user.JobTitle,
                        user.Company
                    },
                    cancellationToken: cancellationToken
                )),
            cancellationToken
        );

    public Task<int> BlockByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
            return Task.FromResult(0);

        return WithConnectionAsync(
            conn => conn.ExecuteAsync(
                new CommandDefinition(
                    """
                    UPDATE users
                    SET status = @BlockedStatus
                    WHERE id = ANY(@Ids);
                    """,
                    new
                    {
                        BlockedStatus = (short)UserStatus.Blocked,
                        Ids = ids.ToArray()
                    },
                    cancellationToken: cancellationToken
                )),
            cancellationToken
        );
    }

    public Task<int> UnblockByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
            return Task.FromResult(0);

        return WithConnectionAsync(
            conn => conn.ExecuteAsync(
                new CommandDefinition(
                    """
                    UPDATE users
                    SET status = CASE
                        WHEN email_verification_token IS NULL THEN @ActiveStatus
                        ELSE @UnverifiedStatus
                    END
                    WHERE id = ANY(@Ids) AND status = @BlockedStatus;
                    """,
                    new
                    {
                        ActiveStatus = (short)UserStatus.Active,
                        UnverifiedStatus = (short)UserStatus.Unverified,
                        BlockedStatus = (short)UserStatus.Blocked,
                        Ids = ids.ToArray()
                    },
                    cancellationToken: cancellationToken
                )),
            cancellationToken
        );
    }

    public Task<int> DeleteByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
            return Task.FromResult(0);

        return WithConnectionAsync(
            conn => conn.ExecuteAsync(
                new CommandDefinition(
                    """
                    DELETE FROM users
                    WHERE id = ANY(@Ids);
                    """,
                    new { Ids = ids.ToArray() },
                    cancellationToken: cancellationToken
                )),
            cancellationToken
        );
    }

    public Task<int> DeleteUnverifiedAsync(CancellationToken cancellationToken = default) =>
        WithConnectionAsync(
            conn => conn.ExecuteAsync(
                new CommandDefinition(
                    """
                    DELETE FROM users
                    WHERE status = @UnverifiedStatus;
                    """,
                    new { UnverifiedStatus = (short)UserStatus.Unverified },
                    cancellationToken: cancellationToken
                )),
            cancellationToken
        );

    private async Task<T> WithConnectionAsync<T>(
        Func<IDbConnection, Task<T>> action,
        CancellationToken cancellationToken
    )
    {
        using var connection = await connectionFactory.CreateConnectionAsync(cancellationToken);
        return await action(connection);
    }
}