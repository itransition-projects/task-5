using Backend.Application.Common.Interfaces;
using Backend.Application.Common.Models;
using MapsterMapper;
using MediatR;

namespace Backend.Application.Features.Users.GetUsers;

public sealed class GetUsersQueryHandler(IUserRepository userRepository, IMapper mapper)
    : IRequestHandler<GetUsersQuery, IReadOnlyList<UserDto>>
{
    public async Task<IReadOnlyList<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await userRepository.GetAllAsync(request.SortBy, request.Descending, cancellationToken);
        return mapper.Map<IReadOnlyList<UserDto>>(users);
    }
}