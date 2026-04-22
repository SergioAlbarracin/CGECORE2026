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
using System.Collections.Generic;

namespace MicPersonas20.Controllers
{
    public class JuicioZonaController : BaseController
    {
        public JuicioZonaController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }

        [ValidarPermisos]
        public IActionResult JuicioZonaDataTable(int PersonaId)
        {
            var liquidaciones = Context.liquidacionesJuiciosCabecera.Where(x => x.FechaBaja==null && (PersonaId==0 || Context.liquidacionesJuiciosRenglones.Count(z=>z.Persona.Id==PersonaId)>0)).Select(x => new LiquidacionJuicioDTO { Id=x.Id,Autos=x.Autos,Fecha=x.Fecha,Juzgado=x.Juzgado,Expediente=x.Expediente }).AsQueryable();
            return DataTable(liquidaciones);
        }
        [ValidarPermisos]
        public ActionResult _Renglones(int LiquidacionId)
        {
            ViewBag.LiquidacionId = LiquidacionId;
            return PartialView();
        }
        [ValidarPermisos]
        public ActionResult RenglonesJuiciosDataTable(int LiquidacionId)
        {
            var renglones = Context.liquidacionesJuiciosRenglones.Where(x => x.Cabecera.Id ==LiquidacionId).Select(x => new LiquidacionJuicioRenglonesDTO { Id=x.Id,Apellido=x.Persona.Apellido,Grado=x.Persona.Categoria.Abreviatura,Nombres=x.Persona.Nombres,TotalLiquidado=x.Total}).ToList();
            return DataTable(renglones.AsQueryable());
        }
        [ValidarPermisos]
        public ActionResult Periodos(int PersonaId, int LiquidacionId)
        {
            ViewBag.PersonalId = PersonaId;
            ViewBag.LiquidacionId = LiquidacionId;
            var liquidacion = Context.liquidacionesJuiciosRenglones.FirstOrDefault(x => x.Persona.Id == PersonaId && x.Cabecera.Id == LiquidacionId);
            ViewBag.DatosPersona = liquidacion.Persona.Categoria.CodigoCGE.ToString() + " - " + liquidacion.Persona.Categoria.Abreviatura + " - " + liquidacion.Persona.Apellido + ", " + liquidacion.Persona.Nombres + " - DNI: " + liquidacion.Persona.DNI.ToString() + " - NOU: " + liquidacion.Persona.NOU.ToString();
            return PartialView();
        }
        [ValidarPermisos]
        public ActionResult PeriodosDataTable(int RenglonId, int LiquidacionId)
        {
            var persona = _common.TraePersona().EsAdministrador;
            var periodos = Context.liquidacionesJuiciosPeriodos.Where(x => x.Renglon.Id == RenglonId).OrderBy(x => x.Periodo.Periodo).Select(x => new LiquidacionJuicioPeriodosDTO { Id=x.Id,Periodo=x.Periodo.Periodo,Liquidacion=x.Periodo.Nombre,Diferencia=x.Diferencia,Importe=x.Importe,Interes=x.Interes,Nuevo=x.ValorNuevo,Original=x.ValorOriginal }).ToList();
            return DataTable(periodos.AsQueryable());
        }

        [ValidarPermisos]
        public IActionResult _Create()
        {
            var nuevaliquidacion = new LiquidacionesJuiciosCabecera();
            return PartialView(nuevaliquidacion);
        }

        [ValidarPermisos]
        [HttpPost]
        public IActionResult _Create(LiquidacionesJuiciosCabecera liquidacion)
        {
            var persona = _common.TraePersona();
            Context.liquidacionesJuiciosCabecera.Add(liquidacion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Expediente agregado Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult _CreateRenglon(int Id)
        {
            var nuevorenglon = new LiquidacionesJuiciosRenglones();
            nuevorenglon.Cabecera = Context.liquidacionesJuiciosCabecera.Find(Id);
            return PartialView(nuevorenglon);
        }

        [ValidarPermisos]
        [HttpPost]
        public IActionResult _CreateRenglon(LiquidacionesJuiciosRenglones renglon,int PersonaId)
        {
            var persona = _common.TraePersona();
            renglon.Persona = Context.Personas.Find(PersonaId);
            Context.liquidacionesJuiciosRenglones.Add(renglon);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Renglon agregado Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult _Edit(int Id)
        {
            var liquidacion = Context.liquidacionesJuiciosCabecera.Find(Id);
            return PartialView(liquidacion);
        }

        [ValidarPermisos]
        [HttpPost]
        public IActionResult _Edit(LiquidacionesJuiciosCabecera liquidacion)
        {
            var persona = _common.TraePersona();
            var d = Context.liquidacionesJuiciosCabecera.Find(liquidacion.Id);
            d.Autos = liquidacion.Autos;
            d.Expediente = liquidacion.Expediente;
            d.Fecha = liquidacion.Fecha;
            d.Juzgado = liquidacion.Juzgado;
            d.Observaciones = liquidacion.Observaciones;
            Context.liquidacionesJuiciosCabecera.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Expediente actualizado Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _Delete(int Id)
        {
            var persona = _common.TraePersona();
            var d = Context.liquidacionesJuiciosCabecera.Find(Id);
            d.FechaBaja = DateTime.Now;
            d.UsuarioBaja = persona;
            Context.liquidacionesJuiciosCabecera.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Expediente anulado Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        [HttpPost]
        public JsonResult BuscarPersonas(string Persona)
        {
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
                var personas = Context.Personas.Where(x => x.Apellido.Contains(apellido) && x.Nombres.Contains(nombres) && x.FechaAltaProvisoria == null && x.NOU>0).Select(x => new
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
                var personas = Context.Personas.Where(x =>x.DNI == DNI && x.FechaAltaProvisoria == null && x.NOU>0).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()} - NOU: " + x.NOU.ToString(),
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }
        public IActionResult _DescargaPlantilla()
        {
            return File("/Plantillas/PlantillaPersonas.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaPersonas.xlsx");
        }
        [ValidarPermisos]
        public IActionResult _DescargaPlantillaConceptos()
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
        public ActionResult _ImportaDesdeExcel(ImportaExcelDTO importa,IFormFile excel)
        {
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            var liquidacion = Context.LiquidacionesMensuales.Find(Convert.ToInt32(Request.Cookies["LiqudacionIndividualId"]));
            if (importa.BorraRenglonesExistentes==true)
            {
                var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Liquidacion.Id == liquidacion.Id );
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
                int ano = liquidacion.FechaPeriodoInicio.Year;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    var persona = Context.Personas.FirstOrDefault();
                        try
                        {
                            persona = Context.Personas.FirstOrDefault(x =>  x.NOU == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                            if (persona == null)
                            {
                                persona = Context.Personas.OrderByDescending(x=>x.Id).FirstOrDefault(x => x.Categoria.LiquidaHaberes==true && x.NOU!=0 && (x.Baja==null || x.Baja>=liquidacion.FechaPeriodoInicio) && x.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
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
                    if (existente!=null)
                    {
                        AddPageAlerts(PageAlertType.Error, "NOU Ya Existente:" + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                    LiquidacionesPersonas liquidacionpersona = new LiquidacionesPersonas();
                    liquidacionpersona.LiquidaHaberesComplementaria = false;
                    if (workSheet.Cells[renglon, 2].Value!=null)
                    {
                        if (workSheet.Cells[renglon, 2].Value.ToString().ToUpper() == "SI")
                        {
                            liquidacionpersona.LiquidaHaberesComplementaria = true;
                        }
                    }
                    if (workSheet.Cells[renglon, 3].Value != null)
                    {
                        if (workSheet.Cells[renglon, 3].Value.ToString().ToUpper() == "SI")
                        {
                            liquidacionpersona.LiquidaDescuentosDeLey = true;
                        }
                    }
                    if (workSheet.Cells[renglon, 4].Value != null)
                    {
                        if (workSheet.Cells[renglon, 4].Value.ToString().ToUpper() == "SI")
                        {
                            liquidacionpersona.LiquidaDescuentosEntidades = true;
                        }
                    }
                    if (workSheet.Cells[renglon, 5].Value != null)
                    {
                        if (workSheet.Cells[renglon, 5].Value.ToString().ToUpper() == "SI")
                        {
                            liquidacionpersona.LiquidaEmbargos = true;
                        }
                    }
                    if (workSheet.Cells[renglon, 6].Value != null)
                    {
                        if (workSheet.Cells[renglon, 6].Value.ToString().ToUpper() == "SI")
                        {
                            liquidacionpersona.LiquidacionContribucionesPatronales = true;
                        }
                    }
                    if (workSheet.Cells[renglon, 7].Value != null)
                    {
                        if (Convert.ToInt32(workSheet.Cells[renglon, 7].Value.ToString())>0 )
                        {
                            liquidacionpersona.DiasProporcionales= Convert.ToInt32(workSheet.Cells[renglon, 7].Value.ToString());
                        }
                    }
                    if (persona.Categoria.Oficial == true || persona.Categoria.Suboficial == true)
                    {
                        var familiaresccd = Context.Familiares.Where(x => x.Persona.Id == persona.Id && x.FechaBaja == null);
                        liquidacionpersona.CantidadPersonasCCD = 1;
                        foreach (var familiarccd in familiaresccd)
                        {
                            if (familiarccd.ConEmbargo == false)
                            {
                                if (familiarccd.Discapacidad == true)
                                {
                                    liquidacionpersona.CantidadPersonasCCD = liquidacionpersona.CantidadPersonasCCD + 1;
                                }
                                else if (familiarccd.Parentesco.Hijo == true && common.Edad(Convert.ToDateTime(familiarccd.FechaNacimiento)) < 21)
                                {
                                    liquidacionpersona.CantidadPersonasCCD = liquidacionpersona.CantidadPersonasCCD + 1;
                                }
                                else if (familiarccd.Parentesco.Hijo == true && common.Edad(Convert.ToDateTime(familiarccd.FechaNacimiento)) < 26 && (familiarccd.NielEscolaridad.Id == 4 || familiarccd.NielEscolaridad.Id == 5))
                                {
                                    liquidacionpersona.CantidadPersonasCCD = liquidacionpersona.CantidadPersonasCCD + 1;
                                }
                                else if (familiarccd.Parentesco.Esposa == true)
                                {
                                    liquidacionpersona.CantidadPersonasCCD = liquidacionpersona.CantidadPersonasCCD + 1;
                                }
                            }
                        }
                    }
                    liquidacionpersona.Persona = Context.Personas.Find(persona.Id);
                    liquidacionpersona.NumeroCuentaBNA = persona.CuentaBNA;
                    liquidacionpersona.Liquidacion = liquidacion;
                    liquidacionpersona.Categoria = persona.Categoria;
                    liquidacionpersona.Dependencia = persona.Dependencia;
                    liquidacionpersona.Unidad = persona.Unidad;
                    liquidacionpersona.CantidadHorasDocente = persona.CantidadHorasDocente;
                    if (persona.Categoria.Escalafon.Docente == true)
                    {
                        liquidacionpersona.Antiguedad = (ano - persona.FechaIngreso.Year) - (liquidacion.FechaPeriodoInicio.Month >= persona.FechaIngreso.Month ? 0 : 1);
                        liquidacionpersona.Antiguedad = liquidacionpersona.Antiguedad + persona.AnosExtras;
                        if (liquidacion.FechaPeriodoInicio.Month + persona.MesesExtras > 12)
                        {
                            liquidacionpersona.Antiguedad = liquidacionpersona.Antiguedad + 1;
                        }
                        liquidacionpersona.Antiguedad = liquidacionpersona.Antiguedad - (persona.AnosDescuento + (persona.MesesDescuento >= 6 ? 1 : 0));
                    }
                    else
                    {
                        liquidacionpersona.Antiguedad = ((persona.FechaIngreso.Month <= 6 ? (ano - persona.FechaIngreso.Year) : (ano - (persona.FechaIngreso.Year + 1))) < 0 ? 0 : persona.FechaIngreso.Month <= 6 ? (ano - persona.FechaIngreso.Year) : (ano - (persona.FechaIngreso.Year + 1)));
                        liquidacionpersona.Antiguedad = liquidacionpersona.Antiguedad + persona.AnosExtras + (persona.MesesExtras >= 6 ? 1 : 0);
                        liquidacionpersona.Antiguedad = liquidacionpersona.Antiguedad - (persona.AnosDescuento + (persona.MesesDescuento >= 6 ? 1 : 0));
                    }
                    if (liquidacionpersona.Antiguedad > 40)
                    {
                        liquidacionpersona.Antiguedad = 40;
                    }
                    liquidacionpersona.PorcentajeALiquidar = 100;
                    if (persona.Baja != null)
                    {
                        if (persona.Baja < liquidacion.FechaPeriodoFinal)
                        {
                            if (persona.Baja <= liquidacion.FechaPeriodoInicio)
                            {
                                liquidacionpersona.PorcentajeALiquidar = 0;
                            }
                            else
                            {
                                liquidacionpersona.PorcentajeALiquidar = Convert.ToDateTime(persona.Baja).Day / Convert.ToDecimal(0.3);
                            }
                        }
                    }
                    if (liquidacionpersona.DiasProporcionales > 0)
                    {
                        liquidacionpersona.PorcentajeALiquidar = (liquidacionpersona.DiasProporcionales / 30) * 100;
                    }
                    Context.LiquidacionesPersonas.Add(liquidacionpersona);
                    if (importa.LiquidaHaberes==true)
                    {
                        Context.SaveChanges();
                        servicio.LiquidaHaberes(liquidacion.Id, liquidacionpersona.Persona.Id, 0, 0);
                    }
                }
                Context.SaveChanges();
                if (importa.LiquidaHaberes == true)
                {
                    servicio.ProcesaFinal(0, liquidacion.Id);
                }
                AddPageAlerts(PageAlertType.Success, (iRowCnt - 2).ToString() + " Personas Importadas Con Exito!!!!");
                return RedirectToAction("Index");
            }
        }
        public ActionResult _ImportaDesdeExcelConceptos()
        {
            ImportaExcelDTO importa = new ImportaExcelDTO();
            return PartialView(importa);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _ImportaDesdeExcelConceptos(ImportaExcelDTO importa, IFormFile excel)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(Convert.ToInt32(Request.Cookies["LiqudacionIndividualId"]));
            int ano = liquidacion.FechaPeriodoInicio.Year;
            var memoryStream = new MemoryStream();
            DateTime novedadmasiva = DateTime.Now;
            excel.CopyTo(memoryStream);
            var usuario = _common.TraePersona();
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                string error = "DNI ";
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    var persona = Context.Personas.FirstOrDefault();
                    if (workSheet.Cells[renglon, 10].Value != null)
                    {
                        try
                        {
                            var personas = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.NOU == Convert.ToInt32(workSheet.Cells[renglon, 10].Value));
                            if (personas == null)
                            {
                                var personaagrega = Context.Personas.FirstOrDefault(x => x.NOU == Convert.ToInt32(workSheet.Cells[renglon, 10].Value));
                                if (personaagrega == null)
                                {
                                    AddPageAlerts(PageAlertType.Error, "NOU Inexistente:" + workSheet.Cells[renglon, 10].Value.ToString() + " - Renglon: " + renglon.ToString());
                                    return RedirectToAction("Index");
                                }
                                else
                                {
                                    LiquidacionesPersonas liquidacionpersona = new LiquidacionesPersonas();
                                    liquidacionpersona.LiquidaHaberesComplementaria = false;
                                    liquidacionpersona.Persona = Context.Personas.Find(personaagrega.Id);
                                    liquidacionpersona.Liquidacion = liquidacion;
                                    liquidacionpersona.Categoria = personaagrega.Categoria;
                                    liquidacionpersona.Dependencia = personaagrega.Dependencia;
                                    liquidacionpersona.Unidad = personaagrega.Unidad;
                                    liquidacionpersona.Antiguedad = ((personaagrega.FechaIngreso.Month <= 6 ? (ano - personaagrega.FechaIngreso.Year) : (ano - (personaagrega.FechaIngreso.Year + 1))) < 0 ? 0 : personaagrega.FechaIngreso.Month <= 6 ? (ano - personaagrega.FechaIngreso.Year) : (ano - (personaagrega.FechaIngreso.Year + 1)));
                                    liquidacionpersona.Antiguedad = liquidacionpersona.Antiguedad + personaagrega.AnosExtras + (personaagrega.MesesExtras >= 6 ? 1 : 0);
                                    if (personaagrega.Baja != null)
                                    {
                                        if (personaagrega.Baja < liquidacion.FechaPeriodoFinal)
                                        {
                                            if (personaagrega.Baja <= liquidacion.FechaPeriodoInicio)
                                            {
                                                liquidacionpersona.PorcentajeALiquidar = 0;
                                            }
                                            else
                                            {
                                                liquidacionpersona.PorcentajeALiquidar = Convert.ToDateTime(personaagrega.Baja).Day / Convert.ToDecimal(0.3);
                                            }
                                        }
                                    }
                                    Context.LiquidacionesPersonas.Add(liquidacionpersona);
                      //              Context.SaveChanges();
                                }
                            }
                            var listapersona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.NOU == Convert.ToInt32(workSheet.Cells[renglon, 10].Value));
                            if (listapersona == null)
                            {
                                AddPageAlerts(PageAlertType.Error, "NOU Inexistente en esta Liquidacion:" + workSheet.Cells[renglon, 10].Value.ToString() + " - Renglon: " + renglon.ToString());
                                return RedirectToAction("Index");
                            }
                            persona = listapersona.Persona;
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
                            var listapersona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                            if (listapersona==null)
                            {
                                //AddPageAlerts(PageAlertType.Error, "DNI Inexistente En Esta Liquidacion:" + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                                //return RedirectToAction("Index");
                                error = error + Convert.ToInt32(workSheet.Cells[renglon, 1].Value).ToString() + " - ";
                                continue;
                            }
                            persona = listapersona.Persona;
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
                        if (workSheet.Cells[renglon, 3].Value == null)
                        {
                            workSheet.Cells[renglon, 3].Value = "";
                        }
                        concepto = Context.ConceptosHaberes.FirstOrDefault(x => x.Codigo == Convert.ToInt32(workSheet.Cells[renglon, 2].Value) && x.SubCodigo.Trim() == workSheet.Cells[renglon, 3].Value.ToString().Trim());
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
                    conceptonuevo.Hasta = Convert.ToDateTime(workSheet.Cells[renglon, 5].Value);
                    conceptonuevo.DesdeOrigen = Convert.ToDateTime(workSheet.Cells[renglon, 6].Value);
                    conceptonuevo.HastaOrigen = Convert.ToDateTime(workSheet.Cells[renglon, 7].Value);
                    var existente = Context.PersonasConceptos.Where(x => x.Rechazado == null && x.FechaBaja == null && x.Persona.Id == persona.Id && x.Conceptos.Id == concepto.Id && x.Desde == conceptonuevo.Desde && x.Hasta == conceptonuevo.Hasta && x.DesdeOrigen == conceptonuevo.DesdeOrigen && x.HastaOrigen == conceptonuevo.HastaOrigen && x.Liquidacion.Id == liquidacion.Id);
                    if (existente.Count() > 0)
                    {
                        AddPageAlerts(PageAlertType.Error, "Persona: " + persona.DNI.ToString() + " - " + persona.Apellido + ", " + persona.Nombres + " - Concepto: " + concepto.Codigo.ToString() + concepto.SubCodigo + " - Renglon: " + renglon.ToString() + " Ya Existente!!!");
                        return RedirectToAction("Index");
                    }
                    conceptonuevo.CargaMasiva = novedadmasiva;
                    if (workSheet.Cells[renglon, 8].Value != null)
                    {
                        conceptonuevo.Observaciones = workSheet.Cells[renglon, 8].Value.ToString();
                    }
                    conceptonuevo.Valor = Convert.ToDecimal(workSheet.Cells[renglon, 9].Value);
                    Context.PersonasConceptos.Add(conceptonuevo);
                    //Context.SaveChanges();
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
//                    Context.SaveChanges();
                }
                Context.SaveChanges();
                if (error.Length>10)
                {
                    AddPageAlerts(PageAlertType.Error, error);
                }
                AddPageAlerts(PageAlertType.Success, (iRowCnt - 2).ToString() + " Novedades Masivas Importadas Con Exito!!!!");
                return RedirectToAction("Index");
            }
        }
        public ActionResult _ImportaDesdeExcelConceptosNuevos()
        {
            ImportaExcelDTO importa = new ImportaExcelDTO();
            return PartialView(importa);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _ImportaDesdeExcelConceptosNuevos(ImportaExcelDTO importa, IFormFile excel)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(Convert.ToInt32(Request.Cookies["LiqudacionIndividualId"]));
            int ano = liquidacion.FechaPeriodoInicio.Year;
            var memoryStream = new MemoryStream();
            DateTime novedadmasiva = DateTime.Now;
            excel.CopyTo(memoryStream);
            var usuario = _common.TraePersona();
            int errores = 0;
            int aciertos = 0;
            string textoerrores = "";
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
                            var personas = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.NOU == Convert.ToInt32(workSheet.Cells[renglon, 10].Value));
                            if (personas == null)
                            {
                                var personaagrega = Context.Personas.FirstOrDefault(x => x.NOU == Convert.ToInt32(workSheet.Cells[renglon, 10].Value));
                                if (personaagrega == null)
                                {
                                    textoerrores=textoerrores+ "NOU Inexistente:" + workSheet.Cells[renglon, 10].Value.ToString() + " - Renglon: " + renglon.ToString();
                                    errores = errores + 1;
                                }
                                else
                                {
                                    LiquidacionesPersonas liquidacionpersona = new LiquidacionesPersonas();
                                    liquidacionpersona.LiquidaHaberesComplementaria = false;
                                    liquidacionpersona.Persona = Context.Personas.Find(personaagrega.Id);
                                    liquidacionpersona.Liquidacion = liquidacion;
                                    liquidacionpersona.Categoria = personaagrega.Categoria;
                                    liquidacionpersona.Dependencia = personaagrega.Dependencia;
                                    liquidacionpersona.Unidad = personaagrega.Unidad;
                                    liquidacionpersona.Antiguedad = ((personaagrega.FechaIngreso.Month <= 6 ? (ano - personaagrega.FechaIngreso.Year) : (ano - (personaagrega.FechaIngreso.Year + 1))) < 0 ? 0 : personaagrega.FechaIngreso.Month <= 6 ? (ano - personaagrega.FechaIngreso.Year) : (ano - (personaagrega.FechaIngreso.Year + 1)));
                                    liquidacionpersona.Antiguedad = liquidacionpersona.Antiguedad + personaagrega.AnosExtras + (personaagrega.MesesExtras >= 6 ? 1 : 0);
                                    if (personaagrega.Baja != null)
                                    {
                                        if (personaagrega.Baja < liquidacion.FechaPeriodoFinal)
                                        {
                                            if (personaagrega.Baja <= liquidacion.FechaPeriodoInicio)
                                            {
                                                liquidacionpersona.PorcentajeALiquidar = 0;
                                            }
                                            else
                                            {
                                                liquidacionpersona.PorcentajeALiquidar = Convert.ToDateTime(personaagrega.Baja).Day / Convert.ToDecimal(0.3);
                                            }
                                        }
                                    }
                                    Context.LiquidacionesPersonas.Add(liquidacionpersona);
                                    Context.SaveChanges();
                                }
                            }
                            persona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.NOU == Convert.ToInt32(workSheet.Cells[renglon, 10].Value)).Persona;
                            if (persona == null)
                            {
                                textoerrores = textoerrores + "NOU Inexistente:" + workSheet.Cells[renglon, 10].Value.ToString() + " - Renglon: " + renglon.ToString();
                                errores = errores + 1;
                            }
                        }
                        catch
                        {
                            textoerrores = textoerrores +  "Error en Columna NOU - Renglon: " + renglon.ToString();
                            errores = errores + 1;
                        }
                    }
                    else
                    {
                        try
                        {
                            persona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value)).Persona;
                            if (persona == null)
                            {
                                textoerrores = textoerrores + "DNI Inexistente:" + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString();
                                errores = errores + 1;
                            }
                        }
                        catch
                        {
                            textoerrores = textoerrores + "Error en Columna DNI - Renglon: " + renglon.ToString();
                            errores = errores + 1;
                        }
                    }
                    var concepto = Context.ConceptosHaberes.FirstOrDefault();
                    try
                    {
                        if (workSheet.Cells[renglon, 3].Value == null)
                        {
                            workSheet.Cells[renglon, 3].Value = "";
                        }
                        concepto = Context.ConceptosHaberes.FirstOrDefault(x => x.NovedadesPersonas == true && x.Codigo == Convert.ToInt32(workSheet.Cells[renglon, 2].Value) && x.SubCodigo.Trim() == workSheet.Cells[renglon, 3].Value.ToString().Trim());
                        if (concepto == null)
                        {
                            textoerrores = textoerrores + "Concepto Inexistente:" + workSheet.Cells[renglon, 2].Value.ToString() + workSheet.Cells[renglon, 3].Value.ToString() + " - Renglon: " + renglon.ToString();
                            errores = errores + 1;
                        }
                    }
                    catch
                    {
                        textoerrores = textoerrores + "Error en Columna Concepto - Renglon: " + renglon.ToString();
                    }
                        if (concepto!=null && persona!=null)
                    {
                        try
                        {
                            var DesdeOrigen = Convert.ToDateTime(workSheet.Cells[renglon, 6].Value);
                            var HastaOrigen = Convert.ToDateTime(workSheet.Cells[renglon, 7].Value);
                            var Desde = Convert.ToDateTime(workSheet.Cells[renglon, 4].Value);
                            if (Desde < liquidacion.FechaPeriodoInicio)
                            {
                                AddPageAlerts(PageAlertType.Error, "Error en Fecha Desde Menor Al Periodo Actual - Renglon: " + renglon.ToString());
                                return RedirectToAction("Index");
                            }
                            var Hasta = Convert.ToDateTime(workSheet.Cells[renglon, 5].Value);
                            if (Hasta < liquidacion.FechaPeriodoInicio)
                            {
                                AddPageAlerts(PageAlertType.Error, "Error en Fecha Desde Menor Al Periodo Actual - Renglon: " + renglon.ToString());
                                return RedirectToAction("Index");
                            }
                            var existente = Context.PersonasConceptos.Where(x => x.Rechazado == null && x.FechaBaja == null && x.Persona.Id == persona.Id && x.Conceptos.Id == concepto.Id && x.Desde == Desde && x.Hasta == Hasta && x.DesdeOrigen == DesdeOrigen && x.HastaOrigen == HastaOrigen && x.Liquidacion.Id == liquidacion.Id);
                            if (existente.Count() > 0)
                            {
                                textoerrores = textoerrores + "Persona: " + persona.DNI.ToString() + " - " + persona.Apellido + ", " + persona.Nombres + " - Concepto: " + concepto.Codigo.ToString() + concepto.SubCodigo + " - Renglon: " + renglon.ToString() + " Ya Existente!!!";
                                errores = errores + 1;
                            }
                            else
                            {
                                PersonasConceptos conceptonuevo = new PersonasConceptos();
                                conceptonuevo.Liquidacion = liquidacion;
                                conceptonuevo.Persona = persona;
                                conceptonuevo.UsuarioActualizador = _common.TraePersona();
                                conceptonuevo.Conceptos = concepto;
                                conceptonuevo.FechaHoraActualizacion = novedadmasiva;
                                conceptonuevo.Desde = Convert.ToDateTime(workSheet.Cells[renglon, 4].Value);
                                conceptonuevo.Hasta = Convert.ToDateTime(workSheet.Cells[renglon, 5].Value);
                                conceptonuevo.DesdeOrigen = Convert.ToDateTime(workSheet.Cells[renglon, 6].Value);
                                conceptonuevo.HastaOrigen = Convert.ToDateTime(workSheet.Cells[renglon, 7].Value);
                                conceptonuevo.CargaMasiva = novedadmasiva;
                                if (workSheet.Cells[renglon, 8].Value != null)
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
                                aciertos = aciertos + 1;
                            }
                        }
                        catch
                        {
                            textoerrores = textoerrores + "Error en Columna Fechas - Renglon: " + renglon.ToString();
                        }
                    }
                }
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Success, (iRowCnt - 2).ToString() + " Novedades Masivas Importadas Con Exito!!!! - "+aciertos.ToString()+" Aciertos - "+errores.ToString()+" Errores");
                return RedirectToAction("Index");
            }
        }
        [ValidarPermisos]
        public IActionResult _EditaImporte(Int64 Id)
        {

            var renglon = Context.LiquidacionesRenglones.Find(Id);
            return PartialView(renglon);
        }

        [ValidarPermisos]
        [HttpPost]
        public IActionResult _EditaImporte(LiquidacionesRenglones renglon)
        {
            var d = Context.LiquidacionesRenglones.Find(renglon.Id);
            d.Importe = renglon.Importe;
            Context.LiquidacionesRenglones.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Importe Actualizado Correctamente!!!");
            return RedirectToAction("index");
        }
    }
}