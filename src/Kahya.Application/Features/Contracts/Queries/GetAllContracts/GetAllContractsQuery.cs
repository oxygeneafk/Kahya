using MediatR;
using Kahya.Domain.Common;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Contracts.Queries.GetAllContracts;

public class GetAllContractsQuery : IRequest<Result<List<ContractDto>>>
{
}
