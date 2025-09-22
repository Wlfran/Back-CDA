using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReparacionVehiculos.Models.DTOs.Request;
using ReparacionVehiculos.Services.Interfaces;

namespace ReparacionVehiculos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class FotosServicioController : ControllerBase
    {
        private readonly IFotosServicioService _service;

        public FotosServicioController(IFotosServicioService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FotosServicioDTO>>> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FotosServicioDTO>> GetById(int id)
        {
            var foto = await _service.GetByIdAsync(id);
            if (foto == null) return NotFound();
            return Ok(foto);
        }

        [HttpPost("{idServicio}")]
        public async Task<IActionResult> SubirFoto(int idServicio, IFormFile foto)
        {
            if (foto == null || foto.Length == 0)
                return BadRequest("No se envió ninguna foto");

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", "FotosServicios");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{idServicio}_{Guid.NewGuid()}{Path.GetExtension(foto.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await foto.CopyToAsync(stream);
            }

            var relativePath = $"/Uploads/FotosServicios/{fileName}";

            var dto = new FotosServicioDTO
            {
                ServicioId = idServicio,
                Url = relativePath,
                FechaSubida = DateTime.Now
            };

            var created = await _service.AddAsync(dto);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<FotosServicioDTO>> Update(int id, FotosServicioDTO dto)
        {
            var updated = await _service.UpdateAsync(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }

        [HttpGet("servicio/{servicioId}")]
        public async Task<ActionResult<IEnumerable<FotosServicioDTO>>> GetByServicioId(int servicioId)
        {
            var fotos = await _service.GetByServicioIdAsync(servicioId);
            return Ok(fotos);
        }
    }
}
