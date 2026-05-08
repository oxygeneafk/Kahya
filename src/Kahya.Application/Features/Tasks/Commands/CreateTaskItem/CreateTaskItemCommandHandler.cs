using MediatR;
using Microsoft.Extensions.Logging;
using Kahya.Domain.Common;
using Kahya.Domain.Entities;
using Kahya.Domain.Enums;
using Kahya.Domain.Interfaces.Repositories;

namespace Kahya.Application.Features.Tasks.Commands.CreateTaskItem;

public class CreateTaskItemCommandHandler : IRequestHandler<CreateTaskItemCommand, Result<CreateTaskItemResponse>>
{
    private readonly IRepository<TaskItem> _taskRepository;
    private readonly IRepository<Contract> _contractRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateTaskItemCommandHandler> _logger;

    public CreateTaskItemCommandHandler(
        IRepository<TaskItem> taskRepository,
        IRepository<Contract> contractRepository,
        IUnitOfWork unitOfWork,
        ILogger<CreateTaskItemCommandHandler> logger)
    {
        _taskRepository = taskRepository;
        _contractRepository = contractRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Result<CreateTaskItemResponse>> Handle(CreateTaskItemCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var contract = await _contractRepository.GetByIdAsync(request.ContractId, cancellationToken);
            if (contract == null || contract.IsDeleted)
                return Result<CreateTaskItemResponse>.Failure("Sözleşme bulunamadı.");

            var task = new TaskItem
            {
                Id = Guid.NewGuid(),
                ContractId = request.ContractId,
                ContractPeriodId = request.ContractPeriodId,
                Title = request.Title,
                Description = request.Description,
                Type = request.Type,
                Status = request.AssignedUserId.HasValue ? TaskItemStatus.Assigned : TaskItemStatus.Pending,
                DueDate = request.DueDate,
                AssignedUserId = request.AssignedUserId
            };

            await _taskRepository.AddAsync(task, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Görev oluşturuldu: {TaskId} - Sözleşme: {ContractId}", task.Id, request.ContractId);

            return Result<CreateTaskItemResponse>.Success(new CreateTaskItemResponse
            {
                Id = task.Id,
                Title = task.Title,
                DueDate = task.DueDate,
                CreatedAt = task.CreatedAt
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Görev oluşturulurken hata oluştu.");
            return Result<CreateTaskItemResponse>.Failure("Görev oluşturulamadı.");
        }
    }
}
