using System;
using System.Collections.Generic;

namespace AutoNova_System.Modelos;

public partial class DetalleFactura
{
    public int IdDetalleFactura { get; set; }

    public int CantidadFactura { get; set; }

    public int IdFactura { get; set; }

    public int IdVehiculo { get; set; }

    public virtual Factura IdFacturaNavigation { get; set; } = null!;

    public virtual Vehiculo IdVehiculoNavigation { get; set; } = null!;
}
