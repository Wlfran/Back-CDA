using System;
using System.Collections.Generic;

namespace ReparacionVehiculos.Models;

public partial class RepuestosServicio
{
    public int Id { get; set; }

    public int? ServicioId { get; set; }

    public int? RepuestoId { get; set; }

    public int? Cantidad { get; set; }

    public decimal? PrecioUnitario { get; set; }

    public string? Observacion { get; set; }

    public decimal ManoObra { get; set; }

    public int? HorasMaximas { get; set; }

    public virtual Repuesto? Repuesto { get; set; }

    public virtual Servicio? Servicio { get; set; }
}
