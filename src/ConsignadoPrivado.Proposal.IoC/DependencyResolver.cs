using ConsignadoPrivado.Proposal.Domain.Repositories;
using ConsignadoPrivado.Proposal.ORM.Repositories;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace ConsignadoPrivado.Proposal.IoC;

public static class DependencyResolver
{
    public static void RegisterProposalDependencies(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<IProposalRepository, ProposalRepository>();
    }
}
