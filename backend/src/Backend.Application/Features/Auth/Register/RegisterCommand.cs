using Backend.Application.Common.Models;
using MediatR;

namespace Backend.Application.Features.Auth.Register;

public sealed record RegisterCommand(
    string Name,
    string Email,
    string Password,
    string? JobTitle = null,
    string? Company = null) : IRequest<AuthResponse>;