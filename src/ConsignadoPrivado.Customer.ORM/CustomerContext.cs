using ConsignadoPrivado.Customer.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ConsignadoPrivado.Customer.ORM;

public class CustomerContext : DbContext
{
    public DbSet<CustomerProfile> Customers { get; set; }

    public CustomerContext(DbContextOptions<CustomerContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}
