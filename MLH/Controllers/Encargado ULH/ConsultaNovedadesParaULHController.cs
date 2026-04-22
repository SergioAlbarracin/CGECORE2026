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
    public class ConsultaNovedadesParaULHController : BaseController
    {
        ApiMicPersonas20 api = new ApiMicPersonas20();
        public ConsultaNovedadesParaULHController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult ConsultaNovedadesParaULHDataTable()
        {
            var novedades = Context.NovedadesParaULH.Where(x=>x.Baja==null).Select(x => new NovedadesParaULHDTO {Id= x.Id,Observaciones=x.Observaciones,FechaHora=x.FechaHora}).OrderByDescending(x => x.FechaHora).AsQueryable();
            return DataTable(novedades);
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