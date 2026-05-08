using MediatR;
using Kahya.Domain.Common;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Attachments.Queries.GetAttachmentsByContract;

public class GetAttachmentsByContractQuery : IRequest<Result<List<AttachmentDto>>>
{
    public Guid ContractId { get; set; }
}
