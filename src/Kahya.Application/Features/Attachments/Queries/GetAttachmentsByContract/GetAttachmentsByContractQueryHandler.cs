using MediatR;
using Microsoft.Extensions.Logging;
using Kahya.Domain.Common;
using Kahya.Domain.Entities;
using Kahya.Domain.Interfaces.Repositories;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Attachments.Queries.GetAttachmentsByContract;

public class GetAttachmentsByContractQueryHandler : IRequestHandler<GetAttachmentsByContractQuery, Result<List<AttachmentDto>>>
{
    private readonly IRepository<Attachment> _attachmentRepository;
    private readonly ILogger<GetAttachmentsByContractQueryHandler> _logger;

    public GetAttachmentsByContractQueryHandler(
        IRepository<Attachment> attachmentRepository,
        ILogger<GetAttachmentsByContractQueryHandler> logger)
    {
        _attachmentRepository = attachmentRepository;
        _logger = logger;
    }

    public async Task<Result<List<AttachmentDto>>> Handle(GetAttachmentsByContractQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var attachments = await _attachmentRepository.FindAsync(
                a => a.ContractId == request.ContractId && !a.IsDeleted, cancellationToken);

            var result = attachments
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new AttachmentDto
                {
                    Id = a.Id,
                    FileName = a.FileName,
                    StoredFileName = a.StoredFileName,
                    ContentType = a.ContentType,
                    FileSize = a.FileSize,
                    ContractId = a.ContractId,
                    UploadedByUserName = a.UploadedByUser != null ? a.UploadedByUser.FullName : null,
                    CreatedAt = a.CreatedAt
                })
                .ToList();

            return Result<List<AttachmentDto>>.Success(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting attachments for contract {Id}", request.ContractId);
            return Result<List<AttachmentDto>>.Failure("Dosyalar alınırken hata oluştu.");
        }
    }
}
