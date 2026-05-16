using ConsignadoPrivado.Customer.Domain.Enums;

namespace ConsignadoPrivado.Customer.Application.GetCustomer;

public class GetCustomerResult
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string CPF { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public decimal AvailableMargin { get; set; }
    public decimal TotalMargin { get; set; }
    public decimal UsedMargin { get; set; }
    public CustomerStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
