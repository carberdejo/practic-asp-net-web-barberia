using System;
using System.Collections.Generic;

namespace BarberiaWeb.Models;

public partial class TbBarbero
{
    public int IdBarb { get; set; }

    public string DniBarb { get; set; } = null!;

    public string NombBarb { get; set; } = null!;

    public string ApeBarb { get; set; } = null!;

    public string TelefoBarb { get; set; } = null!;

    public string CorreoBarb { get; set; } = null!;

    public string Contrasena { get; set; } = null!;

    public decimal SalarioBarb { get; set; }

    public DateTime? FechaContratacion { get; set; }

    public int IdSede { get; set; }

    public virtual Sede? IdSedeNavigation { get; set; } = null!;

    public virtual ICollection<TbReservarCita> TbReservarCita { get; set; } = new List<TbReservarCita>();
}
