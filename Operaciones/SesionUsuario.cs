using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//:)
namespace AutoNova_System.Operaciones
{
    //....................clase estatica para manejar el nombre de usuario..............
    public static class SesionUsuario
    {
        public static int IdUsuario { get; private set; }
        public static string NombreUsuario { get; private set; }
        public static string Rol { get; private set; }

        public static void IniciarSesion(int idUsuario, string nombreUsuario, string rol) //clase estatica para obtener los usuarios
        {
            IdUsuario = idUsuario;
            NombreUsuario = nombreUsuario;
            Rol = rol;
        }

        public static void CerrarSesion()   //cierra la sesion del usuario
        {
            IdUsuario = 0;
            NombreUsuario = null;
            Rol = null;
        }
    }
}

//...............Muestra el nombre de usuario que inicia sesion...........


//:)