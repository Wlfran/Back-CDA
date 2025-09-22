namespace ReparacionVehiculos.Models.DTOs.Request
{
    public class RepuestosServicioDTO
    {
        public int Id { get; set; }
        public int ServicioId { get; set; }
        public int RepuestoId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public string? Observacion { get; set; }
        public decimal ManoObra { get; set; }
        public int? HorasMaximas { get; set; }

        public string? RepuestoNombre { get; set; }
        public decimal Total => Cantidad * PrecioUnitario;
        public bool Forzar { get; set; } = false;
    }
}
