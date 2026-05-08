using FluentValidation;

namespace Kahya.Application.Features.Contracts.Commands.UpdateContract;

public class UpdateContractCommandValidator : AbstractValidator<UpdateContractCommand>
{
    public UpdateContractCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Sözleşme ID zorunludur.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Sözleşme adı zorunludur.")
            .MaximumLength(200);

        RuleFor(x => x.EndDate)
            .GreaterThan(x => x.StartDate).WithMessage("Bitiş tarihi, başlangıç tarihinden sonra olmalıdır.");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).WithMessage("Sözleşme bedeli negatif olamaz.");
    }
}
