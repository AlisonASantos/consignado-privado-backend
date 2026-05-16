using ConsignadoPrivado.Eligibility.Domain.Enums;

namespace ConsignadoPrivado.Eligibility.Domain.Events;

public class EligibilityValidatedEvent
{
    public Guid EligibilityCheckId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid AgreementId { get; set; }
    public EligibilityStatus Status { get; set; }
    public IneligibilityReason Reason { get; set; }
    public DateTime ValidatedAt { get; set; }
}
