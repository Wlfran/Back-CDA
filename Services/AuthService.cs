using Microsoft.EntityFrameworkCore;
using ReparacionVehiculos.JWT;
using ReparacionVehiculos.Models;
using ReparacionVehiculos.Models.DTOs.Request;
using ReparacionVehiculos.Services.Interfaces;
using ReparacionVehiculos.Utilities;

namespace ReparacionVehiculos.Services
{

        public class AuthService : IAuthService
        {
            private readonly PruebaTecnicaContext _context;
            private readonly TokenReparacionVehiculos _jwt;
            private readonly Encrypt _encript;

            public AuthService(PruebaTecnicaContext context, TokenReparacionVehiculos jwt, Encrypt encript)
            {
                _context = context;
                _jwt = jwt;
                _encript = encript;
            }

            public async Task<object> LoginAsync(Login request)
            {
                var user = await _context.Usuarios
                    .FirstOrDefaultAsync(u => u.Username == request.Username);

                if (user == null)
                    throw new Exception("Usuario no encontrado");

                if (!_encript.VerifyPassword(request.Password, user.HashPassword))
                    throw new Exception("Credenciales inválidas");

                var token = _jwt.GenerateToken(user.Username, user.Rol, user.Id);

                return new
                {
                    Token = token,
                    User = new
                    {
                        user.Id,
                        user.Username,
                        user.Rol
                    }
                };
            }
        
        }

}
