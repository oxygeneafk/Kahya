using MediatR;
using Microsoft.Extensions.Logging;
using Kahya.Domain.Common;
using Kahya.Domain.Entities;
using Kahya.Domain.Enums;
using Kahya.Domain.Interfaces.Repositories;

namespace Kahya.Application.Features.Tasks.Commands.AssignTask;

public class AssignTaskCommandHandler : IRequestHandler<AssignTaskCommand, Result>
{
    private readonly IRepository<TaskItem> _taskRepository;
    private readonly IRepository<User> _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AssignTaskCommandHandler> _logger;

    public AssignTaskCommandHandler(
        IRepository<TaskItem> taskRepository,
        IRepository<User> userRepository,
        IUnitOfWork unitOfWork,
        ILogger<AssignTaskCommandHandler> logger)
    {
        _taskRepository = taskRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Result> Handle(AssignTaskCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var task = await _taskRepository.GetByIdAsync(request.TaskId, cancellationToken);
            if (task == null || task.IsDeleted)
                return Result.Failure("Görev bulunamadı.");

            var user = await _userRepository.GetByIdAsync(request.AssignedUserId, cancellationToken);
            if (user == null || !user.IsActive)
                return Result.Failure("Kullanıcı bulunamadı veya aktif değil.");

            task.AssignedUserId = request.AssignedUserId;
            task.Status = TaskItemStatus.Assigned;
            task.UpdatedAt = DateTime.UtcNow;

            _taskRepository.Update(task);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Görev atandı: {TaskId} -> Kullanıcı: {UserId}", task.Id, request.AssignedUserId);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Görev atanırken hata oluştu.");
            return Result.Failure("Görev atanamadı.");
        }
    }
}
