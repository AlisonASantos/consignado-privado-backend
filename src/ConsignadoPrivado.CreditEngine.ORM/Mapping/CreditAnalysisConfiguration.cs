using ConsignadoPrivado.CreditEngine.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsignadoPrivado.CreditEngine.ORM.Mapping;

public class CreditAnalysisConfiguration : IEntityTypeConfiguration<CreditAnalysis>
{
    public void Configure(EntityTypeBuilder<CreditAnalysis> builder)
    {
        builder.ToTable("CreditAnalyses");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.CustomerCPF).IsRequired().HasMaxLength(14);
        builder.Property(a => a.BureauConsulted).IsRequired().HasMaxLength(100);
        builder.Property(a => a.RequestedAmount).HasPrecision(18, 2);
        builder.Property(a => a.ApprovedAmount).HasPrecision(18, 2);
        builder.Property(a => a.Observations).HasMaxLength(1000);
    }
}
