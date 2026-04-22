using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System;
using EspacioSAF20.Services;
using DAL.Security;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace EspacioSAF20.Controllers
{
    public class RendicionesDGSController : BaseController
    {
        ApiIntranetEA api = new ApiIntranetEA();
        public RendicionesDGSController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context,signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var persona = _common.TraePersona();
            var viaticos = Context.ViaticosCabecera.Where(x => x.TipoLiquidacionViatico.DGS==true && x.Anulada==null && x.Rendicion == null && (x.Unidad.Id == persona.Unidad.Id || persona.EsAdministrador==true)).OrderByDescending(x => x.Fecha).Select(x => new ViaticosCabeceraDTO { Id = x.Id, Destino = x.Destino, CantidadRecibos = x.Renglones.Count, Fecha = x.Fecha, Motivo = x.Motivo, OrdenadaPor = x.OrdenadaPor }).ToList();
            ViewBag.PermiteAgregar = true;
            if (viaticos.Count == 0)
            {
                ViewBag.PermiteAgregar = false;
            }
            return View();
        }
        [ValidarPermisos]
        public IActionResult IndexDocumentos(int Id)
        {
            @ViewBag.CabeceraId = Id;
            return PartialView("IndexDocumentos");
        }
        [ValidarPermisos]
        public IActionResult RendicionesViaticosDataTable()
        {
            var persona = _common.TraePersona();
            var rendiciones = Context.RendicionViaticos.Where(x=> x.TipoLiquidacion.DGS==true && (x.Unidad.Id==persona.Unidad.Id || persona.EsAdministrador==true)).OrderByDescending(x => x.Fecha).Select(x=> new RendicionViaticosDTO { Fecha = x.Fecha, Descripcion=x.Descripcion, Id = x.Id,Token=x.Token,CantidadRecibos=x.PlanillasViaticos.SelectMany(z=>z.Renglones).Count() ,Estado=x.Estado(),EstadoId=x.EstadoId(), Rendicion=x.Rendicion}).ToList();
            for(int x=0;x<rendiciones.Count();x++)
            {
                if (rendiciones[x].EstadoId==2 && rendiciones[x].Token!=null)
                {
                    var firmas = api.TraeCadenaFirmas(_common.TraeUsuarioUAT(), rendiciones[x].Token, 0).Where(z => z.Firmado == null && z.Rechazado==null);
                    if (firmas.Count() >0 ) 
                    {
                        rendiciones[x].Estado = "Esperando Firma: "+firmas.FirstOrDefault().Apellido+", "+firmas.FirstOrDefault().Nombres;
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
               documentos.AddRange(Context.ViaticosDocumentos.Where(x => x.ViaticoCabecera.Id == planilla.Id).OrderBy(x => x.Tipo.Nombre).ThenBy(x => x.Descripcion).Select(x => new ViaticosDocumentosDTO { Tipo = x.Tipo.Nombre, Descripcion = x.Descripcion, Id = x.Id, Planilla=planilla.Motivo}).ToList());
            }
            return DataTable(documentos.AsQueryable());
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            var persona = _common.TraePersona();
            var viaticos = Context.ViaticosCabecera.Where(x => x.TipoLiquidacionViatico.DGS==true && x.Anulada==null && x.Rendicion == null && (x.Unidad.Id == persona.Unidad.Id || persona.EsAdministrador==true)).OrderByDescending(x => x.Fecha).Select(x => new ViaticosCabeceraDTO { Id = x.Id, Destino = x.Destino, CantidadRecibos = x.Renglones.Count, Fecha = x.Fecha, Motivo = x.Motivo, OrdenadaPor = x.OrdenadaPor }).ToList();
            RendicionViaticosDTO rendicion = new RendicionViaticosDTO();
            rendicion.Descripcion = "EMP 2026 - Anexo 27 -DGS - " + persona.Unidad.Nombre;
            rendicion.Renglones = viaticos;
            return PartialView(rendicion);
        }
        [HttpPost]
        [ValidarPermisos]
        public ActionResult _Create(RendicionViaticosDTO rendiciondto)
        {
            var persona = _common.TraePersona();
            RendicionViaticos rendicion = new RendicionViaticos();
            var cabecera = Context.ViaticosCabecera.Find(rendiciondto.Renglones.First().Id);
            rendicion.Circuito = cabecera.Circuito;
            rendicion.Fecha = DateTime.Now;
            rendicion.Unidad = persona.Unidad;
            rendicion.TipoLiquidacion = Context.TiposLiquidacionesViaticos.FirstOrDefault(x => x.DGS == true);
            rendicion.Descripcion = rendiciondto.Descripcion;
            Context.RendicionViaticos.Add(rendicion);
            Context.SaveChanges();
            foreach (var renglon in rendiciondto.Renglones)
            {
                if (renglon.Seleccionar==true)
                {
                    var planilla = Context.ViaticosCabecera.Find(renglon.Id);
                    planilla.Rendicion = rendicion;
                    Context.ViaticosCabecera.Update(planilla);
                }
            }
            Context.SaveChanges();
            foreach (var renglon in rendiciondto.Renglones)
            {
                if (renglon.Seleccionar == true)
                {
                    var planilla = Context.ViaticosCabecera.Find(renglon.Id);
                    planilla.NumeroRendicion = rendicion.Id.ToString();
                    Context.ViaticosCabecera.Update(planilla);
                }
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Rendicion Generada Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public ActionResult _Anula(int Id)
        {
            var rendicion = Context.RendicionViaticos.Find(Id);
            var planillas = Context.ViaticosCabecera.Where(x => x.Rendicion.Id == Id);
            foreach (var planilla in planillas)
            {
                planilla.Rendicion = null;
                Context.ViaticosCabecera.Update(planilla);
            }
            Context.RendicionViaticos.Remove(rendicion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Rendicion Anulada Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public ActionResult _Rendir(int Id)
        {
            var rendicion = Context.RendicionViaticos.Find(Id);
            var cantidadfirmas = Context.DocumentosFirmas.Count(xx => xx.Documento.Token == rendicion.Token && xx.Firmada != null);
            if (cantidadfirmas<2)
            {
                AddPageAlerts(PageAlertType.Error, "No se puede Realizar la Rendicion, no se han completado las firmas necesarias!!!");
                return RedirectToAction("index");
            }
            rendicion.Rendicion = DateTime.Now;
            var documento=Context.Documentos.FirstOrDefault(x=>x.Token== rendicion.Token);
            string parametros = "&id=" + documento.Id.ToString();
            documento.Documento  = common.Reporting("RendicionDGS", parametros, "PDF", Context);
            Context.Documentos.Update(documento);
            Context.RendicionViaticos.Update(rendicion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud de Aprobacion Efectuada Correctamente!!!");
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
            var cabecera = Context.RendicionViaticos.Find(documento.Id);
            string parametros = "&id=" + documento.Id.ToString();
            var firmante = Context.Personas.FirstOrDefault(x => x.DNI == documento.FirmanteDNI);
            var solicitante = Context.Personas.Find(common.TraeUsuario(User.Identity.Name,Context).Id);
            cabecera.Binario = common.Reporting("RendicionDGS", parametros, "PDF",Context);
            var planillas = Context.RendicionViaticos.Find(documento.Id).PlanillasViaticos;
            List<String> documentos = new List<String>();
            foreach (var planilla in planillas)
            {
                documentos.AddRange(Context.ViaticosDocumentos.Where(x => x.ViaticoCabecera.Id == planilla.Id).Select(x=>x.TokenDocumento).ToList());
            }
            DocumentosSubidaDTO docu = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, cabecera.Binario,cabecera.Descripcion, 36, documento.FirmanteDNI,documentos);
            cabecera.Token = docu.Token;
            cabecera.QR = docu.QR;
            Context.RendicionViaticos.Update(cabecera);
            Context.SaveChanges();
            cabecera.Binario = common.Reporting("RendicionDGS", parametros, "PDF",Context);
            Context.RendicionViaticos.Update(cabecera);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Documento Generado Correctamente!!!");
            string html = "";
            html = "<br/>Estimado : " + firmante.Categoria.Abreviatura+" "+firmante.Apellido+", "+firmante.Nombres + "<br/><br/>";
            html += "Nos Agrada Comunicarle que ha recibido en su bandeja de Firmas Un Documento segun detalle:<br/><br/>";
            html += "<b>Descripcion:</b> " + docu.Descripcion + "<br/>";
            html += "<b>Solicitante:</b> " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(firmante.Email, "Solicitud de Firma - Causante: " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres, html, "");
            return RedirectToAction("Index", "RendicionesDGS");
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
            return new FileContentResult(common.Reporting("RendicionDGS", parametros, "PDF",Context), "application/pdf");
        }
        [ValidarPermisos]
        public ActionResult _CadenaFirmas(int Id)
        {
            var cabecera = Context.RendicionViaticos.FirstOrDefault(x => x.Id == Id);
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
            var documento = Context.RendicionViaticos.Find(docu.Id);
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
            return RedirectToAction("Index", "RendicionesDGS");
        }
        public IActionResult _DescargaDocumento(int Id)
        {
            var documento = Context.ViaticosDocumentos.Find(Id);
            return File(documento.Binario, "application/pdf", documento.NombreArchivo);
        }
    }
}