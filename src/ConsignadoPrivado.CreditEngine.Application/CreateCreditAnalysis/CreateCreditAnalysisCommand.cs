using MediatR;

namespace ConsignadoPrivado.CreditEngine.Application.CreateCreditAnalysis;

public class CreateCreditAnalysisCommand : IRequest<CreateCreditAnalysisResult>
{
    public Guid ProposalId { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerCPF { get; set; } = string.Empty;
    public int Score { get; set; }
    public string BureauConsulted { get; set; } = string.Empty;
    public decimal RequestedAmount { get; set; }
    public int RequestedInstallments { get; set; }
}
