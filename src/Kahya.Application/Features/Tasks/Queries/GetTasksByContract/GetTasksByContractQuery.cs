using MediatR;
using Kahya.Domain.Common;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Tasks.Queries.GetTasksByContract;

public class GetTasksByContractQuery : IRequest<Result<List<TaskItemDto>>>
{
    public Guid ContractId { get; set; }
}
