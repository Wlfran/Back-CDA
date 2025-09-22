namespace ReparacionVehiculos.Models.DTOs.Request
{
    public class UsuarioDTO
    {
        public int Id { get; set; }
        public string? Username { get; set; }

        public string? Rol { get; set; }

        public string? Nombre { get; set; }

        public string Password { get; set; }

        public bool? Disponible { get; set; }

    }
}
