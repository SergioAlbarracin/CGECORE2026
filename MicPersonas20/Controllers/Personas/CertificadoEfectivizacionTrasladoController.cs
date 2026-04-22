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

namespace MicPersonas20.Controllers
{
    public class CertificadoEfectivizacionTrasladoController : BaseController
    {
        ApiMicPersonas20 api = new ApiMicPersonas20();
        public CertificadoEfectivizacionTrasladoController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult CertificadosDataTable(int FiltroId)
        {
            var persona = _common.TraePersona();
            var personas = (Context.CertificadoEfectivizacionTraslado.Where(x => x.FechaBaja==null && x.Persona.DNI==persona.DNI)
                    .Select(x => new CertificadosEfectivizacionTrasladoDTO { Apellido=x.Persona.Apellido,
                                                                             Categoria=x.Persona.Categoria.Abreviatura,
                                                                             DNI=x.Persona.DNI.ToString(),
                                                                             Fecha=x.FechaHora,
                                                                             Id=x.Id,
                                                                             Liquidacion=x.Liquidacion.Liquidacion.Nombre,
                                                                             Nombres=x.Persona.Nombres,
                                                                             NOU=x.Persona.NOU.ToString(),
                                                                             EnviadoCGE=x.EnviadoCGE==null?"Sin Enviar":("Enviado Por: "+x.EnviadoCGEPor.Apellido+", "+x.EnviadoCGEPor.Nombres+" el: "+Convert.ToDateTime(x.EnviadoCGE).ToString("dd/MM/yyyy HH:mm")),
                                                                             Estado = x.EstadoCET.Nombre + (x.Rechazado != null ? (" - " + x.MotivoRechazo ?? "") : (x.MotivoCargo != null ? x.MotivoCargo ?? "" : "")),
                                                                             EstadoId = x.EstadoCET.Id
                    }).Union(
                Context.LiquidacionesPersonas
                .Where(x => x.Liquidacion.Tipo.GestionCCD == true && (x.Persona.Id == persona.Id) && ( x.EstadoCET.Id == 7) && x.Token != null)
                .Select(x => new CertificadosEfectivizacionTrasladoDTO
                {
                    Apellido = x.Persona.Apellido,
                    Categoria = x.Persona.Categoria.Abreviatura,
                    DNI = x.Persona.DNI.ToString(),
                    Fecha=Convert.ToDateTime(x.FechaHoraCargo),
                    Id = 0,
                    Liquidacion = x.Liquidacion.Nombre,
                    Nombres = x.Persona.Nombres,
                    NOU = x.Persona.NOU.ToString(),
                    EnviadoCGE="",
                    Estado = x.EstadoCET.Nombre,
                    EstadoId = x.EstadoCET.Id
                        }))).OrderByDescending(x => x.Fecha);
            return DataTable(personas);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            var persona = _common.TraePersonaActiva();
            if (persona==null)
            {
                persona = _common.TraePersona();
            }
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            servicio.ActualizaFamiliares(persona);
            var cabecera = new CertificadoEfectivizacionTrasladoCargaDTO();
            List<CertificadoEfectivizacionTrasladoFamiliaresDTO> lista = new List<CertificadoEfectivizacionTrasladoFamiliaresDTO>();
            var familiares = Context.Familiares.Where(x => x.Persona.Id == persona.Id && x.FechaBaja == null).OrderBy(x => x.Apellido).ThenBy(x => x.Nombres);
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
            cabecera.Familiares = lista;
            ViewBag.LiquidacionCCD = Context.LiquidacionesPersonas.Where(x => x.FechaHoraCargo==null && (x.UnidadDestino.Id==persona.Unidad.Id || x.UnidadFinal.Id==persona.Unidad.Id) && x.Persona.DNI == persona.DNI && x.Liquidacion.Tipo.GestionCCD == true && Context.CertificadoEfectivizacionTraslado.Count(z => z.Liquidacion.Id == x.Liquidacion.Id && z.Persona.DNI == x.Persona.DNI && z.FechaBaja==null && z.Rechazado==null) == 0).Select(g => new SelectListItem() { Text =  g.Liquidacion.Nombre, Value = g.Id.ToString() });
            return PartialView(cabecera);
        }
        [HttpPost]
        [ValidarPermisos]
        public ActionResult _Create(CertificadoEfectivizacionTrasladoCargaDTO certificado,IFormFile DocumentacionRespaldatoria)
        {
            var nuevocertificado = new CertificadoEfectivizacionTraslado();
            if (DocumentacionRespaldatoria == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar Documentacion Respaldatoria!!!");
                return RedirectToAction("Index", "CertificadoEfectivizacionTraslado");
            }
            if (!DocumentacionRespaldatoria.FileName.ToUpper().Contains(".PDF"))
            {
                AddPageAlerts(PageAlertType.Error, "La Documentacion Respaldatoria debe Ser Formato PDF!!!");
                return RedirectToAction("Index", "CertificadoEfectivizacionTraslado");
            }
            if (certificado.LiquidacionId==0)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar Liquidacion CCD!!!");
                return RedirectToAction("Index", "CertificadoEfectivizacionTraslado");
            }
            var persona = _common.TraePersona();
            nuevocertificado.FechaHora = DateTime.Now;
            nuevocertificado.Persona = _common.TraePersona();
            nuevocertificado.VehiculoInscripto = certificado.VehiculoInscripto;
            nuevocertificado.DocumentacionRespaldatoria = common.CargaDocumento(DocumentacionRespaldatoria);
            nuevocertificado.NombreArchivoDocumentacionRespaldatoria = DocumentacionRespaldatoria.FileName;
            nuevocertificado.Liquidacion = Context.LiquidacionesPersonas.Find(certificado.LiquidacionId);
            nuevocertificado.EstadoCET = Context.EstadosCET.Find(6);
            if (certificado.Familiares!=null)
            {
                foreach (var familiar in certificado.Familiares)
                {
                    if (familiar.Incluir == true)
                    {
                        var nuevofamiliar = new CertificadEfectivizacionTrasladoPersonas();
                        nuevofamiliar.Familiar = Context.Familiares.Find(familiar.Id);
                        nuevofamiliar.Cabecera = nuevocertificado;
                        nuevofamiliar.Apellido = nuevofamiliar.Familiar.Apellido;
                        nuevofamiliar.DNI = nuevofamiliar.Familiar.NumeroDocumento.ToString();
                        nuevofamiliar.Nombres = nuevofamiliar.Familiar.Nombres;
                        nuevofamiliar.TipoPariente = nuevofamiliar.Familiar.Parentesco;
                        Context.CertificadEfectivizacionTrasladoPersonas.Add(nuevofamiliar);
                    }
                }
            }
            AddPageAlerts(PageAlertType.Success, "Certificado Efectivizacion de Traslado Agregado Correctamente!!!");
            Context.CertificadoEfectivizacionTraslado.Add(nuevocertificado);
            nuevocertificado.Liquidacion.EstadoCET = nuevocertificado.EstadoCET;
            Context.LiquidacionesPersonas.Update(nuevocertificado.Liquidacion);
            Context.SaveChanges();
            return RedirectToAction("Index", "CertificadoEfectivizacionTraslado");
        }

        [ValidarPermisos]
        public ActionResult _Edit(int Id)
        {
            var editacertificado = new CertificadoEfectivizacionTrasladoCargaDTO();
            var certificado = Context.CertificadoEfectivizacionTraslado.Find(Id);
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            servicio.ActualizaFamiliares(certificado.Persona);
            editacertificado.Id = Id;
            editacertificado.VehiculoInscripto = certificado.VehiculoInscripto;
            var familiaresincluidos = Context.CertificadEfectivizacionTrasladoPersonas.Where(x => x.Cabecera.Id==Id);
            List<CertificadoEfectivizacionTrasladoFamiliaresDTO> lista = new List<CertificadoEfectivizacionTrasladoFamiliaresDTO>();
            var familiares = Context.Familiares.Where(x => x.Persona.Id == certificado.Persona.Id && x.FechaBaja == null).OrderBy(x => x.Apellido).ThenBy(x => x.Nombres);
            foreach (var familiar in familiares)
            {
                var renglon = new CertificadoEfectivizacionTrasladoFamiliaresDTO();
                renglon.Apellido = familiar.Apellido;
                renglon.DNI = familiar.NumeroDocumento.ToString();
                renglon.Id = familiar.Id;
                renglon.Nombres = familiar.Nombres;
                renglon.Parentesco = familiar.Parentesco.Nombre;
                if (Context.CertificadEfectivizacionTrasladoPersonas.Count(x=>x.Cabecera.Persona.Id==certificado.Persona.Id && x.Familiar.Id==familiar.Id)>0)
                {
                    renglon.Incluir = true;
                }
                lista.Add(renglon);
            }
            editacertificado.Familiares = lista;
            return PartialView(editacertificado);
        }
        [HttpPost]
        [ValidarPermisos]
        public ActionResult _Edit(CertificadoEfectivizacionTrasladoCargaDTO certificado, IFormFile DocumentacionRespaldatoria)
        {
            var d = Context.CertificadoEfectivizacionTraslado.Find(certificado.Id);
            if (d.EnviadoCGE != null && d.Rechazado==null)
            {
                AddPageAlerts(PageAlertType.Error, "No Puede Eliminar un CET Enviado a CGE!!!");
                return RedirectToAction("Index", "CertificadoEfectivizacionTraslado");
            }
            if (DocumentacionRespaldatoria!=null)
            {
                if (!DocumentacionRespaldatoria.FileName.ToUpper().Contains(".PDF"))
                {
                    AddPageAlerts(PageAlertType.Error, "La Documentacion Respaldatoria debe Ser Formato PDF!!!");
                    return RedirectToAction("Index", "CertificadoEfectivizacionTraslado");
                }
                d.DocumentacionRespaldatoria = common.CargaDocumento(DocumentacionRespaldatoria);
                d.NombreArchivoDocumentacionRespaldatoria = DocumentacionRespaldatoria.FileName;
            }
            d.Rechazado = null;
            d.VehiculoInscripto = certificado.VehiculoInscripto;
            d.Token = null;
            d.Rechazado = null;
            d.MotivoRechazo = null;
            d.EnviadoCGE = null;
            d.EnviadoCGEPor = null;
            Context.CertificadEfectivizacionTrasladoPersonas.RemoveRange(Context.CertificadEfectivizacionTrasladoPersonas.Where(x => x.Cabecera.Id == d.Id));
            Context.CertificadoEfectivizacionTraslado.Update(d);
            if (certificado.Familiares!=null)
            {
                foreach (var familiar in certificado.Familiares)
                {
                    if (familiar.Incluir == true)
                    {
                        var nuevofamiliar = new CertificadEfectivizacionTrasladoPersonas();
                        nuevofamiliar.Familiar = Context.Familiares.Find(familiar.Id);
                        nuevofamiliar.Cabecera = d;
                        nuevofamiliar.Apellido = nuevofamiliar.Familiar.Apellido;
                        nuevofamiliar.DNI = nuevofamiliar.Familiar.NumeroDocumento.ToString();
                        nuevofamiliar.Nombres = nuevofamiliar.Familiar.Nombres;
                        nuevofamiliar.TipoPariente = nuevofamiliar.Familiar.Parentesco;
                        Context.CertificadEfectivizacionTrasladoPersonas.Add(nuevofamiliar);
                    }
                }
            }
            AddPageAlerts(PageAlertType.Success, "Certificacion Efectivizacion Traslado Actualizado Correctamente!!!");
            Context.SaveChanges();
            return RedirectToAction("Index", "CertificadoEfectivizacionTraslado");
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            var certificado = Context.CertificadoEfectivizacionTraslado.Find(id);
            if (certificado.EnviadoCGE!=null && certificado.Rechazado==null)
            {
                AddPageAlerts(PageAlertType.Error, "No Puede Eliminar un CET Enviado a CGE!!!");
                return RedirectToAction("Index", "CertificadoEfectivizacionTraslado");
            }
            certificado.FechaBaja = DateTime.Now;
            certificado.UsuarioBaja = _common.TraePersona();
            Context.CertificadoEfectivizacionTraslado.Update(certificado);
            certificado.Liquidacion.EstadoCET = Context.EstadosCET.Find(1);
            Context.LiquidacionesPersonas.Update(certificado.Liquidacion);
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
        public IActionResult _TraeCertificado(int id)
        {
            string parametros = "&id=" + id.ToString();
            return new FileContentResult(common.Reporting("CertificadoEfectivizacionTraslado", parametros, "PDF", Context), "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _SolicitaFirma(int Id)
        {
            var certificado = Context.CertificadoEfectivizacionTraslado.Find(Id);
            if (certificado.Token != null)
            {
                var firmasanteriores = Context.DocumentosFirmas.Where(x => x.Documento.Token == certificado.Token && x.Baja==null);
                foreach (var firma in firmasanteriores)
                {
                    firma.Baja=DateTime.Now;
                    Context.DocumentosFirmas.Update(firma);
                }
            }
            if (certificado.DocumentacionRespaldatoria==null)
            {
                AddPageAlerts(PageAlertType.Error, "No Puede Iniciar Cadena de Firmas ya que el CET no tiene documentacion respaldatoria!!!");
                return RedirectToAction("index");
            }
            string parametros = "&id=" + Id.ToString();
            List<String> documentos = new List<String>();
            var documento = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, certificado.DocumentacionRespaldatoria, "Documentacion Respaldatoria", 19,-1,null, certificado.NombreArchivoDocumentacionRespaldatoria);
            documentos.Add(documento.Token);
            var documentonuevo = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, common.Reporting("CertificadoEfectivizacionTraslado", parametros, "PDF", Context), "Certificado Efectivizacion de Traslado Correspondiente a:  " + certificado.Persona.Apellido + ", " + certificado.Persona.Nombres + " - CCD Nro: " + certificado.Liquidacion.Liquidacion.NumeroCCD.ToString(), 19, Convert.ToInt32(certificado.Persona.DNI),documentos);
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
    }
}