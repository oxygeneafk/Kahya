using MediatR;
using Kahya.Domain.Common;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Contracts.Queries.GetContractById;

public class GetContractByIdQuery : IRequest<Result<ContractDto>>
{
    public Guid Id { get; set; }
}
