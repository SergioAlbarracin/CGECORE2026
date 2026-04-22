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

namespace MicPersonas20.Controllers
{
    public class EscalasController : BaseController
    {
        public EscalasController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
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
            var escalas = Context.EscalasCabecera.Where(x => x.FechaBaja==null).OrderByDescending(x => x.Desde).Select(x=> new EscalasCabeceraDTO { Id = x.Id, Desde = x.Desde, Hasta = x.Hasta, Observaciones = x.Observaciones });
            return DataTable(escalas);
        }
        [ValidarPermisos]
        public IActionResult RenglonesDataTable(int Id)
        {
            var categorias = Context.EscalasRenglones.Where(x => x.Cabecera.Id== Id && x.Categoria.LiquidaHaberes==true).OrderBy(x => x.Categoria.CodigoCGE).Select(x=> new EscalasRenglonesDTO {Categoria=x.Categoria.Nombre,Codigo=x.Categoria.CodigoCGE,Haber=x.Haber,Id=x.Id });
            return DataTable(categorias);
        }
        [ValidarPermisos]
        public IActionResult ConceptosDataTable(int Id)
        {
            var categorias = Context.EscalasConceptos.Where(x => x.Cabecera.Id == Id).OrderBy(x => x.Concepto.Codigo).OrderBy(x=>x.Concepto.Codigo).ThenBy(x=>x.Concepto.SubCodigo).Select(x => new EscalasConceptosDTO {CodigoCategoria=x.Categoria.CodigoCGE, Categoria = x.Categoria.Nombre, Codigo = x.Concepto.Codigo,SubCodigo=x.Concepto.SubCodigo,Nombre=x.Concepto.Nombre, Importe=Convert.ToDouble(x.Importe),ImporteHora=Convert.ToDouble(x.ImporteHoras), Id = x.Id });
            return DataTable(categorias);
        }
        [ValidarPermisos]
        public ActionResult _Renglones(int id)
        {
            ViewBag.EscalaId = id;
            return PartialView();
        }

        [ValidarPermisos]
        public ActionResult _Conceptos(int id)
        {
            ViewBag.EscalaId = id;
            Response.Cookies.Append("EscalaId", id.ToString());
            return PartialView();
        }

        [ValidarPermisos]
        public ActionResult _Create()
        {
            ViewBag.Categorias = Context.Categorias.OrderBy(x => x.Abreviatura).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            var escalas = new EscalasCabecera();
            return PartialView(escalas);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Create(EscalasCabecera escalas)
        {
            Context.EscalasCabecera.Add(escalas);
            Context.SaveChanges();
            var escalaanterior = Context.EscalasCabecera.OrderByDescending(x => x.Desde).FirstOrDefault(x => x.Desde < escalas.Desde && x.FechaBaja == null);
            escalaanterior.Hasta = escalas.Desde.AddDays(-1);
            var escalasrenglones = Context.EscalasRenglones.Where(x => x.Cabecera.Id == escalaanterior.Id && x.Categoria.LiquidaHaberes==true);
            foreach (var renglon in escalasrenglones)
            {
                EscalasRenglones nuevo = new EscalasRenglones();
                nuevo.Cabecera = escalas;
                nuevo.Categoria = renglon.Categoria;
                nuevo.Haber = renglon.Haber;
                nuevo.HaberReferencia = renglon.HaberReferencia;
                nuevo.Poliza932 = renglon.Poliza932;
                nuevo.Poliza935 = renglon.Poliza935;
                nuevo.Poliza9352 = renglon.Poliza9352;
                nuevo.PorcentajeHaberReferencia = renglon.PorcentajeHaberReferencia;
                nuevo.TramoAvanzado = renglon.TramoAvanzado;
                nuevo.TramoIntermedio = renglon.TramoIntermedio;
                nuevo.ValorElecciones = renglon.ValorElecciones;
                nuevo.AsignacionGrado = renglon.AsignacionGrado;
                Context.EscalasRenglones.Add(nuevo);
            }
            Context.SaveChanges();
            var escalasconceptos = Context.EscalasConceptos.Where(x => x.Cabecera.Id == escalaanterior.Id);
            foreach(var renglon in escalasconceptos)
            {
                EscalasConceptos nuevo = new EscalasConceptos();
                nuevo.Cabecera = escalas;
                nuevo.Concepto = renglon.Concepto;
                nuevo.Categoria = renglon.Categoria;
                nuevo.Importe = renglon.Importe;
                nuevo.ImporteHoras = renglon.ImporteHoras;
                nuevo.Porcentaje = renglon.Porcentaje;
                Context.EscalasConceptos.Add(nuevo);
            }
            var concepto88 = Context.ConceptosHaberes.FirstOrDefault(x => x.Codigo == 88 && x.SubCodigo == "");
            concepto88.ValorHora = escalas.Valor88Hora;
            Context.ConceptosHaberes.Update(concepto88);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Escala Agregada Correctamente!!!");
            return RedirectToAction("Index", "Escalas");
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            var escala = Context.EscalasCabecera.Find(id);
            return PartialView(escala);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Edit(EscalasCabecera escala)
        {
            var d = Context.EscalasCabecera.Find(escala.Id);
            d.Desde = escala.Desde;
            d.Hasta = escala.Hasta;
            d.Observaciones = escala.Observaciones;
            d.Valor88DocenteCargo1 = escala.Valor88DocenteCargo1;
            d.Valor88DocenteCargo2 = escala.Valor88DocenteCargo2;
            d.Valor88Hora = escala.Valor88Hora;
            var concepto88=Context.ConceptosHaberes.FirstOrDefault(x => x.Codigo == 88 && x.SubCodigo == "");
            concepto88.ValorHora = d.Valor88Hora;
            Context.ConceptosHaberes.Update(concepto88);
            d.ValorReferenciaViatico = escala.ValorReferenciaViatico;
            d.ValorSMVM = escala.ValorSMVM;
            Context.EscalasCabecera.Update(d);
            Context.SaveChanges();
            return RedirectToAction("Index", "Escalas");
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            var escala = Context.EscalasCabecera.Find(id);
            escala.FechaBaja = DateTime.Now;
            Context.EscalasCabecera.Update(escala);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Escala Dada De Baja Correctamente!");
            return RedirectToAction(nameof(Index));
        }
        [ValidarPermisos]
        public ActionResult _CreateRenglon(int Id)
        {
            ViewBag.Categorias = Context.Categorias.Where(x=>x.LiquidaHaberes==true).OrderBy(x => x.CodigoCGE).Select(g => new SelectListItem() { Text = g.CodigoCGE.ToString()+" - "+ g.Nombre, Value = g.Id.ToString() });
            var escalarenglon = new EscalasRenglones();
            escalarenglon.Cabecera = Context.EscalasCabecera.Find(Id);
            return PartialView(escalarenglon);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _CreateRenglon(EscalasRenglones renglon)
        {
            renglon.Id = 0;
            renglon.Cabecera = Context.EscalasCabecera.Find(renglon.Cabecera.Id);
            renglon.Categoria = Context.Categorias.Find(renglon.Categoria.Id);
            Context.EscalasRenglones.Add(renglon);
            Context.SaveChanges();
            return RedirectToAction("Index", "Escalas");
        }
        [ValidarPermisos]
        public ActionResult _EditRenglon(int Id)
        {
            ViewBag.Categorias = Context.Categorias.Where(x=>x.LiquidaHaberes==true).OrderBy(x => x.CodigoCGE).Select(g => new SelectListItem() { Text = g.CodigoCGE.ToString() + " - " + g.Nombre, Value = g.Id.ToString() });
            var renglon = Context.EscalasRenglones.Find(Id);
            return PartialView(renglon);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _EditRenglon(EscalasRenglones renglon)
        {
            var d = Context.EscalasRenglones.Find(renglon.Id);
            d.Categoria = Context.Categorias.Find(renglon.Categoria.Id);
            d.Haber = renglon.Haber;
            d.HaberReferencia = renglon.HaberReferencia;
            d.Poliza932 = renglon.Poliza932;
            d.Poliza935 = renglon.Poliza935;
            d.Poliza9352 = renglon.Poliza9352;
            d.PorcentajeHaberReferencia = renglon.PorcentajeHaberReferencia;
            d.ValorElecciones = renglon.ValorElecciones;
            Context.EscalasRenglones.Update(d);
            Context.SaveChanges();
            return RedirectToAction("Index", "Escalas");
        }
        [ValidarPermisos]
        public ActionResult _DeleteRenglon(int Id)
        {
            var d = Context.EscalasRenglones.Find(Id);
            Context.EscalasRenglones.Remove(d);
            Context.SaveChanges();
            return RedirectToAction("Index", "Escalas");
        }
        [ValidarPermisos]
        public ActionResult _CreateConcepto(int Id)
        {
            ViewBag.Conceptos = Context.ConceptosHaberes.Where(x => x.NovedadesPersonas == true).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString()+g.SubCodigo + " - " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.Categorias = Context.Categorias.Where(x => x.LiquidaHaberes == true).OrderBy(x => x.CodigoCGE).Select(g => new SelectListItem() { Text = g.CodigoCGE.ToString() + " - " + g.Nombre, Value = g.Id.ToString() });
            var escalarenglon = new EscalasConceptos();
            escalarenglon.Cabecera = Context.EscalasCabecera.Find(Id);
            return PartialView(escalarenglon);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _CreateConcepto(EscalasConceptos renglon)
        {
            renglon.Id = 0;
            renglon.Cabecera = Context.EscalasCabecera.Find(renglon.Cabecera.Id);
            renglon.Categoria = Context.Categorias.Find(renglon.Categoria.Id);
            renglon.Concepto=Context.ConceptosHaberes.Find(renglon.Concepto.Id);
            Context.EscalasConceptos.Add(renglon);
            Context.SaveChanges();
            return RedirectToAction("Index", "Escalas");
        }
        [ValidarPermisos]
        public ActionResult _EditConcepto(int Id)
        {
            ViewBag.Conceptos = Context.ConceptosHaberes.Where(x => x.NovedadesPersonas == true).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + g.SubCodigo + " - " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.Categorias = Context.Categorias.Where(x => x.LiquidaHaberes == true).OrderBy(x => x.CodigoCGE).Select(g => new SelectListItem() { Text = g.CodigoCGE.ToString() + " - " + g.Nombre, Value = g.Id.ToString() });
            var renglon = Context.EscalasConceptos.Find(Id);
            return PartialView(renglon);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _EditConcepto(EscalasConceptos renglon)
        {
            var d = Context.EscalasConceptos.Find(renglon.Id);
            d.Categoria = Context.Categorias.Find(renglon.Categoria.Id);
            d.Concepto = Context.ConceptosHaberes.Find(renglon.Concepto.Id);
            d.Importe = renglon.Importe;
            d.ImporteHoras = renglon.ImporteHoras;
            Context.EscalasConceptos.Update(d);
            Context.SaveChanges();
            return RedirectToAction("Index", "Escalas");
        }
        [ValidarPermisos]
        public ActionResult _DeleteConcepto(int Id)
        {
            var d = Context.EscalasConceptos.Find(Id);
            Context.EscalasConceptos.Remove(d);
            Context.SaveChanges();
            return RedirectToAction("Index", "Escalas");
        }
        [ValidarPermisos]
        public IActionResult _DescargaPlantilla()
        {
            return File("/Plantillas/PlantillaEscalaConceptos.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaEscalaConceptos.xlsx");
        }
        [ValidarPermisos]
        public IActionResult _DescargaPlantillaSalarioFamiliar()
        {
            return File("/Plantillas/PlantillaSalarioFamiliar.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaSalarioFamiliar.xlsx");
        }
        [ValidarPermisos]
        public ActionResult _ImportaConcepto()
        {
            ImportaExcelDTO importa = new ImportaExcelDTO();
            return PartialView(importa);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _ImportaConcepto(IFormFile excel)
        {
            var Escala = Context.EscalasCabecera.Find(Convert.ToInt32(Request.Cookies["EscalaId"]));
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
                        var categorias = Context.Categorias.Where(x => x.CodigoCGE == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                        foreach (var categoria in categorias)
                        {
                            string subcodigo = "";
                            if (workSheet.Cells[renglon, 3].Value != null)
                            {
                                subcodigo = workSheet.Cells[renglon, 3].Value.ToString();
                            }
                            bool agrega = false;
                            var concepto = Context.ConceptosHaberes.FirstOrDefault(x => x.Codigo == Convert.ToInt32(workSheet.Cells[renglon, 2].Value) && x.SubCodigo == subcodigo);
                            var escalaconcepto = Context.EscalasConceptos.FirstOrDefault(x => x.Cabecera.Id == Escala.Id && x.Categoria.Id == categoria.Id && x.Concepto.Id == concepto.Id);
                            if (escalaconcepto == null)
                            {
                                escalaconcepto = new EscalasConceptos();
                                escalaconcepto.Cabecera = Escala;
                                escalaconcepto.Categoria = categoria;
                                escalaconcepto.Concepto = concepto;
                                agrega = true;
                            }
                            escalaconcepto.Importe = Convert.ToDecimal(workSheet.Cells[renglon, 4].Value);
                            escalaconcepto.ImporteHoras = Convert.ToDecimal(workSheet.Cells[renglon, 5].Value);
                            if (agrega == true)
                            {
                                Context.EscalasConceptos.Add(escalaconcepto);
                            }
                            else
                            {
                                Context.EscalasConceptos.Update(escalaconcepto);
                            }
                        }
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
        [ValidarPermisos]
        public ActionResult _ImportaSalarioFamiliar()
        {
            ImportaExcelDTO importa = new ImportaExcelDTO();
            return PartialView(importa);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _ImportaSalarioFamiliar(IFormFile excel)
        {
            var Escala = Context.DestinosSalariosFamiliaresCabecera.FirstOrDefault();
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
                        var destino = Context.DestinosSalariosFamiliares.FirstOrDefault(x => x.Codigo == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                        bool agrega = false;
                        var escalarenglon = Context.DestinosSalariosFamiliaresRenglones.FirstOrDefault(x => x.Destino.Id == destino.Id);
                        if (escalarenglon==null)
                        {
                            escalarenglon = new DestinosSalariosFamiliaresRenglones();
                            escalarenglon.Cabecera = Escala;
                            agrega = true;
                        }
                        escalarenglon.Prenatal = Convert.ToDecimal(workSheet.Cells[renglon, 2].Value);
                        escalarenglon.Adopcion = Convert.ToDecimal(workSheet.Cells[renglon, 3].Value);
                        escalarenglon.AyudaEscolar = Convert.ToDecimal(workSheet.Cells[renglon, 4].Value);
                        escalarenglon.Conyuge = Convert.ToDecimal(workSheet.Cells[renglon, 5].Value);
                        escalarenglon.EscolaridadMediaSuperior = Convert.ToDecimal(workSheet.Cells[renglon, 6].Value);
                        escalarenglon.EscolaridadPreliminar = Convert.ToDecimal(workSheet.Cells[renglon, 7].Value);
                        escalarenglon.EscolaridadPrimaria = Convert.ToDecimal(workSheet.Cells[renglon, 8].Value);
                        escalarenglon.FamiliaNumerosa = Convert.ToDecimal(workSheet.Cells[renglon, 9].Value);
                        escalarenglon.Hijo = Convert.ToDecimal(workSheet.Cells[renglon, 10].Value);
                        escalarenglon.HijoDiscapacitado = Convert.ToDecimal(workSheet.Cells[renglon, 11].Value);
                        escalarenglon.Matrimonio = Convert.ToDecimal(workSheet.Cells[renglon, 12].Value);
                        if (agrega == true)
                        {
                            Context.DestinosSalariosFamiliaresRenglones.Add(escalarenglon);
                        }
                        else
                        {
                            Context.DestinosSalariosFamiliaresRenglones.Update(escalarenglon);
                        }
                    }
                    catch
                    {
                        AddPageAlerts(PageAlertType.Error, "Error en  Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                }
                AddPageAlerts(PageAlertType.Success, (iRowCnt - 2).ToString() + " Salario Familiar Importados Con Exito!!!!");
                Context.SaveChanges();
                return RedirectToAction("Index");
            }
        }
    }
}