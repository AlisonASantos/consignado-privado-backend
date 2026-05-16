using AutoMapper;
using ConsignadoPrivado.Simulation.Domain.Entities;

namespace ConsignadoPrivado.Simulation.Application.CreateSimulation;

public class CreateSimulationProfile : Profile
{
    public CreateSimulationProfile()
    {
        CreateMap<CreateSimulationCommand, CreditSimulation>();
        CreateMap<CreditSimulation, CreateSimulationResult>();
    }
}
