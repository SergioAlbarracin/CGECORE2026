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
    public class AprobacionSAFController : BaseController
    {
        ApiIntranetEA api = new ApiIntranetEA();
        public AprobacionSAFController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context,signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult AprobacionSAFDataTable(int EstadoId)
        {
            var comprobantes = Context.ComprobantesServiciosBasicos.Where(x=>x.Medidor.Unidad.SAF.Id==_common.TraePersona().Unidad.SAF.Id && x.Anulacion==null && x.Token!=null && Context.DocumentosFirmas.FirstOrDefault(z=>z.Documento.Token==x.Token && z.Firmada==null)==null && (EstadoId==0 || (EstadoId==1 && x.RecepcionSAF==null) || (EstadoId==2 && x.FechaRecepcionSAF!=null) || (EstadoId==3 && x.RechazoSAF!=null))).Select(x=> new ComprobantesServiciosBasicosDTO { Id=x.Id,Estado=(x.EstadoId()==1?(Context.DocumentosFirmas.FirstOrDefault(z=>z.Documento.Token==x.Token && z.Firmada==null)!=null)?"Esperando Firma":"Firmada":x.Estado()),EstadoId=x.EstadoId(),Fecha=x.FechaComprobante.ToString("dd/MM/yyy"),FechaCompromiso=x.FechaCompromiso==null?"":Convert.ToDateTime(x.FechaCompromiso).ToString("dd/MM/yyyy"),FechaDevengado= x.FechaOrdenPago == null ? "" : Convert.ToDateTime(x.FechaOrdenPago).ToString("dd/MM/yyyy"),FechaPago= x.FechaPagado == null ? "" : Convert.ToDateTime(x.FechaPagado).ToString("dd/MM/yyyy"),FechaSAF= x.FechaRecepcionSAF != null ? Convert.ToDateTime(x.FechaRecepcionSAF).ToString("dd/MM/yyyy") : x.RechazoSAF != null ? Convert.ToDateTime(x.RechazoSAF).ToString("dd/MM/yyyy"):"",FechaVencimiento= x.FechaVencimiento == null ? "" : Convert.ToDateTime(x.FechaVencimiento).ToString("dd/MM/yyyy"),Importe=x.ImporteFactura,Medidor=x.Medidor.Nombre,NumeroFactura=x.NumeroFactura,Observaciones=x.Observaciones,Periodo=x.Periodo });
            return DataTable(comprobantes);
        }
        [ValidarPermisos]
        public ActionResult _Aprobar(int Id)
        {
            ViewBag.TiposComprobantes = Context.TiposComprobantesESIDIF.Select(g => new SelectListItem() { Text = g.Nombre , Value = g.Id.ToString() });
            var comprobante = Context.ComprobantesServiciosBasicos.Find(Id);
            return PartialView(comprobante);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Aprobar(ComprobantesServiciosBasicos comprobante)
        {
            var d = Context.ComprobantesServiciosBasicos.Find(comprobante.Id);
            d.RecepcionSAF = _common.TraePersona();
            d.FechaRecepcionSAF = DateTime.Now;
            d.EjercicioComprobanteESIDIF = comprobante.EjercicioComprobanteESIDIF;
            d.NumeroComprobanteESIDIF = comprobante.NumeroComprobanteESIDIF;
            d.TipoComprobanteESIDIF = Context.TiposComprobantesESIDIF.Find(comprobante.TipoComprobanteESIDIF.Id);
            Context.ComprobantesServiciosBasicos.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se Recepciono correctamente el Comprobante");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public ActionResult _Rechazar(int Id)
        {
            var comprobante = Context.ComprobantesServiciosBasicos.Find(Id);
            return PartialView(comprobante);
        }
        [ValidarPermisos]
        public ActionResult _Consultar(int Id)
        {
            var comprobante = Context.ComprobantesServiciosBasicos.Find(Id);
            return PartialView(comprobante);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Rechazar(ComprobantesServiciosBasicos comprobante)
        {
            var d = Context.ComprobantesServiciosBasicos.Find(comprobante.Id);
            d.RechazadoPor = _common.TraePersona();
            d.RechazoSAF = DateTime.Now;
            d.ObservacionesRechazo = comprobante.ObservacionesRechazo;
            Context.ComprobantesServiciosBasicos.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se Rechazo correctamente el Comprobante");
            return RedirectToAction("Index");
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
    }
}