using MediatR;
using Microsoft.AspNetCore.Mvc;
using Kahya.Application.Features.ContractPeriods.Commands.CreateContractPeriod;
using Kahya.Application.Features.ContractPeriods.Queries.GetPeriodsByContract;

namespace Kahya.Controllers.Api;

[ApiController]
[Route("api/ContractPeriods")]
public class ContractPeriodsApiController : ControllerBase
{
    private readonly IMediator _mediator;

    public ContractPeriodsApiController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("contract/{contractId:guid}")]
    public async Task<IActionResult> GetByContract(Guid contractId)
    {
        var result = await _mediator.Send(new GetPeriodsByContractQuery { ContractId = contractId });

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateContractPeriodCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }
}
