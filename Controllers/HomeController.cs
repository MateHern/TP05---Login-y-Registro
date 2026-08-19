using Microsoft.AspNetCore.Mvc;
using TP_LOGINN.Models;

namespace TP_LOGINN.Controllers
{
    public class HomeController : Controller
    {
        BD bd = new BD();

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string nombreUsuario, string contrasenia)
        {
            Usuario usuario = bd.Login(nombreUsuario, contrasenia);

            if (usuario != null)
            {
                HttpContext.Session.SetInt32("IdUsuario", usuario.Id);

                return RedirectToAction("Bienvenida");
            }

            ViewBag.Mensaje = "Usuario o contraseña incorrectos";

            return View();
        }

        public IActionResult Registro()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Registro(Usuario usuario)
        {
            Usuario usuarioExiste = bd.BuscarUsuario(usuario.NombreUsuario);

            if (usuarioExiste != null)
            {
                ViewBag.Mensaje = "Ese usuario ya existe";

                return View();
            }

            bd.RegistrarUsuario(usuario);

            return RedirectToAction("Login");
        }

        public IActionResult Bienvenida()
        {
            int? id = HttpContext.Session.GetInt32("IdUsuario");

            if (id == null)
            {
                return RedirectToAction("Login");
            }

            Usuario usuario = bd.BuscarUsuarioPorId(id.Value);

            return View(usuario);
        }

        [HttpGet]
        public IActionResult CambiarContrasenia()
        {
            int? id = HttpContext.Session.GetInt32("IdUsuario");

            if (id == null)
            {
                return RedirectToAction("Login");
            }

            return View();
        }

        [HttpPost]
        public IActionResult CambiarContrasenia(string contraseniaActual, string nuevaContrasenia, string repetirNuevaContrasenia)
        {
            int? id = HttpContext.Session.GetInt32("IdUsuario");

            if (id == null)
            {
                return RedirectToAction("Login");
            }

            if (string.IsNullOrWhiteSpace(contraseniaActual) || string.IsNullOrWhiteSpace(nuevaContrasenia) || string.IsNullOrWhiteSpace(repetirNuevaContrasenia))
            {
                ViewBag.Mensaje = "Debe completar todos los campos.";
                return View();
            }

            if (nuevaContrasenia != repetirNuevaContrasenia)
            {
                ViewBag.Mensaje = "Las nuevas contraseñas no coinciden.";
                return View();
            }

            if (nuevaContrasenia == contraseniaActual)
            {
                ViewBag.Mensaje = "La nueva contraseña debe ser distinta a la actual.";
                return View();
            }

            bool actualizado = bd.CambiarContrasenia(id.Value, contraseniaActual, nuevaContrasenia);

            if (!actualizado)
            {
                ViewBag.Mensaje = "La contraseña actual es incorrecta.";
                return View();
            }

            TempData["MensajeExito"] = "Contraseña actualizada correctamente.";
            return RedirectToAction("Bienvenida");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
    }
}