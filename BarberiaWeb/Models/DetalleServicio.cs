using System.ComponentModel.DataAnnotations;

namespace BarberiaWeb.Models
{
    public class DetalleServicio
    {
        [Key]
        public int IdServicio { get; set; }
        public int cantidad { get; set; }
        public decimal Precio { get; set; }

        public decimal subtotal()
        {
            return cantidad * Precio;
        }
    }
}
