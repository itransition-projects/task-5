using Backend.Application.Common.Interfaces;
using MediatR;

namespace Backend.Application.Features.Users.DeleteUsers;

public sealed class DeleteUsersCommandHandler(IUserRepository userRepository)
    : IRequestHandler<DeleteUsersCommand, int>
{
    public Task<int> Handle(DeleteUsersCommand request, CancellationToken cancellationToken) =>
        userRepository.DeleteByIdsAsync(request.Ids, cancellationToken);
}