using FluentValidation;

namespace ConsignadoPrivado.CreditEngine.Application.CreateCreditAnalysis;

public class CreateCreditAnalysisCommandValidator : AbstractValidator<CreateCreditAnalysisCommand>
{
    public CreateCreditAnalysisCommandValidator()
    {
        RuleFor(c => c.ProposalId).NotEmpty();
        RuleFor(c => c.CustomerId).NotEmpty();
        RuleFor(c => c.CustomerCPF).NotEmpty().Length(11, 14);
        RuleFor(c => c.Score).InclusiveBetween(0, 1000);
        RuleFor(c => c.BureauConsulted).NotEmpty();
        RuleFor(c => c.RequestedAmount).GreaterThan(0);
    }
}
