using MediatR;

namespace ConsignadoPrivado.Eligibility.Application.GetEligibility;

public class GetEligibilityCommand : IRequest<GetEligibilityResult>
{
    public Guid Id { get; set; }
}
