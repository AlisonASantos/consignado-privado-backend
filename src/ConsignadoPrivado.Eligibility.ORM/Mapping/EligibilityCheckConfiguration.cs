using ConsignadoPrivado.Eligibility.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsignadoPrivado.Eligibility.ORM.Mapping;

public class EligibilityCheckConfiguration : IEntityTypeConfiguration<EligibilityCheck>
{
    public void Configure(EntityTypeBuilder<EligibilityCheck> builder)
    {
        builder.ToTable("EligibilityChecks");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnType("uuid").HasDefaultValueSql("gen_random_uuid()");
        builder.Property(e => e.CPF).IsRequired().HasMaxLength(11);
        builder.Property(e => e.CustomerId).IsRequired();
        builder.Property(e => e.AgreementId).IsRequired();
        builder.Property(e => e.RequestedAmount).HasColumnType("decimal(18,2)");
        builder.Property(e => e.GrossIncome).HasColumnType("decimal(18,2)");
        builder.Property(e => e.AvailableMargin).HasColumnType("decimal(18,2)");
        builder.Property(e => e.MaxMarginPercentage).HasColumnType("decimal(5,2)");
        builder.Property(e => e.AgreementMinAmount).HasColumnType("decimal(18,2)");
        builder.Property(e => e.AgreementMaxAmount).HasColumnType("decimal(18,2)");
        builder.Property(e => e.CalculatedMaxLoanAmount).HasColumnType("decimal(18,2)");
        builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(50);
        builder.Property(e => e.Reason).HasConversion<string>().HasMaxLength(50);
        builder.Property(e => e.EmploymentStatus).HasConversion<string>().HasMaxLength(50);
        builder.HasIndex(e => e.CustomerId);
        builder.HasIndex(e => e.CPF);
    }
}
