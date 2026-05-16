using FluentValidation;

namespace ConsignadoPrivado.Customer.Application.CreateCustomer;

public class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerCommandValidator()
    {
        RuleFor(c => c.FullName).NotEmpty().Length(3, 200);
        RuleFor(c => c.CPF).NotEmpty().Length(11, 14);
        RuleFor(c => c.Email).NotEmpty().EmailAddress();
        RuleFor(c => c.Phone).NotEmpty();
        RuleFor(c => c.BirthDate).LessThan(DateTime.UtcNow.AddYears(-18));
        RuleFor(c => c.TotalMargin).GreaterThanOrEqualTo(0);
    }
}
