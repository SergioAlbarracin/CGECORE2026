using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System.Threading.Tasks;
using DAL.Security;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using MicPersonas20.Services;
using Microsoft.AspNetCore.Http;
using System.IO;
using OfficeOpenXml;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class Liquidaciones1305Controller : BaseController
    {
        public Liquidaciones1305Controller(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult Liquidaciones1305DataTable()
        {
            var liquidaciones = Context.LiquidacionesMensuales.Where(x=>x.Tipo.Gestion1305==true).OrderByDescending(x => x.Periodo).Select(x => new LiquidacionesDTO { FechaAperturaSubida = x.FechaAperturaSubida, FechaCierreSubida = x.FechaCierreSubida, Id = x.Id, LiquidacionId = x.LiquidacionId, Nombre = x.Nombre,Tipo=x.Tipo.Id });
            return DataTable(liquidaciones);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            return PartialView();
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Create(LiquidacionesMensuales liquidacion)
        {
            var tipo = Context.TiposLiquidaciones.FirstOrDefault(x => x.Gestion1305 == true);
            liquidacion.Tipo = tipo;
            var escala = Context.EscalasCabecera.FirstOrDefault(x => x.Desde >= liquidacion.FechaEmisionRecibo && x.Hasta <= liquidacion.FechaEmisionRecibo);
            if (escala!=null)
            {
                liquidacion.Escala = escala;
            }
            Context.LiquidacionesMensuales.Add(liquidacion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se cargo correctamente la Liquidacion");
            return RedirectToAction("Index", "Liquidaciones1305");
        }
        [ValidarPermisos]
        public IActionResult Delete(int id)
        {
            try
            {
                LiquidacionesMensuales liquidacion = Context.LiquidacionesMensuales.Where(s => s.Id == id).First();
                Context.LiquidacionesMensuales.Remove(liquidacion);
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
            return PartialView(Context.LiquidacionesMensuales.FirstOrDefault(s => s.Id == id));
        }
        [HttpPost]
        [ValidarPermisos]
        public async Task<ActionResult> _Edit(LiquidacionesMensuales liquidacion)
        {
            var d = Context.LiquidacionesMensuales.Find(liquidacion.Id);
            d.FechaAperturaSubida = liquidacion.FechaAperturaSubida;
            d.FechaCierreSubida = liquidacion.FechaCierreSubida;
            d.FechaEmisionRecibo = liquidacion.FechaEmisionRecibo;
            d.LiquidacionId = liquidacion.LiquidacionId;
            d.FechaCierreCargaNovedades = liquidacion.FechaCierreCargaNovedades;
            d.Nombre = liquidacion.Nombre;
            d.Periodo = liquidacion.Periodo;
            d.FechaAperturaBajada = liquidacion.FechaAperturaBajada;
            var escala = Context.EscalasCabecera.FirstOrDefault(x => x.Desde >= liquidacion.FechaEmisionRecibo && x.Hasta <= liquidacion.FechaEmisionRecibo);
            if (escala != null)
            {
                d.Escala = escala;
            }
            Context.LiquidacionesMensuales.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se modifico corretamente la Liquidacion.");
            return RedirectToAction("Index", "Liquidaciones1305");
        }

        [ValidarPermisos]
        public IActionResult _CargaPeriodos(int Id)
        {
            var liquidacion = Context.DescuentosMensuales.Find(Id);
            return PartialView(liquidacion);
        }
        [HttpPost]
        [ValidarPermisos]
        public async Task<ActionResult> _CargaPeriodos(IFormFile excel, int id)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(id);
            Personas persona = _common.TraePersona();
            if (!excel.FileName.ToUpper().Contains(".XLSX"))
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar una Archivo de Excel!!!!");
                return Redirect("/");
            }
            var memoryStream = new MemoryStream();
            excel.CopyTo(memoryStream);
            var cabecera = Context.DescuentosMensuales.Find(id);
            var estadooficio = Context.EstadosPrestamos.Find(14);
            var estadodescontando = Context.EstadosPrestamos.Find(8);
            var estadodofinalizado = Context.EstadosPrestamos.Find(15);
            List<DescuentosMensualesRenglones> lista = new List<DescuentosMensualesRenglones>();
            int exito = 0;
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    int nou = 0;
                    Int32.TryParse(workSheet.Cells[renglon, 1].Value.ToString().Trim(), out nou);
                    if (nou>0)
                    {
                        var periodo=Convert.ToInt32(workSheet.Cells[renglon, 7].Value.ToString() + workSheet.Cells[renglon, 6].Value.ToString().PadLeft(2,'0'));
                        var personarenglon = Context.Personas.FirstOrDefault(x=>x.NOU==Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                        if (personarenglon==null)
                        {
                            personarenglon = new Personas();
                            personarenglon.Apellido = workSheet.Cells[renglon, 5].Value.ToString();
                            personarenglon.Categoria = Context.Categorias.FirstOrDefault(x => x.Nombre == workSheet.Cells[renglon, 3].Value.ToString());
                            personarenglon.Nombres = workSheet.Cells[renglon, 4].Value.ToString();
                            personarenglon.NOU = Convert.ToInt32(workSheet.Cells[renglon, 1].Value);
                            personarenglon.Unidad = Context.Unidades.FirstOrDefault(x => x.Codigo == workSheet.Cells[renglon, 2].Value.ToString());
                            Context.Personas.Add(personarenglon);
                            Context.SaveChanges();
                        }
                        var liquidacionrenglon = Context.LiquidacionesMensuales.FirstOrDefault(x => x.Periodo == periodo);
                        var borrarpersona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Persona.Id == personarenglon.Id && x.Liquidacion.Id == liquidacionrenglon.Id);
                        List<LiquidacionesRenglones> renglonesagregar = new List<LiquidacionesRenglones>();
                        if (borrarpersona!=null)
                        {
                            var borrarrenglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == borrarpersona.Id);
                            Context.LiquidacionesRenglones.RemoveRange(borrarrenglones);
                        }
                        else
                        {
                            borrarpersona = new LiquidacionesPersonas();
                            borrarpersona.Persona = personarenglon;
                            borrarpersona.Liquidacion = liquidacionrenglon;
                            borrarpersona.Unidad = personarenglon.Unidad;
                            borrarpersona.Bloqueado = false;
                            borrarpersona.Categoria = persona.Categoria;
                            borrarpersona.NumeroCuentaBNA = persona.CuentaBNA;
                            Context.LiquidacionesPersonas.Add(borrarpersona);
                        }
                        var borrames = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Persona.Id == personarenglon.Id && x.Liquidacion.Id == liquidacion.Id);
                        if (borrames == null)
                        {
                            borrames = new LiquidacionesPersonas();
                            borrames.Persona = personarenglon;
                            borrames.Liquidacion = liquidacion;
                            borrames.Unidad = personarenglon.Unidad;
                            borrames.Bloqueado = false;
                            borrames.Categoria = persona.Categoria;
                            borrames.NumeroCuentaBNA = persona.CuentaBNA;
                            Context.LiquidacionesPersonas.Add(borrames);
                        }
                        exito = exito+1;
                        Context.SaveChanges();
                        AgregaRenglon(1,"", Convert.ToDecimal(workSheet.Cells[renglon, 10].Value), borrarpersona, renglonesagregar);
                        AgregaRenglon(2, "", Convert.ToDecimal(workSheet.Cells[renglon, 11].Value), borrarpersona, renglonesagregar);
                        AgregaRenglon(3, "", Convert.ToDecimal(workSheet.Cells[renglon, 12].Value), borrarpersona, renglonesagregar);
                        AgregaRenglon(5, "", Convert.ToDecimal(workSheet.Cells[renglon, 13].Value), borrarpersona, renglonesagregar);
                        AgregaRenglon(7, "", Convert.ToDecimal(workSheet.Cells[renglon, 14].Value), borrarpersona, renglonesagregar);
                        AgregaRenglon(9, "", Convert.ToDecimal(workSheet.Cells[renglon, 15].Value), borrarpersona, renglonesagregar);
                        AgregaRenglon(10, "", Convert.ToDecimal(workSheet.Cells[renglon, 16].Value), borrarpersona, renglonesagregar);
                        AgregaRenglon(12, "", Convert.ToDecimal(workSheet.Cells[renglon, 17].Value), borrarpersona, renglonesagregar);
                        AgregaRenglon(23, "", Convert.ToDecimal(workSheet.Cells[renglon, 18].Value), borrarpersona, renglonesagregar);
                        AgregaRenglon(24, "", Convert.ToDecimal(workSheet.Cells[renglon, 19].Value), borrarpersona, renglonesagregar);
                        AgregaRenglon(26, "", Convert.ToDecimal(workSheet.Cells[renglon, 20].Value), borrarpersona, renglonesagregar);
                        AgregaRenglon(999, "", Convert.ToDecimal(workSheet.Cells[renglon, 21].Value)*-1, borrarpersona, renglonesagregar);
                        AgregaRenglon(51, "", Convert.ToDecimal(workSheet.Cells[renglon, 22].Value), borrarpersona, renglonesagregar);
                        AgregaRenglon(56, "", Convert.ToDecimal(workSheet.Cells[renglon, 23].Value), borrarpersona, renglonesagregar);
                        AgregaRenglon(57, "", Convert.ToDecimal(workSheet.Cells[renglon, 24].Value), borrarpersona, renglonesagregar);
                        AgregaRenglon(61, "", Convert.ToDecimal(workSheet.Cells[renglon, 25].Value), borrarpersona, renglonesagregar);
                        AgregaRenglon(63, "", Convert.ToDecimal(workSheet.Cells[renglon, 26].Value), borrarpersona, renglonesagregar);
                        AgregaRenglon(69, "", Convert.ToDecimal(workSheet.Cells[renglon, 27].Value), borrarpersona, renglonesagregar);
                        AgregaRenglon(161, "", Convert.ToDecimal(workSheet.Cells[renglon, 28].Value), borrarpersona, renglonesagregar);
                        AgregaRenglon(71, "", Convert.ToDecimal(workSheet.Cells[renglon, 29].Value), borrarpersona, renglonesagregar);
                        AgregaRenglon(72, "", Convert.ToDecimal(workSheet.Cells[renglon, 30].Value), borrarpersona, renglonesagregar);
                        AgregaRenglon(73, "", Convert.ToDecimal(workSheet.Cells[renglon, 31].Value), borrarpersona, renglonesagregar);
                        AgregaRenglon(83, "", Convert.ToDecimal(workSheet.Cells[renglon, 32].Value), borrarpersona, renglonesagregar);
                        AgregaRenglon(91, "", Convert.ToDecimal(workSheet.Cells[renglon, 33].Value), borrarpersona, renglonesagregar);
                        Context.LiquidacionesRenglones.AddRange(renglonesagregar);
                        Context.SaveChanges();
                    }
                }
                AddPageAlerts(PageAlertType.Success, exito.ToString() + " Renglones Importados Con Exito.");
                return RedirectToAction("index");
            }
        }

        private void AgregaRenglon(int concepto,string subconcepto,decimal importe,LiquidacionesPersonas persona,List<LiquidacionesRenglones> renglones)
        {
            var conceptoagregar = Context.ConceptosHaberes.FirstOrDefault(x => x.Codigo == concepto && x.SubCodigo == subconcepto);
            var renglon = new LiquidacionesRenglones();
            renglon.Concepto = conceptoagregar;
            renglon.Importe = importe;
            renglon.ImporteBloqueado = 0;
            renglon.Liquidacion = persona.Liquidacion;
            renglon.Persona = persona;
            renglones.Add(renglon);
        }

        [ValidarPermisos]
        public ActionResult _Liquida1305(int id)
        {
            var liquidacionmensual = Context.LiquidacionesMensuales.Find(id);
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            servicio.Liquida1305(id);
            ViewBag.CantidadPersonas = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == id);
            ViewBag.ImporteLiquidado = Context.LiquidacionesRenglones.Where(x => x.Persona.Liquidacion.Id == id).Sum(x => x.Importe);
            return PartialView(liquidacionmensual);
        }
        [ValidarPermisos]
        public IActionResult _ReporteLiquidacion(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _Documento(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            return new FileContentResult(common.Reporting("Liquidacion1305", parametros, "PDF", Context), "application/pdf");
        }
    }
}
