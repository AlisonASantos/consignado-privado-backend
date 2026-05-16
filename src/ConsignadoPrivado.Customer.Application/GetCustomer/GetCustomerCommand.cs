using MediatR;

namespace ConsignadoPrivado.Customer.Application.GetCustomer;

public class GetCustomerCommand : IRequest<GetCustomerResult>
{
    public Guid Id { get; set; }
}
