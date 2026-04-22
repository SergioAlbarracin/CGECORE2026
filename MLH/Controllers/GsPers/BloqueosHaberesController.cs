using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.IO;
using System;
using Microsoft.AspNetCore.Identity;
using OfficeOpenXml;
using System.Collections.Generic;
using Microsoft.SqlServer.Management.HadrModel;

namespace MicPersonas20.Controllers
{
    public class BloqueosHaberesController : BaseController
    {
        public BloqueosHaberesController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index(int LiquidacionId)
        {
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).Where(x => x.FechaCierreCargaNovedades != null && x.FechaCierreCargaNovedades<DateTime.Now).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            if (LiquidacionId == 0)
            {
                LiquidacionId = Context.LiquidacionesMensuales.Where(x => x.FechaPublicacionDGAF != null).OrderByDescending(x => x.Periodo).FirstOrDefault().Id;
            }
            ViewBag.LiquidacionNombre = Context.LiquidacionesMensuales.Find(LiquidacionId).Nombre;
            ViewBag.LiquidacionId = LiquidacionId;
            Response.Cookies.Append("LiquidacionId", LiquidacionId.ToString());
            ViewBag.Administrador = _common.TraePersona().EsAdministrador;
            return View();
        }

        [ValidarPermisos]
        public IActionResult BloqueosDataTable(int liquidacionId)
        {
            var bloqueos = Context.Bloqueos.Where(x => x.Haberes == true && x.Liquidacion.Id == liquidacionId && x.FechaBaja == null).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new BloqueosDTO { Id = x.Id, Apellido = x.Persona.Apellido, Concepto = x.Concepto.Nombre, Grado = x.Persona.Categoria.Nombre, Importe = x.Importe, Nombres = x.Persona.Nombres, DNI = x.Persona.DNI.ToString(), Baja=x.BajaPersona==null?false:true });
            Response.Cookies.Append("LiquidacionId", liquidacionId.ToString());
            return DataTable(bloqueos);
        }
        [ValidarPermisos]
        public ActionResult RenglonesIndividualDataTable(int PersonaId, int LiquidacionId)
        {
            var persona = _common.TraePersona();
            var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Persona.Id == PersonaId && x.Liquidacion.Id == LiquidacionId && x.Concepto.Signo <= 2 && (persona.Perfil.DiferenciaConceptosReciboAparte == false || x.Concepto.ReciboAparte == false)).OrderBy(x => x.Concepto.Codigo).ThenBy(x => x.Concepto.SubCodigo).Select(x => new LiquidacionesRenglonesDTO { Concepto = x.Concepto.Codigo.ToString().PadLeft(4, '0'), SubConcepto = x.Concepto.SubCodigo, Descripcion = x.Concepto.Nombre, Id = x.Id, Observaciones = x.Observaciones, Ingresos = ((x.Concepto.Haber == true) ? x.Importe : 0) * (x.Concepto.Signo == 1 ? 1 : -1), Egresos = ((x.Concepto.Debe == true) ? x.Importe : 0) * (x.Concepto.Signo == 2 ? 1 : -1), Orden = 0, Administrador = persona.EsAdministrador, Bloqueado = x.ImporteBloqueado }).ToList();
            renglones.Add(new LiquidacionesRenglonesDTO { Orden = 2, SubConcepto = "", Descripcion = "Subtotales", Ingresos = renglones.Sum(x => x.Ingresos), Egresos = renglones.Sum(x => x.Egresos), Administrador = false });
            renglones.Add(new LiquidacionesRenglonesDTO { Orden = 3, SubConcepto = "", Descripcion = "Neto a Cobrar", Egresos = renglones.Where(x => x.Orden == 0).Sum(x => x.Ingresos) - renglones.Where(x => x.Orden == 0).Sum(x => x.Egresos), Administrador = false });
            return DataTable(renglones.AsQueryable());
        }
        [ValidarPermisos]
        public ActionResult _Create(int liquidacionId)
        {
            ViewBag.Conceptos = Context.ConceptosHaberes.Where(x => x.Debe == true || x.Haber == true).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + g.SubCodigo + " - " + g.Nombre, Value = g.Id.ToString() });
            var bloqueo = new Bloqueos();
            bloqueo.Liquidacion = Context.LiquidacionesMensuales.Find(liquidacionId);
            ViewBag.TiposBajas = Context.TiposBajas.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(bloqueo);
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Create(Bloqueos bloqueo, int LiquidacionId, int ConceptoId, Int64 PersonaId)
        {
            bloqueo.Id = 0;
            bloqueo.Concepto = Context.ConceptosHaberes.Find(ConceptoId);
            bloqueo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
            bloqueo.Haberes = true;
            bloqueo.Persona = Context.LiquidacionesPersonas.Find(PersonaId).Persona;
            bloqueo.Aprobado = DateTime.Now;
            bloqueo.Aprobador = _common.TraePersona();
            if (bloqueo.TipoBaja.Id == 0)
            {
                bloqueo.TipoBaja = null;
            }
            else
            {
                bloqueo.TipoBaja = Context.TiposBajas.Find(bloqueo.TipoBaja.Id);
            }
            var existente = Context.Bloqueos.FirstOrDefault(x => x.Persona.Id == PersonaId && x.Liquidacion.Id == LiquidacionId && x.FechaBaja == null && x.Concepto.Id == ConceptoId);
            if (existente != null)
            {
                AddPageAlerts(PageAlertType.Error, "Bloqueo Ya Existente Controle la Carga!!!");
                return RedirectToAction("Index", "BloqueosHaberes", new { LiquidacionId = LiquidacionId });
            }
            var haber = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == LiquidacionId && x.Persona.Id == PersonaId).Sum(x => x.Importe * (x.Concepto.Signo == 1 ? 1 : x.Concepto.Signo == 2 ? -1 : 0));
            if (bloqueo.Importe > haber && bloqueo.Concepto.Signo == 1)
            {
                AddPageAlerts(PageAlertType.Error, "Bloqueo Excede el Importe de: " + haber.ToString() + " Controle la Carga!!!");
                return RedirectToAction("Index", "BloqueosHaberes", new { LiquidacionId = LiquidacionId });
            }
            Context.Bloqueos.Add(bloqueo);
            Context.SaveChanges();
            if (bloqueo.Concepto != null)
            {
                var renglon = Context.LiquidacionesRenglones.FirstOrDefault(x => x.Liquidacion.Id == bloqueo.Liquidacion.Id && x.Persona.Id == PersonaId);
                if (renglon != null)
                {
                    renglon.ImporteBloqueado = 0;
                    Context.LiquidacionesRenglones.Update(renglon);
                    Context.SaveChanges();
                }
            }
            if (ConceptoId > 0)
            {
                bloqueo.Concepto = Context.ConceptosHaberes.Find(ConceptoId);
            }
            else
            {
                bloqueo.Concepto = null;
            }
            var cabecera = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == bloqueo.Liquidacion.Id && x.Persona.Id == bloqueo.Persona.Id);
            if (bloqueo.Concepto != null)
            {
                cabecera.Bloqueado = false;
                var renglones = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == bloqueo.Liquidacion.Id && x.Persona.Persona.Id == bloqueo.Persona.Id && x.Concepto.Codigo == bloqueo.Concepto.Codigo && x.Concepto.SubCodigo == bloqueo.Concepto.SubCodigo);
                decimal total = bloqueo.Importe;
                foreach (var renglon in renglones)
                {
                    renglon.ImporteBloqueado = 0;
                    if (total > 0)
                    {
                        if (renglon.Importe < total)
                        {
                            renglon.ImporteBloqueado = renglon.Importe;
                            total = total - renglon.Importe;
                        }
                        else
                        {
                            renglon.ImporteBloqueado = total;
                            total = 0;
                        }
                    }
                    Context.LiquidacionesRenglones.Update(renglon);
                }
                Context.SaveChanges();
            }
            else
            {
                cabecera.Bloqueado = true;
            }
            Context.LiquidacionesPersonas.Update(cabecera);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se cargo correctamente el Bloqueo");
            return RedirectToAction("Index", "BloqueosHaberes", new { LiquidacionId = LiquidacionId });
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            var bloqueo = Context.Bloqueos.Find(id);
            bloqueo.FechaBaja = DateTime.Now;
            Context.Bloqueos.Update(bloqueo);
            if (bloqueo.Concepto != null && bloqueo.Renglon != null)
            {
                var renglon = Context.LiquidacionesRenglones.Find(bloqueo.Renglon.Id);
                if (renglon != null)
                {
                    renglon.ImporteBloqueado = 0;
                }
                Context.LiquidacionesRenglones.Update(renglon);
            }
            Context.SaveChanges();
            return RedirectToAction(nameof(Index), new { LiquidacionId = bloqueo.Liquidacion.Id });
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            ViewBag.Conceptos = Context.ConceptosHaberes.Where(x => x.Debe == true || x.Haber == true).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + g.SubCodigo + " - " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.TiposBajas = Context.TiposBajas.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(Context.Bloqueos.Find(id));
        }
        [HttpPost]
        [ValidarPermisos]
        public async Task<ActionResult> _Edit(Bloqueos bloqueo, int ConceptoId, Int64 PersonaId)
        {
            var d = Context.Bloqueos.Find(bloqueo.Id);
            if (PersonaId != 0)
            {
                d.Persona = Context.Personas.Find(PersonaId);
            }
            d.Motivo = bloqueo.Motivo;
            d.Importe = bloqueo.Importe;
            d.Aprobado = DateTime.Now;
            d.Aprobador = _common.TraePersona();
            if (bloqueo.TipoBaja.Id == 0)
            {
                d.TipoBaja = null;
            }
            else
            {
                d.TipoBaja = Context.TiposBajas.Find(bloqueo.TipoBaja.Id);
            }
            d.BajaPersona = bloqueo.BajaPersona;
            d.BajaPersonaReal = bloqueo.BajaPersonaReal;
            Context.Bloqueos.Update(d);
            Context.SaveChanges();
            if (d.Concepto != null)
            {
                var renglon = Context.LiquidacionesRenglones.FirstOrDefault(x => x.Liquidacion.Id == d.Liquidacion.Id && x.Persona.Persona.Id == PersonaId);
                if (renglon != null)
                {
                    renglon.ImporteBloqueado = 0;
                    Context.LiquidacionesRenglones.Update(renglon);
                    Context.SaveChanges();
                }
            }
            if (ConceptoId > 0)
            {
                d.Concepto = Context.ConceptosHaberes.Find(ConceptoId);
            }
            else
            {
                d.Concepto = null;
            }
            var cabecera = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == d.Liquidacion.Id && x.Persona.Id == d.Persona.Id);
            if (d.Concepto != null)
            {
                cabecera.Bloqueado = false;
                var renglones = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == d.Liquidacion.Id && x.Persona.Persona.Id == d.Persona.Id && x.Concepto.Codigo == d.Concepto.Codigo && x.Concepto.SubCodigo == d.Concepto.SubCodigo);
                decimal total = bloqueo.Importe;
                foreach (var renglon in renglones)
                {
                    renglon.ImporteBloqueado = 0;
                    if (total > 0)
                    {
                        if (renglon.Importe < total)
                        {
                            renglon.ImporteBloqueado = renglon.Importe;
                            total = total - renglon.Importe;
                        }
                        else
                        {
                            renglon.ImporteBloqueado = total;
                            total = 0;
                        }
                    }
                    Context.LiquidacionesRenglones.Update(renglon);
                }
                Context.SaveChanges();
            }
            else
            {
                cabecera.Bloqueado = true;
            }
            Context.LiquidacionesPersonas.Update(cabecera);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se modifico corretamente el Bloqueo");
            return RedirectToAction("Index", "BloqueosHaberes", new { LiquidacionId = d.Liquidacion.Id });
        }
        [ValidarPermisos]
        [HttpPost]
        public JsonResult BuscarPersonas(string Persona)
        {
            int LiquidacionId = Convert.ToInt32(Request.Cookies["LiquidacionId"]);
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
                var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == LiquidacionId && x.Persona.Apellido.Contains(apellido) && x.Persona.Nombres.Contains(nombres)).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Persona.Apellido.Trim()}, {x.Persona.Nombres.Trim()}",
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
            else
            {
                var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == LiquidacionId && x.Persona.DNI == DNI).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Persona.Apellido.Trim()}, {x.Persona.Nombres.Trim()}",
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }

        [ValidarPermisos]
        public IActionResult _Reporte(int liquidacionId)
        {
            ViewBag.Id = liquidacionId;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeBloqueos(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            var reporte = common.Reporting("BloqueosHaberes", parametros, "PDF", Context);
            return new FileContentResult(reporte, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _TraeImporte(int personaid, int liquidacionid)
        {
            Bloqueos bloqueo = new Bloqueos();
            if (personaid > 0)
            {
                var haber = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == liquidacionid && x.Persona.Id == personaid).Sum(x => x.Importe * (x.Concepto.Signo == 1 ? 1 : x.Concepto.Signo == 2 ? -1 : 0));
                bloqueo.Importe = haber;
            }
            return PartialView(bloqueo);
        }
        [ValidarPermisos]
        public IActionResult _ProcesaBloqueos(int liquidacionid)
        {
            var persona = _common.TraePersona();
            var arranca = DateTime.Now;
            var liquidacionmensual = Context.LiquidacionesMensuales.Find(liquidacionid);
            var bloqueos = Context.Bloqueos.Where(x => x.Liquidacion.Id == liquidacionid && x.FechaBaja == null && x.Rechazado == null && x.Persona!=null);
            List<Int64> listaid = new List<Int64>();
            List<string> listacuil = new List<string>();
            foreach (var bloqueo in bloqueos)
            {
                if (bloqueo.BajaPersona != null && bloqueo.BajaPersonaReal !=null && (bloqueo.Persona.Baja==null || bloqueo.Persona.Baja!=bloqueo.BajaPersona))
                {
                    bloqueo.Importe = 0;
                    Context.Bloqueos.Update(bloqueo);
                    bloqueo.Persona.Baja = bloqueo.BajaPersona;
                    bloqueo.Persona.BajaReal = bloqueo.BajaPersonaReal;
                    if (bloqueo.TipoBaja==null)
                    {
                        bloqueo.TipoBaja = Context.TiposBajas.Find(1);
                        Context.Bloqueos.Update(bloqueo);
                    }
                    bloqueo.Persona.TipoBaja = bloqueo.TipoBaja;
                    Context.Personas.Update(bloqueo.Persona);
                    if (bloqueo.BajaPersonaReal != null)
                    {
                        var evento = new PersonasEventos();
                        evento.Aprobado = DateTime.Now;
                        evento.Descripcion = "Genera Baja Por Bloqueo Automatica: Baja: " + Convert.ToDateTime(bloqueo.BajaPersona).ToString("dd/MM/yyyy") + " - Baja Real: " + Convert.ToDateTime(bloqueo.BajaPersonaReal).ToString("dd/MM/yyyy") + " Tipo Baja: " + bloqueo.TipoBaja.Nombre;
                        evento.FechaHora = DateTime.Now;
                        evento.Tipo = Context.TiposEventos.Find(3);
                        evento.Usuario = persona;
                        evento.IP = common.TraeIP(Request);
                        evento.Persona = bloqueo.Persona;
                        evento.UsuarioAprobador = persona;
                        Context.PersonasEventos.Add(evento);
                    }
                }
                var existe=Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == liquidacionid && x.Persona.Id == bloqueo.Persona.Id); 
                if (existe != null)
                {
                    if (existe.Persona.Baja < existe.Liquidacion.FechaPeriodoInicio && existe.Persona.Baja != null)
                    {
                        var cetificadoborrar = Context.CertificacionesGanancias.FirstOrDefault(x => x.LiquidacionPersona.Id == existe.Id);
                        if (cetificadoborrar != null)
                        {
                            Context.CertificacionesGanancias.Remove(cetificadoborrar);
                        }
                        var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == existe.Id);
                        Context.LiquidacionesRenglones.RemoveRange(renglones);
                        Context.LiquidacionesPersonas.Remove(existe);
                    }
                    else
                    {
                        if(listaid.Contains(existe.Id)==false)
                        {
                            listaid.Add(existe.Id);
                        }
                        if (listacuil.Contains(existe.Persona.Cuil) == false)
                        {
                            listacuil.Add(existe.Persona.Cuil);
                        }
                    }
                }
            }
            Context.SaveChanges();
            var servicio = new LiquidaHaberesService(Context);
            servicio.LiquidaLista(liquidacionid, listaid);
            Context.SaveChanges();
            servicio.ProcesaFinal(0, liquidacionid);
            Context.SaveChanges();
            if (liquidacionmensual.Tipo.Principal == true || liquidacionmensual.Tipo.Id == 7)
            {
                servicio.LiquidaGanancias(liquidacionid, listacuil);
            }
            Context.SaveChanges();
            //foreach (var bloqueo in bloqueos)
            //{
            //    if (bloqueo.BajaPersona==null)
            //    {
            //        var renglones = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == liquidacionid && x.Persona.Persona.Id == bloqueo.Persona.Id && x.Concepto.Debe == true && x.Concepto.Codigo != 85);
            //        foreach (var renglon in renglones)
            //        {
            //            bloqueo.Importe = bloqueo.Importe + renglon.Importe;
            //            var bloqueosmanuales = Context.Bloqueos.Where(x => x.Renglon.Id == renglon.Id);
            //            foreach (var renglonbloqueo in bloqueosmanuales)
            //            {
            //                Context.Bloqueos.Remove(renglonbloqueo);
            //            }
            //            Context.LiquidacionesRenglones.Remove(renglon);
            //        }
            //        var contribuciones = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == liquidacionid && x.Persona.Persona.Id == bloqueo.Persona.Id && x.Concepto.ContribucionPatronal == true);
            //        foreach (var renglon in renglones)
            //        {
            //            bloqueo.Importe = bloqueo.Importe + renglon.Importe;
            //            var bloqueosmanuales = Context.Bloqueos.Where(x => x.Renglon.Id == renglon.Id);
            //            foreach (var renglonbloqueo in bloqueosmanuales)
            //            {
            //                Context.Bloqueos.Remove(renglonbloqueo);
            //            }
            //            Context.LiquidacionesRenglones.Remove(renglon);
            //        }
            //        Context.Bloqueos.Update(bloqueo);
            //    }
            //}
            //Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se Procesaron corretamente los Bloqueos!!!");
            ViewBag.CantidadProcesados = Context.Bloqueos.Count(x => x.Liquidacion.Id == liquidacionid);
            ViewBag.TiempoProcesamiento = Convert.ToInt32((DateTime.Now - arranca).TotalMinutes);
            return PartialView(liquidacionmensual);
        }
        public void LiquidaIndividual(Int64 PersonaId, int LiquidacionId)
        {
            var liquidacion = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Persona.Id == PersonaId && x.Liquidacion.Id == LiquidacionId);
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            if (liquidacion==null)
            {
                var personaerror = Context.Personas.Find(PersonaId);
                AddPageAlerts(PageAlertType.Error, "DNI: "+personaerror.DNI.ToString()+" - "+personaerror.Apellido+", "+personaerror.Nombres+" Sin Liquidacion!!!");
                return;
            }
            var persona = liquidacion.Persona.Id;
            if (liquidacion.Persona.Baja < liquidacion.Liquidacion.FechaPeriodoInicio && liquidacion.Persona.Baja != null)
            {
                var cetificadoborrar = Context.CertificacionesGanancias.FirstOrDefault(x => x.LiquidacionPersona.Id == liquidacion.Id);
                if (cetificadoborrar != null)
                {
                    Context.CertificacionesGanancias.Remove(cetificadoborrar);
                }
                var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == liquidacion.Id);
                Context.LiquidacionesRenglones.RemoveRange(renglones);
                Context.LiquidacionesPersonas.Remove(liquidacion);
                return;
            }
            else
            {
                if (liquidacion.Liquidacion.LiquidandoGlobal == null)
                {
                        if (liquidacion.Liquidacion.Tipo.Id != 7)
                        {
                            servicio.LiquidaHaberes(liquidacion.Liquidacion.Id, liquidacion.Persona.Id, 0, 0);
                        }
                        Context.SaveChanges();
                        servicio.ProcesaFinal(liquidacion.Persona.Id, liquidacion.Liquidacion.Id);
                        if ((liquidacion.Liquidacion.Tipo.Principal == true || liquidacion.LiquidaHaberesComplementaria == true || liquidacion.Liquidacion.Tipo.Id == 7) && liquidacion.Persona.Id == Context.LiquidacionesPersonas.OrderBy(x => x.Persona.NOU).FirstOrDefault(x => x.Persona.Id == PersonaId).Persona.Id)
                        {
                            Context.LiquidacionesRenglones.RemoveRange(Context.LiquidacionesRenglones.Where(x => x.Persona.Id == liquidacion.Id && x.Concepto.SubCodigo.Trim() == "" && (x.Concepto.Codigo == 300 || x.Concepto.Codigo == 5300)));
                            List<string> Lista = new List<string>();
                            Lista.Add(liquidacion.Persona.Cuil);
                            servicio.LiquidaGanancias(LiquidacionId, Lista);
                            servicio.ProcesaEmbargosConGanancias(liquidacion.Id, LiquidacionId);
                        }
                    ViewBag.PersonalId = PersonaId;
                    ViewBag.LiquidacionId = LiquidacionId;
                }
                else
                {
                    AddPageAlerts(PageAlertType.Error, "Lioquidando Haberes Global Espere Unos Minutos!!!");
                    return;
                }
            }
            return;
        }

        [ValidarPermisos]
        public IActionResult _DescargaPlantilla()
        {
            return File("/Plantillas/PlantillaBloqueos.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaBloqueos.xlsx");
        }
        [ValidarPermisos]
        public ActionResult _ImportaDesdeExcel(int liquidacionId)
        {
            ImportaExcelDTO importa = new ImportaExcelDTO();
            importa.Id = liquidacionId;
            return PartialView(importa);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _ImportaDesdeExcel(ImportaExcelDTO importa, IFormFile excel)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(importa.Id);
            var memoryStream = new MemoryStream();
            excel.CopyTo(memoryStream);
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    var liquidacionpersona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == importa.Id && x.Persona.NOU == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                    if (liquidacionpersona == null)
                    {
                        liquidacionpersona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == importa.Id && x.Persona.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                    }
                    if (liquidacionpersona == null)
                    {
                        AddPageAlerts(PageAlertType.Error, "NOU/DNI Inexistente:" + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index", "BloqueosHaberes");
                    }
                    var persona = liquidacionpersona.Persona;
                    var bloqueoexistente = Context.Bloqueos.FirstOrDefault(x => x.Persona.Id == persona.Id && x.Liquidacion.Id == liquidacion.Id);
                    if (bloqueoexistente != null)
                    {
                        AddPageAlerts(PageAlertType.Error, "Fila Incorrecta NOU: " + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString() + " - Bloqueo Ya Existente!!!");
                    }
                    //                    try
                    {
                        Bloqueos bloqueo = new Bloqueos();
                        bloqueo.Liquidacion = liquidacion;
                        bloqueo.Persona = persona;
                        bloqueo.Haberes = true;
                        bloqueo.Importe = Convert.ToDecimal((double)workSheet.Cells[renglon, 4].Value);
                        if (workSheet.Cells[renglon, 2].Value != null)
                        {
                            var concepto = Context.ConceptosHaberes.FirstOrDefault();
                            if (workSheet.Cells[renglon, 3].Value != null)
                            {
                                concepto = Context.ConceptosHaberes.FirstOrDefault(x => x.Codigo == (double)workSheet.Cells[renglon, 2].Value && x.SubCodigo == workSheet.Cells[renglon, 3].Value.ToString());
                            }
                            else
                            {
                                concepto = Context.ConceptosHaberes.FirstOrDefault(x => x.Codigo == (double)workSheet.Cells[renglon, 2].Value && x.SubCodigo == "");
                            }
                            if (concepto != null)
                            {
                                bloqueo.Concepto = concepto;
                            }
                            var haber = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == importa.Id && x.Persona.Persona.Id == persona.Id && x.Concepto.Codigo == concepto.Codigo && x.Concepto.SubCodigo == concepto.SubCodigo);
                            decimal abloquear = bloqueo.Importe;
                            foreach (var renglonliquidado in haber)
                            {
                                if (abloquear > 0)
                                {
                                    if (abloquear > renglonliquidado.Importe)
                                    {
                                        renglonliquidado.ImporteBloqueado = renglonliquidado.Importe;
                                    }
                                    else
                                    {
                                        renglonliquidado.ImporteBloqueado = abloquear;
                                    }
                                    abloquear = abloquear - renglonliquidado.ImporteBloqueado;
                                    Context.LiquidacionesRenglones.Update(renglonliquidado);
                                }
                            }
                        }
                        else
                        {
                            var personamodifica = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == importa.Id && x.Persona.Id == persona.Id);
                            personamodifica.Bloqueado = true;
                        }
                        bloqueo.Motivo = workSheet.Cells[renglon, 5].Value.ToString();
                        Context.Bloqueos.Add(bloqueo);
                    }
                    //                  catch
                    //{
                    //    AddPageAlerts(PageAlertType.Error, "Fila Incorrecta DNI: " + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                    //    return RedirectToAction("Index", "BloqueosHaberes");
                    //}
                }
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Success, (iRowCnt - 2).ToString() + " Bloqueos Importados Con Exito!!!!");
                return RedirectToAction("Index", "BloqueosHaberes");
            }
        }
        [ValidarPermisos]
        public IActionResult _Recibo(int Id)
        {
            var bloqueo = Context.Bloqueos.Find(Id);
            var persona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Persona.Id == bloqueo.Persona.Id && x.Liquidacion.Id==bloqueo.Liquidacion.Id);
            string parametros = "";
            parametros = "&personaid=" + persona.Persona.Id;
            parametros += "&id=" + persona.Id.ToString();
            parametros += "&periodoinicial=0";
            parametros += "&periodofinal=0";
            parametros += "&completo=1";
            parametros += "&Provisorio=0";
            var recibo = new Recibo();
            recibo.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("RecibosHaberesPersonaULh", parametros, "PDF", Context));
            return PartialView(recibo);
        }
        [ValidarPermisos]
        public ActionResult _LiquidaIndividual(int BloqueoId, int LiquidacionId)
        {
            var usuario = _common.TraePersona();
            var bloqueo = Context.Bloqueos.Find(BloqueoId);
            bloqueo.Importe = 0;
            Context.Bloqueos.Update(bloqueo);
            bloqueo.Persona.Baja = bloqueo.BajaPersona;
            bloqueo.Persona.BajaReal = bloqueo.BajaPersonaReal;
            bloqueo.Persona.TipoBaja = bloqueo.TipoBaja;
            Context.Personas.Update(bloqueo.Persona);
            var evento = new PersonasEventos();
            evento.Aprobado = DateTime.Now;
            evento.Descripcion = "Genera Baja Por Bloqueo Automatica: Baja: " + Convert.ToDateTime(bloqueo.BajaPersona).ToString("dd/MM/yyyy") + " - Baja Real: " + Convert.ToDateTime(bloqueo.BajaPersonaReal).ToString("dd/MM/yyyy") + " Tipo Baja: " + bloqueo.TipoBaja.Nombre;
            evento.FechaHora = DateTime.Now;
            evento.Tipo = Context.TiposEventos.Find(3);
            evento.Usuario = usuario;
            evento.IP = common.TraeIP(Request);
            evento.Persona = bloqueo.Persona;
            evento.UsuarioAprobador = usuario;
            Context.PersonasEventos.Add(evento);
            Context.SaveChanges();
            var liquidacion = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Persona.Id == bloqueo.Persona.Id && x.Liquidacion.Id == LiquidacionId);
            if (liquidacion==null)
            {
                AddPageAlerts(PageAlertType.Error, "Persona Dada de Baja sin liquidacion en Liquidaciones Previa!!!");
                return PartialView();
            }
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            var persona = liquidacion.Persona.Id;
            if (liquidacion.Persona.Baja < liquidacion.Liquidacion.FechaPeriodoInicio && liquidacion.Persona.Baja != null)
            {
                Context.CertificacionesGanancias.Remove(Context.CertificacionesGanancias.FirstOrDefault(x => x.LiquidacionPersona.Id == liquidacion.Id));
                var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == liquidacion.Id);
                Context.LiquidacionesRenglones.RemoveRange(renglones);
                Context.LiquidacionesPersonas.Remove(liquidacion);
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Error, "Persona No Liquidable Dada de Baja en Liquidaciones Previa!!!");
                return PartialView();
            }
            else
            {
                if (liquidacion.Liquidacion.LiquidandoGlobal == null)
                {
                        if (liquidacion.Liquidacion.Tipo.Id != 7)
                        {
                            servicio.LiquidaHaberes(liquidacion.Liquidacion.Id, liquidacion.Persona.Id, 0, 0);
                        }
                        Context.SaveChanges();
                        servicio.ProcesaFinal(liquidacion.Persona.Id, liquidacion.Liquidacion.Id);
                        if ((liquidacion.Liquidacion.Tipo.Principal == true || liquidacion.LiquidaHaberesComplementaria == true || liquidacion.Liquidacion.Tipo.Id == 7) && liquidacion.Persona.Id == Context.LiquidacionesPersonas.OrderBy(x => x.Persona.NOU).FirstOrDefault(x => x.Persona.Id == bloqueo.Persona.Id).Persona.Id)
                        {
                            Context.LiquidacionesRenglones.RemoveRange(Context.LiquidacionesRenglones.Where(x => x.Persona.Id == liquidacion.Id && x.Concepto.SubCodigo.Trim() == "" && (x.Concepto.Codigo == 300 || x.Concepto.Codigo == 5300)));
                            List<string> Lista = new List<string>();
                            Lista.Add(liquidacion.Persona.Cuil);
                            servicio.LiquidaGanancias(LiquidacionId, Lista);
                            servicio.ProcesaEmbargosConGanancias(liquidacion.Id, LiquidacionId);
                        }
                    ViewBag.PersonalId = bloqueo.Persona.Id ;
                    ViewBag.LiquidacionId = LiquidacionId;
                }
                else
                {
                    AddPageAlerts(PageAlertType.Error, "Lioquidando Haberes Global Espere Unos Minutos!!!");
                    return PartialView();
                }
            }
            ViewBag.DatosPersona = liquidacion.Persona.Categoria.CodigoCGE.ToString() + " - " + liquidacion.Persona.Categoria.Abreviatura + " - " + liquidacion.Persona.Apellido + ", " + liquidacion.Persona.Nombres + " - DNI: " + liquidacion.Persona.DNI.ToString() + " - NOU: " + liquidacion.Persona.NOU.ToString();
            return PartialView();
        }
    }
}