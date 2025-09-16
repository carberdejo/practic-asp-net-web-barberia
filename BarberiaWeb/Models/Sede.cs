using System;
using System.Collections.Generic;

namespace BarberiaWeb.Models;

public partial class Sede
{
    public int IdSede { get; set; }

    public string NomSede { get; set; } = null!;

    public virtual ICollection<TbBarbero> TbBarberos { get; set; } = new List<TbBarbero>();

    public virtual ICollection<TbReservarCita> TbReservarCita { get; set; } = new List<TbReservarCita>();
}
