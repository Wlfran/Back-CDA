using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ReparacionVehiculos.Models;
using ReparacionVehiculos.Models.DTOs.Request;
using ReparacionVehiculos.Services.Interfaces;
using ReparacionVehiculos.Utilities;

namespace ReparacionVehiculos.Services
{
    public class RepuestoService : IRepuestoService
    {
        private readonly PruebaTecnicaContext _context;
        private readonly IMapper _mapper;

        public RepuestoService(PruebaTecnicaContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ApiResponse<List<RepuestoDTO>>> GetAllAsync()
        {
            var repuestos = await _context.Repuestos.ToListAsync();
            var data = _mapper.Map<List<RepuestoDTO>>(repuestos);
            return ApiResponse<List<RepuestoDTO>>.SuccessResponse(data, "Listado de repuestos obtenido correctamente.");
        }

        public async Task<ApiResponse<RepuestoDTO>> GetByIdAsync(int id)
        {
            var repuesto = await _context.Repuestos.FindAsync(id);
            if (repuesto == null)
                return ApiResponse<RepuestoDTO>.FailureResponse("Repuesto no encontrado.");

            var data = _mapper.Map<RepuestoDTO>(repuesto);
            return ApiResponse<RepuestoDTO>.SuccessResponse(data, "Repuesto encontrado.");
        }

        public async Task<ApiResponse<RepuestoDTO>> CreateAsync(RepuestoDTO dto)
        {
            var repuesto = _mapper.Map<Repuesto>(dto);
            _context.Repuestos.Add(repuesto);
            await _context.SaveChangesAsync();

            var data = _mapper.Map<RepuestoDTO>(repuesto);
            return ApiResponse<RepuestoDTO>.SuccessResponse(data, "Repuesto creado correctamente.");
        }

        public async Task<ApiResponse<RepuestoDTO>> UpdateAsync(int id, RepuestoDTO dto)
        {
            var repuesto = await _context.Repuestos.FindAsync(id);
            if (repuesto == null)
                return ApiResponse<RepuestoDTO>.FailureResponse("Repuesto no encontrado.");

            _mapper.Map(dto, repuesto);
            await _context.SaveChangesAsync();

            var data = _mapper.Map<RepuestoDTO>(repuesto);
            return ApiResponse<RepuestoDTO>.SuccessResponse(data, "Repuesto actualizado correctamente.");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var repuesto = await _context.Repuestos.FindAsync(id);
            if (repuesto == null)
                return ApiResponse<bool>.FailureResponse("Repuesto no encontrado.");

            _context.Repuestos.Remove(repuesto);
            await _context.SaveChangesAsync();
            return ApiResponse<bool>.SuccessResponse(true, "Repuesto eliminado correctamente.");
        }
    }
}
