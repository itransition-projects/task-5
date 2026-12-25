using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Backend.Application.Common.Interfaces;
using Backend.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace Backend.Api.Middleware;

public sealed class UserStatusCheckMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, IUserRepository userRepository)
    {
        var endpoint = context.GetEndpoint();
        if (endpoint?.Metadata.GetMetadata<IAllowAnonymous>() is not null)
        {
            await next(context);
            return;
        }

        if (context.User.Identity?.IsAuthenticated == true)
        {
            string? userIdClaim =
                context.User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                context.User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (!Guid.TryParse(userIdClaim, out Guid userId))
            {
                await WriteUnauthorizedAsync(context, "Invalid token.");
                return;
            }

            var user = await userRepository.GetByIdAsync(userId, context.RequestAborted);

            if (user is null)
            {
                await WriteUnauthorizedAsync(context, "Account no longer exists.");
                return;
            }

            if (user.Status == UserStatus.Blocked)
            {
                await WriteUnauthorizedAsync(context, "Your account is blocked.");
                return;
            }
        }

        await next(context);
    }

    private static async Task WriteUnauthorizedAsync(HttpContext context, string message)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { message });
    }
}