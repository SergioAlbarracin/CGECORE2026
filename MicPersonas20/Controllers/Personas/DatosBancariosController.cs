using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class DatosBancariosController : BaseController
    {
        PersonasService servicio = new PersonasService();
        public DatosBancariosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            Personas persona = Context.Personas.FirstOrDefault(x=>x.DNI==Convert.ToInt32(User.Identity.Name) && x.FechaAltaProvisoria == null);
            if (persona.CBU==null)
            {
                AddPageAlerts(PageAlertType.Error, "Persona Sin Datos Bancarios!!!");
                return Redirect("/");
            }
            return View(persona);
        }
        [ValidarPermisos]
        public IActionResult SucursalesBNADataTable()
        {
            Personas persona = _common.TraePersona();
            var solicitudes = Context.PersonasCuentasBancarias.Where(x => x.Persona.Id == persona.Id && x.FechaBaja == null).OrderByDescending(x => x.Solicitada).OrderByDescending(x => x.Solicitada).Select(x => new CuentasBancariasDTO { Id = x.Id, Solicitada = x.Solicitada, Sucursal = x.Sucursal.Nombre, Estado = x.FechaULH == null ? "Solicitada" : (x.AutorizadaULH != null && x.FechaCGE == null) ? "Aprobada ULH" : x.RechazadaULH != null ? "Rechazada ULH" : "Ejecutada CGE", EstadoId = x.FechaULH == null ? 1 : (x.AutorizadaULH != null && x.FechaCGE == null) ? 2 : x.RechazadaULH != null ? 3 : 4 });
            return DataTable(solicitudes);
        }
        [ValidarPermisos]
        public IActionResult _CreateSolicitud()
        {
            ViewBag.Sucursales = Context.SucursalesBNA.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre + " - " + g.Domicilio + " - " + g.Jurisdiccion, Value = g.Id.ToString() }).Distinct().OrderBy(x => x.Value);
            return PartialView();
        }

        [HttpPost]
        [ValidarPermisos]
        public IActionResult _CreateSolicitud(PersonasCuentasBancarias solicitud)
        {
            Personas persona = Context.Personas.FirstOrDefault(x=>x.DNI==_common.TraePersona().DNI && x.Baja==null);
            solicitud.Sucursal = Context.SucursalesBNA.Find(solicitud.Sucursal.Id);
            solicitud.Persona = persona;
            solicitud.Solicitada = DateTime.Now;
            Context.PersonasCuentasBancarias.Add(solicitud);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud de Cambio de Sucursal Solicitada Correctamente!!!");
            string html = "";
            string texto = "";
            if (persona.Unidad.ULH.eMail!=null)
            {
                html = "<br/>Estimado Encargado de ULH: " + solicitud.Persona.Unidad.ULH.Nombre + "<br/><br/>";
                html += "Nos Agrada Comunicarle que ha recibido en su bandeja de Haberes 2.0 la siguiente solicitud de cambio de Sucursal BNA segun detalle:<br/><br/>";
                html += "<b>Persona:</b> " + solicitud.Persona.Grado + " " + solicitud.Persona.Apellido.Trim() + ", " + solicitud.Persona.Nombres.Trim() + " DNI: " + solicitud.Persona.DNI.ToString() + "<br/>";
                html += "<b>Sucursal Solicitada:</b> " + solicitud.Sucursal.Codigo.ToString() + " - " + solicitud.Sucursal.Nombre + "<br/>";
                html += "<b>Observaciones:</b> " + solicitud.Observaciones + "<br/><br/>";
                html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
                common.EnviarMail(solicitud.Persona.Unidad.ULH.eMail, "Solicitud de Cambio de Sucursal BNA - Causante: " + solicitud.Persona.Apellido.Trim() + ", " + solicitud.Persona.Nombres.Trim() + " - Sucursal BNA: " + solicitud.Sucursal.Nombre, html, "");
                if (persona.Unidad.ULH.EncULH.Device!=null)
                {
                    common.EnviaPush(persona.Unidad.ULH.EncULH.Device, "Solicitud de Cambio de Sucursal BNA","Causante: " + solicitud.Persona.Apellido.Trim() + ", " + solicitud.Persona.Nombres.Trim() + " - Sucursal BNA: " + solicitud.Sucursal.Nombre);
                }
            }
            html = "<br/>Estimado: " + solicitud.Persona.Grado + " " + solicitud.Persona.Apellido.Trim() + ", " + solicitud.Persona.Nombres.Trim() + "<br/><br/>";
            html += "Nos Agrada Comunicarle que ha enviado a la ULH que Ud.Pertenece la solicitud de cambio de Sucursal BNA segun detalle:<br/><br/>";
            html += "<b>Persona:</b> " + solicitud.Persona.Grado + " " + solicitud.Persona.Apellido.Trim() + ", " + solicitud.Persona.Nombres.Trim() + " DNI: " + solicitud.Persona.DNI.ToString() + "<br/>";
            html += "<b>Sucursal Solicitada:</b> " + solicitud.Sucursal.Codigo.ToString() + " - " + solicitud.Sucursal.Nombre + "<br/>";
            html += "<b>Observaciones:</b> " + solicitud.Observaciones + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(solicitud.Persona.Email, "Solicitud de Cambio de Sucursal BNA - Causante: " + solicitud.Persona.Apellido.Trim() + ", " + solicitud.Persona.Nombres.Trim() + " - sucursal BNA: " + solicitud.Sucursal.Nombre, html, "");
            var datos = Context.DatosBNA.FirstOrDefault();
            texto += "Ha recibido en su bandeja de Haberes 2.0 solicitud de cambio de Sucursal BNA segun detalle: ";
            texto += "Persona: " + solicitud.Persona.Grado + " " + solicitud.Persona.Apellido.Trim() + ", " + solicitud.Persona.Nombres.Trim() + " DNI: " + solicitud.Persona.DNI.ToString() ;
            texto += ", Sucursal Solicitada: " + solicitud.Sucursal.Codigo.ToString() + " - " + solicitud.Sucursal.Nombre;
            texto += ", Observaciones: " + solicitud.Observaciones;
            common.EnviaWhatsApp(solicitud.Persona.Unidad.ULH.Whatsapp1, datos.LineaWP, datos.TokenWP,texto, null, null, "", null);
            common.EnviaWhatsApp(solicitud.Persona.Unidad.ULH.Whatsapp2, datos.LineaWP, datos.TokenWP, texto, null, null, "", null);
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _UpdateSolicitud(int Id)
        {
            ViewBag.Sucursales = Context.SucursalesBNA.OrderBy(x=>x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre + " - " + g.Domicilio + " - " + g.Jurisdiccion, Value = g.Id.ToString() }).Distinct().OrderBy(x => x.Value);
            var solicitud = Context.PersonasCuentasBancarias.Find(Id);
            return PartialView(solicitud);
        }
        [ValidarPermisos]
        public IActionResult _DeleteSolicitud(int Id)
        {
            var solicitud = Context.PersonasCuentasBancarias.Find(Id);
            solicitud.FechaBaja = DateTime.Now;
            Context.PersonasCuentasBancarias.Update(solicitud);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud de Cambio de Sucursal Anulada Correctamente!!!");
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidarPermisos]
        public IActionResult _UpdateSolicitud(PersonasCuentasBancarias solicitud)
        {
            var solicitudmodifica = Context.PersonasCuentasBancarias.Find(solicitud.Id);
            solicitudmodifica.Sucursal = Context.SucursalesBNA.Find(solicitud.Sucursal.Id);
            solicitudmodifica.Observaciones = solicitud.Observaciones;
            Context.PersonasCuentasBancarias.Update(solicitudmodifica);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud de Cambio de Sucursal Modificada Correctamente!!!");
            string html = "";
            if (solicitudmodifica.Persona.Unidad.ULH.eMail != null)
            {
                html = "<br/>Estimado Encargado de ULH: " + solicitudmodifica.Persona.Unidad.ULH.Nombre + "<br/><br/>";
                html += "Nos Agrada Comunicarle que ha recibido en su bandeja de Haberes 2.0 la siguiente modificacion de solicitud de cambio de Sucursal BNA segun detalle:<br/><br/>";
                html += "<b>Persona:</b> " + solicitudmodifica.Persona.Grado + " " + solicitudmodifica.Persona.Apellido.Trim() + ", " + solicitudmodifica.Persona.Nombres.Trim() + " DNI: " + solicitudmodifica.Persona.DNI.ToString() + "<br/>";
                html += "<b>Sucursal Solicitada:</b> " + solicitudmodifica.Sucursal.Codigo.ToString() + " - " + solicitudmodifica.Sucursal.Nombre + "<br/>";
                html += "<b>Observaciones:</b> " + solicitudmodifica.Observaciones + "<br/><br/>";
                html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
                common.EnviarMail(solicitudmodifica.Persona.Unidad.ULH.eMail, "Modificacion de Solicitud de Cambio de Sucursal BNA - Causante: " + solicitudmodifica.Persona.Apellido.Trim() + ", " + solicitudmodifica.Persona.Nombres.Trim() + " - Sucursal BNA: " + solicitudmodifica.Sucursal.Nombre, html, "");
            }
            html = "<br/>Estimado: " + solicitudmodifica.Persona.Grado + " " + solicitudmodifica.Persona.Apellido.Trim() + ", " + solicitudmodifica.Persona.Nombres.Trim() + "<br/><br/>";
            html += "Nos Agrada Comunicarle que ha enviado a la ULH que Ud.Pertenece la modificacion de solicitud de cambio de Sucursal BNA segun detalle:<br/><br/>";
            html += "<b>Persona:</b> " + solicitudmodifica.Persona.Grado + " " + solicitudmodifica.Persona.Apellido.Trim() + ", " + solicitudmodifica.Persona.Nombres.Trim() + " DNI: " + solicitudmodifica.Persona.DNI.ToString() + "<br/>";
            html += "<b>Sucursal Solicitada:</b> " + solicitudmodifica.Sucursal.Codigo.ToString() + " - " + solicitudmodifica.Sucursal.Nombre + "<br/>";
            html += "<b>Observaciones:</b> " + solicitudmodifica.Observaciones + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(solicitudmodifica.Persona.Email, "Modificacion de Solicitud de Cambio de Sucursal BNA - Causante: " + solicitudmodifica.Persona.Apellido.Trim() + ", " + solicitudmodifica.Persona.Nombres.Trim() + " - sucursal BNA: " + solicitudmodifica.Sucursal.Nombre, html, "");
            var datos = Context.DatosBNA.FirstOrDefault();
            string texto = "";
            texto += "Ha recibido en su bandeja de Haberes 2.0 solicitud de cambio de Sucursal BNA segun detalle: ";
            texto += "Persona: " + solicitud.Persona.Grado + " " + solicitud.Persona.Apellido.Trim() + ", " + solicitud.Persona.Nombres.Trim() + " DNI: " + solicitud.Persona.DNI.ToString();
            texto += ", Sucursal Solicitada: " + solicitud.Sucursal.Codigo.ToString() + " - " + solicitud.Sucursal.Nombre;
            texto += ", Observaciones: " + solicitud.Observaciones;
            common.EnviaWhatsApp(solicitud.Persona.Unidad.ULH.Whatsapp1, datos.LineaWP, datos.TokenWP, texto, null, null, "", null);
            common.EnviaWhatsApp(solicitud.Persona.Unidad.ULH.Whatsapp2, datos.LineaWP, datos.TokenWP, texto, null, null, "", null);
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _VerMapa(int Id)
        {
            var solicitud = Context.PersonasCuentasBancarias.Find(Id);
            return PartialView(solicitud);
        }
    }
}