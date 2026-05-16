using AutoMapper;
using ConsignadoPrivado.Proposal.Domain.Entities;

namespace ConsignadoPrivado.Proposal.Application.CreateProposal;

public class CreateProposalProfile : Profile
{
    public CreateProposalProfile()
    {
        CreateMap<CreateProposalCommand, CreditProposal>();
        CreateMap<CreditProposal, CreateProposalResult>();
    }
}
