using ConsignadoPrivado.Simulation.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsignadoPrivado.Simulation.ORM.Mapping;

public class SimulationConfiguration : IEntityTypeConfiguration<CreditSimulation>
{
    public void Configure(EntityTypeBuilder<CreditSimulation> builder)
    {
        builder.ToTable("Simulations");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.CustomerName).IsRequired().HasMaxLength(200);
        builder.Property(s => s.RequestedAmount).HasPrecision(18, 2);
        builder.Property(s => s.MonthlyPayment).HasPrecision(18, 2);
        builder.Property(s => s.TotalAmount).HasPrecision(18, 2);
        builder.Property(s => s.InterestRate).HasPrecision(8, 4);
        builder.Property(s => s.CET).HasPrecision(8, 4);
        builder.Property(s => s.IOF).HasPrecision(18, 2);
    }
}
