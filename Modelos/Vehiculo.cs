using System;
using System.Collections.Generic;

namespace AutoNova_System.Modelos;

public partial class Vehiculo
{
    public int IdVehiculo { get; set; }

    public string Vin { get; set; } = null!;

    public string Color { get; set; } = null!;

    public decimal Precio { get; set; }

    public int Year { get; set; }

    public string Estado { get; set; } = null!;

    public int IdProveedor { get; set; }

    public int IdModelo { get; set; }

    public int IdMarca { get; set; }

    public int IdTipo { get; set; }

    public int IdTransmision { get; set; }

    public virtual ICollection<DetalleFactura> DetalleFacturas { get; set; } = new List<DetalleFactura>();

    public virtual Marca IdMarcaNavigation { get; set; } = null!;

    public virtual Modelo IdModeloNavigation { get; set; } = null!;

    public virtual Proveedor IdProveedorNavigation { get; set; } = null!;

    public virtual Tipo IdTipoNavigation { get; set; } = null!;

    public virtual Transmision IdTransmisionNavigation { get; set; } = null!;
}
