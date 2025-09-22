using ReparacionVehiculos.Models.DTOs.Request;
using ReparacionVehiculos.Utilities;

namespace ReparacionVehiculos.Services.Interfaces
{
    public interface IFacturaService
    {
        Task<ApiResponse<List<FacturaDTO>>> GetAllFacturasAsync();
        Task<ApiResponse<FacturaDTO>> GetFacturaByIdAsync(int id);
        Task<ApiResponse<FacturaDTO>> GenerarFacturaAsync(int servicioId);
        Task<ApiResponse<bool>> DeleteFacturaAsync(int id);
    }
}
