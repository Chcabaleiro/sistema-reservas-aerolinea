using Dominio;
using Microsoft.AspNetCore.Mvc;

namespace OBLIGATORIO2.Controllers

{
    public class UsuarioController : Controller
    {
        Sistema miSistema = Sistema.Instancia;

        //Nos envia a la vista donde se puede registrar un usuario anonimo como cliente ocasional
        [HttpGet]
        public IActionResult AltaClienteOcasional()
        {
            return View();
        }

        //Procesa los datos para dar de alta un cliente ocasional en el sistema
        [HttpPost]
        public IActionResult RegistroClienteOcasional(string correoElectronico, string contrasenia, string documentoIdentidad, string nombre, string nacionalidad)
        {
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

                HttpContext.Session.SetString("email", c.CorreoElectronico);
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
            }
            return View("AltaClienteOcasional");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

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

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }




    }
}
