using ConsignadoPrivado.Customer.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsignadoPrivado.Customer.ORM.Mapping;

public class CustomerConfiguration : IEntityTypeConfiguration<CustomerProfile>
{
    public void Configure(EntityTypeBuilder<CustomerProfile> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.FullName).IsRequired().HasMaxLength(200);
        builder.Property(c => c.CPF).IsRequired().HasMaxLength(14);
        builder.Property(c => c.Email).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Phone).HasMaxLength(20);
        builder.Property(c => c.TotalMargin).HasPrecision(18, 2);
        builder.Property(c => c.AvailableMargin).HasPrecision(18, 2);
        builder.Property(c => c.UsedMargin).HasPrecision(18, 2);
        builder.HasIndex(c => c.CPF).IsUnique();
    }
}
