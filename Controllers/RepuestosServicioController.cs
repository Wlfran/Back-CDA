using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReparacionVehiculos.Models.DTOs.Request;
using ReparacionVehiculos.Services.Interfaces;
using ReparacionVehiculos.Utilities;

namespace ReparacionVehiculos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]

    public class RepuestosServicioController : ControllerBase
    {
        private readonly IRepuestosServicioService _service;

        public RepuestosServicioController(IRepuestosServicioService service)
        {
            _service = service;
        }

        [HttpGet("servicio/{servicioId}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<RepuestosServicioDTO>>>> GetByServicioId(int servicioId)
        {
            var result = await _service.GetByServicioIdAsync(servicioId);
            return Ok(ApiResponse<IEnumerable<RepuestosServicioDTO>>.SuccessResponse(result, "Listado obtenido correctamente."));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<RepuestosServicioDTO>>> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                return NotFound(ApiResponse<RepuestosServicioDTO>.FailureResponse("Repuesto de servicio no encontrado."));

            return Ok(ApiResponse<RepuestosServicioDTO>.SuccessResponse(result, "Repuesto obtenido correctamente."));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<RepuestosServicioDTO>>> Add([FromBody] RepuestosServicioDTO dto)
        {
            try
            {
                var result = await _service.AddAsync(dto);
                return Ok(ApiResponse<RepuestosServicioDTO>.SuccessResponse(result, "Repuesto agregado al servicio correctamente."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<RepuestosServicioDTO>.FailureResponse(ex.Message));
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<RepuestosServicioDTO>>> Update(int id, [FromBody] RepuestosServicioDTO dto)
        {
            try
            {
                var result = await _service.UpdateAsync(id, dto);
                return Ok(ApiResponse<RepuestosServicioDTO>.SuccessResponse(result, "Repuesto actualizado correctamente."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<RepuestosServicioDTO>.FailureResponse(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted)
                return NotFound(ApiResponse<bool>.FailureResponse("Repuesto de servicio no encontrado."));

            return Ok(ApiResponse<bool>.SuccessResponse(true, "Repuesto eliminado correctamente."));
        }
    }
}
