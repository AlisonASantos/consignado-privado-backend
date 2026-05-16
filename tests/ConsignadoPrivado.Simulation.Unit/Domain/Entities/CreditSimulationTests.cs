using ConsignadoPrivado.Simulation.Domain.Entities;
using ConsignadoPrivado.Simulation.Domain.Enums;
using ConsignadoPrivado.Simulation.Unit.Domain.Entities.TestData;
using FluentAssertions;
using Xunit;

namespace ConsignadoPrivado.Simulation.Unit.Domain.Entities;

public class CreditSimulationTests
{
    [Fact(DisplayName = "Given valid simulation When CalculatePrice Then should compute correct values")]
    public void Given_ValidSimulation_When_CalculatePrice_Then_ShouldComputeValues()
    {
        var simulation = CreditSimulationTestData.GenerateValid();
        simulation.RequestedAmount = 10000m;
        simulation.NumberOfInstallments = 12;
        simulation.InterestRate = 1.5m;

        simulation.CalculatePrice();

        simulation.MonthlyPayment.Should().BeGreaterThan(0);
        simulation.TotalAmount.Should().BeGreaterThan(simulation.RequestedAmount);
        simulation.IOF.Should().BeGreaterThan(0);
        simulation.CET.Should().BeGreaterThan(0);
        simulation.Method.Should().Be(CalculationMethod.PRICE);
    }

    [Fact(DisplayName = "Given valid simulation When CalculateSAC Then should compute correct values")]
    public void Given_ValidSimulation_When_CalculateSAC_Then_ShouldComputeValues()
    {
        var simulation = CreditSimulationTestData.GenerateValid();
        simulation.RequestedAmount = 10000m;
        simulation.NumberOfInstallments = 12;
        simulation.InterestRate = 1.5m;

        simulation.CalculateSAC();

        simulation.MonthlyPayment.Should().BeGreaterThan(0);
        simulation.TotalAmount.Should().BeGreaterThan(simulation.RequestedAmount);
        simulation.Method.Should().Be(CalculationMethod.SAC);
    }

    [Fact(DisplayName = "Given simulation When MarkAsProposalGenerated Then status should be ProposalGenerated")]
    public void Given_Simulation_When_MarkAsProposalGenerated_Then_StatusShouldChange()
    {
        var simulation = CreditSimulationTestData.GenerateValid();

        simulation.MarkAsProposalGenerated();

        simulation.Status.Should().Be(SimulationStatus.ProposalGenerated);
        simulation.UpdatedAt.Should().NotBeNull();
    }

    [Fact(DisplayName = "Given simulation When Expire Then status should be Expired")]
    public void Given_Simulation_When_Expire_Then_StatusShouldBeExpired()
    {
        var simulation = CreditSimulationTestData.GenerateValid();

        simulation.Expire();

        simulation.Status.Should().Be(SimulationStatus.Expired);
    }

    [Fact(DisplayName = "Given valid data When Validate Then should return valid")]
    public void Given_ValidData_When_Validate_Then_ShouldReturnValid()
    {
        var simulation = CreditSimulationTestData.GenerateValid();

        var result = simulation.Validate();

        result.IsValid.Should().BeTrue();
    }

    [Fact(DisplayName = "Given invalid data When Validate Then should return invalid")]
    public void Given_InvalidData_When_Validate_Then_ShouldReturnInvalid()
    {
        var simulation = CreditSimulationTestData.GenerateInvalid();

        var result = simulation.Validate();

        result.IsValid.Should().BeFalse();
        result.Errors.Should().NotBeEmpty();
    }

    [Fact(DisplayName = "PRICE calculation monthly payment should be constant")]
    public void Price_MonthlyPayment_ShouldBeConstant()
    {
        var simulation = CreditSimulationTestData.GenerateValid();
        simulation.RequestedAmount = 50000m;
        simulation.NumberOfInstallments = 24;
        simulation.InterestRate = 2.0m;

        simulation.CalculatePrice();

        var expectedTotal = simulation.MonthlyPayment * simulation.NumberOfInstallments;
        simulation.TotalAmount.Should().Be(expectedTotal);
    }
}
