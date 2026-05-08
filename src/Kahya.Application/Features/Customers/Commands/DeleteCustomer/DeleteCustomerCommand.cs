using MediatR;
using Kahya.Domain.Common;

namespace Kahya.Application.Features.Customers.Commands.DeleteCustomer;

public class DeleteCustomerCommand : IRequest<Result>
{
    public Guid Id { get; set; }
}
