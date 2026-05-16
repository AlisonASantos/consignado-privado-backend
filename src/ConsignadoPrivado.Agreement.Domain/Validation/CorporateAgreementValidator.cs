using ConsignadoPrivado.Agreement.Domain.Entities;
using FluentValidation;

namespace ConsignadoPrivado.Agreement.Domain.Validation;

public class CorporateAgreementValidator : AbstractValidator<CorporateAgreement>
{
    public CorporateAgreementValidator()
    {
        RuleFor(a => a.CompanyName).NotEmpty().Length(3, 200);
        RuleFor(a => a.CNPJ).NotEmpty().Length(14, 18);
        RuleFor(a => a.ContactEmail).NotEmpty().EmailAddress();
        RuleFor(a => a.MaxLoanAmount).GreaterThan(0);
        RuleFor(a => a.MinLoanAmount).GreaterThan(0).LessThanOrEqualTo(a => a.MaxLoanAmount);
        RuleFor(a => a.InterestRate).InclusiveBetween(0, 5);
        RuleFor(a => a.MaxInstallments).GreaterThan(0);
        RuleFor(a => a.MinInstallments).GreaterThan(0).LessThanOrEqualTo(a => a.MaxInstallments);
        RuleFor(a => a.MaxMarginPercentage).InclusiveBetween(0, 100);
        RuleFor(a => a.EndDate).GreaterThan(a => a.StartDate);
    }
}
