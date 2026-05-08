using MediatR;
using Microsoft.Extensions.Logging;
using Kahya.Domain.Common;
using Kahya.Domain.Entities;
using Kahya.Domain.Interfaces.Repositories;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Customers.Queries.GetAllCustomers;

public class GetAllCustomersQueryHandler : IRequestHandler<GetAllCustomersQuery, Result<List<CustomerDto>>>
{
    private readonly IRepository<Customer> _customerRepository;
    private readonly ILogger<GetAllCustomersQueryHandler> _logger;

    public GetAllCustomersQueryHandler(
        IRepository<Customer> customerRepository,
        ILogger<GetAllCustomersQueryHandler> logger)
    {
        _customerRepository = customerRepository;
        _logger = logger;
    }

    public async Task<Result<List<CustomerDto>>> Handle(GetAllCustomersQuery request, CancellationToken cancellationToken)
    {
        try
        {
            IEnumerable<Customer> customers;

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var term = request.SearchTerm.ToLower();
                customers = await _customerRepository.FindAsync(
                    c => !c.IsDeleted && (
                        c.CompanyName.ToLower().Contains(term) ||
                        c.ContactPerson.ToLower().Contains(term) ||
                        c.Phone.Contains(term)),
                    cancellationToken);
            }
            else
            {
                customers = await _customerRepository.FindAsync(c => !c.IsDeleted, cancellationToken);
            }

            var result = customers
                .OrderByDescending(c => c.CreatedAt)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(c => new CustomerDto
                {
                    Id = c.Id,
                    CompanyName = c.CompanyName,
                    ContactPerson = c.ContactPerson,
                    Phone = c.Phone,
                    Email = c.Email,
                    Address = c.Address,
                    Notes = c.Notes,
                    Status = c.Status.ToString(),
                    CreatedAt = c.CreatedAt,
                    ContractCount = c.Contracts?.Count(x => !x.IsDeleted) ?? 0
                })
                .ToList();

            return Result<List<CustomerDto>>.Success(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Müşteriler listelenirken hata oluştu.");
            return Result<List<CustomerDto>>.Failure("Müşteriler listelenemedi.");
        }
    }
}
