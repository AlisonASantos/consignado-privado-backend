using ConsignadoPrivado.Proposal.Domain.Enums;

namespace ConsignadoPrivado.Proposal.Domain.Events;

public class ProposalStatusChangedEvent
{
    public Guid ProposalId { get; }
    public ProposalStatus OldStatus { get; }
    public ProposalStatus NewStatus { get; }
    public DateTime OccurredAt { get; }

    public ProposalStatusChangedEvent(Guid proposalId, ProposalStatus oldStatus, ProposalStatus newStatus)
    {
        ProposalId = proposalId;
        OldStatus = oldStatus;
        NewStatus = newStatus;
        OccurredAt = DateTime.UtcNow;
    }
}
