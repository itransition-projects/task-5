using Backend.Application.Common.Interfaces;
using MediatR;

namespace Backend.Application.Features.Auth.VerifyEmail;

public class VerifyEmailCommandHandler(IUserRepository userRepository)
: IRequestHandler<VerifyEmailCommand, bool>
{
    public async Task<bool> Handle(VerifyEmailCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Token))
            return false;

        var user = await userRepository.GetByVerificationTokenAsync(request.Token, cancellationToken);
        
        if (user is null) return false;
        
        user.VerifyEmail();
        await userRepository.UpdateAsync(user, cancellationToken);
        return true;
    }
}