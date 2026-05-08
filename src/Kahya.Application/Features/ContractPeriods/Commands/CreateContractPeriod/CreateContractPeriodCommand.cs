using MediatR;
using Kahya.Domain.Common;
using Kahya.Domain.Enums;

namespace Kahya.Application.Features.ContractPeriods.Commands.CreateContractPeriod;

public class CreateContractPeriodCommand : IRequest<Result<CreateContractPeriodResponse>>
{
    public Guid ContractId { get; set; }
    public PeriodType PeriodType { get; set; }
    public int IntervalValue { get; set; } = 1;
    public string? Description { get; set; }
}

public class CreateContractPeriodResponse
{
    public Guid Id { get; set; }
    public string PeriodType { get; set; } = string.Empty;
    public DateTime NextDueDate { get; set; }
    public DateTime CreatedAt { get; set; }
}
