using ReparacionVehiculos.Models.DTOs.Request;
using ReparacionVehiculos.Utilities;

namespace ReparacionVehiculos.Services.Interfaces
{
    public interface IVehiculoService
    {
        Task<ApiResponse<List<VehiculoDTO>>> GetAllVehiculosAsync();
        Task<ApiResponse<VehiculoDTO>> GetVehiculoByIdAsync(int id);
        Task<ApiResponse<VehiculoDTO>> CreateVehiculoAsync(VehiculoDTO vehiculoDto);
        Task<ApiResponse<VehiculoDTO>> UpdateVehiculoAsync(int id, VehiculoDTO vehiculoDto);
        Task<ApiResponse<bool>> DeleteVehiculoAsync(int id);
        Task<ApiResponse<List<VehiculoDTO>>> GetVehiculosByClienteAsync(int clienteId);

    }
}
