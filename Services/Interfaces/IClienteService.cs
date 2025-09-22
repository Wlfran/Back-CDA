using ReparacionVehiculos.Models.DTOs.Request;
using ReparacionVehiculos.Utilities;

namespace ReparacionVehiculos.Services.Interfaces
{
    public interface IClienteService
    {
        Task<ApiResponse<List<ClienteDTO>>> GetAllAsync();
        Task<ApiResponse<ClienteDTO>> GetByIdAsync(int id);
        Task<ApiResponse<ClienteDTO>> CreateAsync(ClienteDTO dto);
        Task<ApiResponse<ClienteDTO>> UpdateAsync(int id, ClienteDTO dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
    }
}
