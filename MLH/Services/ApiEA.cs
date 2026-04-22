using System;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using DAL.Models;
using DAL.Data;
using System.Net.Http;
using Newtonsoft.Json;
using System.Text;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Collections.Generic;
using System.Threading;

namespace MicPersonas20.Services
{
    public class ApiEA
    {
        public string URLEA = "https://apiea.ejercito.mil.ar/api/apilogin/";
        public string URLsv = "https://apiea.ejercito.mil.ar/api/apissvv/";

        public class LoginModel
        {
            public string User { get; set; }
            public string Password { get; set; }
            public int ModuloId { get; set; }
            public int Tipo { get; set; }
            public Int32 DNI { get; set; }
        }
        public class UserModel
        {
            public int Id { get; set; }
            public string UserName { get; set; }
            public Int32 DNI { get; set; }
            public string Password { get; set; }
            public int status { get; set; }
            public string mensaje { get; set; }
            public string UAT { get; set; }
        }
        public class UATModel
        {
            public string User { get; set; }
            public string Password { get; set; }
            public string UAT { get; set; }
            public int DNI { get; set; }
            public int ModuloId { get; set; }
            public int PerfilId { get; set; }
            public int status { get; set; }
            public string mensaje { get; set; }
            public int Tipo { get; set; }
        }
    public class SSVVActivosDTO
        {
            public string UAT { get; set; }
            public int Status { get; set; }
            public string Mensaje { get; set; }
            public virtual List<SSVVActivosRenglon> Renglones { get; set; }
        }
        public class SSVVActivosRenglon
        {
            public int Id { get; set; }
            public string Apellido { get; set; }
            public string Nombres { get; set; }
            public int DNI { get; set; }
            public DateTime? FechaNacimiento { get; set; }
            public string SituacionEspecial { get; set; }
            public string Grado { get; set; }
            public string Unidad { get; set; }
        }
        public class SSVVBajasDTO
        {
            public string UAT { get; set; }
            public DateTime Desde { get; set; }
            public int Status { get; set; }
            public string Mensaje { get; set; }
            public virtual List<SSVVBajasRenglon> Renglones { get; set; }
        }
        public class SSVVBajasRenglon
        {
            public int DNI { get; set; }
            public DateTime Fecha { get; set; }
            public string Tipo { get; set; }
            public string Causa { get; set; }
        }
        public UATModel LoginApiEA(string UserName,string Password,int Modulo)
        {
            LoginModel login = new LoginModel();
            UATModel uat = new UATModel();
            login.Tipo = 1;
            login.ModuloId = Modulo;
            login.DNI = Convert.ToInt32(UserName);
            login.User = UserName;
            login.Password = Password;
            using (var client = new HttpClient())
            {
                client.Timeout =  Timeout.InfiniteTimeSpan;
                              client.BaseAddress = new Uri(URLEA);
                try
                {
                    HttpResponseMessage response = client.PostAsJsonAsync("login", login).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        var readTask = response.Content.ReadAsAsync<UATModel>();
                        readTask.Wait();
                        uat = readTask.Result;
                    }
                    else
                    {
                        uat.mensaje = "Error de Servicio de Autenticacion EMGE - Consulte al B Com 602 o en su defecto al CPS!!!!";
                        uat.status = 500;
                    }
                }
                catch
                {
                    uat.mensaje = "Error de Servicio de Autenticacion EMGE - Consulte al B Com 602 o en su defecto al CPS!!!!";
                    uat.status = 500;
                }
            }
            return uat;  
        }
        public UserModel GetUserEA(string uat)
        {
            UserModel usuario = new UserModel();
            using (var client = new HttpClient())
                {
                client.BaseAddress = new Uri(URLEA);
                usuario.UAT = uat;
                HttpResponseMessage response = client.PostAsJsonAsync("GetUser", usuario).Result;
                if (response.IsSuccessStatusCode)
                {
                    var readTask = response.Content.ReadAsAsync<UserModel>();
                    readTask.Wait();
                    usuario = readTask.Result;
                }
                else
                {
                    usuario.mensaje = "Usuario Invalido!!!";
                    usuario.status = 500;
                }
            }
            return usuario;
        }
        public ChangePasswordAPIModel ChangePassApiEA(string UserName, string Password)
        {
            ChangePasswordAPIModel change = new ChangePasswordAPIModel();
            change.Username= UserName;
            change.Password = Password;
            change.Token = Encrypt(change.Password + change.Username + DateTime.Today.ToString("yyyyMMdd"), "ChangePasswordAPI");
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(URLEA);
                HttpResponseMessage response = client.PostAsJsonAsync("ChangePasswordAPI", change).Result;
                if (response.IsSuccessStatusCode)
                {
                    var readTask = response.Content.ReadAsAsync<ChangePasswordAPIModel>();
                    readTask.Wait();
                    change = readTask.Result;
                }
                else
                {
                    change.Status = 500;
                    change.Mensaje = "Error de API";
                }
            }
            return change;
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
        public SSVVActivosDTO SSVVActivosApiEA(string UATEMGE)
        {
            SSVVActivosDTO activos = new SSVVActivosDTO();
            activos.UAT = UATEMGE;
            activos.UAT = "r2x1E47jZrNjhlRDQc9A5trG6LQxQlhRKTf6pDtXE9M";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(URLsv);
                HttpResponseMessage response = client.PostAsJsonAsync("ssvvactivos", activos).Result;
                if (response.IsSuccessStatusCode)
                {
                    var readTask = response.Content.ReadAsAsync<SSVVActivosDTO>();
                    readTask.Wait();
                    activos = readTask.Result;
                }
                else
                {
                    activos.Mensaje = "Usuario Invalido!!!";
                    activos.Status = 500;
                }
            }
            return activos;
        }
        public SSVVBajasDTO SSVVBajasApiEA(string UATEMGE,DateTime Desde)
        {
            SSVVBajasDTO bajas = new SSVVBajasDTO();
            bajas.UAT = UATEMGE;
            bajas.UAT = "r2x1E47jZrNjhlRDQc9A5trG6LQxQlhRKTf6pDtXE9M";
            bajas.Desde = Desde;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(URLsv);
                HttpResponseMessage response = client.PostAsJsonAsync("ssvvbaja", bajas).Result;
                if (response.IsSuccessStatusCode)
                {
                    var readTask = response.Content.ReadAsAsync<SSVVBajasDTO>();
                    readTask.Wait();
                    bajas = readTask.Result;
                }
                else
                {
                    bajas.Mensaje = "Usuario Invalido!!!";
                    bajas.Status = 500;
                }
            }
            return bajas;
        }
    }
    public class ChangePasswordAPIModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Token { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
    }
    public class ChangePasswordAPIDTO
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class DGPChangeCredentials
    {
        public string Username { get; set; }
        public string Token { get; set; }
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
        public string UserAuthenticationToken { get; set; }
    }
    public class DGPLogin
    {
        public string Username { get; set; }
        public string Token { get; set; }
        public string Password { get; set; }
        public string UserAuthenticationToken { get; set; }
    }
    public class DGPGetPersonaFamilia
    {
        public string UserAuthenticationToken { get; set; }
        public int DNI { get; set; }
        public virtual List<DGPFamiliaresDTO> Familiares { get; set; } 
    }
    public class DGPFamiliaresDTO
    {
        public int DNI { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string NivelEstudios { get; set; }
        public bool Discapacitado { get; set; }
    }
}
