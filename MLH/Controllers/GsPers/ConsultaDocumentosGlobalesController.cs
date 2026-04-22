using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using MicPersonas20.Services;
using System.Linq;
using System;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System.IO;

namespace MicPersonas20.Controllers
{
    public class ConsultaDocumentosGlobalesController : BaseController
    {
        ApiMicPersonas20 api = new ApiMicPersonas20();
        public ConsultaDocumentosGlobalesController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var Liquidacion = Context.LiquidacionesMensuales.FirstOrDefault(x => x.FechaAperturaSubida <= DateTime.Now && x.FechaCierreCargaNovedades >= DateTime.Now);
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true).OrderByDescending(x => x.Periodo).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Unidades = Context.ULH.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre, Value = g.Id.ToString() });
            int UnidadId = 0;
            if (Request.Cookies["UnidadId"] == null)
            {
                Response.Cookies.Append("UnidadId", "0");
            }
            else
            {
                UnidadId = Convert.ToInt32(Request.Cookies["UnidadId"]);
            }
            var unidad = Context.ULH.Find(UnidadId);
            if (unidad != null)
            {
                ViewBag.UnidadId = UnidadId;
                ViewBag.UnidadNombre = unidad.Codigo + " - " + unidad.Nombre;
            }
            else
            {
                ViewBag.UnidadId = 0;
                ViewBag.UnidadNombre = "Todas";
            }
            return View();
        }
        [ValidarPermisos]
        public IActionResult ConsultaDocumentosGlobalesDataTable(int UnidadId, int LiquidacionId)
        {
            int liquidacionpermitidaid = 0;
            Response.Cookies.Append("LiquidacionId", LiquidacionId.ToString());
            var documentos = Context.DocumentosGlobales.Where(x=>x.Baja==null && (x.ULH.Id==UnidadId || UnidadId==0) && (x.Liquidacion.Id==LiquidacionId || LiquidacionId==0)).Select(x => new DocumentosGlobalesDTO {Id= x.Id,Liquidacion=x.Liquidacion.Nombre,Observaciones=x.Observaciones,FechaHora=x.FechaHora,ULH=x.ULH.Codigo+" - "+x.ULH.Nombre,Usuario=x.UsuarioActualizador.Apellido+". "+x.UsuarioActualizador.Nombres }).OrderByDescending(x => x.FechaHora).AsQueryable();
            return DataTable(documentos);
        }
        [ValidarPermisos]
        public IActionResult _Reporte(int Id)
        {
            ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult VerDocumento(int Id)
        {
            var d = Context.DocumentosGlobales.Find(Id);
            return new FileContentResult(d.Binario, "application/pdf");
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            ViewBag.ULH = Context.ULH.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre, Value = g.Id.ToString() });
            return PartialView();
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Create(DocumentosGlobales documento, IFormFile binario)
        {
            documento.Liquidacion = Context.LiquidacionesMensuales.Find(Convert.ToInt32(Request.Cookies["LiquidacionId"]));
            documento.FechaHora = DateTime.Now;
            documento.UsuarioActualizador = _common.TraePersona();
            documento.ULH = Context.ULH.Find(documento.ULH.Id);
            if (binario != null)
            {
                if (!binario.FileName.ToUpper().Contains(".PDF"))
                {
                    AddPageAlerts(PageAlertType.Error, "Debe Seleccionar un Archivo PDF!!!!");
                    return RedirectToAction("Index", "ConsultaDocumentosGlobales");
                }
                var memoryStream = new MemoryStream();
                binario.CopyTo(memoryStream);
                documento.Binario = memoryStream.ToArray();
            }
            Context.DocumentosGlobales.Add(documento);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se cargo correctamente el Documento Global");
            return RedirectToAction("Index", "ConsultaDocumentosGlobales");
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            try
            {
                var documento = Context.DocumentosGlobales.Find(id);
                documento.Baja = DateTime.Now;
                Context.DocumentosGlobales.Update(documento);
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception)
            {
                return RedirectToAction("_Update", id);
            }
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            ViewBag.ULH = Context.ULH.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre, Value = g.Id.ToString() });
            return PartialView(Context.DocumentosGlobales.FirstOrDefault(s => s.Id == id));
        }
        [HttpPost]
        [ValidarPermisos]
        public async Task<ActionResult> _Edit(DocumentosGlobales documento, IFormFile binario)
        {
            var d = Context.DocumentosGlobales.Find(documento.Id);
            d.Observaciones = documento.Observaciones;
            if (binario != null)
            {
                if (!binario.FileName.ToUpper().Contains(".PDF"))
                {
                    AddPageAlerts(PageAlertType.Error, "Debe Seleccionar un Archivo PDF!!!!");
                    return RedirectToAction("Index", "ConsultaDocumentosGlobales");
                }
                var memoryStream = new MemoryStream();
                binario.CopyTo(memoryStream);
                d.Binario = memoryStream.ToArray();
            }
            d.ULH = Context.ULH.Find(documento.ULH.Id);
            Context.DocumentosGlobales.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se modifico corretamente el Documento Global");
            return RedirectToAction("Index", "ConsultaDocumentosGlobales");
        }
    }
}