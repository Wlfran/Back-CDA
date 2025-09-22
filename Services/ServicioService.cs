using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ReparacionVehiculos.Models;
using ReparacionVehiculos.Models.DTOs.Request;
using ReparacionVehiculos.Services.Interfaces;
using ReparacionVehiculos.Utilities;

namespace ReparacionVehiculos.Services
{
    public class ServicioService : IServicioService
    {
        private readonly PruebaTecnicaContext _context;
        private readonly IMapper _mapper;

        public ServicioService(PruebaTecnicaContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ApiResponse<List<ServicioDTO>>> GetAllServiciosAsync()
        {
            var servicios = await _context.Servicios
                .Include(s => s.Cliente)
                .Include(s => s.Vehiculo)
                .Include(s => s.Mecanico)
                .ToListAsync();

            var data = _mapper.Map<List<ServicioDTO>>(servicios);
            return ApiResponse<List<ServicioDTO>>.SuccessResponse(data, "Listado de servicios obtenido correctamente.");
        }

        public async Task<ApiResponse<ServicioDTO>> GetServicioByIdAsync(int id)
        {
            var servicio = await _context.Servicios
                .Include(s => s.Cliente)
                .Include(s => s.Vehiculo)
                .Include(s => s.Mecanico)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (servicio == null)
                return ApiResponse<ServicioDTO>.FailureResponse("Servicio no encontrado.");

            var data = _mapper.Map<ServicioDTO>(servicio);
            return ApiResponse<ServicioDTO>.SuccessResponse(data, "Servicio encontrado.");
        }

        public async Task<ApiResponse<ServicioDTO>> CreateServicioAsync(ServicioDTO servicioDto)
        {
            var servicio = _mapper.Map<Servicio>(servicioDto);
            servicio.FechaSolicitud = DateTime.Now;
            servicio.Estado = "Solicitado";

            var mecanicoDisponible = await _context.Usuarios
                .Where(u => u.Rol == "Mecanico" && u.Disponible == true)
                .FirstOrDefaultAsync();

            if (mecanicoDisponible != null)
            {
                servicio.MecanicoId = mecanicoDisponible.Id;
                servicio.Estado = "Asignado";

                mecanicoDisponible.Disponible = false;
            }

            _context.Servicios.Add(servicio);
            await _context.SaveChangesAsync();

            var data = _mapper.Map<ServicioDTO>(servicio);
            return ApiResponse<ServicioDTO>.SuccessResponse(data, "Servicio creado correctamente y mecánico asignado.");
        }



        public async Task<ApiResponse<ServicioDTO>> UpdateServicioAsync(int id, ServicioDTO servicioDto)
        {
            var servicio = await _context.Servicios.FindAsync(id);
            if (servicio == null)
                return ApiResponse<ServicioDTO>.FailureResponse("Servicio no encontrado.");

            _mapper.Map(servicioDto, servicio);
            await _context.SaveChangesAsync();

            var data = _mapper.Map<ServicioDTO>(servicio);
            return ApiResponse<ServicioDTO>.SuccessResponse(data, "Servicio actualizado correctamente.");
        }

        public async Task<ApiResponse<bool>> DeleteServicioAsync(int id)
        {
            var servicio = await _context.Servicios.FindAsync(id);
            if (servicio == null)
                return ApiResponse<bool>.FailureResponse("Servicio no encontrado.");

            _context.Servicios.Remove(servicio);
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.SuccessResponse(true, "Servicio eliminado correctamente.");
        }

        public async Task<ApiResponse<ServicioDTO>> AsignarMecanicoAsync(int servicioId, int mecanicoId)
        {
            var servicio = await _context.Servicios.FindAsync(servicioId);
            if (servicio == null)
                return ApiResponse<ServicioDTO>.FailureResponse("Servicio no encontrado.");

            var mecanico = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Id == mecanicoId && u.Rol == "Mecanico" && u.Disponible == true);

            if (mecanico == null)
                return ApiResponse<ServicioDTO>.FailureResponse("Mecánico no válido o no disponible.");

            servicio.MecanicoId = mecanico.Id;
            servicio.Estado = "Asignado";

            mecanico.Disponible = false;

            await _context.SaveChangesAsync();

            var recargado = await _context.Servicios
                .Include(s => s.Cliente)
                .Include(s => s.Vehiculo)
                .Include(s => s.Mecanico)
                .FirstOrDefaultAsync(s => s.Id == servicio.Id);

            var data = _mapper.Map<ServicioDTO>(recargado!);
            return ApiResponse<ServicioDTO>.SuccessResponse(data, "Mecánico asignado correctamente.");
        }

        public async Task<ApiResponse<ServicioDTO>> FinalizarServicioAsync(int id)
        {
            var servicio = await _context.Servicios
                .Include(s => s.Cliente)
                .Include(s => s.Vehiculo)
                .Include(s => s.Mecanico)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (servicio == null)
                return ApiResponse<ServicioDTO>.FailureResponse("Servicio no encontrado.");

            servicio.Estado = "Finalizado";
            await _context.SaveChangesAsync();

            var data = _mapper.Map<ServicioDTO>(servicio);
            return ApiResponse<ServicioDTO>.SuccessResponse(data, $"Servicio #{id} finalizado correctamente.");
        }





    }
}
