using Microsoft.AspNetCore.Mvc;
using ProyectoMVC.Models;

namespace ProyectoMVC.Controllers
{
    public class ElectrodomesticoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Procesar(Electrodomestico electrodomestico)
        {
            return View("Resultado", electrodomestico);
        }
    }
}
