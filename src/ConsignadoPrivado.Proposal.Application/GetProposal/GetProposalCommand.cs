using MediatR;

namespace ConsignadoPrivado.Proposal.Application.GetProposal;

public class GetProposalCommand : IRequest<GetProposalResult>
{
    public Guid Id { get; set; }
}
