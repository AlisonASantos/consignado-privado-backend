using ConsignadoPrivado.CreditEngine.Domain.Entities;
using FluentValidation;

namespace ConsignadoPrivado.CreditEngine.Domain.Validation;

public class CreditAnalysisValidator : AbstractValidator<CreditAnalysis>
{
    public CreditAnalysisValidator()
    {
        RuleFor(a => a.ProposalId).NotEmpty();
        RuleFor(a => a.CustomerId).NotEmpty();
        RuleFor(a => a.CustomerCPF).NotEmpty().Length(11, 14);
        RuleFor(a => a.RequestedAmount).GreaterThan(0);
        RuleFor(a => a.Score).InclusiveBetween(0, 1000);
        RuleFor(a => a.BureauConsulted).NotEmpty();
    }
}
