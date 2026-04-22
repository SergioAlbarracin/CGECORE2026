using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System.Threading.Tasks;
using System;
using DAL.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using OfficeOpenXml;
using QRCoder;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using EspacioSAF20.Services;

namespace EspacioSAF20.Controllers
{
    public class SolicitudesPresupuestariasController : BaseController
    {
        ApiIntranetEA api = new ApiIntranetEA();
        public SolicitudesPresupuestariasController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            ViewBag.PermiteImportar = false;
            if (_common.TraePersona().PerfilSAF.NivelEjercito==true)
            {
                ViewBag.PermiteImportar = true;
            }
            ViewBag.Ejercicios = Context.Ejercicios.OrderByDescending(x => x.Ejercicio).Select(g => new SelectListItem() { Text = g.Ejercicio.ToString(), Value = g.Id.ToString()});
            return View();
        }
        public IActionResult IndexRenglones(int Id)
        {
            @ViewBag.CabeceraId = Id;
            var cabecera = Context.SolicitudesPresupuestarias.Find(Id);
            if (cabecera.Estado.Id==1)
            {
                ViewBag.PermiteEditar = true;
            }
            else
            {
                ViewBag.PermiteEditar = false;
            }
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult SolicitudesPresupestariasDataTable(int ejercicioId)
        {
            var persona = _common.TraePersona();
            var solicitudesPresupuestarias = Context.SolicitudesPresupuestarias
                .Where(x => x.FechaBaja == null && x.Ejercicio.Id == ejercicioId && (x.SAF.Id== persona.Unidad.SAF.Id || persona.PerfilSAF.NivelEjercito==true))
                .OrderBy(x => x.Id)
                .Select(x => new SolicitudesPresupuestariasDTO
                {
                    Id = x.Id,
                    Tipo = x.Tipo.Nombre,
                    Estado = x.Estado.Nombre,
                    Descripcion = x.Descripcion,
                    Fecha = x.FechaHora,
                    ConDocumentacion=x.DocumentacionRespaldatoria==null?false:true
                });
            return DataTable(solicitudesPresupuestarias);
        }
        [ValidarPermisos]
        public IActionResult SolicitudesPresupestariasRenglonesDataTable(int id)
        {
            var renglones = Context.SolicitudesPresupuestariasRenglones.Where(x => x.Cabecera.Id == id).OrderBy(x => x.Estructura.FuenteFinanciamiento.Codigo).ThenBy(x => x.Estructura.SubPrograma.Programa.Codigo).Select(x => new SolicitudesPresupuestariasRenglonesDTO {Inciso=x.IPP.Inciso.ToString(),PartidaParcial=x.IPP.PartidaParcial.ToString(),PartidaPrincipal=x.IPP.PartidaPrincipal.ToString(), Actividad=x.Estructura.Actividades.Codigo,ActividadInterna=x.Estructura.ActividaInterna.Codigo,Compromiso=x.Compromiso,Credito=x.Credito,DevengadoMes1=x.DevengadoMes1,DevengadoMes2=x.DevengadoMes2,DevengadoMes3=x.DevengadoMes3,FF=x.Estructura.FuenteFinanciamiento.Codigo,Id=x.Id,Moneda=x.Estructura.Moneda.Codigo,Obra=x.Estructura.Obra.Codigo,Programa=x.Estructura.SubPrograma.Programa.Codigo,Proyecto=x.Estructura.Obra.Proyectos.Codigo,SubPrograma=x.Estructura.SubPrograma.Codigo,Tarea=x.Estructura.Tareas.Codigo,UbicacionGeografica=x.Estructura.UbicacionGeografica.Codigo });
            return DataTable(renglones);
        }

        [ValidarPermisos]
        public ActionResult _Create()
        {
            ViewBag.TiposSolicitudes = Context.TiposSolicitudesPresupuestarias.Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            var solicitud = new SolicitudesPresupuestarias();
            solicitud.FechaHora = DateTime.Now;
            return PartialView(solicitud);
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Create(SolicitudesPresupuestarias solicitudesPresupuestarias, IFormFile documentacion)
        {
            try
            {
                ModelState.Remove("Id");

                if (ModelState.IsValid)
                {
                    solicitudesPresupuestarias.UsuarioSAF = _common.TraePersona();
                    solicitudesPresupuestarias.SAF = solicitudesPresupuestarias.UsuarioSAF.Unidad.SAF;
                    solicitudesPresupuestarias.Tipo = Context.TiposSolicitudesPresupuestarias.Find(solicitudesPresupuestarias.Tipo.Id);
                    solicitudesPresupuestarias.Ejercicio = Context.Ejercicios.FirstOrDefault(x => x.Ejercicio == DateTime.Today.Year);
                    solicitudesPresupuestarias.Estado = Context.EstadosSolicitudesPresupuestarias.Find(1);
                    if (documentacion != null)
                    {
                        if (documentacion.FileName.ToUpper().Contains(".PDF")==false)
                        {
                            AddPageAlerts(PageAlertType.Error, "Debe Seleccionar un Archivo PDF como Documentacion Respaldatoria!!!");
                            return RedirectToAction("Index", "SolicitudesPresupuestarias");
                        }
                        var memoryStream = new MemoryStream();
                        documentacion.CopyTo(memoryStream);
                        solicitudesPresupuestarias.DocumentacionRespaldatoria = memoryStream.ToArray();
                    }
                    Context.SolicitudesPresupuestarias.Add(solicitudesPresupuestarias);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se cargo correctamente la Solicitud Presupuestaria");
                    return RedirectToAction("Index", "SolicitudesPresupuestarias");
                }
                else
                {
                    return PartialView(solicitudesPresupuestarias);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al agregar la Solicitud Presupuestaria. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "SolicitudesPresupuestarias");
            }
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            try
            {
                var solicitudesPresupuestarias = Context.SolicitudesPresupuestarias.Find(id);
                solicitudesPresupuestarias.FechaBaja = DateTime.Now;
                solicitudesPresupuestarias.UsuarioBaja = _common.TraePersona();

                Context.SolicitudesPresupuestarias.Update(solicitudesPresupuestarias);
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception)
            {
                return RedirectToAction("Index", "SolicitudesPresupuestarias");
            }
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            var solicitudesPresupuestarias = Context.SolicitudesPresupuestarias.Find(id);
            ViewBag.TiposSolicitudes = Context.TiposSolicitudesPresupuestarias.Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(solicitudesPresupuestarias);
        }
        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Edit(SolicitudesPresupuestarias solicitudesPresupuestarias, IFormFile documentacion)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var d = Context.SolicitudesPresupuestarias.Find(solicitudesPresupuestarias.Id);
                    d.Id = solicitudesPresupuestarias.Id;
                    d.FechaHora = solicitudesPresupuestarias.FechaHora;
                    d.Tipo = Context.TiposSolicitudesPresupuestarias.Find(solicitudesPresupuestarias.Tipo.Id);
                    d.Descripcion = solicitudesPresupuestarias.Descripcion;
                    d.UsuarioSAF = _common.TraePersona();
                    if (documentacion != null)
                    {
                        if (documentacion.FileName.ToUpper().Contains(".PDF") == false)
                        {
                            AddPageAlerts(PageAlertType.Error, "Debe Seleccionar un Archivo PDF como Documentacion Respaldatoria!!!");
                            return RedirectToAction("Index", "SolicitudesPresupuestarias");
                        }
                        var memoryStream = new MemoryStream();
                        documentacion.CopyTo(memoryStream);
                        d.DocumentacionRespaldatoria = memoryStream.ToArray();
                    }
                    Context.SolicitudesPresupuestarias.Update(d);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se modifico corretamente la Solicitud Presupuestarias");
                    return RedirectToAction("Index", "SolicitudesPresupuestarias");
                

                }
                else
                {
                    return PartialView(solicitudesPresupuestarias);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al modificar la Solicitud Presupuestaria. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "SolicitudesPresupuestarias");
            }
        }
        [ValidarPermisos]
        public ActionResult _CreateRenglon(int Id, bool CopiaAnterior)
        {
            SolicitudesPresupuestariasRenglones renglon = new SolicitudesPresupuestariasRenglones();
            var cabecera = Context.SolicitudesPresupuestarias.Find(Id);
            renglon.Cabecera = cabecera;
            var ultimorenglon = Context.SolicitudesPresupuestariasRenglones.OrderByDescending(x => x.Id).FirstOrDefault(x => x.Cabecera.Id == Id);
            if (CopiaAnterior == true && ultimorenglon != null)
            {
                renglon.Estructura = ultimorenglon.Estructura;
            }
            else
            {
                renglon.Estructura= Context.EstructurasProgramaticas.OrderBy(x => x.FuenteFinanciamiento.Codigo).ThenBy(x => x.SubPrograma.Programa.Codigo).ThenBy(x => x.Actividades.Codigo).FirstOrDefault(x => x.Ejercicio.Id == cabecera.Ejercicio.Id && x.ActividaInterna.SAF.Id == _common.TraePersona().Unidad.SAF.Id);
            }
            ViewBag.Estructuras = Context.EstructurasProgramaticas.Where(x => x.Ejercicio.Id == cabecera.Ejercicio.Id && x.ActividaInterna.SAF.Id == _common.TraePersona().Unidad.SAF.Id).OrderBy(x => x.FuenteFinanciamiento.Codigo).ThenBy(x => x.SubPrograma.Programa.Codigo).ThenBy(x => x.Actividades.Codigo).Select(g => new SelectListItem() { Text = "FF: " + g.FuenteFinanciamiento.Codigo + " - Pr: " + g.SubPrograma.Programa.Codigo + " - Sp: " + g.SubPrograma.Codigo + " - Act: " + g.Actividades.Codigo + " - Mon: " + g.Moneda.Codigo + " - Ug: " + g.UbicacionGeografica.Codigo, Value = g.Id.ToString() });
            ViewBag.IPP = Context.ClasificadorGastos.OrderBy(x => x.Inciso).ThenBy(x => x.PartidaPrincipal).ThenBy(x => x.PartidaParcial).Select(g => new SelectListItem() { Text = g.Inciso.ToString() + "." + g.PartidaPrincipal.ToString() + "." + g.PartidaParcial.ToString(), Value = g.Id.ToString() });
            return PartialView(renglon);
        }
        [ValidarPermisos]
        public ActionResult _EditRenglon(int Id)
        {
            var renglon = Context.SolicitudesPresupuestariasRenglones.Find(Id);
            var cabecera = renglon.Cabecera;
            ViewBag.Estructuras = Context.EstructurasProgramaticas.Where(x => x.Ejercicio.Id == cabecera.Ejercicio.Id && x.ActividaInterna.SAF.Id == _common.TraePersona().Unidad.SAF.Id).OrderBy(x=>x.FuenteFinanciamiento.Codigo).ThenBy(x=>x.SubPrograma.Programa.Codigo).ThenBy(x=>x.Actividades.Codigo).Select(g => new SelectListItem() { Text = "FF: "+g.FuenteFinanciamiento.Codigo + " - Pr: " + g.SubPrograma.Programa.Codigo + " - Sp: " + g.SubPrograma.Codigo + " - Act: " + g.Actividades.Codigo+" - Mon: "+g.Moneda.Codigo+" - Ug: "+g.UbicacionGeografica.Codigo, Value = g.Id.ToString() });
            ViewBag.IPP = Context.ClasificadorGastos.OrderBy(x => x.Inciso).ThenBy(x => x.PartidaPrincipal).ThenBy(x => x.PartidaParcial).Select(g => new SelectListItem() { Text = g.Inciso.ToString() + "." + g.PartidaPrincipal.ToString()+"."+g.PartidaParcial.ToString(), Value = g.Id.ToString() });
            return PartialView(renglon);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _CreateRenglon(SolicitudesPresupuestariasRenglones renglon)
        {
            var cabecera = Context.SolicitudesPresupuestarias.Find(renglon.Cabecera.Id);
            renglon.Id = 0;
            renglon.Cabecera = cabecera;
            renglon.Estructura = Context.EstructurasProgramaticas.Find(renglon.Estructura.Id);
            renglon.IPP = Context.ClasificadorGastos.Find(renglon.IPP.Id);
            Context.SolicitudesPresupuestariasRenglones.Add(renglon);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se cargo correctamente el Renglon");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _EditRenglon(SolicitudesPresupuestariasRenglones renglon)
        {
            var d = Context.SolicitudesPresupuestariasRenglones.Find(renglon.Id);
            d.Compromiso = renglon.Compromiso;
            d.Credito = renglon.Credito;
            d.Descripcion = renglon.Descripcion;
            d.DevengadoMes1 = renglon.DevengadoMes1;
            d.DevengadoMes2 = renglon.DevengadoMes2;
            d.DevengadoMes3 = renglon.DevengadoMes3;
            d.Estructura = Context.EstructurasProgramaticas.Find(renglon.Estructura.Id);
            d.IPP = Context.ClasificadorGastos.Find(renglon.IPP.Id);
            Context.SolicitudesPresupuestariasRenglones.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se actualizo correctamente el Renglon");
            return Ok();
        }
        [ValidarPermisos]
        public ActionResult _ImportaDesdeExcel(int id)
        {
            ImportaExcelDTO importa = new ImportaExcelDTO();
            importa.Id = id;
            return PartialView(importa);
        }
        [ValidarPermisos]
        public IActionResult _DescargaPlantilla()
        {
            return File("/Plantillas/PlantillaSolicitudPresupuestaria.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaSolicitudPresupuestaria.xlsx");
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _ImportaDesdeExcel(ImportaExcelDTO importa, IFormFile excel)
        {
            var cabecera = Context.SolicitudesPresupuestarias.Find(importa.Id);
            if (importa.BorraRenglonesExistentes == true)
            {
                var renglones = Context.SolicitudesPresupuestariasRenglones.Where(x => x.Cabecera.Id == importa.Id);
                Context.SolicitudesPresupuestariasRenglones.RemoveRange(renglones);
                Context.SaveChanges();
            }
            var memoryStream = new MemoryStream();
            excel.CopyTo(memoryStream);
            List<LiquidacionesPersonas> lista = new List<LiquidacionesPersonas>();
            using (var package = new ExcelPackage(memoryStream))
            {
                int cantidad = 0;
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    var estructura = Context.EstructurasProgramaticas.FirstOrDefault(x => x.FechaBaja==null &&
                        x.FuenteFinanciamiento.Codigo == workSheet.Cells[renglon, 1].Value.ToString()
                        && x.SubPrograma.Programa.Codigo== workSheet.Cells[renglon, 2].Value.ToString()
                        && x.SubPrograma.Codigo == workSheet.Cells[renglon, 3].Value.ToString()
                        && x.Actividades.Codigo == workSheet.Cells[renglon, 4].Value.ToString()
                        && x.ActividaInterna.Codigo == workSheet.Cells[renglon, 5].Value.ToString()
                        && x.Obra.Proyectos.Codigo == workSheet.Cells[renglon, 7].Value.ToString()
                        && x.Obra.Codigo == workSheet.Cells[renglon, 8].Value.ToString()
                        && x.UbicacionGeografica.Codigo== workSheet.Cells[renglon, 9].Value.ToString()
                        && x.Moneda.Codigo == workSheet.Cells[renglon, 10].Value.ToString()
                        );
                    if (estructura == null)
                    {
                        AddPageAlerts(PageAlertType.Error, "Estructura Programatica Inexistente Renglon: " + renglon.ToString() + "!!!!");
                        return RedirectToAction("Index");
                    }
                    var clasificador = Context.ClasificadorGastos.FirstOrDefault(x => 
                        x.Inciso == Convert.ToInt16(workSheet.Cells[renglon, 11].Value)
                        && x.PartidaPrincipal == Convert.ToInt16(workSheet.Cells[renglon, 12].Value)
                        && x.PartidaParcial == Convert.ToInt16(workSheet.Cells[renglon, 13].Value)
                        );
                    if (clasificador == null)
                    {
                        AddPageAlerts(PageAlertType.Error, "IPP Inexistente Renglon: " + renglon.ToString() + "!!!!");
                        return RedirectToAction("Index");
                    }
                    var renglonnuevo = new SolicitudesPresupuestariasRenglones();
                    renglonnuevo.Cabecera = cabecera;
                    renglonnuevo.IPP = clasificador;
                    renglonnuevo.Estructura = estructura;
                    renglonnuevo.Credito = Convert.ToDecimal(workSheet.Cells[renglon, 14].Value);
                    renglonnuevo.Compromiso= Convert.ToDecimal(workSheet.Cells[renglon, 15].Value);
                    renglonnuevo.DevengadoMes1 = Convert.ToDecimal(workSheet.Cells[renglon, 16].Value);
                    renglonnuevo.DevengadoMes2 = Convert.ToDecimal(workSheet.Cells[renglon, 17].Value);
                    renglonnuevo.DevengadoMes3 = Convert.ToDecimal(workSheet.Cells[renglon, 18].Value);
                    renglonnuevo.Descripcion = workSheet.Cells[renglon, 19].Value.ToString();
                    Context.SolicitudesPresupuestariasRenglones.Add(renglonnuevo);
                    cantidad = cantidad + 1;
                }
                Context.SaveChanges();
                if (cantidad > 0)
                {
                    AddPageAlerts(PageAlertType.Success, cantidad.ToString() + " Importacion de Renglones Realizada Correctamente!!!");
                }
                else
                {
                    AddPageAlerts(PageAlertType.Error, "Ningun Renglon Agregado!!!");
                }
            }
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public ActionResult _ImportaDesdeExcelGlobal(int id)
        {
            ImportaExcelDTO importa = new ImportaExcelDTO();
            importa.Id = id;
            return PartialView(importa);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _ImportaDesdeExcelGlobal(ImportaExcelDTO importa, IFormFile excel)
        {
            string errores = "";
            if (importa.BorraRenglonesExistentes == true)
            {
                var renglones = Context.SolicitudesPresupuestarias.Where(x => x.Ejercicio.Id == 8);
                foreach (var cabecera in renglones)
                {
                    cabecera.FechaBaja = DateTime.Now;
                    cabecera.UsuarioBaja = _common.TraePersona();
                    Context.SolicitudesPresupuestarias.Update(cabecera);
                }
                Context.SaveChanges();
            }
            var memoryStream = new MemoryStream();
            excel.CopyTo(memoryStream);
            List<LiquidacionesPersonas> lista = new List<LiquidacionesPersonas>();
            using (var package = new ExcelPackage(memoryStream))
            {
                int cantidad = 0;
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    if (workSheet.Cells[renglon, 1].Value== null)
                    {
                        continue;
                    }
                    var saf=Context.Unidades.FirstOrDefault(x => x.Codigo.Replace("U","").Trim() == workSheet.Cells[renglon, 1].Value.ToString().Trim());
                    if (saf.SAF == null)
                    {
                        errores += "SAF Inexistente Renglon: " + renglon.ToString();
                        continue;
                    }
                    
                    var planilla = Context.SolicitudesPresupuestarias.FirstOrDefault(x => x.Ejercicio.Id == 8 && x.SAF.Id == saf.SAF.Id && x.FechaBaja==null);
                    if (planilla==null)
                    {
                        planilla = new SolicitudesPresupuestarias();
                        planilla.SAF=saf.SAF;
                        planilla.Descripcion= saf.SAF.Nombre +" - 1er Trimestre 2026";
                        planilla.Tipo = Context.TiposSolicitudesPresupuestarias.Find(1);
                        planilla.Ejercicio = Context.Ejercicios.Find(8);
                        planilla.FechaHora = DateTime.Now;
                        planilla.ApobadoFecha=DateTime.Now;
                        planilla.AprobadoPor= _common.TraePersona();    
                        planilla.EnviadoPor = _common.TraePersona();
                        planilla.FechaHoraEnviadoCGE = DateTime.Now;
                        planilla.Estado = Context.EstadosSolicitudesPresupuestarias.Find(3);
                        Context.SolicitudesPresupuestarias.Add(planilla);
                        Context.SaveChanges();
                    }
                    var estructura = Context.EstructurasProgramaticas.FirstOrDefault(x => x.FechaBaja==null &&
                        x.FuenteFinanciamiento.Nombre == workSheet.Cells[renglon, 2].Value.ToString()
                        && x.Ejercicio.Id == planilla.Ejercicio.Id
                        && x.SubPrograma.Programa.Codigo == workSheet.Cells[renglon, 5].Value.ToString()
                        && x.SubPrograma.Codigo == workSheet.Cells[renglon, 7].Value.ToString()
                        && x.Actividades.Codigo == workSheet.Cells[renglon, 6].Value.ToString()
                        && x.ActividaInterna.Codigo == workSheet.Cells[renglon, 4].Value.ToString().Trim().Replace("A","").Replace("F","")
                        && x.Obra.Proyectos.Codigo == workSheet.Cells[renglon, 8].Value.ToString()
                        && x.Obra.Codigo == workSheet.Cells[renglon, 9].Value.ToString()
                        && x.UbicacionGeografica.Codigo == workSheet.Cells[renglon, 15].Value.ToString()
                        && x.Moneda.Codigo == workSheet.Cells[renglon, 14].Value.ToString()
                        && x.Tareas.Codigo == workSheet.Cells[renglon, 10].Value.ToString()
                        );
                    if (estructura == null)
                    {
                        AddPageAlerts(PageAlertType.Error, "Combinacion Renglon:"+renglon.ToString()+" FF:"+ workSheet.Cells[renglon, 2].Value.ToString()+" Prog: "+ workSheet.Cells[renglon, 5].Value.ToString()+" Act:"+ workSheet.Cells[renglon, 6].Value.ToString()+" Act Int: "+ workSheet.Cells[renglon, 4].Value.ToString().Trim().Replace("A", "").Replace("F", "")+" - UG: "+ workSheet.Cells[renglon, 15].Value.ToString()+" Mon: "+ workSheet.Cells[renglon, 14].Value.ToString()+" Tarea:" + workSheet.Cells[renglon, 10].Value.ToString()+" No Encontrada");
                        return RedirectToAction("index");
                    }
                    var clasificador = Context.ClasificadorGastos.FirstOrDefault(x =>
                        x.Inciso == Convert.ToInt16(workSheet.Cells[renglon, 11].Value)
                        && x.PartidaPrincipal == Convert.ToInt16(workSheet.Cells[renglon, 12].Value)
                        && x.PartidaParcial == Convert.ToInt16(workSheet.Cells[renglon, 13].Value)
                        );
                    if (clasificador == null)
                    {
                        AddPageAlerts(PageAlertType.Error, "IPP Inexistente Renglon: " + renglon.ToString() + "!!!!");
                        continue;
                    }
                    var renglonnuevo = new SolicitudesPresupuestariasRenglones();
                    renglonnuevo.Cabecera = planilla;
                    renglonnuevo.IPP = clasificador;
                    renglonnuevo.Estructura = estructura;
                    renglonnuevo.Credito = Convert.ToDecimal(workSheet.Cells[renglon, 16].Value);
                    renglonnuevo.Compromiso = Convert.ToDecimal(workSheet.Cells[renglon, 17].Value);
                    renglonnuevo.DevengadoMes1 = Convert.ToDecimal(workSheet.Cells[renglon, 18].Value);
                    renglonnuevo.Descripcion = workSheet.Cells[renglon, 19].Value?.ToString();
                    Context.SolicitudesPresupuestariasRenglones.Add(renglonnuevo);
                    cantidad = cantidad + 1;
                    Context.SaveChanges();
                }
                if (errores!="")
                {
                    AddPageAlerts(PageAlertType.Error, errores);
                }
                if (cantidad > 0)
                {
                    AddPageAlerts(PageAlertType.Success, cantidad.ToString() + " Importacion de Renglones Realizada Correctamente!!!");
                }
                else
                {
                    AddPageAlerts(PageAlertType.Error, "Ningun Renglon Agregado!!!");
                }
            }
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public ActionResult _EnviaCGE(int Id)
        {
            var documento = Context.SolicitudesPresupuestarias.Find(Id);
            int firmas = Context.DocumentosFirmas.Count(x => x.Documento.Token == documento.Token && x.Baja == null && x.Firmada != null);
            if (firmas < 1)
            {
                AddPageAlerts(PageAlertType.Error, "Para Enviar Solicitud de Descuentos a CGE el Mismo debe Contar con las 3 Firmas Correspondientes!!!");
                return RedirectToAction("index");
            }
            documento.EnviadoPor = _common.TraePersona();
            documento.FechaHoraEnviadoCGE = DateTime.Now;
            documento.Estado = Context.EstadosSolicitudesPresupuestarias.Find(2);
            Context.SolicitudesPresupuestarias.Update(documento);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud Enviada CGE Con Exito!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public ActionResult _SolicitaFirma(int Id)
        {
            SolicitarFirmaDTO docu = new SolicitarFirmaDTO();
            docu.Id = Id;
            ViewBag.FirmantesFrecuentes = Context.FirmantesFrecuentes.Where(x => x.Baja == null && x.Usuario.DNI == Convert.ToInt64(User.Identity.Name)).OrderBy(x => x.Firmante.Apellido).ThenBy(x => x.Firmante.Nombres).Select(g => new SelectListItem() { Text = g.Firmante.Apellido + ", " + g.Firmante.Nombres + " - " + g.Cargo, Value = g.Firmante.DNI.ToString() });
            return PartialView(docu);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _SolicitaFirma(SolicitarFirmaDTO docu)
        {
            var documento = Context.SolicitudesPresupuestarias.Find(docu.Id);
            var firmante = Context.Personas.FirstOrDefault(x => x.DNI == docu.FirmanteDNI);
            string parametros = "&id=" + documento.Id.ToString();
            var solicitante = Context.Personas.Find(common.TraeUsuario(User.Identity.Name, Context).Id);
            byte[] Binario = common.Reporting("SolicitudPresupuestaria", parametros, "PDF", Context);
            DocumentosSubidaDTO docunentonuevo = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, Binario, documento.Descripcion, 22, docu.FirmanteDNI, null);
            documento.Token = docunentonuevo.Token;
            documento.QR = docunentonuevo.QR;
            Context.SolicitudesPresupuestarias.Update(documento);
            Context.SaveChanges();
            string html = "";
            html = "<br/>Estimado : " + firmante.Categoria.Abreviatura + " " + firmante.Apellido + ", " + firmante.Nombres + "<br/><br/>";
            html += "Nos Agrada Comunicarle que ha recibido en su bandeja de Firmas Un Documento segun detalle:<br/><br/>";
            html += "<b>Descripcion:</b> " + docu.Descripcion + "<br/>";
            html += "<b>Solicitante:</b> " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(firmante.Email, "Solicitud de Firma - Causante: " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres, html, "");
            if (docunentonuevo.Status == 200)
            {
                AddPageAlerts(PageAlertType.Success, "Firma solicitada Correctamente!!!");
            }
            else
            {
                AddPageAlerts(PageAlertType.Error, docu.Mensaje);
            }
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _Print(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeSolicitud(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            return new FileContentResult(common.Reporting("SolicitudPresupuestaria", parametros, "PDF", Context), "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _DocumentacionRespaldatoria(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeDocumentacion(int Id)
        {
            var documento = Context.SolicitudesPresupuestarias.Find(Id);
            return new FileContentResult(documento.DocumentacionRespaldatoria, "application/pdf");
        }
    }
}