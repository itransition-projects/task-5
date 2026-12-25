using Backend.Application.Common.Interfaces;
using Backend.Application.Common.Models;
using MapsterMapper;
using MediatR;

namespace Backend.Application.Features.Auth.Login;

public sealed class LoginCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator jwtTokenGenerator,
    IMapper mapper) : IRequestHandler<LoginCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByEmailAsync(request.Email, cancellationToken);
        
        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password");

        if (!user.CanLogin())
            throw new UnauthorizedAccessException("Your account is blocked");
        
        user.RecordLogin(DateTime.UtcNow);
        await userRepository.UpdateAsync(user, cancellationToken);

        string token = jwtTokenGenerator.GenerateToken(user);
        return new AuthResponse(token, mapper.Map<UserDto>(user));
    }
}