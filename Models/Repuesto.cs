using System;
using System.Collections.Generic;

namespace ReparacionVehiculos.Models;

public partial class Repuesto
{
    public int Id { get; set; }

    public string? Codigo { get; set; }

    public string? Nombre { get; set; }

    public decimal? PrecioUnitario { get; set; }

    public int? Stock { get; set; }

    public virtual ICollection<RepuestosServicio> RepuestosServicios { get; set; } = new List<RepuestosServicio>();
}
