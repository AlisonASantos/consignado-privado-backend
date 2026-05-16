namespace ConsignadoPrivado.Proposal.WebApi.Features.Proposals.CreateProposal;

public class CreateProposalRequest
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
}
