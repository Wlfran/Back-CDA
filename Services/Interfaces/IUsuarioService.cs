using ReparacionVehiculos.Models.DTOs.Request;
using ReparacionVehiculos.Utilities;

namespace ReparacionVehiculos.Services.Interfaces
{
    public interface IUsuarioService
    {
        Task<ApiResponse<List<UsuarioDTO>>> GetAllUsuariosAsync();
        Task<ApiResponse<UsuarioDTO>> GetUsuarioByIdAsync(int id);
        Task<ApiResponse<UsuarioDTO>> CreateUsuarioAsync(UsuarioDTO usuarioDto);
        Task<ApiResponse<UsuarioDTO>> UpdateUsuarioAsync(int id, UsuarioDTO usuarioDto);
        Task<ApiResponse<bool>> DeleteUsuarioAsync(int id);
        Task<ApiResponse<List<UsuarioDTO>>> GetMecanicosDisponiblesAsync();
    }
}
