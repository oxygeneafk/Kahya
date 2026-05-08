using FluentValidation;

namespace Kahya.Application.Features.ContractPeriods.Commands.CreateContractPeriod;

public class CreateContractPeriodCommandValidator : AbstractValidator<CreateContractPeriodCommand>
{
    public CreateContractPeriodCommandValidator()
    {
        RuleFor(x => x.ContractId)
            .NotEmpty().WithMessage("Sözleşme seçimi zorunludur.");

        RuleFor(x => x.PeriodType)
            .IsInEnum().WithMessage("Geçerli bir periyot tipi seçiniz.");

        RuleFor(x => x.IntervalValue)
            .GreaterThan(0).WithMessage("Aralık değeri 0'dan büyük olmalıdır.");
    }
}
