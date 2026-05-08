using Kahya.Domain.Common;
using Kahya.Domain.Enums;

namespace Kahya.Domain.Entities;

public class ContractPeriod : BaseEntity
{
    public PeriodType PeriodType { get; set; }
    public int IntervalValue { get; set; } = 1;
    public string? Description { get; set; }
    public DateTime NextDueDate { get; set; }

    // Foreign keys
    public Guid ContractId { get; set; }

    // Navigation properties
    public Contract Contract { get; set; } = null!;
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
