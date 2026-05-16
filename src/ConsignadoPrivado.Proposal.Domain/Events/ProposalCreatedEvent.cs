using ConsignadoPrivado.Proposal.Domain.Entities;

namespace ConsignadoPrivado.Proposal.Domain.Events;

public class ProposalCreatedEvent
{
    public CreditProposal Proposal { get; }
    public DateTime OccurredAt { get; }

    public ProposalCreatedEvent(CreditProposal proposal)
    {
        Proposal = proposal;
        OccurredAt = DateTime.UtcNow;
    }
}
