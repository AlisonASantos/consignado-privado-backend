using Bogus;
using ConsignadoPrivado.Proposal.Application.CreateProposal;

namespace ConsignadoPrivado.Proposal.Unit.Application.CreateProposal.TestData;

public static class CreateProposalHandlerTestData
{
    private static readonly Faker<CreateProposalCommand> CommandFaker = new Faker<CreateProposalCommand>()
        .RuleFor(c => c.SimulationId, f => Guid.NewGuid())
        .RuleFor(c => c.CustomerId, f => Guid.NewGuid())
        .RuleFor(c => c.AgreementId, f => Guid.NewGuid())
        .RuleFor(c => c.CustomerName, f => f.Person.FullName)
        .RuleFor(c => c.CustomerCPF, f => f.Random.ReplaceNumbers("###########"))
        .RuleFor(c => c.Amount, f => f.Finance.Amount(1000, 100000))
        .RuleFor(c => c.NumberOfInstallments, f => f.Random.Int(6, 84))
        .RuleFor(c => c.MonthlyPayment, f => f.Finance.Amount(100, 5000))
        .RuleFor(c => c.InterestRate, f => Math.Round(f.Random.Decimal(0.5m, 2.5m), 4))
        .RuleFor(c => c.TotalAmount, f => f.Finance.Amount(1000, 200000));

    public static CreateProposalCommand GenerateValidCommand() => CommandFaker.Generate();
}
