using AutoMapper;
using ConsignadoPrivado.Agreement.Domain.Entities;

namespace ConsignadoPrivado.Agreement.Application.GetAgreement;

public class GetAgreementMappingProfile : Profile
{
    public GetAgreementMappingProfile()
    {
        CreateMap<CorporateAgreement, GetAgreementResult>();
    }
}
