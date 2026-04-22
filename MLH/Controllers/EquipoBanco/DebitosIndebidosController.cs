using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.IO;
using System;
using Microsoft.AspNetCore.Identity;
using OfficeOpenXml;
using System.Collections.Generic;
using Microsoft.SqlServer.Management.HadrModel;

namespace MicPersonas20.Controllers
{
    public class DebitosIndebidosController : BaseController
    {
        public DebitosIndebidosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index(int LiquidacionId)
        {
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).Where(x => x.Tipo.Principal==true && x.FechaCierreCargaNovedades != null && x.FechaCierreCargaNovedades<DateTime.Now).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            if (LiquidacionId == 0)
            {
                LiquidacionId = Context.LiquidacionesMensuales.Where(x => x.FechaPublicacionDGAF != null && x.Tipo.Principal==true).OrderByDescending(x => x.Periodo).FirstOrDefault().Id;
            }
            ViewBag.LiquidacionNombre = Context.LiquidacionesMensuales.Find(LiquidacionId).Nombre;
            ViewBag.LiquidacionId = LiquidacionId;
            Response.Cookies.Append("LiquidacionId", LiquidacionId.ToString());
            ViewBag.Administrador = _common.TraePersona().EsAdministrador;
            return View();
        }

        [ValidarPermisos]
        public IActionResult DebitosIndebidosDataTable(int liquidacionId)
        {
            var liquidacion=Context.LiquidacionesMensuales.Find(liquidacionId);
            var bloqueos = Context.DenuncuaDebito.Where(x => x.FechaDebito>=liquidacion.FechaPeriodoInicio && x.FechaDebito<=liquidacion.FechaPeriodoFinal).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new BloqueosDTO { Id = x.Id, Apellido = x.Persona.Apellido, Concepto = x.Descripcion, Grado = x.Persona.Categoria.Nombre, Importe = x.Monto, Nombres = x.Persona.Nombres, DNI = x.Persona.DNI.ToString() });
            Response.Cookies.Append("LiquidacionId", liquidacionId.ToString());
            return DataTable(bloqueos);
        }

        [ValidarPermisos]
        public IActionResult _VerDocumento(int liquidacionId)
        {
            ViewBag.Id = liquidacionId;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeDocumento(int Id)
        {
            var denuncia=Context.DenuncuaDebito.Find(Id);
            return new FileContentResult(denuncia.Imagen, "application/pdf");
        }
    }
}