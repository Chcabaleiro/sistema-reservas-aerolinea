using Dominio;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace obligatorioDos.Controllers

{
    public class UsuarioController : Controller
    {
        Sistema miSistema = Sistema.Instancia;

        //Nos envia a la vista donde se puede registrar un usuario anonimo como cliente ocasional
        [HttpGet]
        public IActionResult AltaClienteOcasional()
        {
            string rol = HttpContext.Session.GetString("rol");
            if (!string.IsNullOrEmpty(rol)) return View("NoAutorizado");
            return View();
        }

        //Procesa los datos para dar de alta un cliente ocasional en el sistema
        [HttpPost]
        public IActionResult AltaClienteOcasional(string correoElectronico, string contrasenia, string documentoIdentidad, string nombre, string nacionalidad)
        {
            string rol = HttpContext.Session.GetString("rol");
            if (!string.IsNullOrEmpty(rol) && rol != "Administrador") return View("NoAutorizado");

            try
            {
                if (string.IsNullOrEmpty(correoElectronico)) throw new Exception("El correo no puede ser vacio");
                if (string.IsNullOrEmpty(contrasenia) || contrasenia.Length < 8) throw new Exception("La contraseña no puede ser vacia y debe tener al menos 8 caracteres");
                if (string.IsNullOrEmpty(documentoIdentidad)) throw new Exception("El documento no puede ser vacio");
                if (string.IsNullOrEmpty(nombre)) throw new Exception("El nombre no puede ser vacio");
                if (string.IsNullOrEmpty(nacionalidad)) throw new Exception("La nacionalidad no puede ser vacia");

                ClienteOcasional c = new ClienteOcasional(correoElectronico, contrasenia, documentoIdentidad, nombre, nacionalidad);
                miSistema.AgregarClienteOcasional(c);
                ViewBag.Exito = "Cliente ocasional dado de alta";

                HttpContext.Session.SetString("correo", c.CorreoElectronico);
                HttpContext.Session.SetString("rol", c.Rol());

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ViewBag.CorreoElectronico = correoElectronico;
                ViewBag.Contrasenia = contrasenia;
                ViewBag.DocumentoIdentidad = documentoIdentidad;
                ViewBag.Nombre = nombre;
                ViewBag.Nacionalidad = nacionalidad;
                ViewBag.Error = ex.Message;
                return View("AltaClienteOcasional");
            }
            
        }


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        //Procesa  credenciales e inicia sesion
        [HttpPost]
        public IActionResult Login(string correoElectronico, string contrasenia)
        {
            try
            {
                if (string.IsNullOrEmpty(correoElectronico)) throw new Exception("Correo electronico vacio");
                if (string.IsNullOrEmpty(contrasenia)) throw new Exception("Contraseña vacia");
                Usuario usuario = miSistema.BuscarUsuarioLogin(correoElectronico, contrasenia);
                if (usuario == null) throw new Exception("Correo electronico o contraseña invalidos");

                HttpContext.Session.SetString("correo", usuario.CorreoElectronico);
                HttpContext.Session.SetString("rol", usuario.Rol());

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.CorreoElectronico = correoElectronico;
                return View();
            }
        }

        //Muestra el perfil del cliente logueado
        [HttpGet]
        public IActionResult MiPerfil()
        {
            string rol = HttpContext.Session.GetString("rol");
            if (string.IsNullOrEmpty(rol) || (rol != "Cliente" && rol != "ClienteOcasional" && rol != "ClientePremium")) return View("NoAutorizado");

            try
            {
                string correo = HttpContext.Session.GetString("correo");
                Cliente cliente = miSistema.BuscarClientePorCorreo(correo);

                if (cliente == null) throw new Exception("Usuario no encontrado.");

                ViewBag.Cliente = cliente;
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        //Listar todos los clientes (Admin)
        public IActionResult ListarClientes()
        {
            if (TempData["Error"] != null) ViewBag.Error = TempData["Error"];
            if (TempData["Exito"] != null) ViewBag.Exito = TempData["Exito"];

            string rol = HttpContext.Session.GetString("rol");
            if (string.IsNullOrEmpty(rol) || rol != "Administrador") return View("NoAutorizado");

            try
            {
                List<Cliente> clientes = miSistema.ClientesOrdenadosPorDocumento();

                ViewBag.Listado = clientes;

                return View(clientes);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        //Muestra el formulario para modificar un cliente (admin)
        [HttpGet]
        public IActionResult Modificar(string? correo)
        {
            string rol = HttpContext.Session.GetString("rol");
            if (string.IsNullOrEmpty(rol) || rol != "Administrador") return View("NoAutorizado");

            if (string.IsNullOrEmpty(correo))
            {
                return RedirectToAction("ListarClientes");
            }
            else
            {
                Usuario usuario = miSistema.BuscarClientePorCorreo(correo);
                Cliente cliente = usuario as Cliente;

                if (cliente == null)
                {
                    ViewBag.Error = "No se encontro el cliente";
                }
                else
                {
                    ViewBag.Cliente = cliente;
                }

                return View();
            }
        }

        //Procesa la modificacion de un cliente (admin)
        [HttpPost]
        public IActionResult ProcesarModificar(string correo, int puntos, bool esElegible)
        {
            string rol = HttpContext.Session.GetString("rol");
            if (string.IsNullOrEmpty(rol) || rol != "Administrador") return View("NoAutorizado");

            try
            {
                if (string.IsNullOrEmpty(correo)) throw new Exception("El correo no puede ser vacio");

                Usuario usuario = miSistema.BuscarClientePorCorreo(correo);
                Cliente cliente = usuario as Cliente;

                if (cliente == null) throw new Exception("Cliente no encontrado");

                if (cliente is ClientePremium)
                {
                    if (puntos < 0) throw new Exception("Puntos incorrectos");
                    miSistema.ModificarClientePremium(correo, puntos);
                }
                else if (cliente is ClienteOcasional)
                {
                    miSistema.ModificarClienteOcasional(correo, esElegible);
                }

                TempData["Exito"] = $"Cliente {correo} modificado correctamente";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("ListarClientes");
        }

        //Cierra sesion del usuario y redirige al login
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }





    }
}
