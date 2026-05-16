using AutoMapper;
using ConsignadoPrivado.Customer.Domain.Entities;

namespace ConsignadoPrivado.Customer.Application.CreateCustomer;

public class CreateCustomerMappingProfile : Profile
{
    public CreateCustomerMappingProfile()
    {
        CreateMap<CreateCustomerCommand, CustomerProfile>();
        CreateMap<CustomerProfile, CreateCustomerResult>();
    }
}
