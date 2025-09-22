using System;
using System.Collections.Generic;

namespace ReparacionVehiculos.Models;

public partial class Servicio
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

    public virtual Cliente? Cliente { get; set; }

    public virtual ICollection<FotosServicio> FotosServicios { get; set; } = new List<FotosServicio>();

    public virtual Usuario? Mecanico { get; set; }

    public virtual ICollection<RepuestosServicio> RepuestosServicios { get; set; } = new List<RepuestosServicio>();

    public virtual Vehiculo? Vehiculo { get; set; }
}
