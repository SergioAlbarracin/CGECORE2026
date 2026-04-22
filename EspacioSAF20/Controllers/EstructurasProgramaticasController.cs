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
using System.Collections.Generic;
using System.IO;
using Microsoft.CodeAnalysis.VisualBasic;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;

namespace EspacioSAF20.Controllers
{
    public class EstructurasProgramaticasController : BaseController
    {
        public EstructurasProgramaticasController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            ViewBag.Ejercicios = Context.Ejercicios.OrderByDescending(x => x.Ejercicio).Select(g => new SelectListItem() { Text = g.Ejercicio.ToString(), Value = g.Id.ToString()});
            return View();
        }
        [ValidarPermisos]
        public IActionResult EstructurasProgramaticasDataTable(int ejercicioId)
        {
            //var persona = _common.TraePersona();
            //pasamos los datos correspondientes al DTO
            var estructurasProgramaticas = Context.EstructurasProgramaticas.Where(x => x.FechaBaja == null && x.Ejercicio.Id == ejercicioId).OrderBy(x => x.FuenteFinanciamiento.Codigo).Select(x => new EstructurasProgramaticasDTO
            {
                Id = x.Id,
                FF = x.FuenteFinanciamiento.Codigo,
                Programa = x.Actividades.SubProgramas.Programa.Codigo,
                SubPrograma = x.Actividades.SubProgramas.Codigo,
                Actividad = x.Actividades.Codigo,
                Proyecto = x.Obra.Proyectos.Codigo,
                Obra = x.Obra.Codigo,
                ActividadInterna = x.ActividaInterna.Codigo,
                UbicacionGeografica = x.UbicacionGeografica.Codigo,
                Moneda = x.Moneda.Codigo,
                Tarea = x.Tareas.Nombre,
                Anexo=x.Anexo.Nombre,
                Ejercicio = x.Ejercicio.ToString()
            });
            return DataTable(estructurasProgramaticas);
        }

        [ValidarPermisos]
        public ActionResult _Create()
        {
            return PartialView();
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Create(EstructurasProgramaticas estructurasProgramaticas)
        {
            try
            {

                ModelState.Remove("Id");

                if (ModelState.IsValid)
                {
                    Context.EstructurasProgramaticas.Add(estructurasProgramaticas);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se cargo correctamente la Estructura Programática");
                    return RedirectToAction("Index", "EstructurasProgramaticas");
                }
                else
                {
                    return PartialView(estructurasProgramaticas);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al agregar la Estructura Programática. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "EstructurasProgramaticas");
            }
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            try
            {
                var estructurasProgramaticas = Context.EstructurasProgramaticas.Find(id);
                estructurasProgramaticas.FechaBaja = DateTime.Now;
                estructurasProgramaticas.UsuarioBaja = _common.TraePersona();

                Context.EstructurasProgramaticas.Update(estructurasProgramaticas);
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception)
            {
                return RedirectToAction("Index", "EstructurasProgramaticas");

            }
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            var estructurasProgramaticas = Context.EstructurasProgramaticas.Find(id);
            ViewBag.FuenteFinanciamiento = Context.FuentesFinanciamiento.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + " - " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.Ejercicios = Context.Ejercicios.OrderBy(x => x.Ejercicio).Select(g => new SelectListItem() { Text = g.Ejercicio.ToString(), Value = g.Id.ToString() });
            ViewBag.Actividades = Context.Actividades.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + " - " + g.SubProgramas.Programa.Codigo.ToString() + " - " + g.SubProgramas.Codigo, Value = g.Id.ToString()});
            ViewBag.ActividadesInternas = Context.ActividadesInternas.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + " - " + g.Nombre.ToString(), Value = g.Id.ToString() });
            ViewBag.Obras = Context.Obras.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text=g.Codigo.ToString()+ " - " + g.Nombre.ToString(), Value = g.Id.ToString()});
            ViewBag.Monedas = Context.Monedas.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + " - " + g.Nombre.ToString(), Value = g.Id.ToString()});            
            ViewBag.UbicacionesGeograficas = Context.UbicacionesGeograficas.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + " - " + g.Nombre.ToString(), Value = g.Id.ToString() } );
            return PartialView(estructurasProgramaticas);
        }
        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Edit(EstructurasProgramaticas estructurasProgramaticas)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var d = Context.EstructurasProgramaticas.Find(estructurasProgramaticas.Id);
                    d.FuenteFinanciamiento = Context.FuentesFinanciamiento.Find(estructurasProgramaticas.FuenteFinanciamiento.Id);
                    d.Ejercicio = Context.Ejercicios.Find(estructurasProgramaticas.Ejercicio.Id);
                    d.Actividades = Context.Actividades.Find(estructurasProgramaticas.Actividades.Id);
                    d.ActividaInterna = Context.ActividadesInternas.Find(estructurasProgramaticas.ActividaInterna.Id);
                    d.Obra = Context.Obras.Find(estructurasProgramaticas.Obra.Id);
                    d.Moneda = Context.Monedas.Find(estructurasProgramaticas.Moneda.Id);
                    d.SubPrograma.Programa = Context.Programas.Find(estructurasProgramaticas.SubPrograma.Programa.Id);
                    d.SubPrograma = Context.SubProgramas.Find(estructurasProgramaticas.SubPrograma.Id);
                    d.UbicacionGeografica = Context.UbicacionesGeograficas.Find(estructurasProgramaticas.UbicacionGeografica.Id);
                    d.FechaBaja = estructurasProgramaticas.FechaBaja;
                    d.UsuarioBaja = Context.Personas.Find(estructurasProgramaticas.UsuarioBaja.Id);

                    Context.EstructurasProgramaticas.Update(d);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se modifico corretamente la Estructura Programática");
                    return RedirectToAction("Index", "EstructurasProgramaticas");
                

                }
                else
                {
                    return PartialView(estructurasProgramaticas);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al modificar la Estructura Programática. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "EstructurasProgramaticas");
            }
        }
        [ValidarPermisos]
        public ActionResult _ImportaDesdeExcel(int Id)
        {
            ImportaExcelDTO importa = new ImportaExcelDTO();
            importa.Id = Id;
            return PartialView(importa);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _ImportaDesdeExcel(ImportaExcelDTO importa, IFormFile excel)
        {
            var ejercicio = Context.Ejercicios.FirstOrDefault(x=>x.Ejercicio==DateTime.Today.Year);
            var memoryStream = new MemoryStream();
            excel.CopyTo(memoryStream);
            List<ViaticosRenglones> lista = new List<ViaticosRenglones>();
            if (importa.BorraRenglonesExistentes==true)
            {
                var solicitudesExistentes = Context.SolicitudesPresupuestarias.Where(x => x.Ejercicio.Id == ejercicio.Id).ToList();
                foreach (var item in solicitudesExistentes)
                {
                    item.FechaBaja = DateTime.Now;
                    item.UsuarioBaja = _common.TraePersona();
                    Context.SolicitudesPresupuestarias.Update(item);
                }
                var estructurasExistentes = Context.EstructurasProgramaticas.Where(x => x.Ejercicio.Id == ejercicio.Id).ToList();
                foreach (var item in estructurasExistentes)
                {
                    item.FechaBaja = DateTime.Now;
                    item.UsuarioBaja = _common.TraePersona();
                    Context.EstructurasProgramaticas.Update(item);
                }
                Context.SaveChanges();
            }
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                string errores = "";
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    if (workSheet.Cells[renglon, 1].Value == null)
                    {
                        break;
                    }
                    try
                    {
                        var programa = Context.Programas.FirstOrDefault(x=>x.Codigo==workSheet.Cells[renglon, 1].Value.ToString().Trim());
                        var subprograma = Context.SubProgramas.FirstOrDefault(x => x.Programa.Codigo == workSheet.Cells[renglon, 1].Value.ToString().Trim() && x.Codigo=="0");
                        if (programa==null)
                        {
                            programa = new Programas();
                            programa.Nombre = workSheet.Cells[renglon, 1].Value.ToString().Trim();
                            programa.Numero = Convert.ToInt32(workSheet.Cells[renglon, 1].Value);
                            programa.Codigo = workSheet.Cells[renglon, 1].Value.ToString().Trim();
                            Context.Programas.Add(programa);
                            subprograma = new SubProgramas();
                            subprograma.Nombre = "Sin SubPrograma";
                            subprograma.Codigo = "0";
                            subprograma.Programa = programa;
                            Context.SubProgramas.Add(subprograma);
                            Context.SaveChanges();
                        }
                        var anexo=Context.Anexos.FirstOrDefault(x=>x.Nombre == workSheet.Cells[renglon, 13].Value.ToString().Trim());
                        if (anexo == null)
                        {
                            anexo = new Anexos();
                            anexo.Nombre = workSheet.Cells[renglon, 13].Value.ToString().Trim();
                            Context.Anexos.Add(anexo);
                            Context.SaveChanges();
                        }
                        var proyecto = Context.Proyectos.FirstOrDefault(x=> x.Codigo==workSheet.Cells[renglon, 2].Value.ToString().Trim());
                        if (proyecto == null)
                        {
                            proyecto = new Proyectos();
                            proyecto.Nombre = workSheet.Cells[renglon, 2].Value.ToString();
                            proyecto.Codigo = workSheet.Cells[renglon, 2].Value.ToString();
                            Context.Proyectos.Add(proyecto);
                            Context.SaveChanges();
                        }
                        var actividad = Context.Actividades.FirstOrDefault(x => x.Codigo == workSheet.Cells[renglon, 3].Value.ToString().Trim() && x.SubProgramas.Programa.Id==programa.Id);
                        if (actividad == null)
                        {
                            actividad = new Actividades();
                            actividad.Nombre = workSheet.Cells[renglon, 3].Value.ToString();
                            actividad.Codigo = workSheet.Cells[renglon, 3].Value.ToString();
                            actividad.SubProgramas = Context.SubProgramas.FirstOrDefault(x => x.Programa.Id == programa.Id && x.Codigo=="0");
                            Context.Actividades.Add(actividad);
                            Context.SaveChanges();
                        }
                        var obra = Context.Obras.FirstOrDefault(x => x.Codigo == workSheet.Cells[renglon, 4].Value.ToString().Trim() && x.Proyectos.Codigo==proyecto.Codigo);
                        if (obra == null)
                        {
                            obra = new Obras();
                            obra.Nombre = workSheet.Cells[renglon, 4].Value.ToString();
                            obra.Codigo = workSheet.Cells[renglon, 4].Value.ToString();
                            obra.Proyectos = proyecto;
                            Context.Obras.Add(obra);
                            Context.SaveChanges();
                        }
                        var fuente = Context.FuentesFinanciamiento.FirstOrDefault(x => x.Codigo == workSheet.Cells[renglon, 9].Value.ToString().Trim());
                        if (fuente == null)
                        {
                            fuente = new FuentesFinanciamiento();
                            fuente.Nombre = workSheet.Cells[renglon, 9].Value.ToString();
                            fuente.Codigo = workSheet.Cells[renglon, 9].Value.ToString();
                            Context.FuentesFinanciamiento.Add(fuente);
                            Context.SaveChanges();
                        }
                        var tarea = Context.Tareas.FirstOrDefault(x => x.Nombre == workSheet.Cells[renglon, 18].Value.ToString().Trim() + (workSheet.Cells[renglon, 16].Value == null ? "" : " - " + workSheet.Cells[renglon, 16].Value.ToString().Trim()));
                        if (workSheet.Cells[renglon, 17].Value!=null)
                        {
                            tarea = Context.Tareas.FirstOrDefault(x => x.Codigo == workSheet.Cells[renglon, 17].Value.ToString().Trim());
                        }
                        if (tarea == null)
                        {
                            tarea = new Tareas();
                            tarea.Nombre = workSheet.Cells[renglon, 18].Value.ToString().Trim() + (workSheet.Cells[renglon, 16].Value == null ? "" : " - " + workSheet.Cells[renglon, 16].Value.ToString().Trim());
                            tarea.Codigo = workSheet.Cells[renglon, 17].Value?.ToString().Trim();
                            Context.Tareas.Add(tarea);
                            Context.SaveChanges();
                        }
                        string actividadInternaCodigo = "";
                        if (workSheet.Cells[renglon, 20].Value==null)
                        {
                            actividadInternaCodigo = workSheet.Cells[renglon, 19].Value.ToString().Trim();
                        }
                        else
                        {
                            actividadInternaCodigo = workSheet.Cells[renglon, 20].Value.ToString().Trim();
                        }
                        var actividadinterna = Context.ActividadesInternas.FirstOrDefault(x => x.Codigo == actividadInternaCodigo);
                        if (actividadinterna == null)
                        {
                            var saf = Context.SAF.FirstOrDefault(x => x.Codigo == workSheet.Cells[renglon, 19].Value.ToString().Trim());
                            if (saf==null)
                            {
                                saf = new DAL.Models.SAF();
                                saf.Nombre = workSheet.Cells[renglon, 19].Value.ToString();
                                saf.Codigo= workSheet.Cells[renglon, 19].Value.ToString();
                                Context.SAF.Add(saf);
                                Context.SaveChanges();
                            }
                            string columnaunidad = "";
                            if (workSheet.Cells[renglon, 20].Value == null || workSheet.Cells[renglon, 20].Value?.ToString().Trim() == "")
                            {
                                columnaunidad = workSheet.Cells[renglon, 19].Value.ToString().Trim();
                            }
                            else
                            {
                                columnaunidad = workSheet.Cells[renglon, 20].Value.ToString().Trim();
                            }
                            var unidad = Context.Unidades.FirstOrDefault(x => x.Codigo.Replace("U","").Trim() == columnaunidad);
                            if (unidad == null)
                            {
                                unidad = new Unidades();
                                unidad.Codigo = "U"+columnaunidad;
                                unidad.Nombre = columnaunidad;
                                Context.Unidades.Add(unidad);
                                Context.SaveChanges();
                            }
                            actividadinterna = new ActividadesInternas();
                            actividadinterna.Nombre = actividadInternaCodigo;
                            actividadinterna.Codigo = actividadInternaCodigo;
                            actividadinterna.SAF = saf;
                            actividadinterna.Unidad = unidad;
                            Context.ActividadesInternas.Add(actividadinterna);
                            Context.SaveChanges();
                        }
                        var moneda=Context.Monedas.FirstOrDefault(x => x.Codigo == workSheet.Cells[renglon, 11].Value.ToString().Trim());
                        if (moneda==null)
                        {
                            moneda = new Monedas();
                            moneda.Codigo = workSheet.Cells[renglon, 11].Value.ToString();
                            moneda.Nombre = workSheet.Cells[renglon, 11].Value.ToString();
                            Context.Monedas.Add(moneda);
                            Context.SaveChanges();
                        }
                        var ubicaciongeo=Context.UbicacionesGeograficas.FirstOrDefault(x => x.Codigo == workSheet.Cells[renglon, 12].Value.ToString().Trim());
                        if (ubicaciongeo==null)
                        {
                            ubicaciongeo = new UbicacionesGeograficas();
                            ubicaciongeo.Codigo = workSheet.Cells[renglon, 12].Value.ToString();
                            ubicaciongeo.Nombre = workSheet.Cells[renglon, 12].Value.ToString();
                            Context.UbicacionesGeograficas.Add(ubicaciongeo);
                            Context.SaveChanges();
                        }

                        var estructura = Context.EstructurasProgramaticas.FirstOrDefault(x => x.FechaBaja==null && x.FuenteFinanciamiento.Id == fuente.Id && x.Ejercicio.Id == ejercicio.Id && x.Actividades.Id == actividad.Id && x.Obra.Id == obra.Id && x.Tareas.Id == tarea.Id && x.SubPrograma.Programa.Id == programa.Id && x.Anexo.Id==anexo.Id && x.ActividaInterna.Id==actividadinterna.Id && x.UbicacionGeografica.Id==ubicaciongeo.Id && x.Moneda.Id==moneda.Id && x.Obra.Proyectos.Id==proyecto.Id && x.SubPrograma.Id==subprograma.Id);
                        if (estructura==null)
                        {
                            estructura= new EstructurasProgramaticas();
                            estructura.FuenteFinanciamiento = fuente;
                            estructura.Ejercicio = ejercicio;
                            estructura.Actividades = actividad;
                            estructura.Obra = obra;
                            estructura.Tareas = tarea;
                            estructura.SubPrograma = Context.SubProgramas.FirstOrDefault(x => x.Programa.Id == programa.Id && x.Codigo == "0");
                            estructura.ActividaInterna = actividadinterna;
                            estructura.Moneda = moneda;
                            estructura.UbicacionGeografica = ubicaciongeo;
                            estructura.Anexo=anexo;
                            Context.EstructurasProgramaticas.Add(estructura);
                            Context.SaveChanges();
                        }
                    }
                    catch
                    {
                        errores += " - " + renglon.ToString();
                    }
                }
                if (errores!="")
                {
                    AddPageAlerts(PageAlertType.Error,"Renglones Importados Con Error: "+errores);
                }
                else
                {
                    AddPageAlerts(PageAlertType.Success, (iRowCnt - 1).ToString() + " Renglones Importados Con Exito!!!!");
                }
                Context.SaveChanges();
                return RedirectToAction("Index", "EstructurasProgramaticas");
            }
        }
    }
}