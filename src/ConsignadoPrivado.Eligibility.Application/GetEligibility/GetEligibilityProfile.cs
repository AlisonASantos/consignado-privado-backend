using AutoMapper;
using ConsignadoPrivado.Eligibility.Domain.Entities;

namespace ConsignadoPrivado.Eligibility.Application.GetEligibility;

public class GetEligibilityProfile : Profile
{
    public GetEligibilityProfile()
    {
        CreateMap<EligibilityCheck, GetEligibilityResult>()
            .ForMember(dest => dest.IsEligible, opt => opt.MapFrom(src => src.IsEligible()));
    }
}
