using System;
using System.Collections.Generic;

namespace BarberiaWeb.Models;

public partial class TbDetalleReservarCita
{
    public int IdDetalle { get; set; }

    public int IdCita { get; set; }

    public int IdServicio { get; set; }

    public int? Cantidad { get; set; }

    public decimal? Precio { get; set; }

    public virtual TbReservarCita? IdCitaNavigation { get; set; } = null!;

    public virtual Servicio? IdServicioNavigation { get; set; } = null!;
}
