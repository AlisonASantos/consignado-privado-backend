using ConsignadoPrivado.Common;
using ConsignadoPrivado.Common.Validation;
using ConsignadoPrivado.CreditEngine.Domain.Enums;
using ConsignadoPrivado.CreditEngine.Domain.Validation;

namespace ConsignadoPrivado.CreditEngine.Domain.Entities;

public class CreditAnalysis : BaseEntity
{
    public Guid ProposalId { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerCPF { get; set; } = string.Empty;
    public int Score { get; set; }
    public RiskLevel RiskLevel { get; set; }
    public string BureauConsulted { get; set; } = string.Empty;
    public decimal RequestedAmount { get; set; }
    public decimal ApprovedAmount { get; set; }
    public int ApprovedInstallments { get; set; }
    public AnalysisResult Result { get; set; }
    public string Observations { get; set; } = string.Empty;
    public DateTime? AnalyzedAt { get; set; }

    public CreditAnalysis()
    {
        Result = AnalysisResult.Pending;
    }

    public void Analyze()
    {
        AnalyzedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;

        if (Score >= 700)
        {
            RiskLevel = RiskLevel.Low;
            Result = AnalysisResult.Approved;
            ApprovedAmount = RequestedAmount;
        }
        else if (Score >= 500)
        {
            RiskLevel = RiskLevel.Medium;
            Result = AnalysisResult.Approved;
            ApprovedAmount = Math.Round(RequestedAmount * 0.8m, 2);
        }
        else if (Score >= 300)
        {
            RiskLevel = RiskLevel.High;
            Result = AnalysisResult.ManualReview;
            ApprovedAmount = Math.Round(RequestedAmount * 0.5m, 2);
        }
        else
        {
            RiskLevel = RiskLevel.VeryHigh;
            Result = AnalysisResult.Rejected;
            ApprovedAmount = 0;
        }
    }

    public ValidationResultDetail Validate()
    {
        var validator = new CreditAnalysisValidator();
        var result = validator.Validate(this);
        return new ValidationResultDetail
        {
            IsValid = result.IsValid,
            Errors = result.Errors.Select(o => (ValidationErrorDetail)o)
        };
    }
}
