using ConsignadoPrivado.CreditEngine.Domain.Enums;

namespace ConsignadoPrivado.CreditEngine.Application.CreateCreditAnalysis;

public class CreateCreditAnalysisResult
{
    public Guid Id { get; set; }
    public Guid ProposalId { get; set; }
    public int Score { get; set; }
    public RiskLevel RiskLevel { get; set; }
    public decimal ApprovedAmount { get; set; }
    public AnalysisResult Result { get; set; }
    public DateTime? AnalyzedAt { get; set; }
}
