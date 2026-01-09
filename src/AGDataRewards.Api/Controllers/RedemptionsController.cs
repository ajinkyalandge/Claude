using AGDataRewards.Application.Common.Interfaces;
using AGDataRewards.Application.Redemptions.Commands.ApproveRedemption;
using AGDataRewards.Application.Redemptions.Commands.CancelRedemption;
using AGDataRewards.Application.Redemptions.Commands.CreateRedemption;
using AGDataRewards.Application.Redemptions.Commands.MarkRedemptionDelivered;
using AGDataRewards.Application.Redemptions.Queries.GetRedemptionById;
using AGDataRewards.Application.Redemptions.Queries.GetRedemptions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGDataRewards.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RedemptionsController : ControllerBase
{
    private readonly ISender _mediator;
    private readonly ICurrentUserService _currentUser;

    public RedemptionsController(ISender mediator, ICurrentUserService currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<IActionResult> GetRedemptions([FromQuery] GetRedemptionsQuery query, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetRedemption(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetRedemptionByIdQuery(id), cancellationToken);

        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateRedemption([FromBody] CreateRedemptionCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        if (!result.Succeeded)
        {
            return BadRequest(new { error = result.Error });
        }

        return CreatedAtAction(nameof(GetRedemption), new { id = result.Value }, new { id = result.Value });
    }

    [HttpPut("{id:guid}/approve")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> ApproveRedemption(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ApproveRedemptionCommand(id), cancellationToken);

        if (!result.Succeeded)
        {
            return BadRequest(new { error = result.Error });
        }

        return NoContent();
    }

    [HttpPut("{id:guid}/deliver")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> MarkAsDelivered(Guid id, [FromBody] MarkDeliveredRequest? request, CancellationToken cancellationToken)
    {
        var command = new MarkRedemptionDeliveredCommand
        {
            RedemptionId = id,
            TrackingNumber = request?.TrackingNumber
        };

        var result = await _mediator.Send(command, cancellationToken);

        if (!result.Succeeded)
        {
            return BadRequest(new { error = result.Error });
        }

        return NoContent();
    }

    [HttpPut("{id:guid}/cancel")]
    public async Task<IActionResult> CancelRedemption(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new CancelRedemptionCommand(id), cancellationToken);

        if (!result.Succeeded)
        {
            return BadRequest(new { error = result.Error });
        }

        return NoContent();
    }
}

public record MarkDeliveredRequest(string? TrackingNumber);
