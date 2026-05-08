using MediatR;
using Kahya.Domain.Common;
using Kahya.Domain.Enums;

namespace Kahya.Application.Features.Customers.Commands.CreateCustomer;

public class CreateCustomerCommand : IRequest<Result<CreateCustomerResponse>>
{
    public string? CompanyName { get; set; }
    public string? ContactPerson { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? Notes { get; set; }
}

public class CreateCustomerResponse
{
    public Guid Id { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
