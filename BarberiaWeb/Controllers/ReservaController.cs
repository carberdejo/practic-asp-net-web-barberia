using BarberiaWeb.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using BarberiaWeb.DAO;
using ProyClienteSpaHelena.Security;

namespace BarberiaWeb.Controllers
{
    [AuthorizeSession]
    public class ReservaController : Controller
    {
        private readonly BdPurestyleContext bd;
        private readonly ReservaDAO dao;
        public ReservaController(BdPurestyleContext context ,ReservaDAO _dao)
        {
            bd = context;
            dao = _dao;
        }

        List<DetalleServicio>lista = new List<DetalleServicio>();
        void GrabarCarrito()
        {
            HttpContext.Session.SetString("Carrito",
            JsonConvert.SerializeObject(lista));
        }
        List<DetalleServicio> RecuperarCarrito()
        {
            return
                JsonConvert.DeserializeObject<List<DetalleServicio>>(
                    HttpContext.Session.GetString("Carrito")!)!;
        }

        // GET: ReservaController
        public ActionResult IndexReserva()
        {
            
            return View(bd.TbReservarCitas.ToList());
        }

        // GET: ReservaController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }
        
        public ActionResult AgregarServicio()
        {
            if (HttpContext.Session.GetString("Carrito") == null)
                GrabarCarrito();

            lista = RecuperarCarrito();
            ViewBag.servicios = new SelectList(bd.Servicios.ToList(), "IdServicio", "NomServicio");

            return View(lista);
        }
        [HttpPost]
        public ActionResult AgregarServicio(DetalleServicio obj)
        {
            if (ModelState.IsValid)
            {
                lista = RecuperarCarrito();
                lista.Add(obj);
                GrabarCarrito();
                return RedirectToAction("AgregarServicio");
            }
            ViewBag.servicios = new SelectList(bd.Servicios.ToList(), "IdServicio", "NomServicio");

            return View(RecuperarCarrito());
        }

        // GET: ReservaController/Create
        public ActionResult CreateReserva()
        {
            if (HttpContext.Session.GetString("Carrito") == null)
                GrabarCarrito();

            lista = RecuperarCarrito();

            ViewBag.sede = new SelectList(bd.Sedes.ToList(), "IdSede", "NomSede");
            ViewBag.barbero = new SelectList(bd.TbBarberos.ToList(), "IdBarb", "NombBarb");
            return View(new TbReservarCita());
        }

        // POST: ReservaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateReserva(TbReservarCita obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    HttpContext.Session.SetString("cliente", JsonConvert.SerializeObject(obj));
                    return RedirectToAction(nameof(AgregarServicio));
                }
                
            }
            catch(Exception ex)
            {
                ViewBag.mensaje = ex.Message;
            }
            ViewBag.sede = new SelectList(bd.Sedes.ToList(), "IdSede", "NomSede");
            ViewBag.barbero = new SelectList(bd.TbBarberos.ToList(), "IdBarb", "NombBarb");
            return View(obj);
        }

        public ActionResult FinalizarReserva()
        {
            var clienteJson = HttpContext.Session.GetString("cliente");
            var lista = RecuperarCarrito();

            if (clienteJson == null || !lista.Any())
            {
                TempData["mensaje"] = "No se puede finalizar la reserva sin cabecera y servicios.";
                return RedirectToAction("CreateReserva");
            }

            var cliente = JsonConvert.DeserializeObject<TbReservarCita>(clienteJson);
            string mensaje = dao.GrabarVenta_Web(cliente!, lista);

            TempData["mensaje"] = "Cita N° " + mensaje + " grabada correctamente";

            // Limpiar sesiones
            HttpContext.Session.Remove("cliente");
            HttpContext.Session.Remove("Carrito");

            return RedirectToAction("Index", "Home");
        }



        // POST: ReservaController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult terminado(int id)
        {
            try
            {
                var reserva = bd.TbReservarCitas.Find(id);
                if (reserva != null)
                {
                    reserva.EstadoCita = "Terminado";
                    bd.SaveChanges();
                }
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ReservaController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ReservaController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
