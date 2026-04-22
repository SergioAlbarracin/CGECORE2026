using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System;
using EspacioSAF20.Services;
using DAL.Security;
using System.IO;
using System.Collections.Generic;
using OfficeOpenXml;
using Microsoft.AspNetCore.Identity;

namespace EspacioSAF20.Controllers
{
    public class AprobacionViaticosController : BaseController
    {
        ApiIntranetEA api = new ApiIntranetEA();
        public AprobacionViaticosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context,signInManager)
        {
        }

        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult AprobacionViaticosDataTable(int estadoid)
        {
            var persona = _common.TraePersona();
            var rendiciones = Context.RendicionViaticos.Where(x=> (x.EstadoId() == estadoid || estadoid==0) && x.Rechazo==null && x.Circuito.UnidadContralor.SAF.Id==persona.Unidad.SAF.Id).OrderByDescending(x => x.Fecha).Select(x=> new AprobacionViaticosDTO { Fecha = x.Fecha, Descripcion=x.Descripcion, Id = x.Id,Token=x.Token,CantidadRecibos=x.PlanillasViaticos.SelectMany(z=>z.Renglones).Count() ,Estado=x.Estado(),EstadoId=x.EstadoId(),ElevacionCGE=x.ElevacionCGE,ProcesadoCGE=x.ProcesadoCGE,Aprobacion=x.Aprobacion,TokenAprobado=x.TokenAprobado}).ToList();
            for (int x = 0; x < rendiciones.Count(); x++)
            {
                if (rendiciones[x].EstadoId == 5 && rendiciones[x].TokenAprobado != null)
                {
                    var firmas = api.TraeCadenaFirmas(_common.TraeUsuarioUAT(), rendiciones[x].TokenAprobado, 0).Where(z => z.Firmado == null);
                    if (firmas.Count() > 0)
                    {
                        rendiciones[x].Estado = "Esperando Firma: " + firmas.FirstOrDefault().Apellido + ", " + firmas.FirstOrDefault().Nombres;
                        rendiciones[x].EstadoId = 10;
                    }
                }
            }
            return DataTable(rendiciones.AsQueryable());
        }
        [ValidarPermisos]
        public IActionResult ViaticosDocumentosDataTable(int id)
        {
            var planillas = Context.RendicionViaticos.Find(id).PlanillasViaticos;
            List<ViaticosDocumentosDTO> documentos = new List<ViaticosDocumentosDTO>();
            foreach (var planilla in planillas)
            {
                documentos.AddRange(Context.ViaticosDocumentos.Where(x => x.ViaticoCabecera.Id == planilla.Id).OrderBy(x => x.Tipo.Nombre).ThenBy(x => x.Descripcion).Select(x => new ViaticosDocumentosDTO { Tipo = x.Tipo.Nombre, Descripcion = x.Descripcion, Id = x.Id, Planilla = planilla.Motivo,PermiteEditar=x.ViaticoCabecera.Rendicion.Aprobacion==null?true:false }).ToList());
            }
            return DataTable(documentos.AsQueryable());
        }

        [ValidarPermisos]
        public ActionResult _Anula(int Id)
        {
            var persona = _common.TraePersona();
            var rendicion = Context.RendicionViaticos.Find(Id);
            rendicion.Anulacion = DateTime.Now;
            rendicion.UsuarioAnulador = persona;
            Context.RendicionViaticos.Update(rendicion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Rendicion Anulada Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public ActionResult _Evaluar(int Id)
        {
            var rendicion = Context.RendicionViaticos.Find(Id);
            rendicion.Evaluacion = DateTime.Now;
            Context.RendicionViaticos.Update(rendicion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Rendicion En Evaluacion!!! - Para Su Evaluacion Recuerde Seleccionar el Filtro En Aprobacion!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult IndexRenglones(int Id)
        {
            var rendicion = Context.RendicionViaticos.Find(Id);
            @ViewBag.PermiteEditar = false;
            if (rendicion.Aprobacion == null)
            {
                @ViewBag.PermiteEditar = true;
            }
            else
            {
                @ViewBag.PermiteEditar = false;
            }
            @ViewBag.CabeceraId = Id;
            return PartialView("IndexRenglones");
        }
        [ValidarPermisos]
        public IActionResult IndexDocumentos(int Id)
        {
            @ViewBag.CabeceraId = Id;
            var cabecera = Context.RendicionViaticos.Find(Id);
            if (cabecera.Aprobacion==null)
            {
                @ViewBag.PermiteEditar = true;
            }
            else
            {
                @ViewBag.PermiteEditar = false;
            }
            return PartialView("IndexDocumentos");
        }
        [ValidarPermisos]
        public IActionResult ApruebaRenglonesDataTable(int id)
        {
            var renglones = Context.ViaticosRenglones.Where(x => x.ViaticoCabecera.Rendicion.Id == id).OrderBy(x => x.ViaticoCabecera.Destino).ThenBy(x=>x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new AprobacionRenglonesDTO { Apellido = x.Persona.Apellido, DNI = x.Persona.DNI, Id = x.Id, IdaDesde = x.IdaDesde, VueltaHasta = x.VueltaHasta, Importe = x.Importe ,Nombres = x.Persona.Nombres, Grado = x.Persona.Categoria.Abreviatura,Descripcion=x.ViaticoCabecera.Destino+" - "+x.ViaticoCabecera.Motivo });
            return DataTable(renglones);
        }

        [ValidarPermisos]
        public ActionResult _ImportaDesdeExcel(int Id)
        {
            ImportaExcelDTO importa = new ImportaExcelDTO();
            importa.Id = Id;
            return PartialView(importa);
        }
        [ValidarPermisos]
        public ActionResult _DescargaPlanilla(int Id)
        {
            var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("wwwroot/Plantillas/PlantillaApruebaViaticos.xlsx"));
            using (var package = new ExcelPackage(memoryStream))
            {
                int fila = 3;
                var workSheet = package.Workbook.Worksheets[1];
                var planillas = Context.ViaticosRenglones.Where(x => x.ViaticoCabecera.Rendicion.Id == Id).OrderBy(x => x.ViaticoCabecera.Destino).ThenBy(x => x.ViaticoCabecera.Motivo).ThenBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres);
                foreach (var renglon in planillas)
                {
                    workSheet.Cells[fila, 1].Value=renglon.Id;
                    workSheet.Cells[fila, 2].Value = renglon.ViaticoCabecera.Destino+" - "+renglon.ViaticoCabecera.Motivo;
                    workSheet.Cells[fila, 3].Value = renglon.Persona.DNI;
                    workSheet.Cells[fila, 4].Value = renglon.Persona.Apellido;
                    workSheet.Cells[fila, 5].Value = renglon.Persona.Nombres;
                    workSheet.Cells[fila, 6].Value = renglon.IdaDesde;
                    workSheet.Cells[fila, 7].Value = renglon.IdaHasta;
                    workSheet.Cells[fila, 8].Value = renglon.IdaPorcentaje;
                    workSheet.Cells[fila, 9].Value = renglon.VueltaDesde;
                    workSheet.Cells[fila, 10].Value = renglon.VueltaHasta;
                    workSheet.Cells[fila, 11].Value = renglon.VueltaPorcentaje;
                    workSheet.Cells[fila, 12].Value = renglon.PermanenciaDesde;
                    workSheet.Cells[fila, 13].Value = renglon.PermanenciaHasta;
                    workSheet.Cells[fila, 14].Value = renglon.PermanenciaPorcentaje;
                    workSheet.Cells[fila, 15].Value = renglon.Comunicacion;
                    workSheet.Cells[fila, 16].Value = renglon.Seguros;
                    workSheet.Cells[fila, 17].Value = renglon.Pasajes;
                    fila = fila + 1;
                }
                return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlanillaAprobacion.xlsx");
            }
        }
        [ValidarPermisos]
        public ActionResult _EditRenglon(int Id)
        {
            var renglon = Context.ViaticosRenglones.Find(Id);
            return PartialView(renglon);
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
                var personas = Context.Personas.Where(x => x.Apellido.Contains(apellido) && x.Nombres.Contains(nombres)).Select(x => new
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
                var personas = Context.Personas.Where(x => x.DNI == DNI).Select(x => new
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
            d = common.CalculaRenglon(Context,d);
            Context.ViaticosRenglones.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se actualizo correctamente el Renglon");
            return Ok();
        }

        [ValidarPermisos]
        public ActionResult _GenerarDocumento(int Id)
        {
            ViewBag.FirmantesFrecuentes = Context.FirmantesFrecuentes.Where(x => x.Baja==null && x.Usuario.DNI== Convert.ToInt64(User.Identity.Name)).OrderBy(x => x.Firmante.Apellido).ThenBy(x=>x.Firmante.Nombres).Select(g => new SelectListItem() { Text = g.Firmante.Apellido+", "+g.Firmante.Nombres+" - "+g.Cargo, Value = g.Firmante.DNI.ToString() });
            return PartialView();
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _GenerarDocumento(GeneraDocumentoDTO documento)
        {
            var aprobacion = Context.RendicionViaticos.Find(documento.Id);
            string parametros = "&id=" + documento.Id.ToString();
            aprobacion.BinarioAprobado = common.Reporting("RendicionViaticos", parametros, "PDF",Context);
            var firmante = Context.Personas.FirstOrDefault(x => x.DNI == documento.FirmanteDNI);
            var solicitante = _common.TraePersona();
            var planillas = Context.RendicionViaticos.Find(documento.Id).PlanillasViaticos;
            List<String> documentos = new List<String>();
            foreach (var planilla in planillas)
            {
                documentos.AddRange(Context.ViaticosDocumentos.Where(x => x.ViaticoCabecera.Id == planilla.Id).Select(x => x.TokenDocumento).ToList());
            }
            DocumentosSubidaDTO docu = api.GeneraDocumentoEA(_common.TraeUsuarioUAT(), aprobacion.BinarioAprobado,aprobacion.Descripcion,3,documento.FirmanteDNI,documentos);
            aprobacion.TokenAprobado = docu.Token;
            aprobacion.QRAprobado = docu.QR;
            Context.RendicionViaticos.Update(aprobacion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Documento Generado Correctamente!!!");
            string html = "";
            html = "<br/>Estimado : " + firmante.Categoria.Abreviatura+" "+firmante.Apellido+", "+firmante.Nombres + "<br/><br/>";
            html += "Nos Agrada Comunicarle que ha recibido en su bandeja de Firmas Un Documento segun detalle:<br/><br/>";
            html += "<b>tipo:</b> Rendicion de Viaticos Aprobada"+ "<br/>";
            html += "<b>Descripcion:</b> " + docu.Descripcion + "<br/>";
            html += "<b>Solicitante:</b> " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            //common.EnviarMail(firmante.Email, "Solicitud de Firma - Causante: " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres, html, "");
            return RedirectToAction("Index", "AprobacionViaticos");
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
            return new FileContentResult(common.Reporting("AprobacionViaticos", parametros, "PDF",Context), "application/pdf");
        }
        [ValidarPermisos]
        public ActionResult _CadenaFirmas(int Id)
        {
            var cabecera = Context.ElevacionCGEViaticos.FirstOrDefault(x => x.Id == Id);
            FirmasDocumentoDTO cadena = new FirmasDocumentoDTO() ;
            cadena.Id = Id;
            cadena.Renglones = api.TraeCadenaFirmas(_common.TraeUsuarioUAT(), cabecera.Token,0).OrderByDescending(x => x.Solicitado).ToList();
            if (cadena.Renglones[0].Firmado==null)
            {
                @ViewBag.PermiteSolicitar = false;
            }
            else
            {
                @ViewBag.PermiteSolicitar = true;
            }
            return PartialView(cadena);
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
            var documento = Context.ElevacionCGEViaticos.Find(docu.Id);
            var firmante = Context.Personas.FirstOrDefault(x => x.DNI == docu.FirmanteDNI);
            docu = api.SolicitaFirmaEA(_common.TraeUsuarioUAT(), documento.Token, docu.FirmanteDNI);
            var solicitante = _common.TraePersona();
            string html = "";
            html = "<br/>Estimado : " + firmante.Categoria.Abreviatura + " " + firmante.Apellido + ", " + firmante.Nombres + "<br/><br/>";
            html += "Nos Agrada Comunicarle que ha recibido en su bandeja de Firmas Un Documento segun detalle:<br/><br/>";
            html += "<b>Descripcion:</b> " + docu.Descripcion + "<br/>";
            html += "<b>Solicitante:</b> " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(firmante.Email, "Solicitud de Firma - Causante: " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres, html, "");
            if (docu.Status==200)
            {
                AddPageAlerts(PageAlertType.Success, "Firma solicitada Correctamente!!!");
            }
            else
            {
                AddPageAlerts(PageAlertType.Error, docu.Mensaje);
            }
            return RedirectToAction("Index", "ElevacionCGEViaticos");
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _ImportaDesdeExcel(ImportaExcelDTO importa, IFormFile excel)
        {
            var cabecera = Context.ViaticosCabecera.Find(importa.Id);
            var memoryStream = new MemoryStream();
            excel.CopyTo(memoryStream);
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                for (int renglon = 3; renglon <= iRowCnt; renglon++)
                {
                    var viaticorenglon = Context.ViaticosRenglones.Find(Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                    var persona = Context.Personas.FirstOrDefault(x => x.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                    if (viaticorenglon == null)
                    {
                        AddPageAlerts(PageAlertType.Error, "Planilla Incorrecta" + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index", "AprobacionViaticos");
                    }
                    try
                    {
                        if (workSheet.Cells[renglon, 15].Value != null)
                        {
                            viaticorenglon.Comunicacion = (double)workSheet.Cells[renglon, 15].Value;
                        }
                        if (workSheet.Cells[renglon, 6].Value != null)
                        {
                            viaticorenglon.IdaDesde = DateTime.FromOADate(Convert.ToDouble(workSheet.Cells[renglon, 6].Value));
                            viaticorenglon.IdaHasta = DateTime.FromOADate(Convert.ToDouble(workSheet.Cells[renglon, 7].Value));
                            viaticorenglon.IdaPorcentaje = (double)workSheet.Cells[renglon, 8].Value;
                        }
                        if (workSheet.Cells[renglon, 17].Value != null)
                        {
                            viaticorenglon.Pasajes = (double)workSheet.Cells[renglon, 17].Value;
                        }
                        if (workSheet.Cells[renglon, 12].Value != null)
                        {
                            viaticorenglon.PermanenciaDesde = DateTime.FromOADate(Convert.ToDouble(workSheet.Cells[renglon, 12].Value));
                            viaticorenglon.PermanenciaHasta = DateTime.FromOADate(Convert.ToDouble(workSheet.Cells[renglon, 13].Value));
                            viaticorenglon.PermanenciaPorcentaje = (double)workSheet.Cells[renglon, 14].Value;
                        }
                        if (workSheet.Cells[renglon, 16].Value != null)
                        {
                            viaticorenglon.Seguros = (double)workSheet.Cells[renglon, 16].Value;
                        }
                        if (workSheet.Cells[renglon, 9].Value != null)
                        {
                            viaticorenglon.VueltaDesde = DateTime.FromOADate(Convert.ToDouble(workSheet.Cells[renglon, 9].Value));
                            viaticorenglon.VueltaHasta = DateTime.FromOADate(Convert.ToDouble(workSheet.Cells[renglon, 10].Value));
                            viaticorenglon.VueltaPorcentaje = (double)workSheet.Cells[renglon, 11].Value;
                        }
                        viaticorenglon.Persona = persona;
                        viaticorenglon = common.CalculaRenglon(Context, viaticorenglon);
                        Context.ViaticosRenglones.Update(viaticorenglon);
                    }
                    catch
                    {
                        AddPageAlerts(PageAlertType.Error, "Fila Incorrecta DNI: " + workSheet.Cells[renglon, 3].Value.ToString() + " - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index", "AprobacionViaticos");
                    }
                }
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Success, (iRowCnt - 2).ToString() + " Renglones Importados Con Exito!!!!");
                return RedirectToAction("Index", "AprobacionViaticos");
            }
        }
        [ValidarPermisos]
        public ActionResult _Aprobar(int Id)
        {
            var persona = _common.TraePersona();
            var rendicion = Context.RendicionViaticos.Find(Id);
            rendicion.Aprobacion = DateTime.Now;
            Context.RendicionViaticos.Update(rendicion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Rendicion Aprobada!!! - Para Su Elevacion a SAF Recuerde Seleccionar el Filtro Aprobadas!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public ActionResult _ElevarSAF(int Id)
        {
            var persona = _common.TraePersona();
            var rendicion = Context.RendicionViaticos.Find(Id);
            rendicion.ElevacionSAF = DateTime.Now;
            Context.RendicionViaticos.Update(rendicion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Rendicion Elevada a SAF!!!");
            return RedirectToAction("index");
        }
        public IActionResult _DescargaDocumento(int Id)
        {
            var documento = Context.ViaticosDocumentos.Find(Id);
            return File(documento.Binario, "application/pdf", documento.NombreArchivo);
        }
        [ValidarPermisos]
        public ActionResult _CreateDocumento(int Id)
        {
            ViaticosDocumentos documento = new ViaticosDocumentos();
            var viatico = Context.ViaticosCabecera.FirstOrDefault(x => x.Rendicion.Id == Id);
            documento.ViaticoCabecera = viatico;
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
        public ActionResult _CreateDocumento(ViaticosDocumentos documento, IFormFile Binario)
        {
            documento.Id = 0;
            documento.ViaticoCabecera = Context.ViaticosCabecera.Find(documento.ViaticoCabecera.Id);
            if (Binario == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Especificar Un Archivo a Subir!!!");
                return RedirectToAction("Index", "AprobacionViaticos");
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
            return RedirectToAction("Index", "AprobacionViaticos");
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
            return RedirectToAction("Index", "AprobacionViaticos");
        }
        [ValidarPermisos]
        public IActionResult _DeleteDocumento(int id)
        {
            Context.ViaticosDocumentos.Remove(Context.ViaticosDocumentos.Find(id));
            Context.SaveChanges();
            return Ok();
        }
        [ValidarPermisos]
        public ActionResult _RechazaRendicion(int Id)
        {
            var rendicion = Context.RendicionViaticos.Find(Id);
            return PartialView(rendicion);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _RechazaRendicion(RendicionViaticos rendicion)
        {
            var rendicionactualiza = Context.RendicionViaticos.Find(rendicion.Id);
            rendicionactualiza.Rechazo = DateTime.Now;
            rendicionactualiza.RechazadoPor = _common.TraePersona();
            rendicionactualiza.ObservacionesRechazo = rendicion.ObservacionesRechazo;
            Context.RendicionViaticos.Update(rendicionactualiza);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se Rechazo correctamente el Documento");
            return RedirectToAction("Index", "AprobacionViaticos");
        }
    }
}