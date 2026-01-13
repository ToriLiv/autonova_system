using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AutoNova_System.Modelos;
using AutoNova_System.Design;
using System.Windows.Forms;

//:)
namespace AutoNova_System.Operaciones
{
    internal class OperacionCliente
    {

        //instancia para la base de datos
        BdAutoNovaContext context = new BdAutoNovaContext();

        //lista que carga a los clientes
        private List<Cliente> clientes;

       
        //----------------------------------------------------METODO CARGAR----------------------------------------------------------------->
        public List<Cliente> CargarCliente()  //carga los clientes de la base
        {
            clientes = context.Clientes.ToList();
            return clientes;
        }


        //----------------------------------------------------METODO AGREGAR----------------------------------------------------------------->

        public void Agregar(Cliente cliente) //agrega los clientes 
        {
            context.Clientes.Add(cliente);
            context.SaveChanges();
        }

        //----------------------------------------------------METODO MODIFICAR----------------------------------------------------------------->

        public void Modificar(Cliente cliente) //modifica los clientes
        {
            Cliente existe = context.Clientes.Find(cliente.IdCliente);
            if (existe != null)
            {
                existe.NombreCliente = cliente.NombreCliente;
                existe.ApellidoCliente = cliente.ApellidoCliente;
                existe.DuiCliente = cliente.DuiCliente;
                existe.CorreCliente = cliente.CorreCliente;
                existe.TelefonoCliente = cliente.TelefonoCliente;
                existe.DireccionCliente = cliente.DireccionCliente;
                context.SaveChanges();
            }
        }


        //----------------------------------------------------METODO ELIMINAR----------------------------------------------------------------->
        public void Eliminar(int id) //elimina los clientes
        {
            //Buscar el cliente por su ID
            Cliente existe = context.Clientes.Find(id);
            if (existe != null)
            {
                
                //ELIMINAR DE LAS OTRAS TABLAS RELACIONADAS
                var facturas = context.Facturas.Where(f => f.IdCliente == id).ToList(); //primero en factura
                foreach (var factura in facturas)
                {
                    var reportesRelacionados = context.Reportes.Where(r => r.IdFactura == factura.IdFactura).ToList();
                    context.Reportes.RemoveRange(reportesRelacionados); //reportes

                    //detalle factura
                    var detalles = context.DetalleFacturas.Where(df => df.IdFactura == factura.IdFactura).ToList();
                    context.DetalleFacturas.RemoveRange(detalles);
                    context.Facturas.Remove(factura);
                }
                context.Clientes.Remove(existe);
                context.SaveChanges();
            } //todas las foraneas relacionadas
        }


       


    }
}


//:)