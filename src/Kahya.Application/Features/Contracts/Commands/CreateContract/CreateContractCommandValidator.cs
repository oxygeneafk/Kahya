using FluentValidation;

namespace Kahya.Application.Features.Contracts.Commands.CreateContract;

public class CreateContractCommandValidator : AbstractValidator<CreateContractCommand>
{
    public CreateContractCommandValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty().WithMessage("Müşteri seçimi zorunludur.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Sözleşme adı zorunludur.")
            .MaximumLength(200).WithMessage("Sözleşme adı en fazla 200 karakter olabilir.");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Başlangıç tarihi zorunludur.");

        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("Bitiş tarihi zorunludur.")
            .GreaterThan(x => x.StartDate).WithMessage("Bitiş tarihi, başlangıç tarihinden sonra olmalıdır.");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).WithMessage("Sözleşme bedeli negatif olamaz.");
    }
}
