using MediatR;

namespace Backend.Application.Features.Auth.ResendVerification;

public sealed record ResendVerificationCommand(Guid UserId) : IRequest<ResendVerificationResult>;

public sealed record ResendVerificationResult(
    bool Sent,
    bool AlreadyVerified,
    int RetryAfterSeconds,
    string Message);
