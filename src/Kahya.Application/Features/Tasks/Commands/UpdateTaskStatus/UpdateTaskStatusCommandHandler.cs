using MediatR;
using Microsoft.Extensions.Logging;
using Kahya.Domain.Common;
using Kahya.Domain.Entities;
using Kahya.Domain.Enums;
using Kahya.Domain.Interfaces.Repositories;

namespace Kahya.Application.Features.Tasks.Commands.UpdateTaskStatus;

public class UpdateTaskStatusCommandHandler : IRequestHandler<UpdateTaskStatusCommand, Result>
{
    private readonly IRepository<TaskItem> _taskRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UpdateTaskStatusCommandHandler> _logger;

    public UpdateTaskStatusCommandHandler(
        IRepository<TaskItem> taskRepository,
        IUnitOfWork unitOfWork,
        ILogger<UpdateTaskStatusCommandHandler> logger)
    {
        _taskRepository = taskRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Result> Handle(UpdateTaskStatusCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var task = await _taskRepository.GetByIdAsync(request.TaskId, cancellationToken);
            if (task == null || task.IsDeleted)
                return Result.Failure("Görev bulunamadı.");

            task.Status = request.Status;
            task.UpdatedAt = DateTime.UtcNow;

            if (request.Status == TaskItemStatus.Completed)
                task.CompletedAt = DateTime.UtcNow;

            _taskRepository.Update(task);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Görev durumu güncellendi: {TaskId} -> {Status}", task.Id, request.Status);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Görev durumu güncellenirken hata oluştu.");
            return Result.Failure("Görev durumu güncellenemedi.");
        }
    }
}
