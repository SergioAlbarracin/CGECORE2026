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
using System.Threading.Tasks;
using System.IO;
using System.Collections.Generic;
using OfficeOpenXml;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class NovedadesMasivasController : BaseController
    {
        ApiMicPersonas20 api = new ApiMicPersonas20();
        public NovedadesMasivasController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && (x.FechaCierreSubida > DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0)).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            if (liquidacion == null)
            {
                AddPageAlerts(PageAlertType.Error, "Periodo Cerrado - Proximamente se Habilitara la Subida del Proximo PEriodo!!!");
                ViewBag.PermiteAgregar = false;
            }
            else
            {
                AddPageAlerts(PageAlertType.Warning, "Cierre de Altas del Periodo " + liquidacion.Nombre + ": " + Convert.ToDateTime(liquidacion.FechaCierreCargaNovedades).ToString("ddHHmmMMMyy").ToUpper());
                ViewBag.PermiteAgregar = true;
            }
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true).OrderByDescending(x => x.Periodo).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return View();
        }
        [ValidarPermisos]
        public IActionResult NovedadesMasivasDataTable()
        {
            int liquidacionpermitidaid = 0;
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && x.FechaCierreSubida > DateTime.Now).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            if (liquidacion != null)
            {
                liquidacionpermitidaid = liquidacion.Id;
            }
            var novedades = Context.NovedadesMasivas.Where(x=>x.Baja==null).Select(x => new NovedadesMasivasDTO {Id= x.Id,Liquidacion=x.Liquidacion.Nombre,Observaciones=x.Observaciones,FechaHora=x.FechaHora,ImporteTotal=x.ImporteTotal, PermiteEditar = x.Liquidacion.Id == liquidacionpermitidaid ? true : false }).OrderByDescending(x => x.FechaHora).AsQueryable();
            return DataTable(novedades);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView();
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Create(NovedadesMasivas novedad,IFormFile excel)
        {
            novedad.Liquidacion = Context.LiquidacionesMensuales.Find(novedad.Liquidacion.Id);
            novedad.FechaHora = DateTime.Now;
            if (!excel.FileName.ToUpper().Contains(".XLSX"))
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar un Archivo de Excel!!!!");
                return RedirectToAction("Index", "NovedadesMasivas");
            }
            var memoryStream = new MemoryStream();
            excel.CopyTo(memoryStream);
            novedad.Binario = memoryStream.ToArray();
            Context.NovedadesMasivas.Add(novedad);
            Context.SaveChanges();
            _SubeNovedades(memoryStream, novedad.Id);
            AddPageAlerts(PageAlertType.Success, "Se cargo correctamente la Carga de Novedades Masivas");
            return RedirectToAction("Index", "NovedadesMasivas");
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            try
            {
                var conceptos = Context.PersonasConceptos.Where(x => x.Masiva.Id == id);
                Context.PersonasConceptos.RemoveRange(conceptos);
                NovedadesMasivas novedad = Context.NovedadesMasivas.Find(id);
                novedad.Baja = DateTime.Now;
                Context.NovedadesMasivas.Update(novedad);
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception)
            {
                return RedirectToAction("_Update", id);
            }
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(Context.NovedadesMasivas.FirstOrDefault(s => s.Id == id));
        }
        [HttpPost]
        [ValidarPermisos]
        public async Task<ActionResult> _Edit(NovedadesMasivas novedades,IFormFile excel)
        {
            var d = Context.NovedadesMasivas.Find(novedades.Id);
            d.Observaciones = novedades.Observaciones;
            d.Liquidacion = Context.LiquidacionesMensuales.Find(novedades.Liquidacion.Id);
            if (excel!=null)
            {
                if (!excel.FileName.ToUpper().Contains(".XLSX"))
                {
                    AddPageAlerts(PageAlertType.Error, "Debe Seleccionar un Archivo de Excel!!!!");
                    return RedirectToAction("Index", "NovedadesMasivas");
                }
                var memoryStream = new MemoryStream();
                excel.CopyTo(memoryStream);
                d.Binario = memoryStream.ToArray();
                _SubeNovedades(memoryStream, novedades.Id);
            }
            Context.NovedadesMasivas.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se modifico corretamente las Novedades Masivas");
            return RedirectToAction("Index", "NovedadesMasivas");
        }
        [ValidarPermisos]
        public IActionResult _DescargaPlantilla()
        {
            return File("/Plantillas/PlantillaNovedadesMasivas.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaNovedadesMasivas.xlsx");
        }
        [ValidarPermisos]
        public void _SubeNovedades(MemoryStream memoryStream, int id)
        {
            var Renglones = Context.PersonasConceptos.Where(x => x.Masiva.Id == id);
            Context.PersonasConceptos.RemoveRange(Renglones);
            Context.SaveChanges();
            var liquidacion = Context.DescuentosMensuales.Find(id);
            Personas persona = _common.TraePersona();
            var cabecera = Context.NovedadesMasivas.Find(id);
            List<PersonasConceptos> lista = new List<PersonasConceptos>();
            int exito = 0;
            int errores = 0;
            var conceptos = Context.ConceptosHaberes;
            decimal total = 0;
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    bool error = false;
                    if (workSheet.Cells[renglon, 1] == null || workSheet.Cells[renglon, 1].Value == null || workSheet.Cells[renglon, 1].Value.ToString().Trim() == "")
                    {
                        workSheet.Cells[renglon, 1].Value = 0;
                    }
                    if (workSheet.Cells[renglon, 2] == null || workSheet.Cells[renglon, 2].Value == null || workSheet.Cells[renglon, 2].Value.ToString().Trim() == "")
                    {
                        workSheet.Cells[renglon, 2].Value = 0;
                    }
                    if (workSheet.Cells[renglon, 3] == null || workSheet.Cells[renglon, 3].Value == null || workSheet.Cells[renglon, 3].Value.ToString().Trim() == "")
                    {
                        workSheet.Cells[renglon, 3].Value = 0;
                    }
                    if (workSheet.Cells[renglon, 5] == null || workSheet.Cells[renglon, 5].Value == null || workSheet.Cells[renglon, 5].Value.ToString().Trim() == "")
                    {
                        workSheet.Cells[renglon, 5].Value = 0;
                    }
                    if (Convert.ToInt32(workSheet.Cells[renglon, 1].Value) > 0 || Convert.ToInt32(workSheet.Cells[renglon, 2].Value) > 0)
                    {
                        var prestatario = new Personas();
                        if (workSheet.Cells[renglon, 2] != null && workSheet.Cells[renglon, 2].Value != null && Convert.ToInt32(workSheet.Cells[renglon, 2].Value) > 0)
                        {
                            prestatario = Context.Personas.FirstOrDefault(x => x.NOU == Convert.ToInt32(workSheet.Cells[renglon, 2].Value));
                        }
                        else
                        {
                            prestatario = Context.Personas.FirstOrDefault(x => x.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                        }
                        PersonasConceptos Renglon = new PersonasConceptos();
                        if (workSheet.Cells[renglon, 4].Value == null)
                        {
                            workSheet.Cells[renglon, 4].Value = "";
                        }
                        var concepto = conceptos.FirstOrDefault(x => x.Codigo == Convert.ToInt32(workSheet.Cells[renglon, 3].Value) && x.SubCodigo == workSheet.Cells[renglon, 4].Value.ToString());
                        if (concepto == null)
                        {
                            error = true;
                            errores += 1;
                        }
                        else
                        {
                            Renglon.Conceptos = concepto;
                        }
                        if (error==false)
                        {
                            if (prestatario != null)
                            {
                                Renglon.Desde=cabecera.Liquidacion.FechaAperturaSubida;
                                Renglon.Hasta = cabecera.Liquidacion.FechaAperturaSubida;
                                Renglon.Valor = Convert.ToDecimal(workSheet.Cells[renglon, 5].Value);
                                Renglon.FechaHoraActualizacion = DateTime.Now;
                                Renglon.Masiva = cabecera;
                                Renglon.Persona = prestatario;
                                Renglon.UsuarioActualizador = persona;
                                total = total + Renglon.Valor;
                                exito = exito + 1;
                            }
                            else
                            {
                                error = true;
                                errores += 1;
                            }
                        }
                        if (Renglon.Valor != 0)
                        {
                            lista.Add(Renglon);
                        }
                    }
                }
                Context.PersonasConceptos.AddRange(lista);
                cabecera.ImporteTotal = total;
                Context.NovedadesMasivas.Update(cabecera);
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Success, exito.ToString() + " Renglones Importados Con Exito. - " + errores.ToString() + " Renglones Importados Con Error.");
                return;
            }
        }
    }
}