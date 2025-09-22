namespace ReparacionVehiculos.Models.DTOs
{
    public class EvaluacionServicioDTO
    {
        public string Evaluacion { get; set; } = string.Empty;
        public int TiempoEstimadoHoras { get; set; }
        public decimal CostoManoObra { get; set; }
        public List<RepuestoUsadoDTO> Repuestos { get; set; } = new();
    }
}
