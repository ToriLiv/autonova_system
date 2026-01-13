using System;
using System.Collections.Generic;

namespace AutoNova_System.Modelos;

public partial class Rol
{
    public int IdRol { get; set; }

    public string NombreRol { get; set; } = null!;

    public bool EstadoRol { get; set; }

    public virtual ICollection<RolUsuario> RolUsuarios { get; set; } = new List<RolUsuario>();
}
