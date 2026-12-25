using Backend.Application.Common.Interfaces;
using MediatR;

namespace Backend.Application.Features.Users.DeleteUnverified;

public sealed class DeleteUnverifiedUsersCommandHandler(IUserRepository userRepository)
    : IRequestHandler<DeleteUnverifiedUsersCommand, int>
{
    public Task<int> Handle(DeleteUnverifiedUsersCommand request, CancellationToken cancellationToken) =>
        userRepository.DeleteUnverifiedAsync(cancellationToken);
}