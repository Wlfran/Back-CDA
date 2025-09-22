using ReparacionVehiculos.Models.DTOs.Request;
using ReparacionVehiculos.Utilities;

namespace ReparacionVehiculos.Services.Interfaces
{
    public interface IFotosServicioService
    {
        Task<IEnumerable<FotosServicioDTO>> GetAllAsync();
        Task<FotosServicioDTO?> GetByIdAsync(int id);             
        Task<IEnumerable<FotosServicioDTO>> GetByServicioIdAsync(int servicioId);
        Task<FotosServicioDTO> AddAsync(FotosServicioDTO dto);
        Task<FotosServicioDTO?> UpdateAsync(int id, FotosServicioDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
