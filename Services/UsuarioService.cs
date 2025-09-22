using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ReparacionVehiculos.Models;
using ReparacionVehiculos.Models.DTOs.Request;
using ReparacionVehiculos.Services.Interfaces;
using ReparacionVehiculos.Utilities;

namespace ReparacionVehiculos.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly PruebaTecnicaContext _context;
        private readonly IMapper _mapper;
        private readonly Encrypt _encrypt;

        public UsuarioService(PruebaTecnicaContext context, IMapper mapper, Encrypt encrypt)
        {
            _context = context;
            _mapper = mapper;
            _encrypt = encrypt;
        }

        public async Task<ApiResponse<List<UsuarioDTO>>> GetAllUsuariosAsync()
        {
            var usuarios = await _context.Usuarios.ToListAsync();
            var usuariosDTO = _mapper.Map<List<UsuarioDTO>>(usuarios);

            return ApiResponse<List<UsuarioDTO>>.SuccessResponse(usuariosDTO, "Usuarios obtenidos correctamente");
        }

        public async Task<ApiResponse<UsuarioDTO>> GetUsuarioByIdAsync(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
                return ApiResponse<UsuarioDTO>.FailureResponse("Usuario no encontrado");

            var usuarioDTO = _mapper.Map<UsuarioDTO>(usuario);
            return ApiResponse<UsuarioDTO>.SuccessResponse(usuarioDTO);
        }

        public async Task<ApiResponse<UsuarioDTO>> CreateUsuarioAsync(UsuarioDTO usuarioDto)
        {
            var usuario = _mapper.Map<Usuario>(usuarioDto);

            if (!string.IsNullOrEmpty(usuarioDto.Password))
                usuario.HashPassword = _encrypt.HashPassword(usuarioDto.Password);

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            var usuarioCreado = _mapper.Map<UsuarioDTO>(usuario);
            return ApiResponse<UsuarioDTO>.SuccessResponse(usuarioCreado, "Usuario creado exitosamente");
        }


        public async Task<ApiResponse<UsuarioDTO>> UpdateUsuarioAsync(int id, UsuarioDTO usuarioDto)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
                return ApiResponse<UsuarioDTO>.FailureResponse("Usuario no encontrado");

            _mapper.Map(usuarioDto, usuario);

            if (!string.IsNullOrEmpty(usuarioDto.Password))
                usuario.HashPassword = _encrypt.HashPassword(usuarioDto.Password);

            _context.Entry(usuario).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            var usuarioActualizado = _mapper.Map<UsuarioDTO>(usuario);
            return ApiResponse<UsuarioDTO>.SuccessResponse(usuarioActualizado, "Usuario actualizado correctamente");
        }


        public async Task<ApiResponse<bool>> DeleteUsuarioAsync(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
                return ApiResponse<bool>.FailureResponse("Usuario no encontrado");

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.SuccessResponse(true, "Usuario eliminado correctamente");
        }

        public async Task<ApiResponse<List<UsuarioDTO>>> GetMecanicosDisponiblesAsync()
        {
            var mecanicos = await _context.Usuarios
                .Where(u => u.Rol == "Mecanico" && u.Disponible == true) 
                .ToListAsync();

            var mecanicosDTO = _mapper.Map<List<UsuarioDTO>>(mecanicos);

            return ApiResponse<List<UsuarioDTO>>.SuccessResponse(mecanicosDTO, "Mecánicos disponibles obtenidos correctamente");
        }

    }
}
