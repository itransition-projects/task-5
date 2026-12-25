using MediatR;

namespace Backend.Application.Features.Users.UnblockUsers;

public sealed record UnblockUsersCommand(IReadOnlyCollection<Guid> Ids) : IRequest<int>;