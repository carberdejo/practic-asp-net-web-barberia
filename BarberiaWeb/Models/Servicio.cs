using System;
using System.Collections.Generic;

namespace BarberiaWeb.Models;

public partial class Servicio
{
    public int IdServicio { get; set; }

    public string NomServicio { get; set; } = null!;

    public decimal Precio { get; set; }

    public virtual ICollection<TbDetalleReservarCita> TbDetalleReservarCita { get; set; } = new List<TbDetalleReservarCita>();
}
