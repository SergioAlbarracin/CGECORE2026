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
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using System.IO;
using OfficeOpenXml;
using Microsoft.SqlServer.Management.Smo;
using Microsoft.FSharp.Data.UnitSystems.SI.UnitNames;

namespace MicPersonas20.Controllers
{
    public class NovedadesPersonasController : BaseController
    {
        ApiMicPersonas20 api = new ApiMicPersonas20();
        public NovedadesPersonasController(MicPersonas20Context context, SignInManager<DAL.Data.User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var firmantes = Context.FirmantesFrecuentes.FirstOrDefault(x => x.Usuario.DNI == _common.TraePersona().DNI && x.Baja == null);
            if (firmantes == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Poseer Firmantes Frecuentes (opcion Datos - Firmantes Frecuentes) para Utilizar esta opcion!!!!");
                return Redirect("/");
            }
            ViewBag.PermiteAgregar = true;
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && (x.FechaCierreCargaNovedades > DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id==_common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0)).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            if (liquidacion == null)
            {
                AddPageAlerts(PageAlertType.Error, "Periodo Cerrado - Proximamente se Habilitara la Subida del Proximo Periodo!!!");
                ViewBag.PermiteAgregar = false;
            }
            else
            {
                AddPageAlerts(PageAlertType.Warning, "Cierre de Altas del Periodo " + liquidacion.Nombre + ": " + Convert.ToDateTime(liquidacion.FechaCierreCargaNovedades).ToString("ddHHmmMMMyy").ToUpper());
            }
            var persona = _common.TraePersona();
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.Where(x => x.Tipo.Principal == true).OrderByDescending(x => x.Periodo).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Unidades = Context.Unidades.Where(x => x.ULH.Id==persona.Unidad.ULH.Id).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.Estados = new List<SelectListItem> { new SelectListItem() { Text = "Pendientes", Value = "1" }, new SelectListItem() { Text = "Autorizadas", Value = "2" }, new SelectListItem() { Text = "Rechazadas", Value = "3" }, new SelectListItem() { Text = "Todas", Value = "4" } };
            return View();
        }
        [ValidarPermisos]
        public IActionResult NovedadesPersonasDataTable(int LiquidacionId, int UnidadId, int EstadoId)
        {
            int liquidacionpermitidaid = 0;
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && x.FechaCierreCargaNovedades > DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            if (liquidacion != null)
            { 
                liquidacionpermitidaid = liquidacion.Id;
            }
            var persona = _common.TraePersona();
            var novedades = Context.PersonasConceptos.Where(x => (x.FechaBaja == null && x.Liquidacion.Id == LiquidacionId || LiquidacionId == 0) && (x.Persona.Unidad.Id == UnidadId || (UnidadId == 0 && x.Persona.Unidad.ULH.Id == persona.Unidad.ULH.Id)) && (EstadoId == 4 || (EstadoId == 1 && x.Autorizado == null && x.Rechazado == null) || (EstadoId == 2 && x.Autorizado != null) || (EstadoId == 3 && x.Rechazado != null))).OrderByDescending(x => x.FechaHoraActualizacion).Select(x => new NovedadesPersonasDTO {  Unidad = x.Persona.Unidad.Codigo + " - " + x.Persona.Unidad.Abreviatura, Id = x.Id, Apellido = x.Persona.Apellido + ", " + x.Persona.Nombres, Concepto = x.Conceptos.Codigo.ToString() + x.Conceptos.SubCodigo + " - " + x.Conceptos.Nombre, Desde = Convert.ToDateTime(x.Desde).ToString("dd/MM/yyy"), Hasta = Convert.ToDateTime(x.Hasta).ToString("dd/MM/yyy"), DNI = x.Persona.DNI.ToString(), Liquidacion = x.Liquidacion.Nombre, Valor = x.Valor, Estado = (x.Autorizado == null && x.Rechazado == null) ? "Pendiente" : x.Autorizado != null ? "Autorizado" : "Rechazado: " + x.ObservacionesRechazo, EstadoId = (x.Autorizado == null && x.Rechazado == null) ? 1 : x.Autorizado != null ? 2 : 3, ConDocumentacion = x.DocumentacionRespaldatoria == null ? false : true, PermiteEditar = x.Liquidacion.Id == liquidacionpermitidaid ? true : false,Subtotal=x.Valor* (common.DiferenciaEnMeses(Convert.ToDateTime(x.DesdeOrigen), Convert.ToDateTime(x.HastaOrigen)) + 1 )});
            return DataTable(novedades);
        }

        [ValidarPermisos]
        public IActionResult Create()
        {
            var persona = _common.TraePersona();
            ViewBag.Conceptos=Context.ConceptosHaberes.Where(x=>x.NovedadesPersonas==true).OrderBy(x=>x.Codigo).ThenBy(x=>x.SubCodigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString()+g.SubCodigo+" - "+ g.Nombre, Value = g.Id.ToString() });
            var ultimo = Context.PersonasConceptos.OrderByDescending(x => x.FechaHoraActualizacion).FirstOrDefault(x => x.Persona.Unidad.ULH.Id == persona.Unidad.ULH.Id && x.UsuarioActualizador.Id==persona.Id);
            var novedad = new PersonasConceptos();
            if (ultimo!=null)
            {
                novedad.Persona = ultimo.Persona;
            }
            novedad.Liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && (x.FechaCierreCargaNovedades >= DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0));
            novedad.Desde = novedad.Liquidacion.FechaPeriodoInicio;
            novedad.Hasta = novedad.Liquidacion.FechaPeriodoFinal;
            ViewBag.Confirmacion = "";
            return PartialView(novedad);
        }

        [ValidarPermisos]
        [HttpPost]
        public IActionResult Create(PersonasConceptos concepto,Int64 PersonaId)
        {
            var persona = _common.TraePersona();
            concepto.UsuarioActualizador = persona;
            concepto.Conceptos = Context.ConceptosHaberes.Find(concepto.Conceptos.Id);
            concepto.Persona = Context.Personas.Find(concepto.Persona.Id);
            if (PersonaId>0)
            {
                concepto.Persona = Context.Personas.Find(PersonaId);
            }
            if (concepto.Conceptos.TipoFamiliar!=null)
            {
                var familiares = Context.Familiares.Where(x => x.Persona.Id == concepto.Persona.Id && x.Parentesco.Id == concepto.Conceptos.TipoFamiliar.Id);
                if (familiares.Count()==0)
                {
                    return BadRequest("No es Posible Agregar esta Novedad Ya que No Posee el Tipo de Familiar Especificado: " + concepto.Conceptos.TipoFamiliar.Nombre + " !!!");
                }
            }
            var escala = Context.EscalasCabecera.OrderByDescending(x => x.Desde).FirstOrDefault();
            if (concepto.Valor>escala.ValorControlConceptos && escala.ValorControlConceptos>0)
            {
                AddPageAlerts(PageAlertType.Warning, "Atencion!!! El Valor del Concepto Excede El Tope Previsto de: $ " + escala.ValorControlConceptos.ToString() + " Reviose Nuevamente Si es Correcto");
            }
            var cabecera = Context.ConceptosExcluyentesRenglones.FirstOrDefault(x => x.Concepto.Id == concepto.Conceptos.Id);
            if (cabecera != null)
            {
                var excluidos = Context.ConceptosExcluyentesRenglones.Where(x => x.Cabecera.Id == cabecera.Cabecera.Id && x.Concepto.Id != concepto.Conceptos.Id);
                foreach (var excluido in excluidos)
                {
                    var existe = Context.PersonasConceptos.FirstOrDefault(x => x.Persona.Id == concepto.Persona.Id && x.Conceptos.Id == excluido.Concepto.Id && (concepto.DesdeOrigen == x.DesdeOrigen && x.Conceptos.SubCodigo==excluido.Concepto.SubCodigo));
                    if (existe!=null)
                    {
                        //AddPageAlerts(PageAlertType.Error, "No es Posible Agregar esta Novedad Ya que el Concepto seleccionado Se Encuentra Excluido con "+excluido.Concepto.Codigo.ToString()+" - "+excluido.Concepto.Nombre+" Por un Importe de: $"+existe.Valor.ToString()+" !!!");
                        //return RedirectToAction("index");
                    }
                }
            }
            concepto.Liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && (x.FechaCierreCargaNovedades >= DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0));
            concepto.FechaHoraActualizacion = DateTime.Now;
            var existente = Context.PersonasConceptos.FirstOrDefault(x => x.Persona.Id == PersonaId && x.Conceptos.Id == concepto.Conceptos.Id && x.Liquidacion.Id ==concepto.Liquidacion.Id && x.FechaBaja==null && x.DesdeOrigen==concepto.DesdeOrigen && x.HastaOrigen==concepto.HastaOrigen && x.Rechazado==null);
            if (existente != null)
            {
                return BadRequest("No es Posible Agregar esta Novedad Ya Existe Este Concepto en Este Periodo!!!");
            }
            if (concepto.Conceptos.SubCodigo=="T" && (concepto.DesdeOrigen==null || concepto.HastaOrigen==null))
            {
                return BadRequest("Debe Completar Desde - Hasta Origen en Concepto Transitorio!!!");
            }
            if (concepto.Desde<concepto.Liquidacion.FechaPeriodoInicio || concepto.Hasta<concepto.Liquidacion.FechaPeriodoInicio)
            {
                return BadRequest("Fecha Incorrecta de Liquidacion!!!");
            }
            Context.PersonasConceptos.Add(concepto);
            Context.SaveChanges();
            var evento = new PersonasEventos();
            evento.Persona = concepto.Persona;
            evento.FechaHora = DateTime.Now;
            evento.Tipo = Context.TiposEventos.Find(1);
            evento.Liquidacion = concepto.Liquidacion;
            evento.Usuario = persona;
            evento.IP = common.TraeIP(Request);
            evento.DocumentoRespaldatorio = concepto.DocumentacionRespaldatoria;
            evento.Descripcion = "Agrega Concepto: " + concepto.Conceptos.Codigo.ToString() + "" + concepto.Conceptos.SubCodigo + " - " + concepto.Conceptos.Nombre + " - " + concepto.Observaciones + " Valor: " + concepto.Valor.ToString();
            evento.Usuario = persona;
            evento.ConceptoNuevo = concepto;
            evento.Autorizable = true;
            Context.PersonasEventos.Add(evento);
            Context.SaveChanges();
            if (concepto.DesdeOrigen != null && concepto.HastaOrigen != null)
            {
                if (common.DiferenciaEnMeses(Convert.ToDateTime(concepto.DesdeOrigen), Convert.ToDateTime(concepto.HastaOrigen)) > 0)
                {
                    AddPageAlerts(PageAlertType.Warning, "Novedad Actualizada Correctamente - Registro Con Importe Multiplicado!!!");
                    return RedirectToAction("index");
                }
            }
            AddPageAlerts(PageAlertType.Success, "Novedad Agregada Correctamente - Recuerde Completar Documentacion Respaldatoria!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult SubeDocumento(int Id)
        {
            var concepto = Context.PersonasConceptos.Find(Id);
            ViewBag.Conceptos = Context.ConceptosHaberes.Where(x => x.NovedadesPersonas == true).OrderBy(x => x.Codigo).ThenBy(x => x.SubCodigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + g.SubCodigo + " - " + g.Nombre, Value = g.Id.ToString() });
            return PartialView(concepto);
        }
        [ValidarPermisos]
        public IActionResult Update(int Id)
        {
            var concepto = Context.PersonasConceptos.Find(Id);
            ViewBag.Conceptos = Context.ConceptosHaberes.Where(x => x.NovedadesPersonas == true).OrderBy(x => x.Codigo).ThenBy(x => x.SubCodigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + g.SubCodigo + " - " + g.Nombre, Value = g.Id.ToString() });
            return PartialView(concepto);
        }

        [ValidarPermisos]
        [HttpPost]
        public IActionResult Update(PersonasConceptos concepto, Int64 PersonaId,bool Confirmacion)
        {
            var conceptoactualiza = Context.PersonasConceptos.Find(concepto.Id);
            conceptoactualiza.FechaBaja = DateTime.Now;
            var persona = _common.TraePersona();
            var conceptonuevo = new PersonasConceptos();
            ViewBag.Confirmacion = false;
            conceptonuevo.Liquidacion = conceptoactualiza.Liquidacion;
            conceptonuevo.Persona = conceptoactualiza.Persona;
            conceptonuevo.UsuarioActualizador = persona;
            conceptonuevo.Conceptos = Context.ConceptosHaberes.Find(concepto.Conceptos.Id);
            conceptonuevo.DocumentacionRespaldatoria = conceptoactualiza.DocumentacionRespaldatoria;
            if (PersonaId>0)
            {
                conceptonuevo.Persona = Context.Personas.Find(PersonaId);
            }
            conceptonuevo.Desde = concepto.Desde;
            conceptonuevo.Hasta = concepto.Hasta;
            conceptonuevo.FechaHoraActualizacion = DateTime.Now;
            conceptonuevo.Observaciones = concepto.Observaciones;
            conceptonuevo.Valor = concepto.Valor;
            conceptonuevo.DesdeOrigen = concepto.DesdeOrigen;
            conceptonuevo.HastaOrigen = concepto.HastaOrigen;
            if (conceptonuevo.Conceptos.TipoFamiliar != null)
            {
                var familiares = Context.Familiares.Where(x => x.Persona.Id == conceptonuevo.Persona.Id && x.Parentesco.Id == conceptonuevo.Conceptos.TipoFamiliar.Id);
                if (familiares.Count() == 0)
                {
                    return BadRequest("No es Posible Agregar esta Novedad Ya que No Posee el Tipo de Familiar Especificado: " + conceptonuevo.Conceptos.TipoFamiliar.Nombre + " !!!");
                }
            }
            var escala = Context.EscalasCabecera.OrderByDescending(x => x.Desde).FirstOrDefault();
            if (conceptonuevo.Valor > escala.ValorControlConceptos && escala.ValorControlConceptos>0)
            {
                AddPageAlerts(PageAlertType.Warning, "Atencion!!! El Valor del Concepto Excede El Tope Previsto de: $ " + escala.ValorControlConceptos.ToString() + " Reviose Nuevamente Si es Correcto");
            }
            var cabecera = Context.ConceptosExcluyentesRenglones.FirstOrDefault(x=>x.Concepto.Id== conceptonuevo.Conceptos.Id);
            if (cabecera != null)
            {
                var excluidos = Context.ConceptosExcluyentesRenglones.Where(x => x.Cabecera.Id == cabecera.Cabecera.Id && x.Concepto.Id != conceptonuevo.Conceptos.Id);
                foreach (var excluido in excluidos)
                {
                    var existe = Context.PersonasConceptos.FirstOrDefault(x => x.Id!= conceptoactualiza.Id && x.Persona.Id == conceptonuevo.Persona.Id && x.Conceptos.Id == excluido.Concepto.Id && x.Conceptos.SubCodigo == excluido.Concepto.SubCodigo && (conceptonuevo.DesdeOrigen == x.DesdeOrigen));
                    if (existe != null)
                    {
                        //AddPageAlerts(PageAlertType.Error, "No es Posible Agregar esta Novedad Ya que el Concepto seleccionado Se Encuentra Excluido con " + excluido.Concepto.Codigo.ToString() + " - " + excluido.Concepto.Nombre+" Por un Importe de: $" + existe.Valor.ToString() + "!!!");
                        //return RedirectToAction("index");
                    }
                }
            }
            var existente = Context.PersonasConceptos.FirstOrDefault(x => x.Persona.Id == conceptonuevo.Persona.Id && x.Conceptos.Id == conceptonuevo.Conceptos.Id && x.Liquidacion.Id == conceptonuevo.Liquidacion.Id && x.FechaBaja==null && x.Id!=conceptoactualiza.Id && x.DesdeOrigen==conceptoactualiza.DesdeOrigen && x.HastaOrigen==conceptoactualiza.HastaOrigen && x.Rechazado==null);
            if (existente != null)
            {
                return BadRequest("No es Posible Agregar esta Novedad Ya Existe Este Concepto en Este Periodo!!!");
            }
            if (conceptonuevo.Conceptos.SubCodigo == "T" && (conceptonuevo.DesdeOrigen == null || conceptonuevo.HastaOrigen == null))
            {
                return BadRequest("Debe Completar Desde - Hasta Origen en Concepto Transitorio!!!");
            }
            if (conceptonuevo.Desde < conceptonuevo.Liquidacion.FechaPeriodoInicio || conceptonuevo.Hasta < conceptonuevo.Liquidacion.FechaPeriodoInicio)
            {
                return BadRequest("Fecha Incorrecta de Liquidacion!!!");
            }
            Context.PersonasConceptos.Update(conceptoactualiza);
            Context.PersonasConceptos.Add(conceptonuevo);
            Context.SaveChanges();
            var evento = new PersonasEventos();
            evento.Persona = conceptoactualiza.Persona;
            evento.FechaHora = DateTime.Now;
            evento.Tipo = Context.TiposEventos.Find(2);
            evento.Liquidacion = conceptoactualiza.Liquidacion;
            evento.Usuario = persona;
            evento.IP = common.TraeIP(Request);
            evento.DocumentoRespaldatorio = conceptoactualiza.DocumentacionRespaldatoria;
            evento.Descripcion = "Edita Concepto: " + conceptonuevo.Conceptos.Codigo.ToString() + "" + conceptonuevo.Conceptos.SubCodigo + " - " + conceptonuevo.Conceptos.Nombre + " - " + conceptonuevo.Observaciones + " Valor: " + conceptonuevo.Valor.ToString();
            evento.Usuario = persona;
            evento.ConceptoAnterior = conceptoactualiza;
            evento.ConceptoNuevo = conceptonuevo;
            evento.Autorizable = true;
            Context.PersonasEventos.Add(evento);
            if (evento.ConceptoAnterior != null)
            {
                var eventoanterior = Context.PersonasEventos.FirstOrDefault(x => x.ConceptoNuevo.Id == evento.ConceptoAnterior.Id);
                eventoanterior.Autorizable = false;
                Context.PersonasEventos.Update(eventoanterior);
            }
            Context.SaveChanges();
            if (conceptonuevo.DesdeOrigen != null && conceptonuevo.HastaOrigen != null)
            {
                if (common.DiferenciaEnMeses(Convert.ToDateTime(conceptonuevo.DesdeOrigen), Convert.ToDateTime(conceptonuevo.HastaOrigen)) > 0)
                {
                    AddPageAlerts(PageAlertType.Warning, "Novedad Actualizada Correctamente - Registro Con Importe Multiplicado!!!");
                    return RedirectToAction("index");
                }
            }
            AddPageAlerts(PageAlertType.Success, "Novedad Actualizada Correctamente - Recuerde Completar Documentacion Respaldatoria!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult SubeDocumento(PersonasConceptos concepto,IFormFile documentacion)
        {
            var conceptoactualiza = Context.PersonasConceptos.Find(concepto.Id);
            if (documentacion != null)
            {
                var memoryStream = new MemoryStream();
                documentacion.CopyTo(memoryStream);
                conceptoactualiza.DocumentacionRespaldatoria = memoryStream.ToArray();
                Context.PersonasConceptos.Update(conceptoactualiza);
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Success, "Documentacion Respaldatoria Actualizada!!!");
            }
            return RedirectToAction("index");
        }

        [ValidarPermisos]
        public IActionResult Delete(int Id)
        {
            var persona = _common.TraePersona();
            var concepto = Context.PersonasConceptos.Find(Id);
            concepto.FechaBaja = DateTime.Now;
            concepto.UsuarioActualizador = persona;
            Context.PersonasConceptos.Update(concepto);
            Context.SaveChanges();
            var evento = new PersonasEventos();
            evento.Persona = concepto.Persona;
            evento.FechaHora = DateTime.Now;
            evento.Tipo = Context.TiposEventos.Find(8);
            evento.Liquidacion = concepto.Liquidacion;
            evento.Usuario = persona;
            evento.IP = common.TraeIP(Request);
            evento.Descripcion = "Anula Concepto: " + concepto.Conceptos.Codigo.ToString() + "" + concepto.Conceptos.SubCodigo + " - " + concepto.Conceptos.Nombre + " - " + concepto.Observaciones + " Valor: " + concepto.Valor.ToString();
            evento.Usuario = persona;
            evento.ConceptoAnterior = concepto;
            evento.Autorizable = true;
            Context.PersonasEventos.Add(evento);
            Context.PersonasEventos.Add(evento);
            if (evento.ConceptoAnterior != null)
            {
                var eventoanterior = Context.PersonasEventos.FirstOrDefault(x => x.ConceptoNuevo.Id == evento.ConceptoAnterior.Id);
                eventoanterior.Autorizable = false;
                Context.PersonasEventos.Update(eventoanterior);
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Novedad Anulada Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult DeleteMasivo(int Id)
        {
            var persona = _common.TraePersona();
            var concepto = Context.PersonasConceptos.Find(Id);
            var conceptos = Context.PersonasConceptos.Where(x => x.CargaMasiva == concepto.CargaMasiva);
            foreach (var conceptoanular in conceptos)
            {
                conceptoanular.FechaBaja = DateTime.Now;
                conceptoanular.UsuarioActualizador = persona;
                Context.PersonasConceptos.Update(conceptoanular);
                var evento = new PersonasEventos();
                evento.Persona = conceptoanular.Persona;
                evento.FechaHora = DateTime.Now;
                evento.Tipo = Context.TiposEventos.Find(8);
                evento.Liquidacion = conceptoanular.Liquidacion;
                evento.Usuario = persona;
                evento.IP = common.TraeIP(Request);
                evento.Descripcion = "Anula Concepto: " + conceptoanular.Conceptos.Codigo.ToString() + "" + conceptoanular.Conceptos.SubCodigo + " - " + conceptoanular.Conceptos.Nombre + " - " + conceptoanular.Observaciones + " Valor: " + conceptoanular.Valor.ToString();
                evento.Usuario = persona;
                evento.ConceptoAnterior = conceptoanular;
                Context.PersonasEventos.Add(evento);
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Novedades Masivas Anuladas Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public ActionResult BajaDocumento(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public ActionResult VerDocumento(int Id)
        {
            return new FileContentResult(Context.PersonasConceptos.Find(Id).DocumentacionRespaldatoria, "application/pdf");
        }

        [ValidarPermisos]
        public ActionResult Descarga(int Id)
        {
            return File(Context.PersonasConceptos.Find(Id).DocumentacionRespaldatoria, "application/pdf");
        }

        [ValidarPermisos]
        [HttpPost]
        public JsonResult BuscarPersonas(string Persona)
        {
            var persona = _common.TraePersona();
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
                var personas = Context.Personas.Where(x => x.Apellido.Contains(apellido) && x.Nombres.Contains(nombres) && x.NOU>0 && x.Unidad.ULH.Id==persona.Unidad.ULH.Id && (x.Baja== null || x.Baja>DateTime.Now) && x.FechaAltaProvisoria == null).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()} - NOU: "+x.NOU.ToString(),
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
            else
            {
                var personas = Context.Personas.Where(x => x.DNI == DNI && x.Unidad.ULH.Id == persona.Unidad.ULH.Id && x.NOU > 0 && (x.Baja==null || x.Baja>DateTime.Now) && x.FechaAltaProvisoria==null).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()} - NOU: " + x.NOU.ToString(),
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }
        [ValidarPermisos]
        public IActionResult EmiteParte(int LiquidacionId)
        {
            var persona = _common.TraePersona();
            var parte = Context.DocumentosGlobales.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.ULH.Id == persona.Unidad.ULH.Id && x.Token!=null && x.Baja==null && x.Observaciones.Contains("Parte"));
            var auditoria = Context.DocumentosGlobales.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.ULH.Id == persona.Unidad.ULH.Id && x.Token != null && x.Baja == null && x.Observaciones.Contains("Auditoria"));
            ViewBag.DocumentoGenerado = false;
            ViewBag.Firmado = false;
            if (parte==null)
            {
                var partenuevo = new DocumentosGlobales();
                partenuevo.FechaHora = DateTime.Now;
                partenuevo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                partenuevo.ULH = persona.Unidad.ULH;
                partenuevo.UsuarioActualizador = persona;
                partenuevo.Observaciones ="Parte de Haberes de ULH " + persona.Unidad.ULH.Abreviatura + " - Periodo: " + partenuevo.Liquidacion.Nombre;
                string parametros = "&LiquidacionId=" +LiquidacionId.ToString();
                parametros += "&ULHId=" + persona.Unidad.ULH.Id.ToString();
                partenuevo.Binario = common.Reporting("ParteNovedadesULH",parametros, "PDF", Context);
                partenuevo.Token = "Pendiente Generacion";
                Context.DocumentosGlobales.Add(partenuevo);
                Context.SaveChanges();
                parte = Context.DocumentosGlobales.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.ULH.Id == persona.Unidad.ULH.Id && x.Token!=null && x.Baja==null && x.Observaciones.Contains("Parte de Haberes"));
                var docentes = Context.Personas.Count(x => x.Unidad.ULH.Id == persona.Unidad.ULH.Id && x.Categoria.Escalafon.Docente == true && x.Baja == null);
                if (docentes>0)
                {
                    var auditorianuevo = new DocumentosGlobales();
                    auditorianuevo.FechaHora = DateTime.Now;
                    auditorianuevo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                    auditorianuevo.ULH = persona.Unidad.ULH;
                    auditorianuevo.UsuarioActualizador = persona;
                    auditorianuevo.Observaciones = "Auditoria Personal Docente de ULH " + persona.Unidad.ULH.Abreviatura + " - Periodo: " + partenuevo.Liquidacion.Nombre;
                    var liquidacionanterior = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Periodo < auditorianuevo.Liquidacion.Periodo && x.Tipo.Principal == true);
                    string parametrosauditoria = "&LiquidacionId=" + LiquidacionId.ToString();
                    parametrosauditoria += "&AnteriorId=" + liquidacionanterior.Id.ToString();
                    parametrosauditoria += "&ULHId=" + persona.Unidad.ULH.Id.ToString();
                    auditorianuevo.Binario = common.Reporting("ParteNovedadesAnexoAuditoriaDocentes", parametrosauditoria, "PDF", Context);
                    auditorianuevo.Token = "Pendiente Generacion";
                    ViewBag.AuditoriaId = auditorianuevo.Id;
                    Context.DocumentosGlobales.Add(auditorianuevo);
                    Context.SaveChanges();
                }
            }
            else if(parte.Token== "Pendiente Generacion")
            {
                string parametros = "&LiquidacionId=" +LiquidacionId.ToString();
                parametros += "&ULHId=" + persona.Unidad.ULH.Id.ToString();
                parte.FechaHora = DateTime.Now;
                parte.UsuarioActualizador = persona;
                parte.Observaciones = "Parte de Haberes de ULH " + persona.Unidad.ULH.Abreviatura + " - Periodo: " + parte.Liquidacion.Nombre;
                parte.Binario = common.Reporting("ParteNovedadesULH", parametros, "PDF", Context);
                Context.DocumentosGlobales.Update(parte);
                Context.SaveChanges();
                var docentes = Context.Personas.Count(x => x.Unidad.ULH.Id == persona.Unidad.ULH.Id && x.Categoria.Escalafon.Docente == true && x.Baja==null);
                ViewBag.Docentes = false;
                if (docentes > 0)
                {
                    ViewBag.Docentes = true;
                    if (auditoria!=null)
                    {
                        var liquidacionanterior = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Periodo < auditoria.Liquidacion.Periodo && x.Tipo.Principal == true);
                        auditoria.FechaHora = DateTime.Now;
                        auditoria.UsuarioActualizador = persona;
                        auditoria.Observaciones = "Auditoria Personal Docente de ULH " + persona.Unidad.ULH.Abreviatura + " - Periodo: " + parte.Liquidacion.Nombre;
                        string parametrosauditoria = "&LiquidacionId=" + LiquidacionId.ToString();
                        parametrosauditoria += "&AnteriorId=" + liquidacionanterior.Id.ToString();
                        parametrosauditoria += "&ULHId=" + persona.Unidad.ULH.Id.ToString();
                        auditoria.Binario = common.Reporting("ParteNovedadesAnexoAuditoriaDocentes", parametrosauditoria, "PDF", Context);
                        Context.DocumentosGlobales.Update(auditoria);
                        Context.SaveChanges();
                        ViewBag.AuditoriaId = auditoria.Id;
                    }
                    else
                    {
                        var auditorianuevo = new DocumentosGlobales();
                        auditorianuevo.FechaHora = DateTime.Now;
                        auditorianuevo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                        auditorianuevo.ULH = persona.Unidad.ULH;
                        auditorianuevo.UsuarioActualizador = persona;
                        auditorianuevo.Observaciones = "Auditoria Personal Docente de ULH " + persona.Unidad.ULH.Abreviatura + " - Periodo: " + parte.Liquidacion.Nombre;
                        var liquidacionanterior = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Periodo < auditorianuevo.Liquidacion.Periodo && x.Tipo.Principal == true);
                        string parametrosauditoria = "&LiquidacionId=" + LiquidacionId.ToString();
                        parametrosauditoria += "&AnteriorId=" + liquidacionanterior.Id.ToString();
                        parametrosauditoria += "&ULHId=" + persona.Unidad.ULH.Id.ToString();
                        auditorianuevo.Binario = common.Reporting("ParteNovedadesAnexoAuditoriaDocentes", parametrosauditoria, "PDF", Context);
                        auditorianuevo.Token = "Pendiente Generacion";
                        Context.DocumentosGlobales.Add(auditorianuevo);
                        Context.SaveChanges();
                        ViewBag.AuditoriaId = auditorianuevo.Id;
                    }
                }
                }
                else
            {
                ViewBag.Firmado = true;
                if (parte.EnviadoCGE!=null)
                {
                    ViewBag.DocumentoGenerado = true;
                }
            }
            ViewBag.FirmantesFrecuentes = Context.FirmantesFrecuentes.Where(x => x.Baja == null && x.Usuario.DNI == Convert.ToInt64(User.Identity.Name)).OrderBy(x => x.Firmante.Apellido).ThenBy(x => x.Firmante.Nombres).Select(g => new SelectListItem() { Text = g.Firmante.Apellido + ", " + g.Firmante.Nombres + " - " + g.Cargo, Value = g.Firmante.DNI.ToString() });
            var documento = new GeneraDocumentoDTO();
            documento.Id = parte.Id;
            ViewBag.LiquidacionId = parte.Id;
            if (auditoria!=null)
            {
                documento.AuditoriaId = auditoria.Id;
                ViewBag.AuditoriaId = auditoria.Id;
            }
            documento.Renglones = api.TraeCadenaFirmas(_common.TraeUsuarioUAT(), parte.Token, 0).OrderByDescending(x => x.Solicitado).ToList();
            return PartialView(documento);
        }
        [ValidarPermisos]
        public IActionResult SolicitaFirma(int Id,int AuditoriaId,int FirmanteDNI)
        {
            if (FirmanteDNI == 0)
            {
                AddPageAlerts(PageAlertType.Error, "Firmante Inexistente!!!!");
                return RedirectToAction("index");
            }
            var persona = _common.TraePersona();
            var parte = Context.DocumentosGlobales.Find(Id);
            string parametros = "&LiquidacionId=" + parte.Liquidacion.Id;
            parametros += "&ULHId=" + persona.Unidad.ULH.Id.ToString();
            var binario = common.Reporting("ParteNovedadesULH", parametros, "PDF", Context);
            var documentonuevo= api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, binario, "Parte de Haberes de ULH " + persona.Unidad.ULH.Abreviatura + " - Periodo: " + parte.Liquidacion.Nombre, 15,FirmanteDNI);
            parte.Token = documentonuevo.Token;
            Context.DocumentosGlobales.Update(parte);
            Context.SaveChanges();
            parte.Binario =binario;
            Context.DocumentosGlobales.Update(parte);
            Context.SaveChanges();
 
            var auditoria = Context.DocumentosGlobales.Find(AuditoriaId);
            if (auditoria!=null)
            {
                var liquidacionanterior = Context.LiquidacionesMensuales.FirstOrDefault(x => x.Tipo.Principal == true && x.LiquidacionId < AuditoriaId);
                string parametrosauditoria = "&LiquidacionId=" + auditoria.Liquidacion.Id;
                parametrosauditoria += "&ULHId=" + persona.Unidad.ULH.Id.ToString();
                parametrosauditoria += "&AnteriorId=" + liquidacionanterior.Id;
                var binarioauditoria = common.Reporting("ParteNovedadesAnexoAuditoriaDocentes", parametros, "PDF", Context);
                var documentonuevoauditoria = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, binarioauditoria, "Auditoria Personal Docente de ULH " + persona.Unidad.ULH.Abreviatura + " - Periodo: " + auditoria.Liquidacion.Nombre, 21, FirmanteDNI);
                auditoria.Token = documentonuevoauditoria.Token;
                Context.DocumentosGlobales.Update(auditoria);
                Context.SaveChanges();
                auditoria.Binario = binarioauditoria;
                Context.DocumentosGlobales.Update(auditoria);
                Context.SaveChanges();
            }
            AddPageAlerts(PageAlertType.Success, "Parte Generado Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult AnulaFirma(int Id,int AuditoriaId)
        {
            var persona = _common.TraePersona();
            var parte = Context.DocumentosGlobales.Find(Id);
            parte.Baja = DateTime.Now;
            Context.DocumentosGlobales.Update(parte);
            var auditoria = Context.DocumentosGlobales.Find(AuditoriaId);
            if (auditoria!=null)
            {
                auditoria.Baja = DateTime.Now;
                Context.DocumentosGlobales.Update(auditoria);
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Parte Anulado Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult TraeParte(int LiquidacionId)
        {
            var persona = _common.TraePersona();
            var parte = Context.DocumentosGlobales.Find(LiquidacionId);
            return new FileContentResult(parte.Binario, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult TraeAuditoria(int AuditoriaId)
        {
            var persona = _common.TraePersona();
            var parte = Context.DocumentosGlobales.Find(AuditoriaId);
            return new FileContentResult(parte.Binario, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult GeneraDocumento(int Id,int AuditoriaId)
        {
            var persona = _common.TraePersona();
            var parte = Context.DocumentosGlobales.Find(Id);
            int firmas = Context.DocumentosFirmas.Count(x => x.Documento.Token == parte.Token && x.Baja == null && x.Firmada != null);
            if (firmas < 3)
            {
                AddPageAlerts(PageAlertType.Error, "Para Enviar PNH a CGE el Mismo debe Contar con las 3 Firmas Correspondientes!!!");
                return RedirectToAction("index");
            }
            string parametros = "&LiquidacionId=" + parte.Liquidacion.Id;
            parametros += "&ULHId=" + persona.Unidad.ULH.Id.ToString();
            parte.Observaciones = parte.Observaciones+ "Enviado Por: " + persona.Apellido+", "+persona.Nombres;
            parte.EnviadoCGE = DateTime.Now;
            parte.UsuarioEnvioCGE = persona;
            parte.Binario = common.Reporting("ParteNovedadesULH", parametros, "PDF", Context);
            Context.DocumentosGlobales.Update(parte);
            Context.SaveChanges();

            string parametrosauditoria = "&LiquidacionId=" + parte.Liquidacion.Id;
            parametrosauditoria += "&ULHId=" + persona.Unidad.ULH.Id.ToString();
            parte.Observaciones = parte.Observaciones + "Enviado Por: " + persona.Apellido + ", " + persona.Nombres;
            parte.EnviadoCGE = DateTime.Now;
            parte.UsuarioEnvioCGE = persona;
            parte.Binario = common.Reporting("ParteNovedadesULH", parametros, "PDF", Context);
            Context.DocumentosGlobales.Update(parte);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Parte Enviado a CGE Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult _DescargaPlantilla()
        {
            return File("/Plantillas/PlantillaMasivas.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaMasivas.xlsx");
        }
        [ValidarPermisos]
        public ActionResult _ImportaDesdeExcel()
        {
            ImportaExcelDTO importa = new ImportaExcelDTO();
            return PartialView(importa);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _ImportaDesdeExcel(IFormFile excel)
        {
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true ).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            var memoryStream = new MemoryStream();
            DateTime novedadmasiva = DateTime.Now;
            excel.CopyTo(memoryStream);
            int CantidadMultiplicados = 0; 
            var usuario = _common.TraePersona();
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    var persona = Context.Personas.FirstOrDefault();
                    if (workSheet.Cells[renglon, 10].Value != null)
                    {
                        try
                        {
                            persona = Context.Personas.FirstOrDefault(x => x.Baja == null && x.FechaAltaProvisoria == null && x.Unidad.ULH.Id==usuario.Unidad.ULH.Id && x.NOU == Convert.ToInt32(workSheet.Cells[renglon, 10].Value));
                            if (persona == null)
                            {
                                AddPageAlerts(PageAlertType.Error, "NOU Inexistente:" + workSheet.Cells[renglon, 10].Value.ToString() + " - Renglon: " + renglon.ToString());
                                return RedirectToAction("Index");
                            }
                            if (persona.Unidad.ULH.Id != usuario.Unidad.ULH.Id)
                            {
                                AddPageAlerts(PageAlertType.Error, "El NOU:" + workSheet.Cells[renglon, 10].Value.ToString() + " - Renglon: " + renglon.ToString() + " No pertenece a su ULH!!!");
                                return RedirectToAction("Index");
                            }
                        }
                        catch
                        {
                            AddPageAlerts(PageAlertType.Error, "Error en Columna NOU - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                    }
                    else
                    {
                        try
                        {
                            persona = Context.Personas.FirstOrDefault(x => x.Baja == null && x.Unidad.ULH.Id==usuario.Unidad.ULH.Id && x.FechaAltaProvisoria == null && x.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                            if (persona == null)
                            {
                                AddPageAlerts(PageAlertType.Error, "DNI Inexistente:" + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                                return RedirectToAction("Index");
                            }
                            if (persona.Unidad.ULH.Id != usuario.Unidad.ULH.Id)
                            {
                                AddPageAlerts(PageAlertType.Error, "El DNI :" + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString() + " No pertenece a su ULH!!!");
                                return RedirectToAction("Index");
                            }
                        }
                        catch
                        {
                            AddPageAlerts(PageAlertType.Error, "Error en Columna DNI - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                    }
                    var concepto = Context.ConceptosHaberes.FirstOrDefault();
                    try
                    {
                        if (workSheet.Cells[renglon, 3].Value==null)
                        {
                            workSheet.Cells[renglon, 3].Value = "";
                        }
                        concepto = Context.ConceptosHaberes.FirstOrDefault(x => x.NovedadesPersonas == true && x.Codigo == Convert.ToInt32(workSheet.Cells[renglon, 2].Value) && x.SubCodigo == workSheet.Cells[renglon, 3].Value.ToString());
                        if (concepto == null)
                        {
                            AddPageAlerts(PageAlertType.Error, "Concepto Inexistente:" + workSheet.Cells[renglon, 2].Value.ToString() + workSheet.Cells[renglon, 3].Value.ToString() + " - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                    }
                    catch
                    {
                        AddPageAlerts(PageAlertType.Error, "Error en Columna Concepto - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                //    try
                //    {
                        PersonasConceptos conceptonuevo = new PersonasConceptos();
                        conceptonuevo.Liquidacion = liquidacion;
                        conceptonuevo.Persona = persona;
                        conceptonuevo.UsuarioActualizador = _common.TraePersona();
                        conceptonuevo.Conceptos = concepto;
                        conceptonuevo.FechaHoraActualizacion = novedadmasiva;
                        conceptonuevo.Desde = Convert.ToDateTime(workSheet.Cells[renglon, 4].Value);
                        if (conceptonuevo.Desde < liquidacion.FechaPeriodoInicio)
                        {
                            AddPageAlerts(PageAlertType.Error, "Error en Fecha Desde Menor Al Periodo Actual - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                        conceptonuevo.Hasta = Convert.ToDateTime(workSheet.Cells[renglon, 5].Value);
                        if (conceptonuevo.Hasta < liquidacion.FechaPeriodoInicio)
                        {
                            AddPageAlerts(PageAlertType.Error, "Error en Fecha Hasta Menor Al Periodo Actual - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                        conceptonuevo.DesdeOrigen = Convert.ToDateTime(workSheet.Cells[renglon, 6].Value);
                        conceptonuevo.HastaOrigen = Convert.ToDateTime(workSheet.Cells[renglon, 7].Value);
                        if (conceptonuevo.DesdeOrigen!=null && conceptonuevo.HastaOrigen!=null)
                        {
                            if (common.DiferenciaEnMeses(Convert.ToDateTime(conceptonuevo.DesdeOrigen), Convert.ToDateTime(conceptonuevo.HastaOrigen)) > 0)
                            {
                                CantidadMultiplicados = CantidadMultiplicados + 1;
                            }
                        }
                    var existente = Context.PersonasConceptos.Where(x => x.Rechazado==null && x.FechaBaja==null && x.Persona.Id == persona.Id && x.Conceptos.Id == concepto.Id && x.Desde == conceptonuevo.Desde && x.Hasta == conceptonuevo.Hasta && x.DesdeOrigen == conceptonuevo.DesdeOrigen && x.HastaOrigen == conceptonuevo.HastaOrigen && x.Liquidacion.Id==liquidacion.Id);
                        if (existente.Count()>0)
                        {
                            AddPageAlerts(PageAlertType.Error, "Persona: "+persona.DNI.ToString()+" - "+persona.Apellido+", "+persona.Nombres+" - Concepto: " + concepto.Codigo.ToString()+concepto.SubCodigo + " - Renglon: " + renglon.ToString()+" Ya Existente!!!");
                            return RedirectToAction("Index");
                        }
                        conceptonuevo.CargaMasiva = novedadmasiva;
                        if (workSheet.Cells[renglon, 8].Value!=null)
                        {
                            conceptonuevo.Observaciones = workSheet.Cells[renglon, 8].Value.ToString();
                        }
                        conceptonuevo.Valor = Convert.ToDecimal(workSheet.Cells[renglon, 9].Value);
                        Context.PersonasConceptos.Add(conceptonuevo);
                        Context.SaveChanges();
                        var evento = new PersonasEventos();
                        evento.Persona = conceptonuevo.Persona;
                        evento.FechaHora = DateTime.Now;
                        evento.Tipo = Context.TiposEventos.Find(1);
                        evento.Liquidacion = conceptonuevo.Liquidacion;
                        evento.Usuario = conceptonuevo.UsuarioActualizador;
                        evento.IP = common.TraeIP(Request);
                        evento.Descripcion = "Agrega Concepto: " + conceptonuevo.Conceptos.Codigo.ToString() + "" + conceptonuevo.Conceptos.SubCodigo + " - " + conceptonuevo.Conceptos.Nombre + " - " + conceptonuevo.Observaciones + " Valor: " + conceptonuevo.Valor.ToString();
                        evento.Usuario = usuario;
                        evento.ConceptoNuevo = conceptonuevo;
                        evento.Autorizable = true;
                        Context.PersonasEventos.Add(evento);
                        Context.SaveChanges();
                    //}
                    //catch
                    //{
                    //    AddPageAlerts(PageAlertType.Error, "Fila Incorrecta DNI: " + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                    //    return RedirectToAction("Index");
                    //}
                }
                Context.SaveChanges();
                if (CantidadMultiplicados==0)
                {
                    AddPageAlerts(PageAlertType.Success, (iRowCnt - 2).ToString() + " Novedades Masivas Importadas Con Exito!!!!");
                }
                else
                {
                    AddPageAlerts(PageAlertType.Warning, (iRowCnt - 2).ToString() + " Novedades Masivas Importadas Con Exito - "+CantidadMultiplicados.ToString()+" Con Meses Multiples!!!");
                }
                return RedirectToAction("Index");
            }
        }
    }
}
