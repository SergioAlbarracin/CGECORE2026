using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System;
using Microsoft.AspNetCore.Http;
using System.Drawing;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class HaberesController : BaseController
    {
        HaberesService servicio = new HaberesService();
        public HaberesController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            ViewBag.PeriodoInicial = (DateTime.Today.Year - 10).ToString();
            return View();
        }
        [ValidarPermisos]
        public IActionResult HaberesDataTable()
        {
            Personas persona = _common.TraePersona();
            bool PermiteCertificar = true;
            int periodoinicial = Convert.ToInt32((DateTime.Today.Year - 10).ToString() + "01");
            var liquidaciones = Context.LiquidacionesPersonas.Where(x => (x.Bruto>0 || x.Liquidacion.Periodo<202401) && x.Liquidacion.Tipo.GestionCCD==false && x.Liquidacion.Periodo>=periodoinicial && x.Persona.DNI == Convert.ToInt32(User.Identity.Name) && x.Persona.FechaAltaProvisoria==null && x.Bloqueado==false && (x.Liquidacion.FechaEmisionRecibo!=null)).Select(x => new Haberes { Descripcion = x.Liquidacion.Nombre, EstadoCertificado = PermiteCertificar==true? x.Estado() : "Certificacion Manual", EstadoCertificadoId = PermiteCertificar==true? x.EstadoId() : 3, Fecha = Convert.ToDateTime(x.Liquidacion.FechaEmisionRecibo), Tipo = 4, Id = Convert.ToInt32(x.Id), EstadoPago = x.Liquidacion.EstadoPago(), EstadoPagoId = x.Liquidacion.EstadoPagoId() }).OrderByDescending(x => x.Fecha).ToList();
            return DataTable(liquidaciones.OrderByDescending(x => x.Fecha).AsQueryable());
        }
        [ValidarPermisos]
        public IActionResult Recibo(int Id, int Tipo)
        {
            ViewBag.Id = Id;
            ViewBag.Tipo = Tipo;
            var recibo = new ReciboHaberes();
            return PartialView(recibo);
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
        public IActionResult TraeRecibo(int Id,int Tipo)
        {
            byte[] Recibo;
            Personas persona = Context.Personas.Find(common.TraeUsuario(User.Identity.Name,Context).Id);
            if (persona==null)
            {
                persona = _common.TraePersona();
            }
            string parametros = "";
            switch (Tipo)
            {
                case 1:
                    parametros = "&token=" + _common.TraeUsuarioToken();
                    parametros += "&liq_id=" + Id.ToString();
                    Recibo = common.Reporting("shw_recibo_haberes_persona", parametros, "PDF", Context);
                    break;
                case 2:
                    parametros = "&token=" + _common.TraeUsuarioToken();
                    parametros += "&liq_id=" + Id.ToString();
                    Recibo = common.Reporting("shw_recibo_haberes_persona", parametros, "PDF", Context);
                    break;
                case 3:
                    AddPageAlerts(PageAlertType.Error, "Este Tipo de Recibo No Tiene Autorizacion Para Su Descarga!!!");
                    Recibo = null;
                    //parametros = "&leg_id=" + persona.LegajoId;
                    //parametros += "&liq_id=" + Id.ToString();
                    //recibo.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("shw_recibo_exterior", parametros, "PDF"));
                    break;
                case 4:
                    parametros = "&token=" + _common.TraeUsuarioToken();
                    parametros += "&id=" + Id.ToString();
                    parametros += "&convenio=false";
                    parametros += "&completo=0";
                    parametros += "&Provisorio=0";
                    if ((Request.Cookies["IngresaComo"] == "SI"))
                    {
                        parametros += "&conid=1";
                    }
                    Recibo = common.Reporting("RecibosHaberesPersona", parametros, "PDF", Context);
                    break;
                default:
                    parametros = "&token=" + _common.TraeUsuarioToken();
                    parametros += "&liq_id=" + Id.ToString();
                    parametros += "&recibo_id=" + Tipo.ToString();
                    Recibo =common.Reporting("shw_recibo_otros", parametros, "PDF", Context);
                    break;
            }
            return new FileContentResult(Recibo, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _PrestaConformidad(int Id)
        {
            var liquidacionpersona = Context.LiquidacionesPersonas.Find(Convert.ToInt64(Id));
            liquidacionpersona.Certificado = DateTime.Now;
            liquidacionpersona.IpCertificado = HttpContext.Connection.RemoteIpAddress.ToString();
            Context.LiquidacionesPersonas.Update(liquidacionpersona);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Recibo Certificado Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult _DescargaReciboCelular(int Id, int Tipo)
        {
            byte[] Recibo;
            Personas persona = Context.Personas.Find(common.TraeUsuario(User.Identity.Name, Context).Id);
            if (persona == null)
            {
                persona = _common.TraePersona();
            }
            string parametros = "";
            switch (Tipo)
            {
                case 1:
                    parametros = "&token=" + _common.TraeUsuarioToken();
                    parametros += "&liq_id=" + Id.ToString();
                    Recibo = common.Reporting("shw_recibo_haberes_persona", parametros, "PDF", Context);
                    break;
                case 2:
                    parametros = "&token=" + _common.TraeUsuarioToken();
                    parametros += "&liq_id=" + Id.ToString();
                    Recibo = common.Reporting("shw_recibo_haberes_persona", parametros, "PDF", Context);
                    break;
                case 3:
                    AddPageAlerts(PageAlertType.Error, "Este Tipo de Recibo No Tiene Autorizacion Para Su Descarga!!!");
                    Recibo = null;
                    break;
                case 4:
                    var liquidacionpersona = Context.LiquidacionesPersonas.Find(Convert.ToInt64(Id));
                    liquidacionpersona.UltimaConsulta = DateTime.Now;
                    Context.LiquidacionesPersonas.Update(liquidacionpersona);
                    Context.SaveChanges();
                    parametros = "&token=" + _common.TraeUsuarioToken();
                    parametros += "&id=" + Id.ToString();
                    parametros += "&convenio=false";
                    parametros += "&completo=0";
                    parametros += "&Provisorio=0";
                    Recibo = common.Reporting("RecibosHaberesPersona", parametros, "PDF", Context);
                    break;
                default:
                    parametros = "&token=" + _common.TraeUsuarioToken();
                    parametros += "&liq_id=" + Id.ToString();
                    parametros += "&recibo_id=" + Tipo.ToString();
                    Recibo = common.Reporting("shw_recibo_otros", parametros, "PDF", Context);
                    break;
            }
            return File(Recibo, "application/pdf",persona.Apellido.Trim()+", "+persona.Nombres+".pdf");
        }
    }
}