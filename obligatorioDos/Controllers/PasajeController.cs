using Dominio;
using Microsoft.AspNetCore.Mvc;

namespace obligatorioDos.Controllers
{
    public class PasajeController : Controller
    {
        Sistema miSistema = Sistema.Instancia;

        //Muestra la vista de compra de un pasaje para un vuelo especifico
        [HttpGet]
        public IActionResult Comprar(string nroVuelo)
        {
            Vuelo vuelo = miSistema.BuscarVueloPorNumero(nroVuelo);
            ViewBag.Vuelo = vuelo;
            return View();
        }

        //Procesa la compra de un pasaje, validando que sea un cliente
        [HttpPost]
        public IActionResult Comprar(string nroVuelo, DateTime fechaVuelo, TipoEquipaje tipoEquipaje)
        {
            string rol = HttpContext.Session.GetString("rol");

            if (string.IsNullOrEmpty(rol) || (rol != "Cliente" && rol != "ClienteOcasional" && rol != "ClientePremium")) return View ("NoAutorizado");

            try
            {
                string correoCliente = HttpContext.Session.GetString("correo");
                Cliente cliente = miSistema.BuscarClientePorCorreo(correoCliente);
                if (cliente == null) throw new Exception("Cliente no encontrado");

                miSistema.ComprarPasaje(fechaVuelo, tipoEquipaje, nroVuelo, cliente);
                TempData["Exito"] = $"Compra realizada con exito";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("ListadoVuelos", "Vuelo");
        }

        //Muestra los pasajes del cliente 
        [HttpGet]
        public IActionResult MisPasajes()
        {
            string rol = HttpContext.Session.GetString("rol");

            if (string.IsNullOrEmpty(rol) || (rol != "Cliente" && rol != "ClienteOcasional" && rol != "ClientePremium")) return View("NoAutorizado");

            try
            {
                string correoCliente = HttpContext.Session.GetString("correo");
                Cliente cliente = miSistema.BuscarClientePorCorreo(correoCliente);
                if (cliente == null) throw new Exception("Cliente no encontrado.");

                List<Pasaje> pasajes = miSistema.PasajesPorCliente(cliente);

                ViewBag.Listado = pasajes;
                return View(pasajes);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        //Muestra todos los pasajes ordenados por fecha (admin)
        [HttpGet]
        public IActionResult VerTodosLosPasajes()
        {
            string rol = HttpContext.Session.GetString("rol");
            if (string.IsNullOrEmpty(rol) || rol != "Administrador") return View("NoAutorizado");

            try
            {
                List<Pasaje> pasajes = miSistema.PasajesOrdenadosPorFecha();

                ViewBag.Listado = pasajes;
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }



    }



}

