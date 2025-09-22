using AutoMapper;
using ReparacionVehiculos.Models;
using ReparacionVehiculos.Models.DTOs.Request;

namespace ReparacionVehiculos.Mappers
{
    public class UsuarioProfile : Profile
    {
        public UsuarioProfile() 
        {
            CreateMap<Usuario, UsuarioDTO>()
                .ForMember(dest => dest.Password, opt => opt.Ignore());

            CreateMap<UsuarioDTO, Usuario>()
                .ForMember(dest => dest.HashPassword, opt => opt.Ignore());
        }

    }
}
