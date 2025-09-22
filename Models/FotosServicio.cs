using System;
using System.Collections.Generic;

namespace ReparacionVehiculos.Models;

public partial class FotosServicio
{
    public int Id { get; set; }

    public int? ServicioId { get; set; }

    public string? Url { get; set; }

    public DateTime? FechaSubida { get; set; }

    public virtual Servicio? Servicio { get; set; }
}
