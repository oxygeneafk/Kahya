using MediatR;
using Microsoft.Extensions.Logging;
using Kahya.Domain.Common;
using Kahya.Domain.Entities;
using Kahya.Domain.Interfaces.Repositories;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Notes.Queries.GetNotesByCustomer;

public class GetNotesByCustomerQueryHandler : IRequestHandler<GetNotesByCustomerQuery, Result<List<NoteDto>>>
{
    private readonly IRepository<Note> _noteRepository;
    private readonly ILogger<GetNotesByCustomerQueryHandler> _logger;

    public GetNotesByCustomerQueryHandler(
        IRepository<Note> noteRepository,
        ILogger<GetNotesByCustomerQueryHandler> logger)
    {
        _noteRepository = noteRepository;
        _logger = logger;
    }

    public async Task<Result<List<NoteDto>>> Handle(GetNotesByCustomerQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var notes = await _noteRepository.FindAsync(
                n => n.CustomerId == request.CustomerId && !n.IsDeleted, cancellationToken);

            var result = notes
                .OrderByDescending(n => n.ContactDate)
                .Select(n => new NoteDto
                {
                    Id = n.Id,
                    Content = n.Content,
                    ContactDate = n.ContactDate,
                    ContactMethod = n.ContactMethod,
                    CustomerId = n.CustomerId,
                    CustomerName = n.Customer?.CompanyName ?? string.Empty,
                    CreatedByUserName = n.CreatedByUser?.FullName,
                    CreatedAt = n.CreatedAt
                })
                .ToList();

            return Result<List<NoteDto>>.Success(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Görüşme notları listelenirken hata oluştu.");
            return Result<List<NoteDto>>.Failure("Görüşme notları listelenemedi.");
        }
    }
}
