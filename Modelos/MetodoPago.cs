using System;
using System.Collections.Generic;

namespace AutoNova_System.Modelos;

public partial class MetodoPago
{
    public int IdMetodoPago { get; set; }

    public string NombreMetodoPago { get; set; } = null!;

    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();
}
