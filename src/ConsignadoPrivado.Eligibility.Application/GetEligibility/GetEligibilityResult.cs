using ConsignadoPrivado.Eligibility.Domain.Enums;

namespace ConsignadoPrivado.Eligibility.Application.GetEligibility;

public class GetEligibilityResult
{
    public Guid Id { get; set; }
    public string CPF { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public Guid AgreementId { get; set; }
    public decimal RequestedAmount { get; set; }
    public int RequestedInstallments { get; set; }
    public decimal GrossIncome { get; set; }
    public decimal AvailableMargin { get; set; }
    public EligibilityStatus Status { get; set; }
    public IneligibilityReason Reason { get; set; }
    public decimal CalculatedMaxLoanAmount { get; set; }
    public bool IsEligible { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
