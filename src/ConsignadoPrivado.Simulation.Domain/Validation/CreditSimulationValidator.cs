using ConsignadoPrivado.Simulation.Domain.Entities;
using FluentValidation;

namespace ConsignadoPrivado.Simulation.Domain.Validation;

public class CreditSimulationValidator : AbstractValidator<CreditSimulation>
{
    public CreditSimulationValidator()
    {
        RuleFor(s => s.CustomerId).NotEmpty().WithMessage("CustomerId é obrigatório");
        RuleFor(s => s.CustomerName).NotEmpty().Length(3, 200).WithMessage("Nome do cliente deve ter entre 3 e 200 caracteres");
        RuleFor(s => s.RequestedAmount).InclusiveBetween(1000m, 100000m).WithMessage("Valor deve estar entre R$ 1.000 e R$ 100.000");
        RuleFor(s => s.NumberOfInstallments).InclusiveBetween(6, 84).WithMessage("Parcelas devem estar entre 6 e 84");
        RuleFor(s => s.InterestRate).GreaterThan(0).LessThanOrEqualTo(5m).WithMessage("Taxa de juros deve estar entre 0 e 5% a.m.");
    }
}
