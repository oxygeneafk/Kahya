using Kahya.Domain.Common;
using Kahya.Domain.Enums;

namespace Kahya.Domain.Entities;

public class Contract : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? ServiceDescription { get; set; }
    public decimal Price { get; set; }
    public ContractStatus Status { get; set; } = ContractStatus.Draft;

    // Foreign keys
    public Guid CustomerId { get; set; }

    // Navigation properties
    public Customer Customer { get; set; } = null!;
    public ICollection<ContractPeriod> Periods { get; set; } = new List<ContractPeriod>();
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
}
