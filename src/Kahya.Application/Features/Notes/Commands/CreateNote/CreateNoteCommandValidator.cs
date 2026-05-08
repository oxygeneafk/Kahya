using FluentValidation;

namespace Kahya.Application.Features.Notes.Commands.CreateNote;

public class CreateNoteCommandValidator : AbstractValidator<CreateNoteCommand>
{
    public CreateNoteCommandValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty().WithMessage("Müşteri seçimi zorunludur.");

        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Görüşme notu zorunludur.")
            .MaximumLength(2000).WithMessage("Görüşme notu en fazla 2000 karakter olabilir.");

        RuleFor(x => x.ContactDate)
            .NotEmpty().WithMessage("Görüşme tarihi zorunludur.");
    }
}
