using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System;
using DAL.Security;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class AltasLegajosController : BaseController
    {
        public AltasLegajosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult AltasLegajosDataTable()
        {
            var persona = _common.TraePersona();
            var personas = Context.Personas.Where(x => (x.Unidad.ULH.Id == persona.Unidad.ULH.Id || persona.EsAdministrador==true)).OrderBy(x => x.Apellido).ThenBy(x => x.Nombres).Select(x => new LegajosDTO {NOU=x.NOU.ToString(), Apellido = x.Apellido, Categoria = x.Categoria.Abreviatura, Unidad = x.Unidad.Codigo.ToString()+" - "+x.Unidad.Abreviatura, DNI = x.DNI.ToString(), FechaIngreso=x.FechaIngreso, Id =x.Id, Nombres = x.Nombres });
            return DataTable(personas);
        }
        [ValidarPermisos]
        public IActionResult _Conceptos(int Id)
        {
            var conceptos = Context.PersonasConceptos.Where(x => x.Persona.Id == Id && x.FechaBaja==null).OrderBy(x => x.Conceptos.Codigo).ThenBy(x => x.Conceptos.SubCodigo).ToList();
            ViewBag.PersonaId = Id;
            return PartialView(conceptos);
        }
        [ValidarPermisos]
        public IActionResult _Familiares(int Id)
        {
            var familiares = Context.Familiares.Where(x => x.Persona.Id == Id && x.FechaBaja==null).OrderBy(x => x.Apellido).ThenBy(x => x.Nombres).ToList();
            ViewBag.PersonaId = Id;
            return PartialView(familiares);
        }

        [ValidarPermisos]
        public ActionResult _Create()
        {
            var persona = _common.TraePersona();
            ViewBag.Unidades = Context.Unidades.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Categorias = Context.Categorias.OrderBy(x => x.Abreviatura).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.SucursalesBNA = Context.SucursalesBNA.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString()+" - "+ g.Nombre, Value = g.Id.ToString() });
            ViewBag.Sexos = Context.TiposSexo.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.EstadosCiviles = Context.TiposEstadosCiviles.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.TiposDocumento = Context.TiposDocumento.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            var usuario = new Personas();
            return PartialView(usuario);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Create(Personas usuario)
        {
            var persona = _common.TraePersona();
            var existente = Context.Personas.Count(x => x.DNI == usuario.DNI);
            if (existente > 0)
            {
                AddPageAlerts(PageAlertType.Error, "DNI Ya Existente Debe Editarlo!!!");
                return RedirectToAction("Index", "Legajos");
            }
            if (usuario.Unidad.Id > 0)
            {
                usuario.Unidad = Context.Unidades.Find(usuario.Unidad.Id);
            }
            var categoria = Context.Categorias.Find(usuario.Categoria.Id);
            usuario.Categoria = categoria;
            usuario.UsuarioActualizador = persona;
            usuario.FechaHoraActualizacion = DateTime.Now;
            usuario.EstadoCivil = Context.TiposEstadosCiviles.Find(usuario.EstadoCivil.Id);
            usuario.Sexo = Context.TiposSexo.Find(usuario.Sexo.Id);
            usuario.SucursalBNA = Context.SucursalesBNA.Find(usuario.SucursalBNA.Id);
            usuario.Perfil = Context.Perfiles.Find(2);
            usuario.TipoDocumento = Context.TiposDocumento.Find(usuario.TipoDocumento.Id);
            Context.Personas.Add(usuario);
            Context.SaveChanges();
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Persona Agregada Correctamente!!!");
            return RedirectToAction("Index", "Legajos");
        }
        [ValidarPermisos]
        public ActionResult _Edit(long id)
        {
            var persona = _common.TraePersona();
            var usuario = Context.Personas.Find(id);
            ViewBag.Unidades = Context.Unidades.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString()+" - "+ g.Nombre, Value = g.Id.ToString() });
            ViewBag.Categorias = Context.Categorias.OrderBy(x => x.Abreviatura).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.SucursalesBNA = Context.SucursalesBNA.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + " - " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.Sexos = Context.TiposSexo.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.EstadosCiviles = Context.TiposEstadosCiviles.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.TiposDocumento = Context.TiposDocumento.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(usuario);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Edit(Personas usuario)
        {
            var persona = _common.TraePersona();
            var d = Context.Personas.Find(usuario.Id);
            d.Email = usuario.Email;
            d.Apellido = usuario.Apellido;
            d.DNI = usuario.DNI;
            d.Nombres = usuario.Nombres;
            d.Unidad = Context.Unidades.Find(usuario.Unidad.Id);
            d.Categoria = Context.Categorias.Find(usuario.Categoria.Id);
            d.UsuarioActualizador = persona;
            d.FechaHoraActualizacion = DateTime.Now;
            d.EstadoCivil = Context.TiposEstadosCiviles.Find(usuario.EstadoCivil.Id);
            d.Sexo = Context.TiposSexo.Find(usuario.Sexo.Id);
            d.SucursalBNA = Context.SucursalesBNA.Find(usuario.SucursalBNA.Id);
            d.NumeroTarjetaDebito = usuario.NumeroTarjetaDebito;
            d.CuentaBNA = usuario.CuentaBNA;
            d.CBU = usuario.CBU;
            d.Cuil = usuario.Cuil;
            d.AnosExtras = usuario.AnosExtras;
            d.MesesExtras = usuario.MesesExtras;
            d.TipoDocumento = Context.TiposDocumento.Find(usuario.TipoDocumento.Id);
            d.FechaIngreso = usuario.FechaIngreso;
            Context.Personas.Update(d);
            Context.SaveChanges();
            return RedirectToAction("Index", "Legajos");
        }
        [ValidarPermisos]
        public IActionResult _Delete(Int64 id)
        {
            var persona = _common.TraePersona();
            var legajo = Context.Personas.Find(id);
            legajo.Baja = DateTime.Now;
            legajo.UsuarioActualizador = persona;
            legajo.FechaHoraActualizacion = DateTime.Now;
            Context.Personas.Update(legajo);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Persona Dada De Baja Correctamente!");
            return RedirectToAction(nameof(Index));
        }
        [ValidarPermisos]
        public ActionResult _CreateConcepto(Int64 Id)
        {
            ViewBag.Conceptos = Context.ConceptosHaberes.OrderBy(x => x.Nombre).OrderBy(x=>x.Codigo).ThenBy(x=>x.SubCodigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString()+g.SubCodigo+" - "+ g.Nombre, Value = g.Id.ToString() });
            var concepto = new PersonasConceptos();
            concepto.Persona = Context.Personas.Find(Id);
            concepto.Desde = DateTime.Today.AddDays((DateTime.Today.Day-1) * -1);
            concepto.Hasta = DateTime.Today.AddMonths(1).AddDays(DateTime.Today.Day * -1);
            return PartialView(concepto);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _CreateConcepto(PersonasConceptos concepto)
        {
            var persona = _common.TraePersona();
            concepto.Persona = Context.Personas.Find(concepto.Persona.Id);
            concepto.Conceptos = Context.ConceptosHaberes.Find(concepto.Conceptos.Id);
            concepto.Id = 0;
            concepto.UsuarioActualizador = persona;
            concepto.FechaHoraActualizacion = DateTime.Now;
            Context.PersonasConceptos.Add(concepto);
            Context.SaveChanges();
            return RedirectToAction("Index", "Legajos");
        }
        [ValidarPermisos]
        public ActionResult _EditConcepto(int Id)
        {
            ViewBag.Conceptos = Context.ConceptosHaberes.OrderBy(x => x.Nombre).OrderBy(x => x.Codigo).ThenBy(x => x.SubCodigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + g.SubCodigo + " - " + g.Nombre, Value = g.Id.ToString() });
            var concepto = Context.PersonasConceptos.Find(Id);
            return PartialView(concepto);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _EditConcepto(PersonasConceptos concepto)
        {
            var persona = _common.TraePersona();
            var d = Context.PersonasConceptos.Find(concepto.Id);
            d.Desde = concepto.Desde;
            d.Hasta = concepto.Hasta;
            d.Conceptos = Context.ConceptosHaberes.Find(concepto.Conceptos.Id);
            d.Observaciones = concepto.Observaciones;
            d.UsuarioActualizador = persona;
            d.FechaHoraActualizacion = DateTime.Now;
            d.Valor = concepto.Valor;
            Context.PersonasConceptos.Update(d);
            Context.SaveChanges();
            return RedirectToAction("Index", "Legajos");
        }
        [ValidarPermisos]
        public ActionResult _DeleteConcepto(int Id)
        {
            var persona = _common.TraePersona();
            var d = Context.PersonasConceptos.Find(Id);
            d.Hasta = DateTime.Today.AddDays(DateTime.Today.Day*-1);
            d.FechaBaja = DateTime.Now;
            d.UsuarioActualizador = persona;
            d.FechaHoraActualizacion = DateTime.Now;
            Context.PersonasConceptos.Update(d);
            Context.SaveChanges();
            return RedirectToAction("Index", "Legajos");
        }
        [ValidarPermisos]
        public ActionResult _CreateFamiliar(Int64 Id)
        {
            ViewBag.Parentescos = Context.Parentescos.OrderBy(x => x.Nombre).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text =  g.Nombre, Value = g.Id.ToString() });
            var familiar = new Familiares();
            familiar.Persona = Context.Personas.Find(Id);
            return PartialView(familiar);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _CreateFamiliar(Familiares familiar)
        {
            var persona = _common.TraePersona();
            familiar.Persona = Context.Personas.Find(familiar.Persona.Id);
            familiar.Parentesco = Context.Parentescos.Find(familiar.Parentesco.Id);
            familiar.Id = 0;
            familiar.UsuarioActualizador = persona;
            familiar.FechaHoraActualizacion = DateTime.Now;
            Context.Familiares.Add(familiar);
            Context.SaveChanges();
            return RedirectToAction("Index", "Legajos");
        }
        [ValidarPermisos]
        public ActionResult _EditFamiliar(int Id)
        {
            ViewBag.Parentescos = Context.Parentescos.OrderBy(x => x.Nombre).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text =  g.Nombre, Value = g.Id.ToString() });
            var familiar = Context.Familiares.Find(Id);
            return PartialView(familiar);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _EditFamiliar(Familiares familiar)
        {
            var persona = _common.TraePersona();
            var d = Context.Familiares.Find(familiar.Id);
            d.Apellido = familiar.Apellido;
            d.Cuil = familiar.Cuil;
            d.Discapacidad = familiar.Discapacidad;
            d.FechaCasamiento=familiar.FechaCasamiento;
            d.FechaNacimiento = familiar.FechaNacimiento;
            d.Nombres = familiar.Nombres;
            d.NumeroDocumento = familiar.NumeroDocumento;
            d.Parentesco = Context.Parentescos.Find(familiar.Parentesco.Id);
            d.UsuarioActualizador = persona;
            d.FechaHoraActualizacion = DateTime.Now;
            Context.Familiares.Update(d);
            Context.SaveChanges();
            return RedirectToAction("Index", "Legajos");
        }
        [ValidarPermisos]
        public ActionResult _DeleteFamiliar(int Id)
        {
            var persona = _common.TraePersona();
            var d = Context.Familiares.Find(Id);
            d.FechaBaja = DateTime.Now;           
            d.UsuarioActualizador = persona;
            d.FechaHoraActualizacion = DateTime.Now;
            Context.Familiares.Update(d);
            Context.SaveChanges();
            return RedirectToAction("Index", "Legajos");
        }
    }
}