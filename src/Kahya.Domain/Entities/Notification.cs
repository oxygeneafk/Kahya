using Kahya.Domain.Common;
using Kahya.Domain.Enums;

namespace Kahya.Domain.Entities;

public class Notification : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }

    // Optional references
    public Guid? UserId { get; set; }
    public Guid? TaskItemId { get; set; }
    public Guid? ContractId { get; set; }

    // Navigation properties
    public User? User { get; set; }
    public TaskItem? TaskItem { get; set; }
    public Contract? Contract { get; set; }
}
