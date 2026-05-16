using ConsignadoPrivado.Proposal.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ConsignadoPrivado.Proposal.ORM;

public class ProposalContext : DbContext
{
    public DbSet<CreditProposal> Proposals { get; set; }

    public ProposalContext(DbContextOptions<ProposalContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}
