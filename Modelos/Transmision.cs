using System;
using System.Collections.Generic;

namespace AutoNova_System.Modelos;

public partial class Transmision
{
    public int IdTransmision { get; set; }

    public string NombreTransmision { get; set; } = null!;

    public virtual ICollection<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>();
}
