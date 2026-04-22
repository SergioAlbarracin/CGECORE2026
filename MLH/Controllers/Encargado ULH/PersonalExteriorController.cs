using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System;
using DAL.Security;
using Microsoft.AspNetCore.Identity;
using System.IO;
using OfficeOpenXml;

namespace MicPersonas20.Controllers
{
    public class PersonalExteriorController : BaseController
    {
        public PersonalExteriorController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && (x.Tipo.Principal == true || x.Tipo.Id==2)).OrderByDescending(x => x.Periodo).Where(x => x.FechaGeneraPlanillas != null).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Filtro = 0;
            return View();
        }
        [ValidarPermisos]
        public IActionResult LegajosDataTable(int FiltroId)
        {
            var persona = _common.TraePersona();
            if (FiltroId==1)
            {
                var personas = Context.Personas.Where(x => x.NOU > 0 && FiltroId == 0 || x.Exterior.FirstOrDefault(z => z.Desde.Date <= DateTime.Today && z.Hasta.Date >= DateTime.Today) == null).OrderBy(x => x.Apellido).ThenBy(x => x.Nombres).Select(x => new LegajosExteriorDTO { NOU = x.NOU.ToString(), Apellido = x.Apellido, Categoria = x.Categoria.Abreviatura, DNI = x.DNI.ToString(), PersonaId = x.Id, Nombres = x.Nombres,Pais="",Porcentaje=0,Desde=null,Hasta=null,Id=0,DesdeME=null,HastaME=null });
                return DataTable(personas);
            }
            else
            {
                var personas = Context.PersonasExterior.Where(x=>x.FechaBaja==null).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new LegajosExteriorDTO { NOU = x.Persona.NOU.ToString(), Apellido = x.Persona.Apellido, Categoria = x.Persona.Categoria.Abreviatura, Pais = x.Pais.Nombre, DNI = x.Persona.DNI.ToString(), Desde = x.Desde, PersonaId = x.Persona.Id, Nombres = x.Persona.Nombres,Hasta=x.Hasta,Id=x.Id,DesdeME=x.IniciaHaberesMonedaExtranjera,HastaME=x.FinalizaHaberesMonedaExtranjera }); 
                return DataTable(personas);
            }
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            ViewBag.Paises = Context.Paises.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Destinos = Context.DestinosSalariosFamiliares.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Categorias = Context.Categorias.Where(x=>x.Escalafon.Militar==true).OrderBy(x => x.CodigoCGE).Select(g => new SelectListItem() { Text = g.CodigoCGE+" - "+g.Nombre, Value = g.Id.ToString() });
            ViewBag.TipoPais = Context.TipoPais.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.GastosRepresentacion = Context.TiposGastosRepresentacion.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView();
        }
        [HttpPost]
        [ValidarPermisos]
        public ActionResult _Create(PersonasExterior personaexterior,Int64 PersonaId)
        {
            personaexterior.Persona=Context.Personas.Find(PersonaId);
            if (personaexterior.Persona==null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar Una Persona!!!");
                return RedirectToAction("Index", "PersonalExterior");
            }
            personaexterior.Pais = Context.Paises.Find(personaexterior.Pais.Id);
            personaexterior.Destino = Context.DestinosSalariosFamiliares.Find(personaexterior.Destino.Id);
            personaexterior.CategoriaExterior=Context.Categorias.Find(personaexterior.CategoriaExterior.Id);
            personaexterior.TipoPais = Context.TipoPais.Find(personaexterior.TipoPais.Id);
            personaexterior.GastosRepresentacion = Context.TiposGastosRepresentacion.Find(personaexterior.GastosRepresentacion.Id);
            Context.PersonasExterior.Add(personaexterior);
            var evento = new PersonasEventos();
            evento.Aprobado = DateTime.Now;
            evento.Autorizable = false;
            evento.Descripcion = "Agrega Exterior: " + personaexterior.Pais.Nombre + " - Destino: " + personaexterior.Destino + " - Categoria: " + personaexterior.CategoriaExterior.Nombre + " - Tipo Pais: " + personaexterior.TipoPais.Nombre+" - Del: "+personaexterior.Desde.ToString("dd/MM/yyyy")+" - Al: "+personaexterior.Hasta.ToString("dd/MM/yyyy");
            evento.FechaHora = DateTime.Now;
            evento.Liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            evento.Persona = personaexterior.Persona;
            evento.Tipo = Context.TiposEventos.Find(14);
            evento.Usuario = _common.TraePersona();
            evento.UsuarioAprobador = evento.Usuario;
            Context.PersonasEventos.Add(evento);
            AddPageAlerts(PageAlertType.Success, "Registro Exterior Agregado Correctamente!!!");
            Context.SaveChanges();
            return RedirectToAction("Index", "PersonalExterior");
        }
        [ValidarPermisos]
        public IActionResult _Eventos(int Id)
        {
            var personaexterior=Context.PersonasExterior.Find(Id);
            var eventos = Context.PersonasEventos.Where(x => x.Persona.Id == personaexterior.Persona.Id && x.FechaBaja == null).OrderByDescending(x => x.FechaHora).Select(x => new PersonasEventosDTO { Aprobador = x.Aprobado == null ? "" : (x.UsuarioAprobador.Apellido + ", " + x.UsuarioAprobador.Nombres), Descripcion = x.Descripcion, Estado = x.Estado(), FechaHora = x.FechaHora.ToString("dd/MM/yyyy HH:mm"), Id = x.Id, Solicitante = x.Usuario.Apellido + ", " + x.Usuario.Nombres, Tipo = x.Tipo.Nombre, ConDocumento = x.DocumentoRespaldatorio == null ? false : true }).ToList();
            ViewBag.PersonaId = Id;
            ViewBag.PersonaModifica = personaexterior.Persona.Apellido + ", " + personaexterior.Persona.Nombres;
            return PartialView(eventos);
        }

        [ValidarPermisos]
        public ActionResult _Edit(int Id)
        {
            var personaexterior = Context.PersonasExterior.Find(Id);
            ViewBag.Paises = Context.Paises.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Destinos = Context.DestinosSalariosFamiliares.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Categorias = Context.Categorias.Where(x => x.Escalafon.Militar == true).OrderBy(x => x.CodigoCGE).Select(g => new SelectListItem() { Text = g.CodigoCGE + " - " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.TipoPais = Context.TipoPais.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.GastosRepresentacion = Context.TiposGastosRepresentacion.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(personaexterior);
        }
        [HttpPost]
        [ValidarPermisos]
        public ActionResult _Edit(PersonasExterior personaexterior)
        {
            var d = Context.PersonasExterior.Find(personaexterior.Id);
            string texto = "";
            if (d.Pais.Id!=personaexterior.Pais.Id)
            {
              texto+=  "Pais Anterior: " + d.Pais.Nombre + " Nuevo: " + Context.Paises.Find(personaexterior.Pais.Id).Nombre+ " - ";
            }
            d.Pais = Context.Paises.Find(personaexterior.Pais.Id);
            if (d.Destino.Id != personaexterior.Destino.Id)
            {
                texto += "Destino Anterior: " + d.Destino.Nombre + " Nuevo: " + Context.DestinosSalariosFamiliares.Find(personaexterior.Destino.Id).Nombre + " - ";
            }
            d.Destino = Context.DestinosSalariosFamiliares.Find(personaexterior.Destino.Id);
            if (d.CategoriaExterior.Id != personaexterior.CategoriaExterior.Id)
            {
                texto += "Categoria Anterior: " + d.CategoriaExterior.Nombre + " Nuevo: " + Context.Categorias.Find(personaexterior.CategoriaExterior.Id).Nombre + " - ";
            }
            d.CategoriaExterior = Context.Categorias.Find(personaexterior.CategoriaExterior.Id);
            if (d.TipoPais.Id != personaexterior.TipoPais.Id)
            {
                texto += "Tipo Pais Anterior: " + d.TipoPais.Nombre + " Nuevo: " + Context.TipoPais.Find(personaexterior.TipoPais.Id).Nombre + " - ";
            }
            d.TipoPais = Context.TipoPais.Find(personaexterior.TipoPais.Id);
            if (d.Desde != personaexterior.Desde)
            {
                texto += "Desde Anterior: " + d.Desde.ToString("dd/MM/yyyy") + " Nuevo: " + personaexterior.Desde.ToString("dd/MM/yyyy") + " - ";
            }
            d.Desde = personaexterior.Desde;
            if (d.Desde != personaexterior.Desde)
            {
                texto += "Hasta Anterior: " + d.Hasta.ToString("dd/MM/yyyy") + " Nuevo: " + personaexterior.Hasta.ToString("dd/MM/yyyy") + " - ";
            }
            d.Hasta = personaexterior.Hasta;
            if (d.NumeroResolucion != personaexterior.NumeroResolucion)
            {
                texto += "Numero Resolucion Anterior: " + d.NumeroResolucion.ToString() + " Nuevo: " + personaexterior.NumeroResolucion.ToString() + " - ";
            }
            d.NumeroResolucion = personaexterior.NumeroResolucion;
            if (d.PorcentajeMonedaExtranjera != personaexterior.PorcentajeMonedaExtranjera)
            {
                texto += "Porcentaje ME Anterior: " + d.PorcentajeMonedaExtranjera.ToString() + " Nuevo: " + personaexterior.PorcentajeMonedaExtranjera.ToString() + " - ";
            }
            d.PorcentajeMonedaExtranjera = personaexterior.PorcentajeMonedaExtranjera;
            if (d.GastosRepresentacion != personaexterior.GastosRepresentacion)
            {
                texto += "Gestos Representacion Anterior: " + d.GastosRepresentacion.ToString() + " Nuevo: " + personaexterior.GastosRepresentacion.ToString() + " - ";
            }
            d.GastosRepresentacion = Context.TiposGastosRepresentacion.Find(personaexterior.GastosRepresentacion.Id);
            if (d.Conyuge != personaexterior.Conyuge)
            {
                texto += "Conyuge Anterior: " + d.Conyuge.ToString() + " Nuevo: " + personaexterior.Conyuge.ToString() + " - ";
            }
            d.Conyuge = personaexterior.Conyuge;
            if (d.Hijo != personaexterior.Hijo)
            {
                texto += "Hijo Anterior: " + d.Hijo.ToString() + " Nuevo: " + personaexterior.Hijo.ToString() + " - ";
            }
            d.Hijo = personaexterior.Hijo;
            if (d.HijoDiscapacitado != personaexterior.HijoDiscapacitado)
            {
                texto += "Hijo Discapacitado Anterior: " + d.HijoDiscapacitado.ToString() + " Nuevo: " + personaexterior.HijoDiscapacitado.ToString() + " - ";
            }
            d.HijoDiscapacitado = personaexterior.HijoDiscapacitado;
            if (d.Adopcion != personaexterior.Adopcion)
            {
                texto += "Adopcion Anterior: " + d.Adopcion.ToString() + " Nuevo: " + personaexterior.Adopcion.ToString() + " - ";
            }
            d.Adopcion = personaexterior.Adopcion;
            if (d.EscolaridadPrimaria != personaexterior.EscolaridadPrimaria)
            {
                texto += "Escolariad Primaria Anterior: " + d.EscolaridadPrimaria.ToString() + " Nuevo: " + personaexterior.EscolaridadPrimaria.ToString() + " - ";
            }
            d.EscolaridadPrimaria = personaexterior.EscolaridadPrimaria;
            if (d.EscolaridadPreliminar != personaexterior.EscolaridadPreliminar)
            {
                texto += "Escolariad Preliminar Anterior: " + d.EscolaridadPreliminar.ToString() + " Nuevo: " + personaexterior.EscolaridadPreliminar.ToString() + " - ";
            }
            d.EscolaridadPreliminar = personaexterior.EscolaridadPreliminar;
            if (d.EscolaridadMediaSuperior != personaexterior.EscolaridadMediaSuperior)
            {
                texto += "Escolariad Media Superior Anterior: " + d.EscolaridadMediaSuperior.ToString() + " Nuevo: " + personaexterior.EscolaridadMediaSuperior.ToString() + " - ";
            }
            d.EscolaridadMediaSuperior = personaexterior.EscolaridadMediaSuperior;
            if (d.Prenatal != personaexterior.Prenatal)
            {
                texto += "Prenatal Anterior: " + d.Prenatal.ToString() + " Nuevo: " + personaexterior.Prenatal.ToString() + " - ";
            }
            d.Prenatal = personaexterior.Prenatal;
            if (d.HastaGanancias != personaexterior.HastaGanancias)
            {
                texto += "Hasta Ganancias Anterior: " + Convert.ToDateTime(d.HastaGanancias).ToString("dd/MM/yyyy") + " Nuevo: " + Convert.ToDateTime(personaexterior.Hasta).ToString("dd/MM/yyyy") + " - ";
            }
            d.HastaGanancias = personaexterior.HastaGanancias;
            if (d.AyudaEscolar != personaexterior.AyudaEscolar)
            {
                texto += "Ayuda Escolar Anterior: " + d.AyudaEscolar.ToString() + " Nuevo: " + personaexterior.AyudaEscolar.ToString() + " - ";
            }
            d.AyudaEscolar = personaexterior.AyudaEscolar;
            if (d.Matrimonio != personaexterior.Matrimonio)
            {
                texto += "Matrimonio Anterior: " + d.Matrimonio.ToString() + " Nuevo: " + personaexterior.Matrimonio.ToString() + " - ";
            }
            d.Matrimonio = personaexterior.Matrimonio;
            if (d.Nacimiento != personaexterior.Nacimiento)
            {
                texto += "Nacimiento Anterior: " + d.Nacimiento.ToString() + " Nuevo: " + personaexterior.Nacimiento.ToString() + " - ";
            }
            d.Nacimiento = personaexterior.Nacimiento;
            if (d.NoLiquidaCALDE != personaexterior.NoLiquidaCALDE)
            {
                texto += "Liquida Calde Anterior: " + (d.NoLiquidaCALDE==false?"NO":"SI") + " Nuevo: " + (personaexterior.NoLiquidaCALDE==false?"NO":"SI") + " - ";
            }
            d.NoLiquidaCALDE = personaexterior.NoLiquidaCALDE;
            if (d.NoLiquidaExterior != personaexterior.NoLiquidaCALDE)
            {
                texto += "Liquida Exterior Anterior: " + (d.NoLiquidaExterior == false ? "NO" : "SI") + " Nuevo: " + (personaexterior.NoLiquidaExterior == false ? "NO" : "SI") + " - ";
            }
            d.NoLiquidaExterior = personaexterior.NoLiquidaExterior;
            if (d.IniciaHaberesMonedaExtranjera != personaexterior.IniciaHaberesMonedaExtranjera)
            {
                texto += "Inicio ME Anterior: " + Convert.ToDateTime(d.IniciaHaberesMonedaExtranjera).ToString("dd/MM/yyyy") + " Nuevo: " + Convert.ToDateTime(personaexterior.IniciaHaberesMonedaExtranjera).ToString("dd/MM/yyyy") + " - ";
            }
            d.IniciaHaberesMonedaExtranjera = personaexterior.IniciaHaberesMonedaExtranjera;
            if (d.FinalizaHaberesMonedaExtranjera != personaexterior.FinalizaHaberesMonedaExtranjera)
            {
                texto += "Final ME Anterior: " + Convert.ToDateTime(d.FinalizaHaberesMonedaExtranjera).ToString("dd/MM/yyyy") + " Nuevo: " + Convert.ToDateTime(personaexterior.FinalizaHaberesMonedaExtranjera).ToString("dd/MM/yyyy") + " - ";
            }
            d.FinalizaHaberesMonedaExtranjera = personaexterior.FinalizaHaberesMonedaExtranjera;
            Context.PersonasExterior.Update(d);
            var evento = new PersonasEventos();
            evento.Aprobado = DateTime.Now;
            evento.Autorizable = false;
            evento.Descripcion = "Modifica Exterior: " + texto;
            evento.FechaHora = DateTime.Now;
            evento.Liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            evento.Persona = d.Persona;
            evento.Tipo = Context.TiposEventos.Find(14);
            evento.Usuario = _common.TraePersona();
            evento.UsuarioAprobador = evento.Usuario;
            Context.PersonasEventos.Add(evento);
            AddPageAlerts(PageAlertType.Success, "Registro Exterior Actualizado Correctamente!!!");
            Context.SaveChanges();
            return RedirectToAction("Index", "PersonalExterior");
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            var personaexterior = Context.PersonasExterior.Find(id);
            personaexterior.FechaBaja = DateTime.Now;
            Context.PersonasExterior.Update(personaexterior);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Registro Exterior Eliminado Correctamente!!!");
            return RedirectToAction(nameof(Index));
        }
        [ValidarPermisos]
        public IActionResult _Reporte(int liquidacionId)
        {
            var reporte = new ReciboHaberes();
            string parametros = "&id=" + liquidacionId.ToString();
            reporte.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("PersonalExterior", parametros, "PDF", Context));
            return PartialView(reporte);
        }
        [ValidarPermisos]
        [HttpPost]
        public JsonResult BuscarPersonas(string Persona)
        {
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.FechaPublicacionDGAF != null && x.Tipo.Principal == true);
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
                var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id==liquidacion.Id && x.Persona.Apellido.Contains(apellido) && x.Persona.Nombres.Contains(nombres)).Select(x => new
                {
                    Text = $"{x.Persona.Categoria.Abreviatura.Trim()} {x.Persona.Apellido.Trim()}, {x.Persona.Nombres.Trim()}",
                    Value = x.Persona.Id,
                    Subtext = $"{x.Persona.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
            else
            {
                var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id==liquidacion.Id && x.Persona.DNI == DNI).Select(x => new
                {
                    Text = $"{x.Persona.Categoria.Abreviatura.Trim()} {x.Persona.Apellido.Trim()}, {x.Persona.Nombres.Trim()}",
                    Value = x.Persona.Id,
                    Subtext = $"{x.Persona.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }
            [ValidarPermisos]
            public IActionResult _DescargaPlantilla()
            {
                return File("/Plantillas/PlantillaExterior.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaExterior.xlsx");
            }
            [ValidarPermisos]
            public ActionResult _ImportaExcel()
            {
                ImportaExcelDTO importa = new ImportaExcelDTO();
                return PartialView(importa);
            }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _ImportaExcel(IFormFile excel)
        {
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x=>x.Periodo).FirstOrDefault(x=>x.FechaPublicacionDGAF!=null && x.Tipo.Principal==true);
            var memoryStream = new MemoryStream();
            DateTime novedadmasiva = DateTime.Now;
            excel.CopyTo(memoryStream);
            var usuario = _common.TraePersona();
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                int importados = 0;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    var persona = Context.Personas.FirstOrDefault();
                    try
                    {
                        persona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id==liquidacion.Id && (x.Persona.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value) || x.Persona.NOU == Convert.ToInt32(workSheet.Cells[renglon, 1].Value))).Persona;
                        if (persona == null)
                        {
                            AddPageAlerts(PageAlertType.Error, "DNI Inexistente:" + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                    }
                    catch
                    {
                        AddPageAlerts(PageAlertType.Error, "Error en Columna DNI/NOU - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                    PersonasExterior personaexterior = Context.PersonasExterior.FirstOrDefault(x => x.Persona.Id == persona.Id && x.FechaBaja==null);
                    if (personaexterior != null)
                    {
                        AddPageAlerts(PageAlertType.Error, "Error Ya Existente - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                    personaexterior = new PersonasExterior();
                    personaexterior.Persona = persona;
                    int pais = 0;
                    int.TryParse(workSheet.Cells[renglon, 2].Value.ToString(), out pais);
                    if (pais == 0)
                    {
                        AddPageAlerts(PageAlertType.Error, "Error en Columna Pais - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                    personaexterior.Pais = Context.Paises.Find(pais);
                    if (personaexterior.Pais == null)
                    {
                        AddPageAlerts(PageAlertType.Error, "Pais Inexistente - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                    try
                    {
                        personaexterior.Desde = Convert.ToDateTime(workSheet.Cells[renglon, 3].Value);
                        personaexterior.Hasta = Convert.ToDateTime(workSheet.Cells[renglon, 4].Value);
                    }
                    catch
                    {
                        AddPageAlerts(PageAlertType.Error, "Error en Columnas de Fecha - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                    personaexterior.NumeroResolucion = workSheet.Cells[renglon, 5].Value.ToString();
                    try
                    {
                        personaexterior.PorcentajeMonedaExtranjera = Convert.ToDecimal(workSheet.Cells[renglon, 6].Value);
                    }
                    catch
                    {
                        AddPageAlerts(PageAlertType.Error, "Error en Columna Porcentaje - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                    Context.PersonasExterior.Add(personaexterior);
                    importados = importados + 1;
                }
                AddPageAlerts(PageAlertType.Success, (importados).ToString() + " Personas Exterior Importadas Con Exito!!!!");
            }
            Context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}