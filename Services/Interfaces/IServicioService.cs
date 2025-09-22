using ReparacionVehiculos.Models.DTOs.Request;
using ReparacionVehiculos.Utilities;

namespace ReparacionVehiculos.Services.Interfaces
{
    public interface IServicioService
    {
        Task<ApiResponse<List<ServicioDTO>>> GetAllServiciosAsync();
        Task<ApiResponse<ServicioDTO>> GetServicioByIdAsync(int id);
        Task<ApiResponse<ServicioDTO>> CreateServicioAsync(ServicioDTO servicioDto);
        Task<ApiResponse<ServicioDTO>> UpdateServicioAsync(int id, ServicioDTO servicioDto);
        Task<ApiResponse<bool>> DeleteServicioAsync(int id);
        Task<ApiResponse<ServicioDTO>> AsignarMecanicoAsync(int servicioId, int mecanicoId);
        Task<ApiResponse<ServicioDTO>> FinalizarServicioAsync(int id);

    }
}
