using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.SqlServer.Management.SqlParser.SqlCodeDom;

namespace MicPersonas20.Controllers
{
    public class LiquidacionesController : BaseController
    {
        LiquidacionesService servicio = new LiquidacionesService();
        public LiquidacionesController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            ViewBag.PeriodoInicial = (DateTime.Today.Year - 10).ToString();
            return View();
        }
        [ValidarPermisos]
        public IActionResult LiquidacionesDataTable()
        {
            bool administrador = false;
            if (_common.TraePersona().EsAdministrador==true || _common.TraePersona().Perfil.NivelEjercito==true)
            {
                administrador= true;    
            }
            DateTime periodoinicial = Convert.ToDateTime((DateTime.Today.Year - 10).ToString() + "-01-01");
            var liquidaciones = servicio.TraeLiquidaciones(User.Identity.Name, administrador).Where(x=>x.Fecha>=periodoinicial).OrderByDescending(x=>x.Fecha).AsQueryable();
            return DataTable(liquidaciones);
        }
        [ValidarPermisos]
        public IActionResult TextoRecibosAnteriores()
        {
            ViewBag.PeriodoInicial = (DateTime.Today.Year - 10).ToString();
            var recibo = new ReciboHaberes();
            return PartialView(recibo);
        }
        [HttpPost]
        [ValidarPermisos]
        public IActionResult TextoRecibosAnteriores(int Id)
        {
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult Recibo(int Id,int Tipo)
        {
            var recibo = new Recibo();
            if (Tipo == 10)
            {
                string parametros = "&Id=" + Id.ToString();
                recibo.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("OtrasLiquidaciones", parametros, "PDF", Context));
            }
            else if (Tipo == 12)
            {
                string parametros = "&Id=" + Id.ToString();
                parametros+= "&git=1";
                recibo.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("OtrasLiquidaciones", parametros, "PDF", Context));
            }
            else if (Tipo==11)
            {
                string parametros = "&token=" + _common.TraeUsuarioToken();
                parametros += "&id=" + Id.ToString();
                parametros += "&convenio=false";
                parametros += "&completo=0";
                parametros += "&Provisorio=0";
                recibo.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("RecibosHaberesPersona", parametros, "PDF", Context));
            }
            else
            {
                string parametros = "&leg_id=" + _common.TraePersona().LegajoId.ToString();
                parametros += "&liq_id=" + Id.ToString();
                parametros += "&tipo=" + Tipo.ToString();
                recibo.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("shw_comprobante_liquidacion", parametros, "PDF", Context));
            }
            return PartialView(recibo);
        }
    }
}