using Bogus;
using ConsignadoPrivado.CreditEngine.Domain.Entities;
using ConsignadoPrivado.CreditEngine.Domain.Enums;

namespace ConsignadoPrivado.CreditEngine.Unit.Domain.Entities.TestData;

public static class CreditAnalysisTestData
{
    private static readonly Faker<CreditAnalysis> AnalysisFaker = new Faker<CreditAnalysis>()
        .RuleFor(a => a.Id, f => Guid.NewGuid())
        .RuleFor(a => a.ProposalId, f => Guid.NewGuid())
        .RuleFor(a => a.CustomerId, f => Guid.NewGuid())
        .RuleFor(a => a.CustomerCPF, f => f.Random.ReplaceNumbers("###########"))
        .RuleFor(a => a.Score, f => f.Random.Int(0, 1000))
        .RuleFor(a => a.BureauConsulted, f => f.PickRandom("Serasa", "Boa Vista", "Quod"))
        .RuleFor(a => a.RequestedAmount, f => f.Finance.Amount(1000, 100000))
        .RuleFor(a => a.Result, AnalysisResult.Pending);

    public static CreditAnalysis GenerateWithScore(int score)
    {
        var analysis = AnalysisFaker.Generate();
        analysis.Score = score;
        return analysis;
    }

    public static CreditAnalysis GenerateValid() => AnalysisFaker.Generate();
}
