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

    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuariosController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<UsuarioDTO>>>> GetUsuarios()
        {
            try
            {
                return await _usuarioService.GetAllUsuariosAsync();
            }
            catch (Exception ex)
            {
                return ApiResponse<List<UsuarioDTO>>.FailureResponse($"Error al obtener usuarios: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<UsuarioDTO>>> GetUsuario(int id)
        {
            try
            {
                return await _usuarioService.GetUsuarioByIdAsync(id);
            }
            catch (Exception ex)
            {
                return ApiResponse<UsuarioDTO>.FailureResponse($"Error al obtener el usuario: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<UsuarioDTO>>> PostUsuario([FromBody] UsuarioDTO usuarioDto)
        {
            try
            {
                return await _usuarioService.CreateUsuarioAsync(usuarioDto);
            }
            catch (Exception ex)
            {
                return ApiResponse<UsuarioDTO>.FailureResponse($"Error al crear usuario: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<UsuarioDTO>>> PutUsuario(int id, [FromBody] UsuarioDTO usuarioDto)
        {
            try
            {
                return await _usuarioService.UpdateUsuarioAsync(id, usuarioDto);
            }
            catch (Exception ex)
            {
                return ApiResponse<UsuarioDTO>.FailureResponse($"Error al actualizar usuario: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteUsuario(int id)
        {
            try
            {
                return await _usuarioService.DeleteUsuarioAsync(id);
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.FailureResponse($"Error al eliminar usuario: {ex.Message}");
            }
        }

        [HttpGet("mecanicos-disponibles")]
        public async Task<ActionResult<ApiResponse<List<UsuarioDTO>>>> GetMecanicosDisponibles()
        {
            return Ok(await _usuarioService.GetMecanicosDisponiblesAsync());
        }

    }
}
