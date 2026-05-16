using ConsignadoPrivado.Agreement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ConsignadoPrivado.Agreement.ORM;

public class AgreementContext : DbContext
{
    public DbSet<CorporateAgreement> Agreements { get; set; }

    public AgreementContext(DbContextOptions<AgreementContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}
