using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using MicPersonas20.Services;
using System.Linq;
using System;
using Microsoft.AspNetCore.Http;
using System.Drawing;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using System.IO;
using System.Collections.Generic;
using OfficeOpenXml;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class DocumentosGlobalesController : BaseController
    {
        ApiMicPersonas20 api = new ApiMicPersonas20();
        public DocumentosGlobalesController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var Liquidacion = Context.LiquidacionesMensuales.FirstOrDefault(x => x.FechaAperturaSubida <= DateTime.Now && (x.FechaCierreCargaNovedades >= DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now)>0));
            if (Liquidacion==null)
            {
                AddPageAlerts(PageAlertType.Error, "Periodo Cerrado - Proximamente se Habilitara la Subida del Proximo Periodo!!!");
                ViewBag.PermiteAgregar = false;
            }
            else
            {
                AddPageAlerts(PageAlertType.Warning, "Cierre de Altas del Periodo " + Liquidacion.Nombre + ": " + Convert.ToDateTime(Liquidacion.FechaCierreCargaNovedades).ToString("ddHHmmMMMyy").ToUpper());
                ViewBag.PermiteAgregar = true;
            }
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true).OrderByDescending(x => x.Periodo).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return View();
        }
        [ValidarPermisos]
        public IActionResult DocumentosGlobalesDataTable()
        {
            int liquidacionpermitidaid = 0;
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && (x.FechaCierreSubida > DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0)).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            if (liquidacion != null)
            {
                liquidacionpermitidaid = liquidacion.Id;
            }
            var documentos = Context.DocumentosGlobales.Where(x=>x.Baja==null && x.ULH.Id==_common.TraePersona().Unidad.ULH.Id).Select(x => new DocumentosGlobalesDTO {Id= x.Id,Liquidacion=x.Liquidacion.Nombre,Observaciones=x.Observaciones,FechaHora=x.FechaHora, PermiteEditar = x.Liquidacion.Id == liquidacionpermitidaid ? true : false }).OrderByDescending(x => x.FechaHora).AsQueryable();
            return DataTable(documentos);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            return PartialView();
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Create(DocumentosGlobales documento,IFormFile binario)
        {
            documento.Liquidacion = Context.LiquidacionesMensuales.FirstOrDefault(x=>x.FechaAperturaSubida<=DateTime.Now && (x.FechaCierreCargaNovedades>=DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0));
            documento.FechaHora = DateTime.Now;
            documento.UsuarioActualizador = _common.TraePersona();
            documento.ULH = documento.UsuarioActualizador.Unidad.ULH;
            if (binario != null)
            {
                if (!binario.FileName.ToUpper().Contains(".PDF"))
                {
                    AddPageAlerts(PageAlertType.Error, "Debe Seleccionar un Archivo PDF!!!!");
                    return RedirectToAction("Index", "DocumentosGlobales");
                }
                var memoryStream = new MemoryStream();
                binario.CopyTo(memoryStream);
                documento.Binario = memoryStream.ToArray();
            }
            Context.DocumentosGlobales.Add(documento);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se cargo correctamente el Documento Global");
            return RedirectToAction("Index", "DocumentosGlobales");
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
            return PartialView(Context.DocumentosGlobales.FirstOrDefault(s => s.Id == id));
        }
        [HttpPost]
        [ValidarPermisos]
        public async Task<ActionResult> _Edit(DocumentosGlobales documento,IFormFile binario)
        {
            var d = Context.DocumentosGlobales.Find(documento.Id);
            d.Observaciones = documento.Observaciones;
            if (binario != null)
            {
                if (!binario.FileName.ToUpper().Contains(".PDF"))
                {
                    AddPageAlerts(PageAlertType.Error, "Debe Seleccionar un Archivo PDF!!!!");
                    return RedirectToAction("Index", "DocumentosGlobales");
                }
                var memoryStream = new MemoryStream();
                binario.CopyTo(memoryStream);
                d.Binario = memoryStream.ToArray();
            }
            Context.DocumentosGlobales.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se modifico corretamente el Documento Global");
            return RedirectToAction("Index", "DocumentosGlobales");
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
    }
}