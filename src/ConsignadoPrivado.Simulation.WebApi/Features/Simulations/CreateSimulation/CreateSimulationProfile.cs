using AutoMapper;
using ConsignadoPrivado.Simulation.Application.CreateSimulation;

namespace ConsignadoPrivado.Simulation.WebApi.Features.Simulations.CreateSimulation;

public class CreateSimulationProfile : Profile
{
    public CreateSimulationProfile()
    {
        CreateMap<CreateSimulationRequest, CreateSimulationCommand>();
        CreateMap<CreateSimulationResult, CreateSimulationResponse>();
    }
}
