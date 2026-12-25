namespace Backend.Application.Common.Models;

public sealed record UserDto(
    Guid Id,
    string Name,
    string Email,
    string Status,
    DateTime CreatedAt,
    DateTime? LastLoginAt,
    string? JobTitle,
    string? Company);