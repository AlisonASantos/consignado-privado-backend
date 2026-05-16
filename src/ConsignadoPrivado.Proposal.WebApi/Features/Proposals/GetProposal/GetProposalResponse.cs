using ConsignadoPrivado.Proposal.Domain.Enums;

namespace ConsignadoPrivado.Proposal.WebApi.Features.Proposals.GetProposal;

public class GetProposalResponse
{
    public Guid Id { get; set; }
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
    public DateTime CreatedAt { get; set; }
}
