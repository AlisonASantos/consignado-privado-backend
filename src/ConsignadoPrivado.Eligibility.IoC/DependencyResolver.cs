using ConsignadoPrivado.Eligibility.Domain.Repositories;
using ConsignadoPrivado.Eligibility.ORM.Repositories;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace ConsignadoPrivado.Eligibility.IoC;

public static class DependencyResolver
{
    public static void RegisterEligibilityDependencies(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<IEligibilityRepository, EligibilityRepository>();
    }
}
