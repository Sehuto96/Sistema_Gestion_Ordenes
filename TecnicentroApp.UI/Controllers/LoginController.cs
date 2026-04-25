using CapaNegocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CapaEntidad;


namespace TecnicentroApp.UI.Controllers
{
    public class LoginController : Controller
    {
        UsuarioNegocio _negocio = new UsuarioNegocio();

        // Muestra el formulario de login
        public ActionResult Index()
        {
            // Si ya hay sesión activa, va directo al inicio
            if (Session["Usuario"] != null)
                return RedirectToAction("Index", "Ordenes");

            return View();
        }

        // Procesa el login
        [HttpPost]
        public ActionResult Index(string usuario, string contrasena)
        {
            var (ok, mensaje, usuarioEncontrado) =
                _negocio.ValidarLogin(usuario, contrasena);

            if (ok)
            {
                // Guarda los datos del usuario en la sesión
                Session["Usuario"] = usuarioEncontrado.Nombre;
                Session["Rol"] = usuarioEncontrado.Rol;
                Session["TecnicoId"] = usuarioEncontrado.TecnicoId;

                return RedirectToAction("Index", "Ordenes");
            }

            ViewBag.Error = mensaje;
            return View();
        }

        // Cerrar sesión
        public ActionResult Salir()
        {
            Session.Clear();
            return RedirectToAction("Index", "Login");
        }
    }
}