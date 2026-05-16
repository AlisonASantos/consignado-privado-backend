using ConsignadoPrivado.Simulation.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ConsignadoPrivado.Simulation.ORM;

public class SimulationContext : DbContext
{
    public DbSet<CreditSimulation> Simulations { get; set; }

    public SimulationContext(DbContextOptions<SimulationContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}
