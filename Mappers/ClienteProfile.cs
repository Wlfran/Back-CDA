using AutoMapper;
using ReparacionVehiculos.Models;
using ReparacionVehiculos.Models.DTOs.Request;

public class ClienteProfile : Profile
{
    public ClienteProfile()
    {
        CreateMap<ClienteDTO, Cliente>();
        CreateMap<Cliente, ClienteDTO>();
    }
}
