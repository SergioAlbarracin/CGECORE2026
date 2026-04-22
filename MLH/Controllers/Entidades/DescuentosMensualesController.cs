using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using System.IO;
using OfficeOpenXml;
using MicPersonas20.Services;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Text;
using System.Security.Cryptography;
using QRCoder;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.SqlServer.Management.Smo;

namespace MicPersonas20.Controllers
{
    public class DescuentosMensualesController : BaseController
    {
        ApiMicPersonas20 api = new ApiMicPersonas20();
        public DescuentosMensualesController(MicPersonas20Context context, SignInManager<DAL.Data.User> signInManager) : base(context, signInManager)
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
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && (x.FechaCierreFondosTerceros.Date >= DateTime.Today)).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            if (liquidacion == null)
            {
                AddPageAlerts(PageAlertType.Error, "Periodo Cerrado - Proximamente se Habilitara la Subida del Proximo Periodo!!!");
                ViewBag.PermiteAgregar = false;
            }
            else
            {
                AddPageAlerts(PageAlertType.Warning, "Cierre de Presentacion de Descuentos del Periodo: " + liquidacion.Nombre + " Fecha de Cierre: " + Convert.ToDateTime(liquidacion.FechaCierreFondosTerceros).ToString("dd/MM/yyyy").ToUpper());
            }
            Personas persona = _common.TraePersona();
            ViewBag.ConReportes = persona.Entidad.ConReportes;
            return View();
        }
        [ValidarPermisos]
        public IActionResult DescuentosMensualesDataTable()
        {
            Personas persona = _common.TraePersona();
            var agregar = Context.LiquidacionesMensuales.FirstOrDefault(x => x.FechaCierreFondosTerceros.Date >= DateTime.Today);
            if (agregar != null)
            {
                var liquidacion = Context.DescuentosMensuales.FirstOrDefault(x => x.Liquidacion.Id == agregar.Id && x.Entidad.Id == persona.Entidad.Id);
                if (liquidacion == null)
                {
                    var entidades = Context.Entidades.Where(x => x.Id == persona.Entidad.Id);
                    foreach (var entidad in entidades)
                    {
                        liquidacion = new DescuentosMensuales();
                        liquidacion.Entidad = entidad;
                        liquidacion.Liquidacion = agregar;
                        Context.DescuentosMensuales.Add(liquidacion);
                    }
                    Context.SaveChanges();
                }
            }
            var liquidacionsubida = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && (x.FechaCierreFondosTerceros.Date >= DateTime.Today)).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
                List<DescuentosMensualesDTO> liquidaciones = new List<DescuentosMensualesDTO>();
            liquidaciones = Context.DescuentosMensuales.Where(x => x.Entidad.Id == persona.Entidad.Id).Select(x => new DescuentosMensualesDTO { UsuarioAprobacion = x.UsuarioAprobacion == null ? "" : x.UsuarioAprobacion.Apellido + ", " + x.UsuarioAprobacion.Nombres, CantidadLiquidado = x.Renglones.Count(z => z.ImporteDescontado > 0), CantidadRechazado = x.Renglones.Count(z => z.ImporteRechazado > 0), CantidadRegistros = x.Renglones.Count, Estado = x.Estado(), EstadoId = x.EstadoId(), FechaCierre = x.Liquidacion.FechaCierreFondosTerceros, FechaHoraSubida = x.FechaHoraSubida == null ? "" : Convert.ToDateTime(x.FechaHoraSubida).ToString("dd/MM/yyyy"), Id = x.Id, ImporteLiquidado = x.Renglones.Sum(z => z.ImporteDescontado), ImporteRechazado = x.Renglones.Sum(z => z.ImporteRechazado), ImporteSubida = x.Renglones.Sum(z => z.ImporteCuota), LiquidacionNombre = x.Liquidacion.Nombre, UsuarioSubida = x.UsuarioSubida == null ? "" : x.UsuarioSubida.Apellido + ", " + x.UsuarioSubida.Nombres, FechaAprobacion = x.FechaHoraAprobacion == null ? "" : Convert.ToDateTime(x.FechaHoraAprobacion).ToString("dd/MM/yyyy"), FechaHabilitacion = x.Liquidacion.FechaAperturaSubida, Codigo = x.Entidad.CodigoCGE, IOSFA = x.Entidad.IOSFA, ConReportes = x.Entidad.ConReportes, Retirados = x.Entidad.Retirados, Seguros = false,Token=x.Token,BBMM=x.Entidad.BBMM,PermiteSubir=liquidacionsubida==null?false:true }).OrderByDescending(x => x.FechaHoraSubida).ToList();
            return DataTable(liquidaciones.AsQueryable());
        }
        [ValidarPermisos]
        public IActionResult _DescargaPlantilla()
        {
            if (_common.TraePersona().Entidad.BBMM==true)
            {
                return File("/Plantillas/PlantillaDescuentosBBMM20.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaDescuentosBBMM20.xlsx");
            }
            else
            {
                return File("/Plantillas/PlantillaDescuentosCasinos20.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaDescuentosCasinos20.xlsx");
            }
        }
        [ValidarPermisos]
        public IActionResult _SubeMensual(int Id)
        {
            var liquidacion = Context.DescuentosMensuales.Find(Id);
            return PartialView(liquidacion);
        }
        public IActionResult _ComprobarLegajos()
        {
            return PartialView();
        }
        [HttpPost]
        [ValidarPermisos]
        public ActionResult _ComprobarLegajos(IFormFile excel)
        {
            if (!excel.FileName.ToUpper().Contains(".XLSX"))
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar una Archivo de Excel!!!!");
                return Redirect("/");
            }
            var memoryStream = new MemoryStream();
            excel.CopyTo(memoryStream);
            List<CompruebaLegajosDTO> Tabla = new List<CompruebaLegajosDTO>();
            Negocio negocio = new Negocio();
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    var persona = Context.Personas.FirstOrDefault(x => x.DNI == Convert.ToInt64(workSheet.Cells[renglon, 1].Value));
                    if (persona != null)
                    {
                        var elemento = new CompruebaLegajosDTO();
                        elemento.Id = persona.Id;
                        elemento.DNI = persona.DNI.ToString();
                        elemento.Apellido = persona.Apellido;
                        elemento.Nombres = persona.Nombres;
                        Tabla.Add(elemento);
                    }
                }
            }
            ViewBag.Lista = Tabla.AsJson();
            return View("_TablaComprobacion", Tabla);
        }
        [HttpPost]
        [ValidarPermisos]
        public async Task<ActionResult> _SubeMensual(IFormFile excel, int id)
        {
            var liquidacion = Context.DescuentosMensuales.Find(id);
            Personas persona = _common.TraePersona();
            if (!excel.FileName.ToUpper().Contains(".XLSX"))
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar una Archivo de Excel!!!!");
                return Redirect("/");
            }
            var Renglones = Context.DescuentosMensualesRenglones.Where(x => x.Cabecera.Id == id);
            foreach (var renglon in Renglones)
            {
                var actualiza = Context.LiquidacionesRenglones.Where(x => x.DescuentoRenglon.Id == renglon.Id);
                foreach (var actualizarenglon in actualiza)
                {
                    actualizarenglon.DescuentoRenglon = null;
                    Context.LiquidacionesRenglones.Update(actualizarenglon);
                }
            }
            Context.SaveChanges();
            var SubRenglones = Context.DescuentosMensualesRenglonesSubcuentas.Where(x => x.Renglon.Cabecera.Id == id);
            Context.DescuentosMensualesRenglonesSubcuentas.RemoveRange(SubRenglones);
            Context.SaveChanges();
            Context.DescuentosMensualesRenglones.RemoveRange(Renglones);
            Context.SaveChanges();
            var memoryStream = new MemoryStream();
            excel.CopyTo(memoryStream);
            var cabecera = Context.DescuentosMensuales.Find(id);
            var estadooficio = Context.EstadosPrestamos.Find(14);
            var estadodescontando = Context.EstadosPrestamos.Find(8);
            var predescuento = Context.EstadosPrestamos.Find(16);
            var estadodofinalizado = Context.EstadosPrestamos.Find(15);
            List<DescuentosMensualesRenglones> lista = new List<DescuentosMensualesRenglones>();
            int exito = 0;
            int errores = 0;
            var conceptos = Context.ConceptosDescuentos.Where(x => x.Entidad.Id == persona.Entidad.Id);
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                int iColCnt = workSheet.Dimension.End.Column;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    if (workSheet.Cells[renglon, 1].Value!=null)
                    {
                        int DNI = 0;
                        DescuentosMensualesRenglones Renglon = new DescuentosMensualesRenglones();
                        try
                        {
                            DNI = Convert.ToInt32(workSheet.Cells[renglon, 1].Value.ToString().Replace(".", ""));
                        }
                        catch
                        {
                            Renglon.Error = "DNI Inexistente";
                            Renglon.LineaError = renglon;
                            errores += 1;
                            workSheet.Cells[renglon, 1].Value= 0;
                        }
                        var socio = new Personas();
                        try
                        {
                            if (DNI > 0)
                            {
                                socio = Context.Personas.OrderBy(x => x.Baja).FirstOrDefault(x => x.DNI == DNI && x.FechaAltaProvisoria == null && x.NOU > 0);
                            }
                        }
                        catch
                        {
                            Renglon.Error = "DNI Erroneo";
                            Renglon.LineaError = renglon;
                            errores += 1;
                            workSheet.Cells[renglon, 1].Value = 0;
                        }
                        if (socio == null)
                        {
                            Renglon.Error = "DNI Inexistente";
                            Renglon.LineaError = renglon;
                        }
                        var concepto = conceptos.FirstOrDefault(x => x.Codigo == Convert.ToInt32(workSheet.Cells[renglon, 3].Value));
                        if (concepto == null)
                        {
                            Renglon.Error = "Concepto Inexistente ";
                            Renglon.LineaError = renglon;
                            Renglon.DNIError = workSheet.Cells[renglon, 1].Value.ToString();
                            errores += 1;
                        }
                        else
                        {
                            if (concepto.Entidad.Id != liquidacion.Entidad.Id)
                            {
                                Renglon.Error = "Concepto Incorrecto ";
                                Renglon.LineaError = renglon;
                                Renglon.DNIError = workSheet.Cells[renglon, 1].Value.ToString();
                                errores += 1;
                            }
                            else
                            {
                                Renglon.ConceptoDescuento = concepto;
                            }
                            if (socio != null)
                            {
                                if (socio.Baja != null)
                                {
                                    Renglon.ObservacionesSubida = "Persona de Baja el: " + Convert.ToDateTime(socio.Baja).ToString("dd/MM/yyyy");
                                    Renglon.LineaError = renglon;
                                }
                            }
                            Renglon.Persona = socio;
                            decimal total = 0;
                            for (int columna = 4; columna < iColCnt; columna++)
                            {
                                if (workSheet.Cells[renglon, columna] != null)
                                {
                                    try
                                    {
                                        if (Convert.ToDecimal(workSheet.Cells[renglon, columna].Value) > 0)
                                        {
                                            if (workSheet.Cells[renglon, columna] == null)
                                            {
                                                workSheet.Cells[renglon, columna].Value = 0;
                                            }
                                            if (workSheet.Cells[renglon, columna].Value == null)
                                            {
                                                workSheet.Cells[renglon, columna].Value = 0;
                                            }
                                            total = total + Convert.ToDecimal(workSheet.Cells[renglon, columna].Value);
                                        }
                                    }
                                    catch
                                    {
                                        Renglon.Error = "Columna Con Valores Incorrectas en: " + renglon.ToString() + " Columna: " + columna.ToString();
                                        Renglon.LineaError = renglon;
                                        Renglon.DNIError = workSheet.Cells[renglon, 1].Value.ToString();
                                        errores += 1;
                                    }
                                }
                            }
                            if (workSheet.Cells[renglon, iColCnt] != null)
                            {
                                if (Convert.ToDecimal(workSheet.Cells[renglon, iColCnt].Value) != total)
                                {
                                    Renglon.Error = "Sumatoria de Subcodigos Incorrecta - Debe Completar Columna Total (Sin Formulas) ";
                                    Renglon.LineaError = renglon;
                                    Renglon.DNIError = workSheet.Cells[renglon, 1].Value.ToString();
                                    errores += 1;
                                }
                            }
                            else
                            {
                                Renglon.Error = "Debe Completar Columna Total ";
                                Renglon.LineaError = renglon;
                                Renglon.DNIError = workSheet.Cells[renglon, 1].Value.ToString();
                                errores += 1;
                            }
                            Renglon.ImporteCuota = total;
                            if (Renglon.Error == null)
                            {
                                for (int columna = 4; columna < iColCnt; columna++)
                                {
                                    if (workSheet.Cells[renglon, columna] != null && Convert.ToDecimal(workSheet.Cells[renglon, columna].Value) > 0)
                                    {
                                        var subcuenta = Context.SubCuentasCasinos.FirstOrDefault(x => x.Codigo == Convert.ToInt32(workSheet.Cells[1, columna].Value));
                                        if (subcuenta != null)
                                        {
                                            var subcodigo = new DescuentosMensualesRenglonesSubcuentas();
                                            if (workSheet.Cells[renglon, columna] == null)
                                            {
                                                workSheet.Cells[renglon, columna].Value = 0;
                                            }
                                            if (workSheet.Cells[renglon, columna].Value == null)
                                            {
                                                workSheet.Cells[renglon, columna].Value = 0;
                                            }
                                            subcodigo.Importe = Convert.ToDecimal(workSheet.Cells[renglon, columna].Value);
                                            subcodigo.Renglon = Renglon;
                                            subcodigo.SubcuentaCasino = subcuenta;
                                            Context.DescuentosMensualesRenglonesSubcuentas.Add(subcodigo);
                                        }
                                    }
                                }
                                exito = exito + 1;
                            }
                            else
                            {
                                Renglon.LineaError = renglon;
                                    Renglon.DNIError = workSheet.Cells[renglon, 1].Value.ToString();
                                errores += 1;
                            }
                            Renglon.Cabecera = liquidacion;
                            lista.Add(Renglon);
                        }
                    }
                }
                Context.DescuentosMensualesRenglones.AddRange(lista);
                liquidacion.FechaHoraSubida = DateTime.Now;
                liquidacion.UsuarioSubida = persona;
                liquidacion.BinarioSubida =  memoryStream.ToArray();
                Context.DescuentosMensuales.Update(liquidacion);
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Success, exito.ToString() + " Renglones Importados Con Exito. - " + errores.ToString() + " Renglones Importados Con Error.");
                return RedirectToAction("index");
            }
        }
        [ValidarPermisos]
        public IActionResult _Reporte(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _Documento(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            return new FileContentResult(common.Reporting("SolicitudDescuentosCasinos", parametros, "PDF", Context), "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _Resumen(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _VerResumen(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            return new FileContentResult(common.Reporting("ResumenSolicitudDescuentosCasinos", parametros, "PDF", Context), "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _ReporteDescontado(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _DocumentoDescontado(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            return new FileContentResult(common.Reporting("DescontadosCasinos", parametros, "PDF", Context), "application/pdf");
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
            var descuento=Context.DescuentosMensuales.Find(Id);
            string parametros = "&id=" + Id.ToString();
            var documentonuevo = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, common.Reporting("SolicitudDescuentosCasinos", parametros, "PDF", Context), "Solicitud Descuento Mensual Correspondiente a:  " + descuento.Entidad.Nombre + " - Periodo: " + descuento.Liquidacion.Nombre, 18, FirmanteDNI);
            descuento.Token = documentonuevo.Token;
            var stream = new MemoryStream();
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(descuento.Token, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);
            qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
            descuento.QRFirma = stream.ToArray();
            Context.DescuentosMensuales.Update(descuento);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Firma Solicitada Con Exito!!!");
            return RedirectToAction("index");
        }

        [ValidarPermisos]
        public ActionResult _EnviaDescuentosCGE(int Id)
        {
            var descuento = Context.DescuentosMensuales.Find(Id);
            int firmas = Context.DocumentosFirmas.Count(x => x.Documento.Token == descuento.Token && x.Baja == null && x.Firmada != null);
            if (firmas < 3)
            {
                AddPageAlerts(PageAlertType.Error, "Para Enviar Solicitud de Descuentos a CGE el Mismo debe Contar con las 3 Firmas Correspondientes!!!");
                return RedirectToAction("index");
            }
            descuento.EnviadoPor = _common.TraePersona();
            descuento.FechaHoraEnviadoCGE = DateTime.Now;
            DateTime oFec = Convert.ToDateTime(descuento.FechaHoraEnviadoCGE);
            Context.DescuentosMensuales.Update(descuento);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Subida Enviada a CGE Con Exito!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public ActionResult _AnulaFirmas(int Id)
        {
            var descuento = Context.DescuentosMensuales.Find(Id);
            descuento.EnviadoPor = null;
            descuento.FechaHoraEnviadoCGE = null;
            descuento.Token = null;
            descuento.QRFirma = null;
            descuento.AnulaFirma = DateTime.Now;
            descuento.UsuarioAnulaFirma = _common.TraePersona();
            Context.DescuentosMensuales.Update(descuento);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Firmas y Envio CGE Anulado Con Exito!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult _BajarArchivo(int Id)
        {
            var liquidacion = Context.DescuentosMensuales.Find(Id);
            liquidacion.FechaHoraBajada = DateTime.Now;
            Context.DescuentosMensuales.Update(liquidacion);
            Context.SaveChanges();
            Personas persona = _common.TraePersona();
            var descuentos = Context.DescuentosMensualesRenglones.Where(x => x.Cabecera.Id == Id && x.Error == null).OrderBy(x => x.ConceptoDescuento.Codigo).ThenBy(x => x.ConceptoDescuento.SubCodigo).ThenBy(x => x.Prestamo.Persona.Apellido).ThenBy(x => x.Prestamo.Persona.Nombres);
            if (descuentos.Count() == 0)
            {
                AddPageAlerts(PageAlertType.Error, "Sin Datos Para Descargar");
                return null;
            }
            var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/Plantillas/PlantillaDescontado.xlsx"));
            int renglon = 2;
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                foreach (var descuento in descuentos)
                {
                    workSheet.SetValue(renglon, 1, descuento.Cabecera.Liquidacion.Periodo);
                    workSheet.Cells[renglon, 2].Value = descuento.ConceptoDescuento.Codigo;
                    workSheet.Cells[renglon, 3].Value = descuento.ConceptoDescuento.SubCodigo;
                    workSheet.Cells[renglon, 5].Value = descuento.Persona.DNI;
                    workSheet.Cells[renglon, 6].Value = descuento.Persona.NOU;
                    workSheet.Cells[renglon, 7].Value = descuento.Persona.Apellido;
                    workSheet.Cells[renglon, 8].Value = descuento.Persona.Nombres;
                    workSheet.Cells[renglon, 9].Value = descuento.ImporteDescontado;
                    workSheet.Cells[renglon, 10].Value = descuento.ImporteRechazado;
                    workSheet.Cells[renglon, 11].Value = descuento.ImporteCuota;
                    workSheet.Cells[renglon, 12].Value = descuento.ObservacionesDescuento;
                    renglon = renglon + 1;
                }
                return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Descontado.xlsx");
            }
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
        public IActionResult _BajarPadron(int Id)
        {
            BaseDataAccess db = new BaseDataAccess();
            var liquidacion = Context.DescuentosMensuales.Find(Id);
            var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/Plantillas/PlantillaPadron20.xlsx"));
            var vigentes = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Liquidacion.Id).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres);
            int renglon = 2;
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                foreach (var vigente in vigentes)
                {
                    workSheet.Cells[renglon, 1].Value = vigente.Persona.DNI;
                    workSheet.Cells[renglon, 2].Value = vigente.Persona.Apellido;
                    workSheet.Cells[renglon, 3].Value = vigente.Persona.Nombres;
                    workSheet.Cells[renglon, 4].Value = vigente.Persona.NOU;
                    workSheet.Cells[renglon, 5].Value = vigente.Persona.NumeroAfiliado;
                    workSheet.Cells[renglon, 6].Value = vigente.Unidad.Codigo;
                    workSheet.Cells[renglon, 7].Value = vigente.Unidad.Nombre;
                    workSheet.Cells[renglon, 8].Value = vigente.Categoria.Abreviatura;
                    if (vigente.Persona.TipoBaja != null)
                    {
                        workSheet.Cells[renglon, 9].Value = vigente.Persona.TipoBaja.Nombre;
                    }
                    workSheet.Cells[renglon, 10].Value = vigente.Persona.FechaNacimiento;
                    if (vigente.Persona.Baja != null)
                    {
                        workSheet.Cells[renglon, 11].Value = vigente.Persona.Baja;
                    }
                    if (vigente.Persona.BajaReal != null)
                    {
                        workSheet.Cells[renglon, 12].Value = vigente.Persona.BajaReal;
                    }
                    renglon = renglon + 1;
                }
                return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Padron.xlsx");
            }
        }
    }
}