using MediatR;
using Kahya.Domain.Common;

namespace Kahya.Application.Features.Contracts.Commands.UpdateContract;

public class UpdateContractCommand : IRequest<Result>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? ServiceDescription { get; set; }
    public decimal Price { get; set; }
}
