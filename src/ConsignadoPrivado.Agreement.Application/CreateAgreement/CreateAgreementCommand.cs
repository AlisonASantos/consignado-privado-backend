using MediatR;

namespace ConsignadoPrivado.Agreement.Application.CreateAgreement;

public class CreateAgreementCommand : IRequest<CreateAgreementResult>
{
    public string CompanyName { get; set; } = string.Empty;
    public string CNPJ { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public decimal MaxLoanAmount { get; set; }
    public decimal MinLoanAmount { get; set; }
    public decimal InterestRate { get; set; }
    public int MaxInstallments { get; set; }
    public int MinInstallments { get; set; }
    public decimal MaxMarginPercentage { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
