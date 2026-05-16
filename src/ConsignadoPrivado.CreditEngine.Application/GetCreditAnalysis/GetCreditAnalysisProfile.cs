using AutoMapper;
using ConsignadoPrivado.CreditEngine.Domain.Entities;

namespace ConsignadoPrivado.CreditEngine.Application.GetCreditAnalysis;

public class GetCreditAnalysisProfile : Profile
{
    public GetCreditAnalysisProfile()
    {
        CreateMap<CreditAnalysis, GetCreditAnalysisResult>();
    }
}
