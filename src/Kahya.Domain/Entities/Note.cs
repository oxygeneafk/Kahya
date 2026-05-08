using Kahya.Domain.Common;

namespace Kahya.Domain.Entities;

public class Note : BaseEntity
{
    public string Content { get; set; } = string.Empty;
    public DateTime ContactDate { get; set; } = DateTime.UtcNow;
    public string? ContactMethod { get; set; }

    // Foreign keys
    public Guid CustomerId { get; set; }
    public Guid? CreatedByUserId { get; set; }

    // Navigation properties
    public Customer Customer { get; set; } = null!;
    public User? CreatedByUser { get; set; }
}
