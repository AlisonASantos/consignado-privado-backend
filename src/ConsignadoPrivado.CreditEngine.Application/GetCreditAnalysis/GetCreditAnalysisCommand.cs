using MediatR;

namespace ConsignadoPrivado.CreditEngine.Application.GetCreditAnalysis;

public class GetCreditAnalysisCommand : IRequest<GetCreditAnalysisResult>
{
    public Guid Id { get; set; }
}
