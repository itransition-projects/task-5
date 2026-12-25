using Backend.Application.Common.Models;
using MediatR;

public sealed record LoginCommand(string Email, string Password) : IRequest<AuthResponse>;