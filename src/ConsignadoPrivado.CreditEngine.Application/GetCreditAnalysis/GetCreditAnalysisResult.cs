using ConsignadoPrivado.CreditEngine.Domain.Enums;

namespace ConsignadoPrivado.CreditEngine.Application.GetCreditAnalysis;

public class GetCreditAnalysisResult
{
    public Guid Id { get; set; }
    public Guid ProposalId { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerCPF { get; set; } = string.Empty;
    public int Score { get; set; }
    public RiskLevel RiskLevel { get; set; }
    public string BureauConsulted { get; set; } = string.Empty;
    public decimal RequestedAmount { get; set; }
    public decimal ApprovedAmount { get; set; }
    public AnalysisResult Result { get; set; }
    public string Observations { get; set; } = string.Empty;
    public DateTime? AnalyzedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
