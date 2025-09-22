using AutoMapper;
using ReparacionVehiculos.Models;
using ReparacionVehiculos.Models.DTOs.Request;

namespace ReparacionVehiculos.Mappers
{
    public class FotosServicioProfile : Profile
    {
        public FotosServicioProfile()
        {
            CreateMap<FotosServicio, FotosServicioDTO>().ReverseMap();
        }
    }
}
