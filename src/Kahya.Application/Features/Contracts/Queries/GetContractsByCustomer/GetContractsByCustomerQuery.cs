using MediatR;
using Kahya.Domain.Common;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Contracts.Queries.GetContractsByCustomer;

public class GetContractsByCustomerQuery : IRequest<Result<List<ContractDto>>>
{
    public Guid CustomerId { get; set; }
}
