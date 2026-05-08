using MediatR;
using Kahya.Domain.Common;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.ContractPeriods.Queries.GetPeriodsByContract;

public class GetPeriodsByContractQuery : IRequest<Result<List<ContractPeriodDto>>>
{
    public Guid ContractId { get; set; }
}
