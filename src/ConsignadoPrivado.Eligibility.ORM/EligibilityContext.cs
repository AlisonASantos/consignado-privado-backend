using ConsignadoPrivado.Eligibility.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ConsignadoPrivado.Eligibility.ORM;

public class EligibilityContext : DbContext
{
    public DbSet<EligibilityCheck> EligibilityChecks { get; set; }

    public EligibilityContext(DbContextOptions<EligibilityContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}
