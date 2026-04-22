using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using DAL.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using OfficeOpenXml;
using System.IO;

namespace EspacioSAF20.Controllers
{
    public class EscalasDGSController : BaseController
    {
        public EscalasDGSController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult EscalasDataTable()
        {
            var escalas = Context.EscalasDGSCabecera.Where(x => x.FechaBaja==null).OrderByDescending(x => x.Desde).Select(x=> new EscalasCabeceraDTO { Id = x.Id, Desde = x.Desde, Hasta = x.Hasta, Observaciones = x.Observaciones });
            return DataTable(escalas);
        }
        [ValidarPermisos]
        public IActionResult RenglonesDataTable(int Id)
        {
            var categorias = Context.EscalasDGSRenglones.Where(x => x.Cabecera.Id== Id).OrderBy(x => x.Unidad.Codigo).Select(x=> new EscalasDGSRenglonesDTO {Unidad=x.Unidad.Nombre,Codigo=x.Unidad.Codigo,Menor=x.Menor,Mayor=x.Mayor,ConAsistencia=x.ConAsistencia,Id=x.Id });
            return DataTable(categorias);
        }
        [ValidarPermisos]
        public ActionResult _Renglones(int id)
        {
            ViewBag.EscalaId = id;
            return PartialView();
        }

        [ValidarPermisos]
        public ActionResult _Create()
        {
            var escalas = new EscalasDGSCabecera();
            return PartialView(escalas);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Create(EscalasDGSCabecera escalas)
        {
            Context.EscalasDGSCabecera.Add(escalas);
            Context.SaveChanges();
            var escalaanterior = Context.EscalasDGSCabecera.OrderByDescending(x => x.Desde).FirstOrDefault(x => x.Desde < escalas.Desde && x.FechaBaja == null);
            if (escalaanterior != null)
            {
                escalaanterior.Hasta = escalas.Desde.AddDays(-1);
                var escalasrenglones = Context.EscalasDGSRenglones.Where(x => x.Cabecera.Id == escalaanterior.Id);
                foreach (var renglon in escalasrenglones)
                {
                    EscalasDGSRenglones nuevo = new EscalasDGSRenglones();
                    nuevo.Cabecera = escalas;
                    nuevo.Unidad = renglon.Unidad;
                    nuevo.Menor = renglon.Menor;
                    nuevo.Mayor = renglon.Mayor;
                    nuevo.ConAsistencia = renglon.ConAsistencia;
                    Context.EscalasDGSRenglones.Add(nuevo);
                }
                Context.SaveChanges();
            }
            AddPageAlerts(PageAlertType.Success, "Escala Agregada Correctamente!!!");
            return RedirectToAction("Index", "EscalasDGS");
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            var escala = Context.EscalasDGSCabecera.Find(id);
            return PartialView(escala);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Edit(EscalasDGSCabecera escala)
        {
            var d = Context.EscalasDGSCabecera.Find(escala.Id);
            d.Desde = escala.Desde;
            d.Hasta = escala.Hasta;
            d.Observaciones = escala.Observaciones;
            Context.EscalasDGSCabecera.Update(d);
            Context.SaveChanges();
            return RedirectToAction("Index", "EscalasDGS");
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            var escala = Context.EscalasDGSCabecera.Find(id);
            escala.FechaBaja = DateTime.Now;
            Context.EscalasDGSCabecera.Update(escala);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Escala Dada De Baja Correctamente!");
            return RedirectToAction(nameof(Index));
        }
        [ValidarPermisos]
        public ActionResult _CreateRenglon(int Id)
        {
            ViewBag.Unidades = Context.Unidades.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre, Value = g.Id.ToString() });
            var escalarenglon = new EscalasDGSRenglones();
            escalarenglon.Cabecera = Context.EscalasDGSCabecera.Find(Id);
            return PartialView(escalarenglon);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _CreateRenglon(EscalasDGSRenglones renglon)
        {
            renglon.Id = 0;
            renglon.Cabecera = Context.EscalasDGSCabecera.Find(renglon.Cabecera.Id);
            renglon.Unidad = Context.Unidades.Find(renglon.Unidad.Id);
            Context.EscalasDGSRenglones.Add(renglon);
            Context.SaveChanges();
            return RedirectToAction("Index", "EscalasDGS");
        }
        [ValidarPermisos]
        public ActionResult _EditRenglon(int Id)
        {
            ViewBag.Unidades = Context.Unidades.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre, Value = g.Id.ToString() });
            var renglon = Context.EscalasDGSRenglones.Find(Id);
            return PartialView(renglon);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _EditRenglon(EscalasDGSRenglones renglon)
        {
            var d = Context.EscalasDGSRenglones.Find(renglon.Id);
            d.Unidad = Context.Unidades.Find(renglon.Unidad.Id);
            d.Menor = renglon.Menor;
            d.Mayor = renglon.Mayor;
            d.ConAsistencia = renglon.ConAsistencia;
            Context.EscalasDGSRenglones.Update(d);
            Context.SaveChanges();
            return RedirectToAction("Index", "EscalasDGS");
        }
        [ValidarPermisos]
        public ActionResult _DeleteRenglon(int Id)
        {
            var d = Context.EscalasDGSRenglones.Find(Id);
            Context.EscalasDGSRenglones.Remove(d);
            Context.SaveChanges();
            return RedirectToAction("Index", "EscalasDGS");
        }
        [ValidarPermisos]
        public IActionResult _DescargaPlantilla()
        {
            return File("/Plantillas/PlantillaEscalasDGS.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaEscalasDGS.xlsx");
        }
        [ValidarPermisos]
        public ActionResult _ImportaRenglones()
        {
            ImportaExcelDTO importa = new ImportaExcelDTO();
            return PartialView(importa);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _ImportaRenglones(IFormFile excel)
        {
            var Escala = Context.EscalasDGSCabecera.Find(Convert.ToInt32(Request.Cookies["EscalaId"]));
            var memoryStream = new MemoryStream();
            int CantidadMultiplicados = 0;
            DateTime novedadmasiva = DateTime.Now;
            excel.CopyTo(memoryStream);
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    try
                    {
                        var unidad = Context.Unidades.Where(x => x.Codigo==workSheet.Cells[renglon, 1].Value).ToString();
                        if (unidad==null)
                        {
                            AddPageAlerts(PageAlertType.Error, "Unidad No Encontrada En Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                        var dgsrenglon=new EscalasDGSRenglones();
                        dgsrenglon.Cabecera=Escala;
                        dgsrenglon.Menor = Convert.ToDecimal(workSheet.Cells[renglon, 2].Value);
                        dgsrenglon.Mayor = Convert.ToDecimal(workSheet.Cells[renglon, 3].Value);
                        dgsrenglon.ConAsistencia = Convert.ToDecimal(workSheet.Cells[renglon, 4].Value);
                                Context.EscalasDGSRenglones.Add(dgsrenglon);
                    }
                    catch
                    {
                        AddPageAlerts(PageAlertType.Error, "Error en  Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                }
                AddPageAlerts(PageAlertType.Success, (iRowCnt - 2).ToString() + " Novedades Masivas Importadas Con Exito!!!!");
                Context.SaveChanges();
                return RedirectToAction("Index");
            }
        }
    }
}