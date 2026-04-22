using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System;
using EspacioSAF20.Services;
using DAL.Security;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Identity;

namespace EspacioSAF20.Controllers
{
    public class MisFirmasController : BaseController
    {
        ApiIntranetEA api = new ApiIntranetEA();
        public MisFirmasController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context,signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult IndexDocumentosDependientes(string Token)
        {
            var documento = Context.DocumentosFirmas.FirstOrDefault(x => x.Documento.Token == Token);
            ViewBag.PermiteEditar = false;
            if (documento.Firmada==null)
            {
                ViewBag.PermiteEditar = true;
            }
            @ViewBag.Token = Token;
            return PartialView("IndexDocumentosDependientes");
        }
        [ValidarPermisos]
        public IActionResult MisFirmasDataTable()
        {
            var documentos = api.MisFirmasEA(_common.TraeUsuarioUAT()).OrderByDescending(x => x.FechaHoraOrigen).Select(x=> new MisDocumentosDTO { Descripcion=x.Descripcion,FechaHoraFirmado=x.FechaHoraFirmado,FechaHoraOrigen=x.FechaHoraOrigen,Id=x.Id,QRFirmado=x.QRFirmado,Solicitante=x.Solicitante,TipoDocumento=x.TipoDocumento,TokenFirmado=x.TokenFirmado,DocumentoId=x.DocumentoId,TokenDocumento=x.TokenDocumento }).AsQueryable();
            return DataTable(documentos);
        }
        [ValidarPermisos]
        public IActionResult DocumentosDependientesDataTable(string Token)
        {
            var documentos = api.DocumentosDependientesEA(_common.TraeUsuarioUAT(),Token).OrderBy(x => x.FechaHoraOrigen).ThenBy(x => x.Descripcion).Select(x => new DocumentosDependientesDTO {  Descripcion = x.Descripcion, Id = x.Id, Token=x.TokenDocumento }).AsQueryable();
            return DataTable(documentos);
        }
        [ValidarPermisos]
        public IActionResult _VerDocumento(string Token)
        {
            @ViewBag.Token = Token;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _Documento(string Token)
        {
            DocumentoBinarioDTO documento = api.TraeDocumentoDesdeFirmaEA(_common.TraeUsuarioUAT(), Token, 0);
            return new FileContentResult(documento.Binario, "application/pdf");
        }
        [ValidarPermisos]
        public ActionResult _FirmarDocumento(string Token)
        {
            FirmarDTO firma = api.FirmaDocumentoEA(_common.TraeUsuarioUAT(), Token);
            if (firma.Status==200)
            {
                AddPageAlerts(PageAlertType.Success, "Documento Firmado Correctamente!!!");
            }
            else
            {
                AddPageAlerts(PageAlertType.Error, firma.Mensaje);
            }
            var firmante = _common.TraePersona();
            var solicitante = Context.Personas.FirstOrDefault(x => x.DNI == Convert.ToInt32(firma.SolicitanteDNI));
            string html = "";
            html = "<br/>Estimado : " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres + "<br/><br/>";
            html += "Nos Agrada Comunicarle que su documento fue firmado Correctamente segun detalle:<br/><br/>";
            html += "<b>Descripcion:</b> " + firma.Descripcion + "<br/>";
            html += "<b>Firmante:</b> " + firmante.Categoria.Abreviatura + " " + firmante.Apellido + ", " + firmante.Nombres + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            //common.EnviarMail(firmante.Email, "Documento Firmado Correctamente  - Firmante: " + firmante.Categoria.Abreviatura + " " + firmante.Apellido + ", " + firmante.Nombres, html, "");
            return RedirectToAction("Index", "MisFirmas");
        }
        [ValidarPermisos]
        public ActionResult _CadenaFirmas(string Token)
        {
            FirmasDocumentoDTO cadena = new FirmasDocumentoDTO();
            cadena.Renglones = api.TraeCadenaFirmas(_common.TraeUsuarioUAT(), Token,0).OrderByDescending(x => x.Solicitado).ToList();
            if (cadena.Renglones[0].Firmado == null)
            {
                @ViewBag.PermiteSolicitar = false;
            }
            else
            {
                @ViewBag.PermiteSolicitar = true;
            }
            cadena.Token = Token;
            return PartialView(cadena);
        }
        [ValidarPermisos]
        public ActionResult _SolicitaFirma(string Token)
        {
            SolicitarFirmaDTO docu = new SolicitarFirmaDTO();
            docu.Token = Token;
            ViewBag.FirmantesFrecuentes = Context.FirmantesFrecuentes.Where(x => x.Baja == null && x.Usuario.DNI == Convert.ToInt64(User.Identity.Name)).OrderBy(x => x.Firmante.Apellido).ThenBy(x => x.Firmante.Nombres).Select(g => new SelectListItem() { Text = g.Firmante.Apellido + ", " + g.Firmante.Nombres + " - " + g.Cargo, Value = g.Firmante.DNI.ToString() });
            return PartialView(docu);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _SolicitaFirma(SolicitarFirmaDTO docu)
        {
            DocumentoBinarioDTO documento = api.TraeDocumentoEA(_common.TraeUsuarioUAT(), docu.Token, 0);
            var firmante = Context.Personas.FirstOrDefault(x => x.DNI == docu.FirmanteDNI);
            docu = api.SolicitaFirmaEA(_common.TraeUsuarioUAT(), documento.Token, docu.FirmanteDNI);
            var solicitante = _common.TraePersona();
            string html = "";
            html = "<br/>Estimado : " + firmante.Categoria.Abreviatura + " " + firmante.Apellido + ", " + firmante.Nombres + "<br/><br/>";
            html += "Nos Agrada Comunicarle que ha recibido en su bandeja de Firmas Un Documento segun detalle:<br/><br/>";
            html += "<b>Descripcion:</b> " + docu.Descripcion + "<br/>";
            html += "<b>Solicitante:</b> " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            //common.EnviarMail(firmante.Email, "Solicitud de Firma - Causante: " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres, html, "");
            if (docu.Status == 200)
            {
                AddPageAlerts(PageAlertType.Success, "Firma solicitada Correctamente!!!");
            }
            else
            {
                AddPageAlerts(PageAlertType.Error, docu.Mensaje);
            }
            return RedirectToAction("Index", "MisFirmas");
        }
        public IActionResult _DescargaDocumento(string Token)
        {
            var documento = api.TraeDocumentoEA(_common.TraeUsuarioUAT(), Token, 0);
            string nombre = "documento.pdf";
            if (documento.NombreArchivo != null)
            {
                nombre = documento.NombreArchivo;

            }
            return File(documento.Binario, "application/pdf", nombre);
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
        [HttpPost]
        public ActionResult _CreateDocumento(ViaticosDocumentos documento, IFormFile Binario)
        {
            documento.Id = 0;
            documento.ViaticoCabecera = Context.ViaticosCabecera.Find(documento.ViaticoCabecera.Id);
            if (Binario == null)
            {
                return BadRequest("Debe Especificar Un Archivo a Subir!!!");
            }
            var memoryStream = new System.IO.MemoryStream();
            Binario.CopyTo(memoryStream);
            documento.Binario = memoryStream.ToArray();
            documento.NombreArchivo = Binario.FileName;
            documento.Tipo = Context.TipoDocumentoViatico.Find(documento.Tipo.Id);
            DocumentosSubidaDTO docu = api.GeneraDocumentoEA(_common.TraeUsuarioUAT(), documento.Binario, documento.Descripcion, 1, 0, null, documento.NombreArchivo);
            documento.TokenDocumento=docu.Token;
            Context.ViaticosDocumentos.Add(documento);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se cargo correctamente el Documento");
            return RedirectToAction("Index", "MisFirmas");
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
            return RedirectToAction("Index", "MisFirmas");
        }
    }
}