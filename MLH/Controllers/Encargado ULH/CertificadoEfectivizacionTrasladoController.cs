using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System;
using DAL.Security;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using MicPersonas20.Services;
using System.IO;
using QRCoder;
using System.Drawing;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using Microsoft.SqlServer.Management.Smo;
using System.Diagnostics;
using System.Runtime.ConstrainedExecution;

namespace MicPersonas20.Controllers
{
    public class CertificadoEfectivizacionTrasladoController : BaseController
    {
        ApiMicPersonas20 api = new ApiMicPersonas20();
        public CertificadoEfectivizacionTrasladoController(MicPersonas20Context context, SignInManager<DAL.Data.User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var firmantes = Context.FirmantesFrecuentes.FirstOrDefault(x => x.Usuario.DNI == _common.TraePersona().DNI && x.Baja == null);
            if (firmantes == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Poseer Firmantes Frecuentes (opcion Datos - Firmantes Frecuentes) para Utilizar esta opcion!!!!");
                return Redirect("/");
            }
            ViewBag.Estados = Context.EstadosCET.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return View();
        }
        [ValidarPermisos]
        public IActionResult CertificadosDataTable(int FiltroId,int EstadoId)
        {
            var persona = _common.TraePersona();
            var personas = Context.CertificadoEfectivizacionTraslado
                    .Where(x => x.FechaBaja==null && x.Persona.Unidad.ULH.Id==persona.Unidad.ULH.Id && (EstadoId==0 || x.EstadoCET.Id==EstadoId))
                    .OrderByDescending(x => x.FechaHora)
                    .Select(x => new CertificadosEfectivizacionTrasladoDTO { 
                        Apellido=x.Persona.Apellido,
                        Categoria=x.Persona.Categoria.Abreviatura,
                        DNI=x.Persona.DNI.ToString(),
                        Fecha=x.FechaHora,
                        Id=x.Id,
                        Liquidacion=x.Liquidacion.Liquidacion.Nombre,
                        Nombres=x.Persona.Nombres,
                        NOU=x.Persona.NOU.ToString(),
                        ConPDF=(x.NombreArchivoDocumentacionRespaldatoria??"").ToUpper().Contains(".PDF")?true:false,
                        Estado = x.EstadoCET.Nombre + (x.Rechazado != null ? (" - " + (x.MotivoRechazo??"")) : (x.MotivoCargo != null ? x.MotivoCargo??"" : "")),
                        EstadoId = x.EstadoCET.Id,
                        NumeroCertificado = x.Id,
                        PersonasCCD = x.Persona.CantidadPersonasCCD,
                        Unidad=x.Persona.Unidad.Codigo+" - "+x.Persona.Unidad.Nombre,
                        NumeroProceso=x.Liquidacion.Liquidacion.NumeroCCD,
                        PersonasCET = ((Context.CertificadEfectivizacionTrasladoPersonas.Count(z => z.Cabecera.Id == x.Id )+1)).ToString()
                    }).Union(
                Context.LiquidacionesPersonas
                .Where(x=>x.Liquidacion.Tipo.GestionCCD==true && x.UnidadDestino.ULH.Id==persona.Unidad.ULH.Id && (x.EstadoCET.Id==1 || x.EstadoCET.Id==7) && x.Token!=null && (EstadoId==0 || x.EstadoCET.Id==EstadoId))
                .Select(x => new CertificadosEfectivizacionTrasladoDTO
                {
                    Apellido = x.Persona.Apellido,
                    Categoria = x.Persona.Categoria.Abreviatura,
                    DNI = x.Persona.DNI.ToString(),
                    Id = x.Liquidacion.Id,
                    Liquidacion = x.Liquidacion.Nombre,
                    Nombres = x.Persona.Nombres,
                    NOU = x.Persona.NOU.ToString(),
                    ConPDF = false,
                    Estado = x.EstadoCET.Nombre,
                    EstadoId = x.EstadoCET.Id,
                    NumeroCertificado = 0,
                    PersonasCCD = x.Persona.CantidadPersonasCCD,
                    Unidad = x.Persona.Unidad.Codigo + " - " + x.Persona.Unidad.Nombre,
                    NumeroProceso = x.Liquidacion.NumeroCCD,
                    PersonasCET = ""
                }
                    ));
                        return DataTable(personas);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            var cabecera = new CertificadoEfectivizacionTrasladoCargaDTO();
            var lista = new List<CertificadoEfectivizacionTrasladoFamiliaresDTO>();
            cabecera.Familiares = lista;
            return PartialView(cabecera);
        }
        [HttpPost]
        [ValidarPermisos]
        public ActionResult _Create(CertificadoEfectivizacionTrasladoCargaDTO certificado,Int64 PersonaId, IFormFile DocumentacionRespaldatoria)
        {
            var nuevocertificado = new CertificadoEfectivizacionTraslado();

            nuevocertificado.Liquidacion = Context.LiquidacionesPersonas.Find(PersonaId);
            if (nuevocertificado.Liquidacion==null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar Una Persona!!!");
                return RedirectToAction("Index", "CertificadoEfectivizacionTraslado");
            }
            if (DocumentacionRespaldatoria == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar Documentacion Respaldatoria!!!");
                return RedirectToAction("Index", "CertificadoEfectivizacionTraslado");
            }
            nuevocertificado.Persona = nuevocertificado.Liquidacion.Persona;
            nuevocertificado.VehiculoInscripto = certificado.VehiculoInscripto;
            nuevocertificado.EstadoCET = Context.EstadosCET.Find(6);
            nuevocertificado.DocumentacionRespaldatoria = common.CargaDocumento(DocumentacionRespaldatoria);
            Context.CertificadoEfectivizacionTraslado.Add(nuevocertificado);
            foreach (var familiar in certificado.Familiares)
            {
                if (familiar.Incluir==true)
                {
                    var nuevofamiliar = new CertificadEfectivizacionTrasladoPersonas();
                    nuevofamiliar.Cabecera = nuevocertificado;
                    nuevofamiliar.Apellido = familiar.Apellido;
                    nuevofamiliar.DNI = familiar.DNI;
                    nuevofamiliar.Familiar = Context.Familiares.FirstOrDefault(x => x.Persona.Id == nuevocertificado.Persona.Id && x.NumeroDocumento == Convert.ToInt32(familiar.DNI));
                    nuevofamiliar.Nombres = familiar.Nombres;
                    nuevofamiliar.TipoPariente = nuevofamiliar.TipoPariente;
                    Context.CertificadEfectivizacionTrasladoPersonas.Add(nuevofamiliar);
                }
            }
            AddPageAlerts(PageAlertType.Success, "Certificado Efectivizacion de Traslado Agregado Correctamente!!!");
            Context.SaveChanges();
            return RedirectToAction("Index", "CertificadoEfectivizacionTraslado");
        }
        [ValidarPermisos]
        public IActionResult _TraeFamiliares(Int64 personaid)
        {
            var persona = Context.LiquidacionesPersonas.Find(personaid);
            var certificado = new CertificadoEfectivizacionTrasladoCargaDTO();
            List<CertificadoEfectivizacionTrasladoFamiliaresDTO> lista = new List<CertificadoEfectivizacionTrasladoFamiliaresDTO>();
            var familiares = Context.Familiares.Where(x => x.Persona.Id == persona.Persona.Id && x.FechaBaja==null).OrderBy(x => x.Apellido).ThenBy(x => x.Nombres);
            foreach (var familiar in familiares)
            {
                var renglon = new CertificadoEfectivizacionTrasladoFamiliaresDTO();
                renglon.Apellido = familiar.Apellido;
                renglon.DNI = familiar.NumeroDocumento.ToString();
                renglon.Id = familiar.Id;
                renglon.Nombres = familiar.Nombres;
                renglon.Parentesco = familiar.Parentesco.Nombre;
                lista.Add(renglon);
            }
            certificado.Familiares = lista;
            return PartialView(certificado);
        }

        [ValidarPermisos]
        public ActionResult _Edit(int Id)
        {
            var certificado = Context.CertificadoEfectivizacionTraslado.Find(Id);
            return PartialView(certificado);
        }
        [HttpPost]
        [ValidarPermisos]
        public ActionResult _Edit(CertificadoEfectivizacionTraslado certificado)
        {
            var d = Context.CertificadoEfectivizacionTraslado.Find(certificado.Id);
            Context.CertificadoEfectivizacionTraslado.Update(d);
            AddPageAlerts(PageAlertType.Success, "Certificacion Efectivizacion Traslado Actualizado Correctamente!!!");
            Context.SaveChanges();
            return RedirectToAction("Index", "CertificadoEfectivizacionTraslado");
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            var certificado = Context.CertificadoEfectivizacionTraslado.Find(id);
            certificado.FechaBaja = DateTime.Now;
            certificado.UsuarioBaja = _common.TraePersona();
            Context.CertificadoEfectivizacionTraslado.Update(certificado);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Certificado Efectivizacion Traslado Eliminado Correctamente!!!");
            return RedirectToAction("Index", "CertificadoEfectivizacionTraslado");
        }
        [ValidarPermisos]
        public IActionResult _VerCertificado(int id)
        {
            ViewBag.Id = id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeCertificado(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            return new FileContentResult(common.Reporting("CertificadoEfectivizacionTraslado", parametros, "PDF", Context), "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _VerDocumentacion(int id)
        {
            ViewBag.Id = id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeDocumentacion(int id)
        {
            var reporte = new ReciboHaberes();
            var certificqdo = Context.CertificadoEfectivizacionTraslado.Find(id);
            return new FileContentResult(certificqdo.DocumentacionRespaldatoria, "application/pdf");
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
                var personas = Context.LiquidacionesPersonas.Where(x => (x.Persona.Unidad.ULH.Id==persona.Unidad.ULH.Id || persona.Perfil.NivelEjercito==true) && Context.CertificadoEfectivizacionTraslado.Count(z=>z.Liquidacion.Id==x.Id && z.FechaBaja==null)==0 && x.Liquidacion.Tipo.GestionCCD==true && x.Persona.Apellido.Contains(apellido) && x.Persona.Nombres.Contains(nombres)).Select(x => new
                {
                    Text = $"{x.Persona.Categoria.Abreviatura.Trim()} {x.Persona.Apellido.Trim()}, {x.Persona.Nombres.Trim()}",
                    Value = x.Id,
                    Subtext = $"{x.Liquidacion.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
            else
            {
                var personas = Context.LiquidacionesPersonas.Where(x => (x.Persona.Unidad.ULH.Id == persona.Unidad.ULH.Id || persona.Perfil.NivelEjercito==true) && Context.CertificadoEfectivizacionTraslado.Count(z => z.Liquidacion.Id == x.Id && z.FechaBaja==null) == 0 && x.Liquidacion.Tipo.GestionCCD == true && x.Persona.DNI == DNI).Select(x => new
                {
                    Text = $"{x.Persona.Categoria.Abreviatura.Trim()} {x.Persona.Apellido.Trim()}, {x.Persona.Nombres.Trim()}",
                    Value = x.Id,
                    Subtext = $"{x.Liquidacion.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }
        [ValidarPermisos]
        public IActionResult _SolicitaFirma(int Id)
        {
            var persona = _common.TraePersona();
            ViewBag.FirmantesFrecuentes = Context.FirmantesFrecuentes.Where(x => x.Baja == null && x.Usuario.DNI == Convert.ToInt64(User.Identity.Name)).OrderBy(x => x.Firmante.Apellido).ThenBy(x => x.Firmante.Nombres).Select(g => new SelectListItem() { Text = g.Firmante.Apellido + ", " + g.Firmante.Nombres + " - " + g.Cargo, Value = g.Firmante.DNI.ToString() });
            var documento = new GeneraDocumentoDTO();
            documento.Id = Id;
            return PartialView(documento);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _SolicitaFirma(int Id, int FirmanteDNI)
        {
            var certificado = Context.CertificadoEfectivizacionTraslado.Find(Id);
            string parametros = "&id=" + Id.ToString();
            var documentonuevo = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, common.Reporting("CertificadoEfectivizacionTraslado", parametros, "PDF", Context), "Certificado Efectivizacion de Traslado Correspondiente a:  " + certificado.Persona.Apellido + ", " + certificado.Persona.Nombres + " - CCD Nro: " + certificado.Liquidacion.Liquidacion.NumeroCCD.ToString(), 19, FirmanteDNI);
            certificado.Token = documentonuevo.Token;
            var stream = new MemoryStream();
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(certificado.Token, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);
            qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
            certificado.QR = stream.ToArray();
            Context.CertificadoEfectivizacionTraslado.Update(certificado);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Cadena de Firmas Iniciada Con Exito!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public ActionResult _EnviaCertificadoCGE(int Id)
        {
            var certificado = Context.CertificadoEfectivizacionTraslado.Find(Id);
            int firmas = Context.DocumentosFirmas.Count(x => x.Documento.Token == certificado.Token && x.Baja == null && x.Firmada != null);
            if (firmas<3)
            {
                AddPageAlerts(PageAlertType.Error, "Para Enviar CET a CGE el Mismo debe Contar con las 3 Firmas Correspondientes!!!");
                return RedirectToAction("index");
            }
            certificado.EnviadoCGEPor = _common.TraePersona();
            certificado.EnviadoCGE = DateTime.Now;
            certificado.EstadoCET = Context.EstadosCET.Find(2);
            certificado.Liquidacion.EstadoCET = certificado.EstadoCET;
            Context.LiquidacionesPersonas.Update(certificado.Liquidacion);
            Context.CertificadoEfectivizacionTraslado.Update(certificado);
            Context.SaveChanges();
            string html = "";
            html = "<br/>Estimado: " + certificado.Persona.Apellido+", "+certificado.Persona.Nombres + "<br/><br/>";
            html += "Se informa/ comunica a usted que su CET "+certificado.Id.ToString()+" del Proceso CCD "+certificado.Liquidacion.Liquidacion.NumeroCCD.ToString()+" pasó a estado CERTIFICADO (Su ULH envió su CET a la CGE)<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
//            common.EnviarMail(certificado.Persona.Email, "Notificacion CET Certificado", html, "");
            if (certificado.Persona.Whatsapp!=null)
            {
                var datos = Context.DatosBNA.FirstOrDefault();
  //              common.EnviaWhatsApp(certificado.Persona.Whatsapp, datos.LineaWateo, datos.TokenMateo, "Se informa / comunica a usted que su CET "+certificado.Id.ToString()+" del Proceso CCD "+certificado.Liquidacion.Liquidacion.NumeroCCD.ToString()+" pasó a estado CERTIFICADO(Su ULH envió su CET a la CGE ", null, null, "", null);
            }
            AddPageAlerts(PageAlertType.Success, "Certificado Enviado a CGE Con Exito!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult _DescargaDocumento(int Id)
        {
            var cet = Context.CertificadoEfectivizacionTraslado.Find(Id);
            return File(cet.DocumentacionRespaldatoria, "application/pdf", cet.NombreArchivoDocumentacionRespaldatoria);
        }
    }
}