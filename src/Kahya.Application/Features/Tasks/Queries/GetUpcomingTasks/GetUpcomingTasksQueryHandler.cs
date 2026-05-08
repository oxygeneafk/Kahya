using MediatR;
using Microsoft.Extensions.Logging;
using Kahya.Domain.Common;
using Kahya.Domain.Entities;
using Kahya.Domain.Enums;
using Kahya.Domain.Interfaces.Repositories;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Tasks.Queries.GetUpcomingTasks;

public class GetUpcomingTasksQueryHandler : IRequestHandler<GetUpcomingTasksQuery, Result<List<TaskItemDto>>>
{
    private readonly IRepository<TaskItem> _taskRepository;
    private readonly ILogger<GetUpcomingTasksQueryHandler> _logger;

    public GetUpcomingTasksQueryHandler(
        IRepository<TaskItem> taskRepository,
        ILogger<GetUpcomingTasksQueryHandler> logger)
    {
        _taskRepository = taskRepository;
        _logger = logger;
    }

    public async Task<Result<List<TaskItemDto>>> Handle(GetUpcomingTasksQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var deadline = DateTime.UtcNow.AddDays(request.DaysAhead);

            var tasks = await _taskRepository.FindAsync(
                t => !t.IsDeleted &&
                     t.Status != TaskItemStatus.Completed &&
                     t.Status != TaskItemStatus.Cancelled &&
                     t.DueDate <= deadline &&
                     (!request.AssignedUserId.HasValue || t.AssignedUserId == request.AssignedUserId),
                cancellationToken);

            var result = tasks
                .OrderBy(t => t.DueDate)
                .Select(t => new TaskItemDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Type = t.Type.ToString(),
                    Status = t.Status.ToString(),
                    DueDate = t.DueDate,
                    CompletedAt = t.CompletedAt,
                    ContractId = t.ContractId,
                    ContractName = t.Contract?.Name ?? string.Empty,
                    AssignedUserId = t.AssignedUserId,
                    AssignedUserName = t.AssignedUser?.FullName,
                    CreatedAt = t.CreatedAt
                })
                .ToList();

            return Result<List<TaskItemDto>>.Success(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Yaklaşan görevler listelenirken hata oluştu.");
            return Result<List<TaskItemDto>>.Failure("Yaklaşan görevler listelenemedi.");
        }
    }
}
