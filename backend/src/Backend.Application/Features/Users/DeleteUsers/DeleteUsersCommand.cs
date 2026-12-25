using MediatR;

namespace Backend.Application.Features.Users.DeleteUsers;

public sealed record DeleteUsersCommand(IReadOnlyCollection<Guid> Ids) : IRequest<int>;