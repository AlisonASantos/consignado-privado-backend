using AutoMapper;
using ConsignadoPrivado.Proposal.Application.GetProposal;

namespace ConsignadoPrivado.Proposal.WebApi.Features.Proposals.GetProposal;

public class GetProposalProfile : Profile
{
    public GetProposalProfile()
    {
        CreateMap<GetProposalResult, GetProposalResponse>();
    }
}
