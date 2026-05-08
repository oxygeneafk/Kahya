using MediatR;
using Microsoft.Extensions.Logging;
using Kahya.Domain.Common;
using Kahya.Domain.Entities;
using Kahya.Domain.Enums;
using Kahya.Domain.Interfaces.Repositories;

namespace Kahya.Application.Features.ContractPeriods.Commands.CreateContractPeriod;

public class CreateContractPeriodCommandHandler : IRequestHandler<CreateContractPeriodCommand, Result<CreateContractPeriodResponse>>
{
    private readonly IRepository<ContractPeriod> _periodRepository;
    private readonly IRepository<Contract> _contractRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateContractPeriodCommandHandler> _logger;

    public CreateContractPeriodCommandHandler(
        IRepository<ContractPeriod> periodRepository,
        IRepository<Contract> contractRepository,
        IUnitOfWork unitOfWork,
        ILogger<CreateContractPeriodCommandHandler> logger)
    {
        _periodRepository = periodRepository;
        _contractRepository = contractRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Result<CreateContractPeriodResponse>> Handle(CreateContractPeriodCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var contract = await _contractRepository.GetByIdAsync(request.ContractId, cancellationToken);
            if (contract == null || contract.IsDeleted)
                return Result<CreateContractPeriodResponse>.Failure("Sözleşme bulunamadı.");

            var nextDueDate = CalculateNextDueDate(DateTime.UtcNow, request.PeriodType, request.IntervalValue);

            var period = new ContractPeriod
            {
                Id = Guid.NewGuid(),
                ContractId = request.ContractId,
                PeriodType = request.PeriodType,
                IntervalValue = request.IntervalValue,
                Description = request.Description,
                NextDueDate = nextDueDate
            };

            await _periodRepository.AddAsync(period, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Periyot oluşturuldu: {PeriodId} - Sözleşme: {ContractId}", period.Id, request.ContractId);

            return Result<CreateContractPeriodResponse>.Success(new CreateContractPeriodResponse
            {
                Id = period.Id,
                PeriodType = period.PeriodType.ToString(),
                NextDueDate = period.NextDueDate,
                CreatedAt = period.CreatedAt
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Periyot oluşturulurken hata oluştu.");
            return Result<CreateContractPeriodResponse>.Failure("Periyot oluşturulamadı.");
        }
    }

    private static DateTime CalculateNextDueDate(DateTime from, PeriodType periodType, int intervalValue)
    {
        return periodType switch
        {
            PeriodType.Daily => from.AddDays(intervalValue),
            PeriodType.Weekly => from.AddDays(7 * intervalValue),
            PeriodType.BiWeekly => from.AddDays(14 * intervalValue),
            PeriodType.Monthly => from.AddMonths(intervalValue),
            PeriodType.Quarterly => from.AddMonths(3 * intervalValue),
            PeriodType.Custom => from.AddDays(intervalValue),
            _ => from.AddDays(intervalValue)
        };
    }
}
