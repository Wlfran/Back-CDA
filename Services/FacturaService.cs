using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ReparacionVehiculos.Models;
using ReparacionVehiculos.Models.DTOs.Request;
using ReparacionVehiculos.Services.Interfaces;
using ReparacionVehiculos.Utilities;

namespace ReparacionVehiculos.Services
{
    public class FacturaService : IFacturaService
    {
        private readonly PruebaTecnicaContext _context;
        private readonly IMapper _mapper;

        public FacturaService(PruebaTecnicaContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ApiResponse<List<FacturaDTO>>> GetAllFacturasAsync()
        {
            var facturas = await _context.Facturas.ToListAsync();
            var facturasDto = _mapper.Map<List<FacturaDTO>>(facturas);

            return ApiResponse<List<FacturaDTO>>.SuccessResponse(facturasDto);
        }

        public async Task<ApiResponse<FacturaDTO>> GetFacturaByIdAsync(int id)
        {
            var factura = await _context.Facturas.FirstOrDefaultAsync(f => f.FacturaId == id);

            if (factura == null)
                return ApiResponse<FacturaDTO>.FailureResponse("Factura no encontrada");

            var facturaDto = _mapper.Map<FacturaDTO>(factura);
            return ApiResponse<FacturaDTO>.SuccessResponse(facturaDto);
        }

        public async Task<ApiResponse<FacturaDTO>> GenerarFacturaAsync(int servicioId)
        {
            var servicio = await _context.Servicios
                .Include(s => s.Cliente)
                .Include(s => s.Mecanico) // 👈 este es un Usuario con rol Mecánico
                .Include(s => s.RepuestosServicios)
                    .ThenInclude(rs => rs.Repuesto)
                .FirstOrDefaultAsync(s => s.Id == servicioId);

            if (servicio == null)
                return ApiResponse<FacturaDTO>.FailureResponse("Servicio no encontrado");

            var rs = servicio.RepuestosServicios.FirstOrDefault();

            decimal manoObra = rs?.ManoObra ?? 0;
            decimal repuestoTotal = (rs?.Cantidad ?? 0) * (rs?.PrecioUnitario ?? 0);

            decimal subtotal = manoObra + repuestoTotal;
            decimal iva = subtotal * 0.08m;
            decimal total = subtotal + iva;

            var factura = new Factura
            {
                ServicioId = servicio.Id,
                Fecha = DateTime.Now,
                ClienteNombre = servicio.Cliente?.Nombre,
                ClienteNit = servicio.Cliente?.Nit,
                MecanicoNombre = servicio.Mecanico?.Nombre,
                ManoObra = manoObra,
                Subtotal = subtotal,
                Iva = iva,
                Total = total,
                ItemId = rs?.Repuesto?.Id ?? 0,
                Descripcion = rs?.Repuesto?.Nombre,
                Cantidad = rs?.Cantidad ?? 0,
                PrecioUnitario = rs?.PrecioUnitario ?? 0,
                TotalItem = repuestoTotal
            };

            _context.Facturas.Add(factura);

            if (servicio.Mecanico != null)
            {
                servicio.Mecanico.Disponible = true;
                _context.Usuarios.Update(servicio.Mecanico);
            }

            await _context.SaveChangesAsync();

            var facturaDto = _mapper.Map<FacturaDTO>(factura);
            return ApiResponse<FacturaDTO>.SuccessResponse(facturaDto);
        }



        public async Task<ApiResponse<bool>> DeleteFacturaAsync(int id)
        {
            var factura = await _context.Facturas.FindAsync(id);
            if (factura == null)
                return ApiResponse<bool>.FailureResponse("Factura no encontrada");

            _context.Facturas.Remove(factura);
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.SuccessResponse(true);
        }
    }
}
