using ConsignadoPrivado.Common;
using ConsignadoPrivado.Common.Validation;
using ConsignadoPrivado.Customer.Domain.Enums;
using ConsignadoPrivado.Customer.Domain.Validation;

namespace ConsignadoPrivado.Customer.Domain.Entities;

public class CustomerProfile : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string CPF { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public decimal AvailableMargin { get; set; }
    public decimal TotalMargin { get; set; }
    public decimal UsedMargin { get; set; }
    public CustomerStatus Status { get; set; }

    public CustomerProfile()
    {
        Status = CustomerStatus.Active;
    }

    public void Activate()
    {
        Status = CustomerStatus.Active;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        Status = CustomerStatus.Inactive;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Block()
    {
        Status = CustomerStatus.Blocked;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool HasAvailableMargin(decimal amount)
    {
        return AvailableMargin >= amount;
    }

    public void ConsumeMargin(decimal amount)
    {
        if (!HasAvailableMargin(amount))
            throw new InvalidOperationException("Margem insuficiente para o valor solicitado");

        UsedMargin += amount;
        AvailableMargin = TotalMargin - UsedMargin;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ReleaseMargin(decimal amount)
    {
        UsedMargin -= amount;
        if (UsedMargin < 0) UsedMargin = 0;
        AvailableMargin = TotalMargin - UsedMargin;
        UpdatedAt = DateTime.UtcNow;
    }

    public ValidationResultDetail Validate()
    {
        var validator = new CustomerProfileValidator();
        var result = validator.Validate(this);
        return new ValidationResultDetail
        {
            IsValid = result.IsValid,
            Errors = result.Errors.Select(o => (ValidationErrorDetail)o)
        };
    }
}
