namespace Kahya.Application.DTOs;

public class NoteDto
{
    public Guid Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime ContactDate { get; set; }
    public string? ContactMethod { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string? CreatedByUserName { get; set; }
    public DateTime CreatedAt { get; set; }
}
