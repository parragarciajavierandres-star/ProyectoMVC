using Microsoft.AspNetCore.Mvc;
using ProyectoMVC.Models;

namespace ProyectoMVC.Controllers
{
    public class ReparacionController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Procesar(Reparacion reparacion)
        {
            return View("Resultado", reparacion);
        }
    }
}