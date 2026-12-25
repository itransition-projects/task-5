using Backend.Application.Common.Interfaces;
using MediatR;

namespace Backend.Application.Features.Users.UnblockUsers;

public sealed class UnblockUsersCommandHandler(IUserRepository userRepository)
    : IRequestHandler<UnblockUsersCommand, int>
{
    public Task<int> Handle(UnblockUsersCommand request, CancellationToken cancellationToken) =>
        userRepository.UnblockByIdsAsync(request.Ids, cancellationToken);
}