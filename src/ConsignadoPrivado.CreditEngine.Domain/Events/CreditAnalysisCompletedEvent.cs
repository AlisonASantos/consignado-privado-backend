using ConsignadoPrivado.CreditEngine.Domain.Entities;

namespace ConsignadoPrivado.CreditEngine.Domain.Events;

public class CreditAnalysisCompletedEvent
{
    public CreditAnalysis Analysis { get; }
    public DateTime OccurredAt { get; }

    public CreditAnalysisCompletedEvent(CreditAnalysis analysis)
    {
        Analysis = analysis;
        OccurredAt = DateTime.UtcNow;
    }
}
