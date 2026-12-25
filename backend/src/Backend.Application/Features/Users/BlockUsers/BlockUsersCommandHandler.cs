using Backend.Application.Common.Interfaces;
using MediatR;

namespace Backend.Application.Features.Users.BlockUsers;

public class BlockUsersCommandHandler(IUserRepository userRepository) : IRequestHandler<BlockUsersCommand, int>
{
    public Task<int> Handle(BlockUsersCommand request, CancellationToken cancellationToken) =>
        userRepository.BlockByIdsAsync(request.Ids, cancellationToken);
}