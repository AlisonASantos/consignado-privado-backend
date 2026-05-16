using ConsignadoPrivado.Simulation.Domain.Repositories;
using ConsignadoPrivado.Simulation.ORM.Repositories;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace ConsignadoPrivado.Simulation.IoC;

public static class DependencyResolver
{
    public static void RegisterSimulationDependencies(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<ISimulationRepository, SimulationRepository>();
    }
}
