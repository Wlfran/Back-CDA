using ReparacionVehiculos.Models.DTOs.Request;
using ReparacionVehiculos.Utilities;

namespace ReparacionVehiculos.Services.Interfaces
{
    public interface IRepuestosServicioService
    {
        Task<IEnumerable<RepuestosServicioDTO>> GetByServicioIdAsync(int servicioId);
        Task<RepuestosServicioDTO?> GetByIdAsync(int id);
        Task<RepuestosServicioDTO> AddAsync(RepuestosServicioDTO dto);
        Task<RepuestosServicioDTO> UpdateAsync(int id, RepuestosServicioDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
