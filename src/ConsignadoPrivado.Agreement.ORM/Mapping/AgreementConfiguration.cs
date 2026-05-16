using ConsignadoPrivado.Agreement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsignadoPrivado.Agreement.ORM.Mapping;

public class AgreementConfiguration : IEntityTypeConfiguration<CorporateAgreement>
{
    public void Configure(EntityTypeBuilder<CorporateAgreement> builder)
    {
        builder.ToTable("Agreements");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.CompanyName).IsRequired().HasMaxLength(200);
        builder.Property(a => a.CNPJ).IsRequired().HasMaxLength(18);
        builder.Property(a => a.ContactEmail).IsRequired().HasMaxLength(200);
        builder.Property(a => a.ContactPhone).HasMaxLength(20);
        builder.Property(a => a.MaxLoanAmount).HasPrecision(18, 2);
        builder.Property(a => a.MinLoanAmount).HasPrecision(18, 2);
        builder.Property(a => a.InterestRate).HasPrecision(5, 2);
        builder.Property(a => a.MaxMarginPercentage).HasPrecision(5, 2);
        builder.HasIndex(a => a.CNPJ).IsUnique();
    }
}
