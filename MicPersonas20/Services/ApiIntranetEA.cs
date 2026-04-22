using System;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using DAL.Models;
using DAL.Data;
using System.Net.Http;
using Newtonsoft.Json;
using System.Text;
using System.Collections.Generic;
using QRCoder;
using static Microsoft.AspNetCore.Hosting.Internal.HostingApplication;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace MicPersonas20.Services
{
    public class ApiIntranetEA
    {
        public class LoginIntranetEAModel
        {
            public Int64 usu_dni { get; set; }
            public string usu_password { get; set; }
            public string mut_uat { get; set; }
            public string push_id { get; set; }
            public string device_id { get; set; }
            public int status { get; set; }
            public string mensaje { get; set; }
        }
        public LoginIntranetEAModel LoginApiIntranetEA(Int64 DNI, string Password)
        {
            LoginIntranetEAModel login = new LoginIntranetEAModel();
            login.usu_dni = DNI;
            login.usu_password = Password;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://saf20.cge.mil.ar/api/musuario/");
                HttpResponseMessage response = client.PostAsJsonAsync("login", login).Result;
                if (response.IsSuccessStatusCode)
                {
                    var readTask = response.Content.ReadAsAsync<LoginIntranetEAModel>();
                    readTask.Wait();
                    login = readTask.Result;
                }
                else
                {
                    login.mensaje = "Usuario Invalido!!!";
                    login.status = 500;
                }
            }
            return login;
        }
        public DocumentosSubidaDTO GeneraDocumentoEA(string UAT,byte[] Documento,string Descripcion,int Tipo,int FirmanteDNI,List<String> Dependientes=null,string NombreArchivo=null)
        {
            DocumentosSubidaDTO docu = new DocumentosSubidaDTO();
            docu.Descripcion = Descripcion;
            docu.TipoDocumentoId = Tipo;
            docu.UAT = UAT;
            docu.Documento = Documento;
            docu.DNIFirmante=FirmanteDNI;
            docu.Dependientes = Dependientes;
            docu.NombreArchivo = NombreArchivo;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://saf20.cge.mil.ar/api/mdocumentos/");
                HttpResponseMessage response = client.PostAsJsonAsync("SubeDocumento", docu).Result;
                if (response.IsSuccessStatusCode)
                {
                    var readTask = response.Content.ReadAsAsync<DocumentosSubidaDTO>();
                    readTask.Wait();
                    docu = readTask.Result;
                }
                else
                {
                    docu.Id=0;
                }
            }
            return docu;
        }
        public SolicitarFirmaDTO SolicitaFirmaEA(string UAT, string Token, int FirmanteDNI)
        {
            SolicitarFirmaDTO firma = new SolicitarFirmaDTO();
            firma.Token = Token;
            firma.UAT = UAT;
            firma.FirmanteDNI = FirmanteDNI;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://saf20.cge.mil.ar/api/mdocumentos/");
                HttpResponseMessage response = client.PostAsJsonAsync("SolicitarFirma", firma).Result;
                if (response.IsSuccessStatusCode)
                {
                    var readTask = response.Content.ReadAsAsync<SolicitarFirmaDTO>();
                    readTask.Wait();
                    firma = readTask.Result;
                }
                else
                {
                    firma.Id = 0;
                }
            }
            return firma;
        }

        public List<FirmasDocumentoRenglonesDTO> TraeCadenaFirmas(string UAT,string Token,int Id)
        {
            List<FirmasDocumentoRenglonesDTO> cadena = new List<FirmasDocumentoRenglonesDTO>();
            FirmarDTO docu = new FirmarDTO();
            docu.UAT = UAT;
            docu.Token = Token;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://saf20.cge.mil.ar/api/mdocumentos/");
                HttpResponseMessage response = client.PostAsJsonAsync("FirmasDocumento", docu).Result;
                if (response.IsSuccessStatusCode)
                {
                    var readTask = response.Content.ReadAsAsync<List<FirmasDocumentoRenglonesDTO>>();
                    readTask.Wait();
                    cadena = readTask.Result;
                }
                else
                {
                    docu.Id = 0;
                }
            }
            return cadena;
        }
        public List<MisDocumentosDTO> MisDocumentosEA(string UAT)
        {
            List<MisDocumentosDTO> lista = new List<MisDocumentosDTO>();
            FirmarDTO firma = new FirmarDTO();
            firma.UAT = UAT;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://saf20.cge.mil.ar/api/mdocumentos/");
                HttpResponseMessage response = client.PostAsJsonAsync("TraeListaDocumentos", firma).Result;
                if (response.IsSuccessStatusCode)
                {
                    var readTask = response.Content.ReadAsAsync<List<MisDocumentosDTO>>();
                    readTask.Wait();
                    lista = readTask.Result;
                }
                else
                {
                    lista=null;
                }
            }
            return lista;
        }
        public List<MisDocumentosDTO> MisFirmasEA(string UAT)
        {
            List<MisDocumentosDTO> lista = new List<MisDocumentosDTO>();
            FirmarDTO firma = new FirmarDTO();
            firma.UAT = UAT;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://saf20.cge.mil.ar/api/mdocumentos/");
                HttpResponseMessage response = client.PostAsJsonAsync("TraeListaFirmas", firma).Result;
                if (response.IsSuccessStatusCode)
                {
                    var readTask = response.Content.ReadAsAsync<List<MisDocumentosDTO>>();
                    readTask.Wait();
                    lista = readTask.Result;
                }
                else
                {
                    lista = null;
                }
            }
            return lista;
        }
        public List<MisDocumentosDTO> DocumentosDependientesEA(string UAT,string Token)
        {
            List<MisDocumentosDTO> lista = new List<MisDocumentosDTO>();
            FirmarDTO firma = new FirmarDTO();
            firma.UAT = UAT;
            firma.Token = Token;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://saf20.cge.mil.ar/api/mdocumentos/");
                HttpResponseMessage response = client.PostAsJsonAsync("TraeDocumentosDependientes", firma).Result;
                if (response.IsSuccessStatusCode)
                {
                    var readTask = response.Content.ReadAsAsync<List<MisDocumentosDTO>>();
                    readTask.Wait();
                    lista = readTask.Result;
                }
                else
                {
                    lista = null;
                }
            }
            return lista;
        }
        public DocumentoBinarioDTO TraeDocumentoEA(string UAT,string token,int Id)
        {
            DocumentoBinarioDTO documento = new DocumentoBinarioDTO();
            documento.UAT = UAT;
            documento.Token = token;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://saf20.cge.mil.ar/api/mdocumentos/");
                HttpResponseMessage response = client.PostAsJsonAsync("TraeDocumento", documento).Result;
                if (response.IsSuccessStatusCode)
                {
                    var readTask = response.Content.ReadAsAsync<DocumentoBinarioDTO>();
                    readTask.Wait();
                    documento = readTask.Result;
                }
                else
                {
                    documento.Status = 500;
                    documento.Mensaje = "Error en API";
                }
            }
            return documento;
        }
        public DocumentoBinarioDTO TraeDocumentoDesdeFirmaEA(string UAT, string token, int Id)
        {
            DocumentoBinarioDTO documento = new DocumentoBinarioDTO();
            documento.UAT = UAT;
            documento.Token = token;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://saf20.cge.mil.ar/api/mdocumentos/");
                HttpResponseMessage response = client.PostAsJsonAsync("TraeDocumentoDesdeFirma", documento).Result;
                if (response.IsSuccessStatusCode)
                {
                    var readTask = response.Content.ReadAsAsync<DocumentoBinarioDTO>();
                    readTask.Wait();
                    documento = readTask.Result;
                }
                else
                {
                    documento.Status = 500;
                    documento.Mensaje = "Error en API";
                }
            }
            return documento;
        }
        public DocumentosSubidaDTO TraeDatosDocumentoEA(string UAT, string token, int Id)
        {
            DocumentosSubidaDTO documento = new DocumentosSubidaDTO();
            documento.UAT = UAT;
            documento.Token = token;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://saf20.cge.mil.ar/api/mdocumentos/");
                HttpResponseMessage response = client.PostAsJsonAsync("TraeDatosDocumento", documento).Result;
                if (response.IsSuccessStatusCode)
                {
                    var readTask = response.Content.ReadAsAsync<DocumentosSubidaDTO>();
                    readTask.Wait();
                    documento = readTask.Result;
                }
                else
                {
                    documento.Status = 500;
                    documento.Mensaje = "Error en API";
                }
            }
            return documento;
        }
        public FirmarDTO FirmaDocumentoEA(string UAT, string Token)
        {
            FirmarDTO firma = new FirmarDTO();
            firma.UAT = UAT;
            firma.Token = Token;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://saf20.cge.mil.ar/api/mdocumentos/");
                HttpResponseMessage response = client.PostAsJsonAsync("FirmarDocumento", firma).Result;
                if (response.IsSuccessStatusCode)
                {
                    var readTask = response.Content.ReadAsAsync<FirmarDTO>();
                    readTask.Wait();
                    firma = readTask.Result;
                }
                else
                {
                    firma.Status = 500;
                    firma.Mensaje = "Error en API";
                }
            }
            return firma;
        }
        public FirmarDTO RechazaDocumentoEA(string UAT, string Token)
        {
            FirmarDTO firma = new FirmarDTO();
            firma.UAT = UAT;
            firma.Token = Token;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://saf20.cge.mil.ar/api/mdocumentos/");
                HttpResponseMessage response = client.PostAsJsonAsync("RechazarDocumento", firma).Result;
                if (response.IsSuccessStatusCode)
                {
                    var readTask = response.Content.ReadAsAsync<FirmarDTO>();
                    readTask.Wait();
                    firma = readTask.Result;
                }
                else
                {
                    firma.Status = 500;
                    firma.Mensaje = "Error en API";
                }
            }
            return firma;
        }
        public List<TiposDocumentosDTO> TraeTiposDocumentosEA(string UAT)
        {
            List<TiposDocumentosDTO> lista = new List<TiposDocumentosDTO>();
            FirmasDTO docu = new FirmasDTO();
            docu.UAT = UAT;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://saf20.cge.mil.ar/api/mdocumentos/");
                HttpResponseMessage response = client.PostAsJsonAsync("TraeTiposDocumentos", docu).Result;
                if (response.IsSuccessStatusCode)
                {
                    var readTask = response.Content.ReadAsAsync<List<TiposDocumentosDTO>>();
                    readTask.Wait();
                    lista = readTask.Result;
                }
            }
            return lista;
        }
        public DocumentosSubidaDTO ActualizaDocumentoEA(string UAT, byte[] Documento, string Descripcion, int Tipo, int FirmanteDNI,int Id)
        {
            DocumentosSubidaDTO docu = new DocumentosSubidaDTO();
            docu.Id = Id;
            docu.Descripcion = Descripcion;
            docu.TipoDocumentoId = Tipo;
            docu.UAT = UAT;
            docu.Documento = Documento;
            docu.DNIFirmante = FirmanteDNI;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://saf20.cge.mil.ar/api/mdocumentos/");
                HttpResponseMessage response = client.PostAsJsonAsync("ActualizaDocumento", docu).Result;
                if (response.IsSuccessStatusCode)
                {
                    var readTask = response.Content.ReadAsAsync<DocumentosSubidaDTO>();
                    readTask.Wait();
                    docu = readTask.Result;
                }
                else
                {
                    docu.Id = 0;
                }
            }
            return docu;
        }

        public EnviaPrestamoDTO EnviaPrestamoeMutual(EnviaPrestamoDTO prestamo)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://emutual.com.ar/api/mprestamos/");
                HttpResponseMessage response = client.PostAsJsonAsync("TraePrestamoCGE",prestamo).Result;
                if (response.IsSuccessStatusCode)
                {
                    var readTask = response.Content.ReadAsAsync<EnviaPrestamoDTO>();
                    readTask.Wait();
                    prestamo = readTask.Result;
                }
                else
                {
                    prestamo.Id = 0;
                    prestamo.Status = 500;
                    prestamo.Mensaje = "Error de API";
                }
            }
            return prestamo;
        }
    }
}