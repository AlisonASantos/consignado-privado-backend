using AutoMapper;
using ConsignadoPrivado.Agreement.Domain.Entities;

namespace ConsignadoPrivado.Agreement.Application.CreateAgreement;

public class CreateAgreementMappingProfile : Profile
{
    public CreateAgreementMappingProfile()
    {
        CreateMap<CreateAgreementCommand, CorporateAgreement>();
        CreateMap<CorporateAgreement, CreateAgreementResult>();
    }
}
