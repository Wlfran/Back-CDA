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

    public class RepuestosController : ControllerBase
    {
        private readonly IRepuestoService _service;

        public RepuestosController(IRepuestoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<RepuestoDTO>>>> GetAll()
        {
            return await _service.GetAllAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<RepuestoDTO>>> GetById(int id)
        {
            return await _service.GetByIdAsync(id);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<RepuestoDTO>>> Create([FromBody] RepuestoDTO dto)
        {
            return await _service.CreateAsync(dto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<RepuestoDTO>>> Update(int id, [FromBody] RepuestoDTO dto)
        {
            return await _service.UpdateAsync(id, dto);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
        {
            return await _service.DeleteAsync(id);
        }
    }
}
