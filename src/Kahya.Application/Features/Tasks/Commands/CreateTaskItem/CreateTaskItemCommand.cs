using MediatR;
using Kahya.Domain.Common;
using Kahya.Domain.Enums;

namespace Kahya.Application.Features.Tasks.Commands.CreateTaskItem;

public class CreateTaskItemCommand : IRequest<Result<CreateTaskItemResponse>>
{
    public Guid ContractId { get; set; }
    public Guid? ContractPeriodId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskItemType Type { get; set; } = TaskItemType.Manual;
    public DateTime DueDate { get; set; }
    public Guid? AssignedUserId { get; set; }
}

public class CreateTaskItemResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
}
