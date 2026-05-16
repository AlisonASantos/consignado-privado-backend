using ConsignadoPrivado.Agreement.Domain.Entities;

namespace ConsignadoPrivado.Agreement.Domain.Events;

public class AgreementCreatedEvent
{
    public CorporateAgreement Agreement { get; }
    public DateTime OccurredAt { get; }

    public AgreementCreatedEvent(CorporateAgreement agreement)
    {
        Agreement = agreement;
        OccurredAt = DateTime.UtcNow;
    }
}
