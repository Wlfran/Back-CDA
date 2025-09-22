using System;
using System.Collections.Generic;

namespace ReparacionVehiculos.Models;

public partial class Factura
{
    public int FacturaId { get; set; }

    public int? ServicioId { get; set; }

    public DateTime? Fecha { get; set; }

    public string? ClienteNombre { get; set; }

    public string? ClienteNit { get; set; }

    public string? MecanicoNombre { get; set; }

    public decimal? ManoObra { get; set; }

    public decimal? Subtotal { get; set; }

    public decimal? Iva { get; set; }

    public decimal? Total { get; set; }

    public int? ItemId { get; set; }

    public string? Descripcion { get; set; }

    public int? Cantidad { get; set; }

    public decimal? PrecioUnitario { get; set; }

    public decimal? TotalItem { get; set; }
}
