using MediatR;
using Microsoft.Extensions.Logging;
using Kahya.Domain.Common;
using Kahya.Domain.Entities;
using Kahya.Domain.Interfaces.Repositories;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Contracts.Queries.GetAllContracts;

public class GetAllContractsQueryHandler : IRequestHandler<GetAllContractsQuery, Result<List<ContractDto>>>
{
    private readonly IRepository<Contract> _contractRepository;
    private readonly ILogger<GetAllContractsQueryHandler> _logger;

    public GetAllContractsQueryHandler(
        IRepository<Contract> contractRepository,
        ILogger<GetAllContractsQueryHandler> logger)
    {
        _contractRepository = contractRepository;
        _logger = logger;
    }

    public async Task<Result<List<ContractDto>>> Handle(GetAllContractsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var contracts = await _contractRepository.FindWithIncludesAsync(c => !c.IsDeleted, cancellationToken,
                c => c.Customer,
                c => c.Periods,
                c => c.Tasks);

            var result = contracts
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new ContractDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    ServiceDescription = c.ServiceDescription,
                    Price = c.Price,
                    Status = c.Status.ToString(),
                    CustomerId = c.CustomerId,
                    CustomerName = c.Customer?.CompanyName ?? string.Empty,
                    CreatedAt = c.CreatedAt,
                    PeriodCount = c.Periods?.Count ?? 0,
                    TaskCount = c.Tasks?.Count(t => !t.IsDeleted) ?? 0
                })
                .ToList();

            return Result<List<ContractDto>>.Success(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all contracts");
            return Result<List<ContractDto>>.Failure("Sözleşmeler alınırken hata oluştu.");
        }
    }
}
