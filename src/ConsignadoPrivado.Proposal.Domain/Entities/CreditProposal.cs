using ConsignadoPrivado.Common;
using ConsignadoPrivado.Common.Validation;
using ConsignadoPrivado.Proposal.Domain.Enums;
using ConsignadoPrivado.Proposal.Domain.Validation;

namespace ConsignadoPrivado.Proposal.Domain.Entities;

public class CreditProposal : BaseEntity
{
    public Guid SimulationId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid AgreementId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerCPF { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int NumberOfInstallments { get; set; }
    public decimal MonthlyPayment { get; set; }
    public decimal InterestRate { get; set; }
    public decimal TotalAmount { get; set; }
    public ProposalStatus Status { get; set; }

    public CreditProposal()
    {
        Status = ProposalStatus.Created;
    }

    public void SendToCreditAnalysis()
    {
        if (Status != ProposalStatus.Created)
            throw new InvalidOperationException("Proposta deve estar no status 'Criada' para enviar à análise de crédito");
        Status = ProposalStatus.CreditAnalysis;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Approve()
    {
        if (Status != ProposalStatus.CreditAnalysis)
            throw new InvalidOperationException("Proposta deve estar em 'Análise de Crédito' para ser aprovada");
        Status = ProposalStatus.Approved;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SendToFormalization()
    {
        if (Status != ProposalStatus.Approved)
            throw new InvalidOperationException("Proposta deve estar 'Aprovada' para formalização");
        Status = ProposalStatus.Formalization;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SendToPayrollRegistration()
    {
        if (Status != ProposalStatus.Formalization)
            throw new InvalidOperationException("Proposta deve estar em 'Formalização' para averbação");
        Status = ProposalStatus.PayrollRegistration;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Disburse()
    {
        if (Status != ProposalStatus.PayrollRegistration)
            throw new InvalidOperationException("Proposta deve estar em 'Averbação' para liberação");
        Status = ProposalStatus.Disbursed;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status == ProposalStatus.Disbursed)
            throw new InvalidOperationException("Proposta já liberada não pode ser cancelada");
        Status = ProposalStatus.Cancelled;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reject()
    {
        if (Status != ProposalStatus.CreditAnalysis)
            throw new InvalidOperationException("Proposta deve estar em 'Análise de Crédito' para ser rejeitada");
        Status = ProposalStatus.Rejected;
        UpdatedAt = DateTime.UtcNow;
    }

    public ValidationResultDetail Validate()
    {
        var validator = new CreditProposalValidator();
        var result = validator.Validate(this);
        return new ValidationResultDetail
        {
            IsValid = result.IsValid,
            Errors = result.Errors.Select(o => (ValidationErrorDetail)o)
        };
    }
}
