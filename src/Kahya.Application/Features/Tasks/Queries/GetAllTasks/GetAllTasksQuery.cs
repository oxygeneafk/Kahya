using MediatR;
using Kahya.Domain.Common;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Tasks.Queries.GetAllTasks;

public class GetAllTasksQuery : IRequest<Result<List<TaskItemDto>>>
{
}
