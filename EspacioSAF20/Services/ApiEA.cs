using System;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using DAL.Models;
using DAL.Data;
using System.Net.Http;
using Newtonsoft.Json;
using System.Text;

namespace EspacioSAF20.Services
{
    public class ApiEA
    {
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
            public int ModuloId { get; set; }
            public int PerfilId { get; set; }
            public int status { get; set; }
            public string mensaje { get; set; }
            public int Tipo { get; set; }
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
                client.BaseAddress = new Uri("https://apiea.ejercito.mil.ar/api/apilogin/");
                HttpResponseMessage response = client.PostAsJsonAsync("login", login).Result;
                if (response.IsSuccessStatusCode)
                {
                    var readTask = response.Content.ReadAsAsync<UATModel>();
                    readTask.Wait();
                    uat = readTask.Result;
                }
                else
                {
                    uat.mensaje="Usuario Invalido!!!";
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
                client.BaseAddress = new Uri("https://apiea.ejercito.mil.ar/api/apilogin/");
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
            ChangePasswordAPIModel changeresult = new ChangePasswordAPIModel();
            ChangePasswordAPIDTO change = new ChangePasswordAPIDTO();
            change.Username= UserName;
            change.Password = Password;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://apiea.ejercito.mil.ar/api/apilogin/");
                HttpResponseMessage response = client.PostAsJsonAsync("ChangePasswordAPI", change).Result;
                if (response.IsSuccessStatusCode)
                {
                    var readTask = response.Content.ReadAsAsync<ChangePasswordAPIModel>();
                    readTask.Wait();
                    changeresult = readTask.Result;
                }
                else
                {
                    changeresult.Status = 500;
                    changeresult.Mensaje = "Error de API";
                }
            }
            return changeresult;
        }
    }
    public class ChangePasswordAPIModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
    }
    public class ChangePasswordAPIDTO
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
