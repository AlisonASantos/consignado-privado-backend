using MediatR;

namespace ConsignadoPrivado.Agreement.Application.GetAgreement;

public class GetAgreementCommand : IRequest<GetAgreementResult>
{
    public Guid Id { get; set; }
}
