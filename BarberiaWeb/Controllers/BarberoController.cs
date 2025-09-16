using BarberiaWeb.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProyClienteSpaHelena.Security;

namespace BarberiaWeb.Controllers
{
    [AuthorizeSession]
    public class BarberoController : Controller
    {
        private readonly BdPurestyleContext bd;
        public BarberoController(BdPurestyleContext context)
        {
            bd = context;
        }
        // GET: BarberoController
        public ActionResult IndexBarberos()
        {
            return View(bd.TbBarberos.ToList());
        }

        // GET: BarberoController/Details/5
        public ActionResult DetailsBarbero(int id)
        {
            return View(bd.TbBarberos.Find(id));
        }

        // GET: BarberoController/Create
        public ActionResult CreateBarbero()
        {
            ViewBag.sede = new SelectList(bd.Sedes.ToList(), "IdSede", "NomSede");
            return View(new TbBarbero());
        }

        // POST: BarberoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateBarbero(TbBarbero obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var modelo = bd.TbBarberos.Add(obj);
                    bd.SaveChanges();
                    return RedirectToAction(nameof(IndexBarberos));

                }
            }
            catch(Exception ex)
            {
                return View(ex.Message);
            }
            ViewBag.sede = new SelectList(bd.Sedes.ToList(), "IdSede", "NomSede");
            return View(obj);   
        }

        // GET: BarberoController/Edit/5
        public ActionResult EditBarbero(int id)
        {
            var buscar = bd.TbBarberos.Find(id);
            return View(buscar);
        }

        // POST: BarberoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditBarbero(int id, TbBarbero obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var modelo = bd.TbBarberos.Update(obj);
                    bd.SaveChanges();
                    return RedirectToAction(nameof(IndexBarberos));

                }
            }
            catch (Exception ex)
            {
                return View(ex.Message);
            }
            return View(obj);
        }

        // GET: BarberoController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: BarberoController/Delete/5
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
