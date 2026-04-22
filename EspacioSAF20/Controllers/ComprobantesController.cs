using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using DAL.Security;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using EspacioSAF20.Services;

namespace EspacioSAF20.Controllers
{
    public class ComprobantesController : BaseController
    {
        ApiIntranetEA api = new ApiIntranetEA();
        public ComprobantesController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context,signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult ComprobantesDataTable()
        {
            var comprobantes = Context.ComprobantesServiciosBasicos.Where(x=>x.Medidor.Unidad.Id==_common.TraePersona().Unidad.Id && x.Anulacion==null).Select(x=> new ComprobantesServiciosBasicosDTO { Id=x.Id,Estado=(x.EstadoId()==1?(Context.DocumentosFirmas.FirstOrDefault(z=>z.Documento.Token==x.Token && z.Firmada==null)!=null)?"Esperando Firma":"Firmada":x.Estado()),EstadoId=x.EstadoId(),Fecha=x.FechaComprobante.ToString("dd/MM/yyy"),FechaCompromiso=x.FechaCompromiso==null?"":Convert.ToDateTime(x.FechaCompromiso).ToString("dd/MM/yyyy"),FechaDevengado= x.FechaOrdenPago == null ? "" : Convert.ToDateTime(x.FechaOrdenPago).ToString("dd/MM/yyyy"),FechaPago= x.FechaPagado == null ? "" : Convert.ToDateTime(x.FechaPagado).ToString("dd/MM/yyyy"),FechaSAF= x.FechaRecepcionSAF != null ? Convert.ToDateTime(x.FechaRecepcionSAF).ToString("dd/MM/yyyy") : x.RechazoSAF != null ? Convert.ToDateTime(x.RechazoSAF).ToString("dd/MM/yyyy"):"",FechaVencimiento= x.FechaVencimiento == null ? "" : Convert.ToDateTime(x.FechaVencimiento).ToString("dd/MM/yyyy"),Importe=x.ImporteFactura,Medidor=x.Medidor.Nombre,NumeroFactura=x.NumeroFactura,Observaciones=x.Observaciones,Periodo=x.Periodo });
            return DataTable(comprobantes);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            ViewBag.Medidores = Context.Medidores.Where(x=>x.Unidad.Id==_common.TraePersona().Unidad.Id && x.FechaBaja==null).OrderBy(x => x.TipoServicioBasico.Nombre).ThenBy(x=>x.Nombre).Select(g => new SelectListItem() { Text = g.TipoServicioBasico.Nombre+" - "+ g.Nombre, Value = g.Id.ToString() });
            return PartialView();
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Create(ComprobantesServiciosBasicos comprobante,IFormFile binario)
        {
            comprobante.Medidor=Context.Medidores.Find(comprobante.Medidor.Id);
            comprobante.Binario = common.CargaImagenFormulario(binario);
            Context.ComprobantesServiciosBasicos.Add(comprobante);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se cargo correctamente el Comprobante");
            return RedirectToAction("Index", "Comprobantes");
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            var comprobante = Context.ComprobantesServiciosBasicos.Find(id);
            comprobante.Anulacion = DateTime.Now;
            comprobante.UsuarioAnulador = _common.TraePersona();
            Context.ComprobantesServiciosBasicos.Update(comprobante);
            Context.SaveChanges();
            return RedirectToAction("Index", "Comprobantes");
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            ViewBag.Medidores = Context.Medidores.Where(x => x.Unidad.Id == _common.TraePersona().Unidad.Id && x.FechaBaja == null).OrderBy(x => x.TipoServicioBasico.Nombre).ThenBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.TipoServicioBasico.Nombre + " - " + g.Nombre, Value = g.Id.ToString() });
            var comprobante = Context.ComprobantesServiciosBasicos.Find(id);
            return PartialView(comprobante);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Edit(ComprobantesServiciosBasicos comprobante,IFormFile binario)
        {
            var d = Context.ComprobantesServiciosBasicos.Find(comprobante.Id);
            d.Medidor = Context.Medidores.Find(comprobante.Medidor.Id);
            if (binario!=null)
            {
                d.Binario = common.CargaImagenFormulario(binario);
            }
            d.Consumo = comprobante.Consumo;
            d.FechaComprobante = comprobante.FechaComprobante;
            d.FechaRecepcion = comprobante.FechaRecepcion;
            d.Periodo = comprobante.Periodo;
            d.FechaVencimiento = comprobante.FechaVencimiento;
            d.ImporteFactura = comprobante.ImporteFactura;
            d.NumeroFactura = comprobante.NumeroFactura;
            d.Observaciones = comprobante.Observaciones;
            Context.ComprobantesServiciosBasicos.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se modifico corretamente el Comprobante");
            return RedirectToAction("Index", "Comprobantes");
        }
        [ValidarPermisos]
        public ActionResult _Ver(int id)
        {
            ViewBag.Id=id;
            return PartialView();
        }
        public IActionResult _Binario(int Id)
        {
            return new FileContentResult(Context.ComprobantesServiciosBasicos.Find(Id).Binario, "application/pdf");
        }
        [ValidarPermisos]
        public ActionResult _SolicitaFirma(int Id)
        {
            ViewBag.FirmantesFrecuentes = Context.FirmantesFrecuentes.Where(x => x.Baja == null && x.Usuario.DNI == Convert.ToInt64(User.Identity.Name)).OrderBy(x => x.Firmante.Apellido).ThenBy(x => x.Firmante.Nombres).Select(g => new SelectListItem() { Text = g.Firmante.Apellido + ", " + g.Firmante.Nombres + " - " + g.Cargo, Value = g.Firmante.DNI.ToString() });
            return PartialView();
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _SolicitaFirma(GeneraDocumentoDTO documento)
        {
            var cabecera = Context.ComprobantesServiciosBasicos.Find(documento.Id);
            string parametros = "&id=" + documento.Id.ToString();
            var firmante = Context.Personas.FirstOrDefault(x => x.DNI == documento.FirmanteDNI);
            var solicitante = Context.Personas.Find(common.TraeUsuario(User.Identity.Name, Context).Id);
            DocumentosSubidaDTO docu = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, cabecera.Binario, cabecera.Medidor.TipoServicioBasico.Nombre+" - "+cabecera.Medidor.Nombre+" - "+cabecera.Periodo, 12, documento.FirmanteDNI);
            cabecera.Token = docu.Token;
            cabecera.QR = docu.QR;
            Context.ComprobantesServiciosBasicos.Update(cabecera);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Documento Generado Correctamente!!!");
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
