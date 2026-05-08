namespace Kahya.Application.DTOs;

public class ContractPeriodDto
{
    public Guid Id { get; set; }
    public string PeriodType { get; set; } = string.Empty;
    public int IntervalValue { get; set; }
    public string? Description { get; set; }
    public DateTime NextDueDate { get; set; }
    public Guid ContractId { get; set; }
    public string ContractName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
