using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoNova_System.Modelos
{
    internal class VehiculoconProveedor
    {
        public int IdVehiculo { get; set; }

        public string Vin { get; set; } = null!;

        public string? Color { get; set; }

        public string Marca { get; set; }

        public string Modelo { get; set; }

        public string Tipo { get; set; }

        public decimal? Precio { get; set; }

        public int? Year { get; set; }

        public string Transmision { get; set; }

        public string Proveedor { get; set; }

        public string Estado { get; set; }

    }
}


//vista para los vehiculos *****