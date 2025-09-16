using BarberiaWeb.Models;

namespace BarberiaWeb.DAO
{
    public class ReservaDAO
    {
        private string cad_cn = "";

        public ReservaDAO(IConfiguration configuration)
        {
            cad_cn = configuration.GetConnectionString("cn1");
        }
        public string GrabarVenta_Web(TbReservarCita reserva, List<DetalleServicio> lista_car)
        {
            // grabando en la cabecera de Ventas_Cab
            int numero_vta = Convert.ToInt32( SqlHelper.ExecuteScalar(cad_cn,
            "SP_GRABAR_CITA", reserva.NombCliente, reserva.ApeCliente,reserva.DniCliente
                       ,reserva.TelCliente,reserva.FechaHora,reserva.IdBarbero,reserva.IdSede));
            //
            // grabando en la cabecera de Ventas_Deta
            foreach (var item in lista_car)
            {
                // grabando en cada fila del detalle con la
                // información de cada articulo seleccionado
                // en el carrito de compra
                SqlHelper.ExecuteNonQuery(cad_cn,
                "SP_GRABAR_DETALLE_CITA", numero_vta,
                item.IdServicio, item.cantidad, item.Precio);
            }
            //
            return numero_vta.ToString();
        }
    }
}
