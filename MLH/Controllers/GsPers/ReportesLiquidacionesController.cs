using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using DAL.Security;
using System;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class ReportesLiquidacionesController : BaseController
    {
        public ReportesLiquidacionesController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult ReportesLiquidacionesDataTable()
        {
            var liquidaciones = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).Select(x => new LiquidacionesDTO {FechaInicio=x.FechaPeriodoInicio, Id = x.Id, LiquidacionId = x.LiquidacionId, Nombre = x.Nombre,Tipo=x.Tipo.Id });
            return DataTable(liquidaciones);
        }
        [ValidarPermisos]
        public ActionResult _ReportesGastosPersonal(int Id)
        {
            ViewBag.LiquidacionId = Id;
            return PartialView();
        }

        [ValidarPermisos]
        [HttpPost]
        public IActionResult _ReportesGastosPersonal(ReportesLiquidacionesDTO Reportes)
        {
            return RedirectToAction("_Reportes", new { Reportes.LiquidacionId, AltasDelPersonal = true });
        }
        [ValidarPermisos]
        public IActionResult _Reportes(int LiquidacionId,bool AltasDelPersonal)
        {
            string parametros = "&id=" + LiquidacionId.ToString();
            var reporte = new Recibo();
            if (AltasDelPersonal == true)
            {
                reporte.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("AltasDelPersonal", parametros, "PDF", Context));
            }
            return PartialView(reporte);
        }
    }
}
