using MediatR;
using Kahya.Domain.Common;
using Kahya.Domain.Enums;

namespace Kahya.Application.Features.Tasks.Commands.UpdateTaskStatus;

public class UpdateTaskStatusCommand : IRequest<Result>
{
    public Guid TaskId { get; set; }
    public TaskItemStatus Status { get; set; }
}
