using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ReparacionVehiculos.Models;
using ReparacionVehiculos.Models.DTOs.Request;
using ReparacionVehiculos.Services.Interfaces;

namespace ReparacionVehiculos.Services
{
    public class RepuestosServicioService : IRepuestosServicioService
    {
        private readonly PruebaTecnicaContext _context;
        private readonly IMapper _mapper;

        public RepuestosServicioService(PruebaTecnicaContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RepuestosServicioDTO>> GetByServicioIdAsync(int servicioId)
        {
            var repuestos = await _context.RepuestosServicios
                .Include(r => r.Repuesto)
                .Where(r => r.ServicioId == servicioId)
                .ToListAsync();

            return _mapper.Map<IEnumerable<RepuestosServicioDTO>>(repuestos); 
        }

        public async Task<RepuestosServicioDTO?> GetByIdAsync(int id)
        {
            var repuesto = await _context.RepuestosServicios
                .Include(r => r.Repuesto)
                .FirstOrDefaultAsync(r => r.Id == id);

            return repuesto == null ? null : _mapper.Map<RepuestosServicioDTO>(repuesto);
        }

        public async Task<RepuestosServicioDTO> AddAsync(RepuestosServicioDTO dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var repuesto = await _context.Repuestos.FindAsync(dto.RepuestoId);
                if (repuesto == null)
                    throw new Exception("El repuesto no existe.");

                if (repuesto.Stock < dto.Cantidad)
                    throw new Exception("No hay suficiente stock para este repuesto.");

                var entity = _mapper.Map<RepuestosServicio>(dto);
                _context.RepuestosServicios.Add(entity);

                var totalRepuestosActuales = await _context.RepuestosServicios
                    .Where(r => r.ServicioId == dto.ServicioId)
                    .SumAsync(r => r.Cantidad * r.PrecioUnitario);

                var totalTentativo = totalRepuestosActuales + (dto.Cantidad * dto.PrecioUnitario);

                var servicio = await _context.Servicios.FindAsync(dto.ServicioId);
                if (servicio != null && !dto.Forzar &&
                    servicio.PresupuestoTope.HasValue &&
                    totalTentativo > servicio.PresupuestoTope.Value)
                {
                    throw new Exception(
                        $"El valor total {totalTentativo} es mayor al tope permitido {servicio.PresupuestoTope.Value}. ¿Desea continuar?"
                    );
                }

                repuesto.Stock -= dto.Cantidad;
                servicio.Estado = "EnRevision";

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return _mapper.Map<RepuestosServicioDTO>(entity);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }





        public async Task<RepuestosServicioDTO> UpdateAsync(int id, RepuestosServicioDTO dto)
        {
            var entity = await _context.RepuestosServicios.FindAsync(id);
            if (entity == null) throw new Exception("Registro no encontrado.");

            entity.Cantidad = dto.Cantidad;
            entity.PrecioUnitario = dto.PrecioUnitario;
            entity.Observacion = dto.Observacion;

            await _context.SaveChangesAsync();
            return _mapper.Map<RepuestosServicioDTO>(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.RepuestosServicios.FindAsync(id);
            if (entity == null) return false;

            _context.RepuestosServicios.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
