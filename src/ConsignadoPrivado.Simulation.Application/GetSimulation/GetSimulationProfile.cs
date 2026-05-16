using AutoMapper;
using ConsignadoPrivado.Simulation.Domain.Entities;

namespace ConsignadoPrivado.Simulation.Application.GetSimulation;

public class GetSimulationProfile : Profile
{
    public GetSimulationProfile()
    {
        CreateMap<CreditSimulation, GetSimulationResult>();
    }
}
