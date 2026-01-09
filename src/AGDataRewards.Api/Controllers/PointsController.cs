using AGDataRewards.Application.Points.Commands.AdjustPoints;
using AGDataRewards.Application.Points.Commands.AllocatePoints;
using AGDataRewards.Application.Points.Queries.GetTransactionHistory;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGDataRewards.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOnly")]
public class PointsController : ControllerBase
{
    private readonly ISender _mediator;

    public PointsController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("allocate")]
    public async Task<IActionResult> AllocatePoints([FromBody] AllocatePointsCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        if (!result.Succeeded)
        {
            return BadRequest(new { error = result.Error });
        }

        return Ok(new { transactionId = result.Value });
    }

    [HttpPost("adjust")]
    public async Task<IActionResult> AdjustPoints([FromBody] AdjustPointsCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        if (!result.Succeeded)
        {
            return BadRequest(new { error = result.Error });
        }

        return Ok(new { transactionId = result.Value });
    }

    [HttpGet("transactions")]
    public async Task<IActionResult> GetTransactions([FromQuery] GetTransactionHistoryQuery query, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }
}
