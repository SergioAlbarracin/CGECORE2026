using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System;
using DAL.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.OData;
using MicPersonas20.Services;
using DAL.Services;
using System.IO;
using Microsoft.AspNetCore.Mvc.Rendering;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using QRCoder;
using System.Drawing;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Data;

namespace MicPersonas20.Controllers
{
    public class GestionS1AlquileresController : BaseController
    {
        ApiMicPersonas20 api = new ApiMicPersonas20();
        public GestionS1AlquileresController(MicPersonas20Context context, SignInManager<DAL.Data.User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult AlquileresDataTable(int estadoId)
        {
            var persona = _common.TraePersona();
            bool solounidad = false;
            if (persona.Unidad.ULH.Codigo==persona.Unidad.Codigo)
            {
                solounidad= false;
            }
            var liquidaciones = Context.ContratosAlquiler
                .Where(x => ((x.Persona.Unidad.ULH.Id==persona.Unidad.ULH.Id && solounidad==false) || (x.Persona.Unidad.Id==persona.Unidad.Id && solounidad==true) || persona.EsAdministrador==true || persona.Perfil.NivelEjercito==true) && x.Enviado!=null && x.Baja==null && x.Ejercicio==null && (estadoId==0 || (estadoId==1 && x.Enviado!=null && x.Rechazado==null && x.AutorizadoS1==null && x.Cancelado==null && x.Autorizado==null) || (estadoId==2 && x.Autorizado==null && x.AutorizadoS1!=null && x.Rechazado==null && x.Cancelado==null && x.NuevoValorMensual==0) || (estadoId==3 && (x.Rechazado!=null && x.Cancelado==null)) || (estadoId == 4 && x.Autorizado != null && x.Cancelado==null) || (estadoId == 5 && x.Cancelado != null) || (estadoId == 6 && x.NuevoValorMensual >0)))
                .Select(x => new GestionAlquileresDTO { Apellido= x.Persona.Apellido,Categoria=x.Persona.Categoria.Abreviatura,Desde=x.Desde,Direccion=x.Direccion,DNI=x.Persona.DNI.ToString(),Hasta=x.Hasta,Id=x.Id,Unidad=x.Persona.Unidad.Abreviatura,Nombres=x.Persona.Nombres,
                    EstadoId=x.NuevoValorMensual>0?6:x.Cancelado!=null?5:x.Rechazado!=null?3:((x.AutorizadoS1==null && x.Resolucion==null)?1:(x.AutorizadorS1==null && x.Resolucion!=null)?7:x.Autorizado==null?2:(x.Autorizado!=null && x.Resolucion!=null)?8: 4),
                    Estado=x.NuevoValorMensual>0?"Solicita Nuevo Valor Mensual": x.Cancelado!=null?"Cancelado": x.Rechazado!=null?("Rechazado"+x.MotivoRechazo): (x.AutorizadoS1==null && x.Resolucion==null)?"Pendiente":(x.AutorizadorS1==null && x.Resolucion!=null)?"Pendiente Con Autorizacion Previa":(x.Autorizado==null && x.Resolucion==null)?"Elevado a Pol Salarial":(x.Autorizado!=null && x.Resolucion!=null)? "Autorizado Con Autorizacion Previa":"Autorizado",
                    Locatario=x.Locatario,ConDDJJ=x.DDJJ==null?false:true }).AsQueryable();
            return DataTable(liquidaciones);
        }
        [ValidarPermisos]
        public ActionResult _Recibos(int id)
        {
            ViewBag.ContratoId = id;
            return PartialView();
        }
        public IActionResult RecibosDataTable(int Id)
        {
            var recibos = Context.RecibosAlquiler
                .Where(x => x.Contrato.Id == Id && x.Baja == null)
                .OrderBy(x => x.Periodo)
                .Select(x => new RecibosAlquilerDTO { Id = x.Id, Periodo = x.Periodo.Nombre, Importe = x.Importe,
                    Estado = x.Pagado == null ? "Ingresado" : "Pagado", EstadoId = x.Pagado == null ? 1 : 2, ImporteComprobante = x.ImporteComprobante, ImporteMaximo = x.ImporteMaximo }); ;
            ViewBag.PersonaId = Id;
            return DataTable(recibos);
        }

        [ValidarPermisos]
        public IActionResult _AutorizarContrato(int Id)
        {
            ViewBag.Niveles = Context.NivelesAlquileres.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Zonas = Context.ZonasUnidades.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            var contrato = Context.ContratosAlquiler.Find(Id);
            return PartialView(contrato);
        }
        [HttpPost]
        [ValidarPermisos]
        public IActionResult _AutorizarContrato(ContratosAlquiler contrato)
        {
            var persona = _common.TraePersona();
            var d = Context.ContratosAlquiler.Find(contrato.Id);
            d.Autorizador = null;
            d.NumeroMensajeMilitar = contrato.NumeroMensajeMilitar;
            d.MensajeMilitarDesde = contrato.MensajeMilitarDesde;
            d.MensajeMilitarHasta = contrato.MensajeMilitarHasta;
            d.Nivel=Context.NivelesAlquileres.Find(contrato.Nivel.Id);
            d.NumeroMensajeMilitar = contrato.NumeroMensajeMilitar;
            d.Zona=Context.ZonasUnidades.Find(contrato.Zona.Id);
            d.Rechazado = null;
            d.Autorizado = null;
            d.MotivoRechazo = null;
            d.Token    = null;
            Context.ContratosAlquiler.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud Autorizada Correctamente!!!");
            string html = "";
            html = "<br/>Estimado: " + d.Persona.Apellido + ", " + d.Persona.Nombres + "<br/><br/>";
            html += "Su Solicitud de Reintegro de Alquiler ha sido autorizada por la Direccion de Personal Militar Militar<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(d.Persona.Email, "Autorizacion Solicitud de Reintegro de Alquiler", html, "");
            if (d.Persona.Whatsapp != null)
            {
                var datos = Context.DatosBNA.FirstOrDefault();
                common.EnviaWhatsApp(d.Persona.Whatsapp, datos.LineaWateo, datos.TokenMateo, "Su Solicitud de Reintegro de Alquiler ha sido autorizado por la Direccion de Personal Militar", null, null, "", null);
            }
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _AutorizarValorMensual(int Id)
        {
            var contrato = Context.ContratosAlquiler.Find(Id);
            return PartialView(contrato);
        }
        [HttpPost]
        [ValidarPermisos]
        public IActionResult _AutorizarValorMensual(ContratosAlquiler contrato)
        {
            var persona = _common.TraePersona();
            var d = Context.ContratosAlquiler.Find(contrato.Id);
            d.ValorMensual = contrato.NuevoValorMensual;
            d.NuevoValorMensual = 0;
            Context.ContratosAlquiler.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud Valor Mensual Nuevo Autorizada Correctamente!!!");
            string html = "";
            html = "<br/>Estimado: " + d.Persona.Apellido + ", " + d.Persona.Nombres + "<br/><br/>";
            html += "Su Solicitud de Nuevo Valor Mensual ha sido autorizada por la Direccion de Personal Militar Militar<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(d.Persona.Email, "Autorizacion Solicitud de Nuevo Valor Mensual de Reintegro de Alquiler", html, "");
            if (d.Persona.Whatsapp != null)
            {
                var datos = Context.DatosBNA.FirstOrDefault();
                common.EnviaWhatsApp(d.Persona.Whatsapp, datos.LineaWateo, datos.TokenMateo, "Su Solicitud de Nuevo Valor Mensual de Reintegro de Alquiler ha sido autorizado por la Direccion de Personal Militar", null, null, "", null);
            }
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _RechazaContrato(int Id)
        {
            var persona = _common.TraePersona();
            var contrato = Context.ContratosAlquiler.Find(Id);
            contrato.MensajeMilitar = null;
            contrato.Resolucion = null;
            contrato.NumeroMensajeMilitar = null;
            contrato.MensajeMilitarDesde = null;
            contrato.MensajeMilitarHasta = null;
            contrato.Nivel = null;
            contrato.NumeroMensajeMilitar = null;
            return PartialView(contrato);
        }
        [HttpPost]
        [ValidarPermisos]
        public IActionResult _RechazaContrato(ContratosAlquiler contrato)
        {
            var persona = _common.TraePersona();
            var d = Context.ContratosAlquiler.Find(contrato.Id);
            d.Rechazado = DateTime.Now;
            d.Autorizador = persona;
            d.MotivoRechazo = contrato.MotivoRechazo;
            Context.ContratosAlquiler.Update(d);
            Context.SaveChanges();
            string html = "";
            html = "<br/>Estimado: " + d.Persona.Apellido + ", " + d.Persona.Nombres + "<br/><br/>";
            html += "Su Solicitud de Reintegro de alquiler ha sido rechazada por la Direccion de Personal Militar por el siguiente motivo: " + d.MotivoRechazo + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(d.Persona.Email, "Rechazo Solicitud de Reintegro de Alquiler", html, "");
            if (d.Persona.Whatsapp != null)
            {
                var datos = Context.DatosBNA.FirstOrDefault();
                common.EnviaWhatsApp(d.Persona.Whatsapp, datos.LineaWateo, datos.TokenMateo, "Su Solicitud de Reintegro de Alquiler ha sido rechazada por la Direccion de Personal Militar por el siguiente motivo: " + d.MotivoRechazo, null, null, "", null);
            }
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _CancelaContrato(int Id)
        {
            var persona = _common.TraePersona();
            var contrato = Context.ContratosAlquiler.Find(Id);
            contrato.MensajeMilitar = null;
            contrato.Resolucion = null;
            contrato.NumeroMensajeMilitar = null;
            contrato.MensajeMilitarDesde = null;
            contrato.MensajeMilitarHasta = null;
            contrato.Nivel = null;
            contrato.NumeroMensajeMilitar = null;
            if (contrato.Cancelado!=null)
            {
                ViewBag.Boton= "Reactivar Solicitud";
            }
            else
            {
                ViewBag.Boton = "Cancelar Solicitud";
            }
            return PartialView(contrato);
        }
        [HttpPost]
        [ValidarPermisos]
        public IActionResult _CancelaContrato(ContratosAlquiler contrato)
        {
            var persona = _common.TraePersona();
            var d = Context.ContratosAlquiler.Find(contrato.Id);
            string html = "";
            if (d.Cancelado==null)
            {
                d.Cancelado = DateTime.Now;
                d.Autorizador = persona;
                d.MotivoCancelado = contrato.MotivoCancelado;
                html = "<br/>Estimado: " + d.Persona.Apellido + ", " + d.Persona.Nombres + "<br/><br/>";
                html += "Su Solicitud de Reintegro de alquiler ha sido cancelado por la Direccion de Personal Militar por el siguiente motivo: " + d.MotivoCancelado + "<br/><br/>";
                html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            }
            else
            {
                d.Cancelado = null;
                d.Autorizador = null;
                d.MotivoCancelado = null;
                html = "<br/>Estimado: " + d.Persona.Apellido + ", " + d.Persona.Nombres + "<br/><br/>";
                html += "Su Solicitud de Reintegro de alquiler ha sido Reactivada por la Direccion de Personal Militar por el siguiente motivo: " + d.MotivoCancelado + "<br/><br/>";
                html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            }
            Context.ContratosAlquiler.Update(d);
            Context.SaveChanges();
            common.EnviarMail(d.Persona.Email, "Cancelacion Solicitud de Reintegro de Alquiler", html, "");
            if (d.Persona.Whatsapp != null)
            {
                var datos = Context.DatosBNA.FirstOrDefault();
                common.EnviaWhatsApp(d.Persona.Whatsapp, datos.LineaWateo, datos.TokenMateo, "Su Solicitud de Reintegro de Alquiler ha sido cancelada por la Direccion de Personal Militar por el siguiente motivo: " + d.MotivoRechazo, null, null, "", null);
            }
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _SubeDDJJ(int Id)
        {
            var persona = _common.TraePersona();
            var contrato = Context.ContratosAlquiler.Find(Id);
            return PartialView(contrato);
        }
        [ValidarPermisos]
        public IActionResult _ApruebaAutorizado(int Id)
        {
            var personaaut = _common.TraePersona();
            var contrato = Context.ContratosAlquiler.Find(Id);
            contrato.AutorizadorS1=personaaut;
            contrato.Autorizador=personaaut;
            contrato.Autorizado = DateTime.Now;
            contrato.AutorizadoS1 = DateTime.Now;
            var persona = Context.Personas.Find(contrato.Persona.Id);
            var esposa = Context.Familiares.FirstOrDefault(x => x.Persona.Id == persona.Id && x.Parentesco.Esposa == true && x.FechaBaja == null);
            if (persona.CantidadPersonasCCD <= 1)
            {
                contrato.Nivel = Context.NivelesAlquileres.Find(1);
            }
            else if (persona.CantidadPersonasCCD == 2)
            {
                contrato.Nivel = Context.NivelesAlquileres.Find(2);
            }
            else if (persona.CantidadPersonasCCD == 3 || (persona.CantidadPersonasCCD == 4 && esposa != null))
            {
                contrato.Nivel = Context.NivelesAlquileres.Find(3);
            }
            else
            {
                contrato.Nivel = Context.NivelesAlquileres.Find(4);
            }
            Context.ContratosAlquiler.Update(contrato);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Confirmado Autorizado DPM-Div Pol Sal Con Exito!!!");
            return RedirectToAction("Index");
        }
        [HttpPost]
        [ValidarPermisos]
        public IActionResult _SubeDDJJ(ContratosAlquiler contrato, IFormFile pdf)
        {
            var persona = _common.TraePersona();
            var d = Context.ContratosAlquiler.Find(contrato.Id);
            d.DDJJ = common.CargaDocumento(pdf);
            Context.ContratosAlquiler.Update(d);
            Context.SaveChanges();
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _VerRecibo(int Id)
        {
            ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeRecibo(int Id)
        {
            return new FileContentResult(Context.RecibosAlquiler.Find(Id).Recibo, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _VerContrato(int Id)
        {
            ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeContrato(int Id)
        {
            return new FileContentResult(Context.ContratosAlquiler.Find(Id).Contrato, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _VerNegativa(int Id)
        {
            ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeNegativa(int Id)
        {
            return new FileContentResult(Context.ContratosAlquiler.Find(Id).NegacionVivienda, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _VerAutorizacion(int Id)
        {
            ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeAutorizacion(int Id)
        {
            return new FileContentResult(Context.ContratosAlquiler.Find(Id).Resolucion, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _VerDDJJ(int Id)
        {
            ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeDDJJ(int Id)
        {
            return new FileContentResult(Context.ContratosAlquiler.Find(Id).DDJJ, "application/pdf");
        }

        [ValidarPermisos]
        public IActionResult _VerSolicitud(int Id)
        {
            ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeSolicitud(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            return new FileContentResult(common.Reporting("SolicitudReintegroAlquiler", parametros, "PDF", Context), "application/pdf");
        }
        public IActionResult _SolicitaFirma(int Id)
        {
            var persona = _common.TraePersona();
            ViewBag.FirmantesFrecuentes = Context.FirmantesFrecuentes.Where(x => x.Baja == null && x.Usuario.DNI == Convert.ToInt64(User.Identity.Name)).OrderBy(x => x.Firmante.Apellido).ThenBy(x => x.Firmante.Nombres).Select(g => new SelectListItem() { Text = g.Firmante.Apellido + ", " + g.Firmante.Nombres + " - " + g.Cargo, Value = g.Firmante.DNI.ToString() });
            var documento = new GeneraDocumentoDTO();
            documento.Id = Id;
            return PartialView(documento);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _SolicitaFirma(int Id, int FirmanteDNI)
        {
            var contrato = Context.ContratosAlquiler.Find(Id);
            string parametros = "&id=" + Id.ToString();
            var documentonuevo = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, null, "Autorizxacion de Reintegro de Gastos de Locacion de Vivienda correspondiente a:  " + contrato.Persona.Apellido+", "+contrato.Persona.Nombres + " - Alquiler: " + contrato.Direccion, 25, FirmanteDNI);
            contrato.Token = documentonuevo.Token;
            var stream = new MemoryStream();
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(contrato.Token, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);
            qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
            contrato.QRFirmaAutorizado = stream.ToArray();
            Context.ContratosAlquiler.Update(contrato);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Firma Solicitada Con Exito!!!");
            return RedirectToAction("index");
        }

        [ValidarPermisos]
        public ActionResult _ConfirmaAutorizacion(int Id)
        {
            var contrato = Context.ContratosAlquiler.Find(Id);
            int firmas = Context.DocumentosFirmas.Count(x => x.Documento.Token == contrato.Token && x.Baja == null && x.Firmada != null);
            if (firmas < 2)
            {
                AddPageAlerts(PageAlertType.Error, "Para Confirmar Autorizacion Definitiva la Misma debe Contar con las 2 Firmas Correspondientes!!!");
                return RedirectToAction("index");
            }
            contrato.AutorizadorS1 = _common.TraePersona();
            contrato.AutorizadoS1 = DateTime.Now;
            Context.ContratosAlquiler.Update(contrato);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud de Reintegro de Alquiler Autorizada Con Exito!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult _VerActa(int Id)
        {
            ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeActa(int Id)
        {
            return new FileContentResult(Context.ContratosAlquiler.Find(Id).ActaCareceVivienda, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _VerComprobante(int Id)
        {
            ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeComprobante(int Id)
        {
            return new FileContentResult(Context.ContratosAlquiler.Find(Id).ComprobantePrimerPago, "application/pdf");
        }
    }
}