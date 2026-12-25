using System.Net;
using System.Security.Cryptography;
using Backend.Application.Common.Interfaces;
using Backend.Application.Common.Models;
using Backend.Domain.Entities;
using MapsterMapper;
using MediatR;

namespace Backend.Application.Features.Auth.Register;

public sealed class RegisterCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator jwtTokenGenerator,
    IEmailQueue emailQueue,
    IVerificationUrlProvider verificationUrlProvider,
    IMapper mapper) : IRequestHandler<RegisterCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        string passwordHash = passwordHasher.Hash(request.Password);
        string verificationToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        DateTime utcNow = DateTime.UtcNow;

        var user = User.Register(
            request.Name,
            request.Email,
            passwordHash,
            verificationToken,
            utcNow,
            request.JobTitle,
            request.Company);

        user.RecordLogin(utcNow);

        await userRepository.AddAsync(user, cancellationToken);

        string verificationLink = verificationUrlProvider.BuildVerificationLink(verificationToken);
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

        string token = jwtTokenGenerator.GenerateToken(user);
        return new AuthResponse(token, mapper.Map<UserDto>(user));
    }
}