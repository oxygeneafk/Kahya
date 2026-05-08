using Kahya.Domain.Common;
using Kahya.Domain.Enums;

namespace Kahya.Domain.Entities;

public class Customer : BaseEntity
{
    public string? CompanyName { get; set; }
    public string? ContactPerson { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? Notes { get; set; }
    public CustomerStatus Status { get; set; } = CustomerStatus.Active;

    // Navigation properties
    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
    public ICollection<Note> CustomerNotes { get; set; } = new List<Note>();
}
