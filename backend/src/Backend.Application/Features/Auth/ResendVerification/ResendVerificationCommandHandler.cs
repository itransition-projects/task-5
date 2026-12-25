using System.Net;
using System.Security.Cryptography;
using Backend.Application.Common.Interfaces;
using Backend.Application.Common.Models;
using Backend.Domain.Enums;
using MediatR;

namespace Backend.Application.Features.Auth.ResendVerification;

public sealed class ResendVerificationCommandHandler(
    IUserRepository userRepository,
    IEmailQueue emailQueue,
    IVerificationUrlProvider verificationUrlProvider)
    : IRequestHandler<ResendVerificationCommand, ResendVerificationResult>
{
    public async Task<ResendVerificationResult> Handle(
        ResendVerificationCommand request,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
            throw new UnauthorizedAccessException("Account no longer exists.");

        if (user.Status == UserStatus.Blocked)
            throw new UnauthorizedAccessException("Your account is blocked.");

        if (user.Status == UserStatus.Active)
            return new ResendVerificationResult(false, true, 0, "Email is already verified.");

        DateTime utcNow = DateTime.UtcNow;
        int retryAfter = user.GetVerificationResendRetryAfterSeconds(utcNow);
        if (retryAfter > 0)
        {
            return new ResendVerificationResult(
                false,
                false,
                retryAfter,
                $"Please wait {retryAfter} second(s) before requesting another email.");
        }

        string newToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        user.RefreshVerificationToken(newToken, utcNow);
        await userRepository.UpdateAsync(user, cancellationToken);

        string verificationLink = verificationUrlProvider.BuildVerificationLink(newToken);
        await emailQueue.EnqueueAsync(
            new EmailMessage(
                user.Email,
                "Confirm your email",
                $"""
                <p>Hello, {WebUtility.HtmlEncode(user.Name)}!</p>
                <p>Please confirm your email by clicking the link below:</p>
                <p><a href="{verificationLink}">Confirm email</a></p>
                """),
            cancellationToken);

        return new ResendVerificationResult(
            true,
            false,
            (int)Domain.Entities.User.VerificationResendCooldown.TotalSeconds,
            "Confirmation email sent. Please check your inbox.");
    }
}
