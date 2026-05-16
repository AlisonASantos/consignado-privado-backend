using MediatR;

namespace ConsignadoPrivado.Customer.Application.CreateCustomer;

public class CreateCustomerCommand : IRequest<CreateCustomerResult>
{
    public string FullName { get; set; } = string.Empty;
    public string CPF { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public decimal TotalMargin { get; set; }
}
