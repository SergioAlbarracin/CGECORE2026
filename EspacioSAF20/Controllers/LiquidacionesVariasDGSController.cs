using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.IO;
using System;
using System.Collections.Generic;
using OfficeOpenXml;
using DAL.Security;
using EspacioSAF20.Services;
using Microsoft.AspNetCore.Identity;

namespace EspacioSAF20.Controllers
{
    public class LiquidacionesVariasDGSController : BaseController
    {
        ApiIntranetEA api = new ApiIntranetEA();
        public LiquidacionesVariasDGSController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult IndexRenglones(int Id)
        {
            var cabecera = Context.ViaticosCabecera.Find(Id);
            @ViewBag.PermiteEditar = false;
            if (cabecera.Rendicion == null)
            {
                @ViewBag.PermiteEditar = true;
            }
            @ViewBag.CabeceraId = Id;
            return PartialView("IndexRenglones");
        }
        [ValidarPermisos]
        public IActionResult IndexDocumentos(int Id)
        {
            var cabecera = Context.ViaticosCabecera.Find(Id);
            @ViewBag.PermiteEditar = false;
            if (cabecera.Rendicion == null)
            {
                @ViewBag.PermiteEditar = true;
            }
            @ViewBag.CabeceraId = Id;
            return PartialView("IndexDocumentos");
        }
        [ValidarPermisos]
        public IActionResult ViaticosDataTable()
        {
            var persona = _common.TraePersona();
            var viaticos = Context.ViaticosCabecera.Where(x => x.TipoLiquidacionViatico.Viatico==false && x.Unidad.Id == persona.Unidad.Id && x.Anulada == null).OrderByDescending(x => x.Fecha).Select(x => new ViaticosCabeceraDTO { Fecha = x.Fecha, Destino = x.Destino, Motivo = x.Motivo, Id = x.Id, OrdenadaPor = x.OrdenadaPor, CantidadRecibos = x.Renglones.Count,RendicionId=x.NumeroRendicion,Tipo=x.TipoLiquidacionViatico.Nombre });
            return DataTable(viaticos);
        }
        [ValidarPermisos]
        public IActionResult ViaticosRenglonesDataTable(int id)
        {
            var renglones = Context.ViaticosRenglones.Where(x => x.ViaticoCabecera.Id == id).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new DGSRenglonesDTO { Apellido = x.Persona.Apellido, DNI = x.Persona.DNI, Id = x.Id, Observaciones = x.Observaciones,Menor=x.Menor==true?"SI":"NO",Mayor=x.Mayor==true?"SI":"NO", ConAsistencia = x.Asistencia==true?"SI":"NO", Nombres = x.Persona.Nombres, Grado = x.Persona.Categoria.Abreviatura });
            return DataTable(renglones);
        }
        [ValidarPermisos]
        public IActionResult ViaticosDocumentosDataTable(int id)
        {
            var documentos = Context.ViaticosDocumentos.Where(x => x.ViaticoCabecera.Id == id).OrderBy(x => x.Tipo.Nombre).ThenBy(x => x.Descripcion).Select(x => new ViaticosDocumentosDTO { Tipo = x.Tipo.Nombre, Descripcion = x.Descripcion, Id = x.Id });
            return DataTable(documentos);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            ViaticosCabecera viatico = new ViaticosCabecera();
            var tipo = Context.TiposViaticos.Find(1);
            viatico.TipoViatico = tipo;
            viatico.Motivo = "EMP 2026 - Anexo 27 -DGS";
            var persona = _common.TraePersona();
            var circuito = Context.CircuitosControlViaticos.FirstOrDefault(x => x.SafOrigen.Id == persona.Unidad.SAF.Id);
            ViewBag.Tipos = Context.TiposLiquidacionesViaticos.Where(x=>x.DGS==true).OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Circuitos = Context.CircuitosControlViaticos.Where(x => x.SafOrigen.Id == persona.Unidad.SAF.Id).OrderBy(x => x.Descripcion).Select(g => new SelectListItem() { Text = g.Descripcion, Value = g.Id.ToString() });
            ViewBag.FuentesFinanciamiento = Context.FuentesFinanciamiento.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(viatico);
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Create(ViaticosCabecera cabecera, IFormFile DocumentacionRespaldatoria1, IFormFile DocumentacionRespaldatoria2)
        {
            try
            {
                ModelState.Remove("Id");
                if (ModelState.IsValid)
                {
                    var persona = _common.TraePersona();
                    var tipoliquidacionviatico = Context.TiposLiquidacionesViaticos.Find(cabecera.TipoLiquidacionViatico.Id);
                    var fuentefin = Context.FuentesFinanciamiento.Find(1);
                    var circuito = Context.CircuitosControlViaticos.FirstOrDefault(x=>x.SafOrigen.Id == persona.Unidad.SAF.Id);
                    cabecera.TipoLiquidacionViatico = tipoliquidacionviatico;
                    cabecera.FuenteFinanciamiento = fuentefin;
                    cabecera.Circuito = circuito;
                    cabecera.Fecha = DateTime.Now;
                    cabecera.Unidad = persona.Unidad;
                    Context.ViaticosCabecera.Add(cabecera);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se cargo correctamente el Requerimiento de "+tipoliquidacionviatico.Nombre);
                    return RedirectToAction("Index", "LiquidacionesVariasDGS");
                }
                else
                {
                    return PartialView(cabecera);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al cargar el Requerimiento. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "LiquidacionesVariasDGS");
            }
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            try
            {
                var viatico = Context.ViaticosCabecera.Find(id);
                viatico.Anulada = DateTime.Now;
                viatico.AnuladaPor = _common.TraePersona();
                Context.ViaticosCabecera.Update(viatico);
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception)
            {
                return RedirectToAction("Index", "Viaticos");
            }
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            var persona = _common.TraePersona();
            var viatico = Context.ViaticosCabecera.Find(id);
            ViewBag.Destinos = Context.Destinos.Where(x => x.Tipo.Id == viatico.TipoViatico.Id).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Tipos = Context.TiposLiquidacionesViaticos.Where(x => x.DGS == true).OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.TiposPagos = Context.TiposPagos.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Circuitos = Context.CircuitosControlViaticos.Where(x => x.SafOrigen.Id == persona.Unidad.SAF.Id).OrderBy(x => x.Descripcion).Select(g => new SelectListItem() { Text = g.Descripcion, Value = g.Id.ToString() });
            ViewBag.FuentesFinanciamiento = Context.FuentesFinanciamiento.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(viatico);
        }
        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Edit(ViaticosCabecera viatico, IFormFile DocumentacionRespaldatoria1, IFormFile DocumentacionRespaldatoria2)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var d = Context.ViaticosCabecera.Find(viatico.Id);
                    var tipoviatico = Context.TiposLiquidacionesViaticos.Find(viatico.TipoLiquidacionViatico.Id);
                    d.Motivo = viatico.Motivo;
                    d.TipoLiquidacionViatico = tipoviatico;
                    Context.ViaticosCabecera.Update(d);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se modifico corretamente el Requerimiento de "+tipoviatico.Nombre);
                    return RedirectToAction("Index", "LiquidacionesVariasDGS");
                }
                else
                {
                    return PartialView(viatico);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al modificar el Requerimiento. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "LiquidacionesVariasDGS");
            }
        }
        [ValidarPermisos]
        public ActionResult _CreateRenglon(int Id, bool CopiaAnterior)
        {
            ViaticosRenglones renglon = new ViaticosRenglones();
            var cabecera = Context.ViaticosCabecera.Find(Id);
            renglon.ViaticoCabecera = cabecera;
            var ultimorenglon = Context.ViaticosRenglones.OrderByDescending(x => x.Id).FirstOrDefault(x => x.ViaticoCabecera.Id == Id);
            if (CopiaAnterior == true && ultimorenglon != null)
            {
                renglon.Importe = ultimorenglon.Importe;
            }
            return PartialView(renglon);
        }
        [ValidarPermisos]
        public ActionResult _EditRenglon(int Id)
        {
            var renglon = Context.ViaticosRenglones.Find(Id);
            return PartialView(renglon);
        }

        [ValidarPermisos]
        public ActionResult _CreateDocumento(int Id)
        {
            ViaticosDocumentos documento = new ViaticosDocumentos();
            var cabecera = Context.ViaticosCabecera.Find(Id);
            documento.ViaticoCabecera = cabecera;
            ViewBag.Tipos = Context.TipoDocumentoViatico.Where(x => x.DGSPlanilla == true).OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(documento);
        }
        [ValidarPermisos]
        public ActionResult _EditDocumento(int Id)
        {
            var documento = Context.ViaticosDocumentos.Find(Id);
            ViewBag.Tipos = Context.TipoDocumentoViatico.Where(x => x.DGSPlanilla == true).OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(documento);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _CreateRenglon(ViaticosRenglones renglon, Int64 PersonaId)
        {
                var cabecera = Context.ViaticosCabecera.Find(renglon.ViaticoCabecera.Id);
                var persona = Context.Personas.Find(PersonaId);
                if (persona == null)
                {
                    return BadRequest("Persona Inexistente!!!");
                }
                renglon.Id = 0;
                renglon.Persona = persona;
                renglon.ViaticoCabecera = cabecera;
                Context.ViaticosRenglones.Add(renglon);
                Context.SaveChangesAsync();
                AddPageAlerts(PageAlertType.Success, "Se cargo correctamente el Renglon");
                return RedirectToAction("Index", "LiquidacionesVariasDGS");
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _EditRenglon(ViaticosRenglones renglon, Int64 PersonaId)
        {
            var d = Context.ViaticosRenglones.Find(renglon.Id);
            if (PersonaId > 0)
            {
                d.Persona = Context.Personas.Find(PersonaId);
            }
            d.Observaciones = renglon.Observaciones;
            d.Asistencia = renglon.Asistencia;
            Context.ViaticosRenglones.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se actualizo correctamente el Renglon");
            return Ok();
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _CreateDocumento(ViaticosDocumentos documento, IFormFile Binario)
        {
            documento.Id = 0;
            documento.ViaticoCabecera = Context.ViaticosCabecera.Find(documento.ViaticoCabecera.Id);
            if (Binario == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Especificar Un Archivo a Subir!!!");
                return RedirectToAction("Index", "LiquidacionesVariasDGS");
            }
            var memoryStream = new System.IO.MemoryStream();
            Binario.CopyTo(memoryStream);
            documento.Binario = memoryStream.ToArray();
            documento.NombreArchivo = Binario.FileName;
            documento.Tipo = Context.TipoDocumentoViatico.Find(documento.Tipo.Id);
            DocumentosSubidaDTO docu = api.GeneraDocumentoEA(_common.TraeUsuarioUAT(), documento.Binario, documento.Descripcion, 1, 0, null, documento.NombreArchivo);
            documento.TokenDocumento = docu.Token;
            Context.ViaticosDocumentos.Add(documento);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se cargo correctamente el Documento");
            return RedirectToAction("Index", "LiquidacionesVariasDGS");
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _EditDocumento(ViaticosDocumentos documento, IFormFile Binario)
        {
            var d = Context.ViaticosDocumentos.Find(documento.Id);
            if (Binario != null)
            {
                var memoryStream = new System.IO.MemoryStream();
                Binario.CopyTo(memoryStream);
                d.Binario = memoryStream.ToArray();
                d.NombreArchivo = Binario.FileName;
                DocumentosSubidaDTO docu = api.GeneraDocumentoEA(_common.TraeUsuarioUAT(), d.Binario, documento.Descripcion, 1, 0, null, d.NombreArchivo);
                d.TokenDocumento = docu.Token;
            }
            d.Tipo = Context.TipoDocumentoViatico.Find(documento.Tipo.Id);
            d.Descripcion = documento.Descripcion;
            Context.ViaticosDocumentos.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se actualizo correctamente el Documento");
            return RedirectToAction("Index", "LiquidacionesVariasDGS");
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
                var personas = Context.Personas.Where(x => x.FechaAltaProvisoria==null && (x.Baja>DateTime.Now || x.Baja==null) && x.Apellido.Contains(apellido) && x.Nombres.Contains(nombres)).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()}",
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
            else
            {
                var personas = Context.Personas.Where(x => x.FechaAltaProvisoria==null && (x.Baja>DateTime.Now || x.Baja==null) && x.DNI == DNI).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()}",
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }
        [ValidarPermisos]
        public IActionResult _DeleteRenglon(int id)
        {
            Context.ViaticosRenglones.Remove(Context.ViaticosRenglones.Find(id));
            Context.SaveChanges();
            return Ok();
        }
        [ValidarPermisos]
        public IActionResult _DeleteDocumento(int id)
        {
            Context.ViaticosDocumentos.Remove(Context.ViaticosDocumentos.Find(id));
            Context.SaveChanges();
            return Ok();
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
            var cabecera = Context.ViaticosCabecera.Find(importa.Id);
            var memoryStream = new MemoryStream();
            excel.CopyTo(memoryStream);
            List<ViaticosRenglones> lista = new List<ViaticosRenglones>();
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    if (workSheet.Cells[renglon, 1].Value==null)
                    {
                        break;
                    }
                    var persona = Context.Personas.FirstOrDefault(x => x.FechaAltaProvisoria==null && (x.Baja>cabecera.Fecha || x.Baja==null) && x.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                    if (persona == null)
                    {
                        AddPageAlerts(PageAlertType.Error, "DNI Inexistente:" + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index", "LiquidacionesVariasDGS");
                    }
                    try
                    {
                        ViaticosRenglones viaticorenglon = new ViaticosRenglones();
                        viaticorenglon.ViaticoCabecera = cabecera;
                        DateTime valorfecha = new DateTime();
                        if (workSheet.Cells[renglon, 2].Value.ToString()=="SI")
                        {

                            viaticorenglon.Asistencia = true;
                        }
                        viaticorenglon.Persona = persona;
                        if (common.Edad(persona.FechaNacimiento)>-21)
                        {
                            viaticorenglon.Mayor=true;
                        }
                        else
                        {
                            viaticorenglon.Menor = true;
                        }
                            lista.Add(viaticorenglon);
                    }
                    catch
                    {
                        AddPageAlerts(PageAlertType.Error, "Fila Incorrecta DNI: " + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index", "LiquidacionesVariasDGS");
                    }
                }
                if (importa.BorraRenglonesExistentes == true)
                {
                    var listaexistente = Context.ViaticosRenglones.Where(x => x.ViaticoCabecera.Id == importa.Id);
                    Context.ViaticosRenglones.RemoveRange(listaexistente);
                    Context.SaveChanges();
                }
                Context.ViaticosRenglones.AddRange(lista);
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Success, (iRowCnt - 1).ToString() + " Renglones Importados Con Exito!!!!");
                return RedirectToAction("Index", "LiquidacionesVariasDGS");
            }
        }
        [ValidarPermisos]
        public ActionResult _TildarPersonas(int Id)
        {
            var persona = _common.TraePersona();
            DGSTildaRenglonesDTO cabecera = new DGSTildaRenglonesDTO();
            cabecera.Id = Id;
            var personas=Context.Personas.Where(x => x.Categoria.Escalafon.Militar==true && x.FechaAltaProvisoria == null && (x.Unidad.Id==persona.Unidad.Id || (x.Unidad.Codigo==x.Unidad.ULH.Codigo && x.Unidad.Codigo.Substring(0,1)=="Y")) && (x.Baja > DateTime.Now || x.Baja == null)).OrderBy(x => x.Apellido).ThenBy(x => x.Nombres);
            List<RendicioRenglonDGSDTO> lista= new List<RendicioRenglonDGSDTO>();
            var renglones=Context.ViaticosRenglones.Where(x => x.ViaticoCabecera.Id == Id).ToList();
            foreach (var p in personas)
            {
                RendicioRenglonDGSDTO renglon = new RendicioRenglonDGSDTO();
                renglon.Id = p.Id;
                renglon.DNI = p.DNI;
                renglon.Nombres = p.Nombres;
                renglon.Apellido = p.Apellido;
                renglon.Grado = p.Categoria.Abreviatura;
                if (common.Edad(p.FechaNacimiento) >= 40)
                {
                    renglon.Mayor40 = "SI";
                }
                else
                {
                    renglon.Menor40 = "SI";
                }
                var existe = renglones.FirstOrDefault(x => x.Persona.Id == renglon.Id);
                if (existe!=null)
                {
                    renglon.Selecciona = true;
                    renglon.FactorRiesgo = existe.Asistencia;
                }
                lista.Add(renglon);
            }
            cabecera.Renglones = lista;
            return PartialView(cabecera);
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _TildarPersonas(DGSTildaRenglonesDTO cabecera)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var viatico = Context.ViaticosCabecera.Find(cabecera.Id);
                    var renglones = Context.ViaticosRenglones.Where(x => x.ViaticoCabecera.Id == viatico.Id);
                    Context.RemoveRange(renglones);
                    foreach(var renglon in cabecera.Renglones)
                    {
                        if (renglon.Selecciona==true)
                        {
                            var agrega = new ViaticosRenglones();
                            agrega.ViaticoCabecera = viatico;
                            agrega.Persona = Context.Personas.Find(renglon.Id);
                            if (common.Edad(agrega.Persona.FechaNacimiento) >= 40)
                            {
                                agrega.Mayor =true;
                            }
                            else
                            {
                                agrega.Menor = true;
                            }
                            agrega.Asistencia = renglon.FactorRiesgo;
                            Context.ViaticosRenglones.Add(agrega);
                        }
                    }
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se cargaron correctamente Los Renglones Tildados");
                    return RedirectToAction("Index", "LiquidacionesVariasDGS");
                }
                else
                {
                    return PartialView(cabecera);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al cargar el Requerimiento. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "LiquidacionesVariasDGS");
            }
        }
        [ValidarPermisos]
        public IActionResult _DescargaPlantilla()
        {
            return File("/Plantillas/PlantillaLiquidacionesDGS.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaLiquidacionesDGS.xlsx");
        }
        [ValidarPermisos]
        public IActionResult _VerPlanilla(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _Documento(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            return new FileContentResult(common.Reporting("PlanillaDGS", parametros, "PDF", Context), "application/pdf");
        }
        public IActionResult _DescargaDocumento(int Id)
        {
            var documento = Context.ViaticosDocumentos.Find(Id);
            return File(documento.Binario, "application/pdf", documento.NombreArchivo);
        }
        [ValidarPermisos]
        public IActionResult _CopiaPlanilla(int id)
        {
            var cabecera = Context.ViaticosCabecera.Find(id);
            var renglones = Context.ViaticosRenglones.Where(x => x.ViaticoCabecera.Id == id);
            var documentos = Context.ViaticosDocumentos.Where(x => x.ViaticoCabecera.Id == id);
            var cabeceranueva = new ViaticosCabecera();
            cabeceranueva.Alojamiento = cabecera.Alojamiento;
            cabeceranueva.Circuito = cabecera.Circuito;
            cabeceranueva.Fecha = DateTime.Now;
            cabeceranueva.TipoLiquidacionViatico = cabecera.TipoLiquidacionViatico;
            cabeceranueva.FuenteFinanciamiento = cabecera.FuenteFinanciamiento;
            cabeceranueva.Motivo = cabecera.Motivo;
            cabeceranueva.NivelJerarquicoExterior = cabecera.NivelJerarquicoExterior;
            cabeceranueva.OrdenadaEn = cabecera.OrdenadaEn;
            cabeceranueva.OrdenadaNumero = cabecera.OrdenadaNumero;
            cabeceranueva.OrdenadaPor = cabecera.OrdenadaPor;
            cabeceranueva.Region = cabecera.Region;
            cabeceranueva.TipoPago = cabecera.TipoPago;
            cabeceranueva.TipoViatico = cabecera.TipoViatico;
            cabeceranueva.Unidad = cabecera.Unidad;
            Context.ViaticosCabecera.Add(cabeceranueva);
            Context.SaveChanges();
            foreach(var renglon in renglones)
            {
                var renglonnuevo = new ViaticosRenglones();
                renglonnuevo.Importe = renglon.Importe;
                renglonnuevo.Persona = renglon.Persona;
                Context.ViaticosRenglones.Add(renglonnuevo);
            }
            Context.SaveChanges();
            foreach(var documento in documentos)
            {
                var documentonuevo = new ViaticosDocumentos();
                documentonuevo.Binario = documento.Binario;
                documentonuevo.Descripcion = documento.Descripcion;
                documentonuevo.NombreArchivo = documento.NombreArchivo;
                documentonuevo.Tipo = documento.Tipo;
                documentonuevo.TokenDocumento = documento.TokenDocumento;
                documentonuevo.ViaticoCabecera = cabeceranueva;
                Context.ViaticosDocumentos.Add(documentonuevo);
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Planilla Copiada Con Exito!!!!");
            return RedirectToAction("Index", "LiquidacionesVariasDGS");
        }
    }
}