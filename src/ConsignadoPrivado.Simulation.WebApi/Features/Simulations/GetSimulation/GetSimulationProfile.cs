using AutoMapper;
using ConsignadoPrivado.Simulation.Application.GetSimulation;

namespace ConsignadoPrivado.Simulation.WebApi.Features.Simulations.GetSimulation;

public class GetSimulationProfile : Profile
{
    public GetSimulationProfile()
    {
        CreateMap<GetSimulationResult, GetSimulationResponse>();
    }
}
