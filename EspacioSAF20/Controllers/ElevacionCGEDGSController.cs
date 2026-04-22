using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System;
using EspacioSAF20.Services;
using DAL.Security;
using OfficeOpenXml.FormulaParsing.Utilities;
using Microsoft.AspNetCore.Identity;

namespace EspacioSAF20.Controllers
{
    public class ElevacionCGEDGSController : BaseController
    {
        ApiIntranetEA api = new ApiIntranetEA();
        public ElevacionCGEDGSController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context,signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var persona = _common.TraePersona();
            var rendiciones = Context.RendicionViaticos.Where(x => x.ElevacionCGE == null && x.ElevacionSAF!=null && x.TipoLiquidacion.DGS==true).ToList();
            ViewBag.PermiteAgregar = true;
            if (rendiciones.Count == 0)
            {
                ViewBag.PermiteAgregar = false;
            }
            return View();
        }
        [ValidarPermisos]
        public IActionResult IndexDocumentos(int Id)
        {
            var cabecera = Context.ElevacionCGEViaticos.Find(Id);
            @ViewBag.PermiteEditar = false;
            if (cabecera.Token == null)
            {
                @ViewBag.PermiteEditar = true;
            }
            @ViewBag.CabeceraId = Id;
            return PartialView("IndexDocumentos");
        }
        [ValidarPermisos]
        public IActionResult ElevacionCGEViaticosDataTable()
        {
            var persona = _common.TraePersona();
            var rendiciones = Context.ElevacionCGEViaticos.Where(x=>x.Anulado==null &&x.Tipo.DGS==true).OrderByDescending(x => x.Fecha).Select(x=> new ElevacionCGEViaticosDTO { Fecha = x.Fecha, Descripcion=x.Descripcion, Id = x.Id,Token=x.Token,CantidadRecibos=x.Rendiciones.SelectMany(z=>z.PlanillasViaticos).Count() ,Estado=x.Estado(),EstadoId=x.EstadoId(),ElevacionCGE=x.ElevacionCGE,ProcesadoCGE=x.ProcesadaCGE}).ToList();
            for (int x = 0; x < rendiciones.Count(); x++)
            {
                if (rendiciones[x].EstadoId == 2 && rendiciones[x].Token != null)
                {
                    var firmas = api.TraeCadenaFirmas(_common.TraeUsuarioUAT(), rendiciones[x].Token, 0).Where(z => z.Firmado == null);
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
            var documentos = Context.ElevacionViaticosDocumentos.Where(x => x.ElevacionCGECabecera.Id == id).OrderBy(x => x.Tipo.Nombre).ThenBy(x => x.Descripcion).Select(x => new ViaticosDocumentosDTO { Tipo = x.Tipo.Nombre, Descripcion = x.Descripcion, Id = x.Id,Planilla=x.Planilla });
            return DataTable(documentos);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            var persona = _common.TraePersona();
            var rendiciones = Context.RendicionViaticos.Where(x => x.Elevacion == null && x.TipoLiquidacion.DGS==true).OrderByDescending(x => x.Fecha).Select(x => new RendicionViaticosDTO { Id = x.Id, Descripcion=x.Descripcion, CantidadRecibos = x.PlanillasViaticos.Count, Fecha = x.Fecha }).ToList();
            ElevacionCGEViaticosDTO elevacion = new ElevacionCGEViaticosDTO();
            elevacion.Renglones = rendiciones;
            elevacion.Descripcion = "Elevacion EMP 2027 - Anexo 27 -DGS";
            return PartialView(elevacion);
        }
        [HttpPost]
        [ValidarPermisos]
        public ActionResult _Create(ElevacionCGEViaticosDTO elevaciondto)
        {
            var primerrendicion = Context.RendicionViaticos.Find(elevaciondto.Renglones.First().Id);
            var persona = _common.TraePersona();
            ElevacionCGEViaticos elevacion = new ElevacionCGEViaticos();
            elevacion.Fecha = DateTime.Now;
            elevacion.Circuito = primerrendicion.Circuito;
            elevacion.Descripcion = elevaciondto.Descripcion;
            elevacion.Tipo = primerrendicion.TipoLiquidacion;
            Context.ElevacionCGEViaticos.Add(elevacion);
            Context.SaveChanges();
            foreach (var renglon in elevaciondto.Renglones)
            {
                if (renglon.Seleccionar==true)
                {
                    var rendicion = Context.RendicionViaticos.Find(renglon.Id);
                    rendicion.Elevacion = elevacion;
                    Context.RendicionViaticos.Update(rendicion);
                    foreach (var planilla in rendicion.PlanillasViaticos)
                    {
                        foreach (var documentos in planilla.DocumentosAnexos)
                        {
                            ElevacionViaticosDocumentos documento = new ElevacionViaticosDocumentos();
                            documento.Binario = documentos.Binario;
                            documento.Descripcion = documentos.Descripcion;
                            documento.ElevacionCGECabecera = elevacion;
                            documento.NombreArchivo = documentos.NombreArchivo;
                            documento.Planilla = planilla.Destino;
                            documento.Tipo = documentos.Tipo;
                            documento.TokenDocumento = documentos.TokenDocumento;
                            Context.ElevacionViaticosDocumentos.Add(documento);
                        }
                    }
                }
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Elevacion a CGE Generada Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public ActionResult _CreateDocumento(int Id)
        {
            ElevacionViaticosDocumentos documento = new ElevacionViaticosDocumentos();
            var cabecera = Context.ElevacionCGEViaticos.Find(Id);
            documento.ElevacionCGECabecera = cabecera;
            ViewBag.Tipos = Context.TipoDocumentoViatico.Where(x=> x.DGSElevacion==true).OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(documento);
        }
        [ValidarPermisos]
        public ActionResult _EditDocumento(int Id)
        {
            var documento = Context.ElevacionViaticosDocumentos.Find(Id);
            ViewBag.Tipos = Context.TipoDocumentoViatico.Where(x => x.DGSElevacion == true).OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(documento);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _CreateDocumento(ElevacionViaticosDocumentos documento, IFormFile Binario)
        {
            documento.Id = 0;
            documento.ElevacionCGECabecera = Context.ElevacionCGEViaticos.Find(documento.ElevacionCGECabecera.Id);
            if (Binario == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Especificar Un Archivo a Subir!!!");
                return RedirectToAction("Index", "ElevacionCGEDGS");
            }
            if (!Binario.FileName.ToUpper().Contains("PDF"))
            {
                AddPageAlerts(PageAlertType.Error, "Debe Especificar Un Archivo PDF Como Archivo Respaldatorio!!!");
                return RedirectToAction("Index", "ElevacionCGEDGS");
            }
            var memoryStream = new System.IO.MemoryStream();
            Binario.CopyTo(memoryStream);
            documento.Binario = memoryStream.ToArray();
            documento.NombreArchivo = Binario.FileName;
            documento.Tipo = Context.TipoDocumentoViatico.Find(documento.Tipo.Id);
            documento.Planilla = "Elevacion CGE";
            DocumentosSubidaDTO docu = api.GeneraDocumentoEA(_common.TraeUsuarioUAT(), documento.Binario, documento.Descripcion, 38, 0);
            documento.TokenDocumento = docu.Token;
            Context.ElevacionViaticosDocumentos.Add(documento);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se cargo correctamente el Documento");
            return RedirectToAction("Index", "ElevacionCGEDGS");
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _EditDocumento(ElevacionViaticosDocumentos documento, IFormFile Binario)
        {
            var d = Context.ElevacionViaticosDocumentos.Find(documento.Id);
            if (Binario != null)
            {
                if (!Binario.FileName.ToUpper().Contains("PDF"))
                {
                    AddPageAlerts(PageAlertType.Error, "Debe Especificar Un Archivo PDF Como Archivo Respaldatorio!!!");
                    return RedirectToAction("Index", "ElevacionCGEDGS");
                }
                var memoryStream = new System.IO.MemoryStream();
                Binario.CopyTo(memoryStream);
                d.Binario = memoryStream.ToArray();
                d.NombreArchivo = Binario.FileName;
                DocumentosSubidaDTO docu = api.GeneraDocumentoEA(_common.TraeUsuarioUAT(), d.Binario, documento.Descripcion, 38, 0);
                d.TokenDocumento = docu.Token;
            }
            d.Tipo = Context.TipoDocumentoViatico.Find(documento.Tipo.Id);
            d.Descripcion = documento.Descripcion;
            Context.ElevacionViaticosDocumentos.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se actualizo correctamente el Documento");
            return RedirectToAction("Index", "ElevacionCGEDGS");
        }
        [ValidarPermisos]
        public ActionResult _Anula(int Id)
        {
            var elevacion = Context.ElevacionCGEViaticos.Find(Id);
            var rendiciones = Context.RendicionViaticos.Where(x => x.Elevacion.Id == Id);
            foreach (var rendicion in rendiciones)
            {
                rendicion.Elevacion = null;
                Context.RendicionViaticos.Update(rendicion);
            }
            elevacion.Anulado = DateTime.Now;
            Context.ElevacionCGEViaticos.Update(elevacion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Elevacion Anulada Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public ActionResult _ElevarCGE(int Id)
        {
            var elevacion = Context.ElevacionCGEViaticos.Find(Id);
            elevacion.ElevacionCGE = DateTime.Now;
            Context.ElevacionCGEViaticos.Update(elevacion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Elevacion a CGE Efectuada Correctamente!!!");
            return RedirectToAction("index");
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
            var elevacion = Context.ElevacionCGEViaticos.Find(documento.Id);
            string parametros = "&id=" + documento.Id.ToString();
            var firmante = Context.Personas.FirstOrDefault(x => x.DNI == documento.FirmanteDNI);
            var solicitante = _common.TraePersona();
            elevacion.Binario = common.Reporting("ElevacionCGEDGS", parametros, "PDF",Context);
            DocumentosSubidaDTO docu = api.GeneraDocumentoEA(_common.TraeUsuarioUAT(), elevacion.Binario,elevacion.Descripcion,38,documento.FirmanteDNI,Context.ElevacionViaticosDocumentos.Where(x=>x.ElevacionCGECabecera.Id==documento.Id).Select(x=>x.TokenDocumento).ToList());
            elevacion.Token = docu.Token;
            elevacion.QR = docu.QR;
            Context.ElevacionCGEViaticos.Update(elevacion);
            Context.SaveChanges();
            elevacion.Binario = common.Reporting("ElevacionCGEDGS", parametros, "PDF",Context);
            Context.ElevacionCGEViaticos.Update(elevacion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Documento Generado Correctamente!!!");
            string html = "";
            html = "<br/>Estimado : " + firmante.Categoria.Abreviatura+" "+firmante.Apellido+", "+firmante.Nombres + "<br/><br/>";
            html += "Nos Agrada Comunicarle que ha recibido en su bandeja de Firmas Un Documento segun detalle:<br/><br/>";
            html += "<b>Descripcion:</b> " + docu.Descripcion + "<br/>";
            html += "<b>Solicitante:</b> " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
           // common.EnviarMail(firmante.Email, "Solicitud de Firma - Causante: " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres, html, "");
            return RedirectToAction("Index", "ElevacionCGEDGS");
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
            return new FileContentResult(common.Reporting("ElevacionCGEDGS", parametros, "PDF",Context), "application/pdf");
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
            var solicitante = Context.Personas.FirstOrDefault(x => x.DNI == Convert.ToInt32(User.Identity.Name));
            string html = "";
            html = "<br/>Estimado : " + firmante.Categoria.Abreviatura + " " + firmante.Apellido + ", " + firmante.Nombres + "<br/><br/>";
            html += "Nos Agrada Comunicarle que ha recibido en su bandeja de Firmas Un Documento segun detalle:<br/><br/>";
            html += "<b>Descripcion:</b> " + docu.Descripcion + "<br/>";
            html += "<b>Solicitante:</b> " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            //common.EnviarMail(firmante.Email, "Solicitud de Firma - Causante: " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres, html, "");
            if (docu.Status==200)
            {
                AddPageAlerts(PageAlertType.Success, "Firma solicitada Correctamente!!!");
            }
            else
            {
                AddPageAlerts(PageAlertType.Error, docu.Mensaje);
            }
            return RedirectToAction("Index", "ElevacionCGEdgs");
        }
        public IActionResult _DescargaDocumento(int Id)
        {
            var documento = Context.ElevacionViaticosDocumentos.Find(Id);
            return File(documento.Binario, "application/pdf", documento.NombreArchivo);
        }
        [ValidarPermisos]
        public IActionResult _DeleteDocumento(int id)
        {
            Context.ElevacionViaticosDocumentos.Remove(Context.ElevacionViaticosDocumentos.Find(id));
            Context.SaveChanges();
            return Ok();
        }
    }
}