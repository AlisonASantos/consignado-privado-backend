using ConsignadoPrivado.Proposal.Domain.Enums;

namespace ConsignadoPrivado.Proposal.WebApi.Features.Proposals.CreateProposal;

public class CreateProposalResponse
{
    public Guid Id { get; set; }
    public ProposalStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
