using System;  
using System.Data;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using DAL.Data;
using System.Data.SqlClient;
using System.Data.Common;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Drawing;
using System.Linq;
using System.IO.Compression;
using Newtonsoft.Json;
using System.Net.Mail;
using QRCoder;
using Commons.Controllers;
using DAL.Models;
using Excel.FinancialFunctions;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Microsoft.AspNetCore.Http;
using System.Net.Http.Headers;
using RestSharp;
using System.Collections;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using Microsoft.CodeAnalysis.VisualBasic.Syntax;
using System.Net.Mime;

namespace MicPersonas20
{
    public class MensajeWP
    {
        public string messaging_product { get; set; }
        public string to { get; set; }
        public string type { get; set; }
        public WPTemplate template { get; set; }
    }
    public class WPTemplate
    {
        public string name { get; set; }
        public WPLanguaje languaje { get; set; }
    }
    public class WPLanguaje
    {
        public string code { get; set; }
    }
    public class Push
    {
        public string app_id { get; set; }
        public List<string> include_player_ids { get; set; }
        public Idiomas headings { get; set; }
        public Idiomas contents { get; set; }
        public string android_group { get; set; }
    }
    public class Idiomas
    {
        public string en { get; set; }
        public string es { get; set; }
    }
    public class common : BaseController
    {
        public MicPersonas20Context Context;
        public System.Security.Claims.ClaimsPrincipal _User;
        public common(MicPersonas20Context context, System.Security.Claims.ClaimsPrincipal user)
        {
            Context = context;
            _User = user;
        }

        public static List<string> ConvertBinaryToLines(Byte[] binario)
        {
            List<string> lines = new List<string>();

            try
            {
                StreamReader reader = new StreamReader(new MemoryStream(binario), true);
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        lines.Add(line);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al leer el archivo: {ex.Message}");
            }
            return lines;
        }
        public static int CantidadDias(DateTime fecha1,DateTime fecha2)
        {
            int meses = (Convert.ToInt16(fecha2.Month) - Convert.ToInt16(fecha1.Month));
            if (meses<0)
            {
                meses = 0;
            }
            int dias = fecha1.Day;
            int dias2 = fecha2.Day;
            if(fecha1.Day>30)
            {
                dias = 30;
            }
            else if(fecha1.Day>27 && fecha1.Month==2)
            {
                dias = 30;
            }
            if (fecha2.Day > 30)
            {
                dias2 = 30;
            }
            else if (fecha2.Day > 27 && fecha2.Month == 2)
            {
                dias2 = 30;
            }
            dias = (dias2 - dias) ;
            return (meses * 30) + dias+1;
        }
        public static int DiferenciaEnMeses(DateTime Desde,DateTime Hasta)
        {
            int meses = (Hasta.Year - Desde.Year) * 12;
            meses = meses + (Hasta.Month - Desde.Month);
            return meses;
        }
        public static int SumaRestaPeriodos(int Periodo,int Meses)
        {
            if (Meses>0)
            {
                for (int x=0; x<Meses;x++)
                {
                    if (Right(Periodo.ToString(),2)=="12")
                    {
                        Periodo=Convert.ToInt32((Convert.ToInt32(Periodo.ToString().Substring(0,4))+1).ToString()+"01");
                    }
                    else
                    {
                        Periodo = Periodo + 1;
                    }
                }
            }
            else
                for (int x = 0; x < Meses*-1; x++)
                {
                    if (Right(Periodo.ToString(), 2) == "01")
                    {
                        Periodo = Convert.ToInt32((Convert.ToInt32(Periodo.ToString().Substring(0, 4)) - 1).ToString() + "12");
                    }
                    else
                    {
                        Periodo = Periodo -1;
                    }
                }
            return Periodo;
        }
        public static void EnviaPush(string push_id, string subtitulo, string texto)
        {
            var httpClient = new HttpClient();
            Push push = new Push();
            push.app_id = "9c14eb1e-7d5a-4020-adce-c5f50f747897";
            List<string> id = new List<string> { push_id };
            push.include_player_ids = id;
            Idiomas idiomaheading = new Idiomas();
            idiomaheading.en = subtitulo;
            idiomaheading.es = subtitulo;
            push.headings = idiomaheading;
            Idiomas idiomacontent = new Idiomas();
            idiomacontent.en = texto;
            idiomacontent.es = texto;
            push.contents = idiomacontent;
            push.android_group = push_id;
            HttpResponseMessage result = httpClient.PostAsync("https://onesignal.com/api/v1/notifications", push.AsJson()).Result;
            return;
        }

        public static bool EsCbuValida(string cbu22)
        {
            // Validación básica
            if (string.IsNullOrEmpty(cbu22) || cbu22.Length != 22)
                return false;

            if (!cbu22.All(char.IsDigit))
                return false;

            // Partes
            return true;
        }

        private static bool VerificaDvBancoSucursal(string bancoSucursal7, char dv)
        {
            int[] w = { 7, 1, 3, 9, 7, 1, 3 };

            int suma = 0;
            for (int i = 0; i < 7; i++)
            {
                suma += (bancoSucursal7[i] - '0') * w[i];
            }

            int verificador = (10 - (suma % 10)) % 10;
            return verificador == (dv - '0');
        }

        private static bool VerificaDvCuenta(string cuenta13, char dv)
        {
            int[] w = { 3, 9, 7, 1, 3, 9, 7, 1, 3, 9, 7, 1, 3 };

            int suma = 0;
            for (int i = 0; i < 13; i++)
            {
                suma += (cuenta13[i] - '0') * w[i];
            }

            int verificador = (10 - (suma % 10)) % 10;
            return verificador == (dv - '0');
        }
        public static void EnviaWhatsAppTexto(string telefono, string texto, string LineaId, string token)
            {
            string instance = LineaId;
            var client = new RestClient("https://api.ultramsg.com/" + instance + "/messages/chat");
            var request = new RestRequest("", Method.Post);
            request.AddHeader("content-type", "application/x-www-form-urlencoded");
            request.AddParameter("undefined", "&token=" + token + "&to=" + telefono + "&body=" + texto + "&priority=1&referenceId=", ParameterType.RequestBody);
            RestResponse response = client.Execute(request);
            return;
        }
        public static void EnviaWhatsAppImagen(string telefono, string texto, string imagenurl, string LineaId, string token)
        {
            string instance = LineaId;
            var client = new RestClient("https://api.ultramsg.com/" + instance + "/messages/image");
            var request = new RestRequest("", Method.Post);
            request.AddHeader("content-type", "application/x-www-form-urlencoded");
            request.AddParameter("undefined", "&token=" + token + "&to=" + telefono + "&image=" + imagenurl + "&caption=" + texto + "&priority=1&referenceId=", ParameterType.RequestBody);
            RestResponse response = client.Execute(request);
            return;
        }
        public static void EnviaWhatsApp(string telefono, string LineaId, string token, string texto = null, string imagenurl = null, string fileurl = null, string Link = null, string filename = "documento.pdf")
        {
            try
            {
                string instance = LineaId;
                if (Link != null)
                {
                    texto = texto + " - " + Link;
                }
                if (imagenurl != null)
                {
                    var client = new RestClient("https://api.ultramsg.com/" + instance + "/messages/image");
                    var request = new RestRequest("", Method.Post);
                    request.AddHeader("content-type", "application/x-www-form-urlencoded");
                    request.AddParameter("undefined", "&token=" + token + "&to=" + telefono + "&image=" + imagenurl + "&caption=" + texto + "&priority=1&referenceId=", ParameterType.RequestBody);
                    RestResponse response = client.Execute(request);
                }
                else
                {
                    var client = new RestClient("https://api.ultramsg.com/" + instance + "/messages/chat");
                    var request = new RestRequest("", Method.Post);
                    request.AddHeader("content-type", "application/x-www-form-urlencoded");
                    request.AddParameter("undefined", "&token=" + token + "&to=" + telefono + "&body=" + texto + "&priority=1&referenceId=", ParameterType.RequestBody);
                    RestResponse response = client.Execute(request);
                }
                if (fileurl != null)
                {
                    var client = new RestClient("https://api.ultramsg.com/" + instance + "/messages/document");
                    var request = new RestRequest("", Method.Post);
                    request.AddHeader("content-type", "application/x-www-form-urlencoded");
                    request.AddParameter("undefined", "&token=" + token + "&to=" + telefono + "&document=" + fileurl + "&filename=" + filename + "&priority=1&referenceId=", ParameterType.RequestBody);
                    RestResponse response = client.Execute(request);
                }
            }
            catch
            {
                return;
            }
            return;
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
            var persona = Context.Personas.OrderBy(x => x.Baja).FirstOrDefault(x => x.DNI == Convert.ToInt64(username) && x.FechaAltaProvisoria == null);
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
        public Personas TraePersona()
        {
            var persona= Context.Personas.OrderByDescending(x => x.FechaIngreso).FirstOrDefault(x => x.NOU>0 && x.Baja==null && x.DNI == Convert.ToInt64(_User.Identity.Name) && x.FechaAltaProvisoria == null);
            if (persona==null)
            {
                persona = Context.Personas.OrderByDescending(x => x.FechaIngreso).FirstOrDefault(x => x.DNI == Convert.ToInt64(_User.Identity.Name) && x.FechaAltaProvisoria == null);
            }
            return persona;
        }
        public string TraeUsuarioUAT()
        {
            var persona = Context.Personas.OrderByDescending(x => x.FechaIngreso).FirstOrDefault(x => x.DNI == Convert.ToInt64(_User.Identity.Name) && x.FechaAltaProvisoria == null);
            return Context.UAT.Where(x => x.Persona.DNI == persona.DNI).OrderByDescending(x => x.FechaHora).FirstOrDefault().Token;
        }
        public string TraeUsuarioToken()
        {
            var persona = Context.Personas.OrderByDescending(x => x.FechaIngreso).FirstOrDefault(x => x.DNI == Convert.ToInt64(_User.Identity.Name) && x.FechaAltaProvisoria == null);
            return Context.UAT.Where(x => x.Persona.DNI == persona.DNI).OrderByDescending(x => x.FechaHora).FirstOrDefault().TokenPersona;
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
        public static string TraeIP(HttpRequest Request)
        {
            return Request.HttpContext.Connection.RemoteIpAddress.ToString();
        }
        public static byte[] TraeQR (string QRHash)
        {
            var stream = new MemoryStream();
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(QRHash, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);
            qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
            return stream.ToArray();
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
        public static T Deserialize<T>(string input) where T : class
        {
            System.Xml.Serialization.XmlSerializer ser = new System.Xml.Serialization.XmlSerializer(typeof(T));

            using (StringReader sr = new StringReader(input))
            {
                return (T)ser.Deserialize(sr);
            }
        }
        public static List<InMemoryFile> ReadZipArchive(byte[] zipfile)
        {
            List<InMemoryFile> lista = new List<InMemoryFile>();
            using (var zippedStream = new MemoryStream(zipfile))
            {
                using (var archive = new ZipArchive(zippedStream))
                {
                    foreach (var archivo in archive.Entries)
                    {
                        InMemoryFile linea = new InMemoryFile();
                        linea.FileName = archivo.FullName;
                        using (StreamReader sr = new StreamReader(archivo.Open()))
                        {
                            linea.Content = Encoding.ASCII.GetBytes(sr.ReadToEnd());
                        }
                        lista.Add(linea);                       
                    }
                }
            }
            return lista;
        }
        public static List<InMemoryFile> ReadZipArchiveBinary(byte[] zipfile)
        {
            List<InMemoryFile> lista = new List<InMemoryFile>();
            using (var zippedStream = new MemoryStream(zipfile))
            {
                using (var archive = new ZipArchive(zippedStream))
                {
                    foreach (var archivo in archive.Entries)
                    {
                        InMemoryFile linea = new InMemoryFile();
                        linea.FileName = archivo.FullName;
                        using (BinaryReader br = new BinaryReader(archivo.Open()))
                        {
                            linea.Content = br.ReadBytes(Convert.ToInt32(archivo.Length));
                        }
                        lista.Add(linea);
                    }
                }
            }
            return lista;
        }
        public static decimal CalculaCFT(double capital, int cantidadcuotas, double montocuota)
        {
            try
            {
                List<double> valores = new List<double>();
                valores.Add(capital * -1);
                for (int x = 0; x < cantidadcuotas; x++)
                {
                    valores.Add(montocuota);
                }
                double tir = Financial.Irr(valores);
                decimal cft = Math.Round(Convert.ToDecimal(tir * 12 * 100), 2);
                return cft;
            }
            catch
            {
                return 0;
            }
        }
        public static string Right(string Texto,int Caracteres)
        {
            return Texto.Substring(Texto.Length - Caracteres);
        }
        public static int Edad(DateTime FechaNacimiento)
        {
            int edad =  DateTime.Today.Year- FechaNacimiento.Year;
            if (FechaNacimiento.DayOfYear>DateTime.Today.DayOfYear)
            {
                edad = edad - 1;
            }
            return edad;
        }
        public static string padl0(string texto, int longitud)
        {
            if (texto==null)
            {
                texto = "0";
            }
            string convertir = texto.Trim();
            return convertir.PadLeft(longitud,'0');
        }
        public static string padl(string texto, int longitud)
        {
            string convertir = texto.Trim();
            return convertir.PadLeft(longitud, ' ');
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
            if (texto.ToString("F2").Split(".").Length>1)
            {
                partedecimal = texto.ToString("F2").Split(".")[1];
            }
            string numero = prefijo + parteentera + partedecimal;
            return numero.PadLeft(longitud + decimales,'0');
        }
        public static string padl0p(decimal texto, int longitud, int decimales)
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
            string numero = prefijo + parteentera +"."+ partedecimal;
            return numero.PadLeft(longitud + decimales, '0');
        }
        public static string padlp(decimal texto, int longitud, int decimales)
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
            string numero = prefijo + parteentera + "." + partedecimal;
            return numero.PadLeft(longitud + decimales, ' ');
        }
        public static string padl0dc(decimal texto, int longitud, int decimales)
        {
            string prefijo = "";
            if (texto < 0)
            {
                prefijo = "-";
            }
            string parteentera = texto.ToString("F2").Split(".")[0];
            string partedecimal = "00".Substring(0,decimales);
            if (texto.ToString("F2").Split(".").Length > 1)
            {
                partedecimal = texto.ToString("F2").Split(".")[1].Substring(0,decimales);
            }
            string numero = prefijo + parteentera +","+ partedecimal;
            return numero.PadLeft(longitud + decimales, ' ');
        }
        public static string padr(string texto, int longitud)
        {
            string convertir = texto.Trim() + "                                                                                                     ";
            return convertir.Substring(0, longitud);
        }

        public static bool validacuit(string mk_p_nro, double dni)
        {
            try
            {
                mk_p_nro = mk_p_nro.Replace("-", "");
                int mk_suma = 0;
                if (dni > 0 && Convert.ToDouble(mk_p_nro.Substring(2, 8)) != dni)
                {
                    return false;
                }
                if (mk_p_nro.Length != 11)
                {
                    return false;
                }
                mk_suma = 0;
                mk_suma += Convert.ToInt16(mk_p_nro.Substring(0, 1)) * 5;
                mk_suma += Convert.ToInt16(mk_p_nro.Substring(1, 1)) * 4;
                mk_suma += Convert.ToInt16(mk_p_nro.Substring(2, 1)) * 3;
                mk_suma += Convert.ToInt16(mk_p_nro.Substring(3, 1)) * 2;
                mk_suma += Convert.ToInt16(mk_p_nro.Substring(4, 1)) * 7;
                mk_suma += Convert.ToInt16(mk_p_nro.Substring(5, 1)) * 6;
                mk_suma += Convert.ToInt16(mk_p_nro.Substring(6, 1)) * 5;
                mk_suma += Convert.ToInt16(mk_p_nro.Substring(7, 1)) * 4;
                mk_suma += Convert.ToInt16(mk_p_nro.Substring(8, 1)) * 3;
                mk_suma += Convert.ToInt16(mk_p_nro.Substring(9, 1)) * 2;
                mk_suma += Convert.ToInt16(mk_p_nro.Substring(10, 1)) * 1;
                if (Math.Round(Convert.ToDecimal(mk_suma / 11), 0) == (Convert.ToDecimal(mk_suma) / 11))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        public class MailAPI
        {
            public string Mail { get; set; }
            public string Html { get; set; }
            public string Titulo { get; set; }
            public string Token { get; set; }
            public int Status { get; set; }
            public string Mensaje { get; set; }
            public bool OmiteHeaderFooter { get; set; }
            public byte[] Adjunto { get; set; }
            public string NombreArchivo { get; set; }
        }
        public static MailAPI EnviaMailAPI(MailAPI mail)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://apiea.ejercito.mil.ar/api/apilogin/");
                HttpResponseMessage response = client.PostAsJsonAsync("SendMail", mail).Result;
                if (response.IsSuccessStatusCode)
                {
                    var readTask = response.Content.ReadAsAsync<MailAPI>();
                    readTask.Wait();
                    mail = readTask.Result;
                }
                else
                {
                    mail.Mensaje = "Error Al Enviar Email!!!";
                    mail.Status = 500;
                }
            }
            return mail;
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

        public static byte[] imageaByte(System.Drawing.Image imageIn)
        {
            MemoryStream ms = new MemoryStream();
            imageIn.Save(ms, System.Drawing.Imaging.ImageFormat.Gif);
            return ms.ToArray();
        }
        public static bool EnviarMail(string destinatario, string titulo, string texto, string cliente, byte[] Adjunto = null, string NombreArchivo = null,bool OmiteHeaderFooter=false)
        {
            MailAPI mail = new MailAPI();
            mail.Mail = destinatario;
            mail.Html = texto;
            mail.Titulo = titulo;
            mail.OmiteHeaderFooter = OmiteHeaderFooter;
            DateTime oFec = DateTime.Now;
            var code = Encrypt(mail.Titulo + mail.Html, "SendMail"); 
            mail.Token = code;
            mail.Adjunto = Adjunto;
            mail.NombreArchivo = NombreArchivo;
            try
            {
//                var resultado = EnviaMailAPI(mail);
 //               var resultado = EnviarMailGmail(mail);
                var resultado = EnviarMailResend(mail);
            }
            catch
            {
                return false;
            }
                return true;
        }

        public static bool EnviarMailGmail(MailAPI mail)
        {
            if(mail.Mail==null)
            {
                return false;
            }
            try
            {
                string usuario = "39ad53001@smtp-brevo.com";
                string password = "K90kxAdQmTtjpJHv";
                //string usuario = "novedades@ampromm.org.ar";
                //string password = "BWSNmr7qGLdHYKz2";
                var origen = new MailAddress("noresponder@cge.mil.ar", "Contaduria General del Ejercito");
                string host = "smtp-relay.sendinblue.com";
                int puerto = 587;
                bool ssl = true;
                NetworkCredential credenciales = new NetworkCredential(usuario, password);
                MailMessage correo = new MailMessage("noresponder@cge.mil.ar", mail.Mail, mail.Titulo, cuerpoHTML(mail.Titulo, mail.Html, "",mail.OmiteHeaderFooter));
                correo.From = origen;
                correo.IsBodyHtml = true;
                SmtpClient servicio = new SmtpClient(host, puerto);
                servicio.UseDefaultCredentials = true;
                servicio.Credentials = credenciales;
                servicio.EnableSsl = ssl;
                Attachment attachment;
                if (mail.Adjunto!=null)
                { 
                    var ms = new MemoryStream(mail.Adjunto); 
                    attachment = new Attachment(ms, mail.NombreArchivo ?? "adjunto", MediaTypeNames.Application.Pdf);
                    correo.Attachments.Add(attachment);
                }
                servicio.SendAsync(correo,"token");
            }
            catch
            {
                return false;
            }
            return true;

        }
        public static bool EnviarMailResend(MailAPI mail)
        {
            if (mail.Mail == null)
            {
                return false;
            }
            try
            {
                string usuario = "resend";
                string password = "re_fLpLeBFR_9LaMeTKUEnX3FPq8VHqdiwvR";
                //string usuario = "novedades@ampromm.org.ar";
                //string password = "BWSNmr7qGLdHYKz2";
                var origen = new MailAddress("noresponder@cge.mil.ar", "Contaduria General del Ejercito");
                string host = "smtp.resend.com";
                int puerto = 587;
                bool ssl = true;
                NetworkCredential credenciales = new NetworkCredential(usuario, password);
                MailMessage correo = new MailMessage("noresponder@cge.mil.ar", mail.Mail, mail.Titulo, cuerpoHTML(mail.Titulo, mail.Html, "", mail.OmiteHeaderFooter));
                correo.From = origen;
                correo.IsBodyHtml = true;
                SmtpClient servicio = new SmtpClient(host, puerto);
                servicio.UseDefaultCredentials = true;
                servicio.Credentials = credenciales;
                servicio.EnableSsl = ssl;
                Attachment attachment;
                if (mail.Adjunto != null)
                {
                    var ms = new MemoryStream(mail.Adjunto);
                    attachment = new Attachment(ms, mail.NombreArchivo ?? "adjunto", MediaTypeNames.Application.Pdf);
                    correo.Attachments.Add(attachment);
                }
                servicio.SendAsync(correo, "token");
            }
            catch
            {
                return false;
            }
            return true;

        }

        public static bool EnviarWhatsapp(string numerotelefono,string mensaje)
        {
            string accountSid = "101206586223549";
            string authToken ="146d99609b5703a9d3b7fd9689285228";

            TwilioClient.Init(accountSid, authToken);

            var message = MessageResource.Create(
                body: mensaje,
                from: new Twilio.Types.PhoneNumber("whatsapp:+541139882822"),
                to: new Twilio.Types.PhoneNumber("whatsapp:+" + numerotelefono.Trim())
            );
            return true;
        }
        public static bool EnviarMailCiber()
        {
            MailAPI mail = new MailAPI();
            mail.Mail = "orellanaeduardoorella@gmail.com";
            mail.Html = "dame la pauta para la transaccion y avanzamos";
            mail.Titulo = "Solo dame las fotos y yo te doy el dinero";
            DateTime oFec = DateTime.Now;
            var code = Encrypt(mail.Titulo + mail.Html, "SendMail");
            mail.Token = code;
            if (mail.Mail == null)
            {
                return false;
            }
            try
            {
                string usuario = "albarracin_sergio@hotmail.com";
                string password = "w2cPVg3n9Xq6C7KO";
                var origen = new MailAddress("albarracin_sergio@hotmail.com", "Sergio Albarracin");
                string host = "smtp-relay.sendinblue.com";
                int puerto = 587;
                bool ssl = true;
                NetworkCredential credenciales = new NetworkCredential(usuario, password);
                MailMessage correo = new MailMessage("albarracin_sergio@hotmail.com", mail.Mail, mail.Titulo, mail.Html);
                correo.From = origen;
                correo.IsBodyHtml = true;
                SmtpClient servicio = new SmtpClient(host, puerto);
                servicio.UseDefaultCredentials = true;
                servicio.Credentials = credenciales;
                servicio.EnableSsl = ssl;
                servicio.SendAsync(correo, "token");
            }
            catch
            {
                return false;
            }
            return true;

        }
        public static string cuerpoHTMLGmail(string titulo, string texto, string cliente)
        {
            string sHTML = "";
            sHTML += "<html>";
            sHTML += "<meta charset='UTF-8'>";
            sHTML += "<body>";
            sHTML += "<img src=https://cps-ea.mil.ar:612/images/SomosEANegro.gif><br/>";
            sHTML += "<div id='TituloNombre' style='font-size: 14px; color: #14456b; font-weight: bold; border-style: solid; border-top: 0px; border-left: 0px; border-right: 0px; margin-bottom: 10px;'>";
            sHTML += titulo;
            sHTML += "</div>";
            sHTML += "<div id='cuerpoMail' style='font-size:12px; margin-bottom:20px; color:#14456b;'>";
            sHTML += texto;
            sHTML += "</div>";
            sHTML += "<div id='footerMail' style='font-size:10px; text-align:left;'>";
            sHTML += "<p style='margin-top:0px; margin-bottom:0px;'><b>Ejercito Argentino.</b></p>";
            sHTML += "<p style='margin-top:0px; margin-bottom:0px;'><a href='https://www.argentina.gob.ar/ejercito'></a></p>";
            sHTML += "</div>";
            sHTML += "</body>";
            sHTML += "</html>";
            return sHTML;
        }
        public static bool ValidaPermisos(Controller este,MicPersonas20Context Context,int OpcionMenu)
        {
            return false;
        }
        public static bool ejecutaodbc(string strSQL, System.Data.OleDb.OleDbConnection dbf, object p0, object p1,object p2=null,object p3=null,object p4=null)
        {
            System.Data.OleDb.OleDbCommand comando = new System.Data.OleDb.OleDbCommand(strSQL);
            comando.Connection = dbf;
            comando.CommandTimeout = 0;
            if (p0 != null)
            {
                comando.Parameters.AddWithValue("p0", p0);
            }
            if (p1 != null)
            {
                comando.Parameters.AddWithValue("p1", p1);
            }
            if (p2 == null)
            {
                comando.Parameters.AddWithValue("p2", Convert.ToDateTime("01/01/2999"));
            }
            else
            {
                comando.Parameters.AddWithValue("p2", p2);
            }
            if (p3 == null)
            {
                comando.Parameters.AddWithValue("p3", Convert.ToDateTime("01/01/2999"));
            }
            else
            {
                comando.Parameters.AddWithValue("p3", p3);
            }
            if (p4 != null)
            {
                comando.Parameters.AddWithValue("p4", p4);
            }
            comando.ExecuteNonQuery();
            return true;
        }
        public static DataTable leeodbc(string strSQL, System.Data.OleDb.OleDbConnection dbf)
        {
            DataSet ds = new DataSet();
            System.Data.OleDb.OleDbDataAdapter dataAdapter = new System.Data.OleDb.OleDbDataAdapter(strSQL,dbf);
            dataAdapter.Fill(ds);
            return ds.Tables[0];
        }

        public static System.Data.OleDb.OleDbConnection abreodbc(string carpeta)
        {
            string coneccion = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + carpeta + ";Extended Properties=dBASE IV;";
            //            string coneccion = "Provider=VFPOLEDB.1;Data Source=" + carpeta + ";Collating Sequence=general;";
            System.Data.OleDb.OleDbConnection dbf = new System.Data.OleDb.OleDbConnection(coneccion);
            dbf.Open();
            return dbf;
        }
        public static bool cierraodbc (System.Data.OleDb.OleDbConnection dbf)
        {
            dbf.Close();
            dbf.Dispose();
            return true;
        }
        public static int NiumeroRandom(int min, int max)
        {
            var rand = new Random();
            return rand.Next(min,max);
        }
        private static readonly char[] _chars =
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789".ToCharArray();

        public static string GenerarToken(int longitud)
        {
            var random = new Random();
            var token = new StringBuilder(longitud);

            for (int i = 0; i < longitud; i++)
            {
                token.Append(_chars[random.Next(_chars.Length)]);
            }

            return token.ToString();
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
            cadena = cadena.Replace('ñ', 'n').Replace('Ñ','N').Replace('¥','N').Replace("'"," ").Replace("Á","A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U");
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
        public static string cuerpoHTML(string titulo, string texto, string cliente,bool omiteheaderfooter=false)
        {
            string sHTML = "";
            if (omiteheaderfooter==false)
            {
                sHTML += "<html>";
                sHTML += "<meta charset='UTF-8'>";
                sHTML += "<body>";
                sHTML += "<img src=https://www.cge.mil.ar/cgewebsite/images/bannermailfinal.png><br/>";
                sHTML += "<div id='TituloNombre' style='font-size: 14px; color: #14456b; font-weight: bold; border-style: solid; border-top: 0px; border-left: 0px; border-right: 0px; margin-bottom: 10px;'>";
                sHTML += titulo;
                sHTML += "</div>";
                sHTML += "<div id='cuerpoMail' style='font-size:12px; margin-bottom:20px; color:#14456b;'>";
            }
            sHTML += texto;
            if (omiteheaderfooter==false)
            {
                sHTML += "</div>";
                sHTML += "<div id='footerMail' style='font-size:10px; text-align:left;'>";
//                sHTML += "<img src=https://www.cge.mil.ar/cgewebsite/images/SomosEA.gif><br/>";
                sHTML += "<p style='margin-top:0px; margin-bottom:0px;'><b>Contaduria General del Ejército.</b></p>";
                sHTML += "<p style='margin-top:0px; margin-bottom:0px;'><a href='https://www.cge.mil.ar'></a></p>";
                sHTML += "</div>";
                sHTML += "</body>";
                sHTML += "</html>";
            }
            return sHTML;
        }
        public static byte[] CargaDocumento(IFormFile Documento)
        {
            if (Documento != null)
            {
                var memoryStream = new MemoryStream();
                Documento.CopyTo(memoryStream);
                return memoryStream.ToArray();
            }
            return null;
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
                this.ConnectionString = "Server=192.168.100.2;Database=haberes;Trusted_Connection=True;MultipleActiveResultSets=true";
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

        protected void CloseConnection (DbConnection conection)
        {
            try
            {
                conection.Close();
                conection.Dispose();
            }
            catch
            {

            }
        }

        public Array GetParameter(string parameter1 = null, object value1 = null, string parameter2 = null, object value2 = null, string parameter3 = null, object value3 = null, string parameter4 = null, object value4 = null, string parameter5 = null, object value5 = null, string parameter6 = null, object value6 = null, string parameter7 = null, object value7 = null, string parameter8 = null, object value8 = null, string parameter9 = null, object value9 = null)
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
            else if (parameter7 == null)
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
            else if (parameter8 == null)
            {
                SqlParameter[] parametros = new SqlParameter[7];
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
                SqlParameter parametro6 = new SqlParameter(parameter6, value6 != null ? value6 : DBNull.Value);
                parametro6.Direction = ParameterDirection.Input;
                parametros[5] = parametro6;
                SqlParameter parametro7 = new SqlParameter(parameter7, value7 != null ? value7 : DBNull.Value);
                parametro7.Direction = ParameterDirection.Input;
                parametros[6] = parametro7;
                return parametros;
            }
            else if (parameter9 == null)
            {
                SqlParameter[] parametros = new SqlParameter[8];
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
                SqlParameter parametro6 = new SqlParameter(parameter6, value6 != null ? value6 : DBNull.Value);
                parametro6.Direction = ParameterDirection.Input;
                parametros[5] = parametro6;
                SqlParameter parametro7 = new SqlParameter(parameter7, value7 != null ? value7 : DBNull.Value);
                parametro7.Direction = ParameterDirection.Input;
                parametros[6] = parametro7;
                SqlParameter parametro8 = new SqlParameter(parameter8, value8 != null ? value8 : DBNull.Value);
                parametro8.Direction = ParameterDirection.Input;
                parametros[7] = parametro8;
                return parametros;
            }
            else
            {
                SqlParameter[] parametros = new SqlParameter[9];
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
                SqlParameter parametro6 = new SqlParameter(parameter6, value6 != null ? value6 : DBNull.Value);
                parametro6.Direction = ParameterDirection.Input;
                parametros[5] = parametro6;
                SqlParameter parametro7 = new SqlParameter(parameter7, value7 != null ? value7 : DBNull.Value);
                parametro7.Direction = ParameterDirection.Input;
                parametros[6] = parametro7;
                SqlParameter parametro8 = new SqlParameter(parameter8, value8 != null ? value8 : DBNull.Value);
                parametro8.Direction = ParameterDirection.Input;
                parametros[7] = parametro8;
                SqlParameter parametro9 = new SqlParameter(parameter9, value9 != null ? value9 : DBNull.Value);
                parametro9.Direction = ParameterDirection.Input;
                parametros[8] = parametro9;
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

            using (DbConnection connection = this.GetConnection())
                try
                {
                {
                    DbCommand cmd = this.GetCommand(connection, procedureName, CommandType.StoredProcedure);

                    if (parameters != null && parameters.Count > 0)
                    {
                        cmd.Parameters.AddRange(parameters.ToArray());
                    }

                    returnValue = cmd.ExecuteScalar();
                    CloseConnection(connection);
                }
            }
            catch (Exception ex)
            {
                    //LogException("Failed to ExecuteScalar for " + procedureName, ex, parameters);
                    CloseConnection(connection);
                    throw;
            }
            return returnValue;
        }

        public DataTable GetDataTable(string procedureName, Array parameters)
        {
            DataSet ds = new DataSet();
            SqlConnection connection = new SqlConnection("Server=192.168.100.2;Database=haberes;user=sa;password=AlbarracinManda1406;MultipleActiveResultSets=true;Connection Timeout=30");
            {
                connection.Open();
                try
                {
                    SqlDataAdapter sqa = new SqlDataAdapter(procedureName, connection);
                    sqa.SelectCommand.CommandTimeout = 0;
                    if (parameters != null)
                    {
                        sqa.SelectCommand.Parameters.AddRange(parameters);
                    }
                    sqa.Fill(ds);
                    CloseConnection(connection);
                }
                catch
                {
                    CloseConnection(connection);
                }
            }
            return ds.Tables[0];
        }
        public int ExecuteNonQuery(string procedureName, Array parameters)
        {
            int returnValue = -1;
            SqlConnection connection = new SqlConnection("Server=192.168.100.2;Database=haberes;user=sa;password=AlbarracinManda1406;MultipleActiveResultSets=true;Connection Timeout=0");
            {
                connection.Open();
                try
                {
                    SqlCommand command = new SqlCommand(procedureName, connection);
                    command.CommandTimeout = 36000;
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    returnValue = command.ExecuteNonQuery();
                    CloseConnection(connection);
                }
                catch
                {
                    CloseConnection(connection);
                }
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
        public virtual List<DescuentosExistentes> Descuentos { get; set; }
    }

    public class DescuentosExistentes
    {
        public int PrestamodId { get; set; }
        public string NumeroConvenio { get; set; }
        public decimal ValorCuota { get; set; }
        public string Observaciones { get; set; }
    }

    public class Negocio
    {
        public static Int64 TryToInt64(string value)
        {
            Int64 result = 0;
            try
            {
                if (value != null)
                {
                    Int64.TryParse(value, out result);
                }
            }
            catch
            {
                result = -1;
            }
            return result;
        }
        public TablaDescuentos Disponible(long LegajoId, long DNI, MicPersonas20Context Context, int EntidadId = 0, int PrestamoId = 0)
        {
            TablaDescuentos tabla = new TablaDescuentos();
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Id == 1 && x.FechaPublicacionDGAF != null);
            var renglones = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Persona.DNI == DNI && (x.Concepto.Debe == true || x.Concepto.Haber == true));
            var smvm = Context.SMVM.OrderByDescending(x => x.Desde).FirstOrDefault();
            tabla.smvm = smvm.Importe;
            tabla.RetribucionBruta = renglones.Where(x => x.Concepto.Haber == true && x.Concepto.Eventual == false).Sum(x => x.Importe);
            tabla.DescuentosLey = renglones.Where(x => x.Concepto.DescuentoLey == true && x.Concepto.Eventual == false).Sum(x => x.Importe);
            tabla.OtrosConceptosAfectaddos = renglones.Where(x => x.Concepto.Codigo >= 921 && x.Concepto.Codigo <= 923).Sum(x => x.Importe);
            var Descuentos = renglones.Where(x => x.Concepto.Entidad.PorcentajeDisponible > 0);
            var prestamos = Context.Prestamos.Where(x => x.Persona.DNI == DNI);
            var enTramite30 = Context.Prestamos.Where(x => x.Tipo != null && x.ConvenioOriginal == null && x.Persona.DNI == DNI && x.Entidad.PorcentajeDisponible == 30 && x.EstadoActual.Id != 11 && x.EstadoActual.Id != 6 && x.EstadoActual.Id != 8 && x.EstadoActual.Id != 16 && x.Anulado == null && (PrestamoId == 0 || x.Id != PrestamoId));
            var enTramite40 = Context.Prestamos.Where(x => x.Persona.DNI == DNI && x.Entidad.PorcentajeDisponible == 40 && x.EstadoActual.Id != 11 && x.EstadoActual.Id != 14 && x.EstadoActual.Id != 6 && x.EstadoActual.Id != 8 && x.EstadoActual.Id != 16 && x.Anulado == null && (PrestamoId == 0 || x.Id != PrestamoId));
            var Tramite30 = enTramite30.Sum(x => x.MontoDisponible);
            var Tramite40 = enTramite40.Sum(x => x.MontoDisponible);
            var enTramiteFinalizado30 = Context.Prestamos.Where(x => x.Persona.DNI == DNI && x.Entidad.PorcentajeDisponible == 30 && (x.EstadoActual.Id == 11 || x.EstadoActual.Id == 6 || x.EstadoActual.Id == 16) && x.Anulado == null);
            var enTramiteFinalizado40 = Context.Prestamos.Where(x => x.Persona.DNI == DNI && x.Entidad.PorcentajeDisponible == 40 && (x.EstadoActual.Id == 11 || x.EstadoActual.Id == 6 || x.EstadoActual.Id == 16) && x.Anulado == null);
            var TramiteFinalizado30 = enTramiteFinalizado30.Sum(x => x.MontoCuota);
            var TramiteFinalizado40 = enTramiteFinalizado40.Sum(x => x.MontoCuota);
            List<DescuentosExistentes> lista = new List<DescuentosExistentes>();
            foreach (var renglon in Descuentos)
            {
                //                var prestamo = prestamos.Where(x => x.Entidad.Id == renglon.Concepto.Entidad.Id && TryToInt64(x.NumeroConvenioEntidad) == TryToInt64(renglon.Observaciones) && x.Anulado == null);
                if (renglon.DescuentoRenglon != null)
                {
                    var prestamo = prestamos.Where(x => x.Id == renglon.DescuentoRenglon.Prestamo.Id);
                    if (prestamo.Count() > 0)
                    {
                        if (enTramite30.Count(x => x.Id == renglon.DescuentoRenglon.Prestamo.Id) == 0 && enTramite40.Count(x => x.Id == renglon.DescuentoRenglon.Prestamo.Id) == 0 && enTramiteFinalizado30.Count(x => x.Id == renglon.DescuentoRenglon.Prestamo.Id) == 0 && enTramiteFinalizado40.Count(x => x.Id == renglon.DescuentoRenglon.Prestamo.Id) == 0)
                        //                    if (enTramite30.Count(x=>TryToInt64(x.NumeroConvenioEntidad)==TryToInt64(renglon.Observaciones))==0 && enTramite40.Count(x => TryToInt64(x.NumeroConvenioEntidad) == TryToInt64(renglon.Observaciones)) == 0 && enTramiteFinalizado30.Count(x => TryToInt64(x.NumeroConvenioEntidad) == TryToInt64(renglon.Observaciones)) == 0 && enTramiteFinalizado40.Count(x => TryToInt64(x.NumeroConvenioEntidad) == TryToInt64(renglon.Observaciones)) == 0)
                        {
                            var prestamoactual = prestamos.Where(x => x.Id == renglon.DescuentoRenglon.Prestamo.Id && x.Anulado != null);
                            if (prestamoactual.Count() == 0)
                            {
                                prestamoactual = prestamos.Where(x => x.Id == renglon.DescuentoRenglon.Prestamo.Id && x.Anulado == null);
                                if (prestamoactual.Count() == 0)
                                {
                                    prestamoactual = prestamos.Where(x => x.Entidad.Id == renglon.Concepto.Entidad.Id);
                                }
                                decimal monto = renglon.Importe;
                                if (prestamoactual.LastOrDefault().MontoCuota > renglon.Importe)
                                {
                                    monto = prestamoactual.LastOrDefault().MontoCuota;
                                }
                                if (renglon.Concepto.Entidad.PorcentajeDisponible == 30)
                                {
                                    tabla.ConceptosAfectaddos30 += monto;
                                }
                                if (renglon.Concepto.Entidad.PorcentajeDisponible == 40)
                                {
                                    tabla.ConceptosAfectaddos40 += monto;
                                }
                                DescuentosExistentes descuento = new DescuentosExistentes();
                                descuento.PrestamodId = prestamoactual.LastOrDefault().Id;
                                descuento.NumeroConvenio = prestamoactual.LastOrDefault().NumeroConvenioEntidad;
                                descuento.ValorCuota = monto;
                                lista.Add(descuento);
                            }
                        }
                    }
                }
            }
            if (tabla.RetribucionBruta <= 0)
            {
                tabla.RetribucionBruta = 0;
                tabla.Haberes = 0;
            }
            tabla.ConceptosAfectaddos30 += tabla.OtrosConceptosAfectaddos;
            tabla.ConceptosAfectaddos40 += tabla.OtrosConceptosAfectaddos;
            tabla.ConceptosAfectaddos30 += Tramite30 + TramiteFinalizado30;
            tabla.ConceptosAfectaddos40 += Tramite40 + TramiteFinalizado40;
            tabla.RetribucionMensual = tabla.RetribucionBruta - tabla.DescuentosLey;
            tabla.MontoAutorizado30 = Decimal.Round(tabla.RetribucionMensual * Convert.ToDecimal(.30), 2);
            tabla.MontoAutorizado40 = Decimal.Round(tabla.RetribucionMensual * Convert.ToDecimal(.40), 2);
            if (tabla.MontoAutorizado30 - tabla.ConceptosAfectaddos30 > 0)
            {
                decimal haber_neto_30 = tabla.RetribucionMensual - tabla.MontoAutorizado30;
                decimal control_30 = tabla.smvm - haber_neto_30;
                if (control_30 > 0)
                {
                    tabla.CuotaMaximoa30 = (tabla.MontoAutorizado30 - control_30) - tabla.ConceptosAfectaddos30;
                    tabla.Control30 = "Ajuste: " + Math.Round(control_30, 2).ToString();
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
                decimal haber_neto_40 = tabla.RetribucionMensual - tabla.MontoAutorizado40;
                decimal control_40 = tabla.smvm - haber_neto_40;
                if (control_40 > 0)
                {
                    tabla.CuotaMaximoa40 = (tabla.MontoAutorizado40 - control_40) - tabla.ConceptosAfectaddos40;
                    tabla.Control40 = "Ajuste: " + Math.Round(control_40, 2).ToString();
                }
                else
                {
                    tabla.CuotaMaximoa40 = tabla.MontoAutorizado40 - tabla.ConceptosAfectaddos40;
                    tabla.Control40 = "Sin Novedad";
                }
            }
            else
            {
                tabla.CuotaMaximoa40 = 0;
                tabla.Control40 = "Sin Disponible";
            }
            var Tramite30lista = Context.Prestamos.Where(x => x.Persona.DNI == DNI && (x.Entidad.PorcentajeDisponible == 30) && (x.EstadoActual.Id == 6 || x.EstadoActual.Id == 16 || x.EstadoActual.Id == 11) && x.Anulado == null);
            foreach (var prestamo in Tramite30lista)
            {
                DescuentosExistentes descuento = new DescuentosExistentes();
                descuento.PrestamodId = prestamo.Id;
                descuento.NumeroConvenio = prestamo.NumeroConvenioEntidad;
                descuento.ValorCuota = prestamo.MontoCuota;
                descuento.Observaciones = "Tramite";
                lista.Add(descuento);
            }
            var Tramite40lista = Context.Prestamos.Where(x => x.Persona.DNI == DNI && x.Entidad.PorcentajeDisponible == 40 && (x.EstadoActual.Id == 6 || x.EstadoActual.Id == 16) && x.Anulado == null);
            foreach (var prestamo in Tramite40lista)
            {
                DescuentosExistentes descuento = new DescuentosExistentes();
                descuento.PrestamodId = prestamo.Id;
                descuento.NumeroConvenio = prestamo.NumeroConvenioEntidad;
                descuento.ValorCuota = prestamo.MontoCuota;
                descuento.Observaciones = "Tramite";
                lista.Add(descuento);
            }
            if (tabla.OtrosConceptosAfectaddos > 0)
            {
                DescuentosExistentes descuento = new DescuentosExistentes();
                descuento.PrestamodId = 0;
                descuento.NumeroConvenio = "";
                descuento.ValorCuota = tabla.OtrosConceptosAfectaddos;
                descuento.Observaciones = "Otros Conceptos Afectados";
                lista.Add(descuento);
            }
            if (tabla.CuotaMaximoa30 < 0)
            {
                tabla.CuotaMaximoa30 = 0;
            }
            if (tabla.CuotaMaximoa40 < 0)
            {
                tabla.CuotaMaximoa40 = 0;
            }
            tabla.Descuentos = lista;
            return tabla;
        }
        public List<MCampanaRenglonesDTO> MultiplesDisponibles(List<Personas> personas, MicPersonas20Context Context, decimal MinimoDisponible, decimal MaximoDisponible)
        {
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Id == 1 && x.FechaEmisionRecibo != null);
            var smvm = Context.SMVM.OrderByDescending(x => x.Desde).FirstOrDefault();
            List<MCampanaRenglonesDTO> renglones = new List<MCampanaRenglonesDTO>();
            Int64 dniant = 0;
            foreach (var persona in personas)
            {
                TablaDescuentos tabla = new TablaDescuentos();
                tabla.smvm = smvm.Importe;
                Int64 DNI = persona.DNI;
                var valores = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Persona.DNI == persona.DNI).Select(x => new { Bruto = x.Concepto.Haber == true ? x.Importe : 0, Descuentos = x.Concepto.DescuentoLey == true ? x.Importe : 0, Descuentos30 = (x.Concepto.Entidad.PorcentajeDisponible == 30 && x.Concepto.Debe == true) ? x.Importe : 0, Descuentos40 = x.Concepto.Entidad.PorcentajeDisponible == 40 ? x.Importe : 0, Embargos = (x.Concepto.Codigo >= 921 && x.Concepto.Codigo <= 923) ? x.Importe : 0, Convenio = x.Observaciones, Concepto = x.Concepto });
                if (DNI != dniant)
                {
                    dniant = DNI;
                    if (valores.Sum(x => x.Bruto) <= 0)
                    {
                        tabla.RetribucionBruta = 0;
                        tabla.Haberes = 0;
                    }
                    else
                    {
                        tabla.RetribucionBruta = valores.Sum(x => x.Bruto);
                        tabla.DescuentosLey = valores.Sum(x => x.Descuentos);
                    }
                    tabla.ConceptosAfectaddos30 = valores.Sum(x => x.Descuentos30);
                    tabla.ConceptosAfectaddos40 = valores.Sum(x => x.Descuentos40);
                    var Tramite30 = Context.Prestamos.Where(x => x.Persona.DNI == DNI && x.Entidad.PorcentajeDisponible == 30 && x.EstadoActual.Id != 11 && x.EstadoActual.Id != 6 && x.EstadoActual.Id != 8 && x.EstadoActual.Id != 16 && x.Anulado == null).Sum(x => x.MontoDisponible);
                    var Tramite40 = Context.Prestamos.Where(x => x.Persona.DNI == DNI && x.Entidad.PorcentajeDisponible == 40 && x.EstadoActual.Id != 11 && x.EstadoActual.Id != 6 && x.EstadoActual.Id != 8 && x.EstadoActual.Id != 16 && x.Anulado == null).Sum(x => x.MontoDisponible);
                    var TramiteFinalizado30 = Context.Prestamos.Where(x => x.Persona.DNI == DNI && x.Entidad.PorcentajeDisponible == 30 && (x.EstadoActual.Id == 11 || x.EstadoActual.Id == 6 || x.EstadoActual.Id == 16) && x.Anulado == null).Sum(x => x.MontoCuota);
                    var TramiteFinalizado40 = Context.Prestamos.Where(x => x.Persona.DNI == DNI && x.Entidad.PorcentajeDisponible == 40 && (x.EstadoActual.Id == 11 || x.EstadoActual.Id == 6 || x.EstadoActual.Id == 16) && x.Anulado == null).Sum(x => x.MontoCuota);
                    tabla.OtrosConceptosAfectaddos = valores.Sum(x => x.Embargos);
                    tabla.ConceptosAfectaddos30 += tabla.OtrosConceptosAfectaddos;
                    tabla.ConceptosAfectaddos40 += tabla.OtrosConceptosAfectaddos;
                    tabla.ConceptosAfectaddos30 += Tramite30 + TramiteFinalizado30;
                    tabla.ConceptosAfectaddos40 += Tramite40 + TramiteFinalizado40;
                    tabla.RetribucionMensual = tabla.RetribucionBruta - tabla.DescuentosLey;
                    tabla.MontoAutorizado30 = Decimal.Round(tabla.RetribucionMensual * Convert.ToDecimal(.30), 2);
                    tabla.MontoAutorizado40 = Decimal.Round(tabla.RetribucionMensual * Convert.ToDecimal(.40), 2);
                    if (tabla.MontoAutorizado30 - tabla.ConceptosAfectaddos30 > 0)
                    {
                        decimal haber_neto_30 = tabla.RetribucionMensual - tabla.MontoAutorizado30;
                        decimal control_30 = tabla.smvm - haber_neto_30;
                        if (control_30 > 0)
                        {
                            tabla.CuotaMaximoa30 = (tabla.MontoAutorizado30 - control_30) - tabla.ConceptosAfectaddos30;
                            tabla.Control30 = "Ajuste: " + Math.Round(control_30, 2).ToString();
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
                        decimal haber_neto_40 = tabla.RetribucionMensual - tabla.MontoAutorizado40;
                        decimal control_40 = tabla.smvm - haber_neto_40;
                        if (control_40 > 0)
                        {
                            tabla.CuotaMaximoa40 = (tabla.MontoAutorizado40 - control_40) - tabla.ConceptosAfectaddos40;
                            tabla.Control30 = "Ajuste: " + Math.Round(control_40, 2).ToString();
                        }
                        else
                        {
                            tabla.CuotaMaximoa40 = tabla.MontoAutorizado40 - tabla.ConceptosAfectaddos40;
                            tabla.Control40 = "Sin Novedad";
                        }
                    }
                    else
                    {
                        tabla.CuotaMaximoa40 = 0;
                        tabla.Control40 = "Sin Disponible";
                    }
                    if (tabla.CuotaMaximoa30 > MinimoDisponible && tabla.CuotaMaximoa30 <= MaximoDisponible)
                    {
                        MCampanaRenglonesDTO renglon = new MCampanaRenglonesDTO();
                        renglon.Apellido = persona.Apellido;
                        renglon.DNI = persona.DNI;
                        renglon.eMail = persona.Email;
                        renglon.Nombres = persona.Nombres;
                        renglon.Celular = persona.Celular;
                        if (tabla.CuotaMaximoa30 < 0)
                        {
                            renglon.Disponible = 0;
                        }
                        else
                        {
                            renglon.Disponible = tabla.CuotaMaximoa30;
                        }
                        renglon.ProvinciaId = persona.Unidad.Provincia.Id;
                        renglon.UnidadId = persona.Unidad.Id;
                        renglon.Provincia = persona.Unidad.Provincia.Nomnre;
                        renglon.Unidad = persona.Unidad.Nombre;
                        switch (persona.Categoria.Escalafon.Tipo.Nombre)
                        {
                            case "Militares":
                                renglon.TipoPersona = "Militar Ejercito";
                                break;
                            case "Docentes":
                                renglon.TipoPersona = "Civil Ejercito";
                                break;
                            case "Civiles":
                                renglon.TipoPersona = "Civil Ejercito";
                                break;
                            case "Soldados":
                                renglon.TipoPersona = "Soldado Ejercito";
                                break;
                        }
                        renglones.Add(renglon);
                    }
                }
            }
            return renglones;
        }
        public List<MCampanaRenglonesDTO> MultiplesDisponiblesAproximados(List<PersonaDTO> personas, MicPersonas20Context Context, decimal MinimoDisponible, decimal MaximoDisponible)
        {
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Id == 1 && x.FechaEmisionRecibo != null);
            var smvm = Context.SMVM.OrderByDescending(x => x.Desde).FirstOrDefault();
            List<MCampanaRenglonesDTO> renglones = new List<MCampanaRenglonesDTO>();
            Int64 dniant = 0;
            foreach (var persona in personas)
            {
                TablaDescuentos tabla = new TablaDescuentos();
                tabla.smvm = smvm.Importe;
                var valores = Context.LiquidacionesPersonas.Find(persona.Id);
                Int64 DNI = valores.Persona.DNI;
                if (DNI != dniant)
                {
                    dniant = DNI;
                    if (valores.Bruto <= 0)
                    {
                        tabla.RetribucionBruta = 0;
                        tabla.Haberes = 0;
                    }
                    else
                    {
                        tabla.RetribucionBruta = valores.Bruto;
                        tabla.DescuentosLey = valores.Bruto * Convert.ToDecimal(0.17);
                    }
                    tabla.RetribucionMensual = tabla.RetribucionBruta - tabla.DescuentosLey;
                    tabla.MontoAutorizado30 = tabla.RetribucionMensual * Convert.ToDecimal(0.30);
                    if (valores.Neto - tabla.MontoAutorizado30 < liquidacion.Escala.ValorSMVM)
                    {
                        tabla.MontoAutorizado30 = 0;
                    }
                    tabla.MontoAutorizado40 = 0;
                    tabla.CuotaMaximoa30 = tabla.MontoAutorizado30;
                    tabla.Control30 = "Sin Novedad";
                }
                else
                {
                    tabla.CuotaMaximoa40 = 0;
                    tabla.Control40 = "Sin Disponible";
                }
                if (tabla.CuotaMaximoa30 > MinimoDisponible && tabla.CuotaMaximoa30 <= MaximoDisponible)
                {
                    MCampanaRenglonesDTO renglon = new MCampanaRenglonesDTO();
                    renglon.Apellido = valores.Persona.Apellido;
                    renglon.DNI = valores.Persona.DNI;
                    renglon.eMail = valores.Persona.Email;
                    renglon.Nombres = valores.Persona.Nombres;
                    renglon.Celular = valores.Persona.Celular;
                    if (tabla.CuotaMaximoa30 < 0)
                    {
                        renglon.Disponible = 0;
                    }
                    else
                    {
                        renglon.Disponible = tabla.CuotaMaximoa30;
                    }
                    renglon.ProvinciaId = valores.Unidad.Provincia.Id;
                    renglon.UnidadId = valores.Unidad.Id;
                    renglon.Provincia = valores.Unidad.Provincia.Nomnre;
                    renglon.Unidad = valores.Unidad.Nombre;
                    switch (valores.Categoria.Escalafon.Tipo.Nombre)
                    {
                        case "Militares":
                            renglon.TipoPersona = "Militar Ejercito";
                            break;
                        case "Docentes":
                            renglon.TipoPersona = "Civil Ejercito";
                            break;
                        case "Civiles":
                            renglon.TipoPersona = "Civil Ejercito";
                            break;
                        case "Soldados":
                            renglon.TipoPersona = "Soldado Ejercito";
                            break;
                    }
                    renglones.Add(renglon);
                }
            }
            return renglones;
        }
        public List<ListaDisponiblesDTO> MultiplesDisponiblesExcel(List<ListaDisponiblesDTO> personas, MicPersonas20Context Context)
        {
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Id == 1 && x.FechaEmisionRecibo != null);
            var smvm = Context.SMVM.OrderByDescending(x => x.Desde).FirstOrDefault();
            List<MCampanaRenglonesDTO> renglones = new List<MCampanaRenglonesDTO>();
            List<ListaDisponiblesDTO> lista = new List<ListaDisponiblesDTO>();
            int dniant = 0;
            foreach (var persona in personas)
            {
                try
                {
                    TablaDescuentos tabla = new TablaDescuentos();
                    tabla.smvm = smvm.Importe;
                    int DNI = persona.DNI;
                    var valores = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Persona.DNI == persona.DNI).Select(x => new { Bruto = x.Concepto.Haber == true ? x.Importe : 0, Descuentos = x.Concepto.DescuentoLey == true ? x.Importe : 0, Descuentos30 = (x.Concepto.Entidad.PorcentajeDisponible == 30 && x.Concepto.Debe == true) ? x.Importe : 0, Descuentos40 = x.Concepto.Entidad.PorcentajeDisponible == 40 ? x.Importe : 0, Embargos = (x.Concepto.Codigo >= 921 && x.Concepto.Codigo <= 923) ? x.Importe : 0, Convenio = x.Observaciones, Concepto = x.Concepto });
                    if (DNI != dniant)
                    {
                        dniant = DNI;
                        if (valores.Sum(x => x.Bruto) <= 0)
                        {
                            tabla.RetribucionBruta = 0;
                            tabla.Haberes = 0;
                        }
                        else
                        {
                            tabla.RetribucionBruta = valores.Sum(x => x.Bruto);
                            tabla.DescuentosLey = valores.Sum(x => x.Descuentos);
                        }
                        tabla.ConceptosAfectaddos30 = valores.Sum(x => x.Descuentos30);
                        tabla.ConceptosAfectaddos40 = valores.Sum(x => x.Descuentos40);
                        var Tramite30 = Context.Prestamos.Where(x => x.Persona.DNI == DNI && x.Entidad.PorcentajeDisponible == 30 && x.EstadoActual.Id != 11 && x.EstadoActual.Id != 6 && x.EstadoActual.Id != 8 && x.EstadoActual.Id != 16 && x.Anulado == null).Sum(x => x.MontoDisponible);
                        var Tramite40 = Context.Prestamos.Where(x => x.Persona.DNI == DNI && x.Entidad.PorcentajeDisponible == 40 && x.EstadoActual.Id != 11 && x.EstadoActual.Id != 6 && x.EstadoActual.Id != 8 && x.EstadoActual.Id != 16 && x.Anulado == null).Sum(x => x.MontoDisponible);
                        var TramiteFinalizado30 = Context.Prestamos.Where(x => x.Persona.DNI == DNI && x.Entidad.PorcentajeDisponible == 30 && (x.EstadoActual.Id == 11 || x.EstadoActual.Id == 6 || x.EstadoActual.Id == 16) && x.Anulado == null).Sum(x => x.MontoCuota);
                        var TramiteFinalizado40 = Context.Prestamos.Where(x => x.Persona.DNI == DNI && x.Entidad.PorcentajeDisponible == 40 && (x.EstadoActual.Id == 11 || x.EstadoActual.Id == 6 || x.EstadoActual.Id == 16) && x.Anulado == null).Sum(x => x.MontoCuota);
                        tabla.OtrosConceptosAfectaddos = valores.Sum(x => x.Embargos);
                        tabla.ConceptosAfectaddos30 += tabla.OtrosConceptosAfectaddos;
                        tabla.ConceptosAfectaddos40 += tabla.OtrosConceptosAfectaddos;
                        tabla.ConceptosAfectaddos30 += Tramite30 + TramiteFinalizado30;
                        tabla.ConceptosAfectaddos40 += Tramite40 + TramiteFinalizado40;
                        tabla.RetribucionMensual = tabla.RetribucionBruta - tabla.DescuentosLey;
                        tabla.MontoAutorizado30 = Decimal.Round(tabla.RetribucionMensual * Convert.ToDecimal(.30), 2);
                        tabla.MontoAutorizado40 = Decimal.Round(tabla.RetribucionMensual * Convert.ToDecimal(.40), 2);
                        if (tabla.MontoAutorizado30 - tabla.ConceptosAfectaddos30 > 0)
                        {
                            decimal haber_neto_30 = tabla.RetribucionMensual - tabla.MontoAutorizado30;
                            decimal control_30 = tabla.smvm - haber_neto_30;
                            if (control_30 > 0)
                            {
                                tabla.CuotaMaximoa30 = (tabla.MontoAutorizado30 - control_30) - tabla.ConceptosAfectaddos30;
                                tabla.Control30 = "Ajuste: " + Math.Round(control_30, 2).ToString();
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
                            decimal haber_neto_40 = tabla.RetribucionMensual - tabla.MontoAutorizado40;
                            decimal control_40 = tabla.smvm - haber_neto_40;
                            if (control_40 > 0)
                            {
                                tabla.CuotaMaximoa40 = (tabla.MontoAutorizado40 - control_40) - tabla.ConceptosAfectaddos40;
                                tabla.Control30 = "Ajuste: " + Math.Round(control_40, 2).ToString();
                            }
                            else
                            {
                                tabla.CuotaMaximoa40 = tabla.MontoAutorizado40 - tabla.ConceptosAfectaddos40;
                                tabla.Control40 = "Sin Novedad";
                            }
                        }
                        else
                        {
                            tabla.CuotaMaximoa40 = 0;
                            tabla.Control40 = "Sin Disponible";
                        }
                        ListaDisponiblesDTO nuevo = new ListaDisponiblesDTO();
                        nuevo.DNI = persona.DNI;
                        var Persona = Context.Personas.OrderBy(x => x.Baja).FirstOrDefault(x => x.DNI == persona.DNI && x.FechaAltaProvisoria == null);
                        if (Persona != null)
                        {
                            nuevo.Apellido = Persona.Apellido;
                            nuevo.Baja = Persona.Baja;
                            nuevo.Mail = Persona.Email;
                            nuevo.Nombres = Persona.Nombres;
                            nuevo.Telefono = Persona.Celular;
                            nuevo.Quiebra = (Persona.QuiebraHasta==null||Persona.QuiebraHasta<DateTime.Now)?false:true;
                            nuevo.SituacionEspecial = Persona.SituacionEspecial;
                            nuevo.OtrosPrestamos = tabla.ConceptosAfectaddos30;
                            nuevo.Id = persona.Id;
                            nuevo.FechaNacimiento = Persona.FechaNacimiento;
                            nuevo.FechaIngreso = Persona.FechaIngreso;
                            nuevo.Embargos = tabla.OtrosConceptosAfectaddos;
                            var ultimaliquidacion = Context.LiquidacionesPersonas.OrderByDescending(x => x.Liquidacion.Periodo).FirstOrDefault(x => x.Persona.DNI == nuevo.DNI && x.Liquidacion.FechaBaja == null && x.Liquidacion.Tipo.Id == 1 && x.Liquidacion.FechaPublicacionDGAF != null);
                            if (ultimaliquidacion != null)
                            {
                                nuevo.UltimaLiquidacion = ultimaliquidacion.Liquidacion.Nombre;
                            }
                            if (tabla.CuotaMaximoa30 < 0)
                            {
                                nuevo.Disponible = 0;
                            }
                            else
                            {
                                nuevo.Disponible = tabla.CuotaMaximoa30;
                            }
                            switch (Persona.Categoria.Escalafon.Tipo.Nombre)
                            {
                                case "Militares":
                                    nuevo.TipoPersona = "Militar Ejercito";
                                    break;
                                case "Docentes":
                                    nuevo.TipoPersona = "Civil Ejercito";
                                    break;
                                case "Civiles":
                                    persona.TipoPersona = "Civil Ejercito";
                                    break;
                                case "Soldados":
                                    nuevo.TipoPersona = "Soldado Ejercito";
                                    break;
                            }

                        }
                        lista.Add(nuevo);
                    }
                }
                catch
                {

                }
            }
            return lista;
        }
        public List<ListaDisponiblesDTO> MultiplesDisponiblesPeriodo(List<ListaDisponiblesDTO> personas, MicPersonas20Context Context, int LiquidacionId)
        {

            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Id == 1 && x.FechaEmisionRecibo != null);
            var smvm = Context.SMVM.OrderByDescending(x => x.Desde).FirstOrDefault();
            List<MCampanaRenglonesDTO> renglones = new List<MCampanaRenglonesDTO>();
            List<ListaDisponiblesDTO> lista = new List<ListaDisponiblesDTO>();
            int dniant = 0;
            foreach (var persona in personas)
            {
                try
                {
                    int DNI = persona.DNI;
                    TablaDescuentos tabla = new TablaDescuentos();
                    tabla.smvm = smvm.Importe;
                    var valores = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Persona.DNI == persona.DNI).Select(x => new { Bruto = x.Concepto.Haber == true ? x.Importe : 0, Descuentos = x.Concepto.DescuentoLey == true ? x.Importe : 0, Descuentos30 = (x.Concepto.Entidad.PorcentajeDisponible == 30 && x.Concepto.Debe == true) ? x.Importe : 0, Descuentos40 = x.Concepto.Entidad.PorcentajeDisponible == 40 ? x.Importe : 0, Embargos = (x.Concepto.Codigo >= 921 && x.Concepto.Codigo <= 923) ? x.Importe : 0, Convenio = x.Observaciones, Concepto = x.Concepto });
                    if (DNI != dniant)
                    {
                        dniant = DNI;
                        if (valores.Sum(x => x.Bruto) <= 0)
                        {
                            tabla.RetribucionBruta = 0;
                            tabla.Haberes = 0;
                        }
                        else
                        {
                            tabla.RetribucionBruta = valores.Sum(x => x.Bruto);
                            tabla.DescuentosLey = valores.Sum(x => x.Descuentos);
                        }
                        tabla.ConceptosAfectaddos30 = valores.Sum(x => x.Descuentos30);
                        tabla.ConceptosAfectaddos40 = valores.Sum(x => x.Descuentos40);
                        var Tramite30 = Context.Prestamos.Where(x => x.Persona.DNI == DNI && x.Entidad.PorcentajeDisponible == 30 && x.EstadoActual.Id != 11 && x.EstadoActual.Id != 6 && x.EstadoActual.Id != 8 && x.EstadoActual.Id != 16 && x.Anulado == null).Sum(x => x.MontoDisponible);
                        var Tramite40 = Context.Prestamos.Where(x => x.Persona.DNI == DNI && x.Entidad.PorcentajeDisponible == 40 && x.EstadoActual.Id != 11 && x.EstadoActual.Id != 6 && x.EstadoActual.Id != 8 && x.EstadoActual.Id != 16 && x.Anulado == null).Sum(x => x.MontoDisponible);
                        var TramiteFinalizado30 = Context.Prestamos.Where(x => x.Persona.DNI == DNI && x.Entidad.PorcentajeDisponible == 30 && (x.EstadoActual.Id == 11 || x.EstadoActual.Id == 6 || x.EstadoActual.Id == 16) && x.Anulado == null).Sum(x => x.MontoCuota);
                        var TramiteFinalizado40 = Context.Prestamos.Where(x => x.Persona.DNI == DNI && x.Entidad.PorcentajeDisponible == 40 && (x.EstadoActual.Id == 11 || x.EstadoActual.Id == 6 || x.EstadoActual.Id == 16) && x.Anulado == null).Sum(x => x.MontoCuota);
                        tabla.OtrosConceptosAfectaddos = valores.Sum(x => x.Embargos);
                        tabla.ConceptosAfectaddos30 += tabla.OtrosConceptosAfectaddos;
                        tabla.ConceptosAfectaddos40 += tabla.OtrosConceptosAfectaddos;
                        tabla.ConceptosAfectaddos30 += Tramite30 + TramiteFinalizado30;
                        tabla.ConceptosAfectaddos40 += Tramite40 + TramiteFinalizado40;
                        tabla.RetribucionMensual = tabla.RetribucionBruta - tabla.DescuentosLey;
                        tabla.MontoAutorizado30 = Decimal.Round(tabla.RetribucionMensual * Convert.ToDecimal(.30), 2);
                        tabla.MontoAutorizado40 = Decimal.Round(tabla.RetribucionMensual * Convert.ToDecimal(.40), 2);
                        if (tabla.MontoAutorizado30 - tabla.ConceptosAfectaddos30 > 0)
                        {
                            decimal haber_neto_30 = tabla.RetribucionMensual - tabla.MontoAutorizado30;
                            decimal control_30 = tabla.smvm - haber_neto_30;
                            if (control_30 > 0)
                            {
                                tabla.CuotaMaximoa30 = (tabla.MontoAutorizado30 - control_30) - tabla.ConceptosAfectaddos30;
                                tabla.Control30 = "Ajuste: " + Math.Round(control_30, 2).ToString();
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
                            decimal haber_neto_40 = tabla.RetribucionMensual - tabla.MontoAutorizado40;
                            decimal control_40 = tabla.smvm - haber_neto_40;
                            if (control_40 > 0)
                            {
                                tabla.CuotaMaximoa40 = (tabla.MontoAutorizado40 - control_40) - tabla.ConceptosAfectaddos40;
                                tabla.Control30 = "Ajuste: " + Math.Round(control_40, 2).ToString();
                            }
                            else
                            {
                                tabla.CuotaMaximoa40 = tabla.MontoAutorizado40 - tabla.ConceptosAfectaddos40;
                                tabla.Control40 = "Sin Novedad";
                            }
                        }
                        else
                        {
                            tabla.CuotaMaximoa40 = 0;
                            tabla.Control40 = "Sin Disponible";
                        }

                        ListaDisponiblesDTO nuevo = new ListaDisponiblesDTO();
                        nuevo.DNI = persona.DNI;
                        var Persona = Context.Personas.OrderByDescending(x => x.Baja).FirstOrDefault(x => x.DNI == persona.DNI && x.FechaAltaProvisoria == null);
                        if (Persona != null)
                        {
                            nuevo.Apellido = Persona.Apellido;
                            nuevo.Baja = Persona.Baja;
                            nuevo.Mail = Persona.Email;
                            nuevo.Nombres = Persona.Nombres;
                            nuevo.Telefono = Persona.Celular;
                            nuevo.Quiebra = (Persona.QuiebraHasta == null || Persona.QuiebraHasta < DateTime.Now) ? false : true;
                            nuevo.SituacionEspecial = Persona.SituacionEspecial;
                            nuevo.OtrosPrestamos = tabla.ConceptosAfectaddos30;
                            nuevo.Id = persona.Id;
                            nuevo.FechaNacimiento = Persona.FechaNacimiento;
                            nuevo.FechaIngreso = Persona.FechaIngreso;
                            nuevo.Embargos = tabla.OtrosConceptosAfectaddos;
                            var ultimaliquidacion = Context.LiquidacionesPersonas.OrderByDescending(x => x.Liquidacion.Periodo).FirstOrDefault(x => x.Persona.DNI == nuevo.DNI);
                            if (ultimaliquidacion != null)
                            {
                                nuevo.UltimaLiquidacion = ultimaliquidacion.Liquidacion.Nombre;
                            }
                            if (tabla.CuotaMaximoa30 < 0)
                            {
                                nuevo.Disponible = 0;
                            }
                            else
                            {
                                nuevo.Disponible = tabla.CuotaMaximoa30;
                            }
                            switch (Persona.Categoria.Escalafon.Tipo.Nombre)
                            {
                                case "Militares":
                                    nuevo.TipoPersona = "Militar Ejercito";
                                    break;
                                case "Docentes":
                                    nuevo.TipoPersona = "Civil Ejercito";
                                    break;
                                case "Civiles":
                                    persona.TipoPersona = "Civil Ejercito";
                                    break;
                                case "Soldados":
                                    nuevo.TipoPersona = "Soldado Ejercito";
                                    break;
                            }

                        }
                        lista.Add(nuevo);
                    }
                }
                catch
                {

                }
            }
            return lista;
        }
    }
}
public static class Extensions
{
    public static StringContent AsJson(this object o)
        => new StringContent(JsonConvert.SerializeObject(o), Encoding.UTF8, "application/json");
}
