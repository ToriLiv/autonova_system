using System;
using System.Collections.Generic;

namespace AutoNova_System.Modelos;

public partial class Reporte
{
    public int IdReporte { get; set; }

    public decimal TotalVenta { get; set; }

    public DateOnly FechaReporte { get; set; }

    public string UsuarioReporte { get; set; } = null!;

    public string MetodoPagoReporte { get; set; } = null!;

    public string VehiculoReporte { get; set; } = null!;

    public decimal PrecioReporte { get; set; }

    public string VinReporte { get; set; } = null!;

    public int IdFactura { get; set; }

    public virtual Factura IdFacturaNavigation { get; set; } = null!;
}
