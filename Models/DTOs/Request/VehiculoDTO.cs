namespace ReparacionVehiculos.Models.DTOs.Request
{
    public class VehiculoDTO
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string Placa { get; set; } = "";
        public string Marca { get; set; } = "";
        public string Modelo { get; set; } = "";
        public int Anio { get; set; }
    }
}
