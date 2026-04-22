using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.IO;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using MicPersonas20.Services;

namespace MicPersonas20.Controllers
{
    public class PanelPartesController : BaseController
    {
        ApiIntranetEA api = new ApiIntranetEA();
        public PanelPartesController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index(int LiquidacionId)
        {
            ViewBag.Liquidaciones=Context.LiquidacionesMensuales.OrderByDescending(x=>x.Periodo).Where(x=>x.Tipo.Principal==true).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            if(LiquidacionId==0)
            {
                LiquidacionId = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.FechaPublicacionDGAF != null).Id;
            }
            ViewBag.LiquidacionId = LiquidacionId;
            
            ViewBag.EsAdministrador = common.TraeUsuario(User.Identity.Name,Context).EsAdministrador;
            return View();
        }

        public class PartesDTO
        {
            public int ULHId { get; set; }
            public int Aprobados { get; set; }
            public int Rechazados { get; set; }
        }

        [ValidarPermisos]
        public IActionResult PanelPartesDataTable(int liquidacionId)
        {
            BaseDataAccess db = new BaseDataAccess();

            var totales = db.GetDataTable("select sum(case when pv.Aprobado is not null then 1 else 0 end) as aprobado,sum(case when pv.Rechazado is not null then 1 else 0 end) as rechazado,un.ULHId from micpersonas20..PersonasEventos pv inner join micpersonas20..personas pe on pv.PersonaId=pe.id inner join micpersonas20..unidades un on pe.UnidadId=un.id where pv.LiquidacionId=@liqid and un.ulhid is not null group by un.ULHId", db.GetParameter("liqid",liquidacionId ));
            List<PartesDTO> Totales = new List<PartesDTO>();
            foreach (System.Data.DataRow renglon in totales.Rows)
            {
                PartesDTO parte = new PartesDTO();
                parte.ULHId = Convert.ToInt16( renglon["ULHId"]);
                parte.Aprobados = Convert.ToInt16(renglon["aprobado"]);
                parte.Rechazados = Convert.ToInt16(renglon["rechazado"]);
                Totales.Add(parte);
            }
            var partes = Context.DocumentosGlobales
                .Where(x => x.Liquidacion.Id == liquidacionId && x.Token != null && x.Baja == null && x.Observaciones.Contains("Parte"))
                .OrderBy(x => x.ULH.Codigo)
                .Select(x => new PanelPartes { Id = x.Id, Aprobador = x.UsuarioAprobador.Apellido + " " + x.UsuarioAprobador.Nombres, CantidadNovedadesAprobadas = Totales.FirstOrDefault(z => z.ULHId == x.ULH.Id) == null ? 0 : Totales.FirstOrDefault(z => z.ULHId == x.ULH.Id).Aprobados, CantidadNovedadesRechazadas = Totales.FirstOrDefault(z => z.ULHId == x.ULH.Id) == null ? 0 : Totales.FirstOrDefault(z => z.ULHId == x.ULH.Id).Rechazados, Codigo = x.ULH.Codigo, Fecha = Convert.ToDateTime(x.FechaHora).ToString("dd/MM/yyyy"), Usuario = x.UsuarioActualizador.Apellido + ", " + x.UsuarioActualizador.Nombres, NombreUnidad = x.ULH.Nombre, FechaHoraAprobado = Convert.ToDateTime(x.Aprobado).ToString("dd/MM/yyyy"), FechaHoraEnviado = Convert.ToDateTime(x.EnviadoCGE).ToString("dd/MM/yyyy"), Estado = x.EnviadoCGE == null ? "En Proceso" : (x.Aprobado == null && x.Devuelto == null) ? "Enviado" : x.Aprobado != null ? "Aprobado" : x.Devuelto != null ? "Devuelto" : "", EstadoId = x.EnviadoCGE == null ? 1 : (x.Aprobado == null && x.Devuelto == null) ? 2 : x.Aprobado != null ? 3 : x.Devuelto != null ? 4 : 0, FechaExtension = x.CierreExtendido == null ? "" : Convert.ToDateTime(x.CierreExtendido).ToString("dd/MM/yyyy") });

            return DataTable(partes);
        }
        [ValidarPermisos]
        public IActionResult _VerParte(int Id)
        {
            ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeParte(int Id)
        {
            var parte = Context.DocumentosGlobales.Find(Id);
            return new FileContentResult(parte.Binario, "application/pdf");
        }
        [ValidarPermisos]
        public ActionResult _Devuelve(int Id)
        {
            return PartialView(Context.DocumentosGlobales.Find(Id));
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _Devuelve(DocumentosGlobales parte)
        {
            var d = Context.DocumentosGlobales.Find(parte.Id);
            d.Devuelto = DateTime.Now;
            d.UsuarioAprobador = _common.TraePersona();
            d.Baja=DateTime.Now;
            d.Aprobado = null;
            Context.DocumentosGlobales.Update(d);
            var e = Context.DocumentosGlobales.FirstOrDefault(x => x.Baja == null && x.Liquidacion.Id == d.Liquidacion.Id && x.Observaciones.Contains("Auditoria Personal Docente"));
            if (e!=null)
			{
                e.Devuelto = DateTime.Now;
                e.UsuarioAprobador = _common.TraePersona();
                e.Baja = DateTime.Now;
                e.Aprobado = null;
                Context.DocumentosGlobales.Update(e);
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se Devolvio Correctamente el Documento");
            return RedirectToAction("Index", "PanelPartes");
        }
        [ValidarPermisos]
        public ActionResult _ExtenderFechaCierre(int Id)
        {
            return PartialView(Context.DocumentosGlobales.Find(Id));
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _ExtenderFechacierre(DocumentosGlobales parte)
        {
            var d = Context.DocumentosGlobales.Find(parte.Id);
            d.CierreExtendido = parte.CierreExtendido;
            d.MotivoExtendion = parte.MotivoExtendion; 
            Context.DocumentosGlobales.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se Extendio Correctamente el Parte");
            return RedirectToAction("Index", "PanelPartes");
        }

        [ValidarPermisos]
        public IActionResult _Aprueba(int Id)
        {
            var parte = Context.DocumentosGlobales.Find(Id);
            parte.Aprobado = DateTime.Now;
            parte.Devuelto = null;
            parte.MotivoDevolucion = null;
            parte.UsuarioAprobador = _common.TraePersona();
            Context.DocumentosGlobales.Update(parte);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se Aprobo Correctamente el Documento");
            return RedirectToAction("Index", "PanelPartes");
        }
        [ValidarPermisos]
        public IActionResult _VerParteResumido(int Id)
        {
            ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeParteResumido(int Id)
        {
            var parte = Context.DocumentosGlobales.Find(Id);
            string parametros = "&LiquidacionId=" + parte.Liquidacion.Id.ToString();
            parametros += "&ULHId=" + parte.ULH.Id.ToString();
            return new FileContentResult(common.Reporting("ParteNovedadesULHResumido", parametros, "PDF", Context), "application/pdf");
        }
    }
}