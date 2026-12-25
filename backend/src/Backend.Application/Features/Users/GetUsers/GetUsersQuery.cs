using Backend.Application.Common.Models;
using MediatR;

namespace Backend.Application.Features.Users.GetUsers;

public sealed record GetUsersQuery(string? SortBy = "last_login_at", bool Descending = true)
    : IRequest<IReadOnlyList<UserDto>>;