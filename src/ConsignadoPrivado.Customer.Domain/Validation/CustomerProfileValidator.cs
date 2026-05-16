using ConsignadoPrivado.Customer.Domain.Entities;
using FluentValidation;

namespace ConsignadoPrivado.Customer.Domain.Validation;

public class CustomerProfileValidator : AbstractValidator<CustomerProfile>
{
    public CustomerProfileValidator()
    {
        RuleFor(c => c.FullName).NotEmpty().Length(3, 200);
        RuleFor(c => c.CPF).NotEmpty().Length(11, 14);
        RuleFor(c => c.Email).NotEmpty().EmailAddress();
        RuleFor(c => c.Phone).NotEmpty().Matches(@"^\+?[1-9]\d{1,14}$");
        RuleFor(c => c.BirthDate).LessThan(DateTime.UtcNow.AddYears(-18)).WithMessage("Cliente deve ter no mínimo 18 anos");
        RuleFor(c => c.TotalMargin).GreaterThanOrEqualTo(0);
    }
}
