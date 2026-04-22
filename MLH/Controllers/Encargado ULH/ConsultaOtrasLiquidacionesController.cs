using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System;
using DAL.Security;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class ConsultaOtrasLiquidacionesController : BaseController
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<User> _userManager;
        LiquidacionesService servicio = new LiquidacionesService();
        public ConsultaOtrasLiquidacionesController(MicPersonas20Context context, SignInManager<User> signInManager, UserManager<User> userManager, IHttpContextAccessor httpContextAccessor) : base(context, signInManager)
        {
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var persona = _common.TraePersona();
            return View();
        }
        [ValidarPermisos]
        public IActionResult OtrasLiquidacionesDataTable(Int64 PersonaId)
        {
           bool administrador = false;
            if (_common.TraePersona().EsAdministrador == true || _common.TraePersona().Perfil.NivelEjercito == true)
            {
                administrador = true;
            }
            string DNI = "0";
            if (PersonaId>0)
            {
                DNI = Context.Personas.Find(PersonaId).DNI.ToString();
            }
            var liquidaciones = servicio.TraeLiquidacionesULH(DNI, administrador).OrderByDescending(x => x.Fecha).AsQueryable();
            return DataTable(liquidaciones);
        }
        [ValidarPermisos]
        public IActionResult _VerRecibo(int Id, int Tipo,Int64 PersonaId)
        {
            var recibo = new ReciboHaberes();
            if (Tipo==10)
            {
                string parametros = "&Id=" + PersonaId.ToString();
                recibo.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("OtrasLiquidaciones", parametros, "PDF", Context));
            }
            if (Tipo == 12)
            {
                string parametros = "&Id=" + PersonaId.ToString();
                parametros += "&git="+PersonaId.ToString();
                recibo.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("OtrasLiquidacionesGIT", parametros, "PDF", Context));
            }
            else
            {
                string parametros = "&leg_id=" + PersonaId.ToString();
                parametros += "&liq_id=" + Id.ToString();
                parametros += "&tipo=" + Tipo.ToString();
                recibo.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("shw_comprobante_liquidacion", parametros, "PDF", Context));
            }
            return PartialView(recibo);
        }
        [ValidarPermisos]
        [HttpPost]
        public JsonResult BuscarPersonas(string Persona)
        {
            var persona = _common.TraePersona();
            int LiquidacionId = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.FechaPublicacionDGAF != null && x.Tipo.Principal==true).Id;
            string apellido = "";
            string nombres = "";
            int DNI = 0;
            Int32.TryParse(Persona.Trim(), out DNI);
            if (DNI == 0)
            {
                if (Persona.Contains(","))
                {
                    apellido = Persona.Split(',')[0].Trim();
                    nombres = Persona.Split(',')[1].Trim();
                }
                else
                {
                    apellido = Persona;
                    nombres = "";
                }
                var personas = Context.Personas.Where(x => (x.Unidad.ULH.Id==persona.Unidad.ULH.Id || persona.EsAdministrador== true || persona.Perfil.NivelEjercito == true) && Context.LiquidacionesPersonas.Count(z => z.Persona.Id == x.Id && z.Liquidacion.Id == LiquidacionId) > 0 && x.FechaAltaProvisoria == null && x.Apellido.Contains(apellido) && x.Nombres.Contains(nombres)).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()}",
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
            else
            {
                var personas = Context.Personas.Where(x => (x.Unidad.ULH.Id == persona.Unidad.ULH.Id || persona.EsAdministrador == true || persona.Perfil.NivelEjercito == true) && Context.LiquidacionesPersonas.Count(z => z.Persona.Id == x.Id && z.Liquidacion.Id == LiquidacionId) > 0 && x.FechaAltaProvisoria == null && x.DNI == DNI).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()}",
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }
    }
}