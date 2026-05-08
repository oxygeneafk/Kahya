using MediatR;
using Microsoft.Extensions.Logging;
using Kahya.Domain.Common;
using Kahya.Domain.Entities;
using Kahya.Domain.Interfaces.Repositories;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Tasks.Queries.GetTasksByContract;

public class GetTasksByContractQueryHandler : IRequestHandler<GetTasksByContractQuery, Result<List<TaskItemDto>>>
{
    private readonly IRepository<TaskItem> _taskRepository;
    private readonly ILogger<GetTasksByContractQueryHandler> _logger;

    public GetTasksByContractQueryHandler(
        IRepository<TaskItem> taskRepository,
        ILogger<GetTasksByContractQueryHandler> logger)
    {
        _taskRepository = taskRepository;
        _logger = logger;
    }

    public async Task<Result<List<TaskItemDto>>> Handle(GetTasksByContractQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var tasks = await _taskRepository.FindAsync(
                t => t.ContractId == request.ContractId && !t.IsDeleted, cancellationToken);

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
            _logger.LogError(ex, "Görevler listelenirken hata oluştu.");
            return Result<List<TaskItemDto>>.Failure("Görevler listelenemedi.");
        }
    }
}
