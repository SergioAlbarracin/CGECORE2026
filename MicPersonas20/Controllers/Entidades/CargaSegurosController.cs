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
using System.IO;

namespace MicPersonas20.Controllers
{
    public class CargaSegurosController : BaseController
    {
        CreditosService servicio = new CreditosService();
        public CargaSegurosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult CargaSegurosDataTable(int EstadoId)
        {
            Personas persona = _common.TraePersona();
            var solicitudes = Context.PersonasSeguros.Where(x => x.CargadoPersona!=null && x.Anulado==null ).OrderByDescending(x => x.Alta)
                                                      .Select(x => new ApruebaSegurosDTO
                                                      {
                                                          Usuario=x.CargadoPersona.Apellido+", "+x.CargadoPersona.Nombres,
                                                          Id = x.Id,
                                                          Apellido = x.Persona.Apellido,
                                                          Baja = x.Baja,
                                                          DNI = x.Persona.DNI.ToString(),
                                                          Grado = x.Persona.Categoria.Abreviatura,
                                                          Nombres = x.Persona.Nombres,
                                                          Solicitada = x.Alta,
                                                          Tipo = x.TipoSeguro.Nombre,
                                                          EstadoId = (x.Confirmado == null && x.Rechazado == null) ? 2 :
                                                                 (x.Confirmado != null && x.Baja == null && x.Modifica == null) ? 3 :
                                                                 (x.Modifica != null && x.ProcesadaModificada == null && x.Rechazado == null) ? 4 :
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
        public ActionResult _VerDatosPersona(int id)
        {
            Personas persona = Context.PersonasSeguros.Find(id).Persona;
            return PartialView(persona);
        }
        [ValidarPermisos]
        public IActionResult _Create()
        {
            ViewBag.Tipos = Context.TiposSegurosRenglones.Where(x => x.Cabecera.Desde <= DateTime.Today && x.Cabecera.Hasta >= DateTime.Today).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(new PersonasSeguros());
        }

        [HttpPost]
        [ValidarPermisos]
        public IActionResult _Create(PersonasSeguros seguro, IFormFile AltaBeneficiario,Int64 PersonaId)
        {
            Personas persona = _common.TraePersona();
            seguro.CargadoPersona = persona;
            seguro.Persona = Context.Personas.Find(PersonaId);
            seguro.Alta = DateTime.Now;
            seguro.TipoSeguro = Context.TiposSegurosRenglones.Find(seguro.TipoSeguro.Id);
            if (seguro.TipoSeguro == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar Un Tipo de Seguro!!!");
                return RedirectToAction(nameof(Index));
            }
            seguro.Token = common.Encrypt(seguro.Persona.Id + DateTime.Now.ToString("yyyyMMddHHmmssffff"), "CertificadoCobertura");
            seguro.QR = common.TraeQR(seguro.Token);
            if (AltaBeneficiario == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Subir el Formulario de Alta!!!");
                return RedirectToAction(nameof(Index));
            }
            else
            {
                if (!(AltaBeneficiario.FileName.ToUpper().Contains(".PDF")))
                {
                    AddPageAlerts(PageAlertType.Error, "El Formulario debe ser un Archivo PDF!!!");
                    return RedirectToAction(nameof(Index));
                }
                var memoryStream = new MemoryStream();
                AltaBeneficiario.CopyTo(memoryStream);
                seguro.AltaBeneficiario = memoryStream.ToArray();
            }
            var escala = Context.TiposSegurosCabecera.OrderByDescending(x => x.Hasta).FirstOrDefault();
            var valor = Context.TiposSegurosRenglones.FirstOrDefault(x => x.Cabecera.Id == escala.Id && x.Id == seguro.TipoSeguro.Id);
            var escalahaberes = Context.EscalasCabecera.OrderByDescending(x => x.Hasta).FirstOrDefault();
            var escalarenglon = Context.EscalasRenglones.FirstOrDefault(x => x.Cabecera.Id == escalahaberes.Id && x.Categoria.Id == valor.Categoria.Id);
            seguro.PrimaInicial = Convert.ToDecimal(valor.CantidadMeses * Convert.ToDouble(escalarenglon.Haber));
            seguro.CuotaInicial = Convert.ToDecimal((((valor.CantidadMeses * Convert.ToDouble(escalarenglon.Haber)) / 1000) * valor.Coeficiente) * (seguro.Conyuge == true ? 2 : 1)) + (seguro.AmparoFamiliar == true ? escala.AmparoFamiliar : 0);
            Context.PersonasSeguros.Add(seguro);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud de Seguro Correcta!!!");
            string html = "";
            html = "<br/>Estimado Sancor seguros: " + seguro.Persona.Unidad.ULH.Nombre + "<br/><br/>";
            html += "Nos Agrada Comunicarle que se ha realizado una solicitud de Seguros con las siguientes Caracteristicas:<br/><br/>";
            html += "<b>Persona:</b> " + seguro.Persona.Grado + " " + seguro.Persona.Apellido.Trim() + ", " + seguro.Persona.Nombres.Trim() + " DNI: " + seguro.Persona.DNI.ToString() + "<br/>";
            html += "<b>Mail:</b> " + seguro.Persona.Email + "<br/>";
            html += "<b>Celular:</b> " + seguro.Persona.Celular.ToString() + "<br/>";
            html += "<b>Observaciones:</b> " + seguro.Observaciones + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail("ejercitoargentino@sancorseguros.com", "Solicitud de Seguros - Causante: " + seguro.Persona.Apellido.Trim() + ", " + seguro.Persona.Nombres.Trim() + " - Tipo: " + seguro.TipoSeguro.Nombre, html, "");
            html = "<br/>Estimado: " + seguro.Persona.Grado + " " + seguro.Persona.Apellido.Trim() + ", " + seguro.Persona.Nombres.Trim() + "<br/><br/>";
            html += "Nos Agrada Comunicarle que ha enviado la solicitud de seguros segun detalle:<br/><br/>";
            html += "<b>Persona:</b> " + seguro.Persona.Grado + " " + seguro.Persona.Apellido.Trim() + ", " + seguro.Persona.Nombres.Trim() + " DNI: " + seguro.Persona.DNI.ToString() + "<br/>";
            html += "<b>Opcion Solicitada:</b> " + seguro.TipoSeguro.Nombre.ToString() + "<br/>";
            if (seguro.Conyuge == true)
            {
                html += "<b>Incluye Conyuge</b>" + "<br/>";
            }
            if (seguro.AmparoFamiliar == true)
            {
                html += "<b>Incluye Amparo Familiar</b>" + "<br/>";
            }
            html += "<b>Valor de Cuota Inicial:</b> " + seguro.CuotaInicial.ToString("c2") + "<br/>";
            html += "<b>Observaciones:</b> " + seguro.Observaciones + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(seguro.Persona.Email, "Solicitud de Seguros - Causante: " + seguro.Persona.Apellido.Trim() + ", " + seguro.Persona.Nombres.Trim() + " - Tipo: " + seguro.TipoSeguro.Nombre, html, "");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _Update(int Id)
        {
            ViewBag.Tipos = Context.TiposSegurosRenglones.Where(x => x.Cabecera.Desde <= DateTime.Today && x.Cabecera.Hasta >= DateTime.Today).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            var solicitud = Context.PersonasSeguros.Find(Id);
            return PartialView(solicitud);
        }
        [ValidarPermisos]
        public IActionResult _CalculaCuota(int TipoSeguroId, bool Conyuge, bool AmparoFamiliar)
        {
            PersonasSeguros seguro = new PersonasSeguros();
            var escala = Context.TiposSegurosCabecera.OrderByDescending(x => x.Hasta).FirstOrDefault();
            if (TipoSeguroId > 0)
            {
                var valor = Context.TiposSegurosRenglones.Find(TipoSeguroId);
                var escalahaberes = Context.EscalasCabecera.OrderByDescending(x => x.Hasta).FirstOrDefault();
                var escalarenglon = Context.EscalasRenglones.FirstOrDefault(x => x.Cabecera.Id == escalahaberes.Id && x.Categoria.Id == valor.Categoria.Id);
                seguro.CuotaInicial = Convert.ToDecimal((((valor.CantidadMeses * Convert.ToDouble(escalarenglon.Haber)) / 1000) * valor.Coeficiente) * (Conyuge == true ? 2 : 1)) + (AmparoFamiliar == true ? escala.AmparoFamiliar : 0);
            }
            else
            {
                if (AmparoFamiliar == true)
                {
                    seguro.CuotaInicial = escala.AmparoFamiliar;
                }
            }
            return PartialView(seguro);
        }
        [ValidarPermisos]
        public IActionResult _Delete(int Id)
        {
            var solicitud = Context.PersonasSeguros.Find(Id);
            solicitud.Anulado = DateTime.Now;
            Context.PersonasSeguros.Update(solicitud);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud de Seguros Anulada Correctamente!!!");
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidarPermisos]
        public IActionResult _Update(PersonasSeguros solicitud, IFormFile AltaBeneficiario,Int64 PersonaId)
        {
            var solicitudmodifica = Context.PersonasSeguros.Find(solicitud.Id);
            solicitudmodifica.CargadoPersona = _common.TraePersona();
            solicitudmodifica.Persona = Context.Personas.Find(PersonaId);
            solicitudmodifica.TipoSeguro = Context.TiposSegurosRenglones.Find(solicitud.TipoSeguro.Id);
            solicitudmodifica.Observaciones = solicitud.Observaciones;
            solicitudmodifica.Conyuge = solicitud.Conyuge;
            solicitudmodifica.AmparoFamiliar = solicitud.AmparoFamiliar;
            if (AltaBeneficiario != null)
            {
                if (!(AltaBeneficiario.FileName.ToUpper().Contains(".PDF")))
                {
                    AddPageAlerts(PageAlertType.Error, "El Formulario debe ser un Archivo PDF!!!");
                    return RedirectToAction(nameof(Index));
                }
                var memoryStream = new MemoryStream();
                AltaBeneficiario.CopyTo(memoryStream);
                solicitudmodifica.AltaBeneficiario = memoryStream.ToArray();
            }
            var escala = Context.TiposSegurosCabecera.OrderByDescending(x => x.Hasta).FirstOrDefault();
            var valor = Context.TiposSegurosRenglones.FirstOrDefault(x => x.Cabecera.Id == escala.Id && x.Id == solicitudmodifica.TipoSeguro.Id);
            var escalahaberes = Context.EscalasCabecera.OrderByDescending(x => x.Hasta).FirstOrDefault();
            var escalarenglon = Context.EscalasRenglones.FirstOrDefault(x => x.Cabecera.Id == escalahaberes.Id && x.Categoria.Id == valor.Categoria.Id);
            solicitudmodifica.PrimaInicial = Convert.ToDecimal(valor.CantidadMeses * Convert.ToDouble(escalarenglon.Haber));
            solicitudmodifica.CuotaInicial = Convert.ToDecimal((((valor.CantidadMeses * Convert.ToDouble(escalarenglon.Haber)) / 1000) * valor.Coeficiente) * (solicitudmodifica.Conyuge == true ? 2 : 1)) + (solicitudmodifica.AmparoFamiliar == true ? escala.AmparoFamiliar : 0);
            Context.PersonasSeguros.Update(solicitudmodifica);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud de Cambio de Seguro Modificada Correctamente!!!");
            string html = "";
            html = "<br/>Estimado Sancor seguros: " + solicitudmodifica.Persona.Unidad.ULH.Nombre + "<br/><br/>";
            html += "Nos Agrada Comunicarle que se ha realizado una solicitud de Seguros con las siguientes Caracteristicas:<br/><br/>";
            html += "<b>Persona:</b> " + solicitudmodifica.Persona.Grado + " " + solicitudmodifica.Persona.Apellido.Trim() + ", " + solicitudmodifica.Persona.Nombres.Trim() + " DNI: " + solicitudmodifica.Persona.DNI.ToString() + "<br/>";
            html += "<b>Mail:</b> " + solicitudmodifica.Persona.Email + "<br/>";
            html += "<b>Celular:</b> " + solicitudmodifica.Persona.Celular.ToString() + "<br/>";
            html += "<b>Opcion Solicitada:</b> " + solicitudmodifica.TipoSeguro.Nombre.ToString() + "<br/>";
            if (solicitudmodifica.Conyuge == true)
            {
                html += "<b>Incluye Conyuge</b>" + "<br/>";
            }
            if (solicitudmodifica.AmparoFamiliar == true)
            {
                html += "<b>Incluye Amparo Familiar</b>" + "<br/>";
            }
            html += "<b>Valor de Cuota Inicial:</b> " + solicitudmodifica.CuotaInicial.ToString("c2") + "<br/>";
            html += "<b>Observaciones:</b> " + solicitudmodifica.Observaciones + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail("ejercitoargentino@sancorseguros.com", "Solicitud de Seguros - Causante: " + solicitudmodifica.Persona.Apellido.Trim() + ", " + solicitudmodifica.Persona.Nombres.Trim() + " - Tipo: " + solicitudmodifica.TipoSeguro.Nombre, html, "");
            html = "<br/>Estimado: " + solicitudmodifica.Persona.Grado + " " + solicitudmodifica.Persona.Apellido.Trim() + ", " + solicitudmodifica.Persona.Nombres.Trim() + "<br/><br/>";
            html += "Nos Agrada Comunicarle que ha enviado la solicitud de seguros segun detalle:<br/><br/>";
            html += "<b>Persona:</b> " + solicitudmodifica.Persona.Grado + " " + solicitudmodifica.Persona.Apellido.Trim() + ", " + solicitudmodifica.Persona.Nombres.Trim() + " DNI: " + solicitudmodifica.Persona.DNI.ToString() + "<br/>";
            html += "<b>Opcion Solicitada:</b> " + solicitudmodifica.TipoSeguro.Nombre.ToString() + "<br/>";
            if (solicitudmodifica.Conyuge == true)
            {
                html += "<b>Incluye Conyuge</b>" + "<br/>";
            }
            if (solicitudmodifica.AmparoFamiliar == true)
            {
                html += "<b>Incluye Amparo Familiar</b>" + "<br/>";
            }
            html += "<b>Valor de Cuota Inicial:</b> " + solicitudmodifica.CuotaInicial.ToString("c2") + "<br/>";
            html += "<b>Observaciones:</b> " + solicitudmodifica.Observaciones + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(solicitudmodifica.Persona.Email, "Solicitud de Seguros - Causante: " + solicitudmodifica.Persona.Apellido.Trim() + ", " + solicitudmodifica.Persona.Nombres.Trim() + " - Tipo: " + solicitudmodifica.TipoSeguro.Nombre, html, "");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _VerMapa(int Id)
        {
            var solicitud = Context.PersonasCuentasBancarias.Find(Id);
            return PartialView(solicitud);
        }
        [ValidarPermisos]
        public IActionResult _CertificadoCobertura(int Id)
        {
            var recibo = new ReciboHaberes();
            string parametros = "";
            var certificado = Context.PersonasSeguros.Find(Id);
            parametros = "&token=" + certificado.Token;
            recibo.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("CertificadoCobertura", parametros, "PDF", Context));
            return PartialView(recibo);
        }
        [ValidarPermisos]
        public ActionResult _DescargaAltaBeneficiario(int id)
        {
            var persona = Context.PersonasSeguros.Find(id);
            if (persona.AltaBeneficiario == null)
            {
                AddPageAlerts(PageAlertType.Error, "Sin Formulario de Alta Ingresado!!!");
                return RedirectToAction(nameof(Index));
            }
            return File(persona.AltaBeneficiario, "application/pdf", "AltaBeneficiario.pdf");
        }
        [ValidarPermisos]
        [HttpPost]
        public JsonResult BuscarPersonas(string Persona)
        {
            string apellido = "";
            string nombres = "";
            int DNI = 0;
            Int32.TryParse(Persona.Trim(), out DNI);
            if (DNI == 0)
            {
                if (Persona.Contains(","))
                {
                    apellido = Persona.Split(',')[0].Trim();
                    nombres = Persona.Split(',')[1].Trim();
                }
                else
                {
                    apellido = Persona;
                    nombres = "";
                }
                var personas = Context.Personas.Where(x => x.Apellido.Contains(apellido) && x.Nombres.Contains(nombres)).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()}",
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
            else
            {
                var personas = Context.Personas.Where(x => x.DNI == DNI).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()}",
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }
    }
}