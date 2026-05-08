using MediatR;
using Microsoft.Extensions.Logging;
using Kahya.Domain.Common;
using Kahya.Domain.Entities;
using Kahya.Domain.Interfaces.Repositories;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Customers.Queries.GetCustomerById;

public class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, Result<CustomerDto>>
{
    private readonly IRepository<Customer> _customerRepository;
    private readonly ILogger<GetCustomerByIdQueryHandler> _logger;

    public GetCustomerByIdQueryHandler(
        IRepository<Customer> customerRepository,
        ILogger<GetCustomerByIdQueryHandler> logger)
    {
        _customerRepository = customerRepository;
        _logger = logger;
    }

    public async Task<Result<CustomerDto>> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var customer = await _customerRepository.GetByIdAsync(request.Id, cancellationToken);
            if (customer == null || customer.IsDeleted)
                return Result<CustomerDto>.Failure("Müşteri bulunamadı.");

            var dto = new CustomerDto
            {
                Id = customer.Id,
                CompanyName = customer.CompanyName,
                ContactPerson = customer.ContactPerson,
                Phone = customer.Phone,
                Email = customer.Email,
                Address = customer.Address,
                Notes = customer.Notes,
                Status = customer.Status.ToString(),
                CreatedAt = customer.CreatedAt,
                ContractCount = customer.Contracts?.Count(x => !x.IsDeleted) ?? 0
            };

            return Result<CustomerDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Müşteri detayı alınırken hata oluştu.");
            return Result<CustomerDto>.Failure("Müşteri detayı alınamadı.");
        }
    }
}
