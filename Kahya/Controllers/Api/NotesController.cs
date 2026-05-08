using MediatR;
using Microsoft.AspNetCore.Mvc;
using Kahya.Application.Features.Notes.Commands.CreateNote;
using Kahya.Application.Features.Notes.Queries.GetNotesByCustomer;

namespace Kahya.Controllers.Api;

[ApiController]
[Route("api/Notes")]
public class NotesApiController : ControllerBase
{
    private readonly IMediator _mediator;

    public NotesApiController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("customer/{customerId:guid}")]
    public async Task<IActionResult> GetByCustomer(Guid customerId)
    {
        var result = await _mediator.Send(new GetNotesByCustomerQuery { CustomerId = customerId });

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateNoteCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }
}
