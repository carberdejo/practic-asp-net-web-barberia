using BarberiaWeb.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BarberiaWeb.Controllers
{
    public class ServiciosController : Controller
    {
        private readonly BdPurestyleContext bd;
        public ServiciosController(BdPurestyleContext context)
        {
            bd = context;
        }
        // GET: ServiciosController
        public ActionResult IndexServicio()
        {
            return View(bd.Servicios.ToList());
        }

        // GET: ServiciosController/Details/5
        public ActionResult DetailsServicios(int id)
        {
            return View(bd.Servicios.Find(id));
        }

        // GET: ServiciosController/Create
        public ActionResult CreateServicios()
        {
            return View(new Servicio());
        }

        // POST: ServiciosController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateServicios(Servicio obj)
        {
            try
            {
                if(ModelState.IsValid)
                {
                    bd.Servicios.Add(obj);
                    bd.SaveChanges();
                    return RedirectToAction(nameof(IndexServicio));
                }
               
            }
            catch(Exception e)
            {
               ViewBag.mensaje = "Ocurrio un error"+ e.Message;
            }
            return View(obj);
        }

        // GET: ServiciosController/Edit/5
        public ActionResult EditServicios(int id)
        {
            return View(bd.Servicios.Find(id));
        }

        // POST: ServiciosController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditServicios(int id, Servicio obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    bd.Servicios.Update(obj);
                    bd.SaveChanges();
                    return RedirectToAction(nameof(IndexServicio));
                }
            }
            catch(Exception e)
            {
                ViewBag.mensaje = "Ocurrio un error" + e.Message;
            }
            return View();
        }

        // GET: ServiciosController/Delete/5
        public ActionResult DeleteServicios(int id)
        {
            return View(bd.Servicios.Find(id));
        }

        // POST: ServiciosController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteServicios(int id, IFormCollection collection)
        {
            try
            {
                var eli = bd.Servicios.Find(id);
                bd.Servicios.Remove(eli!);
                bd.SaveChanges();
                return RedirectToAction(nameof(IndexServicio));
            }
            catch(Exception e)
            {
                ViewBag.mensaje = "Ocurrio un error" + e.Message;
            }
            return View();
        }
    }
}
