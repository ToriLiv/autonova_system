using System;
using System.Collections.Generic;

namespace AutoNova_System.Modelos;

public partial class Cliente
{
    public int IdCliente { get; set; }

    public string NombreCliente { get; set; } = null!;

    public string ApellidoCliente { get; set; } = null!;

    public string DuiCliente { get; set; } = null!;

    public string CorreCliente { get; set; } = null!;

    public string TelefonoCliente { get; set; } = null!;

    public string DireccionCliente { get; set; } = null!;

    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();
}
