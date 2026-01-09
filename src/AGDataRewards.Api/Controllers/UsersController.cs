using AGDataRewards.Application.Common.Interfaces;
using AGDataRewards.Application.Points.Queries.GetPointsBalance;
using AGDataRewards.Application.Points.Queries.GetTransactionHistory;
using AGDataRewards.Application.Users.Commands.CreateUser;
using AGDataRewards.Application.Users.Commands.UpdateUserProfile;
using AGDataRewards.Application.Users.Queries.GetUserById;
using AGDataRewards.Application.Users.Queries.GetUsers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGDataRewards.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly ISender _mediator;
    private readonly ICurrentUserService _currentUser;

    public UsersController(ISender mediator, ICurrentUserService currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    [HttpGet]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetUsers([FromQuery] GetUsersQuery query, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetUser(Guid id, CancellationToken cancellationToken)
    {
        // Non-admin users can only view their own profile
        if (!_currentUser.IsAdmin && id != _currentUser.UserId)
        {
            return Forbid();
        }

        var result = await _mediator.Send(new GetUserByIdQuery(id), cancellationToken);

        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser(CancellationToken cancellationToken)
    {
        if (!_currentUser.UserId.HasValue)
        {
            return Unauthorized();
        }

        var result = await _mediator.Send(new GetUserByIdQuery(_currentUser.UserId.Value), cancellationToken);

        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpGet("me/points")]
    public async Task<IActionResult> GetMyPointsBalance(CancellationToken cancellationToken)
    {
        if (!_currentUser.UserId.HasValue)
        {
            return Unauthorized();
        }

        var result = await _mediator.Send(new GetPointsBalanceQuery(_currentUser.UserId.Value), cancellationToken);

        if (result == null)
        {
            return NotFound();
        }

        return Ok(new { pointsBalance = result });
    }

    [HttpGet("me/history")]
    public async Task<IActionResult> GetMyTransactionHistory(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (!_currentUser.UserId.HasValue)
        {
            return Unauthorized();
        }

        var query = new GetTransactionHistoryQuery
        {
            UserId = _currentUser.UserId.Value,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        if (!result.Succeeded)
        {
            return BadRequest(new { error = result.Error });
        }

        return CreatedAtAction(nameof(GetUser), new { id = result.Value }, new { id = result.Value });
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateUserProfileRequest request, CancellationToken cancellationToken)
    {
        if (!_currentUser.UserId.HasValue)
        {
            return Unauthorized();
        }

        var command = new UpdateUserProfileCommand
        {
            UserId = _currentUser.UserId.Value,
            FirstName = request.FirstName,
            LastName = request.LastName
        };

        var result = await _mediator.Send(command, cancellationToken);

        if (!result.Succeeded)
        {
            return BadRequest(new { error = result.Error });
        }

        return NoContent();
    }
}

public record UpdateUserProfileRequest(string FirstName, string LastName);
