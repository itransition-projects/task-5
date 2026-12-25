using Backend.Application.Common.Exceptions;
using Backend.Application.Common.Interfaces;
using Backend.Application.Common.Models;
using Backend.Domain.Entities;
using Backend.Domain.Enums;
using Mapster;
using MapsterMapper;

namespace Backend.Tests.Fakes;

internal sealed class FakeUserRepository : IUserRepository
{
    public List<User> Users { get; } = [];
    public string? LastSortBy { get; private set; }
    public bool? LastDescending { get; private set; }

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(Users.FirstOrDefault(u => u.Id == id));

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        string normalized = email.Trim().ToLowerInvariant();
        return Task.FromResult(Users.FirstOrDefault(u => u.Email.Equals(normalized, StringComparison.OrdinalIgnoreCase)));
    }

    public Task<User?> GetByVerificationTokenAsync(string token, CancellationToken cancellationToken = default) =>
        Task.FromResult(Users.FirstOrDefault(u => u.EmailVerificationToken == token));

    public Task<User?> GetByPasswordResetTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default) =>
        Task.FromResult(Users.FirstOrDefault(u => u.PasswordResetTokenHash == tokenHash));

    public Task<IReadOnlyList<User>> GetAllAsync(
        string? sortBy = null,
        bool descending = true,
        CancellationToken cancellationToken = default)
    {
        LastSortBy = sortBy;
        LastDescending = descending;
        return Task.FromResult<IReadOnlyList<User>>(Users.ToList());
    }

    public Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        if (Users.Any(u => u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
            throw new DuplicateEmailException(user.Email);

        Users.Add(user);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(User user, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;

    public Task<int> BlockByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default)
    {
        var targets = Users.Where(u => ids.Contains(u.Id)).ToList();
        foreach (var user in targets)
            user.Block();

        return Task.FromResult(targets.Count);
    }

    public Task<int> UnblockByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default)
    {
        var targets = Users.Where(u => ids.Contains(u.Id) && u.Status == UserStatus.Blocked).ToList();
        foreach (var user in targets)
            user.Unblock();

        return Task.FromResult(targets.Count);
    }

    public Task<int> DeleteByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default) =>
        Task.FromResult(Users.RemoveAll(u => ids.Contains(u.Id)));

    public Task<int> DeleteUnverifiedAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(Users.RemoveAll(u => u.Status == UserStatus.Unverified));
}

internal sealed class FakePasswordHasher : IPasswordHasher
{
    public string Hash(string password) => $"hashed:{password}";

    public bool Verify(string password, string storedHash) => storedHash == $"hashed:{password}";
}

internal sealed class FakeJwtTokenGenerator : IJwtTokenGenerator
{
    public string GenerateToken(User user) => $"jwt:{user.Id}:{user.Email}";
}

internal sealed class FakeEmailQueue : IEmailQueue
{
    public List<EmailMessage> Messages { get; } = [];

    public ValueTask EnqueueAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        Messages.Add(message);
        return ValueTask.CompletedTask;
    }
}

internal sealed class FakeVerificationUrlProvider : IVerificationUrlProvider
{
    public string BuildVerificationLink(string token) =>
        $"https://test.local/api/auth/verify-email?token={Uri.EscapeDataString(token)}";
}

internal static class TestMapperFactory
{
    public static IMapper Create()
    {
        var config = new TypeAdapterConfig();
        config.NewConfig<User, UserDto>()
            .Map(dest => dest.Status, src => src.Status.ToString());
        return new Mapper(config);
    }
}
