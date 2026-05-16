using ConsignadoPrivado.Customer.Domain.Enums;

namespace ConsignadoPrivado.Customer.Application.CreateCustomer;

public class CreateCustomerResult
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string CPF { get; set; } = string.Empty;
    public decimal AvailableMargin { get; set; }
    public CustomerStatus Status { get; set; }
}
