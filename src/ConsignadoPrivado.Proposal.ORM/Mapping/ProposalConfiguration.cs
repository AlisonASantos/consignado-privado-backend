using ConsignadoPrivado.Proposal.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsignadoPrivado.Proposal.ORM.Mapping;

public class ProposalConfiguration : IEntityTypeConfiguration<CreditProposal>
{
    public void Configure(EntityTypeBuilder<CreditProposal> builder)
    {
        builder.ToTable("Proposals");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.CustomerName).IsRequired().HasMaxLength(200);
        builder.Property(p => p.CustomerCPF).IsRequired().HasMaxLength(14);
        builder.Property(p => p.Amount).HasPrecision(18, 2);
        builder.Property(p => p.MonthlyPayment).HasPrecision(18, 2);
        builder.Property(p => p.TotalAmount).HasPrecision(18, 2);
        builder.Property(p => p.InterestRate).HasPrecision(8, 4);
    }
}
