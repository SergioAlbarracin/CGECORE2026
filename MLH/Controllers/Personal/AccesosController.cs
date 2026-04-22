using Commons.Models;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using QRCoder;
using System;
using System.Drawing;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Text;
using DAL.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class AccesosController : BaseController
    {

        public AccesosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }

        [ValidarPermisos]
        public IActionResult AccesosDataTable()
        {
            Personas persona = _common.TraePersona();
            var accesos = Context.Accesos.Where(x => x.Persona.Unidad.Id == persona.Unidad.Id).Select(x => new AccesosDTO {DNI=x.Persona.DNI.ToString(), Id = x.Id, Apellido = x.Persona.Apellido, Nombres = x.Persona.Nombres, Categoria = x.Persona.Categoria.Abreviatura, Estado = x.Estado(), EstadoId = x.EstadoId(), Unidad = x.Persona.Unidad.Abreviatura,FechaHora=x.FechaHora.ToString("dd/MM/yyyy HH:mm"),Puesto=x.Puesto.Nombre,FechaOrden=x.FechaHora.ToString("yyyyMMddHHmmssffff") }).AsQueryable();
            return DataTable(accesos);
        }
        [ValidarPermisos]
        [HttpGet]
        public ActionResult _Create()
        {
            Personas persona = _common.TraePersona();
            @ViewBag.Puestos = Context.Puestos.Where(x=>x.Unidad.Id==persona.Unidad.Id).OrderBy(x=>x.Unidad.Nombre).ThenBy(x=>x.Nombre).Select(g => new SelectListItem() { Text = g.Unidad.Nombre+" - "+g.Nombre, Value = g.Id.ToString() });
            return PartialView();
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Create(Accesos Acceso)
        {
            var puesto = Context.Puestos.Find(Acceso.Puesto.Id);
            Acceso.Puesto = puesto;
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == Acceso.Persona.DNI);
            Acceso.Persona = persona;
            Context.Accesos.Add(Acceso);
            Context.SaveChanges();
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult Delete(int id)
        {
            try
            {
                Accesos Acceso = Context.Accesos.Find(id);
                Context.Accesos.Remove(Acceso);
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception)
            {
                return RedirectToAction("_Edit", id);
            }

        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            Personas persona = _common.TraePersona();
            @ViewBag.Puestos = Context.Puestos.Where(x=>x.Unidad.Id==persona.Unidad.Id).OrderBy(x => x.Unidad.Nombre).ThenBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Unidad.Nombre + " - " + g.Nombre, Value = g.Id.ToString() });
            return PartialView(Context.Accesos.Find(id));
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Edit(Accesos Acceso)
        {
            Accesos m = Context.Accesos.Find(Acceso.Id);
            var puesto = Context.Puestos.Find(Acceso.Puesto.Id);
            m.Puesto = puesto;
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == Acceso.Persona.DNI);
            m.Persona = persona;
            m.FechaHora = Acceso.FechaHora;
            Context.SaveChanges();
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        [HttpGet]
        public async Task<IActionResult> _ConsultaCoordenadas(int id)
        {
            var acceso=await Context.Accesos.FindAsync(id);
            string centro = "lat: " + acceso.Coordenadas.Split(" ")[0] + ", lng: " + acceso.Coordenadas.Split(" ")[1];
            string grafico = "[['Ubicacion Acceso'," + acceso.Coordenadas.Split(" ")[0] + "," + acceso.Coordenadas.Split(" ")[1] + ",1]]";
            ViewBag.Footer1 = "Persona: " +acceso.Persona.Apellido+", "+acceso.Persona.Nombres;
            ViewBag.Footer2 = "Fecha Hora: " +acceso.FechaHora.ToString("dd/MM/yyyy HH:mm:ss");
            ViewBag.Footer3 = "Puesto: " + acceso.Puesto.Unidad.Nombre+" - "+acceso.Puesto.Nombre;
            ViewBag.Series = grafico;
            ViewBag.Centro = centro;
            return PartialView();
        }
        [ValidarPermisos]
        public ActionResult _BuscarPersona(int id)
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == id);
            return PartialView(persona);
        }
    }
}