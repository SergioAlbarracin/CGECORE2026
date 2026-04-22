using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class PreguntasFrecuentesController : BaseController
    {
        public PreguntasFrecuentesController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index(int Id)
        {
            @ViewBag.Rubro1Nombre = Context.RubrosPreguntas.Find(1).Nombre;
            @ViewBag.Rubro1Total = Context.PreguntasFrecuentes.Count(x => x.Rubro.Id == 1);
            @ViewBag.Rubro1Nuevas = Context.PreguntasFrecuentes.Count(x => x.Rubro.Id == 1 && x.FechaHora.AddDays(30)>DateTime.Today);
            @ViewBag.Rubro2Nombre = Context.RubrosPreguntas.Find(2).Nombre;
            @ViewBag.Rubro2Total = Context.PreguntasFrecuentes.Count(x => x.Rubro.Id == 2);
            @ViewBag.Rubro2Nuevas = Context.PreguntasFrecuentes.Count(x => x.Rubro.Id == 2 && x.FechaHora.AddDays(30) > DateTime.Today);
            @ViewBag.Rubro3Nombre = Context.RubrosPreguntas.Find(3).Nombre;
            @ViewBag.Rubro3Total = Context.PreguntasFrecuentes.Count(x => x.Rubro.Id == 3);
            @ViewBag.Rubro3Nuevas = Context.PreguntasFrecuentes.Count(x => x.Rubro.Id == 3 && x.FechaHora.AddDays(30) > DateTime.Today);
            @ViewBag.Rubro4Nombre = Context.RubrosPreguntas.Find(4).Nombre;
            @ViewBag.Rubro4Total = Context.PreguntasFrecuentes.Count(x => x.Rubro.Id == 4);
            @ViewBag.Rubro4Nuevas = Context.PreguntasFrecuentes.Count(x => x.Rubro.Id == 4 && x.FechaHora.AddDays(30) > DateTime.Today);
            if (Id > 0)
            {
                var rubro = Context.RubrosPreguntas.Find(Id);
                ViewBag.RubroId = Id;
                ViewBag.RubroNombre = rubro.Nombre;
            }
            else
            {
                ViewBag.RubroId = Id;
                ViewBag.RubroNombre = "Todos Los Rubros";
            }

            ViewBag.EsAdministrador = _common.TraePersona().EsAdministrador;
            return View();
        }
        [ValidarPermisos]
        public IActionResult PreguntasFrecuentesDataTable(int RubroId)
        {
            int esadministrador = 0;
            if (_common.TraePersona().EsAdministrador==true)
            {
                esadministrador = 1;
            }
            var preguntas = Context.PreguntasFrecuentes.Where(x => x.Rubro.Id == RubroId || RubroId==0).OrderBy(x => x.Rubro.Nombre).ThenBy(x => x.Orden).Select(x=> new PreguntasFrecuentesDTO {Id=x.Id,Pregunta=x.Pregunta,Respuesta=x.Respuesta,FechaHora=x.FechaHora,Rubro=x.Rubro.Nombre,EsAdministrador=esadministrador,Orden=x.Orden,ConBinario=x.Binario==null? false:true }).AsQueryable();
            return DataTable(preguntas);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            if (_common.TraePersona().EsAdministrador==true)
            {
                return RedirectToAction("Index");
            }
            ViewBag.Rubros = Context.RubrosPreguntas.Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
                return PartialView();
        }
        [ValidarPermisos]
        public ActionResult _DescargaBinario(int Id)
        {
            var pregunta=Context.PreguntasFrecuentes.Find(Id);
            return new FileContentResult(pregunta.Binario, "application/pdf");
        }

        [ValidarPermisos]
        [HttpPost]
        public async System.Threading.Tasks.Task<ActionResult> _Create(PreguntasFrecuentes preguntafrecuente, IFormFile file)
        {
            if (_common.TraePersona().EsAdministrador==true)
            {
                return RedirectToAction("Index");
            }
            var rubro = Context.RubrosPreguntas.Find(preguntafrecuente.Rubro.Id);
            preguntafrecuente.Rubro = rubro;
            preguntafrecuente.FechaHora = DateTime.Now;
            if (file != null)
            {
                if (file.FileName.ToUpper().Contains(".PDF"))
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await file.CopyToAsync(memoryStream);
                        preguntafrecuente.Binario = memoryStream.ToArray();
                    }
                }
                else
                {
                    AddPageAlerts(PageAlertType.Error, "Debe Subir Un Archivo tipo PDF!!!");
                    return RedirectToAction("Index");
                }
            }
            Context.PreguntasFrecuentes.Add(preguntafrecuente);
            Context.SaveChanges();
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            if (_common.TraePersona().EsAdministrador==false)
            {
                return RedirectToAction("Index");
            }
                ViewBag.Rubros = Context.RubrosPreguntas.Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
                return PartialView(Context.PreguntasFrecuentes.Find(id));
        }
        [ValidarPermisos]
        [HttpPost]
        public async System.Threading.Tasks.Task<ActionResult> _Edit(PreguntasFrecuentes preguntafrecuente, IFormFile file)
        {
            if (common.TraeUsuario(User.Identity.Name,Context).EsAdministrador != true)
            {
                return RedirectToAction("Index");
            }
            var d = Context.PreguntasFrecuentes.Find(preguntafrecuente.Id);
            var rubro = Context.RubrosPreguntas.Find(preguntafrecuente.Rubro.Id);

            d.FechaHora = DateTime.Now;
            d.Pregunta = preguntafrecuente.Pregunta;
            d.Respuesta = preguntafrecuente.Respuesta;
            d.Rubro = rubro;
            d.Orden = preguntafrecuente.Orden;
            if (file != null)
            {
                if (file.FileName.ToUpper().Contains(".PDF"))
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await file.CopyToAsync(memoryStream);
                        d.Binario = memoryStream.ToArray();
                    }
                }
                else
                {
                    AddPageAlerts(PageAlertType.Error, "Debe Subir Un Archivo tipo PDF!!!");
                    return RedirectToAction("Index");
                }
            }
            Context.PreguntasFrecuentes.Update(d);
            Context.SaveChanges();
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            var pregunta = Context.PreguntasFrecuentes.Find(id);
            Context.PreguntasFrecuentes.Remove(pregunta);
            Context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}