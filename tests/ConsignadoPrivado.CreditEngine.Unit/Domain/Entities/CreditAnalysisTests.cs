using ConsignadoPrivado.CreditEngine.Domain.Enums;
using ConsignadoPrivado.CreditEngine.Unit.Domain.Entities.TestData;
using FluentAssertions;
using Xunit;

namespace ConsignadoPrivado.CreditEngine.Unit.Domain.Entities;

public class CreditAnalysisTests
{
    [Fact(DisplayName = "Given score >= 700 When Analyze Then result is Approved with Low risk")]
    public void Analyze_HighScore_ApprovedLowRisk()
    {
        var analysis = CreditAnalysisTestData.GenerateWithScore(750);

        analysis.Analyze();

        analysis.Result.Should().Be(AnalysisResult.Approved);
        analysis.RiskLevel.Should().Be(RiskLevel.Low);
        analysis.ApprovedAmount.Should().Be(analysis.RequestedAmount);
        analysis.AnalyzedAt.Should().NotBeNull();
    }

    [Fact(DisplayName = "Given score 500-699 When Analyze Then result is Approved with Medium risk and 80% amount")]
    public void Analyze_MediumScore_ApprovedMediumRisk()
    {
        var analysis = CreditAnalysisTestData.GenerateWithScore(600);
        var expectedAmount = Math.Round(analysis.RequestedAmount * 0.8m, 2);

        analysis.Analyze();

        analysis.Result.Should().Be(AnalysisResult.Approved);
        analysis.RiskLevel.Should().Be(RiskLevel.Medium);
        analysis.ApprovedAmount.Should().Be(expectedAmount);
    }

    [Fact(DisplayName = "Given score 300-499 When Analyze Then result is ManualReview with High risk")]
    public void Analyze_LowScore_ManualReviewHighRisk()
    {
        var analysis = CreditAnalysisTestData.GenerateWithScore(400);

        analysis.Analyze();

        analysis.Result.Should().Be(AnalysisResult.ManualReview);
        analysis.RiskLevel.Should().Be(RiskLevel.High);
        analysis.ApprovedAmount.Should().Be(Math.Round(analysis.RequestedAmount * 0.5m, 2));
    }

    [Fact(DisplayName = "Given score < 300 When Analyze Then result is Rejected with VeryHigh risk")]
    public void Analyze_VeryLowScore_RejectedVeryHighRisk()
    {
        var analysis = CreditAnalysisTestData.GenerateWithScore(200);

        analysis.Analyze();

        analysis.Result.Should().Be(AnalysisResult.Rejected);
        analysis.RiskLevel.Should().Be(RiskLevel.VeryHigh);
        analysis.ApprovedAmount.Should().Be(0);
    }

    [Fact(DisplayName = "Given valid data When Validate Then should return valid")]
    public void Validate_ValidData_ShouldReturnValid()
    {
        var analysis = CreditAnalysisTestData.GenerateValid();

        var result = analysis.Validate();

        result.IsValid.Should().BeTrue();
    }
}
