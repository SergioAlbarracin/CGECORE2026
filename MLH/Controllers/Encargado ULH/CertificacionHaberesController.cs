using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using MicPersonas20.Services;
using System.Linq;
using System;
using Microsoft.AspNetCore.Http;
using System.Drawing;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class CertificacionHaberesController : BaseController
    {
        ApiMicPersonas20 api = new ApiMicPersonas20();
        public CertificacionHaberesController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var persona = _common.TraePersona();
            ViewBag.Dependencias = Context.DependenciasULH.Where(x => x.ULH.Id ==persona.Unidad.ULH.Id).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return View();
        }
        [ValidarPermisos]
        public IActionResult CertificacionesHaberesDataTable(int dependenciaId)
        {
            var persona = _common.TraePersona();
            var liquidaciones = Context.LiquidacionesULH.Where(x=>x.ULH.Id==persona.Unidad.ULH.Id && x.TokenOfPers!=null && x.DependenciaULH.Id==dependenciaId).Select(x => new Haberes { Descripcion = x.Liquidacion.Nombre+" - "+x.DependenciaULH.Nombre, EstadoCertificado = x.Estado(), EstadoCertificadoId = x.EstadoId(), Fecha = Convert.ToDateTime(x.Liquidacion.FechaEmisionRecibo), Id = Convert.ToInt32(x.Id), EstadoPago = x.Liquidacion.EstadoPago(), EstadoPagoId = x.Liquidacion.EstadoPagoId(),TokenOfPersonal=x.TokenOfPers,TokenULH=x.Token }).OrderByDescending(x => x.Fecha).ToList();
            int cantidad = liquidaciones.Count();
            var usuario = _common.TraePersona();
            for (int x=0;x<cantidad; x=x+1)
            {
                if (liquidaciones[x].EstadoCertificadoId==1)
                {
                   List<FirmasDocumentoRenglonesDTO> firmas=api.TraeCadenaFirmas(_common.TraeUsuarioUAT(),liquidaciones[x].TokenOfPersonal,0);
                    if (firmas.Count>0)
                    {
                        if (firmas[0].Firmado == null)
                        {
                            liquidaciones[x].Id=0;
                        }
                    }
                }
                if (liquidaciones[x].TokenULH != null && liquidaciones[x].EstadoCertificadoId==1)
                {
                    List<FirmasDocumentoRenglonesDTO> firmas = api.TraeCadenaFirmas(_common.TraeUsuarioUAT(), liquidaciones[x].TokenULH, 0);
                    if (firmas[0].Firmado == null)
                    {
                        liquidaciones[x].EstadoCertificadoId=0;
                        liquidaciones[x].EstadoCertificado = "Esperando Firma";
                    }
                }
            }
            return DataTable(liquidaciones.Where(x => x.Id > 0).Select(x => new CertificaHaberesDTO { Id = x.Id, Descripcion = x.Descripcion, EstadoCertificado = x.EstadoCertificado, EstadoPago = x.EstadoPago, Fecha = x.Fecha }).AsQueryable());
        }

        [ValidarPermisos]
        public ActionResult IndexRenglones(int Id)
        {
            ViewBag.LiquidacionId = Id;
            return PartialView("IndexRenglones");
        }
        [ValidarPermisos]
        public IActionResult RenglonesDataTable(int LiquidacionId,int EstadoId)
        {
            var liquidacion = Context.LiquidacionesULH.Find(LiquidacionId);
            var renglones = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Liquidacion.Id && x.Persona.Dependencia.Id==liquidacion.DependenciaULH.Id && x.Unidad.ULH.Id==liquidacion.ULH.Id && (EstadoId==3 || (x.Certificado==null && EstadoId==1) || (x.Certificado!=null && EstadoId==2)) ).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new CertificacionRenglonesDTO { Apellido = x.Persona.Apellido, DNI = x.Persona.DNI.ToString(), Grado = x.Persona.Categoria.Abreviatura, Nombres = x.Persona.Nombres,Id=x.Id,Unidad=x.Unidad.Nombre,Estado=x.Certificado==null?"Sin Certificar":"Certificado" }).AsQueryable();
            return DataTable(renglones);
        }

        [ValidarPermisos]
        public IActionResult Reporte(int Id)
        {
            ViewBag.Id = Id;
            return PartialView();
        }

        [ValidarPermisos]
        public IActionResult DatosReporte(int Id,int EstadoId)
        {
            var persona = _common.TraePersona();
            var reporte = new ReciboHaberes();
            string parametros = "";
            var certificacion = Context.LiquidacionesULH.FirstOrDefault(x => x.Id == Id);
            parametros += "&id=" + Id.ToString();
            parametros += "&EstadoId=" + EstadoId.ToString();
            parametros += "&DependenciaId=" +certificacion.DependenciaULH.Id.ToString();
            return new FileContentResult(common.Reporting("CertificacionHaberes", parametros, "PDF", Context), "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _CertificaHaberes(int Id)
        {
            var persona = _common.TraePersona();
            var liquidacion = Context.LiquidacionesULH.Find(Id);
            liquidacion.Certificado = DateTime.Now;
            liquidacion.Certificante = persona;
            Context.LiquidacionesULH.Update(liquidacion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Liquidacion Emviada a CGE Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult _RechazaCertificacion(int Id)
        {
            var persona = _common.TraePersona();
            var liquidacion = Context.LiquidacionesULH.Find(Id);
            liquidacion.BinarioOfPers=null;
            liquidacion.QROfPers = null;
            liquidacion.TokenOfPers = null;
            Context.LiquidacionesULH.Update(liquidacion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Liquidacion Rechazada Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public ActionResult _GenerarDocumento(int Id)
        {
            ViewBag.FirmantesFrecuentes = Context.FirmantesFrecuentes.Where(x => x.Baja == null && x.Usuario.DNI == Convert.ToInt64(User.Identity.Name)).OrderBy(x => x.Firmante.Apellido).ThenBy(x => x.Firmante.Nombres).Select(g => new SelectListItem() { Text = g.Firmante.Apellido + ", " + g.Firmante.Nombres + " - " + g.Cargo, Value = g.Firmante.DNI.ToString() });
            GeneraDocumentoDTO documento = new GeneraDocumentoDTO();
            documento.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _GenerarDocumento(GeneraDocumentoDTO documento)
        {
            var persona = _common.TraePersona();
            var solicitante = _common.TraePersona();
            var certificacion = Context.LiquidacionesULH.Find(documento.Id);
            var reporte = new ReciboHaberes();
            string parametros = "";
            parametros += "&id=" + documento.Id.ToString();
            parametros += "&DependenciaId=" + certificacion.DependenciaULH.Id.ToString();
            var liquidacion = Context.LiquidacionesULH.Find(documento.Id);
            liquidacion.Binario = common.Reporting("CertificacionHaberes", parametros, "PDF", Context);
            DocumentosSubidaDTO docu = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name,Context).UAT, liquidacion.Binario, "Certifica Haberes "+liquidacion.Liquidacion.Nombre, 7, documento.FirmanteDNI);
            liquidacion.Token = docu.Token;
            liquidacion.QR = docu.QR;
            Context.LiquidacionesULH.Update(liquidacion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Documento Generado Correctamente!!!");
            var firmante = Context.Personas.FirstOrDefault(x => x.DNI == documento.FirmanteDNI);
            string html = "";
            html = "<br/>Estimado : " + firmante.Categoria.Abreviatura + " " + firmante.Apellido + ", " + firmante.Nombres + "<br/><br/>";
            html += "Nos Agrada Comunicarle que ha recibido en su bandeja de Firmas Un Documento segun detalle:<br/><br/>";
            html += "<b>Descripcion:</b> " + docu.Descripcion + "<br/>";
            html += "<b>Solicitante:</b> " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(firmante.Email, "Solicitud de Firma - Causante: " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres, html, "");
            return RedirectToAction("Index");
        }
    }
}