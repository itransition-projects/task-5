using Backend.Application.Features.Users.BlockUsers;
using Backend.Application.Features.Users.DeleteUnverified;
using Backend.Application.Features.Users.DeleteUsers;
using Backend.Application.Features.Users.GetUsers;
using Backend.Application.Features.Users.UnblockUsers;
using Backend.Domain.Entities;
using Backend.Domain.Enums;
using Backend.Tests.Fakes;

namespace Backend.Tests.Application;

public sealed class UserHandlersTests
{
    private readonly FakeUserRepository _repository = new();

    private async Task<User> SeedUserAsync(string name, string email, string? token = "tok", bool verify = false, bool block = false)
    {
        var user = User.Register(name, email, "hash", token ?? "temp", DateTime.UtcNow);
        if (verify)
            user.VerifyEmail();
        if (block)
            user.Block();

        await _repository.AddAsync(user);
        return user;
    }

    [Fact]
    public async Task GetUsers_MapsUsersAndForwardsSorting()
    {
        var user = await SeedUserAsync("Alice", "alice@example.com", verify: true);
        var handler = new GetUsersQueryHandler(_repository, TestMapperFactory.Create());

        var result = await handler.Handle(new GetUsersQuery("name", false), CancellationToken.None);

        Assert.Equal("name", _repository.LastSortBy);
        Assert.False(_repository.LastDescending);
        var dto = Assert.Single(result);
        Assert.Equal(user.Id, dto.Id);
        Assert.Equal("Active", dto.Status);
    }

    [Fact]
    public async Task BlockUsers_BlocksSelectedUsersAndReturnsCount()
    {
        var u1 = await SeedUserAsync("A", "a@example.com", verify: true);
        var u2 = await SeedUserAsync("B", "b@example.com");
        var handler = new BlockUsersCommandHandler(_repository);

        int affected = await handler.Handle(new BlockUsersCommand([u1.Id]), CancellationToken.None);

        Assert.Equal(1, affected);
        Assert.Equal(UserStatus.Blocked, u1.Status);
        Assert.Equal(UserStatus.Unverified, u2.Status);
    }

    [Fact]
    public async Task UnblockUsers_RestoresActiveAndUnverifiedBasedOnToken()
    {
        var verifiedBlocked = await SeedUserAsync("A", "a@example.com", verify: true, block: true);
        var unverifiedBlocked = await SeedUserAsync("B", "b@example.com", block: true);
        var active = await SeedUserAsync("C", "c@example.com", verify: true);
        var handler = new UnblockUsersCommandHandler(_repository);

        int affected = await handler.Handle(
            new UnblockUsersCommand([verifiedBlocked.Id, unverifiedBlocked.Id, active.Id]),
            CancellationToken.None);

        Assert.Equal(2, affected);
        Assert.Equal(UserStatus.Active, verifiedBlocked.Status);
        Assert.Equal(UserStatus.Unverified, unverifiedBlocked.Status);
        Assert.Equal(UserStatus.Active, active.Status);
    }

    [Fact]
    public async Task DeleteUsers_DeletesSelectedUsersAndReturnsCount()
    {
        var u1 = await SeedUserAsync("A", "a@example.com", verify: true);
        var u2 = await SeedUserAsync("B", "b@example.com");
        var handler = new DeleteUsersCommandHandler(_repository);

        int affected = await handler.Handle(new DeleteUsersCommand([u1.Id]), CancellationToken.None);

        Assert.Equal(1, affected);
        Assert.Single(_repository.Users);
        Assert.Equal(u2.Id, _repository.Users[0].Id);
    }

    [Fact]
    public async Task DeleteUnverified_DeletesOnlyUnverifiedUsers()
    {
        var unverified = await SeedUserAsync("A", "a@example.com");
        var active = await SeedUserAsync("B", "b@example.com", verify: true);
        var blocked = await SeedUserAsync("C", "c@example.com", block: true);
        var handler = new DeleteUnverifiedUsersCommandHandler(_repository);

        int affected = await handler.Handle(new DeleteUnverifiedUsersCommand(), CancellationToken.None);

        Assert.Equal(1, affected);
        Assert.DoesNotContain(_repository.Users, u => u.Id == unverified.Id);
        Assert.Contains(_repository.Users, u => u.Id == active.Id);
        Assert.Contains(_repository.Users, u => u.Id == blocked.Id);
    }
}
