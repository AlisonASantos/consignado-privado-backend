using ConsignadoPrivado.Agreement.Domain.Repositories;
using ConsignadoPrivado.Agreement.ORM.Repositories;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace ConsignadoPrivado.Agreement.IoC;

public static class DependencyResolver
{
    public static void RegisterAgreementDependencies(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<IAgreementRepository, AgreementRepository>();
    }
}
