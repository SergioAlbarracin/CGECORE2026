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
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class OfPersonalCertificacionController : BaseController
    {
        ApiMicPersonas20 api = new ApiMicPersonas20();
        public OfPersonalCertificacionController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var persona = _common.TraePersona();
            var ulh = Context.LiquidacionesULH.Where(x => x.ULH.Id == persona.Unidad.ULH.Id && x.DependenciaULH.Id==persona.Dependencia.Id);
            int ultima = 0;
            if (ulh.Count() > 0)
            {
                ultima = ulh.Max(x => x.Liquidacion.Periodo);
            }
            var agregar = Context.LiquidacionesMensuales.Where(x => x.Periodo > ultima && x.FechaEmisionRecibo != null && x.Tipo.GestionCCD == false);
            if (agregar.Count() > 0)
            {
                foreach (var liquidacion in agregar)
                {
                    LiquidacionesULH liqulh = new LiquidacionesULH();
                    liqulh.Liquidacion = liquidacion;
                    liqulh.ULH = persona.Unidad.ULH;
                    liqulh.DependenciaULH = persona.Dependencia;
                    Context.LiquidacionesULH.Add(liqulh);
                }
                Context.SaveChanges();
            }
            ViewBag.Liquidaciones = Context.LiquidacionesULH.Where(x => x.ULH.Id == persona.Unidad.ULH.Id && x.DependenciaULH.Id==persona.Dependencia.Id).OrderByDescending(x => x.Liquidacion.Periodo).Select(g => new SelectListItem() { Text = g.Liquidacion.Nombre, Value = g.Id.ToString() });
            return View();
        }
        [ValidarPermisos]
        public IActionResult OfPersonalCertificacionDataTable(int LiquidacionId, int EstadoId)
        {
            var persona = _common.TraePersona();
            var liquidacionulh = Context.LiquidacionesULH.Find(LiquidacionId);

            if (persona.Unidad?.ULH?.Id == null || liquidacionulh.Liquidacion?.Id == null) throw new Exception();

            var query = from x in Context
                .LiquidacionesPersonas
                        let estadoId = x.UltimaConsulta != null && x.Certificado == null ? 2 : x.UltimaConsulta == null ?  1 : x.Certificado != null ? 3 : 0 
                        let estado = x.Estado()
                        let token = liquidacionulh.TokenOfPers
                        where
                             x.Liquidacion.Id == liquidacionulh.Liquidacion.Id &&
                             x.Persona.Unidad.ULH.Id == persona.Unidad.ULH.Id &&
                             x.Persona.Dependencia.Id == persona.Dependencia.Id
                              &&
                             (
                             EstadoId == 0 
                             || (EstadoId == 1 && estadoId < 3 && x.Observaciones == null)
                             || (EstadoId == 2 && estadoId < 3 && x.Observaciones != null)
                             || (EstadoId == 3 && estadoId == 3)
                             )
                        select new PersonalLiquidadoDTO
                        {
                            EstadoId = token == null ? estadoId : 4,
                            Apellido = x.Persona.Apellido,
                            Categoria = x.Persona.Categoria.Abreviatura,
                            Estado = token == null ? estado : "Generado",
                            Motivo = x.Observaciones,
                            Nombres = x.Persona.Nombres,
                            Unidad = x.Unidad.Abreviatura,
                            Id = x.Id
                        };

            return DataTable(query);
        }
        [ValidarPermisos]
        public IActionResult Reporte(int Id)
        {
            ViewBag.Id = Id;
            return PartialView();
        }

        [ValidarPermisos]
        public IActionResult DatosReporte(int Id)
        {
            var persona = _common.TraePersona();
            var reporte = new ReciboHaberes();
            string parametros = "";
            parametros += "&id=" + Id.ToString();
            parametros += "&DependenciaId=" + persona.Dependencia.Id.ToString();
            return new FileContentResult(common.Reporting("CertificacionHaberes", parametros, "PDF", Context), "application/pdf");
        }
        [ValidarPermisos]
        public ActionResult _GenerarDocumento(int Id)
        {
            ViewBag.FirmantesFrecuentes = Context.FirmantesFrecuentes.Where(x => x.Baja == null && x.Usuario.DNI == Convert.ToInt64(User.Identity.Name)).OrderBy(x => x.Firmante.Apellido).ThenBy(x => x.Firmante.Nombres).Select(g => new SelectListItem() { Text = g.Firmante.Apellido + ", " + g.Firmante.Nombres + " - " + g.Cargo, Value = g.Firmante.DNI.ToString() });
            GeneraDocumentoDTO documento = new GeneraDocumentoDTO();
            documento.Id = Id;
            var liquidacionulh = Context.LiquidacionesULH.Find(Id);
            ViewBag.NoGenera = false;
            if (liquidacionulh.TokenOfPers != null)
            {
                ViewBag.NoGenera = true;
            }
            return PartialView();

        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _GenerarDocumento(GeneraDocumentoDTO documento)
        {
            var persona = _common.TraePersona();
            var solicitante = _common.TraePersona();
            var reporte = new ReciboHaberes();
            string parametros = "";
            parametros += "&id=" + documento.Id.ToString();
            parametros += "&DependenciaId=" + persona.Dependencia.Id.ToString();
            var liquidacion = Context.LiquidacionesULH.Find(documento.Id);
            if (liquidacion.TokenOfPers!=null)
            {
                AddPageAlerts(PageAlertType.Success, "Documento Ya Generado Con Anterioridad!!!");
                return RedirectToAction("Index");
            }
            liquidacion.BinarioOfPers = common.Reporting("CertificacionHaberes", parametros, "PDF", Context);
            DocumentosSubidaDTO docu = api.GeneraDocumentoEA(_common.TraeUsuarioUAT(), liquidacion.BinarioOfPers, "Certifica Haberes " + liquidacion.Liquidacion.Nombre, 9, documento.FirmanteDNI);
            liquidacion.TokenOfPers = docu.Token;
            liquidacion.QROfPers = docu.QR;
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
        [ValidarPermisos]
        public ActionResult _CargaMotivo(Int64 Id)
        {
            var Persona = Context.LiquidacionesPersonas.Find(Id);
            return PartialView(Persona);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _CargaMotivo(LiquidacionesPersonas liquidacionpersona)
        {
            var d = Context.LiquidacionesPersonas.Find(liquidacionpersona.Id);
            d.Observaciones = liquidacionpersona.Observaciones;
            Context.LiquidacionesPersonas.Update(d);
            Context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}