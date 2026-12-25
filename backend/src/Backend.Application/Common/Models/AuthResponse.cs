namespace Backend.Application.Common.Models;

public sealed record AuthResponse(string Token, UserDto User);