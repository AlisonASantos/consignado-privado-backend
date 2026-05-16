using Bogus;
using ConsignadoPrivado.CreditEngine.Application.CreateCreditAnalysis;

namespace ConsignadoPrivado.CreditEngine.Unit.Application.CreateCreditAnalysis.TestData;

public static class CreateCreditAnalysisHandlerTestData
{
    private static readonly Faker<CreateCreditAnalysisCommand> CommandFaker = new Faker<CreateCreditAnalysisCommand>()
        .RuleFor(c => c.ProposalId, f => Guid.NewGuid())
        .RuleFor(c => c.CustomerId, f => Guid.NewGuid())
        .RuleFor(c => c.CustomerCPF, f => f.Random.ReplaceNumbers("###########"))
        .RuleFor(c => c.Score, f => f.Random.Int(0, 1000))
        .RuleFor(c => c.BureauConsulted, f => f.PickRandom("Serasa", "Boa Vista", "Quod"))
        .RuleFor(c => c.RequestedAmount, f => f.Finance.Amount(1000, 100000))
        .RuleFor(c => c.RequestedInstallments, f => f.Random.Int(6, 84));

    public static CreateCreditAnalysisCommand GenerateValidCommand() => CommandFaker.Generate();
}
