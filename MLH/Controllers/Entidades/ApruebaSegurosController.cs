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
    public class ApruebaSegurosController : BaseController
    {
        CreditosService servicio = new CreditosService();
        public ApruebaSegurosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var lista = new List<SelectListItem>();
            lista.Add(new SelectListItem { Text = "Solo Altas Solicitadas", Value = "2" });
            lista.Add(new SelectListItem { Text = "Solo Altas Confirmadas", Value = "3" });
            lista.Add(new SelectListItem { Text = "Solo Altas Rechazadas", Value = "8" });
            lista.Add(new SelectListItem { Text = "Solo Modificaciones Solicitadas", Value = "4" });
            lista.Add(new SelectListItem { Text = "Solo Modificaciones Confirmadas", Value = "5" });
            lista.Add(new SelectListItem { Text = "Solo Modificaciones Rechazadas", Value = "9" });
            lista.Add(new SelectListItem { Text = "Solo Bajas Solicitadas", Value = "6" });
            lista.Add(new SelectListItem { Text = "Solo Bajas Confirmadas", Value = "7" });
            lista.Add(new SelectListItem { Text = "Solo Bajas Rechazadas", Value = "10" });
            lista.Add(new SelectListItem { Text = "Todos", Value = "1" });
            ViewBag.Estados = lista;
            return View();
        }
        [ValidarPermisos]
        public IActionResult ApruebaSegurosDataTable(int EstadoId)
        {
            Personas persona = _common.TraePersona();
            var solicitudes = Context.PersonasSeguros.Where(x => (EstadoId == 1 ||
                                                                 (EstadoId == 2 && x.Confirmado == null && x.Rechazado == null) ||
                                                                 (EstadoId == 3 && x.Confirmado != null && x.Baja == null && x.Modifica == null) ||
                                                                 (EstadoId == 4 && x.Modifica != null && x.ProcesadaModificada == null && x.RechazadoModifica == null) ||
                                                                 (EstadoId == 5 && x.ProcesadaModificada != null && x.Baja == null)) ||
                                                                 (EstadoId == 6 && x.Baja != null && x.ProcesadaBaja == null && x.RechazadoBaja == null) ||
                                                                 (EstadoId == 7 && x.Baja != null && (x.ProcesadaBaja != null)) ||
                                                                 (EstadoId == 8 && x.Confirmado == null && x.Rechazado != null) ||
                                                                 (EstadoId == 9 && x.Modifica != null && x.RechazadoModifica != null) ||
                                                                 (EstadoId == 10 && x.Baja != null && x.ProcesadaBaja == null && x.RechazadoBaja == null)).OrderByDescending(x => x.Alta)
                                                      .Select(x => new ApruebaSegurosDTO
                                                      {
                                                          Id = x.Id,
                                                          Apellido = x.Persona.Apellido,
                                                          Baja = x.Baja,
                                                          DNI = x.Persona.DNI.ToString(),
                                                          Grado = x.Persona.Categoria.Abreviatura,
                                                          Nombres = x.Persona.Nombres,
                                                          Solicitada = x.Modifica==null?x.Alta:x.Modifica,
                                                          Tipo = x.TipoSeguro.Nombre,
                                                          EstadoId = (x.Confirmado == null && x.Rechazado == null) ? 2 :
                                                                 (x.Confirmado != null && x.Baja == null && x.Modifica == null) ? 3 :
                                                                 (x.Modifica != null && x.ProcesadaModificada == null && x.RechazadoModifica == null) ? 4 :
                                                                 (x.ProcesadaModificada != null && x.Baja == null) ? 5 :
                                                                 (x.Baja != null && x.ProcesadaBaja == null && x.RechazadoBaja == null) ? 6 :
                                                                 (x.Baja != null && x.ProcesadaBaja != null) ? 7 :
                                                                 (x.Confirmado == null && x.Rechazado != null) ? 8 :
                                                                 (x.Modifica != null && x.RechazadoModifica != null) ? 9 :
                                                                 (x.Baja != null && x.ProcesadaBaja == null && x.RechazadoBaja == null) ? 10 : 0,
                                                          Estado = (x.Confirmado == null && x.Rechazado == null) ? "Alta Solicitada" :
                                                                 (x.Confirmado != null && x.Baja == null && x.Modifica == null) ? "Alta Confirmada" :
                                                                 (x.Modifica != null && x.ProcesadaModificada == null && x.Rechazado == null) ? "Modificacion Solicitada" :
                                                                 (x.ProcesadaModificada != null && x.Baja == null) ? "Modificaciones Confirmada" :
                                                                 (x.Baja != null && x.ProcesadaBaja == null && x.RechazadoBaja == null) ? "Bajas Solicitada" :
                                                                 (x.Baja != null && x.ProcesadaBaja != null) ? "Bajas Confirmada" :
                                                                 (x.Confirmado == null && x.Rechazado != null) ? "Alta Rechazada" :
                                                                 (x.Modifica != null && x.RechazadoModifica != null) ? "Modificaciones Rechazada" :
                                                                 (x.Baja != null && x.ProcesadaBaja == null && x.RechazadoBaja == null) ? "Baja Rechazada" : "Otro"
                                                      });


            return DataTable(solicitudes);
        }
        [ValidarPermisos]
        public IActionResult _ApruebaAlta(int Id)
        {
            var persona = Context.Personas.FirstOrDefault(x=>x.DNI==Convert.ToInt32(User.Identity.Name));
            var solicitud = Context.PersonasSeguros.Find(Id);
            solicitud.ConfirmadoPersona = persona;
            solicitud.Confirmado = DateTime.Now;
            Context.PersonasSeguros.Update(solicitud);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud De Seguros Confirmada!");
            string html = "";
            html = "<br/>Estimado: " + solicitud.Persona.Grado + " " + solicitud.Persona.Apellido.Trim() + ", " + solicitud.Persona.Nombres.Trim() + "<br/><br/>";
            html += "Nos Agrada Comunicarle que la Entidad de SEGUROS a Aprobado la solicitud de Alta de Seguros segun detalle:<br/><br/>";
            html += "<b>Persona:</b> " + solicitud.Persona.Grado + " " + solicitud.Persona.Apellido.Trim() + ", " + solicitud.Persona.Nombres.Trim() + " DNI: " + solicitud.Persona.DNI.ToString() + "<br/>";
            if (solicitud.TipoSeguro!=null)
            {
                html += "<b>Tipo:</b> " + solicitud.TipoSeguro.Nombre + "<br/>";
            }
            html += "<b>Observaciones:</b> " + solicitud.Observaciones + "<br/><br/>";
            html += "<b>Aprobador:</b> " + solicitud.ConfirmadoPersona.Apellido+", "+solicitud.ConfirmadoPersona.Nombres + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(solicitud.Persona.Email, "Solicitud de Alta de Seguros Confirmada Por Entidad", html, "");
            return RedirectToAction(nameof(Index));
        }
        [ValidarPermisos]
        public IActionResult _ApruebaBaja(int Id)
        {
            var persona = _common.TraePersona();
            var solicitud = Context.PersonasSeguros.Find(Id);
            solicitud.ProcesadaBajaPersona = persona;
            solicitud.ProcesadaBaja = DateTime.Now;
            Context.PersonasSeguros.Update(solicitud);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud De Baja Seguros Confirmada!");
            string html = "";
            html = "<br/>Estimado: " + solicitud.Persona.Grado + " " + solicitud.Persona.Apellido.Trim() + ", " + solicitud.Persona.Nombres.Trim() + "<br/><br/>";
            html += "Nos Agrada Comunicarle que la Entidad de SEGUROS a Aprobado la solicitud de Baja de Seguros segun detalle:<br/><br/>";
            html += "<b>Persona:</b> " + solicitud.Persona.Grado + " " + solicitud.Persona.Apellido.Trim() + ", " + solicitud.Persona.Nombres.Trim() + " DNI: " + solicitud.Persona.DNI.ToString() + "<br/>";
            if (solicitud.TipoSeguro!=null)
            {
                html += "<b>Tipo:</b> " + solicitud.TipoSeguro.Nombre + "<br/>";
            }
            html += "<b>Observaciones:</b> " + solicitud.Observaciones + "<br/><br/>";
            html += "<b>Aprobador:</b> " + solicitud.ProcesadaBajaPersona.Apellido + ", " + solicitud.ProcesadaBajaPersona.Nombres + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(solicitud.Persona.Email, "Solicitud de Baja de Seguros Confirmada Por Entidad", html, "");
            return RedirectToAction(nameof(Index));
        }

        [ValidarPermisos]
        public ActionResult _VerDatosPersona(int id)
        {
            Personas persona = Context.PersonasSeguros.Find(id).Persona;
            return PartialView(persona);
        }
        [ValidarPermisos]
        public ActionResult _DescargaAltaBeneficiario(int id)
        {
            var persona = Context.PersonasSeguros.Find(id);
            if (persona.AltaBeneficiario==null)
            {
                AddPageAlerts(PageAlertType.Error, "Sin Formulario de Alta Ingresado!!!");
                return RedirectToAction(nameof(Index));
            }
            return File(persona.AltaBeneficiario, "application/pdf", "AltaBeneficiario.pdf");
        }
        [ValidarPermisos]
        public ActionResult _DescargaAdhesion(int id)
        {
            var persona = Context.PersonasSeguros.Find(id);
            if (persona.Adhesion == null)
            {
                AddPageAlerts(PageAlertType.Error, "Sin Formulario de Adhesion Ingresado!!!");
                return RedirectToAction(nameof(Index));
            }
            return File(persona.Adhesion, "application/pdf", "AltaBeneficiario.pdf");
        }
        [ValidarPermisos]
        public ActionResult _DescargaBaja(int id)
        {
            var persona = Context.PersonasSeguros.Find(id);
            if (persona.BajaBeneficiario == null)
            {
                AddPageAlerts(PageAlertType.Error, "Sin Formulario de Baja Ingresado!!!");
                return RedirectToAction(nameof(Index));
            }
            return File(persona.BajaBeneficiario, "application/pdf", "BajaBeneficiario.pdf");
        }
        [ValidarPermisos]
        public ActionResult _DescargaModifica(int id)
        {
            var persona = Context.PersonasSeguros.Find(id);
            if (persona.ModificaBeneficiario == null)
            {
                AddPageAlerts(PageAlertType.Error, "Sin Formulario de Modificacion Ingresado!!!");
                return RedirectToAction(nameof(Index));
            }
            return File(persona.ModificaBeneficiario, "application/pdf", "ModificaBeneficiario.pdf");
        }
        [ValidarPermisos]
        public IActionResult _RechazaAlta(int Id)
        {
            var seguro = Context.PersonasSeguros.Find(Id);
            return PartialView(seguro);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _RechazaAlta(PersonasSeguros seguro)
        {
            var seguroactualiza = Context.PersonasSeguros.Find(seguro.Id);
            if (Convert.ToDateTime(seguroactualiza.Alta).Date==Convert.ToDateTime("2021-01-01").Date)
            {
                AddPageAlerts(PageAlertType.Error, "No Puede Anular Un Alta de Seguro Importada de Sistema Anterior");
                return RedirectToAction(nameof(Index));
            }
            seguroactualiza.ObservacionesRechazoAlta = seguro.ObservacionesRechazoAlta;
            seguroactualiza.Rechazado = DateTime.Now;
            seguroactualiza.RechazadoPor = _common.TraePersona();
            Context.PersonasSeguros.Update(seguroactualiza);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud De Alta de Seguros Rechazada");
            string html = "";
            html = "<br/>Estimado: " + seguroactualiza.Persona.Grado + " " + seguroactualiza.Persona.Apellido.Trim() + ", " + seguroactualiza.Persona.Nombres.Trim() + "<br/><br/>";
            html += "Se le Comunica que su solicitud NO pudo ser procesada por Sancor Seguros<br/><br/>";
            html += "<b>Persona:</b> " + seguroactualiza.Persona.Grado + " " + seguroactualiza.Persona.Apellido.Trim() + ", " + seguroactualiza.Persona.Nombres.Trim() + " DNI: " + seguroactualiza.Persona.DNI.ToString() + "<br/>";
            html += "<b>Observaciones:</b> " + seguroactualiza.ObservacionesRechazoAlta + "<br/><br/>";
            html += "<b>Aprobador:</b> " + seguroactualiza.RechazadoPor.Apellido + ", " + seguroactualiza.RechazadoPor.Nombres + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(seguroactualiza.Persona.Email, "Solicitud de Alta de Seguros No Procesada Por Entidad", html, "");
            return RedirectToAction(nameof(Index));
        }
        [ValidarPermisos]
        public IActionResult _RechazaModificacion(int Id)
        {
            var seguro = Context.PersonasSeguros.Find(Id);
            return PartialView(seguro);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _RechazaModificacion(PersonasSeguros seguro)
        {
            var seguroactualiza = Context.PersonasSeguros.Find(seguro.Id);
            seguroactualiza.ObservacionesRechazoModificacion = seguro.ObservacionesRechazoModificacion;
            seguroactualiza.RechazadoModifica = DateTime.Now;
            seguroactualiza.RechazadoPorModifica = _common.TraePersona();
            Context.PersonasSeguros.Update(seguroactualiza);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud De Modificacion de Seguros Rechazada");
            string html = "";
            html = "<br/>Estimado: " + seguroactualiza.Persona.Grado + " " + seguroactualiza.Persona.Apellido.Trim() + ", " + seguroactualiza.Persona.Nombres.Trim() + "<br/><br/>";
            html += "Se le Comunica que su solicitud NO pudo ser procesada por Sancor Seguros<br/><br/>";
            html += "<b>Persona:</b> " + seguroactualiza.Persona.Grado + " " + seguroactualiza.Persona.Apellido.Trim() + ", " + seguroactualiza.Persona.Nombres.Trim() + " DNI: " + seguroactualiza.Persona.DNI.ToString() + "<br/>";
            html += "<b>Observaciones:</b> " + seguroactualiza.ObservacionesRechazoModificacion + "<br/><br/>";
            html += "<b>Aprobador:</b> " + seguroactualiza.RechazadoPorModifica.Apellido + ", " + seguroactualiza.RechazadoPorModifica.Nombres + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(seguroactualiza.Persona.Email, "Solicitud de Modificacion de Seguros No Procesada Por Entidad", html, "");
            return RedirectToAction(nameof(Index));
        }
        [ValidarPermisos]
        public IActionResult _ApruebaModificacion(int Id)
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == Convert.ToInt32(User.Identity.Name));
            var solicitud = Context.PersonasSeguros.Find(Id);
            solicitud.ProcesadaModificaPersona = persona;
            solicitud.ProcesadaModificada = DateTime.Now;
            solicitud.TipoSeguro = solicitud.TipoSeguroModifica;
            solicitud.Conyuge = solicitud.ConyugeModifica;
            solicitud.AmparoFamiliar = solicitud.AmparoFamiliarModifica;
            Context.PersonasSeguros.Update(solicitud);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud De Modificacion de Seguros Confirmada!");
            string html = "";
            html = "<br/>Estimado: " + solicitud.Persona.Grado + " " + solicitud.Persona.Apellido.Trim() + ", " + solicitud.Persona.Nombres.Trim() + "<br/><br/>";
            html += "Nos Agrada Comunicarle que la Entidad de SEGUROS a Aprobado la solicitud de Modificacion de Seguros segun detalle:<br/><br/>";
            html += "<b>Persona:</b> " + solicitud.Persona.Grado + " " + solicitud.Persona.Apellido.Trim() + ", " + solicitud.Persona.Nombres.Trim() + " DNI: " + solicitud.Persona.DNI.ToString() + "<br/>";
            if (solicitud.TipoSeguro != null)
            {
                html += "<b>Tipo:</b> " + solicitud.TipoSeguro.Nombre + "<br/>";
            }
            html += "<b>Observaciones:</b> " + solicitud.Observaciones + "<br/><br/>";
            html += "<b>Aprobador:</b> " + solicitud.ConfirmadoPersona.Apellido + ", " + solicitud.ConfirmadoPersona.Nombres + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(solicitud.Persona.Email, "Solicitud de Modificacion de Seguros Confirmada Por Entidad", html, "");
            return RedirectToAction(nameof(Index));
        }
        [ValidarPermisos]
        public IActionResult _RechazaBaja(int Id)
        {
            var seguro = Context.PersonasSeguros.Find(Id);
            return PartialView(seguro);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _RechazaBaja(PersonasSeguros seguro)
        {
            var seguroactualiza = Context.PersonasSeguros.Find(seguro.Id);
            seguroactualiza.ObservacionesRechazoBaja = seguro.ObservacionesRechazoModificacion;
            seguroactualiza.RechazadoBaja = DateTime.Now;
            seguroactualiza.RechazadoPorBaja = _common.TraePersona();
            Context.PersonasSeguros.Update(seguroactualiza);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud De Baja de Seguros Rechazada");
            string html = "";
            html = "<br/>Estimado: " + seguroactualiza.Persona.Grado + " " + seguroactualiza.Persona.Apellido.Trim() + ", " + seguroactualiza.Persona.Nombres.Trim() + "<br/><br/>";
            html += "Se le Comunica que su solicitud NO pudo ser procesada por Sancor Seguros<br/><br/>";
            html += "<b>Persona:</b> " + seguroactualiza.Persona.Grado + " " + seguroactualiza.Persona.Apellido.Trim() + ", " + seguroactualiza.Persona.Nombres.Trim() + " DNI: " + seguroactualiza.Persona.DNI.ToString() + "<br/>";
            html += "<b>Observaciones:</b> " + seguroactualiza.ObservacionesRechazoBaja + "<br/><br/>";
            html += "<b>Aprobador:</b> " + seguroactualiza.RechazadoPorBaja.Apellido + ", " + seguroactualiza.RechazadoPorBaja.Nombres + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(seguroactualiza.Persona.Email, "Solicitud de Baja de Seguros No Procesada Por Entidad", html, "");
            return RedirectToAction(nameof(Index));
        }
    }
}