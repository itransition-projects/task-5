namespace Backend.Application.Common.Exceptions;

public sealed class DuplicateEmailException(string email)
    : Exception($"User with email '{email}' already exists.");