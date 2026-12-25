using MediatR;

public sealed record VerifyEmailCommand(string Token) : IRequest<bool>;