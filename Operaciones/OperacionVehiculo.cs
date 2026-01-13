using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoNova_System.Modelos;
using Microsoft.EntityFrameworkCore;

//:)
namespace AutoNova_System.Operaciones
{
    internal class OperacionVehiculo
    {
        BdAutoNovaContext context = new BdAutoNovaContext();//INSTANCIA BASE
        private List<Vehiculo> vehiculos;//lista que carga los vehiculos

        //----------------------------------------------------METODO CARGAR PROVEEDOR-----------------------------------------------------------------
        public List<VehiculoconProveedor> CargarVehiculo() //carga vehiculos a traves de una consulta une las tablas relacionadas
        {
            using (var context = new BdAutoNovaContext())
            {
                var consulta = context.Vehiculos
                    .Include(v => v.IdProveedorNavigation)   //foraneas
                    .Include(v => v.IdMarcaNavigation)
                    .Include(v => v.IdModeloNavigation)
                    .Include(v => v.IdTipoNavigation)
                    .Include(v => v.IdTransmisionNavigation)
                    .Select(v => new VehiculoconProveedor
                    {
                        IdVehiculo = v.IdVehiculo,
                        Vin = v.Vin,
                        Color = v.Color,
                        Precio = v.Precio,
                        Year = v.Year,
                        Proveedor = v.IdProveedorNavigation.NombreProveedor,
                        Marca = v.IdMarcaNavigation.NombreMarca,
                        Modelo = v.IdModeloNavigation.NombreModelo,
                        Tipo = v.IdTipoNavigation.NombreTipo,
                        Transmision = v.IdTransmisionNavigation.NombreTransmision,
                        Estado = v.Estado,
                    })
                    .OrderBy(v => v.IdVehiculo)
                    .ToList();
                return consulta;
            }
        }

        //-----------------------------ACTIVOS------------------------->


        //......................PROVEEDORES............
        public List<Proveedor> CargarProveedoresActivos()
        {
            using (var context = new BdAutoNovaContext())
            {
                //cargamos solo los proveedores activos
                var proveedoresActivos = context.Proveedors
                    .Where(p => p.EstadoProveedor) //filtrar por proveedores activos
                    .ToList();

                return proveedoresActivos;
            }
        }


        //......................MARCAS............
        public List<Marca> CargarMarcasActivos()
        {
            using (var context = new BdAutoNovaContext())
            {
                //cargamos solo los marcas activos
                var marcasActivos = context.Marcas
                    .Where(p => p.EstadoMarca) //filtrar por marcas activos
                    .ToList();

                return marcasActivos;
            }
        }

        //......................MODELOS............
        public List<Modelo> CargarModelosActivos()
        {
            using (var context = new BdAutoNovaContext())
            {
                //cargamos solo los marcas activos
                var modelosActivos = context.Modelos
                    .Where(p => p.EstadoModelo) //filtrar por marcas activos
                    .ToList();

                return modelosActivos;
            }
        }


        //----------------------------------------------------METODO AGREGAR----------------------------------------------------------------->

        public void Agregar(Vehiculo vehiculo)
        {
            context.Vehiculos.Add(vehiculo);
            context.SaveChanges();
        }

        //----------------------------------------------------METODO MODIFICAR----------------------------------------------------------------->

        public void Modificar(Vehiculo vehiculo)
        {
            Vehiculo existe = context.Vehiculos.Find(vehiculo.IdVehiculo);
            if (existe != null)
            {
                if (existe.Estado == "En Stock")
                {
                    existe.IdVehiculo = vehiculo.IdVehiculo;
                    existe.Vin = vehiculo.Vin;
                    existe.IdTipo = vehiculo.IdTipo;
                    existe.Color = vehiculo.Color;
                    existe.IdModelo = vehiculo.IdModelo;
                    existe.IdMarca = vehiculo.IdMarca;
                    existe.IdTransmision = vehiculo.IdTransmision;
                    existe.Precio = vehiculo.Precio;
                    existe.Year = vehiculo.Year;
                    existe.IdProveedor = vehiculo.IdProveedor;

                    context.SaveChanges();
                    MessageBox.Show("Vehículo modificado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    //solo se pueden modificar vehiculos es stock
                    MessageBox.Show("No se puede modificar un vehículo vendido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        //----------------------------------------------------METODO ELIMINAR----------------------------------------------------------------->
        public void Eliminar(int id)//solo se eliminan los vehiculos que estan stock
        {
            Vehiculo existe = context.Vehiculos.Find(id);
            if (existe != null)
            {
                if (existe.Estado == "En Stock")
                {
                    
                    var detalles = context.DetalleFacturas.Where(d => d.IdVehiculo == id).ToList();//elimina dependencia referencial con detalle factura
                    context.DetalleFacturas.RemoveRange(detalles);

                    context.Remove(existe);
                    context.SaveChanges();
                    MessageBox.Show("Vehículo eliminado correctamente.","Exito",MessageBoxButtons.OK,MessageBoxIcon.Information);
                }
                else
                {
                    //mensaje si el estado no es en stock
                    MessageBox.Show("No se puede eliminar un vehiculo vendido.","Error",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                }
            }
           
        }
    }
}

//:)
