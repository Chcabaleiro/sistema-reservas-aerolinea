using Dominio;
using Microsoft.AspNetCore.Mvc;

namespace OBLIGATORIO2.Controllers
{
    public class VueloController : Controller
    {
        Sistema miSistema = Sistema.Instancia;

        public IActionResult Index()
        {
            ViewBag.Listado = miSistema.ListadoVuelos();
            return View();
        }

        public IActionResult ListadoVuelos()
        {
            return View();
        }


    }
}
