using FluentValidation;

namespace Kahya.Application.Features.Tasks.Commands.CreateTaskItem;

public class CreateTaskItemCommandValidator : AbstractValidator<CreateTaskItemCommand>
{
    public CreateTaskItemCommandValidator()
    {
        RuleFor(x => x.ContractId)
            .NotEmpty().WithMessage("Sözleşme seçimi zorunludur.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Görev başlığı zorunludur.")
            .MaximumLength(300).WithMessage("Görev başlığı en fazla 300 karakter olabilir.");

        RuleFor(x => x.DueDate)
            .NotEmpty().WithMessage("Son tarih zorunludur.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Geçerli bir görev tipi seçiniz.");
    }
}
