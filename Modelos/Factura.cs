using System;
using System.Collections.Generic;

namespace AutoNova_System.Modelos;

public partial class Factura
{
    public int IdFactura { get; set; }

    public DateOnly FechaFactura { get; set; }

    public decimal MontoTotal { get; set; }

    public int IdCliente { get; set; }

    public int IdUsuario { get; set; }

    public int IdMetodoPago { get; set; }

    public int? IdFinanciamiento { get; set; }

    public virtual ICollection<DetalleFactura> DetalleFacturas { get; set; } = new List<DetalleFactura>();

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Financiamiento? IdFinanciamientoNavigation { get; set; }

    public virtual MetodoPago IdMetodoPagoNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<Reporte> Reportes { get; set; } = new List<Reporte>();
}
