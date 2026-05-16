using FluentValidation;

namespace ConsignadoPrivado.Proposal.Application.CreateProposal;

public class CreateProposalCommandValidator : AbstractValidator<CreateProposalCommand>
{
    public CreateProposalCommandValidator()
    {
        RuleFor(c => c.SimulationId).NotEmpty();
        RuleFor(c => c.CustomerId).NotEmpty();
        RuleFor(c => c.AgreementId).NotEmpty();
        RuleFor(c => c.CustomerName).NotEmpty().Length(3, 200);
        RuleFor(c => c.CustomerCPF).NotEmpty().Length(11, 14);
        RuleFor(c => c.Amount).InclusiveBetween(1000m, 100000m);
        RuleFor(c => c.NumberOfInstallments).InclusiveBetween(6, 84);
        RuleFor(c => c.InterestRate).GreaterThan(0).LessThanOrEqualTo(5m);
    }
}
