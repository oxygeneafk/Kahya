using MediatR;
using Microsoft.Extensions.Logging;
using Kahya.Domain.Common;
using Kahya.Domain.Entities;
using Kahya.Domain.Interfaces.Repositories;

namespace Kahya.Application.Features.Customers.Commands.CreateCustomer;

public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, Result<CreateCustomerResponse>>
{
    private readonly IRepository<Customer> _customerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateCustomerCommandHandler> _logger;

    public CreateCustomerCommandHandler(
        IRepository<Customer> customerRepository,
        IUnitOfWork unitOfWork,
        ILogger<CreateCustomerCommandHandler> logger)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Result<CreateCustomerResponse>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var existing = await _customerRepository.FirstOrDefaultAsync(
                c => c.CompanyName == request.CompanyName && !c.IsDeleted, cancellationToken);

            if (existing != null)
                return Result<CreateCustomerResponse>.Failure("Bu firma adı zaten kayıtlı.");

            var customer = new Customer
            {
                Id = Guid.NewGuid(),
                CompanyName = request.CompanyName,
                ContactPerson = request.ContactPerson,
                Phone = request.Phone,
                Email = request.Email,
                Address = request.Address,
                Notes = request.Notes
            };

            await _customerRepository.AddAsync(customer, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Müşteri oluşturuldu: {CustomerId} - {CompanyName}", customer.Id, customer.CompanyName);

            return Result<CreateCustomerResponse>.Success(new CreateCustomerResponse
            {
                Id = customer.Id,
                CompanyName = customer.CompanyName,
                CreatedAt = customer.CreatedAt
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Müşteri oluşturulurken hata oluştu.");
            return Result<CreateCustomerResponse>.Failure("Müşteri oluşturulamadı.");
        }
    }
}
