using MediatR;
using Kahya.Domain.Common;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Notes.Queries.GetNotesByCustomer;

public class GetNotesByCustomerQuery : IRequest<Result<List<NoteDto>>>
{
    public Guid CustomerId { get; set; }
}
