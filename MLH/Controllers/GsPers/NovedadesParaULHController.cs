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
    public class NovedadesParaULHController : BaseController
    {
        ApiMicPersonas20 api = new ApiMicPersonas20();
        public NovedadesParaULHController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult NovedadesParaULHDataTable()
        {
            var novedades = Context.NovedadesParaULH.Where(x=>x.Baja==null).Select(x => new NovedadesParaULHDTO {Id= x.Id,Observaciones=x.Observaciones,FechaHora=x.FechaHora}).OrderByDescending(x => x.FechaHora).AsQueryable();
            return DataTable(novedades);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            return PartialView();
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Create(NovedadesParaULH novedad,IFormFile binario)
        {
            novedad.FechaHora = DateTime.Now;
            novedad.Binario = common.CargaDocumento(binario);
            novedad.FileName = binario.FileName;
            Context.NovedadesParaULH.Add(novedad);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se cargo correctamente la Novedad para ULH");
            return RedirectToAction("Index", "NovedadesParaULH");
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
                NovedadesParaULH novedad = Context.NovedadesParaULH.Find(id);
                novedad.Baja = DateTime.Now;
                Context.NovedadesParaULH.Update(novedad);
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            return PartialView(Context.NovedadesParaULH.FirstOrDefault(s => s.Id == id));
        }
        [HttpPost]
        [ValidarPermisos]
        public async Task<ActionResult> _Edit(NovedadesParaULH novedades,IFormFile binario)
        {
            var d = Context.NovedadesParaULH.Find(novedades.Id);
            d.Observaciones = novedades.Observaciones;
            if (binario!=null)
            {
                d.Binario = common.CargaDocumento(binario);
                d.FileName = binario.FileName;
            }
            Context.NovedadesParaULH.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se modifico corretamente la Novedad para ULH");
            return RedirectToAction("Index", "NovedadesParaULH");
        }
        [ValidarPermisos]
        public IActionResult _DescargaDocumento(int Id)
        {
            var d = Context.NovedadesParaULH.Find(Id);
            return File(d.Binario, "application/pdf", d.FileName);
        }
        [ValidarPermisos]
        public IActionResult _VerDocumento(int Id)
        {
            var d = Context.NovedadesParaULH.Find(Id);
            ViewBag.Id = d.Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeDocumento(int Id)
        {
            var d = Context.NovedadesParaULH.Find(Id);
            return new FileContentResult(d.Binario, "application/pdf");
        }
    }
}