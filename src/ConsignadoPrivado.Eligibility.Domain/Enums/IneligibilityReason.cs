namespace ConsignadoPrivado.Eligibility.Domain.Enums;

public enum IneligibilityReason
{
    None = 0,
    InsufficientMargin = 1,
    NoActiveEmployment = 2,
    AgreementInactive = 3,
    AgreementExpired = 4,
    CustomerBlocked = 5,
    CustomerInactive = 6,
    AmountBelowMinimum = 7,
    AmountAboveMaximum = 8,
    InstallmentsOutOfRange = 9,
    ProbationPeriod = 10
}
