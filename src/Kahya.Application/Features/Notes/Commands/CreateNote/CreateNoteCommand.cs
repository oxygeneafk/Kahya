using MediatR;
using Kahya.Domain.Common;

namespace Kahya.Application.Features.Notes.Commands.CreateNote;

public class CreateNoteCommand : IRequest<Result<CreateNoteResponse>>
{
    public Guid CustomerId { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime ContactDate { get; set; } = DateTime.UtcNow;
    public string? ContactMethod { get; set; }
    public Guid? CreatedByUserId { get; set; }
}

public class CreateNoteResponse
{
    public Guid Id { get; set; }
    public DateTime ContactDate { get; set; }
    public DateTime CreatedAt { get; set; }
}
