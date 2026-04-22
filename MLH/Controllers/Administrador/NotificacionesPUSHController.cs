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
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class NotificacionesPUSHController : BaseController
    {
        public NotificacionesPUSHController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public static Stream GetImageStreamFromUrl(string url)
        {
            HttpWebRequest httpWebRequest = (HttpWebRequest)HttpWebRequest.Create(url);
            HttpWebResponse httpWebReponse = (HttpWebResponse)httpWebRequest.GetResponse();
            Stream stream = httpWebReponse.GetResponseStream();
            return stream;
        }
        [ValidarPermisos]
        public ActionResult Create()
        {
            ViewBag.Colores = Context.Colores.Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView();
        }
        [ValidarPermisos]
        public ActionResult NovedadesDataTable(int PersonalId)
        {
            var novedades = Context.Novedades.OrderByDescending(x => x.FechaHora).Select(x => new NovedadesDTO { Id=x.Id,Fecha=x.FechaHora,Titulo=x.Titulo }).AsQueryable();
            return DataTable(novedades);
        }
        [ValidarPermisos]
        [HttpPost]
        public async System.Threading.Tasks.Task<ActionResult> Create(Novedades novedad, int colorId, IFormFile imagen)
        {
            Colores color = await Context.Colores.FindAsync(colorId);
            novedad.FechaHora = DateTime.Now;
            if (color == null) return NotFound();
            novedad.Color = color;
            if (imagen != null)
            {
                if (!imagen.FileName.ToUpper().Contains(".JP") && !imagen.FileName.ToUpper().Contains(".PNG") && !imagen.FileName.ToUpper().Contains(".TI"))
                {
                    AddPageAlerts(PageAlertType.Error, "El Seleccionado debe Ser Un Archivo de Imagen JPEG, PNG o TIFF!!!");
                    return RedirectToAction(nameof(Index));
                }
                var memoryStream = new MemoryStream();
                imagen.CopyTo(memoryStream);
                novedad.Imagen = memoryStream.ToArray();
                novedad.Imagen = common.imageaByte(common.resizeImage(common.ByteaImage(novedad.Imagen), new Size(300, 300)));
            }
            Context.Novedades.Add(novedad);
            Context.SaveChanges();
            return RedirectToAction("Index", "Novedades");
        }
        [ValidarPermisos]
        public IActionResult Delete(int id)
        {
            try
            {
                Novedades novedad = Context.Novedades.Where(s => s.Id == id).First();
                Context.Novedades.Remove(novedad);
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception)
            {
                return RedirectToAction("Update", id);
            }
        }
        [ValidarPermisos]
        public ActionResult Update(int id)
        {
            ViewBag.Colores = Context.Colores.Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(Context.Novedades.Where(s => s.Id == id).First());
        }
        [ValidarPermisos]
        [HttpPost]
        public async System.Threading.Tasks.Task<ActionResult> Update(Novedades novedad, int colorId, IFormFile imagen)
        {
            Colores color = await Context.Colores.FindAsync(colorId);
            if (color == null) return NotFound();
            novedad.Color = color;
            Novedades d = Context.Novedades.Where(s => s.Id == novedad.Id).First();
            d.Titulo = novedad.Titulo;
            d.Texto = novedad.Texto;
            d.FechaHora = novedad.FechaHora;
            d.Color = color;
            if (imagen != null)
            {
                if (!imagen.FileName.ToUpper().Contains(".JP") && !imagen.FileName.ToUpper().Contains(".PNG") && !imagen.FileName.ToUpper().Contains(".TI"))
                {
                    AddPageAlerts(PageAlertType.Error, "El Seleccionado debe Ser Un Archivo de Imagen JPEG, PNG o TIFF!!!");
                    return RedirectToAction(nameof(Index));
                }
                var memoryStream = new MemoryStream();
                imagen.CopyTo(memoryStream);
                d.Imagen = memoryStream.ToArray();
                d.Imagen = common.imageaByte(common.resizeImage(common.ByteaImage(d.Imagen), new Size(300, 300)));
            }
            Context.SaveChanges();
            return RedirectToAction("Index", "Novedades");
        }
        [ValidarPermisos]
        [HttpGet]
        public async Task<IActionResult> _CambiarImagen(int id)
        {
            var Novedad = await Context.Novedades.FindAsync(id);

            if (Novedad == null) return NotFound();

            return PartialView(Novedad);
        }
        [ValidarPermisos]
        [HttpPost]
        public async Task<IActionResult> _CambiarImagen(IFormFile file, int id)
        {
            var Novedad = await Context.Novedades.FindAsync(id);

            if (Novedad == null) return NotFound();

            using (var memoryStream = new MemoryStream())
            {
                await file.CopyToAsync(memoryStream);
                Novedad.Imagen=memoryStream.ToArray();
                await Context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}