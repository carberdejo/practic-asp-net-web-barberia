using System.ComponentModel.DataAnnotations;

namespace BarberiaWeb.Models
{
    public class Login
    {
        [Key]
        public string email { get; set; }
        public string password { get; set; }
    }
}
