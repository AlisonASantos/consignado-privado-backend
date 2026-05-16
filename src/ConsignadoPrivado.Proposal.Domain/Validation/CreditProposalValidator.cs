using ConsignadoPrivado.Proposal.Domain.Entities;
using FluentValidation;

namespace ConsignadoPrivado.Proposal.Domain.Validation;

public class CreditProposalValidator : AbstractValidator<CreditProposal>
{
    public CreditProposalValidator()
    {
        RuleFor(p => p.CustomerId).NotEmpty();
        RuleFor(p => p.SimulationId).NotEmpty();
        RuleFor(p => p.AgreementId).NotEmpty();
        RuleFor(p => p.CustomerName).NotEmpty().Length(3, 200);
        RuleFor(p => p.CustomerCPF).NotEmpty().Length(11, 14);
        RuleFor(p => p.Amount).InclusiveBetween(1000m, 100000m);
        RuleFor(p => p.NumberOfInstallments).InclusiveBetween(6, 84);
        RuleFor(p => p.InterestRate).GreaterThan(0).LessThanOrEqualTo(5m);
    }
}
