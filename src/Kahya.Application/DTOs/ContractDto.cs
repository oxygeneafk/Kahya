namespace Kahya.Application.DTOs;

public class ContractDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? ServiceDescription { get; set; }
    public decimal Price { get; set; }
    public string Status { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int PeriodCount { get; set; }
    public int TaskCount { get; set; }
}
