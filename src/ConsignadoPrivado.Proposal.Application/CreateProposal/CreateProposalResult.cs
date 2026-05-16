using ConsignadoPrivado.Proposal.Domain.Enums;

namespace ConsignadoPrivado.Proposal.Application.CreateProposal;

public class CreateProposalResult
{
    public Guid Id { get; set; }
    public ProposalStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
