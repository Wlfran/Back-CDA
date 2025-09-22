using System;
using System.Collections.Generic;

namespace ReparacionVehiculos.Models;

public partial class Usuario
{
    public int Id { get; set; }

    public string? Username { get; set; }

    public byte[]? HashPassword { get; set; }

    public string? Rol { get; set; }

    public string? Nombre { get; set; }

    public bool? Disponible { get; set; }

    public virtual ICollection<Servicio> Servicios { get; set; } = new List<Servicio>();
}
