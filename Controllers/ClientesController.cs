using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReparacionVehiculos.Models.DTOs.Request;
using ReparacionVehiculos.Services.Interfaces;
using ReparacionVehiculos.Utilities;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _svc;
    public ClientesController(IClienteService svc) { _svc = svc; }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try { return Ok(await _svc.GetAllAsync()); }
        catch (Exception ex) { return StatusCode(500, ApiResponse<List<ClienteDTO>>.FailureResponse(ex.Message)); }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        try { return Ok(await _svc.GetByIdAsync(id)); }
        catch (Exception ex) { return StatusCode(500, ApiResponse<ClienteDTO>.FailureResponse(ex.Message)); }
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] ClienteDTO dto)
    {
        try { return Ok(await _svc.CreateAsync(dto)); }
        catch (Exception ex) { return StatusCode(500, ApiResponse<ClienteDTO>.FailureResponse(ex.Message)); }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] ClienteDTO dto)
    {
        try { return Ok(await _svc.UpdateAsync(id, dto)); }
        catch (Exception ex) { return StatusCode(500, ApiResponse<ClienteDTO>.FailureResponse(ex.Message)); }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try { return Ok(await _svc.DeleteAsync(id)); }
        catch (Exception ex) { return StatusCode(500, ApiResponse<bool>.FailureResponse(ex.Message)); }
    }
}
