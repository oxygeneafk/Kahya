using MediatR;
using Microsoft.Extensions.Logging;
using Kahya.Domain.Common;
using Kahya.Domain.Entities;
using Kahya.Domain.Interfaces.Repositories;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Tasks.Queries.GetAllTasks;

public class GetAllTasksQueryHandler : IRequestHandler<GetAllTasksQuery, Result<List<TaskItemDto>>>
{
    private readonly IRepository<TaskItem> _taskRepository;
    private readonly ILogger<GetAllTasksQueryHandler> _logger;

    public GetAllTasksQueryHandler(
        IRepository<TaskItem> taskRepository,
        ILogger<GetAllTasksQueryHandler> logger)
    {
        _taskRepository = taskRepository;
        _logger = logger;
    }

    public async Task<Result<List<TaskItemDto>>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var tasks = await _taskRepository.FindAsync(t => !t.IsDeleted, cancellationToken);

            var result = tasks
                .OrderByDescending(t => t.CreatedAt)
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
            _logger.LogError(ex, "Error getting all tasks");
            return Result<List<TaskItemDto>>.Failure("Görevler alınırken hata oluştu.");
        }
    }
}
