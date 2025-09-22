using AutoMapper;
using ReparacionVehiculos.Models;
using ReparacionVehiculos.Models.DTOs.Request;

namespace ReparacionVehiculos.Profiles
{
    public class VehiculoProfile : Profile
    {
        public VehiculoProfile()
        {
            CreateMap<VehiculoDTO, Vehiculo>()
                .ForMember(dest => dest.Id, opt => opt.Ignore()); 

            CreateMap<Vehiculo, VehiculoDTO>();
        }
    }
}
