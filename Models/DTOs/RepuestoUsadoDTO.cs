namespace ReparacionVehiculos.Models.DTOs
{
    public class RepuestoUsadoDTO
    {
        public int RepuestoId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public string Observacion { get; set; } = string.Empty;
    }
}
