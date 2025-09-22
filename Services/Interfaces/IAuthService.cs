using ReparacionVehiculos.Models.DTOs.Request;

namespace ReparacionVehiculos.Services.Interfaces
{
    public interface IAuthService
    {
        Task<object> LoginAsync(Login request);
    }
}
