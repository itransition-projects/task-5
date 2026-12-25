using System.Net;
using System.Security.Cryptography;
using Backend.Application.Common.Interfaces;
using Backend.Application.Common.Models;
using Backend.Application.Common.Security;
using Backend.Domain.Enums;
using MediatR;

namespace Backend.Application.Features.Auth.ForgotPassword;

public sealed class ForgotPasswordCommandHandler(
    IUserRepository userRepository,
    IEmailQueue emailQueue,
    IPasswordResetUrlProvider passwordResetUrlProvider) : IRequestHandler<ForgotPasswordCommand>
{
    private static readonly TimeSpan TokenLifetime = TimeSpan.FromMinutes(30);

    public async Task Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByEmailAsync(request.Email, cancellationToken);

        if (user is null || user.Status == UserStatus.Blocked)
            return;

        string rawToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        string tokenHash = TokenHasher.Sha256(rawToken);

        user.SetPasswordResetToken(tokenHash, DateTime.UtcNow.Add(TokenLifetime));
        await userRepository.UpdateAsync(user, cancellationToken);

        string resetLink = passwordResetUrlProvider.BuildPasswordResetLink(rawToken);

        await emailQueue.EnqueueAsync(
            new EmailMessage(
                user.Email,
                "Reset your password",
                $"""
                <p>Hello, {WebUtility.HtmlEncode(user.Name)}!</p>
                <p>Click the link below to reset your password (valid for 30 minutes):</p>
                <p><a href="{resetLink}">Reset password</a></p>
                <p>If you did not request this, you can safely ignore this email.</p>
                """),
            cancellationToken);
    }
}