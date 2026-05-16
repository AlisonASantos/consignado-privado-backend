using Bogus;
using ConsignadoPrivado.Proposal.Domain.Entities;
using ConsignadoPrivado.Proposal.Domain.Enums;

namespace ConsignadoPrivado.Proposal.Unit.Domain.Entities.TestData;

public static class CreditProposalTestData
{
    private static readonly Faker<CreditProposal> ProposalFaker = new Faker<CreditProposal>()
        .RuleFor(p => p.Id, f => Guid.NewGuid())
        .RuleFor(p => p.SimulationId, f => Guid.NewGuid())
        .RuleFor(p => p.CustomerId, f => Guid.NewGuid())
        .RuleFor(p => p.AgreementId, f => Guid.NewGuid())
        .RuleFor(p => p.CustomerName, f => f.Person.FullName)
        .RuleFor(p => p.CustomerCPF, f => f.Random.ReplaceNumbers("###########"))
        .RuleFor(p => p.Amount, f => f.Finance.Amount(1000, 100000))
        .RuleFor(p => p.NumberOfInstallments, f => f.Random.Int(6, 84))
        .RuleFor(p => p.MonthlyPayment, f => f.Finance.Amount(100, 5000))
        .RuleFor(p => p.InterestRate, f => f.Random.Decimal(0.5m, 2.5m))
        .RuleFor(p => p.TotalAmount, f => f.Finance.Amount(1000, 200000))
        .RuleFor(p => p.Status, ProposalStatus.Created);

    public static CreditProposal GenerateValid() => ProposalFaker.Generate();
}
