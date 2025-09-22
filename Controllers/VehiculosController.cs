using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReparacionVehiculos.Models.DTOs.Request;
using ReparacionVehiculos.Services.Interfaces;
using ReparacionVehiculos.Utilities;

namespace ReparacionVehiculos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class VehiculosController : ControllerBase
    {
        private readonly IVehiculoService _vehiculoService;

        public VehiculosController(IVehiculoService vehiculoService)
        {
            _vehiculoService = vehiculoService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<VehiculoDTO>>>> GetVehiculos()
        {
            return await _vehiculoService.GetAllVehiculosAsync();
        }

        [HttpGet("cliente/{clienteId}")]
        public async Task<ActionResult<ApiResponse<List<VehiculoDTO>>>> GetVehiculosByCliente(int clienteId)
        {
            var response = await _vehiculoService.GetVehiculosByClienteAsync(clienteId);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<VehiculoDTO>>> GetVehiculo(int id)
        {
            return await _vehiculoService.GetVehiculoByIdAsync(id);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<VehiculoDTO>>> PostVehiculo([FromBody] VehiculoDTO vehiculoDto)
        {
            return await _vehiculoService.CreateVehiculoAsync(vehiculoDto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<VehiculoDTO>>> PutVehiculo(int id, [FromBody] VehiculoDTO vehiculoDto)
        {
            return await _vehiculoService.UpdateVehiculoAsync(id, vehiculoDto);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteVehiculo(int id)
        {
            return await _vehiculoService.DeleteVehiculoAsync(id);
        }
    }
}
