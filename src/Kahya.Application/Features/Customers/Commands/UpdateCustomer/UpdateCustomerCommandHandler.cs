using MediatR;
using Microsoft.Extensions.Logging;
using Kahya.Domain.Common;
using Kahya.Domain.Entities;
using Kahya.Domain.Interfaces.Repositories;

namespace Kahya.Application.Features.Customers.Commands.UpdateCustomer;

public class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerCommand, Result>
{
    private readonly IRepository<Customer> _customerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UpdateCustomerCommandHandler> _logger;

    public UpdateCustomerCommandHandler(
        IRepository<Customer> customerRepository,
        IUnitOfWork unitOfWork,
        ILogger<UpdateCustomerCommandHandler> logger)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Result> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var customer = await _customerRepository.GetByIdAsync(request.Id, cancellationToken);
            if (customer == null || customer.IsDeleted)
                return Result.Failure("Müşteri bulunamadı.");

            customer.CompanyName = request.CompanyName;
            customer.ContactPerson = request.ContactPerson;
            customer.Phone = request.Phone;
            customer.Email = request.Email;
            customer.Address = request.Address;
            customer.Notes = request.Notes;
            customer.UpdatedAt = DateTime.UtcNow;

            _customerRepository.Update(customer);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Müşteri güncellendi: {CustomerId}", customer.Id);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Müşteri güncellenirken hata oluştu.");
            return Result.Failure("Müşteri güncellenemedi.");
        }
    }
}
