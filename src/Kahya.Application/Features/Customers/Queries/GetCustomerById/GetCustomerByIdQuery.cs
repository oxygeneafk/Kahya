using MediatR;
using Kahya.Domain.Common;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Customers.Queries.GetCustomerById;

public class GetCustomerByIdQuery : IRequest<Result<CustomerDto>>
{
    public Guid Id { get; set; }
}
