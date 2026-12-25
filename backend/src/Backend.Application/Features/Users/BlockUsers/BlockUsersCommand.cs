using MediatR;

namespace Backend.Application.Features.Users.BlockUsers;

public sealed record BlockUsersCommand(IReadOnlyCollection<Guid> Ids) : IRequest<int>;