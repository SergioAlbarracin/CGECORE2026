using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System;
using DAL.Security;
using System.IO;
using Microsoft.EntityFrameworkCore.Internal;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using System.Text.Encodings.Web;

namespace MicPersonas20.Controllers
{
    public class ConsultaRecibosCivilesController : BaseController
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<User> _userManager;
        public ConsultaRecibosCivilesController(MicPersonas20Context context, SignInManager<User> signInManager, UserManager<User> userManager, IHttpContextAccessor httpContextAccessor) : base(context, signInManager)
        {
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var persona = _common.TraePersona();
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.Where(x => x.FechaEmisionRecibo != null || persona.EsAdministrador==true ).OrderByDescending(x => x.Periodo).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.LiquidacionesInicio = Context.LiquidacionesMensuales.Where(x => x.FechaEmisionRecibo != null || persona.EsAdministrador == true).OrderByDescending(x => x.Periodo).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return View();
        }
        [ValidarPermisos]
        public IActionResult LegajosDataTable(int liquidacionId)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(liquidacionId);
            var persona = _common.TraePersona();
                    var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacionId && x.Bloqueado==false && (x.Categoria.Escalafon.Civil==true || x.Categoria.Escalafon.Docente==true)).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new LegajosDTO { NOU = x.Persona.NOU.ToString(), Apellido = x.Persona.Apellido, Categoria = x.Categoria.Abreviatura, Unidad = x.Unidad.Codigo.ToString() + " - " + x.Unidad.Abreviatura, DNI = x.Persona.DNI.ToString(), FechaIngreso = x.Persona.FechaIngreso, Id = x.Id, Nombres = x.Persona.Nombres });
                    return DataTable(personas);
        }
        [ValidarPermisos]
        public ActionResult _VerRecibo(int Id,int liquidacionId,int liquidacionInicioId)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(liquidacionId);
            var liquidacioniniocio = Context.LiquidacionesMensuales.Find(liquidacionInicioId);
            var persona = _common.TraePersona();
            string parametros = "";
            var recibo = new ReciboHaberes();
            var liquidacionpersona = Context.LiquidacionesPersonas.Find(Convert.ToInt64(Id));
            if (liquidacionInicioId==0)
            {
                if (liquidacion.LiquidacionId == 0)
                {
                    liquidacionpersona.UltimaConsulta = DateTime.Now;
                    Context.LiquidacionesPersonas.Update(liquidacionpersona);
                    Context.SaveChanges();
                    parametros = "&personaid=" + liquidacionpersona.Persona.Id;
                    parametros += "&id=" + Id.ToString();
                    parametros += "&periodoinicial=0";
                    parametros += "&periodofinal=0";
                    parametros += "&completo=1";
                    recibo.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("RecibosHaberesPersonaULh", parametros, "PDF", Context));
                }
                else
                {
                    HaberesService servicio = new HaberesService();
                    parametros = "&leg_nou=" + servicio.TraePersonas(liquidacion.LiquidacionId, persona.Unidad.ULH.Codigo).FirstOrDefault(x => x.Id == Id).NOU.ToString();
                    parametros += "&liq_id=" + liquidacion.LiquidacionId.ToString();
                    recibo.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("RecibosHaberesPersonalULHLegacy", parametros, "PDF", Context));
                }
            }
            else
            {
                parametros = "&personaid=" + liquidacionpersona.Persona.Id;
                parametros += "&id=" + Id.ToString();
                parametros += "&periodoinicial="+liquidacioniniocio.Periodo.ToString();
                parametros += "&periodofinal="+liquidacionpersona.Liquidacion.Periodo.ToString();
                parametros += "&completo=1";
                recibo.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("RecibosHaberesPersonaULh", parametros, "PDF", Context));
            }
            return PartialView(recibo);
        }
    }
}