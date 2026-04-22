using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System;
using System.Drawing;
using Microsoft.AspNetCore.Identity;
using System.Text.Encodings.Web;
using DAL.Security;
using System.IO;
using OfficeOpenXml;

namespace MicPersonas20.Controllers
{
    public class AdelantosHaberesController : BaseController
    {
        public AdelantosHaberesController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.Where(x=>x.Tipo.Adelanto==true && x.FechaBaja==null).OrderByDescending(x => x.Periodo).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return View();
        }
        [ValidarPermisos]
        public IActionResult AdelantosHaberesDataTable(int LiquidacionId)
        {
            Response.Cookies.Append("LiquidacionId", LiquidacionId.ToString());
            var persona = _common.TraePersona();
            var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id==LiquidacionId && (persona.Perfil.Local == false || x.Unidad.ULH.Id ==  persona.Unidad.ULH.Id)).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new NovedadesPersonasDTO { Apellido = x.Persona.Apellido, Unidad=x.Unidad.Abreviatura,Valor=x.Bruto,DNI=x.Persona.DNI.ToString(),Id=Convert.ToInt32(x.Id),Nombres=x.Persona.Nombres,Grado=x.Categoria.Abreviatura });
            return DataTable(personas);
        }
        [ValidarPermisos]
        public IActionResult Create(int LiquidacionId)
        {

            var nuevaliquidacion = new LiquidacionesPersonas();
            nuevaliquidacion.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
            return PartialView(nuevaliquidacion);
        }

        [ValidarPermisos]
        [HttpPost]
        public IActionResult Create(LiquidacionesPersonas renglon, Int64 PersonaId)
        {
            var persona = _common.TraePersona();
            var liquidacionpersona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == renglon.Liquidacion.Id && x.Persona.Id == PersonaId);
            if (liquidacionpersona==null)
            {
                var nuevaliquidacion = new LiquidacionesPersonas();
                nuevaliquidacion.Liquidacion = Context.LiquidacionesMensuales.Find(renglon.Liquidacion.Id);
                nuevaliquidacion.Persona = Context.Personas.Find(PersonaId);
                nuevaliquidacion.Categoria = nuevaliquidacion.Persona.Categoria;
                nuevaliquidacion.Unidad = nuevaliquidacion.Persona.Unidad;
                nuevaliquidacion.Bruto = renglon.Bruto;
                nuevaliquidacion.Observaciones = renglon.Observaciones;
                nuevaliquidacion.Usuario = _common.TraePersona();
                Context.LiquidacionesPersonas.Add(nuevaliquidacion);
                Context.SaveChanges();
                liquidacionpersona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == renglon.Liquidacion.Id && x.Persona.Id == PersonaId);
            }
            var nuevorenglon = new LiquidacionesRenglones();
            nuevorenglon.Liquidacion = liquidacionpersona.Liquidacion;
            nuevorenglon.Importe = renglon.Bruto;
            nuevorenglon.Observaciones = renglon.Observaciones;
            nuevorenglon.Persona = liquidacionpersona;
            nuevorenglon.Concepto = Context.ConceptosHaberes.Find(895);
            Context.LiquidacionesRenglones.Add(nuevorenglon);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Adelanto de Haberes Agregado Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult Update(Int64 Id)
        {
            var adelanto = Context.LiquidacionesPersonas.Find(Id);
            return PartialView(adelanto);
        }

        [ValidarPermisos]
        [HttpPost]
        public IActionResult Update(LiquidacionesPersonas persona, Int64 PersonaId)
        {
            var renglon = Context.LiquidacionesRenglones.FirstOrDefault(x => x.Persona.Id == persona.Id);
            var personamodifica = Context.LiquidacionesPersonas.Find(persona.Id);
            if (renglon == null)
            {
                renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = personamodifica.Liquidacion;
                renglon.Persona = personamodifica;
                renglon.Importe = persona.Bruto;
                renglon.Concepto = Context.ConceptosHaberes.Find(895);
                renglon.Observaciones = persona.Observaciones;
                Context.LiquidacionesRenglones.Add(renglon);
                Context.SaveChanges();
            }
            if (renglon.Persona.Persona.Id!=PersonaId && PersonaId>0)
            {
                personamodifica.Persona = Context.Personas.Find(PersonaId);
                personamodifica.Unidad = personamodifica.Persona.Unidad;
                personamodifica.Categoria = personamodifica.Persona.Categoria;
                personamodifica.Bruto = persona.Bruto;
                personamodifica.Usuario = _common.TraePersona();
                personamodifica.Observaciones = persona.Observaciones;
                Context.LiquidacionesPersonas.Update(personamodifica);
            }
            else
            {
                personamodifica.Usuario = _common.TraePersona();
                personamodifica.Bruto = persona.Bruto;
                personamodifica.Observaciones = persona.Observaciones;
                Context.LiquidacionesPersonas.Update(personamodifica);
            }
            renglon.Importe = persona.Bruto;
            renglon.Observaciones = persona.Observaciones;
            Context.LiquidacionesRenglones.Update(renglon);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Adelanto Modificado Correctamente!!!");
            return RedirectToAction("index");
        }

        [ValidarPermisos]
        public ActionResult _ImportaDesdeExcel()
        {
            ImportaExcelDTO importa = new ImportaExcelDTO();
            return PartialView(importa);
        }
        [ValidarPermisos]
        public IActionResult Delete(Int64 Id)
        {
            var adelanto = Context.LiquidacionesPersonas.Find(Id);
            var renglon = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == adelanto.Id);
            Context.LiquidacionesRenglones.RemoveRange(renglon);
            Context.LiquidacionesPersonas.Remove(adelanto);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Adelanto Anulada Correctamente!!!");
            return RedirectToAction("index");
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
                var personas = Context.Personas.Where(x => x.Apellido.Contains(apellido)).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()} - NOU: " + x.NOU.ToString(),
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
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()} - NOU: " + x.NOU.ToString(),
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }
        [ValidarPermisos]
        public IActionResult _DescargaPlantilla()
        {
            return File("/Plantillas/PlantillaAdelantos.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaPersonas.xlsx");
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _ImportaDesdeExcel(ImportaExcelDTO importa, IFormFile excel)
        {
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            var liquidacion = Context.LiquidacionesMensuales.Find(Convert.ToInt32(Request.Cookies["LiquidacionId"]));
            if (importa.BorraRenglonesExistentes == true)
            {
                var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Liquidacion.Id == liquidacion.Id);
                Context.LiquidacionesRenglones.RemoveRange(renglones);
                var liquidacionpersonas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id);
                Context.LiquidacionesPersonas.RemoveRange(liquidacionpersonas);
            }
            var memoryStream = new MemoryStream();
            DateTime novedadmasiva = DateTime.Now;
            excel.CopyTo(memoryStream);
            var usuario = _common.TraePersona();
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    var persona = Context.Personas.FirstOrDefault();
                    try
                    {
                        persona = Context.Personas.FirstOrDefault(x => x.NOU == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                        if (persona == null)
                        {
                            persona = Context.Personas.OrderByDescending(x => x.Id).FirstOrDefault(x => x.Categoria.LiquidaHaberes == true && x.NOU != 0 && x.Baja == null && x.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                            if (persona == null)
                            {
                                persona = Context.Personas.OrderByDescending(x => x.Id).FirstOrDefault(x => x.Categoria.LiquidaHaberes == true && x.NOU != 0 && x.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                                if (persona == null)
                                {
                                    AddPageAlerts(PageAlertType.Error, "NOU y DNI Inexistente:" + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                                    return RedirectToAction("Index");
                                }
                            }
                        }
                    }
                    catch
                    {
                        AddPageAlerts(PageAlertType.Error, "Error en Columna DNI - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                    var existente = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Persona.Id == persona.Id && x.Liquidacion.Id == importa.Id);
                    if (existente != null)
                    {
                        AddPageAlerts(PageAlertType.Error, "NOU Ya Existente:" + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                    LiquidacionesPersonas liquidacionpersona = new LiquidacionesPersonas();
                    liquidacionpersona.LiquidaHaberesComplementaria = false;
                    liquidacionpersona.Bruto = Convert.ToDecimal(workSheet.Cells[renglon, 2].Value);
                    liquidacionpersona.Persona = Context.Personas.Find(persona.Id);
                    liquidacionpersona.Liquidacion = liquidacion;
                    liquidacionpersona.Categoria = persona.Categoria;
                    liquidacionpersona.Dependencia = persona.Dependencia;
                    liquidacionpersona.Unidad = persona.Unidad;
                    liquidacionpersona.Observaciones = workSheet.Cells[renglon, 2].Value.ToString();
                    Context.LiquidacionesPersonas.Add(liquidacionpersona);
                    LiquidacionesRenglones renglonnuevo = new LiquidacionesRenglones();
                    renglonnuevo.Concepto = Context.ConceptosHaberes.Find(895);
                    renglonnuevo.Importe = liquidacionpersona.Bruto;
                    renglonnuevo.Liquidacion = liquidacionpersona.Liquidacion;
                    renglonnuevo.Persona = liquidacionpersona;
                    Context.LiquidacionesRenglones.Add(renglonnuevo);
                }
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Success, (iRowCnt - 2).ToString() + " Personas Importadas Con Exito!!!!");
                return RedirectToAction("Index");
            }
        }
    }
}