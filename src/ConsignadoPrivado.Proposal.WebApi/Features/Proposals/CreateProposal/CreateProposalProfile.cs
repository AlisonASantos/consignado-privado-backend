using AutoMapper;
using ConsignadoPrivado.Proposal.Application.CreateProposal;

namespace ConsignadoPrivado.Proposal.WebApi.Features.Proposals.CreateProposal;

public class CreateProposalProfile : Profile
{
    public CreateProposalProfile()
    {
        CreateMap<CreateProposalRequest, CreateProposalCommand>();
        CreateMap<CreateProposalResult, CreateProposalResponse>();
    }
}
