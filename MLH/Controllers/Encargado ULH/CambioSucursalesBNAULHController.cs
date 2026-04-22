using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class CambioSucursalesBNAULHController : BaseController
    {
        CreditosService servicio = new CreditosService();
        public CambioSucursalesBNAULHController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var persona = _common.TraePersona();
            var lista = new List<SelectListItem>();
            lista.Add(new SelectListItem { Text = "Solo Solicitados", Value = "2" });
            lista.Add(new SelectListItem { Text = "Solo Aprobados ULH", Value = "3" });
            lista.Add(new SelectListItem { Text = "Solo Rechazados ULH", Value = "4" });
            lista.Add(new SelectListItem { Text = "Solo Ejecutados CGE", Value = "5" });
            lista.Add(new SelectListItem { Text = "Todos", Value = "1" });
            ViewBag.Estados = lista;
            ViewBag.Unidades = Context.Unidades.Where(x => x.ULH.Id == persona.Unidad.ULH.Id || persona.Perfil.Local==false).Select(g => new SelectListItem() { Text = "Ver Solo " + g.Nombre, Value = g.Id.ToString() });
            return View();
        }
        [ValidarPermisos]
        public IActionResult AprobacionULHDataTable(int EstadoId,int UnidadId)
        {
            Personas persona = _common.TraePersona();
            var solicitudes = Context.PersonasCuentasBancarias.Where(x => (x.Persona.Unidad.ULH.Id == persona.Unidad.ULH.Id || x.Persona.Unidad.Id==UnidadId || persona.Perfil.Local==false) && x.FechaBaja == null && (EstadoId==1 || (EstadoId==2 && x.FechaULH==null) || (EstadoId==3 && x.AutorizadaULH!=null) || (EstadoId==4 && x.RechazadaULH!=null) || (EstadoId==5 && x.FechaCGE!=null))).OrderByDescending(x => x.Solicitada).Select(x => new CuentasBancariasDTO { Id = x.Id, Solicitada = x.Solicitada, Sucursal = x.Sucursal.Nombre, Estado = x.FechaULH == null ? "Solicitada" : (x.AutorizadaULH != null && x.FechaCGE==null)? "Aprobada ULH" : x.RechazadaULH!=null? "Rechazada ULH"  : "Ejecutada CGE", EstadoId = x.FechaULH == null ? 1 : (x.AutorizadaULH != null && x.FechaCGE==null) ? 2 : x.RechazadaULH != null ? 3 : 4, Apellido=x.Persona.Apellido,DNI=x.Persona.DNI.ToString(),Grado=x.Persona.Categoria.Abreviatura,Nombres=x.Persona.Nombres });
            
            return DataTable(solicitudes);
        }
        [ValidarPermisos]
        public IActionResult _ApruebaULH(int Id)
        {
            var persona = Context.Personas.FirstOrDefault(x=>x.DNI==Convert.ToInt32(User.Identity.Name));
            var solicitud = Context.PersonasCuentasBancarias.Find(Id);
            solicitud.AutorizadaULH = persona;
            solicitud.FechaULH = DateTime.Now;
            Context.PersonasCuentasBancarias.Update(solicitud);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud De Cambio de Sucursal Aprobada Por ULH!");
            string html = "";
            html = "<br/>Estimado: " + solicitud.Persona.Grado + " " + solicitud.Persona.Apellido.Trim() + ", " + solicitud.Persona.Nombres.Trim() + "<br/><br/>";
            html += "Nos Agrada Comunicarle que su ULH a Aprobado la solicitud de cambio de Sucursal BNA segun detalle:<br/><br/>";
            html += "<b>Persona:</b> " + solicitud.Persona.Grado + " " + solicitud.Persona.Apellido.Trim() + ", " + solicitud.Persona.Nombres.Trim() + " DNI: " + solicitud.Persona.DNI.ToString() + "<br/>";
            html += "<b>Sucursal Solicitada:</b> " + solicitud.Sucursal.Codigo.ToString() + " - " + solicitud.Sucursal.Nombre + "<br/>";
            html += "<b>Observaciones:</b> " + solicitud.Observaciones + "<br/><br/>";
            html += "<b>Aprobador:</b> " + solicitud.AutorizadaULH.Categoria.Abreviatura+" "+solicitud.AutorizadaULH.Apellido+", "+solicitud.AutorizadaULH.Nombres + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(solicitud.Persona.Email, "Solicitud de Cambio de Sucursal BNA Aprobada Por ULH", html, "");
            return RedirectToAction(nameof(Index));
        }

        [ValidarPermisos]
        public IActionResult _RechazaULH(int Id)
        {
            var solicitud = Context.PersonasCuentasBancarias.Find(Id);
            return PartialView(solicitud);
        }

        [ValidarPermisos]
        [HttpPost]
        public IActionResult _RechazaULH(PersonasCuentasBancarias solicitudorigen)
        {
            var persona = _common.TraePersona();
            var solicitud = Context.PersonasCuentasBancarias.Find(solicitudorigen.Id);
            solicitud.RechazadaULH = persona;
            solicitud.FechaULH = DateTime.Now;
            solicitud.ObservacionesULH = solicitudorigen.ObservacionesULH;
            Context.PersonasCuentasBancarias.Update(solicitud);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud De Cambio de Sucursal Rechazada Por ULH!");
            string html = "";
            html = "<br/>Estimado: " + solicitud.Persona.Grado + " " + solicitud.Persona.Apellido.Trim() + ", " + solicitud.Persona.Nombres.Trim() + "<br/><br/>";
            html += "Le Comunicamos que su ULH a Rechazado la solicitud de cambio de Sucursal BNA segun detalle:<br/><br/>";
            html += "<b>Persona:</b> " + solicitud.Persona.Grado + " " + solicitud.Persona.Apellido.Trim() + ", " + solicitud.Persona.Nombres.Trim() + " DNI: " + solicitud.Persona.DNI.ToString() + "<br/>";
            html += "<b>Sucursal Solicitada:</b> " + solicitud.Sucursal.Codigo.ToString() + " - " + solicitud.Sucursal.Nombre + "<br/>";
            html += "<b>Observaciones:</b> " + solicitud.ObservacionesULH + "<br/><br/>";
            html += "<b>Responsable ULH:</b> " + solicitud.RechazadaULH.Categoria.Abreviatura + " " + solicitud.RechazadaULH.Apellido + ", " + solicitud.RechazadaULH.Nombres + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(solicitud.Persona.Email, "Solicitud de Cambio de Sucursal BNA Rechazada Por ULH", html, "");
            return RedirectToAction(nameof(Index));
        }
        [ValidarPermisos]
        public IActionResult _VerMapa(int Id)
        {
            var solicitud = Context.PersonasCuentasBancarias.Find(Id);
            return PartialView(solicitud);
        }

        [ValidarPermisos]
        public ActionResult _VerDatosPersona(int id)
        {
            Personas persona = Context.PersonasCuentasBancarias.Find(id).Persona;
            return PartialView(persona);
        }
    }
}