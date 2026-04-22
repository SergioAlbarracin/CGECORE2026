using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.IO;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class DatosSegurosController : BaseController
    {
        PersonasService servicio = new PersonasService();
        public DatosSegurosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            Personas persona = _common.TraePersona();
            AddPageAlerts(PageAlertType.Error, "RELACIONADO CON LA CONTRATACIÓN DEL SEGURO DE VIDA COLECTIVO Y AMPARO FAMILIAR (SEGUROS OPTATIVOS), SE INFORMA/COMUNICA, QUE LOS MISMOS DEBEN TRAMITARSE DIRECTAMENTE CON LA EMPRESA ADJUDICATARIA “SANCOR SEGUROS S.A.” (LICITACIÓN PÚBLICA Nro 43/2021), A TRAVÉS DE LOS SIGUIENTES CANALES DE CONTACTO: WWW.SANCORSEGUROS.COM.AR, EJERCITOARGENTINO@SANCORSEGUROS.COM - TELEFONOS  08004442850 - 03493428500");
            ViewBag.Habilitado =false;
            //if (persona.Celular == null || persona.Telefono == null || persona.Email == null )
            //{
            //    AddPageAlerts(PageAlertType.Error, "Debe Completar Tanto Sus Datos Personales en la primer del Menu de Esta Plataforma antes de solicitar un Seguro!!!");
            //    ViewBag.Habilitado = false;
            //}
            //var pendientes = Context.PersonasSeguros.Where(x => x.Alta != null && x.Confirmado == null && x.Anulado==null && x.Rechazado==null && x.Baja== null && x.Persona.Id == persona.Id).Count();
            //if (pendientes>0)
            //{
            //    AddPageAlerts(PageAlertType.Warning, "Existen Solicitudes Sin Aprobar - Hasta No Estar Confirmadas No Puede Realizar Nuevas Solicitudes!!!");
            //    ViewBag.Habilitado = false;
            //}
            //var vigentes = Context.PersonasSeguros.Where(x => x.Confirmado != null && x.Persona.Id == persona.Id && x.Anulado == null && x.ProcesadaBaja == null).Count();
            //if (vigentes > 0)
            //{
            //    AddPageAlerts(PageAlertType.Warning, "Existen Seguros Vigentes Hasta No Anularlas No Puede Realizar Nuevas Solicitudes!!!");
            //    ViewBag.Habilitado = false;
            //}
            return View(persona);
        }
        [ValidarPermisos]
        public IActionResult SegurosDataTable()
        {
            Personas persona = _common.TraePersona();
            var solicitudes = Context.PersonasSeguros.Where(x => x.Persona.Id == persona.Id).OrderByDescending(x => x.Alta).Select(x => new PersonasSegurosDTO { Id = x.Id, Alta = x.Alta, Baja = x.Baja, Observaciones = x.Observaciones + x.ObservacionesModifica != null ? " (" + x.ObservacionesModifica + ")" : "", TipoSeguro = x.TipoSeguro.Nombre + (x.TipoSeguroModifica.Nombre != null ? " (" + x.TipoSeguroModifica.Nombre + ")" : ""), ValorCuota = x.CuotaInicial.ToString("c2") + (x.CuotaInicialModifica > 0 ? " (" + x.CuotaInicialModifica.ToString("c2") + ")" : ""), Prima = x.PrimaInicial.ToString("c2") + (x.PrimaInicialModifica > 0 ? " (" + x.PrimaInicialModifica.ToString("c2") + ")" : ""), Estado = x.Anulado != null ? "Anulado" : (x.Rechazado!=null)?"Rechazado "+x.ObservacionesRechazoAlta:(x.Baja != null && x.ProcesadaBaja == null) ? "Solicitud Baja Persona" : (x.Baja != null && x.ProcesadaBaja != null) ? "Baja Confirmada" : (x.Modifica != null && x.ProcesadaModificaPersona == null) ? "Modificacion Pendiente" : x.Confirmado == null ? "Esperando Confirmacion" : "Confirmado", EstadoId = x.Anulado != null ? 1 : (x.Baja != null && x.ProcesadaBaja == null) ? 2 :(x.Rechazado!=null)?7: (x.Baja != null && x.ProcesadaBaja != null) ? 3 : (x.Modifica != null && x.ProcesadaModificaPersona == null) ? 5 : x.Confirmado == null ? 4 : 6 });
            return DataTable(solicitudes);
        }
        [ValidarPermisos]
        public IActionResult _Create()
        {
            ViewBag.Tipos = Context.TiposSegurosRenglones.Where(x=>x.Cabecera.Desde<=DateTime.Today && x.Cabecera.Hasta>=DateTime.Today).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(new PersonasSeguros());
        }

        [HttpPost]
        [ValidarPermisos]
        public IActionResult _Create(PersonasSeguros seguro, IFormFile AltaBeneficiario)
        {
            Personas persona = _common.TraePersona();
            seguro.Persona = persona;
            seguro.Alta = DateTime.Now;
            seguro.TipoSeguro = Context.TiposSegurosRenglones.Find(seguro.TipoSeguro.Id);
            if (seguro.TipoSeguro==null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar Un Tipo de Seguro!!!");
                return RedirectToAction(nameof(Index));
            }
            seguro.Token= common.Encrypt(seguro.Persona.Id + DateTime.Now.ToString("yyyyMMddHHmmssffff"), "CertificadoCobertura");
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
            var valor = Context.TiposSegurosRenglones.FirstOrDefault(x => x.Cabecera.Id == escala.Id && x.Id==seguro.TipoSeguro.Id);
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
            if (seguro.Conyuge==true)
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
        public IActionResult _CalculaCuota(int TipoSeguroId,bool Conyuge,bool AmparoFamiliar)
        {
            PersonasSeguros seguro = new PersonasSeguros();
            var escala = Context.TiposSegurosCabecera.OrderByDescending(x => x.Hasta).FirstOrDefault();
            if (TipoSeguroId>0)
            {
                var valor = Context.TiposSegurosRenglones.Find(TipoSeguroId);
                var escalahaberes = Context.EscalasCabecera.OrderByDescending(x => x.Hasta).FirstOrDefault();
                var escalarenglon = Context.EscalasRenglones.FirstOrDefault(x => x.Cabecera.Id == escalahaberes.Id && x.Categoria.Id == valor.Categoria.Id);
                seguro.CuotaInicial = Convert.ToDecimal((((valor.CantidadMeses * Convert.ToDouble(escalarenglon.Haber)) / 1000) * valor.Coeficiente) * (Conyuge == true ? 2 : 1)) + (AmparoFamiliar == true ? escala.AmparoFamiliar : 0);
            }
            else
            {
                if (AmparoFamiliar==true)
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
        public IActionResult _Update(PersonasSeguros solicitud, IFormFile AltaBeneficiario)
        {
            var solicitudmodifica = Context.PersonasSeguros.Find(solicitud.Id);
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
        public IActionResult _FormularioAlta(int Id)
        {
            return File("/Plantillas/AltaBeneficiario.pdf", "application/pdf", "AltaBeneficiario.pdf");
        }
        [ValidarPermisos]
        public IActionResult _FormularioModificacion(int Id)
        {
            return File("/Plantillas/ModificacionBeneficiario.pdf", "application/pdf", "ModificacionBeneficiario.pdf");
        }
        [ValidarPermisos]
        public IActionResult _FormularioBaja(int Id)
        {
            return File("/Plantillas/BajaBeneficiario.pdf", "application/pdf", "BajaBeneficiario.pdf");
        }
        [ValidarPermisos]
        public IActionResult _Baja(int Id)
        {
            var solicitud = Context.PersonasSeguros.Find(Id);
            return PartialView(solicitud);
        }
        [ValidarPermisos]
        public IActionResult _Modifica(int Id)
        {
            var solicitud = Context.PersonasSeguros.Find(Id);
            ViewBag.Tipos = Context.TiposSegurosRenglones.Where(x => x.Cabecera.Desde <= DateTime.Today && x.Cabecera.Hasta >= DateTime.Today).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(solicitud);
        }
        [HttpPost]
        [ValidarPermisos]
        public IActionResult _Modifica(PersonasSeguros solicitud, IFormFile ModificaBeneficiario)
        {
            var solicitudmodifica = Context.PersonasSeguros.Find(solicitud.Id);
            solicitudmodifica.TipoSeguroModifica = Context.TiposSegurosRenglones.Find(solicitud.TipoSeguroModifica.Id);
            solicitudmodifica.ObservacionesModifica = solicitud.ObservacionesModifica;
            solicitudmodifica.ConyugeModifica = solicitud.ConyugeModifica;
            solicitudmodifica.AmparoFamiliarModifica = solicitud.AmparoFamiliarModifica;
            solicitudmodifica.Modifica = DateTime.Now;
            if (ModificaBeneficiario != null)
            {
                if (!(ModificaBeneficiario.FileName.ToUpper().Contains(".PDF")))
                {
                    AddPageAlerts(PageAlertType.Error, "El Formulario debe ser un Archivo PDF!!!");
                    return RedirectToAction(nameof(Index));
                }
                var memoryStream = new MemoryStream();
                ModificaBeneficiario.CopyTo(memoryStream);
                solicitudmodifica.ModificaBeneficiario = memoryStream.ToArray();
            }
            var escala = Context.TiposSegurosCabecera.OrderByDescending(x => x.Hasta).FirstOrDefault();
            var valor = Context.TiposSegurosRenglones.FirstOrDefault(x => x.Cabecera.Id == escala.Id && x.Id == solicitudmodifica.TipoSeguroModifica.Id);
            var escalahaberes = Context.EscalasCabecera.OrderByDescending(x => x.Hasta).FirstOrDefault();
            var escalarenglon = Context.EscalasRenglones.FirstOrDefault(x => x.Cabecera.Id == escalahaberes.Id && x.Categoria.Id == valor.Categoria.Id);
            solicitudmodifica.PrimaInicialModifica = Convert.ToDecimal(valor.CantidadMeses * Convert.ToDouble(escalarenglon.Haber));
            solicitudmodifica.CuotaInicialModifica = Convert.ToDecimal((((valor.CantidadMeses * Convert.ToDouble(escalarenglon.Haber)) / 1000) * valor.Coeficiente) * (solicitudmodifica.ConyugeModifica == true ? 2 : 1)) + (solicitudmodifica.AmparoFamiliarModifica == true ? escala.AmparoFamiliar : 0);
            Context.PersonasSeguros.Update(solicitudmodifica);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud de Modifica de Seguro Subida Correctamente!!!");
            string html = "";
            html = "<br/>Estimado Sancor seguros: " + solicitudmodifica.Persona.Unidad.ULH.Nombre + "<br/><br/>";
            html += "Nos Agrada Comunicarle que se ha realizado una solicitud de Modificacion Seguros con las siguientes Caracteristicas:<br/><br/>";
            html += "<b>Persona:</b> " + solicitudmodifica.Persona.Grado + " " + solicitudmodifica.Persona.Apellido.Trim() + ", " + solicitudmodifica.Persona.Nombres.Trim() + " DNI: " + solicitudmodifica.Persona.DNI.ToString() + "<br/>";
            html += "<b>Mail:</b> " + solicitudmodifica.Persona.Email + "<br/>";
            html += "<b>Celular:</b> " + solicitudmodifica.Persona.Celular.ToString() + "<br/>";
            html += "<b>Opcion Solicitada:</b> " + solicitudmodifica.TipoSeguroModifica.Nombre.ToString() + "<br/>";
            if (solicitudmodifica.ConyugeModifica == true)
            {
                html += "<b>Incluye Conyuge</b>" + "<br/>";
            }
            if (solicitudmodifica.AmparoFamiliarModifica == true)
            {
                html += "<b>Incluye Amparo Familiar</b>" + "<br/>";
            }
            html += "<b>Valor de Cuota Inicial:</b> " + solicitudmodifica.CuotaInicialModifica.ToString("c2") + "<br/>";
            html += "<b>Observaciones:</b> " + solicitudmodifica.ObservacionesModifica + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail("ejercitoargentino@sancorseguros.com", "Solicitud de Seguros - Causante: " + solicitudmodifica.Persona.Apellido.Trim() + ", " + solicitudmodifica.Persona.Nombres.Trim() + " - Tipo: " + solicitudmodifica.TipoSeguroModifica.Nombre, html, "");
            html = "<br/>Estimado: " + solicitudmodifica.Persona.Grado + " " + solicitudmodifica.Persona.Apellido.Trim() + ", " + solicitudmodifica.Persona.Nombres.Trim() + "<br/><br/>";
            html += "Nos Agrada Comunicarle que ha enviado la solicitud de seguros segun detalle:<br/><br/>";
            html += "<b>Persona:</b> " + solicitudmodifica.Persona.Grado + " " + solicitudmodifica.Persona.Apellido.Trim() + ", " + solicitudmodifica.Persona.Nombres.Trim() + " DNI: " + solicitudmodifica.Persona.DNI.ToString() + "<br/>";
            html += "<b>Opcion Solicitada:</b> " + solicitudmodifica.TipoSeguroModifica.Nombre.ToString() + "<br/>";
            if (solicitudmodifica.ConyugeModifica == true)
            {
                html += "<b>Incluye Conyuge</b>" + "<br/>";
            }
            if (solicitudmodifica.AmparoFamiliarModifica == true)
            {
                html += "<b>Incluye Amparo Familiar</b>" + "<br/>";
            }
            html += "<b>Valor de Cuota Inicial:</b> " + solicitudmodifica.CuotaInicialModifica.ToString("c2") + "<br/>";
            html += "<b>Observaciones:</b> " + solicitudmodifica.ObservacionesModifica + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(solicitudmodifica.Persona.Email, "Solicitud de Seguros - Causante: " + solicitudmodifica.Persona.Apellido.Trim() + ", " + solicitudmodifica.Persona.Nombres.Trim() + " - Tipo: " + solicitudmodifica.TipoSeguroModifica.Nombre, html, "");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _InstructivoSeguros(int Id)
        {
            return File("/Plantillas/InstructivoSeguros.pdf", "application/pdf", "InstructivoSeguros.pdf");
        }
        [HttpPost]
        [ValidarPermisos]
        public IActionResult _Baja(PersonasSeguros solicitud, IFormFile BajaBeneficiario)
        {
            var solicitudbaja = Context.PersonasSeguros.Find(solicitud.Id);
            solicitudbaja.ObservacionesBaja = solicitud.ObservacionesBaja;
            if (BajaBeneficiario != null)
            {
                if (!(BajaBeneficiario.FileName.ToUpper().Contains(".PDF")))
                {
                    AddPageAlerts(PageAlertType.Error, "El Formulario debe ser un Archivo PDF!!!");
                    return RedirectToAction(nameof(Index));
                }
                var memoryStream = new MemoryStream();
                BajaBeneficiario.CopyTo(memoryStream);
                solicitudbaja.BajaBeneficiario = memoryStream.ToArray();
            }
            solicitudbaja.Baja = DateTime.Now;
            Context.PersonasSeguros.Update(solicitudbaja);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud de Baja de Seguro Registrada Correctamente!!!");
            string html = "";
            html = "<br/>Estimado Sancor seguros: "  + "<br/><br/>";
            html += "Nos Agrada Comunicarle que se ha realizado una solicitud de Baja Seguros con las siguientes Caracteristicas:<br/><br/>";
            html += "<b>Persona:</b> " + solicitudbaja.Persona.Grado + " " + solicitudbaja.Persona.Apellido.Trim() + ", " + solicitudbaja.Persona.Nombres.Trim() + " DNI: " + solicitudbaja.Persona.DNI.ToString() + "<br/>";
            html += "<b>Opcion Solicitada:</b> Baja " + "<br/>";
            html += "<b>Mail:</b> " + solicitudbaja.Persona.Email + "<br/>";
            html += "<b>Celular:</b> " + solicitudbaja.Persona.Celular.ToString() + "<br/>";
            html += "<b>Observaciones:</b> " + solicitudbaja.ObservacionesBaja + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail("ejercitoargentino@sancorseguros.com", "Solicitud de Baja Seguros - Causante: " + solicitudbaja.Persona.Apellido.Trim() + ", " + solicitudbaja.Persona.Nombres.Trim() + " - Tipo: " + solicitudbaja.TipoSeguro.Nombre, html, "");
            html = "<br/>Estimado: " + solicitudbaja.Persona.Grado + " " + solicitudbaja.Persona.Apellido.Trim() + ", " + solicitudbaja.Persona.Nombres.Trim() + "<br/><br/>";
            html += "Nos Agrada Comunicarle que ha enviado la solicitud de baja de seguros segun detalle:<br/><br/>";
            html += "<b>Persona:</b> " + solicitudbaja.Persona.Grado + " " + solicitudbaja.Persona.Apellido.Trim() + ", " + solicitudbaja.Persona.Nombres.Trim() + " DNI: " + solicitudbaja.Persona.DNI.ToString() + "<br/>";
            html += "<b>Opcion Solicitada:</b> Baja de Seguro "+ "<br/>";
            html += "<b>Observaciones:</b> " + solicitudbaja.ObservacionesBaja + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(solicitudbaja.Persona.Email, "Solicitud de Baja de Seguros - Causante: " + solicitudbaja.Persona.Apellido.Trim() + ", " + solicitudbaja.Persona.Nombres.Trim() + " - Tipo: " + solicitudbaja.TipoSeguro.Nombre, html, "");
            return RedirectToAction("Index");
        }
    }
}