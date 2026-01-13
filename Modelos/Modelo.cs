using System;
using System.Collections.Generic;

namespace AutoNova_System.Modelos;

public partial class Modelo
{
    public int IdModelo { get; set; }

    public string NombreModelo { get; set; } = null!;

    public bool EstadoModelo { get; set; }

    public virtual ICollection<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>();
}
