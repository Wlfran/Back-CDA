using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ReparacionVehiculos.Models;
using ReparacionVehiculos.Models.DTOs.Request;
using ReparacionVehiculos.Services.Interfaces;
using ReparacionVehiculos.Utilities;
using System;

namespace ReparacionVehiculos.Services
{
    public class VehiculoService : IVehiculoService
    {
        private readonly PruebaTecnicaContext _context;
        private readonly IMapper _mapper;

        public VehiculoService(PruebaTecnicaContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ApiResponse<List<VehiculoDTO>>> GetAllVehiculosAsync()
        {
            var vehiculos = await _context.Vehiculos.ToListAsync();
            return ApiResponse<List<VehiculoDTO>>.SuccessResponse(_mapper.Map<List<VehiculoDTO>>(vehiculos));
        }

        public async Task<ApiResponse<VehiculoDTO>> GetVehiculoByIdAsync(int id)
        {
            var vehiculo = await _context.Vehiculos.FindAsync(id);
            if (vehiculo == null)
                return ApiResponse<VehiculoDTO>.FailureResponse("Vehículo no encontrado");

            return ApiResponse<VehiculoDTO>.SuccessResponse(_mapper.Map<VehiculoDTO>(vehiculo));
        }

        public async Task<ApiResponse<VehiculoDTO>> CreateVehiculoAsync(VehiculoDTO vehiculoDto)
        {
            try
            {
                var vehiculo = _mapper.Map<Vehiculo>(vehiculoDto);
                _context.Vehiculos.Add(vehiculo);
                await _context.SaveChangesAsync();

                return ApiResponse<VehiculoDTO>.SuccessResponse(_mapper.Map<VehiculoDTO>(vehiculo));
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine(dbEx.InnerException?.Message ?? dbEx.Message);
                return ApiResponse<VehiculoDTO>.FailureResponse("Error de base de datos: " + (dbEx.InnerException?.Message ?? dbEx.Message));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return ApiResponse<VehiculoDTO>.FailureResponse("Error inesperado: " + ex.Message);
            }
        }


        public async Task<ApiResponse<VehiculoDTO>> UpdateVehiculoAsync(int id, VehiculoDTO vehiculoDto)
        {
            var vehiculo = await _context.Vehiculos.FindAsync(id);
            if (vehiculo == null)
                return ApiResponse<VehiculoDTO>.FailureResponse("Vehículo no encontrado");

            _mapper.Map(vehiculoDto, vehiculo);
            _context.Vehiculos.Update(vehiculo);
            await _context.SaveChangesAsync();

            return ApiResponse<VehiculoDTO>.SuccessResponse(_mapper.Map<VehiculoDTO>(vehiculo));
        }

        public async Task<ApiResponse<bool>> DeleteVehiculoAsync(int id)
        {
            var vehiculo = await _context.Vehiculos.FindAsync(id);
            if (vehiculo == null)
                return ApiResponse<bool>.FailureResponse("Vehículo no encontrado");

            _context.Vehiculos.Remove(vehiculo);
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.SuccessResponse(true);
        }

        public async Task<ApiResponse<List<VehiculoDTO>>> GetVehiculosByClienteAsync(int clienteId)
        {
            var vehiculos = await _context.Vehiculos
                .Where(v => v.ClienteId == clienteId)
                .ToListAsync();

            return ApiResponse<List<VehiculoDTO>>.SuccessResponse(_mapper.Map<List<VehiculoDTO>>(vehiculos));
        }
    }
}
