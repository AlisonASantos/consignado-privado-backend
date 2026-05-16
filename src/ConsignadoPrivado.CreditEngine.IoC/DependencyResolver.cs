using ConsignadoPrivado.CreditEngine.Domain.Repositories;
using ConsignadoPrivado.CreditEngine.ORM.Repositories;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace ConsignadoPrivado.CreditEngine.IoC;

public static class DependencyResolver
{
    public static void RegisterCreditEngineDependencies(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<ICreditAnalysisRepository, CreditAnalysisRepository>();
    }
}
