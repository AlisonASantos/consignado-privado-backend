using ConsignadoPrivado.Customer.Domain.Repositories;
using ConsignadoPrivado.Customer.ORM.Repositories;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace ConsignadoPrivado.Customer.IoC;

public static class DependencyResolver
{
    public static void RegisterCustomerDependencies(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
    }
}
