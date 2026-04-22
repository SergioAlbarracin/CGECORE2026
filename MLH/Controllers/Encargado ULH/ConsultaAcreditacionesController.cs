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
    public class ConsultaAcreditacionesController : BaseController
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<User> _userManager;
        public ConsultaAcreditacionesController(MicPersonas20Context context, SignInManager<User> signInManager, UserManager<User> userManager, IHttpContextAccessor httpContextAccessor) : base(context, signInManager)
        {
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var persona = _common.TraePersona();
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.Where(x => x.FechaPublicacionULH != null || persona.EsAdministrador==true || (persona.Perfil.NivelEjercito==true)).OrderByDescending(x => x.Periodo).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.LiquidacionesInicio = Context.LiquidacionesMensuales.Where(x => x.FechaPublicacionULH != null || persona.EsAdministrador == true).OrderByDescending(x => x.Periodo).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return View();
        }
        [ValidarPermisos]
        public IActionResult LegajosDataTable(int liquidacionId,Int64 Personaid)
        {
           var liquidacion = Context.LiquidacionesMensuales.Find(liquidacionId);
            var persona = _common.TraePersona();
            if (persona.EsAdministrador == true || persona.Perfil.NivelEjercito == true)
            {
                var personas = Context.EnviosBNARenglones.Where(x => x.Cabecera.Liquidacion.Id == liquidacionId && (Personaid==0 || x.Persona.Id==Personaid)).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new EnviosBNARenglonesDTO { Apellido = x.Persona.Apellido, DNI = x.Persona.DNI.ToString(), Grado = x.Persona.Categoria.Abreviatura, Id = x.Id, Importe = x.Importe, Nombres = x.Persona.Nombres, Estado = x.FechaPagado != null ? "Pagado" : x.FechaRechazado != null ? "Rechazado" : "Pendiente", EstadoId = x.FechaPagado != null ? 2 : x.FechaRechazado != null ? 3 : 1, CuentaBNA = x.Embargos == true ? "Embargo CBU:" + x.CBU.ToString() + " Cuenta/Subcta: " + x.Embargo.Cuenta.ToString() + "/" + x.Embargo.SubCuenta.ToString() : x.NumeroCuentaBNA == null ? ("Ventanilla: " + x.Persona.Unidad.SucursalBNA.Nombre + " - " + x.Persona.Unidad.SucursalBNA.Domicilio + " - " + x.Persona.Unidad.SucursalBNA.Codigo.ToString()) : " - Cta Haberes: " + common.Right( x.NumeroCuentaBNA.Trim(),5), Tipo = x.Embargos == true ? "Embargo" : "Haber", TipoRenglon = x.Devuelto == true ? "Devuelto" : "Pagado" } );
                return DataTable(personas);
            }
            else
            {
                var personas = Context.EnviosBNARenglones.Where(x => x.Cabecera.Liquidacion.Id == liquidacionId && (x.Persona.Unidad.ULH.Id == persona.Unidad.ULH.Id)  && (Personaid == 0 || x.Persona.Id == Personaid)).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new EnviosBNARenglonesDTO { Apellido = x.Persona.Apellido, DNI = x.Persona.DNI.ToString(), Grado = x.Persona.Categoria.Abreviatura, Id = x.Id, Importe = x.Importe, Nombres = x.Persona.Nombres, Estado = x.FechaPagado != null ? "Pagado" : x.FechaRechazado != null ? "Rechazado" : "Pendiente", EstadoId = x.FechaPagado != null ? 2 : x.FechaRechazado != null ? 3 : 1, CuentaBNA = x.Embargos == true ? "Embargo CBU:" + x.CBU.ToString() + " Cuenta/Subcta: " + x.Embargo.Cuenta.ToString() + "/" + x.Embargo.SubCuenta.ToString() : x.NumeroCuentaBNA == null ? ("Ventanilla: " + x.Persona.Unidad.SucursalBNA.Nombre + " - " + x.Persona.Unidad.SucursalBNA.Domicilio + " - " + x.Persona.Unidad.SucursalBNA.Codigo.ToString()) : " - Cta Haberes: " + common.Right(x.NumeroCuentaBNA.Trim(), 5), Tipo = x.Embargos == true ? "Embargo" : "Haber", TipoRenglon = x.Devuelto == true ? "Devuelto" : "Pagado" });
                return DataTable(personas);
            }
        }
        [ValidarPermisos]
        [HttpPost]
        public JsonResult BuscarPersonas(string Persona)
        {
            var persona = _common.TraePersona();
            int LiquidacionId = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.FechaPublicacionDGAF != null && x.Tipo.Principal == true).Id;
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
                var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == LiquidacionId && (x.Unidad.ULH.Id == persona.Unidad.ULH.Id || persona.EsAdministrador == true || persona.Perfil.NivelEjercito == true) && x.Persona.FechaAltaProvisoria == null && x.Persona.Apellido.Contains(apellido) && x.Persona.Nombres.Contains(nombres)).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Persona.Apellido.Trim()}, {x.Persona.Nombres.Trim()}",
                    Value = x.Persona.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
            else
            {
                var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == LiquidacionId && (x.Unidad.ULH.Id == persona.Unidad.ULH.Id || persona.EsAdministrador == true || persona.Perfil.NivelEjercito == true) && x.Persona.FechaAltaProvisoria == null && x.Persona.DNI == DNI).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Persona.Apellido.Trim()}, {x.Persona.Nombres.Trim()}",
                    Value = x.Persona.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }
    }
}