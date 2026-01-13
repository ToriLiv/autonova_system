using System;
using System.Collections.Generic;

namespace AutoNova_System.Modelos;

public partial class Tipo
{
    public int IdTipo { get; set; }

    public string NombreTipo { get; set; } = null!;

    public virtual ICollection<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>();
}
