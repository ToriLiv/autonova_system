using AutoNova_System.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//:)
namespace AutoNova_System.Operaciones
{
    internal class OperacionProveedor
    {
        BdAutoNovaContext context = new BdAutoNovaContext(); //instancia a la base
        private List<Proveedor> proveedores; //lista que contiene los proveedores

        //----------------------------------------------------METODO AGREGAR----------------------------------------------------------------->
        public void Agregar(Proveedor proveedor) //agrega proveedores
        {
            context.Proveedors.Add(proveedor);
            context.SaveChanges();
        }

        //----------------------------------------------------METODO MODIFICAR---------------------------------------------------------------->
        public void Modificar(Proveedor proveedor) //modifica proveedores
        {
            Proveedor existe = context.Proveedors.Find(proveedor.IdProveedor);
            if (existe != null)
            {
                existe.NombreProveedor = proveedor.NombreProveedor;
                context.SaveChanges();
            }
        }

        //----------------------------------------------------PROVEEDORES---------------------------------------------------------------->

        public List<Proveedor> CargarProveedor() //cargar proveedores de la base
        {
            proveedores = context.Proveedors.ToList();
            return proveedores;
        }
         

    }
}


//:)