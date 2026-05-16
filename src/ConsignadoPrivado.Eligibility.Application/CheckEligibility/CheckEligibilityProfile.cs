using AutoMapper;
using ConsignadoPrivado.Eligibility.Domain.Entities;

namespace ConsignadoPrivado.Eligibility.Application.CheckEligibility;

public class CheckEligibilityProfile : Profile
{
    public CheckEligibilityProfile()
    {
        CreateMap<CheckEligibilityCommand, EligibilityCheck>();
        CreateMap<EligibilityCheck, CheckEligibilityResult>()
            .ForMember(dest => dest.IsEligible, opt => opt.MapFrom(src => src.IsEligible()));
    }
}
