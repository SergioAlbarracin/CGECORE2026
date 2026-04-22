using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Authorization;
using DAL.Models;
using System.IO;
using DAL.Data;
using Commons.Identity.Services;
using MicPersonas20.Services;
using System.Text.Encodings.Web;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using Twilio.TwiML.Voice;
using Microsoft.CodeAnalysis.Operations;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using System.Web;
using System.Net;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MicPersonas20.Controllers
{
    [Route("api/[controller]")]

    public class IntranetEA : Controller
    {
        MicPersonas20Service servicioEA = new MicPersonas20Service();
        private readonly UserService<DAL.Data.User> _userManager;
        public MicPersonas20Context Context;

        public IntranetEA(MicPersonas20Context context, UserService<DAL.Data.User> userManager)
        {
            Context = context;
            _userManager = userManager;
        }

        [HttpPost]
        [Route("Login")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MLoginDTO> Login([FromBody] MLoginDTO Login)
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == Login.DNI && x.FechaAltaProvisoria == null);
            if (persona == null)
            {
                Login.Status = 500;
                Login.Mensaje = "DNI o Password Incorrectos";
                return Login;
            }
            Login.Apellido = persona.Apellido;
            Login.Nombres = persona.Nombres;
            Login.Status = 200;
            if (persona.TipoLogin.Id == 1)
            {
                var IntranetAPI = new ApiEA();
                ApiEA.UATModel uatAPI = IntranetAPI.LoginApiEA(Login.DNI.ToString(), Login.Password, 1);
                if (uatAPI.status == 200)
                {
                    Login.UAT = uatAPI.UAT;
                }
                else
                {
                    if (persona.Password != Login.Password)
                    {
                        persona.Password = Login.Password;
                    }
                    Login.Status = 500;
                    Login.Mensaje = "DNI o Password Incorrectos";
                    return Login;
                }
            }
            else
            {
                if (persona.Password == Login.Password)
                {
                    Login.UAT = common.Encrypt(DateTime.Now.ToString("ffffssmmHHddMMyyyy") + persona.Id.ToString(), "MicPersonas20");
                }
                else
                {
                    Login.Status = 500;
                    Login.Mensaje = "DNI o Password Incorrectos";
                    return Login;
                }
            }
            Login.Unidad = persona.Unidad.Nombre;
            Login.Categoria = persona.Categoria.Abreviatura.Trim();
            if (persona.Foto == null)
            {
                Login.Foto = System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/images/sinfoto.jpg");
            }
            else
            {
                Login.Foto = persona.Foto;
            }
            Login.Mail = persona.Email;
            Login.Celular = persona.Celular;
            Context.Personas.Update(persona);
            UAT uat = new UAT();
            uat.Persona = persona;
            uat.Token = Login.UAT;
            uat.IPAddress = HttpContext.Connection.RemoteIpAddress.MapToIPv4().ToString();
            uat.FechaHora = DateTime.Now;
            var user = await _userManager.FindByEmailAsync(persona.DNI.ToString());
            uat.TokenPersona = user.Id;
            uat.FechaHora = DateTime.Now;
            Context.UAT.Add(uat);
            Context.SaveChanges();
            return Login;
        }
        [HttpPost]
        [Route("TraeDatosUsuario")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MTraeDatosUsuarioDTO> TraeDatosUsuario([FromBody] MTraeDatosUsuarioDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var persona = Uat.Persona;
            uat.Apellido = persona.Apellido;
            uat.Nombres = persona.Nombres;
            uat.Status = 200;
            uat.CodigoUnidad = persona.Unidad.Codigo;
            uat.Unidad = persona.Unidad.Nombre;
            uat.Categoria = persona.Categoria.Abreviatura;
            if (persona.Foto == null)
            {
                uat.Foto = System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/images/sinfoto.jpg");
            }
            else
            {
                uat.Foto = persona.Foto;
            }
            uat.Mail = persona.Email;
            uat.Celular = persona.Celular;
            uat.DeviceId = persona.Device;
            return uat;
        }

        [HttpPost]
        [Route("ActualizaDatosPersona")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MActualizaDatosPersonaDTO> ActualizaDatosPersona([FromBody] MActualizaDatosPersonaDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            if (uat.Password1 != null & uat.Password1 != uat.Password2)
            {
                uat.Status = 500;
                uat.Mensaje = "Passwords deben Coincidir";
                return uat;
            }
            uat.Status = 200;
            uat.Mensaje = "Datos Actualizados Correctamente!!!";
            var persona = Uat.Persona;
            persona.Celular = uat.Celular;
            persona.Email = uat.Mail;
            if (uat.Password1 != null)
            {
                persona.Password = uat.Password1;
                if (persona.TipoLogin.Id == 1)
                {
                    var IntranetAPI = new ApiEA();
                    var resultado = IntranetAPI.ChangePassApiEA(persona.DNI.ToString(), uat.Password1);
                    if (resultado.Status == 500)
                    {
                        uat.Status = 500;
                        uat.Mensaje = "Error de EMGE: " + resultado.Mensaje;
                        return uat;
                    }
                }
                var user = await _userManager.FindByEmailAsync(persona.DNI.ToString());
                var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                var result = await _userManager.ResetPasswordAsync(user, code, uat.Password1);
            }
            Context.Personas.Update(persona);
            Context.SaveChanges();
            return uat;
        }
        [HttpPost]
        [Route("ActualizaFoto")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MActualizaFotoDTO> ActualizaFoto([FromBody] MActualizaFotoDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            if (uat.Foto == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Debe Enviar Foto";
                return uat;
            }
            uat.Status = 200;
            uat.Mensaje = "Foto Actualizada Correctamente!!!";
            var persona = Uat.Persona;
            persona.Foto = uat.Foto;
            Context.Personas.Update(persona);
            Context.SaveChanges();
            return uat;
        }

        [HttpPost]
        [Route("TraeLiquidaciones")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MLiquidacionesDTO TraeLiquidaciones([FromBody] MLiquidacionesDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var liquidaciones = Context.LiquidacionesPersonas.Where(x => x.Persona.Id == Uat.Persona.Id && x.Bloqueado == false && x.Liquidacion.FechaEmisionRecibo != null).OrderByDescending(x => x.Liquidacion.FechaEmisionRecibo).Select(x => new MLiquidaciones { FechaEmisionRecibo = x.Liquidacion.FechaEmisionRecibo, Nombre = x.Liquidacion.Nombre, Id = x.Id, Token = x.Token, TomoConocimiento = x.Certificado == null ? false : true }).ToList();
            if (liquidaciones.Count > 0)
            {
                uat.Liquidaciones = liquidaciones;
            }
            return uat;
        }

        [HttpPost]
        [Route("TraeLiquidacionesRenglones")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MLiquidacionesRenglonesDTO TraeLiquidacionesRenglones([FromBody] MLiquidacionesRenglonesDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == Uat.Id).OrderBy(x => x.Concepto.Codigo).ThenBy(x => x.Concepto.SubCodigo).Select(x => new MLiquidacionesRenglones { Codigo = x.Concepto.Codigo.ToString() + x.Concepto.SubCodigo, Nombre = x.Concepto.Nombre, Haberes = x.Concepto.Tipo.ColumnaHaberes == true ? x.Importe : 0, Descuentos = x.Concepto.Tipo.ColumnaDescuentos == true ? x.Importe : 0 }).ToList();
            if (renglones.Count > 0)
            {
                uat.Renglones = renglones;
            }
            return uat;
        }

        [HttpPost]
        [Route("TraeRecibo")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MReciboDTO TraeRecibo([FromBody] MReciboDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var liquidacionpersona = Context.LiquidacionesPersonas.Find(uat.LiquidacionId);
            if (liquidacionpersona == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Liquidacion Invalida";
                return uat;
            }
            liquidacionpersona.UltimaConsulta = DateTime.Now;
            Context.LiquidacionesPersonas.Update(liquidacionpersona);
            Context.SaveChanges();
            string parametros = "&token=" + Uat.TokenPersona;
            parametros += "&id=" + uat.LiquidacionId.ToString();
            parametros += "&convenio=false";
            parametros += "&Provisorio=0";
            uat.Recibo = common.Reporting("RecibosHaberesPersona", parametros, "PDF", Context);
            return uat;
        }
        [Route("TraeReciboURL")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public IActionResult TraeReciboURL(string uat, Int64 LiquidacionId)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat);
            if (Uat == null)
            {
                return null;
            }
            var liquidacionpersona = Context.LiquidacionesPersonas.Find(LiquidacionId);
            liquidacionpersona.UltimaConsulta = DateTime.Now;
            Context.LiquidacionesPersonas.Update(liquidacionpersona);
            Context.SaveChanges();
            string parametros = "&token=" + Uat.TokenPersona;
            parametros += "&id=" + LiquidacionId.ToString();
            parametros += "&convenio=false";
            parametros += "&Provisorio=0";
            return File(common.Reporting("RecibosHaberesPersona", parametros, "PDF", Context), "application/pdf", "x.pdf");
        }

        [HttpPost]
        [Route("TraeReciboPDF")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MReciboDTO TraeReciboPDF([FromBody] MReciboDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var liquidacionpersona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Token == uat.Token);
            liquidacionpersona.UltimaConsulta = DateTime.Now;
            Context.LiquidacionesPersonas.Update(liquidacionpersona);
            Context.SaveChanges();
            string parametros = "&token=" + uat.UAT;
            parametros += "&id=" + liquidacionpersona.Id.ToString();
            parametros += "&convenio=false";
            parametros += "&Provisorio=0";
            uat.Recibo = common.Reporting("RecibosHaberesPersona", parametros, "PDF", Context);
            return uat;
        }

        [HttpPost]
        [Route("TomaConocimiento")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTomaConocimientoDTO TomaConocimiento([FromBody] MTomaConocimientoDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            uat.Mensaje = "Se Tomo Correctamente Conocimiento de este Recibo!!!";
            var liquidacionpersona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Id == uat.Id);
            liquidacionpersona.Certificado = DateTime.Now;
            liquidacionpersona.IpCertificado = HttpContext.Connection.RemoteIpAddress.ToString();
            Context.LiquidacionesPersonas.Update(liquidacionpersona);
            Context.SaveChanges();
            return uat;
        }
        [HttpPost]
        [Route("TraeAccesos")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MAccesosDTO TraeAccesos([FromBody] MAccesosDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var accesos = Context.Accesos.Where(x => x.Persona.Id == Uat.Persona.Id).OrderByDescending(x => x.FechaHora).Select(x => new MAccesos { FechaHora = x.FechaHora, Id = x.Id, Puesto = x.Puesto.Nombre, Tipo = x.Estado() }).ToList();
            if (accesos.Count > 0)
            {
                uat.Accesos = accesos;
            }
            return uat;
        }
        [HttpPost]
        [Route("TraeAfip")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MAfipDTO TraeAfip([FromBody] MAfipDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            AFIPService servicio = new AFIPService(Context);
            var afip = servicio.TraeEventosAFIP(Uat.Persona.DNI.ToString(), "false").Where(x => x.ConBinario == true).OrderByDescending(x => x.Fecha).Select(x => new MAfip { Id = x.Id, Descripcion = x.Nombre, FechaHora = x.Fecha, Tipo = x.Tipo }).ToList();
            if (afip.Count > 0)
            {
                uat.Afip = afip;
            }
            return uat;
        }

        [HttpPost]
        [Route("GrabaAcceso")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MGrabaAccesoDTO GrabaAcceso([FromBody] MGrabaAccesoDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            if (Uat.Persona.Device != Uat.Persona.DeviceEnrolado)
            {
                uat.Status = 500;
                uat.Mensaje = "Dispositivo No Enrolado";
                return uat;
            }
            uat.Status = 200;
            var puesto = Context.PuestosCodigos.FirstOrDefault(x => x.HashQR == uat.Token);
            if (puesto == null)
            {
                uat.Status = 500;
                uat.Mensaje = "QR Invalido";
                return uat;
            }
            if (puesto.ValidoHasta < DateTime.Now)
            {
                uat.Status = 500;
                uat.Mensaje = "QR Vencido";
                return uat;
            }
            if (puesto.Puesto.Unidad.Id != Uat.Persona.Unidad.Id)
            {
                uat.Status = 500;
                uat.Mensaje = "Puesto No Perteneciente a Su Unidad";
                return uat;
            }
            uat.Status = 200;
            uat.Mensaje = "Acceso Registrado Correctamente";
            Accesos acceso = new Accesos();
            acceso.Persona = Uat.Persona;
            acceso.Coordenadas = uat.Coordenadas;
            acceso.FechaHora = DateTime.Now;
            acceso.Puesto = puesto.Puesto;
            double latitudpuesto = Convert.ToDouble(puesto.Puesto.Coordenadas.Split(" ")[0]);
            double latitudacceso = Convert.ToDouble(uat.Coordenadas.Split(" ")[0]);
            double longitudpuesto = Convert.ToDouble(puesto.Puesto.Coordenadas.Split(" ")[1]);
            double longitudacceso = Convert.ToDouble(uat.Coordenadas.Split(" ")[1]);
            if (Math.Abs(latitudpuesto - longitudpuesto) < 0.01)
            {
                acceso.ValidadoPorGPS = true;
            }
            else
            {
                acceso.ValidadoPorGPS = false;
            }
            Context.Accesos.Add(acceso);
            Context.SaveChanges();
            return uat;
        }

        [HttpPost]
        [Route("TraeMisDocumentos")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraeDocumentosDTO TraeMisDocumentos([FromBody] MTraeDocumentosDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var documentos = Context.Documentos.Where(x => x.Origen.Id == Uat.Persona.Id).OrderByDescending(x => x.FechaHoraOrigen).Select(x => new MDocumentos { Fecha = x.FechaHoraOrigen, Descripcion = x.Descripcion, Id = x.Id, Tipo = x.TipoDocumento.Nombre, Firmado = x.Firmas.Last().Firmada }).ToList();
            if (documentos.Count > 0)
            {
                uat.Documentos = documentos;
            }
            return uat;
        }
        [HttpPost]
        [Route("TraeDocumento")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MDocumentoDTO TraeDocumento([FromBody] MDocumentoDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var documento = Context.Documentos.FirstOrDefault(x => x.Token == uat.Token);
            if (documento == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Documento Inexistente";
                uat.Mensaje = uat.Token;
                return uat;
            }
            uat.Binario = documento.Documento;
            uat.Descripcion = documento.Descripcion;
            uat.Fecha = documento.FechaHoraOrigen;
            uat.Firmado = documento.Firmas.Last().Firmada;
            uat.Tipo = documento.TipoDocumento.Nombre;
            return uat;
        }
        [HttpPost]
        [Route("FirmaDocumento")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MFirmaDocumentoDTO FirmaDocumento([FromBody] MFirmaDocumentoDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            ApiIntranetEA api = new ApiIntranetEA();
            FirmarDTO firma = api.FirmaDocumentoEA(uat.UAT, uat.TokenDocumento);
            if (firma.Status == 200)
            {
                uat.Status = 200;
                uat.Mensaje = "Documento Firmado Correctamente!!!";
                var firmante = Context.Personas.FirstOrDefault(x => x.DNI == Uat.Persona.DNI);
                var solicitante = Context.Personas.FirstOrDefault(x => x.DNI == Convert.ToInt32(firma.SolicitanteDNI));
                string html = "";
                html = "<br/>Estimado : " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres + "<br/><br/>";
                html += "Nos Agrada Comunicarle que su documento fue firmado Correctamente segun detalle:<br/><br/>";
                html += "<b>Descripcion:</b> " + firma.Descripcion + "<br/>";
                html += "<b>Firmante:</b> " + firmante.Categoria.Abreviatura + " " + firmante.Apellido + ", " + firmante.Nombres + "<br/><br/>";
                html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
                common.EnviarMail(firmante.Email, "Documento Firmado Correctamente  - Firmante: " + firmante.Categoria.Abreviatura + " " + firmante.Apellido + ", " + firmante.Nombres, html, "");
                if (firmante.Device != null)
                {
                    common.EnviaPush(firmante.Device, "Documento Firmado Correctamente", "Su Documento: " + firma.Descripcion + " Fue Firmado Correctamente por: " + firmante.Categoria.Abreviatura + " " + firmante.Apellido + ", " + firmante.Nombres);
                }
            }
            else
            {
                uat.Status = 500;
                uat.Mensaje = firma.Mensaje;
            }
            return uat;
        }
        [HttpPost]
        [Route("TraeMisFirmas")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraeMisFirmasDTO TraeMisFirmas([FromBody] MTraeMisFirmasDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var firmas = Context.DocumentosFirmas.Where(x => x.Firmante.Id == Uat.Persona.Id && (uat.EstadoSolicitado == 0 || (uat.EstadoSolicitado == 1 && x.Firmada == null) || (uat.EstadoSolicitado == 2 && x.Firmada != null))).OrderByDescending(x => x.Solicitada).Select(x => new MMisFirmas { TokenDocumento = x.Documento.Token, Fecha = x.Solicitada, Descripcion = x.Documento.Descripcion, Id = x.Documento.Id, Tipo = x.Documento.TipoDocumento.Nombre, FechaFirmado = x.Firmada, Solicitante = x.SolicitaFirma.Categoria.Abreviatura + " " + x.SolicitaFirma.Apellido + ", " + x.SolicitaFirma.Nombres, Firmado = x.Firmada == null ? false : true }).ToList();
            if (firmas.Count > 0)
            {
                uat.MisFirmas = firmas;
            }
            else
            {
                MMisFirmas sinfirma = new MMisFirmas();
                sinfirma.Solicitante = "";
                sinfirma.Tipo = "Sin Firmas Pendientes";
                sinfirma.Descripcion = "";
                sinfirma.Id = 0;
                List<MMisFirmas> lista = new List<MMisFirmas>();
                lista.Add(sinfirma);
                uat.MisFirmas = lista;
            }
            return uat;
        }
        [HttpPost]
        [Route("TraeNovedades")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraeNovedadesDTO TraeNovedades([FromBody] MTraeNovedadesDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var novedades = Context.Novedades.OrderByDescending(x => x.FechaHora).Select(x => new MNovedad { Fecha = x.FechaHora, Texto = x.Texto, Id = x.Id, Titulo = x.Titulo, Imagen = x.Imagen }).ToList();
            if (novedades.Count > 0)
            {
                uat.Novedades = novedades;
            }
            uat.Status = 200;
            return uat;
        }

        [Route("TraePDFAFIP")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public IActionResult TraePDFAFIP(string uat, int id, int tipo)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat);
            if (Uat == null)
            {
                return null;
            }
            AFIPService servicio = new AFIPService(Context);
            if (tipo == 1)
            {
                return File(Convert.FromBase64String(servicio.Trae572(id)), "application/pdf");
            }
            else
            {
                string parametros = "&id=" + id.ToString();
                return File(common.Reporting("hab_formulario_ganancias_2020", parametros, "PDF", Context), "application/pdf");
            }
        }

        [Route("TraeBinarioAFIP")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraeBinarioAFIPDTO TraeBinarioAFIP([FromBody] MTraeBinarioAFIPDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            AFIPService servicio = new AFIPService(Context);
            if (uat.Tipo == 1)
            {
                uat.Binario = Convert.FromBase64String(servicio.Trae572(uat.Id));
            }
            else
            {
                string parametros = "&id=" + uat.Id.ToString();
                uat.Binario = common.Reporting("hab_formulario_ganancias_2020", parametros, "PDF", Context);
            }
            uat.Status = 200;
            return uat;
        }
        [HttpGet]

        [Route("Trae_Datos_Persona")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public List<TraePersona> Trae_Datos_Persona(string uat, Int64 dni, string apellido, string nombres)
        {
            var ValidaUAT = servicioEA.ValidaApiEA(uat);
            var lista = new List<TraePersona>();
            var per = new TraePersona();
            if (ValidaUAT.status == 500)
            {
                per.Mensaje = ValidaUAT.mensaje;
                per.Estado = ValidaUAT.status;
                lista.Add(per);
                return lista;
            }
            int cantidad = Context.BuscaPersonas.Count(x => x.Persona.DNI == ValidaUAT.DNI && x.Fecha.Date == DateTime.Today);
            if (cantidad >= 10)
            {
                per.Mensaje = "Excedio La Cantidad De Consultas Diarias!!!";
                per.Estado = 500;
                lista.Add(per);
                return lista;
            }
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == ValidaUAT.DNI);
            if (persona.GradoAbreviatura == "SMPROF" || persona.GradoAbreviatura == "VP")
            {
                per.Mensaje = "Busqueda No Autorizada Para Su Jerarquia!!!";
                per.Estado = 500;
                lista.Add(per);
                return lista;
            }
            BuscaPersonas busca = new BuscaPersonas();
            busca.ApellidoBuscado = apellido;
            busca.DNIBuscado = persona.DNI;
            busca.Fecha = DateTime.Now;
            busca.NombreBuscado = nombres;
            busca.Persona = persona;
            Context.BuscaPersonas.Add(busca);
            Context.SaveChanges();
            lista = servicioEA.TraeDatosPersona(dni, apellido, nombres);
            if (lista.Count == 0)
            {
                per.Mensaje = "Sin Resultados Coincidentes";
                per.Estado = 200;
                lista.Add(per);
                return lista;
            }
            else
            {
                lista[0].Mensaje = "Consulta Correcta";
                lista[0].Estado = 200;
            }
            return lista;
        }

        [HttpPost]
        [Route("Trae_Datos_Login")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public TraePersona Trae_Datos_Login([FromBody] TraePersona persona)
        {
            var ValidaUAT = servicioEA.ValidaApiEA(persona.UAT);
            var per = new TraePersona();
            if (ValidaUAT.status == 500)
            {
                per.Mensaje = ValidaUAT.mensaje;
                per.Estado = ValidaUAT.status;
                return per;
            }
            List<TraePersona> lista = new List<TraePersona>();
            lista = servicioEA.TraeDatosPersona(persona.DNI, "", "");
            if (lista.Count == 0)
            {
                per.Mensaje = "Sin Resultados Coincidentes";
                per.Estado = 200;
                return per;
            }
            else
            {
                per = lista[0];
                per.Mensaje = "Consulta Correcta";
                per.Estado = 200;
            }
            return per;
        }
        [HttpPost]
        [Route("Trae_Datos_Login_CGE")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public TraePersona Trae_Datos_Login_CGE([FromBody] TraePersona persona)
        {
            var ValidaUAT = Context.UAT.FirstOrDefault(x => x.Token == persona.UAT);
            var per = new TraePersona();
            if (ValidaUAT == null)
            {
                per.Mensaje = "UAT Invalida";
                per.Estado = 500;
                return per;
            }
            List<TraePersona> lista = new List<TraePersona>();
            lista = servicioEA.TraeDatosPersona(persona.DNI, "", "");
            if (lista.Count == 0)
            {
                per.Mensaje = "Sin Resultados Coincidentes";
                per.Estado = 200;
                return per;
            }
            else
            {
                per = lista[0];
                per.Mensaje = "Consulta Correcta";
                per.Estado = 200;
            }
            return per;
        }

        [Route("Lista_Liquidaciones")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public IEnumerable<Liquidaciones> Lista_Liquidaciones(string uat)
        {
            var ValidaUAT = servicioEA.ValidaApiEA(uat);
            if (ValidaUAT.status == 500)
            {
                var liq = new List<Liquidaciones>();
                Liquidaciones li1 = new Liquidaciones();
                li1.Descripcion = uat;
                li1.Estado = ValidaUAT.mensaje;
                liq.Add(li1);
                return liq;
            }
            var liquidaciones = servicioEA.TraeLiquidaciones(ValidaUAT.Id);
            return liquidaciones;
        }

        [Route("Trae_Recibos")]
        [EnableCors("CorsPolicy")]
        public async Task<ActionResult> Trae_Recibos(string uat, int liq_id)
        {
            var ValidaUAT = servicioEA.ValidaApiEA(uat);
            if (ValidaUAT.status == 500)
            {
                return null;
            }
            var user = await _userManager.FindByEmailAsync(ValidaUAT.DNI.ToString());
            string parametros = "&token=" + user.Id;
            parametros += "&liq_id=" + Convert.ToString(liq_id);
            byte[] pdf = common.Reporting("shw_recibo_haberes_persona", parametros, "PDF", Context);
            return File(pdf, "application/pdf");
        }
        [Route("Trae_Cabecera_Recibo")]
        [EnableCors("CorsPolicy")]
        public Cabecera_Recibo Trae_Cabecera_Recibo(string uat, int liq_id)
        {
            var ValidaUAT = servicioEA.ValidaApiEA(uat);
            if (ValidaUAT.status == 500)
            {
                return null;
            }
            var cabecera = servicioEA.TraeCabeceraRecibo(ValidaUAT.Id, liq_id);
            return cabecera;
        }
        [Route("Trae_Renglones_Recibo")]
        [EnableCors("CorsPolicy")]
        public IEnumerable<Renglon_Recibo> Trae_Renglones_Recibo(string uat, int liq_id)
        {
            var ValidaUAT = servicioEA.ValidaApiEA(uat);
            if (ValidaUAT.status == 500)
            {
                return null;
            }
            var renglones = servicioEA.TraeRenglonesRecibo(ValidaUAT.Id, liq_id);
            return renglones;
        }

        [HttpGet]
        [Route("UltimoVideoYoutube")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<IActionResult> UltimoVideoYoutubeAsync()
        {
            HttpClient client = new HttpClient();
            var response = await client.GetAsync("https://www.youtube.com/feeds/videos.xml?channel_id=UC26-8MfW_FZxAoEI-J3RMeQ");
            var pageContents = await response.Content.ReadAsStringAsync();
            var texto = new StringReader(pageContents);
            string linea = "";
            while (!linea.ToUpper().Contains("WATCH"))
            {
                linea = texto.ReadLine();
            }
            string[] direcciones = linea.Split("\"");
            string direccion = direcciones[3];
            return Redirect(direccion);
        }
        [HttpPost]
        [Route("TraePrestamos")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraeMisPrestamosDTO TraePrestamos([FromBody] MTraeMisPrestamosDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var prestamos = Context.Prestamos.Where(x => x.Anulado==null && x.Persona.Id == Uat.Persona.Id && x.Entidad.PorcentajeDisponible > 0).OrderByDescending(x => x.FechaHora).Select(x => new MPrestamos { Id = x.Id, CuotasAprobadas = x.CuotasAprobadas, MontoAprobado = x.MontoAprobado, Entidad = x.Entidad.Nombre, Estado = x.EstadoActual.Nombre, Montosolicitado = x.MontoDeseado, Tipo = x.Tipo.Nombre, Anulado = x.Anulado == null ? false : true }).ToList();
            if (prestamos.Count > 0)
            {
                uat.Prestamos = prestamos;
            }
            return uat;
        }

        [HttpPost]
        [Route("RecuperaPassword")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MRecuperaPasswordDTO> RecuperaPassword([FromBody] MRecuperaPasswordDTO uat)
        {
            Personas persona = new Personas();
            try
            {
                persona = Context.Personas.FirstOrDefault(x => x.DNI == uat.DNI && x.Email != null);
            }
            catch
            {
                uat.Status = 500;
                uat.Mensaje = "Persona Sin Correo Declarado";
                return uat;
            }
            if (persona == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona Inexistente";
                return uat;
            }
            var user = await _userManager.FindByEmailAsync(persona.DNI.ToString());
            if (user == null)
            {
                var newuser = new DAL.Data.User() { UserName = persona.DNI.ToString(), Email = persona.DNI.ToString() };
                var result1 = await _userManager.CreateAsync(newuser, "sinclave2020");
                persona.EnMicPersonas20 = true;
                persona.Password = "sinclave2020";
                Context.Personas.Update(persona);
                Context.SaveChanges();
                user = await _userManager.FindByEmailAsync(persona.DNI.ToString());
            }
            var code = await _userManager.GeneratePasswordResetTokenAsync(user);
            string sHTML = "";
            string asteriscos = "***********************************************************************";
            string[] correoinicial = persona.Email.Split("@");

            if (correoinicial.Length < 2)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona Sin Correo Declarado";
                return uat;
            }
            sHTML += $"Estimado: {persona.Apellido},{persona.Nombres}, para Poder Recuperar Su Contraseña <a href = 'https://haberes20.cge.mil.ar/Identity/Account/ResetPassword?code=" + code + "'> Haga Click Aqui</a>.";
            common.EnviarMail(persona.Email, "Ejercito Argentino - Contaduria General - Haberes 2.0 - Recuperacion de Contraseña", sHTML, "");
            uat.Status = 200;
            uat.Mensaje = "Para Recuperar su Contrasena Se Ha Enviado un Correo a la Casilla: " + persona.Email.Substring(0, 2) + asteriscos.Substring(0, correoinicial[0].Length - 2) + "@" + correoinicial[1] + " En el Caso de No Verlo en Bandeja De Entrada, revise su Correo No Deseado o SPAM";
            return uat;
        }
        [HttpPost]
        [Route("TraeMisNotificaciones")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraeNotificacionesDTO TraeMisNotificaciones([FromBody] MTraeNotificacionesDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            uat.Mensaje = "Visto Grabado Correctamente";
            var notificaciones = Context.Avisos.Where(x => x.SoloMensaje == false && (x.Perfil == null || Context.PerfilesPersonas.Any(z => z.Persona.Id == Uat.Persona.Id && z.Perfil.Id == x.Perfil.Id))).OrderByDescending(x => x.Fecha).Select(x => new MNotificaciones { Fecha = x.Fecha, Descripcion = x.Texto, Id = x.Id, Titulo = x.Titulo, TomaConocimiento = false }).ToList();
            var conocimiento = Context.AvisosVisto.Where(x => x.Persona.Id == Uat.Persona.Id && x.TomaConocimiento != null);
            if (notificaciones.Count > 0)
            {
                for (int x = 0; x < notificaciones.Count; x = x + 1)
                {
                    var tomo = conocimiento.FirstOrDefault(z => z.Aviso.Id == notificaciones[x].Id);
                    if (tomo != null)
                    {
                        notificaciones[x].TomaConocimiento = true;
                    }
                }
                uat.Notificaciones = notificaciones;
            }
            return uat;
        }
        [HttpPost]
        [Route("GrabaVistoAviso")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MGrabaAvisoVisto GrabaVistoAviso([FromBody] MGrabaAvisoVisto uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            uat.Mensaje = "Visto Grabado Correctamente";
            var visto = Context.AvisosVisto.FirstOrDefault(x => x.Aviso.Id == uat.AvisoId && x.Persona.Id == Uat.Persona.Id);
            if (visto == null)
            {
                var avisovisto = new AvisosVisto();
                avisovisto.Persona = Uat.Persona;
                avisovisto.Fecha = DateTime.Now;
                avisovisto.Aviso = Context.Avisos.Find(uat.AvisoId);
                Context.AvisosVisto.Add(avisovisto);
                Context.SaveChanges();
            }
            return uat;
        }
        [HttpPost]
        [Route("GrabaConocimientoAviso")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MGrabaAvisoVisto GrabaConocimientoAviso([FromBody] MGrabaAvisoVisto uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            uat.Mensaje = "Tomo Conocimiento Correctamente";
            var visto = Context.AvisosVisto.FirstOrDefault(x => x.Aviso.Id == uat.AvisoId && x.Persona.Id == Uat.Persona.Id);
            if (visto != null)
            {
                visto.TomaConocimiento = DateTime.Now;
                Context.AvisosVisto.Update(visto);
                Context.SaveChanges();
            }
            return uat;
        }
        [HttpPost]
        [Route("LiquidaHaberes")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MLiquidaHaberes LiquidaHaberes([FromBody] MLiquidaHaberes uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            LiquidaHaberesService haberes = new LiquidaHaberesService(Context);
            haberes.LiquidaHaberes(uat.LiquidacionId, 0, uat.Desde, uat.Hasta);
            uat.Status = 200;
            uat.Mensaje = "Rango Liquidado Correctamente";
            return uat;
        }

        [HttpPost]
        [Route("LiquidaGanancias")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MLiquidaGanancias LiquidaGanancias([FromBody] MLiquidaGanancias uat, List<string> cuil)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            LiquidaHaberesService haberes = new LiquidaHaberesService(Context);
            try
            {
                haberes.LiquidaGanancias(uat.LiquidacionId, cuil);
                uat.Status = 200;
                uat.Mensaje = "Rango Liquidado Correctamente";
            }
            catch (FormatException e)
            {
                uat.Status = 500;
                uat.Mensaje = e.Message;
            }
            return uat;
        }


        [HttpPost]
        [Route("CargaPersonas")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MLiquidaHaberes CargaPersonas([FromBody] MLiquidaHaberes uat)
        {
            LiquidaHaberesService liquida = new LiquidaHaberesService(Context);
            liquida.CargaPersonas(uat.LiquidacionId, uat.Desde, uat.Hasta, 0);
            uat.Status = 200;
            uat.Mensaje = "Ok";
            return uat;
        }

        [HttpPost]
        [Route("ListaUnidades")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MListaUnidades ListaUnidades([FromBody] MListaUnidades uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && x.FechaEmisionRecibo != null);
            uat.Unidades = Context.Unidades.Where(x => Context.LiquidacionesPersonas.Count(z => z.Liquidacion.Id==liquidacion.Id && z.Unidad.Id == x.Id) > 0).Select(x => new MUnidades { Id = x.Id, Codigo = x.Codigo, Nombre = x.Nombre }).ToList();
            uat.Status = 200;
            return uat;
        }
        [HttpPost]
        [Route("ListaCategorias")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MListaCategorias ListaCategorias([FromBody] MListaCategorias uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && x.FechaEmisionRecibo != null);
            uat.Categorias = Context.Categorias.Where(x => Context.LiquidacionesPersonas.Count(z => z.Liquidacion.Id == liquidacion.Id && z.Categoria.Id == x.Id) > 0).Select(x => new MCategorias { Id = x.Id,  Nombre = x.Nombre,Abreviatura=x.Abreviatura }).ToList();
            uat.Status = 200;
            return uat;
        }
        [HttpPost]
        [Route("TraePersonalActivo")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MListaPersonalActivo TraePersonalActivo([FromBody] MListaPersonalActivo uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && x.FechaEmisionRecibo != null);
            uat.PersonalAtivo = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id).Select(x => new MPersonalActivo { Id = x.Persona.Id, Apellido=x.Persona.Apellido,CategoriaId=x.Persona.Categoria.Id,DNI=x.Persona.DNI,FechaIngreso=x.Persona.FechaIngreso,Nombres=x.Persona.Nombres,TipoPersona=x.Persona.Categoria.Escalafon.Nombre,UnidadId=x.Persona.Unidad.Id }).ToList();
            uat.Status = 200;
            return uat;
        }
        [HttpPost]
        [Route("MateoTraeDatosPersona")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoTraeDatosPersonaDTO MateoTraeDatosPersona([FromBody] MateoTraeDatosPersonaDTO uat)
        {
            var telefono = common.Right(common.sin_simbolos(uat.Whatsapp), 8);
            var persona = Context.Personas.FirstOrDefault(x=> x.Whatsapp==telefono);
            if (persona==null)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona No Encontrada!!!";
                return uat;
            }
            if (persona.InicioMateo==null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            uat.Apellido = persona.Apellido;
            uat.CBU = persona.CBU;
            uat.Nombres = persona.Nombres;
            uat.Status = 200;
            uat.CodigoUnidad = persona.Unidad.Codigo;
            uat.Consentimiento = persona.Consentimiento;
            uat.Unidad = persona.Unidad.Nombre;
            uat.DNI = Convert.ToInt32(persona.DNI);
            uat.Categoria = persona.Categoria.Abreviatura;
            uat.Token = common.GenerarToken(10);
            if (persona.Foto == null)
            {
                uat.Foto = System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/images/sinfoto.jpg");
            }
            else
            {
                uat.Foto = persona.Foto;
            }
            uat.Mail = persona.Email;
            uat.Celular = persona.Celular;
            uat.DeviceId = persona.Device;
            if (persona.Categoria.Escalafon.Militar==true)
            {
                uat.TipoPersonaId = 1;
                uat.TipoPersonaNombre = "Militar";
            }
            if (persona.Categoria.Escalafon.Civil == true)
            {
                uat.TipoPersonaId = 2;
                uat.TipoPersonaNombre = "Civil";
            }
            if (persona.Categoria.Escalafon.Docente==true)
            {
                uat.TipoPersonaId = 3;
                uat.TipoPersonaNombre = "Docente";
            }
            if (persona.Categoria.Soldado == true)
            {
                uat.TipoPersonaId = 4;
                uat.TipoPersonaNombre = "SSVV";
            }
            if (persona.Categoria.Oficial == true)
            {
                uat.TipoPersonaId = 5;
                uat.TipoPersonaNombre = "Oficial";
            }
            if (persona.Categoria.Suboficial == true)
            {
                uat.TipoPersonaId = 6;
                uat.TipoPersonaNombre = "Subficial";
            }
            if (persona.Categoria.Clero == true)
            {
                uat.TipoPersonaId = 7;
                uat.TipoPersonaNombre = "Clero";
            }
            if (persona.Categoria.Aspirante == true)
            {
                uat.TipoPersonaId = 8;
                uat.TipoPersonaNombre = "Aspirante";
            }
            if (persona.Categoria.Cadete == true)
            {
                uat.TipoPersonaId = 9;
                uat.TipoPersonaNombre = "Cadete";
            }
            return uat;
        }
        [HttpPost]
        [Route("MateoTraeDisponible")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoTraeDisponibleDTO MateoTraeDisponible([FromBody] MateoTraeDisponibleDTO uat)
        {
            var telefono = common.Right(common.sin_simbolos(uat.Whatsapp), 8);
            var persona = Context.Personas.FirstOrDefault(x => x.Whatsapp == telefono);
            if (persona == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona No Encontrada!!!";
                return uat;
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            Negocio negocio = new Negocio();
            var tabla = negocio.Disponible(persona.LegajoId, persona.DNI, Context);
            uat.Disponible = tabla.CuotaMaximoa30;
            if (uat.Disponible<=0)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona Sin Disponible";
                return uat;
            }
            uat.Status = 200;
            uat.Mensaje = "Disponible Ok";
            return uat;
        }
        [HttpPost]
        [Route("MateoTraeDatosPersonaToken")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoTraeDatosPersonaTokenDTO MateoTraeDatosPersonaToken([FromBody] MateoTraeDatosPersonaTokenDTO uat)
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DNI==uat.DNI && x.Password==uat.Password);
            if (persona == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona No Encontrada o Clave Erronea!!!";
                return uat;
            }
            uat.Apellido = persona.Apellido;
            uat.Nombres = persona.Nombres;
            uat.Status = 200;
            uat.Unidad = persona.Unidad.SAF.Codigo;
            uat.DNI = Convert.ToInt32(persona.DNI);
            uat.Categoria = persona.Categoria.Abreviatura;
            uat.Token = common.GenerarToken(10);
            uat.Email=persona.Email;
            uat.Mail = persona.Email;
            uat.Consentimiento = persona.Consentimiento;
            uat.Celular = persona.Celular;
            return uat;
        }
        [HttpPost]
        [Route("MateoConsentimiento")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoTraeDatosPersonaDTO MateoConsentimiento([FromBody] MateoTraeDatosPersonaDTO uat)
        {
            var telefono = common.Right(common.sin_simbolos(uat.Whatsapp), 8);
            var persona = Context.Personas.FirstOrDefault(x => x.Whatsapp == telefono);
            if (persona == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona No Encontrada o Clave Erronea!!!";
                return uat;
            }
            persona.Consentimiento = DateTime.Now;
            Context.Personas.Update(persona);
            uat.Status = 200;
            uat.Mensaje = "Consentimiento Habilitado";
            Context.SaveChanges();
            return uat;
        }
        [Route("MateoTraeUltimoRecibo")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public IActionResult MateoTraeUltimoRecibo([FromQuery(Name ="Whatsapp")] string Whatsapp,[FromQuery(Name="CantidadRecibos")] int CantidadRecibos,[FromQuery(Name="TipoRecibo")] int TipoRecibo, [FromQuery(Name = "Token")] string Token)
        {
            string parametros = "";
            Whatsapp = common.Right(common.sin_simbolos(Whatsapp), 8);
            switch (TipoRecibo)
            {
                case 1:
                    var persona = Context.Personas.FirstOrDefault(x => x.Whatsapp == Whatsapp);
                    if (persona == null)
                    {
                        return null;
                    }
                    if (persona.InicioMateo == null)
                    {
                        persona.InicioMateo = DateTime.Now;
                        Context.Personas.Update(persona);
                        Context.SaveChanges();
                    }
                    var ultimaliquidacion = Context.LiquidacionesPersonas.OrderByDescending(x => x.Liquidacion.Periodo).ThenByDescending(x => x.Liquidacion.FechaEmisionRecibo).FirstOrDefault(x => x.Persona.Id == persona.Id && (x.Liquidacion.Tipo.Principal == true || x.Liquidacion.Tipo.SAC == true || x.Liquidacion.Tipo.Id == 2) && x.Liquidacion.FechaEmisionRecibo != null);
                    if (ultimaliquidacion == null)
                    {
                        var stream = System.IO.File.OpenRead("c:/inetpub/wwwroot/images/sinrecibo.jpeg");
                        return File(stream, "image/jpeg","SinReciboDisponible.jpg");
                    }

                    parametros = "&personaid=" + persona.Id.ToString();
                    parametros += "&id=" + ultimaliquidacion.Id.ToString();
                    parametros += "&periodoinicial=" + common.SumaRestaPeriodos(ultimaliquidacion.Liquidacion.Periodo, (CantidadRecibos-1) * -1).ToString();
                    parametros += "&periodofinal=" + ultimaliquidacion.Liquidacion.Periodo.ToString();
                    parametros += "&completo=1";
                    parametros += "&SoloMensual=1";
                    parametros += "&Provisorio=0";

                    String texto = ultimaliquidacion.Liquidacion.Nombre; 
                    if (CantidadRecibos > 1)
                    {
                        texto = "Liquidaciones del " + common.SumaRestaPeriodos(ultimaliquidacion.Liquidacion.Periodo, (CantidadRecibos - 1) * -1).ToString() + "al " + ultimaliquidacion.Liquidacion.Periodo.ToString();
                    }
                    return File(common.Reporting("RecibosHaberesPersonaMateo", parametros, "PDF", Context), "application/pdf",  "UltimoRecibo.pdf");
                case 2:
                    var persona2 = Context.Personas.FirstOrDefault(x => x.Whatsapp == Whatsapp);
                    if (persona2 == null)
                    {
                        return null;
                    }
                    if (persona2.InicioMateo == null)
                    {
                        persona2.InicioMateo = DateTime.Now;
                        Context.Personas.Update(persona2);
                        Context.SaveChanges();
                    }
                    var ultimaliquidacionccd = Context.LiquidacionesPersonas.OrderByDescending(x => x.Liquidacion.Periodo).FirstOrDefault(x => x.Persona.Id == persona2.Id && x.Liquidacion.Tipo.GestionCCD == true && x.Liquidacion.FechaEmisionRecibo != null);
                    if (ultimaliquidacionccd == null)
                    {
                        var stream2 = System.IO.File.OpenRead("c:/inetpub/wwwroot/images/sinrecibo.jpeg");
                        return File(stream2, "image/jpeg", "SinReciboDisponible.jpg");
                    }
                    parametros = "&personaid=" + persona2.Id.ToString();
                    parametros += "&id=" + ultimaliquidacionccd.Id.ToString();
                    parametros += "&periodoinicial=0" ;
                    parametros += "&periodofinal=0";
                    parametros += "&completo=1";
                    parametros += "&Provisorio=0";
                    return File(common.Reporting("RecibosHaberesPersonaMateo", parametros, "PDF", Context), "application/pdf", "UltimosTresRecibos.pdf");
                case 3:
                    var persona3 = Context.Personas.FirstOrDefault(x => x.Whatsapp == Whatsapp);
                    if (persona3 == null)
                    {
                        return null;
                    }
                    if (persona3.InicioMateo == null)
                    {
                        persona3.InicioMateo = DateTime.Now;
                        Context.Personas.Update(persona3);
                        Context.SaveChanges();
                    }
                    LiquidacionesService servicio = new LiquidacionesService();
                    var liquidacion = servicio.TraeLiquidacionesViaticos(persona3.DNI.ToString(), false).OrderByDescending(x => x.Fecha).AsQueryable();
                    if (liquidacion.Count()==0)
                    {
                        var stream3 = System.IO.File.OpenRead("c:/inetpub/wwwroot/images/sinrecibo.jpeg");
                        return File(stream3, "image/jpeg", "SinReciboDisponible.jpg");
                    }
                    parametros = "&leg_id=" + liquidacion.FirstOrDefault().PersonaId.ToString();
                    parametros += "&liq_id=" + liquidacion.FirstOrDefault().Id.ToString();
                    parametros += "&tipo=2";
                    return File(common.Reporting("shw_comprobante_liquidacion", parametros, "PDF", Context), "application/pdf", "UltimoViatico.pdf");
                case 4:
                        var stream4 = System.IO.File.OpenRead("c:/inetpub/wwwroot/images/sinrecibo.jpeg");
                        return File(stream4, "image/jpeg", "SinReciboDisponible.jpg");
                case 5:
                        var stream5 = System.IO.File.OpenRead("c:/inetpub/wwwroot/images/sinrecibo.jpeg");
                        return File(stream5, "image/jpeg", "SinReciboDisponible.jpg");
            }
            return null;
        }

        [Route("MateoTraeUltimo572")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public IActionResult MateoTraeUltimo572(string Whatsapp, [FromQuery(Name = "Token")] string Token)
        {
            Whatsapp = common.Right(common.sin_simbolos(Whatsapp), 8);
            var persona = Context.Personas.FirstOrDefault(x => x.Whatsapp == Whatsapp);
            if (persona == null)
            {
                var stream = System.IO.File.OpenRead("c:/inetpub/wwwroot/images/sin572.jpeg");
                return File(stream, "image/jpeg");
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            var ultimo572 = Context.PresentacionesGanancias.OrderByDescending(x => x.FechaPresentacion).FirstOrDefault(x => x.Persona.DNI == persona.DNI && x.PDF!=null);
            if (ultimo572==null)
            {
                var stream = System.IO.File.OpenRead("c:/inetpub/wwwroot/images/sin572.jpeg");
                return File(stream, "image/jpeg");
            }
            return File(ultimo572.PDF, "application/pdf", "formulario572ARCA.pdf");
        }
        [Route("MateoTraeUltimaDDJJ")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public IActionResult MateoTraeUltimaDDJJ(string Whatsapp, [FromQuery(Name = "Token")] string Token)
        {
            Whatsapp = common.Right(common.sin_simbolos(Whatsapp), 8);
            var persona = Context.Personas.FirstOrDefault(x => x.Whatsapp == Whatsapp);
            if (persona == null)
            {
                return null;
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            string parametros = "";
            parametros = "&id=" + persona.Id;
            return File(common.Reporting("DatosFamiliaDDJJ", parametros, "PDF", Context), "application/pdf", "x.pdf");
        }
        [Route("MateoTrae1357")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public IActionResult MateoTrae1357(string Whatsapp, [FromQuery(Name = "Token")] string Token)
        {
            Whatsapp = common.Right(common.sin_simbolos(Whatsapp), 8);
            var persona = Context.CertificacionesGanancias.OrderByDescending(x=>x.LiquidacionMensual.Periodo).FirstOrDefault(x => x.Persona.Whatsapp == Whatsapp && x.LiquidacionMensual.FechaEmisionRecibo!=null);
            if (persona == null)
            {
                return null;
            }
            if (persona.Persona.InicioMateo == null)
            {
                persona.Persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona.Persona);
                Context.SaveChanges();
            }
            string parametros = "";
            parametros = "&id=" + persona.Id;
            return File(common.Reporting("DetalleExplicativoGanancias", parametros, "PDF", Context), "application/pdf", "DetalleExplicativoGanancias.pdf");
        }
        [Route("MateoTraeEntidades")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public string MateoTraeEntidades(string Whatsapp, [FromQuery(Name = "Token")] string Token)
        {
            Whatsapp = common.Right(common.sin_simbolos(Whatsapp), 8);
            var persona = Context.CertificacionesGanancias.OrderByDescending(x => x.LiquidacionMensual.Periodo).FirstOrDefault(x => x.Persona.Whatsapp == Whatsapp && x.LiquidacionMensual.FechaEmisionRecibo != null);
            if (persona == null)
            {
                return null;
            }
            var persona2 = persona.Persona;
            if (persona2.InicioMateo == null)
            {
                persona2.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona2);
                Context.SaveChanges();
            }
            string texto = "";
            var Entidades = Context.Entidades.Where(x => x.Activa == true && x.ActivaDisponible == true).OrderBy(x => x.Nombre);
            int renglon = 1;
            foreach (var entidad in Entidades)
            {
                texto += renglon.ToString() + ". " + entidad.Nombre+"\n";
                renglon++;
            }
            return texto;
        }
        [Route("MateoGrabaEntidad")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public int MateoGrabaEntidad(string Whatsapp, [FromQuery(Name = "Token")] string Token, [FromQuery(Name = "Entidad")] int Entidad)
        {
            Whatsapp = common.Right(common.sin_simbolos(Whatsapp), 8);
            var persona = Context.Personas.FirstOrDefault(x => x.Whatsapp == Whatsapp);
            if (persona == null)
            {
                return 0;
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            string texto = "";
            var Entidades = Context.Entidades.Where(x => x.Activa == true && x.ActivaDisponible == true).OrderBy(x => x.Nombre).ToList();
            Prestamos prestamo = Context.Prestamos.FirstOrDefault(x => x.EstadoActual.Id == 1 && x.Persona.Id==persona.Id);
            bool nuevo = false;
            if (prestamo==null)
            {
                prestamo = new Prestamos();
                prestamo.Persona = persona;
                prestamo.FechaHora = DateTime.Now;
                prestamo.EstadoActual = Context.EstadosPrestamos.Find(1);
                nuevo = true;
            }
            prestamo.Entidad = Entidades[Entidad - 1];
            if (nuevo==true)
            {
                Context.Prestamos.Add(prestamo);
            }
            else
            {
                Context.Prestamos.Update(prestamo);
            }
            Context.SaveChanges();
            return prestamo.Id;
        }
        [Route("MateoGrabaImporte")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public int MateoGrabaImporte(string Whatsapp, [FromQuery(Name = "Token")] string Token, [FromQuery(Name = "Importe")] int Importe)
        {
            Whatsapp = common.Right(common.sin_simbolos(Whatsapp), 8);
            var persona = Context.Personas.FirstOrDefault(x => x.Whatsapp == Whatsapp);
            if (persona == null)
            {
                return 0;
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            Prestamos prestamo = Context.Prestamos.FirstOrDefault(x => x.EstadoActual.Id == 1 && x.Persona.Id == persona.Id);
            prestamo.MontoDeseado = Importe;
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            return prestamo.Id;
        }
        [Route("MateoGrabaDNIAnverso")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public int MateoGrabaDNIAnverso(string Whatsapp, [FromQuery(Name = "Token")] string Token, [FromQuery(Name = "DNIAnverso")] byte[]DNIAnverso)
        {
            Whatsapp = common.Right(common.sin_simbolos(Whatsapp), 8);
            var persona = Context.Personas.FirstOrDefault(x => x.Whatsapp == Whatsapp);
            if (persona == null)
            {
                return 0;
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            Prestamos prestamo = Context.Prestamos.FirstOrDefault(x => x.EstadoActual.Id == 1 && x.Persona.Id == persona.Id);
            prestamo.DNIFrente=DNIAnverso;
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            return prestamo.Id;
        }
        [Route("MateoTrae1359")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public IActionResult MateoTrae1359(string Whatsapp, [FromQuery(Name = "Token")] string Token)
        {
            Whatsapp = common.Right(common.sin_simbolos(Whatsapp), 8);
            var persona = Context.CertificacionesGanancias.OrderByDescending(x => x.Ejercicio).FirstOrDefault(x => x.Persona.Whatsapp == Whatsapp && x.Ejercicio > 0 && x.Fechabaja == null);
            if (persona == null)
            {
                var stream = System.IO.File.OpenRead("c:/inetpub/wwwroot/images/sin1359.jpeg");
                return File(stream, "image/jpeg");
            }
            if (persona.Persona.InicioMateo == null)
            {
                persona.Persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona.Persona);
                Context.SaveChanges();
            }
            if (persona.Binario != null)
            {
                return File(persona.Binario, "application/pdf", "Formulario F1359 ARCA.pdf");
            }
            else
            {
                string parametros = "";
                parametros = "&id=" + persona.Id.ToString();
                return File(common.Reporting("Formulario13592024", parametros, "PDF", Context), "application/pdf", "Formlario F1359 ARCA.pdf");
            }
        }
    }
}