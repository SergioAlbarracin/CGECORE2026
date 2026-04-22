using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System;
using MicPersonas20.Services;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.IO;
using DAL.Security;
using MicPersonas20.Controllers;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class MisDocumentosController : BaseController
    {
        ApiIntranetEA api = new ApiIntranetEA();
        public MisDocumentosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }

        [ValidarPermisos]
        public ActionResult Index()
        {
            var firmantes = Context.FirmantesFrecuentes.FirstOrDefault(x => x.Usuario.DNI == _common.TraePersona().DNI && x.Baja == null);
            if (firmantes==null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Poseer Firmantes Frecuentes (opcion Datos - Firmantes Frecuentes) para Utilizar esta opcion!!!!");
                return Redirect("/");
            }
            return View();
        }
        [ValidarPermisos]
        public IActionResult IndexDocumentosDependientes(string Token)
        {
            @ViewBag.Token = Token;
            return PartialView("IndexDocumentosDependientes");
        }
        [ValidarPermisos]
        public IActionResult MisDocumentosDataTable()
        {
            var documentos = api.MisDocumentosEA(common.TraeUsuario(User.Identity.Name,Context).UAT).OrderByDescending(x => x.FechaHoraOrigen).Select(x=> new MisDocumentosDTO { Descripcion=x.Descripcion,FechaHoraFirmado=x.FechaHoraFirmado,FechaHoraOrigen=x.FechaHoraOrigen,Id=x.Id,QRFirmado=x.QRFirmado,Solicitante=x.Solicitante,TipoDocumento=x.TipoDocumento,TokenFirmado=x.TokenFirmado,TokenDocumento=x.TokenDocumento }).AsQueryable();
            return DataTable(documentos);
        }
        [ValidarPermisos]
        public IActionResult DocumentosDependientesDataTable(string Token)
        {
            var documentos = api.DocumentosDependientesEA(_common.TraeUsuarioUAT(), Token).OrderBy(x => x.FechaHoraOrigen).ThenBy(x => x.Descripcion).Select(x => new DocumentosDependientesDTO { Descripcion = x.Descripcion, Id = x.Id, Token = x.TokenDocumento }).AsQueryable();
            return DataTable(documentos);
        }
        [ValidarPermisos]
        public IActionResult _Create()
        {
            ViewBag.FirmantesFrecuentes = Context.FirmantesFrecuentes.Where(x => x.Baja == null && x.Usuario.DNI == Convert.ToInt64(User.Identity.Name)).OrderBy(x => x.Firmante.Apellido).ThenBy(x => x.Firmante.Nombres).Select(g => new SelectListItem() { Text = g.Firmante.Apellido + ", " + g.Firmante.Nombres + " - " + g.Cargo, Value = g.Firmante.DNI.ToString() });
            ViewBag.TiposDocumentos = api.TraeTiposDocumentosEA(_common.TraeUsuarioUAT()).Select(g => new SelectListItem() { Text = g.Nombre , Value = g.Id.ToString() });
            return PartialView();
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _Create(DocumentosSubidaDTO docu, IFormFile pdf)
        {
            var memoryStream = new MemoryStream();
            pdf.CopyTo(memoryStream);
            docu.Documento = memoryStream.ToArray();
            var alta=api.GeneraDocumentoEA(_common.TraeUsuarioUAT(), docu.Documento, docu.Descripcion, docu.TipoDocumentoId,Convert.ToInt32(docu.DNIFirmante));
            var firmante = Context.Personas.FirstOrDefault(x => x.DNI == docu.DNIFirmante);
            var solicitante = _common.TraePersona();
            string html = "";
            html = "<br/>Estimado : " + firmante.Categoria.Abreviatura + " " + firmante.Apellido + ", " + firmante.Nombres + "<br/><br/>";
            html += "Nos Agrada Comunicarle que ha recibido en su bandeja de Firmas Un Documento segun detalle:<br/><br/>";
            html += "<b>Descripcion:</b> " + docu.Descripcion + "<br/>";
            html += "<b>Solicitante:</b> " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            //common.EnviarMail(firmante.Email, "Solicitud de Firma - Causante: " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres, html, "");
            if (alta.Status == 200)
            {
                AddPageAlerts(PageAlertType.Success, "Documento Ingresado Correctamente!!!");
            }
            else
            {
                AddPageAlerts(PageAlertType.Error, alta.Mensaje);
            }
            return RedirectToAction("Index", "MisDocumentos");
        }
        [ValidarPermisos]
        public IActionResult _Edit(string Token)
        {
            ViewBag.FirmantesFrecuentes = Context.FirmantesFrecuentes.Where(x => x.Baja == null && x.Usuario.DNI == Convert.ToInt64(User.Identity.Name)).OrderBy(x => x.Firmante.Apellido).ThenBy(x => x.Firmante.Nombres).Select(g => new SelectListItem() { Text = g.Firmante.Apellido + ", " + g.Firmante.Nombres + " - " + g.Cargo, Value = g.Firmante.DNI.ToString() });
            ViewBag.TiposDocumentos = api.TraeTiposDocumentosEA(_common.TraeUsuarioUAT()).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            var docu = api.TraeDatosDocumentoEA(_common.TraeUsuarioUAT(), Token, 0);
            return PartialView(docu);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _Edit(DocumentosSubidaDTO docu, IFormFile pdf)
        {
            var d = api.TraeDatosDocumentoEA(_common.TraeUsuarioUAT(), docu.Token,0);
            if (pdf!=null)
            {
                var memoryStream = new MemoryStream();
                pdf.CopyTo(memoryStream);
                d.Documento = memoryStream.ToArray();
            }
            d.Descripcion = docu.Descripcion;
            d.DNIFirmante = docu.DNIFirmante;
            d.TipoDocumentoId = docu.TipoDocumentoId;
            var alta = api.ActualizaDocumentoEA(_common.TraeUsuarioUAT(), d.Documento, d.Descripcion, d.TipoDocumentoId, Convert.ToInt32(docu.DNIFirmante), d.Id);
            if (alta.Status == 200)
            {
                AddPageAlerts(PageAlertType.Success, "Documento Actualizado Correctamente!!!");
            }
            else
            {
                AddPageAlerts(PageAlertType.Error, alta.Mensaje);
            }
            return RedirectToAction("Index", "MisDocumentos");
        }
        [ValidarPermisos]
        public IActionResult _VerDocumento(string Token)
        {
            @ViewBag.token = Token;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _Documento(string Token)
        {
            DocumentoBinarioDTO documento = api.TraeDocumentoEA(_common.TraeUsuarioUAT(), Token, 0);
            return new FileContentResult(documento.Binario, "application/pdf");
        }
        [ValidarPermisos]
        public ActionResult _CadenaFirmas(string Token)
        {
            FirmasDocumentoDTO cadena = new FirmasDocumentoDTO();
            cadena.Token=Token;
            cadena.Renglones = api.TraeCadenaFirmas(_common.TraeUsuarioUAT(), Token,0).OrderByDescending(x => x.Solicitado).ToList();
            if (cadena.Renglones.Count==0)
            {
                @ViewBag.PermiteSolicitar = true;
            }
            else
            {
                if (cadena.Renglones[0].Firmado == null)
                {
                    @ViewBag.PermiteSolicitar = false;
                }
                else
                {
                    @ViewBag.PermiteSolicitar = true;
                }
            }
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
            docu = api.SolicitaFirmaEA(_common.TraeUsuarioUAT(), docu.Token, docu.FirmanteDNI);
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
            return RedirectToAction("Index", "MisDocumentos");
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
    }
}
