using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReparacionVehiculos.Models;
using ReparacionVehiculos.Models.DTOs.Request;
using ReparacionVehiculos.Services.Interfaces;
using ReparacionVehiculos.Utilities;

namespace ReparacionVehiculos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class FacturasController : ControllerBase
    {
        private readonly IFacturaService _facturaService;

        public FacturasController(IFacturaService facturaService)
        {
            _facturaService = facturaService;
        }

        [HttpPost("{servicioId}")]
        public async Task<ActionResult<ApiResponse<FacturaDTO>>> GenerarFactura(int servicioId)
        {
            return await _facturaService.GenerarFacturaAsync(servicioId);
        }


    }
}
