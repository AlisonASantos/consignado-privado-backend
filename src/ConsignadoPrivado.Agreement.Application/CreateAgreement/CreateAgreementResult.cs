using ConsignadoPrivado.Agreement.Domain.Enums;

namespace ConsignadoPrivado.Agreement.Application.CreateAgreement;

public class CreateAgreementResult
{
    public Guid Id { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string CNPJ { get; set; } = string.Empty;
    public AgreementStatus Status { get; set; }
    public decimal InterestRate { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
