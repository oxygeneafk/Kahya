using MediatR;
using Kahya.Domain.Common;
using Kahya.Domain.Enums;

namespace Kahya.Application.Features.Contracts.Commands.CreateContract;

public class CreateContractCommand : IRequest<Result<CreateContractResponse>>
{
    public Guid CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? ServiceDescription { get; set; }
    public decimal Price { get; set; }
    public PeriodType? SelectedPeriodType { get; set; }
    public List<DateTime> ScheduledDates { get; set; } = new();
}

public class CreateContractResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
