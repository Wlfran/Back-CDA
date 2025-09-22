using AutoMapper;
using ReparacionVehiculos.Models;
using ReparacionVehiculos.Models.DTOs.Request;

namespace ReparacionVehiculos.Mappers
{
    public class ServicioProfile : Profile
    {
        public ServicioProfile()
        {
            CreateMap<Servicio, ServicioDTO>()
            .ForMember(dest => dest.ClienteNombre, opt => opt.MapFrom(src => src.Cliente != null ? src.Cliente.Nombre : null))
            .ForMember(dest => dest.VehiculoPlaca, opt => opt.MapFrom(src => src.Vehiculo != null ? src.Vehiculo.Placa : null))
            .ForMember(dest => dest.VehiculoMarca, opt => opt.MapFrom(src => src.Vehiculo != null ? src.Vehiculo.Marca : null))
            .ForMember(dest => dest.MecanicoNombre, opt => opt.MapFrom(src => src.Mecanico != null ? src.Mecanico.Nombre : null));

            CreateMap<ServicioDTO, Servicio>();

        }
    }
}
