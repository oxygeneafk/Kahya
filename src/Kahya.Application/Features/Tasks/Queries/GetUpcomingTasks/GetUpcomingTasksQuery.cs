using MediatR;
using Kahya.Domain.Common;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Tasks.Queries.GetUpcomingTasks;

public class GetUpcomingTasksQuery : IRequest<Result<List<TaskItemDto>>>
{
    public int DaysAhead { get; set; } = 7;
    public Guid? AssignedUserId { get; set; }
}
