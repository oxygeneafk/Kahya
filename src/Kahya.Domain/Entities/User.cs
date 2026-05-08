using Kahya.Domain.Common;
using Kahya.Domain.Enums;

namespace Kahya.Domain.Entities;

public class User : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public UserRole Role { get; set; } = UserRole.Employee;
    public Guid? RoleId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }

    // Navigation properties
    public Role? UserRole2 { get; set; }
    public ICollection<TaskItem> AssignedTasks { get; set; } = new List<TaskItem>();
    public ICollection<Note> CreatedNotes { get; set; } = new List<Note>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
