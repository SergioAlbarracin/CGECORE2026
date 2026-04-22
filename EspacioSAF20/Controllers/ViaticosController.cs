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
    public class ViaticosController : BaseController
    {
        ApiIntranetEA api = new ApiIntranetEA();
        public ViaticosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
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
            var viaticos = Context.ViaticosCabecera.Where(x => (x.Unidad.Id == persona.Unidad.Id || persona.EsAdministrador==true) && x.Anulada == null).OrderByDescending(x => x.Fecha).Select(x => new ViaticosCabeceraDTO { Fecha = x.Fecha, Destino = x.Destino, Motivo = x.Motivo, Id = x.Id, OrdenadaPor = x.OrdenadaPor, CantidadRecibos = x.Renglones.Count,RendicionId=x.NumeroRendicion });
            return DataTable(viaticos);
        }
        [ValidarPermisos]
        public IActionResult ViaticosRenglonesDataTable(int id)
        {
            var renglones = Context.ViaticosRenglones.Where(x => x.ViaticoCabecera.Id == id).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new ViaticosRenglonesDTO { Apellido = x.Persona.Apellido, DNI = x.Persona.DNI, Id = x.Id, IdaDesde = x.IdaDesde, VueltaHasta = x.VueltaHasta, Importe = x.Importe, Nombres = x.Persona.Nombres, Grado = x.Persona.Categoria.Abreviatura });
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
            var persona = _common.TraePersona();
            var circuito = Context.CircuitosControlViaticos.FirstOrDefault(x => x.SafOrigen.Id == persona.Unidad.SAF.Id);
            ViewBag.Destinos = Context.Destinos.Where(x => x.Tipo.Id == viatico.TipoViatico.Id).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Tipos = Context.TiposViaticos.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.TiposPagos = Context.TiposPagos.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Circuitos = Context.CircuitosControlViaticos.Where(x => x.SafOrigen.Id == persona.Unidad.SAF.Id).OrderBy(x => x.Descripcion).Select(g => new SelectListItem() { Text = g.Descripcion, Value = g.Id.ToString() });
            ViewBag.FuentesFinanciamiento = Context.FuentesFinanciamiento.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(viatico);
        }

        [ValidarPermisos]
        public IActionResult _ActualizaDestinos(int id)
        {
            var destinos = Context.Destinos.Where(x => x.Tipo.Id == id).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(destinos);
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
                    var tipoviatico = Context.TiposViaticos.Find(cabecera.TipoViatico.Id);
                    var fuentefin = Context.FuentesFinanciamiento.Find(cabecera.FuenteFinanciamiento.Id);
                    var tipopago = Context.TiposPagos.Find(cabecera.TipoPago.Id);
                    var destino = Context.Destinos.Find(cabecera.Region.Id);
                    if (cabecera.Circuito!=null)
                    {
                        var circuito = Context.CircuitosControlViaticos.Find(cabecera.Circuito.Id);
                        cabecera.Circuito = circuito;
                    }
                    else
                    {
                        cabecera.Circuito = Context.CircuitosControlViaticos.Find();
                    }
                    cabecera.TipoViatico = tipoviatico;
                    cabecera.FuenteFinanciamiento = fuentefin;
                    cabecera.TipoPago = tipopago;
                    cabecera.Region = destino;
                    cabecera.Fecha = DateTime.Now;
                    cabecera.Unidad = persona.Unidad;
                    Context.ViaticosCabecera.Add(cabecera);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se cargo correctamente el Viatico");
                    return RedirectToAction("Index", "Viaticos");
                }
                else
                {
                    return PartialView(cabecera);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al cargar el Viatico. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "Viaticos");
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
            ViewBag.Tipos = Context.TiposViaticos.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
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
                    var tipoviatico = Context.TiposViaticos.Find(viatico.TipoViatico.Id);
                    var fuentefin = Context.FuentesFinanciamiento.Find(viatico.FuenteFinanciamiento.Id);
                    var tipopago = Context.TiposPagos.Find(viatico.TipoPago.Id);
                    var destino = Context.Destinos.Find(viatico.Region.Id);
                    var circuito = Context.CircuitosControlViaticos.Find(viatico.Circuito.Id);
                    d.Alojamiento = viatico.Alojamiento;
                    d.Destino = viatico.Destino;
                    d.Motivo = viatico.Motivo;
                    d.OrdenadaEn = viatico.OrdenadaEn;
                    d.OrdenadaNumero = viatico.OrdenadaNumero;
                    d.OrdenadaPor = viatico.OrdenadaPor;
                    d.TipoViatico = tipoviatico;
                    d.FuenteFinanciamiento = fuentefin;
                    d.TipoPago = tipopago;
                    d.Region = destino;
                    d.Circuito = circuito;
                    Context.ViaticosCabecera.Update(d);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se modifico corretamente el Viatico");
                    return RedirectToAction("Index", "Viaticos");
                }
                else
                {
                    return PartialView(viatico);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al modificar el Viatico. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "Viaticos");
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
                renglon.CantidadDias = ultimorenglon.CantidadDias;
                renglon.Comunicacion = ultimorenglon.Comunicacion;
                renglon.IdaDesde = ultimorenglon.IdaDesde;
                renglon.IdaDias = ultimorenglon.IdaDias;
                renglon.IdaHasta = ultimorenglon.IdaHasta;
                renglon.IdaPorcentaje = ultimorenglon.IdaPorcentaje;
                renglon.Importe = ultimorenglon.Importe;
                renglon.Pasajes = ultimorenglon.Pasajes;
                renglon.PermanenciaDesde = ultimorenglon.PermanenciaDesde;
                renglon.PermanenciaDias = ultimorenglon.PermanenciaDias;
                renglon.PermanenciaHasta = ultimorenglon.PermanenciaHasta;
                renglon.PermanenciaPorcentaje = ultimorenglon.PermanenciaPorcentaje;
                renglon.Seguros = ultimorenglon.Seguros;
                renglon.ValorDia = ultimorenglon.ValorDia;
                renglon.VueltaDesde = ultimorenglon.VueltaDesde;
                renglon.VueltaHasta = ultimorenglon.VueltaHasta;
                renglon.VueltaDias = ultimorenglon.VueltaDias;
                renglon.VueltaPorcentaje = ultimorenglon.VueltaPorcentaje;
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
            ViewBag.Tipos = Context.TipoDocumentoViatico.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(documento);
        }
        [ValidarPermisos]
        public ActionResult _EditDocumento(int Id)
        {
            var documento = Context.ViaticosDocumentos.Find(Id);
            ViewBag.Tipos = Context.TipoDocumentoViatico.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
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
                try
                {
                    renglon = common.CalculaRenglon(Context, renglon);
                }
                catch (System.Exception)
                {
                    return BadRequest("Error en el Procccesamiento del Calculo - Falta Actualizar Escala!!!");
                }

                //var viaticos = Context.ViaticosRenglones.Where(x => x.ViaticoCabecera.Anulada == null && x.Persona.Id == persona.Id && ((renglon.IdaDesde >= x.IdaDesde && renglon.IdaDesde <= x.VueltaHasta) || (renglon.VueltaHasta >= x.IdaDesde && renglon.VueltaHasta <= x.VueltaHasta)));
                //int cantidad = viaticos.Count();
                //if (cantidad > 0)
                //{
                //    return BadRequest("Esta Persona Ya Posee un Viatico en Esta Fecha No Puede Generar Dos Viaticos en la misma Fecha!!! - Figura En Planilla de Viaticos Numero "+viaticos.First().ViaticoCabecera.Id.ToString()+" - "+viaticos.First().ViaticoCabecera.Destino+" - "+viaticos.First().ViaticoCabecera.Unidad.Nombre);
                //}
                Context.ViaticosRenglones.Add(renglon);
                Context.SaveChangesAsync();
                AddPageAlerts(PageAlertType.Success, "Se cargo correctamente el Renglon");
                return RedirectToAction("Index", "Viaticos");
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
            d.Comunicacion = renglon.Comunicacion;
            d.IdaDesde = renglon.IdaDesde;
            d.IdaHasta = renglon.IdaHasta;
            d.IdaPorcentaje = renglon.IdaPorcentaje;
            d.Pasajes = renglon.Pasajes;
            d.PermanenciaDesde = renglon.PermanenciaDesde;
            d.PermanenciaHasta = renglon.PermanenciaHasta;
            d.PermanenciaPorcentaje = renglon.PermanenciaPorcentaje;
            d.Seguros = renglon.Seguros;
            d.VueltaDesde = renglon.VueltaDesde;
            d.VueltaHasta = renglon.VueltaHasta;
            d.VueltaPorcentaje = renglon.VueltaPorcentaje;
            d = common.CalculaRenglon(Context, d);
            //int cantidad = Context.ViaticosRenglones.Count(x => x.ViaticoCabecera.Anulada==null && x.Persona.Id == d.Persona.Id && ((renglon.IdaDesde >= x.IdaDesde && renglon.IdaDesde <= x.VueltaHasta) || (renglon.VueltaHasta >= x.IdaDesde && renglon.VueltaHasta <= x.VueltaHasta)) && x.Id != d.Id);
            //if (cantidad > 0)
            //{
            //    return BadRequest("Esta Persona Ya Posee un Viatico en Esta Fecha No Puede Generar Dos Viaticos en la misma Fecha!!!");
            //}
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
                return RedirectToAction("Index", "Viaticos");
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
            return RedirectToAction("Index", "Viaticos");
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
            return RedirectToAction("Index", "Viaticos");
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
                for (int renglon = 3; renglon <= iRowCnt; renglon++)
                {
                    if (workSheet.Cells[renglon, 1].Value==null)
                    {
                        break;
                    }
                    var persona = Context.Personas.FirstOrDefault(x => x.FechaAltaProvisoria==null && (x.Baja>cabecera.Fecha || x.Baja==null) && x.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                    if (persona == null)
                    {
                        AddPageAlerts(PageAlertType.Error, "DNI Inexistente:" + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index", "Viaticos");
                    }
                    try
                    {
                        ViaticosRenglones viaticorenglon = new ViaticosRenglones();
                        viaticorenglon.ViaticoCabecera = cabecera;
                        if (workSheet.Cells[renglon, 11].Value != null)
                        {
                            viaticorenglon.Comunicacion = (double)workSheet.Cells[renglon, 11].Value;
                        }
                        DateTime valorfecha = new DateTime();
                        if (workSheet.Cells[renglon, 2].Value != null)
                        {
                            DateTime.TryParse(workSheet.Cells[renglon, 2].Value.ToString(),out valorfecha);
                            viaticorenglon.IdaDesde = valorfecha;
                            DateTime.TryParse(workSheet.Cells[renglon, 3].Value.ToString(), out valorfecha);
                            viaticorenglon.IdaHasta = valorfecha;
                            viaticorenglon.IdaPorcentaje = (double)workSheet.Cells[renglon, 4].Value;
                        }
                        if (workSheet.Cells[renglon, 13].Value != null)
                        {
                            viaticorenglon.Pasajes = (double)workSheet.Cells[renglon, 13].Value;
                        }
                        if (workSheet.Cells[renglon, 8].Value != null)
                        {
                            DateTime.TryParse(workSheet.Cells[renglon, 8].Value.ToString(), out valorfecha);
                            viaticorenglon.PermanenciaDesde = valorfecha;
                            DateTime.TryParse(workSheet.Cells[renglon, 9].Value.ToString(), out valorfecha);
                            viaticorenglon.PermanenciaHasta = valorfecha;
                            viaticorenglon.PermanenciaPorcentaje = (double)workSheet.Cells[renglon, 10].Value;
                        }
                        if (workSheet.Cells[renglon, 12].Value != null)
                        {
                            viaticorenglon.Seguros = (double)workSheet.Cells[renglon, 12].Value;
                        }
                        if (workSheet.Cells[renglon, 5].Value != null)
                        {
                            DateTime.TryParse(workSheet.Cells[renglon, 5].Value.ToString(), out valorfecha);
                            viaticorenglon.VueltaDesde = valorfecha;
                            DateTime.TryParse(workSheet.Cells[renglon, 6].Value.ToString(), out valorfecha);
                            viaticorenglon.VueltaHasta = valorfecha;
                            viaticorenglon.VueltaPorcentaje = (double)workSheet.Cells[renglon, 7].Value;
                        }
                        viaticorenglon.Persona = persona;
                        viaticorenglon = common.CalculaRenglon(Context, viaticorenglon);
                        int cantidad = Context.ViaticosRenglones.Count(x => x.ViaticoCabecera.Anulada == null && x.Persona.Id == persona.Id && ((viaticorenglon.IdaDesde >= x.IdaDesde && viaticorenglon.IdaDesde <= x.VueltaHasta) || (viaticorenglon.VueltaHasta >= x.IdaDesde && viaticorenglon.VueltaHasta <= x.VueltaHasta)));
                        if (cantidad > 0)
                        {
                            return BadRequest("Esta Persona:" + persona.Apellido + ", " + persona.Nombres + " Ya Posee un Viatico en Esta Fecha No Puede Generar Dos Viaticos en la misma Fecha!!!");
                        }
                        lista.Add(viaticorenglon);
                    }
                    catch
                    {
                        AddPageAlerts(PageAlertType.Error, "Fila Incorrecta DNI: " + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index", "Viaticos");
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
                AddPageAlerts(PageAlertType.Success, (iRowCnt - 2).ToString() + " Renglones Importados Con Exito!!!!");
                return RedirectToAction("Index", "Viaticos");
            }
        }
        [ValidarPermisos]
        public IActionResult _DescargaPlantilla()
        {
            return File("/Plantillas/PlantillaViaticos.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaViaticos.xlsx");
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
            return new FileContentResult(common.Reporting("PlanillaViaticos", parametros, "PDF", Context), "application/pdf");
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
            cabeceranueva.Destino = cabecera.Destino+" (Copia Nueva)";
            cabeceranueva.Fecha = DateTime.Now;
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
                renglonnuevo.CantidadDias = renglon.CantidadDias;
                renglonnuevo.Comunicacion = renglon.Comunicacion;
                renglonnuevo.IdaDesde = renglon.IdaDesde;
                renglonnuevo.IdaDias = renglon.IdaDias;
                renglonnuevo.IdaHasta = renglon.IdaHasta;
                renglonnuevo.IdaPorcentaje = renglon.IdaPorcentaje;
                renglonnuevo.Importe = renglon.Importe;
                renglonnuevo.Pasajes = renglon.Pasajes;
                renglonnuevo.PermanenciaDesde = renglon.PermanenciaDesde;
                renglonnuevo.PermanenciaDias = renglon.PermanenciaDias;
                renglonnuevo.PermanenciaHasta = renglon.PermanenciaHasta;
                renglonnuevo.PermanenciaPorcentaje = renglon.PermanenciaPorcentaje;
                renglonnuevo.Persona = renglon.Persona;
                renglonnuevo.Seguros = renglon.Seguros;
                renglonnuevo.ValorDia = renglon.ValorDia;
                renglonnuevo.ViaticoCabecera = cabeceranueva;
                renglonnuevo.VueltaDesde = renglon.VueltaDesde;
                renglonnuevo.VueltaDias = renglon.VueltaDias;
                renglonnuevo.VueltaHasta = renglon.VueltaHasta;
                renglonnuevo.VueltaPorcentaje = renglon.VueltaPorcentaje;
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
            return RedirectToAction("Index", "Viaticos");
        }
    }
}