using FluentValidation;

namespace Kahya.Application.Features.Customers.Commands.CreateCustomer;

public class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerCommandValidator()
    {
        RuleFor(x => x.CompanyName)
            .NotEmpty().WithMessage("Firma adı zorunludur.")
            .MaximumLength(200).WithMessage("Firma adı en fazla 200 karakter olabilir.");

        RuleFor(x => x.ContactPerson)
            .MaximumLength(100).When(x => !string.IsNullOrEmpty(x.ContactPerson))
            .WithMessage("Yetkili kişi adı en fazla 100 karakter olabilir.");

        RuleFor(x => x.Phone)
            .MaximumLength(20).When(x => !string.IsNullOrEmpty(x.Phone))
            .WithMessage("Telefon numarası en fazla 20 karakter olabilir.");

        RuleFor(x => x.Email)
            .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
            .WithMessage("Geçerli bir e-posta adresi giriniz.");
    }
}
