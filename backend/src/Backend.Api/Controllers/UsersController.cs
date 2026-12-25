using Backend.Application.Common.Models;
using Backend.Application.Features.Users.BlockUsers;
using Backend.Application.Features.Users.DeleteUnverified;
using Backend.Application.Features.Users.DeleteUsers;
using Backend.Application.Features.Users.GetUsers;
using Backend.Application.Features.Users.UnblockUsers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public sealed class UsersController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserDto>>> GetAll(
        [FromQuery] string? sortBy = "last_login_at",
        [FromQuery] bool descending = true,
        CancellationToken cancellationToken = default)
    {
        var users = await sender.Send(new GetUsersQuery(sortBy, descending), cancellationToken);
        return Ok(users);
    }

    [HttpPost("block")]
    public async Task<IActionResult> Block(
        [FromBody] BlockUsersCommand command,
        CancellationToken cancellationToken)
    {
        int affected = await sender.Send(command, cancellationToken);
        return Ok(new { affected, message = $"Blocked {affected} user(s)." });
    }

    [HttpPost("unblock")]
    public async Task<IActionResult> Unblock(
        [FromBody] UnblockUsersCommand command,
        CancellationToken cancellationToken)
    {
        int affected = await sender.Send(command, cancellationToken);
        return Ok(new { affected, message = $"Unblocked {affected} user(s)." });
    }

    [HttpPost("delete")]
    public async Task<IActionResult> Delete(
        [FromBody] DeleteUsersCommand command,
        CancellationToken cancellationToken)
    {
        int affected = await sender.Send(command, cancellationToken);
        return Ok(new { affected, message = $"Deleted {affected} user(s)." });
    }

    [HttpDelete("unverified")]
    public async Task<IActionResult> DeleteUnverified(CancellationToken cancellationToken)
    {
        int affected = await sender.Send(new DeleteUnverifiedUsersCommand(), cancellationToken);
        return Ok(new { affected, message = $"Deleted {affected} unverified user(s)." });
    }
}