using CapaNegocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CapaEntidad;

namespace TecnicentroApp.UI.Controllers
{
    public class OrdenesController : Controller
    {
        OrdenNegocio _negocio = new OrdenNegocio();
        TecnicoNegocio _tecnicoNegocio = new TecnicoNegocio();
        ClienteNegocio _clienteNegocio = new ClienteNegocio();

        public ActionResult Index()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            string rol = Session["Rol"].ToString();
            int? tecnicoId = Session["TecnicoId"] as int?;

            var ordenes = (rol == "Coordinador")
                ? _negocio.ObtenerTodas()
                : _negocio.ObtenerPorTecnico(tecnicoId.Value);

            ViewBag.Rol = rol;
            ViewBag.Usuario = Session["Usuario"].ToString();

            return View(ordenes);
        }

        // Muestra el formulario de nueva orden
        public ActionResult Nueva()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            if (Session["Rol"].ToString() != "Coordinador")
                return RedirectToAction("Index");

            ViewBag.Tecnicos = _tecnicoNegocio.ObtenerTecnicos();
            ViewBag.NumeroOrden = _negocio.ObtenerSiguienteNumero();
            ViewBag.Usuario = Session["Usuario"].ToString();
            ViewBag.Rol = Session["Rol"].ToString();

            return View();
        }

        // Guarda la orden nueva
        [HttpPost]
        public ActionResult Nueva(OrdenEntidad orden)
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            orden.NumeroOrden = _negocio.ObtenerSiguienteNumero();

            var (ok, mensaje) = _negocio.GuardarOrden(orden);

            if (ok)
                return RedirectToAction("Index");

            ViewBag.Error = mensaje;
            ViewBag.Tecnicos = _tecnicoNegocio.ObtenerTecnicos();
            ViewBag.NumeroOrden = orden.NumeroOrden;
            ViewBag.Usuario = Session["Usuario"].ToString();
            ViewBag.Rol = Session["Rol"].ToString();

            return View(orden);
        }

        // Búsqueda de clientes para el formulario (AJAX)
        public ActionResult BuscarClientes(string q)
        {
            var clientes = _clienteNegocio.BuscarClientes(q);
            var resultado = clientes.Select(c => new {
                c.ClienteId,
                c.Nombre,
                c.Celular,
                c.Ciudad
            });
            return Json(resultado, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult GuardarClienteAjax(CapaEntidad.ClienteEntidad cliente)
        {
            var (ok, mensaje, clienteId) = _clienteNegocio.GuardarCliente(cliente);
            return Json(new { ok, mensaje, clienteId, cliente.Nombre, cliente.Celular, cliente.Ciudad });
        }

        public ActionResult Detalle(int id)
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            string rol = Session["Rol"].ToString();
            int? tecnicoId = Session["TecnicoId"] as int?;

            var orden = _negocio.ObtenerPorId(id);

            if (orden == null)
                return RedirectToAction("Index");

            if (rol == "Tecnico" && orden.TecnicoId != tecnicoId)
                return RedirectToAction("Index");

            // Cargar firma del técnico
            var tecnico = _tecnicoNegocio.ObtenerPorId(orden.TecnicoId);
            ViewBag.FirmaTecnico = tecnico?.FirmaBase64 ?? "";
            ViewBag.Rol = rol;
            ViewBag.Usuario = Session["Usuario"].ToString();

            return View(orden);
        }

        [HttpPost]
        public ActionResult CambiarEstado(int ordenId, string nuevoEstado,
    string trabajoRealizado, string nombreRecibe,
    string tipoMaquina, string numeroSerial, string marcaMaquina)
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            _negocio.CambiarEstado(ordenId, nuevoEstado,
                trabajoRealizado, nombreRecibe,
                tipoMaquina, numeroSerial, marcaMaquina);

            return RedirectToAction("Detalle", new { id = ordenId });
        }

        public ActionResult MiFirma()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            if (Session["Rol"].ToString() != "Tecnico")
                return RedirectToAction("Index");

            int tecnicoId = (int)Session["TecnicoId"];
            var tecnico = _tecnicoNegocio.ObtenerPorId(tecnicoId);

            ViewBag.Usuario = Session["Usuario"].ToString();
            ViewBag.Rol = Session["Rol"].ToString();

            return View(tecnico);
        }

        [HttpPost]
        public ActionResult MiFirma(HttpPostedFileBase firma)
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            int tecnicoId = (int)Session["TecnicoId"];

            if (firma != null && firma.ContentLength > 0)
            {
                byte[] bytes;
                using (var br = new System.IO.BinaryReader(firma.InputStream))
                    bytes = br.ReadBytes(firma.ContentLength);

                string base64 = "data:" + firma.ContentType + ";base64," +
                                Convert.ToBase64String(bytes);

                _tecnicoNegocio.GuardarFirma(tecnicoId, base64);
            }

            return RedirectToAction("MiFirma");
        }

        public ActionResult Editar(int id)
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            if (Session["Rol"].ToString() != "Coordinador")
                return RedirectToAction("Index");

            var orden = _negocio.ObtenerPorId(id);
            if (orden == null) return RedirectToAction("Index");

            ViewBag.Tecnicos = _tecnicoNegocio.ObtenerTecnicos();
            ViewBag.Usuario = Session["Usuario"].ToString();
            ViewBag.Rol = Session["Rol"].ToString();

            return View(orden);
        }

        [HttpPost]
        public ActionResult Editar(OrdenEntidad orden)
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            var (ok, mensaje) = _negocio.EditarOrden(orden);

            if (ok)
                return RedirectToAction("Detalle", new { id = orden.OrdenId });

            ViewBag.Error = mensaje;
            ViewBag.Tecnicos = _tecnicoNegocio.ObtenerTecnicos();
            ViewBag.Usuario = Session["Usuario"].ToString();
            ViewBag.Rol = Session["Rol"].ToString();

            return View(orden);
        }
    }
}