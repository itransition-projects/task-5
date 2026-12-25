using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Backend.Application.Common.Models;
using Backend.Application.Features.Auth.ForgotPassword;
using Backend.Application.Features.Auth.Register;
using Backend.Application.Features.Auth.ResendVerification;
using Backend.Application.Features.Auth.ResetPassword;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(ISender sender) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(
        [FromBody] RegisterCommand command,
        CancellationToken cancellationToken)
    {
        var response = await sender.Send(command, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(
        [FromBody] LoginCommand command,
        CancellationToken cancellationToken)
    {
        var response = await sender.Send(command, cancellationToken);
        return Ok(response);
    }

    [AllowAnonymous]
    [HttpGet("verify-email")]
    public async Task<IActionResult> VerifyEmail(
        [FromQuery] string token,
        CancellationToken cancellationToken)
    {
        bool verified = await sender.Send(new VerifyEmailCommand(token), cancellationToken);
        if (!verified)
            return BadRequest(new { message = "Invalid or expired verification token." });

        return Ok(new { message = "Email confirmed successfully." });
    }

    [AllowAnonymous]
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(
        [FromBody] ForgotPasswordCommand command,
        CancellationToken cancellationToken)
    {
        await sender.Send(command, cancellationToken);
        return Ok(new { message = "If an account with that email exists, a password reset link has been sent." });
    }

    [AllowAnonymous]
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(
        [FromBody] ResetPasswordCommand command,
        CancellationToken cancellationToken)
    {
        bool reset = await sender.Send(command, cancellationToken);
        if (!reset)
            return BadRequest(new { message = "Invalid or expired password reset token." });

        return Ok(new { message = "Password has been reset successfully. You can now sign in." });
    }

    [Authorize]
    [HttpPost("resend-verification")]
    public async Task<IActionResult> ResendVerification(CancellationToken cancellationToken)
    {
        string? userIdClaim =
            User.FindFirstValue(ClaimTypes.NameIdentifier) ??
            User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        if (!Guid.TryParse(userIdClaim, out Guid userId))
            return Unauthorized(new { message = "Invalid token." });

        var result = await sender.Send(new ResendVerificationCommand(userId), cancellationToken);

        if (result.AlreadyVerified)
            return BadRequest(new { message = result.Message });

        if (!result.Sent)
        {
            return StatusCode(StatusCodes.Status429TooManyRequests, new
            {
                message = result.Message,
                retryAfterSeconds = result.RetryAfterSeconds
            });
        }

        return Ok(new
        {
            message = result.Message,
            retryAfterSeconds = result.RetryAfterSeconds
        });
    }
}