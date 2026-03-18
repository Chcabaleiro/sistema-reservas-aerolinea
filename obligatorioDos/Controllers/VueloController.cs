using Dominio;
using Microsoft.AspNetCore.Mvc;

namespace obligatorioDos.Controllers
{
    public class VueloController : Controller
    {
        Sistema miSistema = Sistema.Instancia;

        //Muestra el listado completo de vuelos para clientes logueados
        public IActionResult ListadoVuelos()
        {
            string rol = HttpContext.Session.GetString("rol");

            if (string.IsNullOrEmpty(rol) || (rol != "Cliente" && rol != "ClienteOcasional" && rol != "ClientePremium")) return View("NoAutorizado");

            if (TempData["Exito"] != null) ViewBag.Exito = TempData["Exito"];
            if (TempData["Error"] != null) ViewBag.Error = TempData["Error"];

            ViewBag.Listado = miSistema.ListadoVuelos();
            return View();
        }

        //Muestra el formulario para buscar vuelos por aeropuerto
        [HttpGet]
        public IActionResult BuscarVueloPorAeropuerto()
        {
            string rol = HttpContext.Session.GetString("rol");
            if (string.IsNullOrEmpty(rol) || (rol != "Cliente" && rol != "ClienteOcasional" && rol != "ClientePremium")) return View("NoAutorizado");
            return View();
        }

        //Procesa la busqueda de vuelos por aeropuerto
        [HttpPost]
        public IActionResult BuscarVueloPorAeropuerto(string aeropuertoSalida, string aeropuertoLlegada)
        {
            string rol = HttpContext.Session.GetString("rol");
            if (string.IsNullOrEmpty(rol) || (rol != "Cliente" && rol != "ClienteOcasional" && rol != "ClientePremium")) return View("NoAutorizado");

            List<Vuelo> vuelosFiltrados = miSistema.ListarVuelosPorAeropuerto(aeropuertoSalida, aeropuertoLlegada);
            ViewBag.Listado = vuelosFiltrados;
            return View();
        }



    }
}
