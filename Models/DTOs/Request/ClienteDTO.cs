namespace ReparacionVehiculos.Models.DTOs.Request
{
    public class ClienteDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string NIT { get; set; } = "";
        public string Email { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string Direccion { get; set; } = "";
    }
}
