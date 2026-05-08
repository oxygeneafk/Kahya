using MediatR;
using Microsoft.Extensions.Logging;
using Kahya.Domain.Common;
using Kahya.Domain.Entities;
using Kahya.Domain.Interfaces.Repositories;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Contracts.Queries.GetContractsByCustomer;

public class GetContractsByCustomerQueryHandler : IRequestHandler<GetContractsByCustomerQuery, Result<List<ContractDto>>>
{
    private readonly IRepository<Contract> _contractRepository;
    private readonly ILogger<GetContractsByCustomerQueryHandler> _logger;

    public GetContractsByCustomerQueryHandler(
        IRepository<Contract> contractRepository,
        ILogger<GetContractsByCustomerQueryHandler> logger)
    {
        _contractRepository = contractRepository;
        _logger = logger;
    }

    public async Task<Result<List<ContractDto>>> Handle(GetContractsByCustomerQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var contracts = await _contractRepository.FindAsync(
                c => c.CustomerId == request.CustomerId && !c.IsDeleted, cancellationToken);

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
            _logger.LogError(ex, "Sözleşmeler listelenirken hata oluştu.");
            return Result<List<ContractDto>>.Failure("Sözleşmeler listelenemedi.");
        }
    }
}
