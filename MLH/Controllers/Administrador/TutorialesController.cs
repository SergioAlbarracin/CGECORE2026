using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Net;
using DAL.Security;
using System.Drawing;
using System;
using System.Net.Http;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using OfficeOpenXml;
using static QRCoder.PayloadGenerator;

namespace MicPersonas20.Controllers
{
    public class TutorialesController : BaseController
    {
        public TutorialesController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            ViewBag.Administrador = _common.TraePersona().EsAdministrador;
            return View();
        }
        [ValidarPermisos]
        public ActionResult Create()
        {
            return PartialView();
        }
        [ValidarPermisos]
        public ActionResult TutorialesDataTable(int PersonalId)
        {
            var admin = _common.TraePersona().EsAdministrador;
            var tutoriales = Context.Tutoriales.OrderByDescending(x => x.Fecha).Select(x => new TutorialesDTO { Id=x.Id,Fecha=x.Fecha,Titulo=x.Titulo,Descripcion=x.Descripcion,Administrador=admin==true?1:0 }).AsQueryable();
            return DataTable(tutoriales);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult Create(Tutoriales tutorial, IFormFile Archivo1)
        {
            if (Archivo1 != null)
            {
                var memoryStream = new MemoryStream();
                Archivo1.CopyTo(memoryStream);
                tutorial.Video = memoryStream.ToArray();
            }
            tutorial.Fecha = DateTime.Now;
            Context.Tutoriales.Add(tutorial);
            Context.SaveChanges();
            return RedirectToAction("Index", "Tutoriales");
        }
        [ValidarPermisos]
        public IActionResult Delete(int id)
        {
            try
            {
                var tutorial = Context.Tutoriales.Find(id);
                Context.Tutoriales.Remove(tutorial);
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception)
            {
                return RedirectToAction("Index", id);
            }
        }
        [ValidarPermisos]
        public ActionResult Update(int id)
        {
            return PartialView(Context.Tutoriales.Where(s => s.Id == id).First());
        }
        [ValidarPermisos]
        [HttpPost]
        public async System.Threading.Tasks.Task<ActionResult> Update(Tutoriales tutorial, IFormFile Archivo1)
        {
            var d = Context.Tutoriales.Where(s => s.Id == tutorial.Id).First();
            d.Titulo = tutorial.Titulo;
            d.Descripcion = tutorial.Descripcion;
            if (Archivo1 != null)
            {
                var memoryStream = new MemoryStream();
                Archivo1.CopyTo(memoryStream);
                d.Video = memoryStream.ToArray();
            }
            Context.SaveChanges();
            return RedirectToAction("Index", "Tutoriales");
        }

        [ValidarPermisos]
        public ActionResult _Video(int Id)
        {
            ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public ActionResult _TraeVideo(int Id)
        {
            var tutorial = Context.Tutoriales.Find(Id);
            return new FileContentResult(tutorial.Video, "video/mp4");
        }
    }
}