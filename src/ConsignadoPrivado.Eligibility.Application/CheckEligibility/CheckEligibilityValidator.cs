using FluentValidation;

namespace ConsignadoPrivado.Eligibility.Application.CheckEligibility;

public class CheckEligibilityValidator : AbstractValidator<CheckEligibilityCommand>
{
    public CheckEligibilityValidator()
    {
        RuleFor(c => c.CPF)
            .NotEmpty().WithMessage("CPF é obrigatório")
            .Length(11).WithMessage("CPF deve ter 11 dígitos");

        RuleFor(c => c.CustomerId)
            .NotEmpty().WithMessage("ID do cliente é obrigatório");

        RuleFor(c => c.AgreementId)
            .NotEmpty().WithMessage("ID do convênio é obrigatório");

        RuleFor(c => c.RequestedAmount)
            .GreaterThan(0).WithMessage("Valor solicitado deve ser maior que zero");

        RuleFor(c => c.RequestedInstallments)
            .GreaterThan(0).WithMessage("Número de parcelas deve ser maior que zero");

        RuleFor(c => c.GrossIncome)
            .GreaterThan(0).WithMessage("Renda bruta deve ser maior que zero");

        RuleFor(c => c.AvailableMargin)
            .GreaterThanOrEqualTo(0).WithMessage("Margem disponível não pode ser negativa");

        RuleFor(c => c.MaxMarginPercentage)
            .InclusiveBetween(1, 100).WithMessage("Percentual máximo de margem deve estar entre 1% e 100%");
    }
}
