using System;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using DAL.Models;
using DAL.Data;
using System.Data.SqlClient;
using System.Data.Common;
using System.Collections.Generic;
using System.Net.Mail;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System.Text;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Commons.Controllers;
using QRCoder;
using System.Drawing;
using System.IO.Compression;

namespace EspacioSAF20
{
    public class common : BaseController
    {
        public MicPersonas20Context Context;
        public System.Security.Claims.ClaimsPrincipal _User;
        public common(MicPersonas20Context context, System.Security.Claims.ClaimsPrincipal user)
        {
            Context = context;
            _User = user;
        }
        public static byte[] CargaImagenFormulario(IFormFile binario)
        {
            if (binario == null)
            {
                return null;
            }
            else
            {
                var memoryStream = new MemoryStream();
                binario.CopyTo(memoryStream);
                return memoryStream.ToArray();
            }
        }
        public static int DiasDelMes(int mes)
        {
            switch (mes)
            {
                case 1:
                case 3:
                case 5:
                case 7:
                case 8:
                case 10:
                case 12:
                    return 31;
                case 2:
                    return 28;
                default:
                    return 30;
            }
        }
        public static bool ValidaPermisos(Controller este, MicPersonas20Context Context, int OpcionMenu)
        {
            if (este.HttpContext.Session.GetString("PersonaDNI") == null)
            {
                return false;
            }
            var permiso = Context.PerfilesPersonas.FirstOrDefault(x => x.Persona.DNI == Convert.ToInt32(este.HttpContext.Session.GetString("PersonaDNI")) && x.Perfil.Sistema.Id == 2);
            if (permiso == null)
            {
                return false;
            }
            var opcion = Context.PerfilesOpcionesMenu.FirstOrDefault(x => x.Perfil.Id == permiso.Perfil.Id && x.OpcionMenu.Id == OpcionMenu);
            if (opcion == null)
            {
                return false;
            }
            return true;
        }
        public class InMemoryFile
        {
            public string FileName { get; set; }
            public byte[] Content { get; set; }
        }
        public static byte[] GetZipArchive(List<InMemoryFile> files)
        {
            byte[] archiveFile;
            using (var archiveStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(archiveStream, ZipArchiveMode.Create, true))
                {
                    foreach (var file in files)
                    {
                        var zipArchiveEntry = archive.CreateEntry(file.FileName, CompressionLevel.Fastest);
                        using (var zipStream = zipArchiveEntry.Open())
                            zipStream.Write(file.Content, 0, file.Content.Length);
                    }
                }
                archiveFile = archiveStream.ToArray();
            }
            return archiveFile;
        }
        public static string Encrypt(string toEncrypt, string secretKey)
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
        public static string sin_simbolos(String cadena)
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
        public static string NumeroALetras(double value)
        {
            string num2Text; value = Math.Truncate(value);
            if (value == 0) num2Text = "CERO";
            else if (value == 1) num2Text = "UNO";
            else if (value == 2) num2Text = "DOS";
            else if (value == 3) num2Text = "TRES";
            else if (value == 4) num2Text = "CUATRO";
            else if (value == 5) num2Text = "CINCO";
            else if (value == 6) num2Text = "SEIS";
            else if (value == 7) num2Text = "SIETE";
            else if (value == 8) num2Text = "OCHO";
            else if (value == 9) num2Text = "NUEVE";
            else if (value == 10) num2Text = "DIEZ";
            else if (value == 11) num2Text = "ONCE";
            else if (value == 12) num2Text = "DOCE";
            else if (value == 13) num2Text = "TRECE";
            else if (value == 14) num2Text = "CATORCE";
            else if (value == 15) num2Text = "QUINCE";
            else if (value < 20) num2Text = "DIECI" + NumeroALetras(value - 10);
            else if (value == 20) num2Text = "VEINTE";
            else if (value < 30) num2Text = "VEINTI" + NumeroALetras(value - 20);
            else if (value == 30) num2Text = "TREINTA";
            else if (value == 40) num2Text = "CUARENTA";
            else if (value == 50) num2Text = "CINCUENTA";
            else if (value == 60) num2Text = "SESENTA";
            else if (value == 70) num2Text = "SETENTA";
            else if (value == 80) num2Text = "OCHENTA";
            else if (value == 90) num2Text = "NOVENTA";
            else if (value < 100) num2Text = NumeroALetras(Math.Truncate(value / 10) * 10) + " Y " + NumeroALetras(value % 10);
            else if (value == 100) num2Text = "CIEN";
            else if (value < 200) num2Text = "CIENTO " + NumeroALetras(value - 100);
            else if ((value == 200) || (value == 300) || (value == 400) || (value == 600) || (value == 800)) num2Text = NumeroALetras(Math.Truncate(value / 100)) + "CIENTOS";
            else if (value == 500) num2Text = "QUINIENTOS";
            else if (value == 700) num2Text = "SETECIENTOS";
            else if (value == 900) num2Text = "NOVECIENTOS";
            else if (value < 1000) num2Text = NumeroALetras(Math.Truncate(value / 100) * 100) + " " + NumeroALetras(value % 100);
            else if (value == 1000) num2Text = "MIL";
            else if (value < 2000) num2Text = "MIL " + NumeroALetras(value % 1000);
            else if (value < 1000000)
            {
                num2Text = NumeroALetras(Math.Truncate(value / 1000)) + " MIL";
                if ((value % 1000) > 0)
                {
                    num2Text = num2Text + " " + NumeroALetras(value % 1000);
                }
            }
            else if (value == 1000000)
            {
                num2Text = "UN MILLON";
            }
            else if (value < 2000000)
            {
                num2Text = "UN MILLON " + NumeroALetras(value % 1000000);
            }
            else if (value < 1000000000000)
            {
                num2Text = NumeroALetras(Math.Truncate(value / 1000000)) + " MILLONES ";
                if ((value - Math.Truncate(value / 1000000) * 1000000) > 0)
                {
                    num2Text = num2Text + " " + NumeroALetras(value - Math.Truncate(value / 1000000) * 1000000);
                }
            }
            else if (value == 1000000000000) num2Text = "UN BILLON";
            else if (value < 2000000000000) num2Text = "UN BILLON " + NumeroALetras(value - Math.Truncate(value / 1000000000000) * 1000000000000);
            else
            {
                num2Text = NumeroALetras(Math.Truncate(value / 1000000000000)) + " BILLONES";
                if ((value - Math.Truncate(value / 1000000000000) * 1000000000000) > 0)
                {
                    num2Text = num2Text + " " + NumeroALetras(value - Math.Truncate(value / 1000000000000) * 1000000000000);
                }
            }
            return num2Text;
        }
        public static int Edad(DateTime FechaNacimiento)
        {
            int edad = DateTime.Today.Year - FechaNacimiento.Year;
            if (FechaNacimiento.DayOfYear > DateTime.Today.DayOfYear)
            {
                edad = edad - 1;
            }
            return edad;
        }
        public static string padl0(string texto, int longitud)
        {
            string convertir = texto.Trim();
            return convertir.PadLeft(longitud, '0');
        }
        public static string padl0d(decimal texto, int longitud, int decimales)
        {
            string prefijo = "";
            if (texto < 0)
            {
                prefijo = "-";
            }
            string parteentera = texto.ToString("F2").Split(".")[0];
            string partedecimal = "00";
            if (texto.ToString("F2").Split(".").Length > 1)
            {
                partedecimal = texto.ToString("F2").Split(".")[1];
            }
            string numero = prefijo + parteentera + partedecimal;
            return numero.PadLeft(longitud + decimales, '0');
        }
        public static byte[] TraeQR(string QRHash)
        {
            var stream = new MemoryStream();
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(QRHash, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);
            qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
            return stream.ToArray();
        }
        public static string padr(string texto, int longitud)
        {
            string convertir = texto.Trim() + "                                                                  ";
            return convertir.Substring(0, longitud);
        }
        public static bool EnviarMail(string destinatario, string titulo, string texto, string cliente, byte[] Adjunto = null, string NombreArchivo = null)
        {
            string origen = "cgenoreply1@gmail.com";
            string host = "smtp.gmail.com";
            int puerto = 587;
            bool ssl = true;

            System.Net.NetworkCredential oNetCred = new System.Net.NetworkCredential();
            oNetCred.UserName = "cgenoreply1@gmail.com";
            oNetCred.Password = "C0ntr4S3n14";
            MailMessage correo = new MailMessage(origen, destinatario, titulo, cuerpoHTML(titulo, texto, cliente));
            correo.IsBodyHtml = true;
            if (Adjunto != null)
            {
                Attachment data = new Attachment(new MemoryStream(Adjunto), NombreArchivo);
                correo.Attachments.Add(data);
            }
            SmtpClient servicio = new SmtpClient(host, puerto);
            servicio.UseDefaultCredentials = true;
            servicio.Credentials = oNetCred;
            servicio.EnableSsl = ssl;
            try
            {
                servicio.Send(correo);
            }
            catch
            {
                return false;
            }
            return true;
        }
        public static string cuerpoHTML(string titulo, string texto, string cliente)
        {
            string sHTML = "";
            sHTML += "<html>";
            sHTML += "<meta charset='UTF-8'>";
            sHTML += "<body>";
            sHTML += "<img src=https://www.cge.mil.ar/cgewebsite/images/bannercge.png><br/>";
            sHTML += "<div id='TituloNombre' style='font-size: 14px; color: #14456b; font-weight: bold; border-style: solid; border-top: 0px; border-left: 0px; border-right: 0px; margin-bottom: 10px;'>";
            sHTML += titulo;
            sHTML += "</div>";
            sHTML += "<div id='cuerpoMail' style='font-size:12px; margin-bottom:20px; color:#14456b;'>";
            sHTML += texto;
            sHTML += "</div>";
            sHTML += "<div id='footerMail' style='font-size:10px; text-align:left;'>";
            sHTML += "<p style='margin-top:0px; margin-bottom:0px;'><b>Contaduria General del Ejército.</b></p>";
            sHTML += "<p style='margin-top:0px; margin-bottom:0px;'><b>Somos el Ejército.</b></p>";
            sHTML += "<p style='margin-top:0px; margin-bottom:0px;'><a href='https://www.cge.mil.ar'></a></p>";
            sHTML += "</div>";
            sHTML += "</body>";
            sHTML += "</html>";
            return sHTML;
        }
        public static byte[] ConvertFromBase64String(string input)
        {
            if (String.IsNullOrWhiteSpace(input)) return null;
            try
            {
                string working = input.Replace('-', '+').Replace('_', '/'); ;
                while (working.Length % 4 != 0)
                {
                    working += '=';
                }
                return Convert.FromBase64String(working);
            }
            catch (Exception)
            {
                return null;
            }
        }
        public class UserData
        {
            public Int64 Id { get; set; }
            public string UserName { get; set; }
            public string Apellido { get; set; }
            public string Nombres { get; set; }
            public int NOU { get; set; }
            public string Token { get; set; }
            public string UAT { get; set; }
            public bool EsAdministrador { get; set; }
        }

        public static UserData TraeUsuario(string username, MicPersonas20Context Context)
        {
            var persona = Context.Personas.OrderByDescending(x => x.FechaIngreso).FirstOrDefault(x => x.DNI == Convert.ToInt64(username) && x.FechaAltaProvisoria == null);
            UserData usuario = new UserData();
            usuario.Apellido = persona.Apellido;
            usuario.Nombres = persona.Nombres;
            usuario.NOU = persona.NOU;
            usuario.Id = persona.Id;
            usuario.UserName = username;
            usuario.EsAdministrador = persona.EsAdministrador;
            var uat = Context.UAT.Where(x => x.Persona.DNI == persona.DNI).OrderByDescending(x => x.FechaHora).FirstOrDefault();
            if (uat != null)
            {
                usuario.UAT = uat.Token;
                usuario.Token = uat.TokenPersona;
            }
            return usuario;
        }
        public Int64 TraeUsuarioId()
        {
            return Context.Personas.OrderByDescending(x => x.FechaIngreso).FirstOrDefault(x => x.DNI == Convert.ToInt64(_User.Identity.Name) && x.FechaAltaProvisoria == null).Id;
        }
        public Personas TraePersona()
        {
            return Context.Personas.OrderByDescending(x => x.FechaIngreso).FirstOrDefault(x => x.DNI == Convert.ToInt64(_User.Identity.Name) && x.FechaAltaProvisoria == null);
        }
        public string TraeUsuarioUAT()
        {
            var persona = Context.Personas.OrderByDescending(x => x.FechaIngreso).FirstOrDefault(x => x.DNI == Convert.ToInt64(_User.Identity.Name) && x.FechaAltaProvisoria == null);
            return Context.UAT.Where(x => x.Persona.DNI == persona.DNI).OrderByDescending(x => x.FechaHora).FirstOrDefault().Token;
        }
        public static byte[] Reporting(string reporte, string parametros, string formato, MicPersonas20Context Context)
        {
            var cabecera = Context.DatosBNA.FirstOrDefault();
            System.Net.NetworkCredential credencial = new System.Net.NetworkCredential(cabecera.UsuarioReportes, cabecera.CredencialReportes);
            MyWebClient client = new MyWebClient();
            client.Credentials = credencial;
            string reportURL = cabecera.URLReportes + reporte + "&rs:Command=Render" + parametros + "&rs:Format=" + formato;
            return client.DownloadData(reportURL);
        }
        private class MyWebClient : WebClient
        {
            protected override WebRequest GetWebRequest(Uri uri)
            {
                WebRequest w = base.GetWebRequest(uri);
                w.Timeout = Convert.ToInt32(TimeSpan.FromMinutes(100).TotalMilliseconds);
                return w;
            }
        }
        public static ViaticosRenglones CalculaRenglon(MicPersonas20Context Context, ViaticosRenglones renglon)
        {
            double DiasIda = 0;
            double DiasVuelta = 0;
            double DiasPermanencia = 0;

            DateTime fecha = Convert.ToDateTime(renglon.IdaDesde).Date;
            if (fecha == null)
            {
                fecha = Convert.ToDateTime(renglon.VueltaDesde).Date;
            }
            if (fecha == null)
            {
                fecha = Convert.ToDateTime(renglon.PermanenciaDesde).Date;
            }
            if (fecha == null)
            {
                return renglon;
            }

            switch (renglon.ViaticoCabecera.TipoViatico.Id)
            {
                case 1:
                    var escala = Context.EscalasCabecera.FirstOrDefault(x => x.Desde <= fecha && x.Hasta >= fecha);
                    if (escala != null)
                    {
                        if (renglon.Persona.Categoria.PorcentajeViatico > 0)
                        {
                            renglon.ValorDia = escala.ValorReferenciaViatico * (renglon.Persona.Categoria.PorcentajeViatico / 100);
                        }
                        else
                        {
                            renglon.ValorDia = Context.EscalasDestinos.FirstOrDefault(x => x.Cabecera.Id == escala.Id && x.Destino.Id == renglon.ViaticoCabecera.Region.Id).ValorExterior;
                        }
                    }
                    else
                    {
                        var destino = Context.EscalasDestinos.FirstOrDefault(x => x.Cabecera.Desde <= renglon.ViaticoCabecera.Fecha && x.Cabecera.Hasta >= renglon.ViaticoCabecera.Fecha && x.Destino.Id == renglon.ViaticoCabecera.Region.Id && x.NivelJerarquico.Id == renglon.ViaticoCabecera.NivelJerarquicoExterior.Id);
                        if (destino != null)
                        {
                            renglon.ValorDia = destino.ValorExterior;
                        }
                    }
                    break;
                case 2:
                    renglon.ValorDia = Context.EscalasDestinos.FirstOrDefault(x => x.Cabecera.Desde <= renglon.ViaticoCabecera.Fecha && x.Cabecera.Hasta >= renglon.ViaticoCabecera.Fecha && x.Destino.Id == renglon.ViaticoCabecera.Region.Id && x.NivelJerarquico.Id == renglon.ViaticoCabecera.NivelJerarquicoExterior.Id).ValorExterior;
                    break;
                case 3:
                    renglon.ValorDia = Context.EscalasDestinos.FirstOrDefault(x => x.Cabecera.Desde <= renglon.ViaticoCabecera.Fecha && x.Cabecera.Hasta >= renglon.ViaticoCabecera.Fecha && x.Destino.Id == renglon.ViaticoCabecera.Region.Id && x.NivelJerarquico.Id == renglon.ViaticoCabecera.NivelJerarquicoExterior.Id).ValorExterior;
                    break;
                case 4:
                    escala = Context.EscalasCabecera.FirstOrDefault(x => x.Desde <= fecha && x.Hasta >= fecha);
                    if (escala != null)
                    {
                        if (renglon.Persona.Categoria.PorcentajeViatico > 0)
                        {
                            renglon.ValorDia = escala.ValorReferenciaViatico * (renglon.Persona.Categoria.PorcentajeViatico / 100);
                        }
                        else
                        {
                            renglon.ValorDia = Context.EscalasDestinos.FirstOrDefault(x => x.Cabecera.Id == escala.Id && x.Destino.Id == renglon.ViaticoCabecera.Region.Id).ValorExterior;
                        }
                    }
                    else
                    {
                        var destino = Context.EscalasDestinos.FirstOrDefault(x => x.Cabecera.Desde <= renglon.ViaticoCabecera.Fecha && x.Cabecera.Hasta >= renglon.ViaticoCabecera.Fecha && x.Destino.Id == renglon.ViaticoCabecera.Region.Id && x.NivelJerarquico.Id == renglon.ViaticoCabecera.NivelJerarquicoExterior.Id);
                        if (destino != null)
                        {
                            renglon.ValorDia = destino.ValorExterior;
                        }
                    }
                    break;
            }
            if (renglon.IdaDesde != null && renglon.IdaHasta != null)
            {
                int IdaHoraDesde = Convert.ToInt32(renglon.IdaDesde?.ToString("HHmm"));
                int IdaHoraHasta = Convert.ToInt32(renglon.IdaHasta?.ToString("HHmm"));
                if (IdaHoraDesde < 1200 && IdaHoraHasta < 1200)
                {
                    DiasIda = 0.5;
                }
                if (IdaHoraDesde < 1200 && IdaHoraHasta >= 1200)
                {
                    DiasIda = 1;
                }
                if (IdaHoraDesde >= 1200 && IdaHoraHasta >= 1200)
                {
                    DiasIda = 0.5;
                }
                DiasIda += ((TimeSpan)(renglon.IdaHasta?.Date - renglon.IdaDesde?.Date)).Days;
            }
            if (renglon.VueltaDesde != null && renglon.VueltaHasta != null)
            {
                int VueltaHoraDesde = Convert.ToInt32(renglon.VueltaDesde?.ToString("HHmm"));
                int VueltaHoraHasta = Convert.ToInt32(renglon.VueltaHasta?.ToString("HHmm"));
                if (VueltaHoraDesde < 1200 && VueltaHoraHasta < 1200)
                {
                    DiasVuelta = 0.5;
                }
                if (VueltaHoraDesde < 1200 && VueltaHoraHasta >= 1200)
                {
                    DiasVuelta = 1;
                }
                if (VueltaHoraDesde >= 1200 && VueltaHoraHasta >= 1200)
                {
                    DiasVuelta = 0.5;
                }
                DiasVuelta += ((TimeSpan)(renglon.VueltaHasta?.Date - renglon.VueltaDesde?.Date)).Days;
            }
            if (renglon.PermanenciaDesde != null && renglon.PermanenciaHasta != null)
            {
                int PermanenciaHoraDesde = Convert.ToInt32(renglon.PermanenciaDesde?.ToString("HHmm"));
                int PermanenciaHoraHasta = Convert.ToInt32(renglon.PermanenciaHasta?.ToString("HHmm"));
                if (PermanenciaHoraDesde < 1200 && PermanenciaHoraHasta < 1200)
                {
                    DiasPermanencia = 0.5;
                }
                if (PermanenciaHoraDesde < 1200 && PermanenciaHoraHasta >= 1200)
                {
                    DiasPermanencia = 1;
                }
                if (PermanenciaHoraDesde >= 1200 && PermanenciaHoraHasta >= 1200)
                {
                    DiasPermanencia = 0.5;
                }
                if (PermanenciaHoraDesde >= 1200 && PermanenciaHoraHasta < 1200)
                {
                    DiasPermanencia = -1;
                }
                DiasPermanencia += ((TimeSpan)(renglon.PermanenciaHasta?.Date - renglon.PermanenciaDesde?.Date)).Days;
            }
            renglon.IdaDias = DiasIda;
            renglon.VueltaDias = DiasVuelta;
            renglon.PermanenciaDias = DiasPermanencia;
            renglon.CantidadDias = (DiasIda * (renglon.IdaPorcentaje / 100.00)) + (DiasVuelta * (renglon.VueltaPorcentaje / 100.00)) + (DiasPermanencia * (renglon.PermanenciaPorcentaje / 100.00));
            renglon.Importe = (renglon.ValorDia * renglon.CantidadDias) + renglon.Comunicacion + renglon.Seguros + renglon.Pasajes;
            return renglon;
        }
        public static ViaticosRenglones CalculaRenglonDGS(MicPersonas20Context Context, ViaticosRenglones renglon)
        {
            double Importe = 0;
            var escala = Context.EscalasDGSRenglones.FirstOrDefault(x => x.Cabecera.Desde <= renglon.ViaticoCabecera.Fecha && x.Cabecera.Hasta >= renglon.ViaticoCabecera.Fecha && x.Unidad.Id == renglon.ViaticoCabecera.Unidad.Id);
            if (escala != null)
            {
                if (renglon.Menor == true)
                {
                    renglon.Importe = Convert.ToDouble(escala.Menor);
                }
                if (renglon.Mayor == true)
                {
                    renglon.Importe = Convert.ToDouble(escala.Mayor);
                }
                if (renglon.Asistencia == true)
                {
                    renglon.Importe = Convert.ToDouble(escala.ConAsistencia);
                }
            }
            return renglon;
        }
        public class BaseDataAccess
        {
            protected string ConnectionString { get; set; }

            public BaseDataAccess()
            {
            }

            public BaseDataAccess(string connectionString)
            {
                if (connectionString == null)
                {
                    this.ConnectionString = "Server=172.16.1.40;Database=haberes;Trusted_Connection=True;MultipleActiveResultSets=true";
                }
                else
                {
                    this.ConnectionString = connectionString;
                }
            }

            private SqlConnection GetConnection()
            {
                SqlConnection connection = new SqlConnection(this.ConnectionString);
                if (connection.State != ConnectionState.Open)
                    connection.Open();
                return connection;
            }

            protected DbCommand GetCommand(DbConnection connection, string commandText, CommandType commandType)
            {
                SqlCommand command = new SqlCommand(commandText, connection as SqlConnection);
                command.CommandType = commandType;
                return command;
            }

            public Array GetParameter(string parameter1 = null, object value1 = null, string parameter2 = null, object value2 = null, string parameter3 = null, object value3 = null, string parameter4 = null, object value4 = null, string parameter5 = null, object value5 = null, string parameter6 = null, object value6 = null)
            {
                if (parameter1 == null)
                    return null;
                else if (parameter2 == null)
                {
                    SqlParameter[] parametros = new SqlParameter[1];
                    SqlParameter parametro1 = new SqlParameter(parameter1, value1 != null ? value1 : DBNull.Value);
                    parametro1.Direction = ParameterDirection.Input;
                    parametros[0] = parametro1;
                    return parametros;
                }
                else if (parameter3 == null)
                {
                    SqlParameter[] parametros = new SqlParameter[2];
                    SqlParameter parametro1 = new SqlParameter(parameter1, value1 != null ? value1 : DBNull.Value);
                    parametro1.Direction = ParameterDirection.Input;
                    parametros[0] = parametro1;
                    SqlParameter parametro2 = new SqlParameter(parameter2, value2 != null ? value2 : DBNull.Value);
                    parametro2.Direction = ParameterDirection.Input;
                    parametros[1] = parametro2;
                    return parametros;
                }
                else if (parameter4 == null)
                {
                    SqlParameter[] parametros = new SqlParameter[3];
                    SqlParameter parametro1 = new SqlParameter(parameter1, value1 != null ? value1 : DBNull.Value);
                    parametro1.Direction = ParameterDirection.Input;
                    parametros[0] = parametro1;
                    SqlParameter parametro2 = new SqlParameter(parameter2, value2 != null ? value2 : DBNull.Value);
                    parametro2.Direction = ParameterDirection.Input;
                    parametros[1] = parametro2;
                    SqlParameter parametro3 = new SqlParameter(parameter3, value3 != null ? value3 : DBNull.Value);
                    parametro3.Direction = ParameterDirection.Input;
                    parametros[2] = parametro3;
                    return parametros;
                }
                else if (parameter5 == null)
                {
                    SqlParameter[] parametros = new SqlParameter[4];
                    SqlParameter parametro1 = new SqlParameter(parameter1, value1 != null ? value1 : DBNull.Value);
                    parametro1.Direction = ParameterDirection.Input;
                    parametros[0] = parametro1;
                    SqlParameter parametro2 = new SqlParameter(parameter2, value2 != null ? value2 : DBNull.Value);
                    parametro2.Direction = ParameterDirection.Input;
                    parametros[1] = parametro2;
                    SqlParameter parametro3 = new SqlParameter(parameter3, value3 != null ? value3 : DBNull.Value);
                    parametro3.Direction = ParameterDirection.Input;
                    parametros[2] = parametro3;
                    SqlParameter parametro4 = new SqlParameter(parameter4, value4 != null ? value4 : DBNull.Value);
                    parametro4.Direction = ParameterDirection.Input;
                    parametros[3] = parametro4;
                    return parametros;
                }
                else if (parameter6 == null)
                {
                    SqlParameter[] parametros = new SqlParameter[5];
                    SqlParameter parametro1 = new SqlParameter(parameter1, value1 != null ? value1 : DBNull.Value);
                    parametro1.Direction = ParameterDirection.Input;
                    parametros[0] = parametro1;
                    SqlParameter parametro2 = new SqlParameter(parameter2, value2 != null ? value2 : DBNull.Value);
                    parametro2.Direction = ParameterDirection.Input;
                    parametros[1] = parametro2;
                    SqlParameter parametro3 = new SqlParameter(parameter3, value3 != null ? value3 : DBNull.Value);
                    parametro3.Direction = ParameterDirection.Input;
                    parametros[2] = parametro3;
                    SqlParameter parametro4 = new SqlParameter(parameter4, value4 != null ? value4 : DBNull.Value);
                    parametro4.Direction = ParameterDirection.Input;
                    parametros[3] = parametro4;
                    SqlParameter parametro5 = new SqlParameter(parameter5, value5 != null ? value5 : DBNull.Value);
                    parametro5.Direction = ParameterDirection.Input;
                    parametros[4] = parametro5;
                    return parametros;
                }
                else
                {
                    SqlParameter[] parametros = new SqlParameter[6];
                    SqlParameter parametro1 = new SqlParameter(parameter1, value1 != null ? value1 : DBNull.Value);
                    parametro1.Direction = ParameterDirection.Input;
                    parametros[0] = parametro1;
                    SqlParameter parametro2 = new SqlParameter(parameter2, value2 != null ? value2 : DBNull.Value);
                    parametro2.Direction = ParameterDirection.Input;
                    parametros[1] = parametro2;
                    SqlParameter parametro3 = new SqlParameter(parameter3, value3 != null ? value3 : DBNull.Value);
                    parametro3.Direction = ParameterDirection.Input;
                    parametros[2] = parametro3;
                    SqlParameter parametro4 = new SqlParameter(parameter4, value4 != null ? value4 : DBNull.Value);
                    parametro4.Direction = ParameterDirection.Input;
                    parametros[3] = parametro4;
                    SqlParameter parametro5 = new SqlParameter(parameter5, value5 != null ? value5 : DBNull.Value);
                    parametro5.Direction = ParameterDirection.Input;
                    parametros[4] = parametro5;
                    SqlParameter parametro6 = new SqlParameter(parameter6, value5 != null ? value6 : DBNull.Value);
                    parametro6.Direction = ParameterDirection.Input;
                    parametros[5] = parametro6;
                    return parametros;
                }
            }
            protected SqlParameter GetParameterOut(string parameter, SqlDbType type, object value = null, ParameterDirection parameterDirection = ParameterDirection.InputOutput)
            {
                SqlParameter parameterObject = new SqlParameter(parameter, type); ;

                if (type == SqlDbType.NVarChar || type == SqlDbType.VarChar || type == SqlDbType.NText || type == SqlDbType.Text)
                {
                    parameterObject.Size = -1;
                }

                parameterObject.Direction = parameterDirection;

                if (value != null)
                {
                    parameterObject.Value = value;
                }
                else
                {
                    parameterObject.Value = DBNull.Value;
                }

                return parameterObject;
            }


            protected object ExecuteScalar(string procedureName, List<SqlParameter> parameters)
            {
                object returnValue = null;

                try
                {
                    using (DbConnection connection = this.GetConnection())
                    {
                        DbCommand cmd = this.GetCommand(connection, procedureName, CommandType.StoredProcedure);

                        if (parameters != null && parameters.Count > 0)
                        {
                            cmd.Parameters.AddRange(parameters.ToArray());
                        }

                        returnValue = cmd.ExecuteScalar();
                    }
                }
                catch (Exception ex)
                {
                    //LogException("Failed to ExecuteScalar for " + procedureName, ex, parameters);
                    throw;
                }

                return returnValue;
            }

            public DataTable GetDataTable(string procedureName, Array parameters)
            {
                DataSet ds = new DataSet();
                SqlConnection connection = new SqlConnection("Server=172.16.1.40;Database=haberes;user=sa;password=Cofranjalud1406;MultipleActiveResultSets=true");
                {
                    connection.Open();
                    SqlDataAdapter sqa = new SqlDataAdapter(procedureName, connection);
                    if (parameters != null)
                    {
                        sqa.SelectCommand.Parameters.AddRange(parameters);
                    }
                    sqa.Fill(ds);
                    connection.Close();
                }
                return ds.Tables[0];
            }
            public int ExecuteNonQuery(string procedureName, Array parameters)
            {
                int returnValue = -1;
                SqlConnection connection = new SqlConnection("Server=172.16.1.40;Database=haberes;user=sa;password=Cofranjalud1406;MultipleActiveResultSets=true");
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(procedureName, connection);
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    returnValue = command.ExecuteNonQuery();
                    connection.Close();
                }
                return returnValue;
            }

        }
        public class TablaDescuentos
        {
            public int Id { get; set; }
            public decimal RetribucionBruta { get; set; }
            public decimal DescuentosLey { get; set; }
            public decimal MontoAutorizado40 { get; set; }
            public decimal MontoAutorizado30 { get; set; }
            public decimal ConceptosAfectaddos30 { get; set; }
            public decimal ConceptosAfectaddos40 { get; set; }
            public decimal OtrosConceptosAfectaddos { get; set; }
            public decimal CuotaMaximoa30 { get; set; }
            public decimal CuotaMaximoa40 { get; set; }
            public string Control30 { get; set; }
            public string Control40 { get; set; }
            public decimal smvm { get; set; }
            public decimal RetribucionMensual { get; set; }
            public decimal Haberes { get; set; }
        }

        public class Negocio
        {
            public TablaDescuentos Disponible(long LegajoId)
            {
                TablaDescuentos tabla = new TablaDescuentos();
                BaseDataAccess db = new BaseDataAccess();
                DataRow DrLiq = db.GetDataTable("select top 1 liq_id,liq_periodo,liq_mes,liq_ano from liquidaciones where liq_til_id=1 and liq_mostrar=1 order by liq_periodo desc", null).Rows[0];
                DataTable dt_691 = db.GetDataTable("select li6_hab,li6_dto,li6_haber_decreto from liquidaciones_691 where li6_leg_id=@leg_id and li6_liq_id=@liq_id", db.GetParameter("leg_id", LegajoId, "liq_id", DrLiq["liq_id"]));
                tabla.smvm = Convert.ToDecimal(db.GetDataTable("select top 1 smv_importe as org_smvm from smvm where smv_periodo_inicio<=@periodo and smv_periodo_final>=@periodo order by smv_periodo_final", db.GetParameter("periodo", DrLiq["liq_periodo"])).Rows[0][0]);
                if (dt_691.Rows.Count == 0)
                {
                    dt_691 = db.GetDataTable("select sum(case when con_tic_id=1 then lir_importe else 0 end) as li6_haber_decreto,sum(case when con_tic_id=1 then lir_importe else case when con_codigo in (500,940,300) then lir_importe*-1 else 0 end end) as li6_hab from personal_civil.dbo.liquidaciones_renglones inner join personal_civil.dbo.conceptos on lir_con_id=con_id inner join personal_civil.dbo.liquidaciones as a on lir_liq_id=a.liq_id inner join haberes.dbo.liquidaciones as b on a.liq_periodo=b.liq_periodo and a.liq_til_id=b.liq_til_id inner join personal_civil.dbo.legajos_cabecera as c on lir_leg_id=c.leg_id inner join haberes.dbo.legajos as d on c.leg_nro_legajo=d.leg_nou where d.leg_id=@leg_id and b.liq_id=@liq_id", db.GetParameter("leg_id", LegajoId, "liq_id", DrLiq["liq_id"]));
                }
                if (dt_691.Rows.Count == 0)
                {
                    return tabla;
                }
                if (dt_691.Rows[0]["li6_hab"] == DBNull.Value)
                {
                    tabla.RetribucionBruta = 0;
                    tabla.Haberes = 0;
                }
                else
                {
                    tabla.RetribucionBruta = Convert.ToDecimal(dt_691.Rows[0]["li6_haber_decreto"]);
                    tabla.DescuentosLey = Convert.ToDecimal(dt_691.Rows[0]["li6_haber_decreto"]) - Convert.ToDecimal(dt_691.Rows[0]["li6_hab"]);
                }
                DataTable dt_con_30 = db.GetDataTable("Select sum(con_cuota) As cuota from convenios inner join certificados On con_cer_id=cer_id inner join mice.dbo.entidades On con_ent_id=ent_id where cer_leg_id=@leg_id And con_saldo>0 And con_vencimiento>=getdate() and ent_dec_id=1 and cer_fecha_con_fin>=getdate()", db.GetParameter("leg_id", LegajoId));
                DataTable dt_con_40 = db.GetDataTable("select sum(con_cuota) as cuota from convenios inner join certificados on con_cer_id=cer_id inner join mice.dbo.entidades on con_ent_id=ent_id where cer_leg_id=@leg_id and con_saldo>0 and con_vencimiento>=getdate() and ent_dec_id=2 and cer_fecha_con_fin>=getdate()", db.GetParameter("leg_id", LegajoId));
                DataTable dt_con_30_nue = db.GetDataTable("Select sum(case when a.estadoactualid in (6,7) then montocuota else MontoDisponible end) As cuota from EspacioSAF20..prestamos as a inner join EspacioSAF20..entidades as b on a.entidadid=b.id where a.anulado is null and a.EstadoActualId not in (8,9,10) and a.legajoid=@leg_id and b.porcentajedisponible=30", db.GetParameter("leg_id", LegajoId));
                DataTable dt_con_40_nue = db.GetDataTable("Select sum(case when a.estadoactualid in (6,7) then montocuota else MontoDisponible end) As cuota from EspacioSAF20..prestamos as a inner join EspacioSAF20..entidades as b on a.entidadid=b.id where a.anulado is null and a.EstadoActualId not in (8,9,10) and a.legajoid=@leg_id and b.porcentajedisponible=40", db.GetParameter("leg_id", LegajoId));
                DataTable dt_con_otros = db.GetDataTable("Select sum(lir_importe) As importe from liquidaciones_renglones inner join conceptos on lir_con_id=con_id where lir_leg_id=@leg_id And lir_liq_id=@liq_id and con_codigo_anterior in (921,922,923)", db.GetParameter("leg_id", LegajoId, "liq_id", DrLiq["liq_id"]));
                if (dt_con_otros.Rows[0]["importe"] != DBNull.Value)
                {
                    tabla.OtrosConceptosAfectaddos = Convert.ToDecimal(dt_con_otros.Rows[0]["importe"]);
                    tabla.ConceptosAfectaddos30 = tabla.OtrosConceptosAfectaddos;
                    tabla.ConceptosAfectaddos40 = tabla.OtrosConceptosAfectaddos;
                }
                if (dt_con_30.Rows[0]["cuota"] != DBNull.Value)
                {
                    tabla.ConceptosAfectaddos30 = Convert.ToDecimal(dt_con_30.Rows[0]["cuota"]);
                }
                if (dt_con_30_nue.Rows[0]["cuota"] != DBNull.Value)
                {
                    tabla.ConceptosAfectaddos30 += Convert.ToDecimal(dt_con_30_nue.Rows[0]["cuota"]);
                }
                tabla.ConceptosAfectaddos30 += tabla.OtrosConceptosAfectaddos;
                if (dt_con_40.Rows[0]["cuota"] != DBNull.Value)
                {
                    tabla.ConceptosAfectaddos40 = Convert.ToDecimal(dt_con_40.Rows[0]["cuota"]);
                }
                if (dt_con_40_nue.Rows[0]["cuota"] != DBNull.Value)
                {
                    tabla.ConceptosAfectaddos40 += Convert.ToDecimal(dt_con_40_nue.Rows[0]["cuota"]);
                }
                tabla.ConceptosAfectaddos40 += tabla.OtrosConceptosAfectaddos;
                tabla.RetribucionMensual = Convert.ToDecimal(dt_691.Rows[0]["li6_hab"]);
                tabla.MontoAutorizado30 = Decimal.Round(tabla.RetribucionMensual * Convert.ToDecimal(.30), 2);
                tabla.MontoAutorizado40 = Decimal.Round(tabla.RetribucionMensual * Convert.ToDecimal(.40), 2);
                if (tabla.MontoAutorizado30 - tabla.ConceptosAfectaddos30 > 0)
                {
                    decimal haber_neto_30 = tabla.RetribucionMensual - (tabla.MontoAutorizado30 + tabla.ConceptosAfectaddos30);
                    decimal control_30 = haber_neto_30 - tabla.smvm;
                    if (control_30 < 0)
                    {
                        tabla.CuotaMaximoa30 = (tabla.RetribucionMensual - tabla.ConceptosAfectaddos30) - tabla.smvm;
                        tabla.Control30 = "Ajuste: " + Math.Round((tabla.MontoAutorizado30 - tabla.ConceptosAfectaddos30) - ((tabla.RetribucionMensual - tabla.ConceptosAfectaddos30) - tabla.smvm), 2).ToString();
                    }
                    else
                    {
                        tabla.CuotaMaximoa30 = tabla.MontoAutorizado30 - tabla.ConceptosAfectaddos30;
                        tabla.Control30 = "Sin Novedad";
                    }
                }
                else
                {
                    tabla.CuotaMaximoa30 = tabla.MontoAutorizado30 - tabla.ConceptosAfectaddos30;
                    tabla.Control30 = "Sin Disponible";
                }
                if (tabla.MontoAutorizado40 - tabla.ConceptosAfectaddos40 > 0)
                {
                    decimal haber_neto_40 = tabla.RetribucionMensual - (tabla.MontoAutorizado40 + tabla.ConceptosAfectaddos40);
                    decimal control_40 = haber_neto_40 - tabla.smvm;
                    if (control_40 < 0)
                    {
                        tabla.CuotaMaximoa40 = (tabla.RetribucionMensual - tabla.ConceptosAfectaddos40) - tabla.smvm;
                        tabla.Control40 = "Ajuste: " + Math.Round((tabla.MontoAutorizado40 - tabla.ConceptosAfectaddos40) - ((tabla.RetribucionMensual - tabla.ConceptosAfectaddos40) - tabla.smvm), 2).ToString();
                    }
                    else
                    {
                        tabla.CuotaMaximoa40 = tabla.MontoAutorizado40 - tabla.ConceptosAfectaddos40;
                        tabla.Control40 = "Sin Novedad";
                    }
                }
                else
                {
                    tabla.CuotaMaximoa40 = tabla.MontoAutorizado40 - tabla.ConceptosAfectaddos40;
                    tabla.Control40 = "Sin Disponible";
                }
                return tabla;
            }

        }
    }
}