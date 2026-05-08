using MediatR;
using Microsoft.AspNetCore.Mvc;
using Kahya.Application.Features.Tasks.Commands.CreateTaskItem;
using Kahya.Application.Features.Tasks.Commands.AssignTask;
using Kahya.Application.Features.Tasks.Commands.UpdateTaskStatus;
using Kahya.Application.Features.Tasks.Queries.GetTasksByContract;
using Kahya.Application.Features.Tasks.Queries.GetUpcomingTasks;

namespace Kahya.Controllers.Api;

[ApiController]
[Route("api/Tasks")]
public class TasksApiController : ControllerBase
{
    private readonly IMediator _mediator;

    public TasksApiController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("contract/{contractId:guid}")]
    public async Task<IActionResult> GetByContract(Guid contractId)
    {
        var result = await _mediator.Send(new GetTasksByContractQuery { ContractId = contractId });

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }

    [HttpGet("upcoming")]
    public async Task<IActionResult> GetUpcoming([FromQuery] int daysAhead = 7, [FromQuery] Guid? assignedUserId = null)
    {
        var result = await _mediator.Send(new GetUpcomingTasksQuery
        {
            DaysAhead = daysAhead,
            AssignedUserId = assignedUserId
        });

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskItemCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }

    [HttpPut("{taskId:guid}/assign")]
    public async Task<IActionResult> Assign(Guid taskId, [FromBody] AssignTaskCommand command)
    {
        command.TaskId = taskId;
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return NoContent();
    }

    [HttpPut("{taskId:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid taskId, [FromBody] UpdateTaskStatusCommand command)
    {
        command.TaskId = taskId;
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return NoContent();
    }
}
