namespace ReparacionVehiculos.Models.DTOs.Request
{
    public class ServicioDTO
    {
        public int Id { get; set; }
        public int? ClienteId { get; set; }
        public int? VehiculoId { get; set; }
        public DateTime? FechaSolicitud { get; set; }
        public DateTime? FechaProgramada { get; set; }
        public string? Estado { get; set; }
        public int? MecanicoId { get; set; }
        public string? Observaciones { get; set; }
        public decimal? PresupuestoTope { get; set; }
        public bool? AlertPresupuesto { get; set; }

        // 👇 Campos adicionales para mostrar en la UI
        public string? ClienteNombre { get; set; }
        public string? VehiculoPlaca { get; set; }
        public string? VehiculoMarca { get; set; }
        public string? MecanicoNombre { get; set; }
    }
}
