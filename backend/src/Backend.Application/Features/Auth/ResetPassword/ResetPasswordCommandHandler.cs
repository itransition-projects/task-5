using Backend.Application.Common.Interfaces;
using Backend.Application.Common.Security;
using MediatR;

namespace Backend.Application.Features.Auth.ResetPassword;

public sealed class ResetPasswordCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher) : IRequestHandler<ResetPasswordCommand, bool>
{
    public async Task<bool> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        string tokenHash = TokenHasher.Sha256(request.Token);
        var user = await userRepository.GetByPasswordResetTokenHashAsync(tokenHash, cancellationToken);

        if (user is null)
            return false;

        string newPasswordHash = passwordHasher.Hash(request.NewPassword);

        if (!user.ResetPassword(newPasswordHash, DateTime.UtcNow))
            return false;

        await userRepository.UpdateAsync(user, cancellationToken);
        return true;
    }
}