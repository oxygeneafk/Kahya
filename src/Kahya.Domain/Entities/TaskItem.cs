using Kahya.Domain.Common;
using Kahya.Domain.Enums;

namespace Kahya.Domain.Entities;

public class TaskItem : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskItemType Type { get; set; } = TaskItemType.Manual;
    public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;
    public DateTime DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }

    // Foreign keys
    public Guid ContractId { get; set; }
    public Guid? ContractPeriodId { get; set; }
    public Guid? AssignedUserId { get; set; }

    // Navigation properties
    public Contract Contract { get; set; } = null!;
    public ContractPeriod? ContractPeriod { get; set; }
    public User? AssignedUser { get; set; }
}
