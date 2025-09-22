using ReparacionVehiculos.Models.DTOs.Request;
using ReparacionVehiculos.Utilities;

namespace ReparacionVehiculos.Services.Interfaces
{
    public interface IRepuestoService
    {
        Task<ApiResponse<List<RepuestoDTO>>> GetAllAsync();
        Task<ApiResponse<RepuestoDTO>> GetByIdAsync(int id);
        Task<ApiResponse<RepuestoDTO>> CreateAsync(RepuestoDTO dto);
        Task<ApiResponse<RepuestoDTO>> UpdateAsync(int id, RepuestoDTO dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
    }
}
