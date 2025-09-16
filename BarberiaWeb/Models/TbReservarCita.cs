using System;
using System.Collections.Generic;

namespace BarberiaWeb.Models;

public partial class TbReservarCita
{
    public int IdCita { get; set; }

    public string NombCliente { get; set; } = null!;

    public string ApeCliente { get; set; } = null!;

    public string DniCliente { get; set; } = null!;

    public string TelCliente { get; set; } = null!;

    public DateTime FechaHora { get; set; }

    public string? EstadoCita { get; set; }

    public int IdBarbero { get; set; }

    public int IdSede { get; set; }

    public virtual TbBarbero? IdBarberoNavigation { get; set; } = null!;

    public virtual Sede? IdSedeNavigation { get; set; } = null!;

    public virtual ICollection<TbDetalleReservarCita> TbDetalleReservarCita { get; set; } = new List<TbDetalleReservarCita>();
}
