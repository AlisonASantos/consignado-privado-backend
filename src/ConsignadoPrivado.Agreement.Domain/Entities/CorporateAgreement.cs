using ConsignadoPrivado.Common;
using ConsignadoPrivado.Common.Validation;
using ConsignadoPrivado.Agreement.Domain.Enums;
using ConsignadoPrivado.Agreement.Domain.Validation;

namespace ConsignadoPrivado.Agreement.Domain.Entities;

public class CorporateAgreement : BaseEntity
{
    public string CompanyName { get; set; } = string.Empty;
    public string CNPJ { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public decimal MaxLoanAmount { get; set; }
    public decimal MinLoanAmount { get; set; }
    public decimal InterestRate { get; set; }
    public int MaxInstallments { get; set; }
    public int MinInstallments { get; set; }
    public decimal MaxMarginPercentage { get; set; }
    public AgreementStatus Status { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public CorporateAgreement()
    {
        Status = AgreementStatus.Active;
    }

    public void Activate()
    {
        if (EndDate < DateTime.UtcNow)
            throw new InvalidOperationException("Não é possível ativar um convênio expirado");

        Status = AgreementStatus.Active;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        Status = AgreementStatus.Inactive;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Suspend()
    {
        Status = AgreementStatus.Suspended;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Expire()
    {
        Status = AgreementStatus.Expired;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsValidForLoan(decimal amount, int installments)
    {
        return Status == AgreementStatus.Active
            && amount >= MinLoanAmount
            && amount <= MaxLoanAmount
            && installments >= MinInstallments
            && installments <= MaxInstallments
            && EndDate > DateTime.UtcNow;
    }

    public ValidationResultDetail Validate()
    {
        var validator = new CorporateAgreementValidator();
        var result = validator.Validate(this);
        return new ValidationResultDetail
        {
            IsValid = result.IsValid,
            Errors = result.Errors.Select(o => (ValidationErrorDetail)o)
        };
    }
}
