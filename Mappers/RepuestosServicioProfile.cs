using AutoMapper;
using ReparacionVehiculos.Models;
using ReparacionVehiculos.Models.DTOs.Request;

namespace ReparacionVehiculos.Mappers
{
    public class RepuestosServicioProfile : Profile
    {
        public RepuestosServicioProfile()
        {
            CreateMap<RepuestosServicioDTO, RepuestosServicio>()
                .ForMember(dest => dest.Repuesto, opt => opt.Ignore()); 

            CreateMap<RepuestosServicio, RepuestosServicioDTO>()
                .ForMember(dest => dest.RepuestoNombre, opt => opt.MapFrom(src => src.Repuesto.Nombre));
        }
    }
}
