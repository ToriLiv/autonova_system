using System;
using System.Collections.Generic;

namespace AutoNova_System.Modelos;

public partial class Financiamiento
{
    public int IdFinanciamiento { get; set; }

    public decimal? MontoFinanciamiento { get; set; }

    public decimal? Prima { get; set; }

    public decimal? SaldoFinanciado { get; set; }

    public decimal? TasaInteresAnual { get; set; }

    public decimal? CuotaMensual { get; set; }

    public int? PlazoMeses { get; set; }

    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();
}
