using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System;
using System.Collections.Generic;
using EspacioSAF20.Services;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace EspacioSAF20.Controllers
{
    public class ControlDocumentacionMensualCasinosController : BaseController
    {
        ApiIntranetEA api = new ApiIntranetEA();
        public ControlDocumentacionMensualCasinosController(MicPersonas20Context context, SignInManager<DAL.Data.User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult DocumentacionMensualDataTable()
        {
            Personas persona = _common.TraePersona();
            List<DocumentacionMensualesDTO> liquidaciones = new List<DocumentacionMensualesDTO>();
            liquidaciones = Context.DocumentacionMensualCasinos.Where(x => x.Enviado != null)
                    .Select(x => new DocumentacionMensualesDTO
                    {
                        UsuarioAprobacion = x.UsuarioAprobacion == null ? "" : x.UsuarioAprobacion.Apellido + ", " + x.UsuarioAprobacion.Nombres,
                        UsuarioEnvio = x.UsuarioEnvia == null ? "" : x.UsuarioEnvia.Apellido + ", " + x.UsuarioEnvia.Nombres,
                        MotivoRechazo = x.MotivoRechazo,
                        FechaRechazo = x.Rechazado == null ? "" : Convert.ToDateTime(x.Rechazado).ToString("dd/MM/yyyy"),
                        Id = x.Id,
                        LiquidacionNombre = x.Liquidaciones.Nombre,
                        FechaAprobacion = x.Aprobado == null ? "" : Convert.ToDateTime(x.Aprobado).ToString("dd/MM/yyyy"),
                        Token = x.Token,
                        Entidad = x.Entidad.CodigoCGE.ToString() + " - " + x.Entidad.Nombre,
                        FechaEnvio = x.Enviado == null ? "" : Convert.ToDateTime(x.Enviado).ToString("dd/MM/yyyy"),
                        Estado = x.Aprobado == null && x.Rechazado == null ? "Esperando Aprobacion" : x.Aprobado != null ? "Aprobado" : "Rechazado",
                        EstadoId = x.Aprobado == null && x.Rechazado == null ? 4 : x.Aprobado != null ? 5 : 6
                    })
                    .OrderByDescending(x => x.FechaHoraSubida).ToList();
            return DataTable(liquidaciones.AsQueryable());
        }
        [ValidarPermisos]
        public IActionResult _Rechaza(int Id)
        {
            var subida=Context.DocumentacionMensualCasinos.Find(Id);
            return PartialView(subida);
        }
        [HttpPost]
        [ValidarPermisos]
        public async Task<ActionResult> _Rechaza(DocumentacionMensualCasinos docu)
        {
            var documentacion=Context.DocumentacionMensualCasinos.Find(docu.Id);
            documentacion.Rechazado=DateTime.Now;
            documentacion.MotivoRechazo = docu.MotivoRechazo;
            documentacion.Aprobado = null;
            documentacion.UsuarioAprobacion = _common.TraePersona();
            Context.DocumentacionMensualCasinos.Update(documentacion);
            Context.SaveChanges();
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult _VerDocumento(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _Balance(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeBalance(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            var documento = Context.DocumentacionMensualCasinos.Find(Id);
            return new FileContentResult(documento.Balance, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _ConciliacionBancaria(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeConciliacionBancaria(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            var documento = Context.DocumentacionMensualCasinos.Find(Id);
            return new FileContentResult(documento.ConciliacionBancaria, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _EstadoEconomicoFinanciero(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeEstadoEconomicoFinanciero(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            var documento = Context.DocumentacionMensualCasinos.Find(Id);
            return new FileContentResult(documento.EstadoEconomicoFinanciero, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _RelacionComprobantes(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeRelacionComprobantes(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            var documento = Context.DocumentacionMensualCasinos.Find(Id);
            return new FileContentResult(documento.RelacionComprobantes, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _EstadoEjecucion(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeEstadoEjecucion(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            var documento = Context.DocumentacionMensualCasinos.Find(Id);
            return new FileContentResult(documento.EstadoEjecucion, "application/pdf");
        }
        [ValidarPermisos]
        public ActionResult _Aprobar(int Id)
        {
            var descuento = Context.DocumentacionMensualCasinos.Find(Id);
            descuento.UsuarioAprobacion = _common.TraePersona();
            descuento.Aprobado = DateTime.Now;
            Context.DocumentacionMensualCasinos.Update(descuento);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Documentacion Mensual Casinos/BBMM Aprobada Con Exito!!!");
            return RedirectToAction("index");
        }
    }
}