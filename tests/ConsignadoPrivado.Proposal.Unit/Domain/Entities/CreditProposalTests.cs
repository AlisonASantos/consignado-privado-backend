using ConsignadoPrivado.Proposal.Domain.Entities;
using ConsignadoPrivado.Proposal.Domain.Enums;
using ConsignadoPrivado.Proposal.Unit.Domain.Entities.TestData;
using FluentAssertions;
using Xunit;

namespace ConsignadoPrivado.Proposal.Unit.Domain.Entities;

public class CreditProposalTests
{
    [Fact(DisplayName = "Given created proposal When SendToCreditAnalysis Then status changes")]
    public void SendToCreditAnalysis_FromCreated_ChangesStatus()
    {
        var proposal = CreditProposalTestData.GenerateValid();

        proposal.SendToCreditAnalysis();

        proposal.Status.Should().Be(ProposalStatus.CreditAnalysis);
        proposal.UpdatedAt.Should().NotBeNull();
    }

    [Fact(DisplayName = "Given proposal in credit analysis When Approve Then status is Approved")]
    public void Approve_FromCreditAnalysis_ChangesStatus()
    {
        var proposal = CreditProposalTestData.GenerateValid();
        proposal.SendToCreditAnalysis();

        proposal.Approve();

        proposal.Status.Should().Be(ProposalStatus.Approved);
    }

    [Fact(DisplayName = "Given proposal When full workflow Then reaches Disbursed")]
    public void FullWorkflow_ShouldReachDisbursed()
    {
        var proposal = CreditProposalTestData.GenerateValid();

        proposal.SendToCreditAnalysis();
        proposal.Approve();
        proposal.SendToFormalization();
        proposal.SendToPayrollRegistration();
        proposal.Disburse();

        proposal.Status.Should().Be(ProposalStatus.Disbursed);
    }

    [Fact(DisplayName = "Given disbursed proposal When Cancel Then throws exception")]
    public void Cancel_WhenDisbursed_ThrowsException()
    {
        var proposal = CreditProposalTestData.GenerateValid();
        proposal.SendToCreditAnalysis();
        proposal.Approve();
        proposal.SendToFormalization();
        proposal.SendToPayrollRegistration();
        proposal.Disburse();

        var act = () => proposal.Cancel();

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact(DisplayName = "Given proposal in credit analysis When Reject Then status is Rejected")]
    public void Reject_FromCreditAnalysis_ChangesStatus()
    {
        var proposal = CreditProposalTestData.GenerateValid();
        proposal.SendToCreditAnalysis();

        proposal.Reject();

        proposal.Status.Should().Be(ProposalStatus.Rejected);
    }

    [Fact(DisplayName = "Given created proposal When Cancel Then status is Cancelled")]
    public void Cancel_FromCreated_ChangesStatus()
    {
        var proposal = CreditProposalTestData.GenerateValid();

        proposal.Cancel();

        proposal.Status.Should().Be(ProposalStatus.Cancelled);
    }

    [Fact(DisplayName = "Given valid proposal When Validate Then should return valid")]
    public void Validate_ValidProposal_ShouldReturnValid()
    {
        var proposal = CreditProposalTestData.GenerateValid();

        var result = proposal.Validate();

        result.IsValid.Should().BeTrue();
    }

    [Fact(DisplayName = "Given created proposal When Approve Then throws invalid transition")]
    public void Approve_FromCreated_ThrowsException()
    {
        var proposal = CreditProposalTestData.GenerateValid();

        var act = () => proposal.Approve();

        act.Should().Throw<InvalidOperationException>();
    }
}
