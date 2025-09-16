using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BarberiaWeb.Models;
using Newtonsoft.Json;

namespace BarberiaWeb.Controllers
{
    public class SesionController : Controller
    {
        private readonly BdPurestyleContext bd;
        public SesionController(BdPurestyleContext context)
        {
            bd = context;
            
        }

        // GET: SesionController
        public ActionResult Login()
        {
            return View(new Login());
        }
        [HttpPost]
        public ActionResult Login(Login obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var barbero = bd.TbBarberos
                        .FirstOrDefault(b => b.CorreoBarb == obj.email && b.Contrasena == obj.password);

                    if (barbero == null)
                    {
                        ViewBag.mensaje = "Correo o contraseña incorrectos.";
                        return View(obj);
                    }
                    HttpContext.Session.SetString("Usuario", JsonConvert.SerializeObject(barbero));
                    // Aquí puedes usar Session o ClaimsIdentity según tu esquema
                    TempData["Mensaje"] = $"Bienvenido {barbero.NombBarb}";
                    HttpContext.Session.SetString("UsuarioActivo", barbero.NombBarb);

                    return RedirectToAction("Index", "Home");
                }
            }
            catch (Exception ex)
            {
                ViewBag.mensaje = $"Error al iniciar sesión: {ex.Message}";
            }
            return View(obj);
        }

        // GET: SesionController/Details/5
        public ActionResult Logout(int id)
        {
            HttpContext.Session.Remove("Usuario");
            return View(nameof(Login));
        }

        // GET: SesionController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: SesionController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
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

        // GET: SesionController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: SesionController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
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

        // GET: SesionController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: SesionController/Delete/5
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
