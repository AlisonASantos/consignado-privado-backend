using AutoMapper;
using ConsignadoPrivado.CreditEngine.Domain.Entities;

namespace ConsignadoPrivado.CreditEngine.Application.CreateCreditAnalysis;

public class CreateCreditAnalysisProfile : Profile
{
    public CreateCreditAnalysisProfile()
    {
        CreateMap<CreateCreditAnalysisCommand, CreditAnalysis>();
        CreateMap<CreditAnalysis, CreateCreditAnalysisResult>();
    }
}
