using AutoMapper;
using ConsignadoPrivado.Proposal.Domain.Entities;

namespace ConsignadoPrivado.Proposal.Application.GetProposal;

public class GetProposalProfile : Profile
{
    public GetProposalProfile()
    {
        CreateMap<CreditProposal, GetProposalResult>();
    }
}
