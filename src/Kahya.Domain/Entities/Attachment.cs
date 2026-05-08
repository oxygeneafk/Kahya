using Kahya.Domain.Common;

namespace Kahya.Domain.Entities;

public class Attachment : BaseEntity
{
    public string FileName { get; set; } = string.Empty;
    public string StoredFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }

    // Foreign keys
    public Guid ContractId { get; set; }
    public Guid? UploadedByUserId { get; set; }

    // Navigation properties
    public Contract Contract { get; set; } = null!;
    public User? UploadedByUser { get; set; }
}
