using MediatR;
using Microsoft.Extensions.Logging;
using Kahya.Domain.Common;
using Kahya.Domain.Entities;
using Kahya.Domain.Interfaces.Repositories;

namespace Kahya.Application.Features.Notes.Commands.CreateNote;

public class CreateNoteCommandHandler : IRequestHandler<CreateNoteCommand, Result<CreateNoteResponse>>
{
    private readonly IRepository<Note> _noteRepository;
    private readonly IRepository<Customer> _customerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateNoteCommandHandler> _logger;

    public CreateNoteCommandHandler(
        IRepository<Note> noteRepository,
        IRepository<Customer> customerRepository,
        IUnitOfWork unitOfWork,
        ILogger<CreateNoteCommandHandler> logger)
    {
        _noteRepository = noteRepository;
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Result<CreateNoteResponse>> Handle(CreateNoteCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var customer = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken);
            if (customer == null || customer.IsDeleted)
                return Result<CreateNoteResponse>.Failure("Müşteri bulunamadı.");

            var note = new Note
            {
                Id = Guid.NewGuid(),
                CustomerId = request.CustomerId,
                Content = request.Content,
                ContactDate = request.ContactDate,
                ContactMethod = request.ContactMethod,
                CreatedByUserId = request.CreatedByUserId
            };

            await _noteRepository.AddAsync(note, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Görüşme notu oluşturuldu: {NoteId} - Müşteri: {CustomerId}", note.Id, request.CustomerId);

            return Result<CreateNoteResponse>.Success(new CreateNoteResponse
            {
                Id = note.Id,
                ContactDate = note.ContactDate,
                CreatedAt = note.CreatedAt
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Görüşme notu oluşturulurken hata oluştu.");
            return Result<CreateNoteResponse>.Failure("Görüşme notu oluşturulamadı.");
        }
    }
}
