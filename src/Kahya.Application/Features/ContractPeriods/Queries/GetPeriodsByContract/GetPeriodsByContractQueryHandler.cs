using MediatR;
using Microsoft.Extensions.Logging;
using Kahya.Domain.Common;
using Kahya.Domain.Entities;
using Kahya.Domain.Interfaces.Repositories;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.ContractPeriods.Queries.GetPeriodsByContract;

public class GetPeriodsByContractQueryHandler : IRequestHandler<GetPeriodsByContractQuery, Result<List<ContractPeriodDto>>>
{
    private readonly IRepository<ContractPeriod> _periodRepository;
    private readonly ILogger<GetPeriodsByContractQueryHandler> _logger;

    public GetPeriodsByContractQueryHandler(
        IRepository<ContractPeriod> periodRepository,
        ILogger<GetPeriodsByContractQueryHandler> logger)
    {
        _periodRepository = periodRepository;
        _logger = logger;
    }

    public async Task<Result<List<ContractPeriodDto>>> Handle(GetPeriodsByContractQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var periods = await _periodRepository.FindAsync(
                p => p.ContractId == request.ContractId && !p.IsDeleted, cancellationToken);

            var result = periods
                .OrderBy(p => p.NextDueDate)
                .Select(p => new ContractPeriodDto
                {
                    Id = p.Id,
                    PeriodType = p.PeriodType.ToString(),
                    IntervalValue = p.IntervalValue,
                    Description = p.Description,
                    NextDueDate = p.NextDueDate,
                    ContractId = p.ContractId,
                    ContractName = p.Contract?.Name ?? string.Empty,
                    CreatedAt = p.CreatedAt
                })
                .ToList();

            return Result<List<ContractPeriodDto>>.Success(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Periyotlar listelenirken hata oluştu.");
            return Result<List<ContractPeriodDto>>.Failure("Periyotlar listelenemedi.");
        }
    }
}
