using MediatR;
using Microsoft.Extensions.Logging;
using Kahya.Domain.Common;
using Kahya.Domain.Entities;
using Kahya.Domain.Enums;
using Kahya.Domain.Interfaces.Repositories;

namespace Kahya.Application.Features.Contracts.Commands.CreateContract;

public class CreateContractCommandHandler : IRequestHandler<CreateContractCommand, Result<CreateContractResponse>>
{
    private readonly IRepository<Contract> _contractRepository;
    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<ContractPeriod> _periodRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateContractCommandHandler> _logger;

    public CreateContractCommandHandler(
        IRepository<Contract> contractRepository,
        IRepository<Customer> customerRepository,
        IRepository<ContractPeriod> periodRepository,
        IUnitOfWork unitOfWork,
        ILogger<CreateContractCommandHandler> logger)
    {
        _contractRepository = contractRepository;
        _customerRepository = customerRepository;
        _periodRepository = periodRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Result<CreateContractResponse>> Handle(CreateContractCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var customer = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken);
            if (customer == null || customer.IsDeleted)
                return Result<CreateContractResponse>.Failure("Müşteri bulunamadı.");

            var contract = new Contract
            {
                Id = Guid.NewGuid(),
                CustomerId = request.CustomerId,
                Name = request.Name,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                ServiceDescription = request.ServiceDescription,
                Price = request.Price,
                Status = ContractStatus.Active
            };

            await _contractRepository.AddAsync(contract, cancellationToken);

            if (request.SelectedPeriodType.HasValue && request.ScheduledDates.Count > 0)
            {
                foreach (var date in request.ScheduledDates)
                {
                    var period = new ContractPeriod
                    {
                        Id = Guid.NewGuid(),
                        ContractId = contract.Id,
                        PeriodType = request.SelectedPeriodType.Value,
                        IntervalValue = 1,
                        NextDueDate = date
                    };
                    await _periodRepository.AddAsync(period, cancellationToken);
                }
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Sözleşme oluşturuldu: {ContractId} - Müşteri: {CustomerId}", contract.Id, request.CustomerId);

            return Result<CreateContractResponse>.Success(new CreateContractResponse
            {
                Id = contract.Id,
                Name = contract.Name,
                CreatedAt = contract.CreatedAt
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Sözleşme oluşturulurken hata oluştu.");
            return Result<CreateContractResponse>.Failure("Sözleşme oluşturulamadı.");
        }
    }
}
