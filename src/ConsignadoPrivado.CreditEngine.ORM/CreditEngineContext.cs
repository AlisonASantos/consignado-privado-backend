using ConsignadoPrivado.CreditEngine.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ConsignadoPrivado.CreditEngine.ORM;

public class CreditEngineContext : DbContext
{
    public DbSet<CreditAnalysis> CreditAnalyses { get; set; }

    public CreditEngineContext(DbContextOptions<CreditEngineContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}
