using ConsignadoPrivado.Customer.Domain.Entities;

namespace ConsignadoPrivado.Customer.Domain.Events;

public class CustomerRegisteredEvent
{
    public CustomerProfile Customer { get; }
    public DateTime OccurredAt { get; }

    public CustomerRegisteredEvent(CustomerProfile customer)
    {
        Customer = customer;
        OccurredAt = DateTime.UtcNow;
    }
}
