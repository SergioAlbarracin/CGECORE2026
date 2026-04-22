using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using System.IO;
using EspacioSAF20.Services;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Text;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EspacioSAF20.Controllers
{
    public class DocumentacionMensualCasinosController : BaseController
    {
        ApiIntranetEA api = new ApiIntranetEA();
        public DocumentacionMensualCasinosController(MicPersonas20Context context, SignInManager<DAL.Data.User> signInManager) : base(context, signInManager)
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
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && (Convert.ToDateTime(x.FechaCierreDocumentacionCasinos).Date >= DateTime.Today)).OrderBy(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            if (liquidacion == null)
            {
                AddPageAlerts(PageAlertType.Error, "Periodo Cerrado - Proximamente se Habilitara la Subida del Proximo Periodo!!!");
                ViewBag.PermiteAgregar = false;
            }
            else
            {
                AddPageAlerts(PageAlertType.Warning, "Cierre de Presentacion de Documentacion Casinos/BBMM del Periodo: " + liquidacion.Nombre + " Fecha de Cierre: " + Convert.ToDateTime(liquidacion.FechaCierreDocumentacionCasinos).ToString("dd/MM/yyyy").ToUpper());
            }
            Personas persona = _common.TraePersona();
            ViewBag.ConReportes = persona.Entidad.ConReportes;
            return View();
        }
        [ValidarPermisos]
        public IActionResult DocumentacionMensualDataTable()
        {
            Personas persona = _common.TraePersona();
            var agregar = Context.LiquidacionesMensuales.FirstOrDefault(x => Convert.ToDateTime(x.FechaCierreDocumentacionCasinos).Date >= DateTime.Today);
            if (agregar != null)
            {
                var liquidacion = Context.DocumentacionMensualCasinos.FirstOrDefault(x => x.Liquidaciones.Id == agregar.Id && (x.Entidad.Id == persona.Entidad.Id ));
                if (liquidacion == null)
                {
                    var entidades = Context.Entidades.Where(x => x.Id == persona.Entidad.Id);
                    foreach (var entidad in entidades)
                    {
                        liquidacion = new DocumentacionMensualCasinos();
                        liquidacion.Entidad = entidad;
                        liquidacion.Liquidaciones = agregar;
                        Context.DocumentacionMensualCasinos.Add(liquidacion);
                    }
                    Context.SaveChanges();
                }
            }
            var liquidacionsubida = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && (Convert.ToDateTime(x.FechaCierreDocumentacionCasinos).Date >= DateTime.Today)).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            List<DocumentacionMensualesDTO> liquidaciones = new List<DocumentacionMensualesDTO>();
            liquidaciones = Context.DocumentacionMensualCasinos.Where(x => x.Entidad.Id == persona.Entidad.Id)
                    .Select(x => new DocumentacionMensualesDTO { 
                            UsuarioAprobacion = x.UsuarioAprobacion == null ? "" : x.UsuarioAprobacion.Apellido + ", " + x.UsuarioAprobacion.Nombres,
                            FechaCierre = x.Liquidaciones.FechaCierreDocumentacionCasinos, 
                            FechaHoraSubida = x.FechaSubida == null ? "" : Convert.ToDateTime(x.FechaSubida).ToString("dd/MM/yyyy"),
                            Id = x.Id,
                            MotivoRechazo = x.MotivoRechazo,
                            FechaRechazo = x.Rechazado == null ? "" : Convert.ToDateTime(x.Rechazado).ToString("dd/MM/yyyy"),
                            LiquidacionNombre = x.Liquidaciones.Nombre, 
                            UsuarioSubida = x.UsuarioCarga == null ? "" : x.UsuarioCarga.Apellido + ", " + x.UsuarioCarga.Nombres, 
                            FechaAprobacion = x.Aprobado == null ? "" : Convert.ToDateTime(x.Aprobado).ToString("dd/MM/yyyy") ,
                            Token=x.Token,
                            FechaEnvio = x.Enviado == null ? "" : Convert.ToDateTime(x.Enviado).ToString("dd/MM/yyyy"),
                            PermiteSubir =liquidacionsubida==null?false:true,
                            Estado=x.FechaSubida==null?"Esperando Subida":x.Token==null?"Esperando Solitar Firma":x.Enviado==null?"Esperando Firma":(x.Aprobado==null && x.Rechazado==null)?"Esperando Aprobacion CGE":x.Aprobado!=null?"Aprobado CGE":("Rechazado: "+x.MotivoRechazo),
                             EstadoId= x.FechaSubida == null ? 1 : x.Token==null?2: x.Enviado == null ? 3 : (x.Aprobado == null && x.Rechazado==null) ? 5 : x.Aprobado!=null? 6:7  })
                    .OrderByDescending(x => x.FechaHoraSubida).ToList();
            for (int i = 0; i < liquidaciones.Count; i++)
            {
                var firma = Context.DocumentosFirmas.FirstOrDefault(x => x.Documento.Token == liquidaciones[i].Token && x.Firmada != null && liquidaciones[i].FechaEnvio=="");
                if (firma!=null)
                {
                    liquidaciones[i].Estado = "Firmado Esperando Elevacion a CGE";
                    liquidaciones[i].EstadoId = 4;
                }
            }
            return DataTable(liquidaciones.AsQueryable());
        }
        [ValidarPermisos]
        public IActionResult _SubeMensual(int Id)
        {
            var subida=Context.DocumentacionMensualCasinos.Find(Id);
            return PartialView(subida);
        }
        [HttpPost]
        [ValidarPermisos]
        public async Task<ActionResult> _SubeMensual(IFormFile Balance,IFormFile RelacionComprobantes,IFormFile ConciliacionBancaria,IFormFile EstadoEjecucion, IFormFile EstadoEconomicoFinanciero,IFormFile LibroBanco,IFormFile Tabulado,IFormFile IngresosProporcionales,IFormFile DepositosNoContabilizados,IFormFile CuentasAPagar,IFormFile ChequesLibradosyNoCobrados,IFormFile Acta,int id)
        {
            Personas persona = _common.TraePersona();
            if (!Balance.FileName.ToUpper().Contains(".PDF"))
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar una PDF de Balance!!!!");
                return Redirect("/");
            }
            if (!RelacionComprobantes.FileName.ToUpper().Contains(".PDF"))
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar una PDF de Relacion de Comprobantes!!!!");
                return Redirect("/");
            }
            if (!ConciliacionBancaria.FileName.ToUpper().Contains(".PDF"))
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar una PDF de Conciliacion Bancaria!!!!");
                return Redirect("/");
            }
            if (!EstadoEjecucion.FileName.ToUpper().Contains(".PDF"))
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar una PDF de Estado de Ejecucion!!!!");
                return Redirect("/");
            }
            if (!EstadoEconomicoFinanciero.FileName.ToUpper().Contains(".PDF"))
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar una PDF de Estado Economico Financiero!!!!");
                return Redirect("/");
            }
            if (!LibroBanco.FileName.ToUpper().Contains(".PDF"))
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar una PDF de Libro Banco!!!!");
                return Redirect("/");
            }
            if (!Tabulado.FileName.ToUpper().Contains(".PDF"))
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar una PDF de Tabulado!!!!");
                return Redirect("/");
            }
            if (!IngresosProporcionales.FileName.ToUpper().Contains(".PDF"))
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar una PDF de Ingresos Proporcionales!!!!");
                return Redirect("/");
            }
            if (!DepositosNoContabilizados.FileName.ToUpper().Contains(".PDF"))
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar una PDF de Depositos No Contabilizados!!!!");
                return Redirect("/");
            }
            if (!CuentasAPagar.FileName.ToUpper().Contains(".PDF"))
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar una PDF de Cuentas A Pagar!!!!");
                return Redirect("/");
            }
            if (!ChequesLibradosyNoCobrados.FileName.ToUpper().Contains(".PDF"))
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar una PDF de Cheques Librados y No Cobrados!!!!");
                return Redirect("/");
            }
            if (!Acta.FileName.ToUpper().Contains(".PDF"))
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar una PDF de Acta!!!");
                return Redirect("/");
            }

                var documentacion =Context.DocumentacionMensualCasinos.Find(id);
            documentacion.FechaSubida=DateTime.Now;
            documentacion.UsuarioCarga= _common.TraePersona();  
            documentacion.Balance = common.CargaImagenFormulario(Balance);
            documentacion.ConciliacionBancaria=common.CargaImagenFormulario(ConciliacionBancaria);
            documentacion.EstadoEconomicoFinanciero=common.CargaImagenFormulario(EstadoEconomicoFinanciero);
            documentacion.EstadoEjecucion=common.CargaImagenFormulario(EstadoEjecucion);
            documentacion.RelacionComprobantes=common.CargaImagenFormulario(RelacionComprobantes);
            documentacion.LibroBanco = common.CargaImagenFormulario(LibroBanco);
            documentacion.Tabulado = common.CargaImagenFormulario(Tabulado);
            documentacion.IngresosProporcionales = common.CargaImagenFormulario(IngresosProporcionales);
            documentacion.DepositosNoContabilizados = common.CargaImagenFormulario(DepositosNoContabilizados);
            documentacion.CuentasAPagar = common.CargaImagenFormulario(CuentasAPagar);
            documentacion.ChequesLibradosyNoCobrados = common.CargaImagenFormulario(ChequesLibradosyNoCobrados);
            documentacion.Acta = common.CargaImagenFormulario(Acta);
            documentacion.UsuarioCarga = _common.TraePersona();
            documentacion.FechaSubida = DateTime.Now;
            Context.DocumentacionMensualCasinos.Update(documentacion);
            Context.SaveChanges();
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult _VerDocumento(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _Balance(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeBalance(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            var documento = Context.DocumentacionMensualCasinos.Find(Id);
            return new FileContentResult(documento.Balance, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _ConciliacionBancaria(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeConciliacionBancaria(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            var documento = Context.DocumentacionMensualCasinos.Find(Id);
            return new FileContentResult(documento.ConciliacionBancaria, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _EstadoEconomicoFinanciero(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeEstadoEconomicoFinanciero(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            var documento = Context.DocumentacionMensualCasinos.Find(Id);
            return new FileContentResult(documento.EstadoEconomicoFinanciero, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _RelacionComprobantes(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeRelacionComprobantes(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            var documento = Context.DocumentacionMensualCasinos.Find(Id);
            return new FileContentResult(documento.RelacionComprobantes, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _EstadoEjecucion(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeEstadoEjecucion(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            var documento = Context.DocumentacionMensualCasinos.Find(Id);
            return new FileContentResult(documento.EstadoEjecucion, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _LibroBanco(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeLibroBanco(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            var documento = Context.DocumentacionMensualCasinos.Find(Id);
            return new FileContentResult(documento.LibroBanco, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _Tabulado(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeTabulado(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            var documento = Context.DocumentacionMensualCasinos.Find(Id);
            return new FileContentResult(documento.Tabulado, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _IngresosProporcionales(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeIngresosProporcionales(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            var documento = Context.DocumentacionMensualCasinos.Find(Id);
            return new FileContentResult(documento.Tabulado, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _DepositosNoContabilizados(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeDepositosNoContabilizadoss(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            var documento = Context.DocumentacionMensualCasinos.Find(Id);
            return new FileContentResult(documento.DepositosNoContabilizados, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _CuentasAPagar(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeCuentasAPagar(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            var documento = Context.DocumentacionMensualCasinos.Find(Id);
            return new FileContentResult(documento.CuentasAPagar, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _ChequesLibradosyNoCobrados(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeChequesLibradosyNoCobrados(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            var documento = Context.DocumentacionMensualCasinos.Find(Id);
            return new FileContentResult(documento.ChequesLibradosyNoCobrados, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _Acta(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeActa(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            var documento = Context.DocumentacionMensualCasinos.Find(Id);
            return new FileContentResult(documento.ChequesLibradosyNoCobrados, "application/pdf");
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
            var documentacion=Context.DocumentacionMensualCasinos.Find(docu.Id);
            List<String> documentos = new List<String>();
            DocumentosSubidaDTO balancw = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, documentacion.Balance, "Balance - "+documentacion.Entidad.Nombre+" - "+documentacion.Liquidaciones.Nombre, 24, -1, null, "Balance.pdf");
            documentos.Add(balancw.Token);
            DocumentosSubidaDTO concilicacionbancaria = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, documentacion.ConciliacionBancaria, "Balance - " + documentacion.Entidad.Nombre + " - " + documentacion.Liquidaciones.Nombre, 24, -1, null, "ConciliacionBancaria.pdf");
            documentos.Add(concilicacionbancaria.Token);
            DocumentosSubidaDTO estadoeconomico = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, documentacion.EstadoEconomicoFinanciero, "Balance - " + documentacion.Entidad.Nombre + " - " + documentacion.Liquidaciones.Nombre, 24, -1, null, "EstadoEconomico.pdf");
            documentos.Add(estadoeconomico.Token);
            DocumentosSubidaDTO relacioncomprobantes = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, documentacion.RelacionComprobantes, "Balance - " + documentacion.Entidad.Nombre + " - " + documentacion.Liquidaciones.Nombre, 24, -1, null, "RelacionComprobantes.pdf");
            documentos.Add(relacioncomprobantes.Token);
            DocumentosSubidaDTO estadoejecucion = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, documentacion.EstadoEjecucion, "Balance - " + documentacion.Entidad.Nombre + " - " + documentacion.Liquidaciones.Nombre, 24, -1, null, "EstadoejEcucion.pdf");
            documentos.Add(estadoejecucion.Token);
            DocumentosSubidaDTO LibroBanco = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, documentacion.LibroBanco, "Libro Banco - " + documentacion.Entidad.Nombre + " - " + documentacion.Liquidaciones.Nombre, 24, -1, null, "LibroBanco.pdf");
            documentos.Add(LibroBanco.Token);
            DocumentosSubidaDTO Tabulado = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, documentacion.Tabulado, "Tabulado - " + documentacion.Entidad.Nombre + " - " + documentacion.Liquidaciones.Nombre, 24, -1, null, "Tabulado.pdf");
            documentos.Add(Tabulado.Token);
            DocumentosSubidaDTO IngresosProporcionales = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, documentacion.Tabulado, "Ingresos Proporcionales - " + documentacion.Entidad.Nombre + " - " + documentacion.Liquidaciones.Nombre, 24, -1, null, "IngresosProporcionales.pdf");
            documentos.Add(IngresosProporcionales.Token);
            DocumentosSubidaDTO DepositosNoContabilizados = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, documentacion.Tabulado, "Depositos No Contabilizados - " + documentacion.Entidad.Nombre + " - " + documentacion.Liquidaciones.Nombre, 24, -1, null, "DepositosNoContabilizados.pdf");
            documentos.Add(DepositosNoContabilizados.Token);
            DocumentosSubidaDTO CuentasAPagar = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, documentacion.CuentasAPagar, "Cuentas A Pagar - " + documentacion.Entidad.Nombre + " - " + documentacion.Liquidaciones.Nombre, 24, -1, null, "CuentasAPagar.pdf");
            documentos.Add(CuentasAPagar.Token);
            DocumentosSubidaDTO ChequesLibradosyNoCobrados = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, documentacion.ChequesLibradosyNoCobrados, "Cheques Librados y No Cobrados - " + documentacion.Entidad.Nombre + " - " + documentacion.Liquidaciones.Nombre, 24, -1, null, "ChequesLibradosyNoCobrados.pdf");
            documentos.Add(ChequesLibradosyNoCobrados.Token);
            DocumentosSubidaDTO Acta = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, documentacion.Acta, "Acta - " + documentacion.Entidad.Nombre + " - " + documentacion.Liquidaciones.Nombre, 24, -1, null, "Acta.pdf");
            documentos.Add(Acta.Token);
            DocumentosSubidaDTO docunuevo = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, null, "Documentacion Mensual Casinos/BBMM Correspondientes a " + documentacion.Liquidaciones.Nombre, 24, docu.FirmanteDNI, documentos);
            var firmante = Context.Personas.FirstOrDefault(x => x.DNI == docu.FirmanteDNI);
            var solicitante = _common.TraePersona();
            documentacion.Token = docunuevo.Token;
            Context.DocumentacionMensualCasinos.Update(documentacion);
            Context.SaveChanges();
            string html = "";
            html = "<br/>Estimado : " + firmante.Categoria.Abreviatura + " " + firmante.Apellido + ", " + firmante.Nombres + "<br/><br/>";
            html += "Nos Agrada Comunicarle que ha recibido en su bandeja de Firmas Un Documento segun detalle:<br/><br/>";
            html += "<b>Descripcion:</b> " + docunuevo.Descripcion + "<br/>";
            html += "<b>Solicitante:</b> " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(firmante.Email, "Solicitud de Firma - Causante: " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres, html, "");
            if (docunuevo.Status == 200)
            {
                AddPageAlerts(PageAlertType.Success, "Firma solicitada Correctamente!!!");
            }
            else
            {
                AddPageAlerts(PageAlertType.Error, docu.Mensaje);
            }
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public ActionResult _EnviaDocumentoCGE(int Id)
        {
            var descuento = Context.DocumentacionMensualCasinos.Find(Id);
            int firmas = Context.DocumentosFirmas.Count(x => x.Documento.Token == descuento.Token && x.Baja == null && x.Firmada != null);
            if (firmas < 3)
            {
                AddPageAlerts(PageAlertType.Error, "Para Enviar Solicitud de Descuentos a CGE el Mismo debe Contar con las 3 Firmas Correspondientes!!!");
                return RedirectToAction("index");
            }
            descuento.UsuarioEnvia = _common.TraePersona();
            descuento.Enviado = DateTime.Now;
            Context.DocumentacionMensualCasinos.Update(descuento);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Documentacion Mensual Casinos/BBMM Enviada a CGE Con Exito!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public ActionResult _AnulaFirmas(int Id)
        {
            var descuento = Context.DocumentacionMensualCasinos.Find(Id);
            descuento.UsuarioEnvia = null;
            descuento.Enviado = null;
            var baja = Context.DocumentosFirmas.Where(x => x.Documento.Token == descuento.Token);
            foreach (var firma in baja)
            {
                firma.Baja = DateTime.Now;
                Context.DocumentosFirmas.Update(firma);
            }
            var docu = Context.Documentos.FirstOrDefault(x => x.Token == descuento.Token);
            docu.Baja = DateTime.Now;
            Context.Documentos.Update(docu);
            descuento.Token = null;
            Context.DocumentacionMensualCasinos.Update(descuento);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Firmas y Envio CGE Anulado Con Exito!!!");
            return RedirectToAction("index");
        }

        public string Encrypt(string toEncrypt, string secretKey)
        {
            byte[] keyArray;
            byte[] toEncryptArray = UTF8Encoding.UTF8.GetBytes(toEncrypt);
            var md5Serv = System.Security.Cryptography.MD5.Create();
            keyArray = md5Serv.ComputeHash(UTF8Encoding.UTF8.GetBytes(secretKey));
            md5Serv.Dispose();
            var tdes = System.Security.Cryptography.TripleDES.Create();
            tdes.Key = keyArray;
            tdes.Mode = CipherMode.ECB;
            tdes.Padding = PaddingMode.PKCS7;
            ICryptoTransform cTransform = tdes.CreateEncryptor();
            byte[] resultArray =
              cTransform.TransformFinalBlock(toEncryptArray, 0,
              toEncryptArray.Length);
            tdes.Dispose();
            return sin_simbolos(Convert.ToBase64String(resultArray, 0, resultArray.Length));
        }
        string sin_simbolos(String cadena)
        {
            try
            {
                return Regex.Replace(cadena, @"[^a-zA-Z0-9 ñÑ]", "",
                                     RegexOptions.None, TimeSpan.FromSeconds(1.5));
            }
            catch (RegexMatchTimeoutException)
            {
                return String.Empty;
            }
        }
        public static Image resizeImage(Image imgToResize, Size size)
        {
            return (Image)(new Bitmap(imgToResize, size));
        }

        public static Image ByteaImage(byte[] byteArrayIn)
        {
            using (var ms = new MemoryStream(byteArrayIn))
            {
                return Image.FromStream(ms);
            }
        }

        public byte[] imageaByte(System.Drawing.Image imageIn)
        {
            MemoryStream ms = new MemoryStream();
            imageIn.Save(ms, System.Drawing.Imaging.ImageFormat.Gif);
            return ms.ToArray();
        }
        [ValidarPermisos]
        public IActionResult _EnviaCGE(int Id)
        {
            var documento = Context.DocumentacionMensualCasinos.Find(Id);
            documento.Enviado = DateTime.Now;
            documento.UsuarioEnvia = _common.TraePersona();
            Context.DocumentacionMensualCasinos.Update(documento);
            Context.SaveChanges();
            return RedirectToAction("index");
        }
    }
}