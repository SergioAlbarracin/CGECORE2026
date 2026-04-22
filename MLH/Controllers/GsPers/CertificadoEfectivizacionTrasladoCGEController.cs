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
    public class CertificadoEfectivizacionTrasladoCGEController : BaseController
    {
        ApiIntranetEA api = new ApiIntranetEA();
        public CertificadoEfectivizacionTrasladoCGEController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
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
            return View();
        }
        [ValidarPermisos]
        public IActionResult CertificadosDataTable(int FiltroId)
        {
            var persona = _common.TraePersona();
            var personas = Context.CertificadoEfectivizacionTraslado.Where(x => x.UsuarioCarga!=null && x.FechaBaja==null).OrderByDescending(x => x.Liquidacion.Liquidacion.NumeroCCD)
                    .Select(x => new CertificadosEfectivizacionTrasladoDTO
                    {
                        Apellido = x.Persona.Apellido,
                        Categoria = x.Persona.Categoria.Abreviatura,
                        DNI = x.Persona.DNI.ToString(),
                        Fecha = x.FechaHora,
                        Id = x.Id,
                        Liquidacion = x.Liquidacion.Liquidacion.Nombre,
                        Nombres = x.Persona.Nombres,
                        NOU = x.Persona.NOU.ToString(),
                        ConPDF = x.NombreArchivoDocumentacionRespaldatoria.ToUpper().Contains(".PDF") ? true : false,
                        Estado = x.EnviadoCGE == null ? "Certificado" : "Enviado CGE",
                        EstadoId = x.EnviadoCGE != null ? 1 : 0,
                        NumeroCertificado = x.Id,
                        PersonasCCD = x.Persona.CantidadPersonasCCD,
                        PersonasCET = (Context.CertificadEfectivizacionTrasladoPersonas.Count(z => z.Cabecera.Id == x.Id)).ToString()
                    });
            return DataTable(personas);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            var persona = _common.TraePersona();
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            servicio.ActualizaFamiliares(persona);
            var cabecera = new CertificadoEfectivizacionTrasladoCargaDTO();
            ViewBag.LiquidacionCCD = Context.LiquidacionesPersonas.Where(x => x.Persona.Id == persona.Id && x.Liquidacion.Tipo.GestionCCD == true && Context.CertificadoEfectivizacionTraslado.Count(z => z.Liquidacion.Id == x.Liquidacion.Id && z.Persona.Id == x.Persona.Id && z.FechaBaja==null) == 0).Select(g => new SelectListItem() { Text =  g.Liquidacion.Nombre, Value = g.Id.ToString() });
            return PartialView(cabecera);
        }
        [HttpPost]
        [ValidarPermisos]
        public ActionResult _Create(CertificadoEfectivizacionTrasladoCargaDTO certificado,IFormFile DocumentacionRespaldatoria,int LiquidacionId)
        {
            var nuevocertificado = new CertificadoEfectivizacionTraslado();
            if (DocumentacionRespaldatoria == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar Documentacion Respaldatoria!!!");
                return RedirectToAction("Index", "CertificadoEfectivizacionTrasladoCGE");
            }
            if (!DocumentacionRespaldatoria.FileName.ToUpper().Contains(".PDF"))
            {
                AddPageAlerts(PageAlertType.Error, "La Documentacion Respaldatoria debe Ser Formato PDF!!!");
                return RedirectToAction("Index", "CertificadoEfectivizacionTrasladoCGE");
            }
            if (LiquidacionId==0)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar Liquidacion CCD!!!");
                return RedirectToAction("Index", "CertificadoEfectivizacionTrasladoCGE");
            }
            var persona = _common.TraePersona();
            nuevocertificado.FechaHora = DateTime.Now;
            nuevocertificado.VehiculoInscripto = certificado.VehiculoInscripto;
            nuevocertificado.DocumentacionRespaldatoria = common.CargaDocumento(DocumentacionRespaldatoria);
            nuevocertificado.NombreArchivoDocumentacionRespaldatoria = DocumentacionRespaldatoria.FileName;
            nuevocertificado.Liquidacion = Context.LiquidacionesPersonas.Find(certificado.LiquidacionId);
            nuevocertificado.Persona = nuevocertificado.Liquidacion.Persona;
            nuevocertificado.UsuarioCarga = persona;
            nuevocertificado.EstadoCET = Context.EstadosCET.Find(1);
            AddPageAlerts(PageAlertType.Success, "Certificado Efectivizacion de Traslado Agregado Correctamente!!!");
            Context.CertificadoEfectivizacionTraslado.Add(nuevocertificado);
            Context.SaveChanges();
            return RedirectToAction("Index", "CertificadoEfectivizacionTrasladoCGE");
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
            if (DocumentacionRespaldatoria!=null)
            {
                if (!DocumentacionRespaldatoria.FileName.ToUpper().Contains(".PDF"))
                {
                    AddPageAlerts(PageAlertType.Error, "La Documentacion Respaldatoria debe Ser Formato PDF!!!");
                    return RedirectToAction("Index", "CertificadoEfectivizacionTrasladoCGE");
                }
                d.DocumentacionRespaldatoria = common.CargaDocumento(DocumentacionRespaldatoria);
                d.NombreArchivoDocumentacionRespaldatoria = DocumentacionRespaldatoria.FileName;
            }
            d.VehiculoInscripto = certificado.VehiculoInscripto;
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
            return RedirectToAction("Index", "CertificadoEfectivizacionTrasladoCGE");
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
            return RedirectToAction("Index", "CertificadoEfectivizacionTrasladoCGE");
        }
        [ValidarPermisos]
        public IActionResult _VerCertificado(int id)
        {
            var reporte = new ReciboHaberes();
            string parametros = "&id=" + id.ToString();
            reporte.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("CertificadoEfectivizacionTraslado", parametros, "PDF", Context));
            return PartialView(reporte);
        }
        [ValidarPermisos]
        public IActionResult _TraeFamiliares(Int64 personaid)
        {
            var persona = Context.LiquidacionesPersonas.Find(personaid);
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            servicio.ActualizaFamiliares(persona.Persona);
            var certificado = new CertificadoEfectivizacionTrasladoCargaDTO();
            List<CertificadoEfectivizacionTrasladoFamiliaresDTO> lista = new List<CertificadoEfectivizacionTrasladoFamiliaresDTO>();
            var familiares = Context.Familiares.Where(x => x.Persona.Id == persona.Persona.Id && x.FechaBaja == null).OrderBy(x => x.Apellido).ThenBy(x => x.Nombres);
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
            List<String> documentos = new List<String>();
            var documento = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, certificado.DocumentacionRespaldatoria, "Documentacion Respaldatoria", 19,-1,null, certificado.NombreArchivoDocumentacionRespaldatoria);
            documentos.Add(documento.Token);
            var documentonuevo = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, common.Reporting("CertificadoEfectivizacionTraslado", parametros, "PDF", Context), "Certificado Efectivizacion de Traslado Correspondiente a:  " + certificado.Persona.Apellido + ", " + certificado.Persona.Nombres + " - CCD Nro: " + certificado.Liquidacion.Liquidacion.NumeroCCD.ToString(), 19, FirmanteDNI,documentos);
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
        [HttpPost]
        public JsonResult BuscarPersonas(string LiquidacionId)
        {
            string Persona = LiquidacionId;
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
                var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Tipo.GestionCCD == true && x.Persona.Apellido.Contains(apellido) && x.Persona.Nombres.Contains(nombres)).OrderByDescending(x=>x.Liquidacion.NumeroCCD).Select(x => new
                {
                    Text = $"{x.Persona.Categoria.Abreviatura.Trim()} {x.Persona.Apellido.Trim()}, {x.Persona.Nombres.Trim()} - CCD: {x.Liquidacion.NumeroCCD.ToString()}",
                    Value = x.Id,
                    Subtext = $"{x.Liquidacion.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
            else
            {
                var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Tipo.GestionCCD == true && x.Persona.DNI == DNI).OrderByDescending(x => x.Liquidacion.NumeroCCD).Select(x => new
                {
                    Text = $"{x.Persona.Categoria.Abreviatura.Trim()} {x.Persona.Apellido.Trim()}, {x.Persona.Nombres.Trim()} - CCD: {x.Liquidacion.NumeroCCD.ToString()}",
                    Value = x.Id,
                    Subtext = $"{x.Liquidacion.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }
        [ValidarPermisos]
        public ActionResult _SeleccionaFamiliares(int Id)
        {
            var editacertificado = new CertificadoEfectivizacionTrasladoCargaDTO();
            var certificado = Context.CertificadoEfectivizacionTraslado.Find(Id);
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            servicio.ActualizaFamiliares(certificado.Persona);
            editacertificado.Id = Id;
            editacertificado.VehiculoInscripto = certificado.VehiculoInscripto;
            var familiaresincluidos = Context.CertificadEfectivizacionTrasladoPersonas.Where(x => x.Cabecera.Id == Id);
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
                if (Context.CertificadEfectivizacionTrasladoPersonas.Count(x => x.Cabecera.Persona.Id == certificado.Persona.Id && x.Familiar.Id == familiar.Id) > 0)
                {
                    renglon.Incluir = true;
                }
                lista.Add(renglon);
            }
            editacertificado.Familiares = lista;
            return PartialView(editacertificado);
        }
        [ValidarPermisos]
        public IActionResult _DescargaDocumento(int Id)
        {
            var cet = Context.CertificadoEfectivizacionTraslado.Find(Id);
            return File(cet.DocumentacionRespaldatoria, "application/pdf", cet.NombreArchivoDocumentacionRespaldatoria);
        }
        [ValidarPermisos]
        public ActionResult _EnviaCertificadoCGE(int Id)
        {
            var certificado = Context.CertificadoEfectivizacionTraslado.Find(Id);
            int firmas = Context.DocumentosFirmas.Count(x => x.Documento.Token == certificado.Token && x.Baja == null && x.Firmada != null);
            if (firmas < 3)
            {
                AddPageAlerts(PageAlertType.Error, "Para Enviar CET a CGE el Mismo debe Contar con las 3 Firmas Correspondientes!!!");
                return RedirectToAction("index");
            }
            certificado.EnviadoCGEPor = _common.TraePersona();
            certificado.EnviadoCGE = DateTime.Now;
            certificado.EstadoCET = Context.EstadosCET.Find(2);
            Context.CertificadoEfectivizacionTraslado.Update(certificado);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Certificado Enviado a CGE Con Exito!!!");
            return RedirectToAction("index");
        }
        [HttpPost]
        [ValidarPermisos]
        public ActionResult _SeleccionaFamiliares(CertificadoEfectivizacionTrasladoCargaDTO certificado)
        {
            var d = Context.CertificadoEfectivizacionTraslado.Find(certificado.Id);
            Context.CertificadEfectivizacionTrasladoPersonas.RemoveRange(Context.CertificadEfectivizacionTrasladoPersonas.Where(x => x.Cabecera.Id == d.Id));
            if (certificado.Familiares != null)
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
            AddPageAlerts(PageAlertType.Success, "Personas Actualizadas Correctamente!!!");
            Context.SaveChanges();
            return RedirectToAction("Index", "CertificadoEfectivizacionTrasladoCGE");
        }
    }
}