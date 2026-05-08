using MediatR;
using Microsoft.Extensions.Logging;
using Kahya.Domain.Common;
using Kahya.Domain.Entities;
using Kahya.Domain.Interfaces.Repositories;

namespace Kahya.Application.Features.Customers.Commands.DeleteCustomer;

public class DeleteCustomerCommandHandler : IRequestHandler<DeleteCustomerCommand, Result>
{
    private readonly IRepository<Customer> _customerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DeleteCustomerCommandHandler> _logger;

    public DeleteCustomerCommandHandler(
        IRepository<Customer> customerRepository,
        IUnitOfWork unitOfWork,
        ILogger<DeleteCustomerCommandHandler> logger)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Result> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var customer = await _customerRepository.GetByIdAsync(request.Id, cancellationToken);
            if (customer == null || customer.IsDeleted)
                return Result.Failure("Müşteri bulunamadı.");

            customer.IsDeleted = true;
            customer.DeletedAt = DateTime.UtcNow;

            _customerRepository.Update(customer);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Müşteri silindi (soft delete): {CustomerId}", customer.Id);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Müşteri silinirken hata oluştu.");
            return Result.Failure("Müşteri silinemedi.");
        }
    }
}
