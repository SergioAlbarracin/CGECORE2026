using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System;
using DAL.Security;
using System.IO;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class AlquileresController : BaseController
    {
        public AlquileresController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult ContratosDataTable()
        {
            var persona = _common.TraePersona();
            var contratos = Context.ContratosAlquiler.Where(x => (x.Persona.Unidad.ULH.Id == persona.Unidad.ULH.Id || persona.EsAdministrador==true)).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new ContratosDTO {NOU=x.Persona.NOU.ToString(), Apellido = x.Persona.Apellido, Categoria = x.Persona.Categoria.Abreviatura, Unidad = x.Persona.Unidad.Codigo.ToString()+" - "+x.Persona.Unidad.Abreviatura, DNI = x.Persona.DNI.ToString(), Fecha=x.Fecha, Id =x.Id, Nombres = x.Persona.Nombres,Locador=x.Locatario,Direccion=x.Direccion,Estado=x.Hasta>=DateTime.Today?"Vigente":"Finalizado",EstadoId=x.Hasta>=DateTime.Today?1:2 });
            return DataTable(contratos);
        }
        [ValidarPermisos]
        public ActionResult _Recibos(int id)
        {
            ViewBag.ContratoId = id;
            return PartialView();
        }
        public IActionResult RecibosDataTable(int Id)
        {
            var recibos = Context.RecibosAlquiler.Where(x => x.Contrato.Id == Id && x.Baja==null).OrderBy(x => x.Periodo).Select(x => new RecibosAlquilerDTO { Id=x.Id,Periodo=x.Periodo.Nombre,Importe=x.Importe,Estado=x.Pagado==null?"Ingresado":x.Periodo.FechaEmisionRecibo==null?"En Proceso de Liquidacion":"Pagado",EstadoId=x.Pagado==null?1:2,ImporteComprobante=x.ImporteComprobante,ImporteMaximo=x.ImporteMaximo }); ;
            ViewBag.PersonaId = Id;
            return DataTable(recibos);
        }

        [ValidarPermisos]
        public ActionResult _Create()
        {
            ViewBag.Niveles = Context.NivelesAlquileres.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView();
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Create(ContratosAlquiler contratonuevo, Int64 PersonaId, IFormFile Resolucion, IFormFile MensajeMilitar, IFormFile Contrato)
        {
            contratonuevo.Persona = Context.Personas.Find(PersonaId);
            contratonuevo.Nivel = Context.NivelesAlquileres.Find(contratonuevo.Nivel.Id);
            contratonuevo.Fecha = DateTime.Today;
            if (MensajeMilitar != null)
            {
                var memoryStream = new MemoryStream();
                MensajeMilitar.CopyTo(memoryStream);
                contratonuevo.MensajeMilitar = memoryStream.ToArray();
            }
            if (Contrato != null)
            {
                var memoryStream = new MemoryStream();
                Contrato.CopyTo(memoryStream);
                contratonuevo.Contrato = memoryStream.ToArray();
            }
            Context.ContratosAlquiler.Add(contratonuevo);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Contrato Agregado Correctamente!!!");
            return RedirectToAction("Index", "Alquileres");
        }
        [ValidarPermisos]
        public ActionResult _Edit(int Id)
        {
            var contrato = Context.ContratosAlquiler.Find(Id);
            ViewBag.Niveles = Context.NivelesAlquileres.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(contrato);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Edit(ContratosAlquiler contratoeditado,Int64 PersonaId, IFormFile Resolucion, IFormFile MensajeMilitar, IFormFile Contrato)
        {
            var d = Context.ContratosAlquiler.Find(contratoeditado.Id);
            d.Persona = Context.Personas.Find(PersonaId);
            d.Nivel = Context.NivelesAlquileres.Find(contratoeditado.Nivel.Id);
            d.CUIT = contratoeditado.CUIT;
            d.Desde = contratoeditado.Desde;
            d.Fecha = contratoeditado.Fecha;
            d.Hasta = contratoeditado.Hasta;
            d.Direccion = contratoeditado.Direccion;
            d.Locatario = contratoeditado.Locatario;
            d.MensajeMilitarDesde = contratoeditado.MensajeMilitarDesde;
            d.MensajeMilitarHasta = contratoeditado.MensajeMilitarHasta;
            d.NumeroMensajeMilitar = contratoeditado.NumeroMensajeMilitar;
            d.ValorMensual = contratoeditado.ValorMensual;
            if (MensajeMilitar != null)
            {
                var memoryStream = new MemoryStream();
                MensajeMilitar.CopyTo(memoryStream);
                d.MensajeMilitar = memoryStream.ToArray();
            }
            if (Contrato != null)
            {
                var memoryStream = new MemoryStream();
                Contrato.CopyTo(memoryStream);
                d.Contrato = memoryStream.ToArray();
            }
            Context.ContratosAlquiler.Update(d);
            Context.SaveChanges();
            return RedirectToAction("Index", "Alquileres");
        }
        [ValidarPermisos]
        public IActionResult _Delete(Int64 id)
        {
            var contrato = Context.ContratosAlquiler.Find(id);
            contrato.Baja = DateTime.Now;
            Context.ContratosAlquiler.Update(contrato);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Contrato Dada De Baja Correctamente!");
            return RedirectToAction(nameof(Index));
        }
        [ValidarPermisos]
        public ActionResult _CreateRecibo(int Id)
        {
            ViewBag.Niveles = Context.NivelesAlquileres.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Periodos = Context.LiquidacionesMensuales.Where(x=> !Context.RecibosAlquiler.Any(z=>z.Contrato.Id==Id && z.Periodo.Periodo==x.Periodo)).OrderBy(x => x.Periodo).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            var recibo = new RecibosAlquiler();
            var contrato = Context.ContratosAlquiler.Find(Id);
            recibo.Contrato = contrato;
            recibo.Nivel = contrato.Nivel;
            return PartialView(recibo);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _CreateRecibo(RecibosAlquiler recibonuevo, IFormFile Recibo)
        {
            recibonuevo.Contrato=Context.ContratosAlquiler.Find(recibonuevo.Contrato.Id);
            recibonuevo.Nivel = Context.NivelesAlquileres.Find(recibonuevo.Nivel.Id);
            recibonuevo.Periodo = Context.LiquidacionesMensuales.Find(recibonuevo.Periodo.Id);
            if (Recibo != null)
            {
                var memoryStream = new MemoryStream();
                Recibo.CopyTo(memoryStream);
                recibonuevo.Recibo = memoryStream.ToArray();
            }
            recibonuevo.Id = 0;
            var tope = Context.EscalasAlquileres.FirstOrDefault(x => x.Grado.Id == recibonuevo.Contrato.Persona.Categoria.Id && x.Desde <= recibonuevo.Periodo.Periodo && x.Hasta >= recibonuevo.Periodo.Periodo && x.Nivel.Id == recibonuevo.Nivel.Id && x.Zona.Id == recibonuevo.Contrato.Persona.Unidad.Zona.Id);
            recibonuevo.Importe = recibonuevo.ImporteComprobante;
            if (tope!=null)
            {
                recibonuevo.ImporteMaximo = tope.ImporteTope;
                if (tope.ImporteTope<recibonuevo.ImporteComprobante)
                {
                    recibonuevo.Importe = tope.ImporteTope;                                    
                }
            }
            Context.RecibosAlquiler.Add(recibonuevo);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Recibo Agregado Correctamente!!!");
            return RedirectToAction("Index", "Alquileres");
        }
        [ValidarPermisos]
        public ActionResult _EditRecibo(int Id)
        {
            ViewBag.Conceptos = Context.ConceptosHaberes.OrderBy(x => x.Nombre).OrderBy(x => x.Codigo).ThenBy(x => x.SubCodigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + g.SubCodigo + " - " + g.Nombre, Value = g.Id.ToString() });
            var concepto = Context.PersonasConceptos.Find(Id);
            return PartialView(concepto);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _EditRecibo(PersonasConceptos concepto)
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
        public ActionResult _DeleteRecibo(int Id)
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
        [HttpPost]
        public JsonResult BuscarPersonas(string Persona)
        {
            string apellido = "";
            string nombres = "";
            int DNI = 0;
            Int32.TryParse(Persona.Trim(), out DNI);
            if (DNI == 0)
            {
                if (Persona.Contains(","))
                {
                    apellido = Persona.Split(',')[0].Trim();
                    nombres = Persona.Split(',')[1].Trim();
                }
                else
                {
                    apellido = Persona;
                    nombres = "";
                }
                var personas = Context.Personas.Where(x => x.Apellido.Contains(apellido) && x.Nombres.Contains(nombres)).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()}",
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
            else
            {
                var personas = Context.Personas.Where(x => x.DNI == DNI).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()}",
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }
    }
}