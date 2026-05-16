using ConsignadoPrivado.Customer.Domain.Enums;
using ConsignadoPrivado.Customer.Unit.Domain.Entities.TestData;
using FluentAssertions;
using Xunit;

namespace ConsignadoPrivado.Customer.Unit.Domain.Entities;

public class CustomerProfileTests
{
    [Fact(DisplayName = "Given valid data When creating customer Then status is Active")]
    public void CreateCustomer_ValidData_StatusActive()
    {
        var customer = CustomerProfileTestData.GenerateValid();

        customer.Status.Should().Be(CustomerStatus.Active);
    }

    [Fact(DisplayName = "Given active customer When deactivating Then status is Inactive")]
    public void Deactivate_ActiveCustomer_StatusInactive()
    {
        var customer = CustomerProfileTestData.GenerateValid();

        customer.Deactivate();

        customer.Status.Should().Be(CustomerStatus.Inactive);
    }

    [Fact(DisplayName = "Given inactive customer When activating Then status is Active")]
    public void Activate_InactiveCustomer_StatusActive()
    {
        var customer = CustomerProfileTestData.GenerateValid();
        customer.Deactivate();

        customer.Activate();

        customer.Status.Should().Be(CustomerStatus.Active);
    }

    [Fact(DisplayName = "Given customer When blocking Then status is Blocked")]
    public void Block_Customer_StatusBlocked()
    {
        var customer = CustomerProfileTestData.GenerateValid();

        customer.Block();

        customer.Status.Should().Be(CustomerStatus.Blocked);
    }

    [Fact(DisplayName = "Given sufficient margin When consuming Then margin is updated")]
    public void ConsumeMargin_SufficientMargin_Updated()
    {
        var customer = CustomerProfileTestData.GenerateValid();
        customer.TotalMargin = 10000m;
        customer.AvailableMargin = 10000m;
        customer.UsedMargin = 0m;

        customer.ConsumeMargin(3000m);

        customer.UsedMargin.Should().Be(3000m);
        customer.AvailableMargin.Should().Be(7000m);
    }

    [Fact(DisplayName = "Given insufficient margin When consuming Then throws exception")]
    public void ConsumeMargin_InsufficientMargin_ThrowsException()
    {
        var customer = CustomerProfileTestData.GenerateValid();
        customer.TotalMargin = 1000m;
        customer.AvailableMargin = 1000m;

        var act = () => customer.ConsumeMargin(5000m);

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact(DisplayName = "Given used margin When releasing Then margin is updated")]
    public void ReleaseMargin_UsedMargin_Updated()
    {
        var customer = CustomerProfileTestData.GenerateValid();
        customer.TotalMargin = 10000m;
        customer.UsedMargin = 3000m;
        customer.AvailableMargin = 7000m;

        customer.ReleaseMargin(3000m);

        customer.UsedMargin.Should().Be(0m);
        customer.AvailableMargin.Should().Be(10000m);
    }

    [Fact(DisplayName = "Given valid customer When validating Then returns valid")]
    public void Validate_ValidCustomer_ReturnsValid()
    {
        var customer = CustomerProfileTestData.GenerateValid();

        var result = customer.Validate();

        result.IsValid.Should().BeTrue();
    }
}
