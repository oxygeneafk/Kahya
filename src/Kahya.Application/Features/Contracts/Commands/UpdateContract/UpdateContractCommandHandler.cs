using MediatR;
using Microsoft.Extensions.Logging;
using Kahya.Domain.Common;
using Kahya.Domain.Entities;
using Kahya.Domain.Interfaces.Repositories;

namespace Kahya.Application.Features.Contracts.Commands.UpdateContract;

public class UpdateContractCommandHandler : IRequestHandler<UpdateContractCommand, Result>
{
    private readonly IRepository<Contract> _contractRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UpdateContractCommandHandler> _logger;

    public UpdateContractCommandHandler(
        IRepository<Contract> contractRepository,
        IUnitOfWork unitOfWork,
        ILogger<UpdateContractCommandHandler> logger)
    {
        _contractRepository = contractRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Result> Handle(UpdateContractCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var contract = await _contractRepository.GetByIdAsync(request.Id, cancellationToken);
            if (contract == null || contract.IsDeleted)
                return Result.Failure("Sözleşme bulunamadı.");

            contract.Name = request.Name;
            contract.StartDate = request.StartDate;
            contract.EndDate = request.EndDate;
            contract.ServiceDescription = request.ServiceDescription;
            contract.Price = request.Price;
            contract.UpdatedAt = DateTime.UtcNow;

            _contractRepository.Update(contract);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Sözleşme güncellendi: {ContractId}", contract.Id);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Sözleşme güncellenirken hata oluştu.");
            return Result.Failure("Sözleşme güncellenemedi.");
        }
    }
}
