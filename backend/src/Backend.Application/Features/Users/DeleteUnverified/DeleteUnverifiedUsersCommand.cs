using MediatR;

namespace Backend.Application.Features.Users.DeleteUnverified;

public sealed record DeleteUnverifiedUsersCommand : IRequest<int>;