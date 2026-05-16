using AutoMapper;
using ConsignadoPrivado.Customer.Domain.Entities;

namespace ConsignadoPrivado.Customer.Application.GetCustomer;

public class GetCustomerMappingProfile : Profile
{
    public GetCustomerMappingProfile()
    {
        CreateMap<CustomerProfile, GetCustomerResult>();
    }
}
