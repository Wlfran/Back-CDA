// Services/ClienteService.cs
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ReparacionVehiculos.Models;
using ReparacionVehiculos.Models.DTOs.Request;
using ReparacionVehiculos.Services.Interfaces;
using ReparacionVehiculos.Utilities;

public class ClienteService : IClienteService
{
    private readonly PruebaTecnicaContext _ctx;
    private readonly IMapper _mapper;

    public ClienteService(PruebaTecnicaContext ctx, IMapper mapper)
    {
        _ctx = ctx;
        _mapper = mapper;
    }

    public async Task<ApiResponse<List<ClienteDTO>>> GetAllAsync()
    {
        var list = await _ctx.Clientes.ToListAsync();
        return ApiResponse<List<ClienteDTO>>.SuccessResponse(_mapper.Map<List<ClienteDTO>>(list));
    }

    public async Task<ApiResponse<ClienteDTO>> GetByIdAsync(int id)
    {
        var ent = await _ctx.Clientes.FindAsync(id);
        if (ent == null) return ApiResponse<ClienteDTO>.FailureResponse("Cliente no encontrado");
        return ApiResponse<ClienteDTO>.SuccessResponse(_mapper.Map<ClienteDTO>(ent));
    }

    public async Task<ApiResponse<ClienteDTO>> CreateAsync(ClienteDTO dto)
    {
        var ent = _mapper.Map<Cliente>(dto);
        _ctx.Clientes.Add(ent);
        await _ctx.SaveChangesAsync();
        return ApiResponse<ClienteDTO>.SuccessResponse(_mapper.Map<ClienteDTO>(ent), "Cliente creado");
    }

    public async Task<ApiResponse<ClienteDTO>> UpdateAsync(int id, ClienteDTO dto)
    {
        var ent = await _ctx.Clientes.FindAsync(id);
        if (ent == null) return ApiResponse<ClienteDTO>.FailureResponse("Cliente no encontrado");
        _mapper.Map(dto, ent);
        _ctx.Entry(ent).State = EntityState.Modified;
        await _ctx.SaveChangesAsync();
        return ApiResponse<ClienteDTO>.SuccessResponse(_mapper.Map<ClienteDTO>(ent), "Cliente actualizado");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ent = await _ctx.Clientes.FindAsync(id);
        if (ent == null) return ApiResponse<bool>.FailureResponse("Cliente no encontrado");
        _ctx.Clientes.Remove(ent);
        await _ctx.SaveChangesAsync();
        return ApiResponse<bool>.SuccessResponse(true, "Cliente eliminado");
    }
}
