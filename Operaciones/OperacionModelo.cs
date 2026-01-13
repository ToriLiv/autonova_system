using AutoNova_System.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//:)
namespace AutoNova_System.Operaciones
{
    internal class OperacionModelo
    {

        BdAutoNovaContext context = new BdAutoNovaContext(); //instancia para la base de datos
        private List<Modelo> modelos; //lista que contiene los modelos

        //----------------------------------------------------METODO AGREGAR----------------------------------------------------------------->
        public void Agregar(Modelo modelo) //agrega loa modelos a la base
        {
            context.Modelos.Add(modelo);
            context.SaveChanges();
        }

        //----------------------------------------------------METODO MODIFICAR---------------------------------------------------------------->
        public void Modificar(Modelo modelo) //modifica los modelos de la base
        {
            Modelo existe = context.Modelos.Find(modelo.IdModelo);
            if (existe != null)
            {
                existe.NombreModelo = modelo.NombreModelo;
                context.SaveChanges();
            }
        }

        //----------------------------------------------------MODELOS---------------------------------------------------------------->
        public List<Modelo> CargarModelo() //carga los modelos de la base
        {
            modelos = context.Modelos.ToList();
            return modelos;
        }
    }
}

//:)