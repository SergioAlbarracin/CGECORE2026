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
    public class ApiAMMA
    {
        public string URLAMMA = "http://emutual.com.ar/api/musuario/";

        public class MLoginDTO
        {
            public Int64 NumeroDocumento { get; set; }
            public bool Recordarme { get; set; }
            public string VersionApp { get; set; }
            public string Password { get; set; }
            public string UAT { get; set; }
            public string Apellido { get; set; }
            public string Nombres { get; set; }
            public string Categoria { get; set; }
            public bool Ejercito { get; set; }
            public string Unidad { get; set; }
            public string DeviceId { get; set; }
            public string Mail { get; set; }
            public string MailOculto { get; set; }
            public string Celular { get; set; }
            public byte[] Foto { get; set; }
            public byte[] LogoMutual { get; set; }
            public int Status { get; set; }
            public string Mensaje { get; set; }
            public string NumeroCliente { get; set; }
            public string ColorCarnet { get; set; }
            public string ColorFontCarnet { get; set; }
            public bool PrimerIngreso { get; set; }
            public string Instagram { get; set; }
            public string Facebook { get; set; }
            public string Twitter { get; set; }
            public byte[] FondoMutual { get; set; }
            public int EmpresaId { get; set; }
        }
        public class MBajaClienteDTO
        {
            public string UAT { get; set; }
            public DateTime? FechaBaja { get; set; }
            public int NumeroDocumento { get; set; }
            public int Status { get; set; }
            public string Mensaje { get; set; }
        }
        public MLoginDTO LoginApiAMMA(MLoginDTO uat)
        {
            uat.Mail = "lilianfabbro@gmail.com";
            uat.Password = "Banana2023";
            using (var client = new HttpClient())
            {
                client.Timeout = Timeout.InfiniteTimeSpan;
                client.BaseAddress = new Uri(URLAMMA);
                try
                {
                    HttpResponseMessage response = client.PostAsJsonAsync("login20", uat).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        var readTask = response.Content.ReadAsAsync<MLoginDTO>();
                        readTask.Wait();
                        uat = readTask.Result;
                    }
                    else
                    {
                        uat.Mensaje = "Error API AMMA!!!!";
                        uat.Status = 500;
                    }
                }
                catch
                {
                    uat.Mensaje = "Error API AMMA!!!!";
                    uat.Status = 500;
                }
            }
            return uat;
        }
        public MBajaClienteDTO BajaCliente(MBajaClienteDTO uat)
        {
            MLoginDTO login = new MLoginDTO();
            login = LoginApiAMMA(login);
            if (login.Status==200)
            {
                uat.UAT = login.UAT;
                using (var client = new HttpClient())
                {
                    client.Timeout = Timeout.InfiniteTimeSpan;
                    client.BaseAddress = new Uri(URLAMMA);
                    try
                    {
                        HttpResponseMessage response = client.PostAsJsonAsync("bajacliente", uat).Result;
                        if (response.IsSuccessStatusCode)
                        {
                            var readTask = response.Content.ReadAsAsync<MBajaClienteDTO>();
                            readTask.Wait();
                            uat = readTask.Result;
                        }
                        else
                        {
                            uat.Mensaje = "Error API AMMA!!!!";
                            uat.Status = 500;
                        }
                    }
                    catch
                    {
                        uat.Mensaje = "Error API AMMA!!!!";
                        uat.Status = 500;
                    }
                }
            }
            return uat;
        }
    }
}