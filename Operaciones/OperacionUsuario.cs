using AutoNova_System.Modelos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//:)
namespace AutoNova_System.Operaciones
{
    internal class OperacionUsuario
    {
        BdAutoNovaContext context = new BdAutoNovaContext(); //instancia base
        private List<Usuario> usuarios; //lista usuarios
        private List<RolUsuario> rolusuarios; //lista tabla intermedia
        //----------------------------------------------------METODO CARGAR----------------------------------------------------------------->
        public List<UsuarioRol> CargarUsuario() //carga los usuarios a traves de una consulta que une 3 tablas usuario, rol y rol usuario
        {
            using (var context = new BdAutoNovaContext())
            {
                var usuarios = context.Usuarios
                    .Join(context.RolUsuarios,
                        usuario => usuario.IdUsuario,
                        rolUsuario => rolUsuario.IdUsuario,
                        (usuario, rolUsuario) => new { usuario, rolUsuario })
                    .Join(context.Rols,
                        ur => ur.rolUsuario.IdRol,
                        rol => rol.IdRol,
                        (ur, rol) => new UsuarioRol
                        {
                            IdUsuario = ur.usuario.IdUsuario,
                            NombreUsuario = ur.usuario.NombreUsuario,
                            EstadoUsuario = ur.usuario.EstadoUsuario,
                            NombreRol = rol.NombreRol
                                        
                        })
                    .ToList();

                return usuarios;
            }
        }

        //----------------------------------------------------METODO AGREGAR----------------------------------------------------------------->

        public void Agregar(Usuario usuario, int idRol) //agrega usuarios
        {
            try
            {
                if (string.IsNullOrWhiteSpace(usuario.NombreUsuario) ||
                    string.IsNullOrWhiteSpace(usuario.Passwords))
                {
                    MessageBox.Show("Por favor, complete todos los campos antes de agregar el usuario.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                //agrega usuario y rol
                using (var context = new BdAutoNovaContext())
                {
                    context.Usuarios.Add(usuario);
                    context.SaveChanges();

                    RolUsuario rolUsuario = new RolUsuario
                    {
                        IdUsuario = usuario.IdUsuario,
                        IdRol = idRol
                    };

                    context.RolUsuarios.Add(rolUsuario);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar el usuario: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        //----------------------------------------------------METODO MODIFICAR----------------------------------------------------------------->

        public void Editar(Usuario usuarioActualizado, int idRolNuevo) //edita usuarios
        {
            try
            {
                
                if (string.IsNullOrWhiteSpace(usuarioActualizado.NombreUsuario) ||
                    string.IsNullOrWhiteSpace(usuarioActualizado.Passwords))
                {
                    MessageBox.Show("Por favor, complete todos los campos antes de editar el usuario.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //edita usuario y rol
                using (var context = new BdAutoNovaContext())
                {
                    var usuarioExistente = context.Usuarios
                        .FirstOrDefault(u => u.IdUsuario == usuarioActualizado.IdUsuario);

                    if (usuarioExistente != null)
                    {
                        usuarioExistente.NombreUsuario = usuarioActualizado.NombreUsuario;
                        usuarioExistente.Passwords = usuarioActualizado.Passwords;
                        context.SaveChanges();

                        var rolUsuarioExistente = context.RolUsuarios
                            .FirstOrDefault(ru => ru.IdUsuario == usuarioActualizado.IdUsuario);

                        if (rolUsuarioExistente != null)
                        {
                            if (rolUsuarioExistente.IdRol != idRolNuevo)
                            {
                                rolUsuarioExistente.IdRol = idRolNuevo;
                                context.SaveChanges();
                            }
                        }

                    }
                    else
                    {
                        MessageBox.Show("El usuario no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
               
                MessageBox.Show($"Error al editar el usuario: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //:)
    }
}


//:)