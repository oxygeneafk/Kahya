using MediatR;
using Microsoft.AspNetCore.Mvc;
using Kahya.Application.Features.Contracts.Commands.CreateContract;
using Kahya.Application.Features.Contracts.Commands.UpdateContract;
using Kahya.Application.Features.Contracts.Queries.GetContractsByCustomer;
using Kahya.Application.Features.Contracts.Queries.GetContractById;

namespace Kahya.Controllers.Api;

[ApiController]
[Route("api/Contracts")]
public class ContractsApiController : ControllerBase
{
    private readonly IMediator _mediator;

    public ContractsApiController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("customer/{customerId:guid}")]
    public async Task<IActionResult> GetByCustomer(Guid customerId)
    {
        var result = await _mediator.Send(new GetContractsByCustomerQuery { CustomerId = customerId });

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetContractByIdQuery { Id = id });

        if (!result.IsSuccess)
            return NotFound(new { error = result.Error });

        return Ok(result.Value);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateContractCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateContractCommand command)
    {
        command.Id = id;
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return NoContent();
    }
}
