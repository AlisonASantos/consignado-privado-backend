using ConsignadoPrivado.Eligibility.Domain.Entities;
using FluentValidation;

namespace ConsignadoPrivado.Eligibility.Domain.Validation;

public class EligibilityCheckValidator : AbstractValidator<EligibilityCheck>
{
    public EligibilityCheckValidator()
    {
        RuleFor(e => e.CPF)
            .NotEmpty().WithMessage("CPF é obrigatório")
            .Length(11).WithMessage("CPF deve ter 11 dígitos");

        RuleFor(e => e.CustomerId)
            .NotEmpty().WithMessage("ID do cliente é obrigatório");

        RuleFor(e => e.AgreementId)
            .NotEmpty().WithMessage("ID do convênio é obrigatório");

        RuleFor(e => e.RequestedAmount)
            .GreaterThan(0).WithMessage("Valor solicitado deve ser maior que zero");

        RuleFor(e => e.RequestedInstallments)
            .GreaterThan(0).WithMessage("Número de parcelas deve ser maior que zero");

        RuleFor(e => e.GrossIncome)
            .GreaterThan(0).WithMessage("Renda bruta deve ser maior que zero");
    }
}
