using AutoNova_System.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//:)
namespace AutoNova_System.Operaciones
{
    internal class OperacionMarca
    {
        //instancia base de datos
        BdAutoNovaContext context = new BdAutoNovaContext();
        private List<Marca> marcas; //lista que contiene las marcas

        //----------------------------------------------------METODO AGREGAR------------------------------------------------------------->
        public void Agregar(Marca marca) //agrega las marcas
        {
            context.Marcas.Add(marca);
            context.SaveChanges();
        }

        //----------------------------------------------------METODO MODIFICAR--------------------------------------------------------->
        public void Modificar(Marca marca) //modifica las marcas
        {
            Marca existe = context.Marcas.Find(marca.IdMarca);
            if (existe != null)
            {
                existe.NombreMarca = marca.NombreMarca;
                context.SaveChanges();
            }
        }

        //----------------------------------------------------MARCAS---------------------------------------------------------------->

        public List<Marca> CargarMarca() //carga las marcas de la base
        {
            marcas = context.Marcas.ToList();
            return marcas;
        }

    }
}


//:)