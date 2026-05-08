using MediatR;
using Microsoft.Extensions.Logging;
using Kahya.Domain.Common;
using Kahya.Domain.Entities;
using Kahya.Domain.Interfaces.Repositories;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Contracts.Queries.GetContractById;

public class GetContractByIdQueryHandler : IRequestHandler<GetContractByIdQuery, Result<ContractDto>>
{
    private readonly IRepository<Contract> _contractRepository;
    private readonly ILogger<GetContractByIdQueryHandler> _logger;

    public GetContractByIdQueryHandler(
        IRepository<Contract> contractRepository,
        ILogger<GetContractByIdQueryHandler> logger)
    {
        _contractRepository = contractRepository;
        _logger = logger;
    }

    public async Task<Result<ContractDto>> Handle(GetContractByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var contract = await _contractRepository.GetByIdWithIncludesAsync(request.Id, cancellationToken,
                c => c.Customer,
                c => c.Periods,
                c => c.Tasks);
            if (contract == null || contract.IsDeleted)
                return Result<ContractDto>.Failure("Sözleşme bulunamadı.");

            var dto = new ContractDto
            {
                Id = contract.Id,
                Name = contract.Name,
                StartDate = contract.StartDate,
                EndDate = contract.EndDate,
                ServiceDescription = contract.ServiceDescription,
                Price = contract.Price,
                Status = contract.Status.ToString(),
                CustomerId = contract.CustomerId,
                CustomerName = contract.Customer?.CompanyName ?? string.Empty,
                CreatedAt = contract.CreatedAt,
                PeriodCount = contract.Periods?.Count ?? 0,
                TaskCount = contract.Tasks?.Count(t => !t.IsDeleted) ?? 0
            };

            return Result<ContractDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Sözleşme detayı alınırken hata oluştu.");
            return Result<ContractDto>.Failure("Sözleşme detayı alınamadı.");
        }
    }
}
