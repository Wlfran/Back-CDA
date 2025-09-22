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

    public class ServiciosController : ControllerBase
    {
        private readonly IServicioService _servicioService;

        public ServiciosController(IServicioService servicioService)
        {
            _servicioService = servicioService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<ServicioDTO>>>> GetAll()
        {
            var result = await _servicioService.GetAllServiciosAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<ServicioDTO>>> GetById(int id)
        {
            var result = await _servicioService.GetServicioByIdAsync(id);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<ServicioDTO>>> Create([FromBody] ServicioDTO servicioDto)
        {
            var result = await _servicioService.CreateServicioAsync(servicioDto);
            return CreatedAtAction(nameof(GetById), new { id = result.Data.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<ServicioDTO>>> Update(int id, [FromBody] ServicioDTO servicioDto)
        {
            var result = await _servicioService.UpdateServicioAsync(id, servicioDto);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
        {
            var result = await _servicioService.DeleteServicioAsync(id);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }

        [HttpPut("{id}/asignar-mecanico")]
        public async Task<ActionResult<ApiResponse<ServicioDTO>>> AsignarMecanico(
             int id,
             [FromBody] AsignarMecanicoDTo request)
        {
            if (request == null || request.MecanicoId <= 0)
                return BadRequest(ApiResponse<ServicioDTO>.FailureResponse("Debe enviar un MecanicoId válido"));

            var resultado = await _servicioService.AsignarMecanicoAsync(id, request.MecanicoId);

            if (!resultado.Success)
                return BadRequest(resultado);

            return Ok(resultado);
        }

        [HttpPut("{id}/finalizar")]
        public async Task<ActionResult<ApiResponse<ServicioDTO>>> FinalizarServicio(int id)
        {
            var result = await _servicioService.FinalizarServicioAsync(id);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }






    }
}
