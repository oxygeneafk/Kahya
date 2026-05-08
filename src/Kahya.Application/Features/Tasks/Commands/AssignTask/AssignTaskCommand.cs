using MediatR;
using Kahya.Domain.Common;

namespace Kahya.Application.Features.Tasks.Commands.AssignTask;

public class AssignTaskCommand : IRequest<Result>
{
    public Guid TaskId { get; set; }
    public Guid AssignedUserId { get; set; }
}
