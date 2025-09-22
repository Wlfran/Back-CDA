using AutoMapper;
using ReparacionVehiculos.Models;
using ReparacionVehiculos.Models.DTOs.Request;

namespace ReparacionVehiculos.Mappers
{
    public class RepuestoProfile : Profile
    {
        public RepuestoProfile()
        {
            CreateMap<Repuesto, RepuestoDTO>().ReverseMap();
        }
    }
}
