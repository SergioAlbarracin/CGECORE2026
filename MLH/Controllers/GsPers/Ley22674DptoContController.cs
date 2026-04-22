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
using System.Threading.Tasks;
using System.IO;
using System.Collections.Generic;
using OfficeOpenXml;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class Ley22674DptoContController : BaseController
    {
        ApiMicPersonas20 api = new ApiMicPersonas20();
        public Ley22674DptoContController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            ViewBag.Tipos = Context.TiposLiquidacionesVarias.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return View();
        }
        [ValidarPermisos]
        public IActionResult Ley22674DptoContDataTable(int tipoId)
        {
            var liquidaciones = Context.LiquidacionesVarias.Where(x=>x.Baja==null && (x.Tipo.Id==tipoId || tipoId==0)).Select(x => new LiquidacionesVariasDTO {Numero= (x.NumeroLiquidacionAnterior == 0 ? x.Id.ToString() : (x.NumeroLiquidacionAnterior.ToString() + "/" + x.AnoLiquidacionAnterior.ToString())), Id = x.Id,BeneficiarioApellido=x.BeneficiarioApellido,BeneficiarioNombres=x.BeneficiarioNombres,FechaLiquidacion=x.FechaLiquidacion,CausanteApellido=x.CausanteApellido,CausanteDNI=x.CausanteDNI.ToString(),CausanteNombres=x.CausanteNombres,Expediente=x.Expediente,Fecha=x.Fecha,ImporteLiquidado=x.ImporteLiquidado,Estado=x.Token==null?"Ingresado":Context.DocumentosFirmas.Count(z=>z.Documento.Token==x.Token && z.Firmada==null)>0?"Esperando Firma":"Firmado", EstadoId = x.Token == null ? 1 : Context.DocumentosFirmas.Count(z => z.Documento.Token == x.Token && z.Firmada == null) > 0 ? 2 : 3,TipoLiquidacion=x.Tipo.Nombre }).OrderByDescending(x => x.Fecha).AsQueryable();
            return DataTable(liquidaciones);
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            var liquidacion = Context.LiquidacionesVarias.Find(id);
            return PartialView(liquidacion);
        }
        [HttpPost]
        [ValidarPermisos]
        public async Task<ActionResult> _Edit(LiquidacionesVarias liquidacion,IFormFile binario)
        {
            var d = Context.LiquidacionesVarias.Find(liquidacion.Id);
            d.FechaEnvioDivGastos = liquidacion.FechaEnvioDivGastos;
            d.FechaEnvioEquipoBanco = liquidacion.FechaEnvioEquipoBanco;
            d.NumeroOP=liquidacion.NumeroOP;
            d.EjercicioOP=liquidacion.EjercicioOP;
            d.FechaOP=liquidacion.FechaOP;
            d.ObservacionesDptoCont=liquidacion.ObservacionesDptoCont;
            Context.LiquidacionesVarias.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se modifico corretamente Los Datos Dpto Cont Grl");
            return RedirectToAction("Index", "Ley22674DptoCont");
        }
        [ValidarPermisos]
        public IActionResult _Reporte(int Id)
        {
            ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult VerReporte(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            return new FileContentResult(common.Reporting("LiquidacionLey22674", parametros, "PDF", Context), "application/pdf");
        }
    }
}