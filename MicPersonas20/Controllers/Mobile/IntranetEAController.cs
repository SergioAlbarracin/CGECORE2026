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
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Twilio.Rest.Messaging.V1.Service;
using SQLitePCL;
using System.Data;
using static Commons.Controllers.BaseController;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using Microsoft.CodeAnalysis;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DAL.Security;
using System.Text.Encodings.Web;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using System.Security;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using System.Globalization;
using Twilio.TwiML.Voice;
using System.Diagnostics.Contracts;
using OfficeOpenXml.Table;
using QRCoder;
using System.Drawing;
using System.Net.Sockets;
using Castle.Core.Logging;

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
            Login.Mensaje = "Ingreso Correcto";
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
            Login.Password = null;
            return Login;
        }
        [HttpPost]
        [Route("LoginMAE")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MLoginMAEDTO> LoginMAE([FromBody] MLoginMAEDTO Login)
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == Login.DNI && x.FechaAltaProvisoria == null);
            if (persona == null)
            {
                Login.Status = 500;
                Login.Mensaje = "DNI o Password Incorrectos";
                return Login;
            }
            if (persona.PerfilMAE==null)
            {
                Login.Status = 500;
                Login.Mensaje = "Persona No Autorizada a MAE IA";
                return Login;
            }
            Login.Apellido = persona.Apellido;
            Login.Nombres = persona.Nombres;
            Login.Status = 200;
            Login.Mensaje = "Ingreso Correcto";
            Login.PerfilId = persona.PerfilMAE.Nivel;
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
            Login.UnidadCodigo = persona.Unidad.Codigo;
            Login.Categoria = persona.Categoria.Abreviatura.Trim();
            if (persona.Foto == null)
            {
                Login.Foto = null;
            }
            else
            {
                Login.Foto = "data:image/jpeg;base64,"+ Convert.ToBase64String(persona.Foto);
            }
            Login.Mail = persona.Email;
            Login.Celular = persona.Celular;
            if (persona.Device != Login.DeviceId)
            {
                persona.Device = Login.DeviceId;
                Context.Personas.Update(persona);
            }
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
            Login.Password = null;
            return Login;
        }
        [HttpPost]
        [Route("LoginCF3")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MLoginMAEDTO> LoginCF3([FromBody] MLoginMAEDTO Login)
        {
            if (Login.Token != null)
            {
                var uatExistente = Context.UAT.FirstOrDefault(x => x.Token == Login.Token);
                if (uatExistente == null)
                {
                    Login.UAT = Login.Token;
                    Login.Status = 500;
                    Login.Mensaje = "Token Incorrecto";
                    return Login;
                }
                Login.DNI = Convert.ToInt64(uatExistente.Persona.DNI);
                Login.Password = uatExistente.Persona.Password;
            }
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == Login.DNI && x.FechaAltaProvisoria == null);
            if (persona == null)
            {
                Login.Status = 500;
                Login.Mensaje = "DNI o Password Incorrectos";
                return Login;
            }
            var perfil = Context.PerfilesPersonas.FirstOrDefault(x => x.Persona.Id == persona.Id && x.Perfil.Sistema.Id == 10);
            if (perfil == null)
            {
                Login.Status = 500;
                Login.Mensaje = "Persona No Autorizada a CF3 IA";
                return Login;
            }
            Login.Apellido = persona.Apellido;
            Login.Nombres = persona.Nombres;
            Login.Status = 200;
            Login.Mensaje = "Ingreso Correcto";
            Login.PerfilId = persona.PerfilCF3.Nivel;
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
            Login.UnidadCodigo = persona.Unidad.Codigo;
            Login.Categoria = persona.Categoria.Abreviatura.Trim();
            if (persona.Foto == null)
            {
                Login.Foto = null;
            }
            else
            {
                Login.Foto = "data:image/jpeg;base64," + Convert.ToBase64String(persona.Foto);
            }
            Login.Mail = persona.Email;
            Login.Celular = persona.Celular;
            UAT uat = new UAT();
            uat.Persona = persona;
            uat.Token = Login.UAT;
            uat.IPAddress = HttpContext.Connection.RemoteIpAddress.MapToIPv4().ToString();
            uat.FechaHora = DateTime.Now;
            var user = await _userManager.FindByEmailAsync(persona.DNI.ToString());
            uat.TokenPersona = user.Id;
            uat.FechaHora = DateTime.Now;
            Login.EsAdministrador = false;
            List<int> codigoscf3 = new List<int>();
            if (persona.PerfilCF3.Id == 122)
            {
                Login.EsAdministrador = true;
            }
            else if (persona.PerfilCF3.Id==140)
            {
                var entidadescf3 = Context.Entidades.Where(x => x.ULH.Id == persona.Unidad.ULH.Id);
                foreach(var entidad in entidadescf3)
                {
                    codigoscf3.Add(entidad.CodigoCGE);
                }
            }
            else if (persona.PerfilCF3.Id==139)
            {
                var entidadescf3 = Context.Entidades.Where(x => x.SAF.Id == persona.Unidad.SAF.Id);
                foreach (var entidad in entidadescf3)
                {
                    codigoscf3.Add(entidad.CodigoCGE);
                }
            }
            else
            {
                codigoscf3.Add(persona.Entidad.CodigoCGE);
            }
            Login.CodigoCF3 = codigoscf3;
            Context.UAT.Add(uat);
            Context.SaveChanges();
            Login.Password = null;
            return Login;
        }
        [HttpPost]
        [Route("LoginSGB")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MLoginMAEDTO> LoginSGB([FromBody] MLoginMAEDTO Login)
        {
            if (Login.Token != null)
            {
                var uatExistente = Context.UAT.FirstOrDefault(x => x.Token == Login.Token);
                if (uatExistente == null)
                {
                    Login.UAT = Login.Token;
                    Login.Status = 500;
                    Login.Mensaje = "Token Incorrecto";
                    return Login;
                }
                Login.DNI = Convert.ToInt64(uatExistente.Persona.DNI);
                Login.Password = uatExistente.Persona.Password;
            }
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == Login.DNI && x.FechaAltaProvisoria == null);
            if (persona == null)
            {
                Login.Status = 500;
                Login.Mensaje = "DNI o Password Incorrectos";
                return Login;
            }
            var perfil = Context.PerfilesPersonas.FirstOrDefault(x => x.Persona.Id == persona.Id && x.Perfil.Sistema.Id==12);
            if (perfil == null)
            {
                Login.Status = 500;
                Login.Mensaje = "Persona No Autorizada a SIGEBIP 2.0 IA";
                return Login;
            }
            Login.Apellido = persona.Apellido;
            Login.Nombres = persona.Nombres;
            Login.Status = 200;
            Login.Mensaje = "Ingreso Correcto";
            Login.PerfilId = persona.PerfilSGB.Id;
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
            Login.UnidadCodigo = persona.Unidad.Codigo;
            Login.Categoria = persona.Categoria.Abreviatura.Trim();
            if (persona.Foto == null)
            {
                Login.Foto = null;
            }
            else
            {
                Login.Foto = "data:image/jpeg;base64," + Convert.ToBase64String(persona.Foto);
            }
            Login.Mail = persona.Email;
            Login.Celular = persona.Celular;
            if (persona.Device != Login.DeviceId)
            {
                persona.Device = Login.DeviceId;
                Context.Personas.Update(persona);
            }
            UAT uat = new UAT();
            uat.Persona = persona;
            uat.Token = Login.UAT;
            uat.IPAddress = HttpContext.Connection.RemoteIpAddress.MapToIPv4().ToString();
            uat.FechaHora = DateTime.Now;
            var user = await _userManager.FindByEmailAsync(persona.DNI.ToString());
            uat.TokenPersona = user.Id;
            uat.FechaHora = DateTime.Now;
            if (persona.PerfilSGB.Id == 125)
            {
                Login.EsAdministrador = true;
            }
            else
            {
                Login.EsAdministrador = false;
            }
            Context.UAT.Add(uat);
            Context.SaveChanges();
            Login.Password = null;
            return Login;
        }
        [HttpPost]
        [Route("LoginGDM")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MLoginMAEDTO> LoginGDM([FromBody] MLoginMAEDTO Login)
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
            Login.Mensaje = "Ingreso Correcto";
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
                Login.Foto = null;
            }
            else
            {
                Login.Foto = "data:image/jpeg;base64," + Convert.ToBase64String(persona.Foto);
            }
            Login.Mail = persona.Email;
            Login.Celular = persona.Celular;
            if (persona.Device != Login.DeviceId)
            {
                persona.Device = Login.DeviceId;
                Context.Personas.Update(persona);
            }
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
            Login.Password = null;
            return Login;
        }
        [HttpPost]
        [Route("GeneraUATSAFEntidades")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MLoginMAEDTO GeneraUATSAFEntidades([FromBody] MLoginMAEDTO Login)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == Login.Token);
            if (persona == null)
            {
                Login.Status = 500;
                Login.Mensaje = "UAT Invalida";
                return Login;
            }
            BaseDataAccess db = new BaseDataAccess();
            string sql = "";
            string sesion = Login.Token;
            Login.UAT = sesion;
            string browserid=common.GenerarToken(10);
            string ip = HttpContext.Connection.RemoteIpAddress.MapToIPv4().ToString();
            string dispositivo = "SUC";
            int dni=Convert.ToInt32(persona.Persona.DNI);
            int ejercicio = DateTime.Today.Year;
            DateTime fecha_creacion = DateTime.Now;
            sql += "delete from sce..User_Authentication_Token where uat_usu_dni=@dni ";
            sql += "insert into sce..User_Authentication_Token (uat_pro_id,uat_adm_mic_personas,uat_pro_cuit,uat_sce_usu_dni,uat_session,uat_sce_adm_id,uat_sce_dep_id,uat_sce_uni_id,uat_sce_usu_codigo,uat_sce_usu_administrador,uat_sce_usu_nombre,uat_sce_usu_sistemas,uat_hab_dep_id,uat_hab_uni_id,uat_ejercicio,uat_fec_creacion,uat_cas_id,uat_ent_id,uat_usu_nombre,uat_tda_id,uat_usu_id,uat_usu_dni,uat_leg_id,uat_browser_id,uat_dispositivo,uat_ip,uat_sce_dep_pat_id,uat_usu_testing) ";
            sql += "(select top 1 0,0,'',usu_dni,@sesion,usu_adm_id,usu_dep_id,usu_uni_id,usu_Codigo,usu_administrador,usu_Nombre,usu_sistemas,usu_dep_hab_id,hu.uni_id,@ejercicio,@fecha_creacion,usu_cas_id,isnull(usu_ent_id,0),usu_Nombre,'U',0,usu_dni,0,@browserid,@dispositivo,@ip,0,0 ";
            sql += "	from sce..Usuarios_global ";
            sql += "         inner join sce..unidades as su on usu_uni_id=su.uni_id ";
            sql += "         inner join haberes..Unidades hu on hu.uni_codigo like '%'+trim(str(su.uni_codigo))+'%' ";
            sql += "	where usu_dni=@dni)";
            db.ExecuteNonQuery(sql, db.GetParameter("sesion",sesion, "browserid",browserid,"ip",ip,"ejercicio",ejercicio,"fecha_creacion",fecha_creacion,"dispositivo",dispositivo,"dni",dni));
            Login.Status = 200;
            return Login;
        }

        [HttpPost]
        [Route("LoginSUC")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MLoginMAEDTO> LoginSUC([FromBody] MLoginMAEDTO Login)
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
            Login.PermiteAnexo1 = persona.PermiteAnexo1;
            Login.Mensaje = "Ingreso Correcto";
            Login.EsAdministrador = persona.EsAdministrador;
            Login.GoogleAutenticator=persona.GoogleAutenticator;
            Login.Confidencialidad = true;
            var confidencialidad = Context.PersonasConfidencialidad.FirstOrDefault(x => x.Persona.Id == persona.Id);
            if (confidencialidad==null)
            {
                Login.Confidencialidad = false;
            }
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
                    Login.Mensaje = "DNI o Password Incorrectos Restablezca su Cuenta EMGE";
                    return Login;
                }
            }
            else
            {
                if (persona.Password == Login.Password)
                {
                    Login.UAT = common.GenerarToken(30) + common.Encrypt(DateTime.Now.ToString("ffffssmmHHddMMyyyy") + persona.Id.ToString(), "MicPersonas20");
                }
                else
                {
                    Login.Status = 500;
                    Login.Mensaje = "DNI o Password Incorrectos Restablezca su Cuenta CGE";
                    return Login;
                }
            }
            Login.Unidad = persona.Unidad.Nombre;
            Login.Categoria = persona.Categoria.Abreviatura.Trim();
            if (persona.Foto == null)
            {
                Login.Foto = null;
            }
            else
            {
                Login.Foto = "data:image/jpeg;base64," + Convert.ToBase64String(persona.Foto);
            }
            Login.Mail = persona.Email;
            Login.Celular = persona.Celular;
            if (persona.Device != Login.DeviceId)
            {
                persona.Device = Login.DeviceId;
                Context.Personas.Update(persona);
            }
            UAT uat = new UAT();
            uat.Persona = persona;
            uat.Token = Login.UAT;
            uat.IPAddress = HttpContext.Connection.RemoteIpAddress.MapToIPv4().ToString();
            uat.FechaHora = DateTime.Now;
            var user = await _userManager.FindByEmailAsync(persona.DNI.ToString());
            uat.TokenPersona = user.Id;
            uat.FechaHora = DateTime.Now;
            var sistemas = Context.PerfilesPersonas.Where(x => x.Persona.DNI == persona.DNI);
            var lista = new List<string>();
            foreach (var sistema in sistemas)
            {
                lista.Add(sistema.Perfil.Sistema.Nombre);
            }
            BaseDataAccess db = new BaseDataAccess();
            DataTable usuarioentidades = db.GetDataTable("select usu_codigo from sce..usuarios_global where usu_eliminado=0 and usu_dni = " + persona.DNI.ToString(), null);
            if (usuarioentidades.Rows.Count > 0)
            {
                lista.Add("SAFENTIDADES");
            }
            Login.Sistemas = lista;
            Login.Token = uat.Token;
            Context.UAT.Add(uat);
            Context.SaveChanges();
            Login.Password = null;
            return Login;
        }
        [HttpPost]
        [Route("RenuevaUAT")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MLoginMAEDTO> RenuevaUAT([FromBody] MLoginMAEDTO Login)
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == Login.DNI && x.FechaAltaProvisoria == null && x.Baja==null && x.NOU>0);
            if (persona == null)
            {
                Login.Status = 500;
                Login.Mensaje = "DNI o Password Incorrectos";
                return Login;
            }
            var uatvieja = Context.UAT.FirstOrDefault(x => x.Token == Login.UAT);
            if (uatvieja!=null)
            {
                try
                {
                    Context.Remove(uatvieja);       
                    Context.SaveChanges();
                }
                catch
                { 
                    uatvieja.FechaHora = DateTime.Now.AddDays(-1);
                    Context.UAT.Update(uatvieja);
                    Context.SaveChanges();
                }
            }
            Login.Status = 200;
            Login.Mensaje = "Renovacion Correcta";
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
                    Login.Mensaje = "DNI o Password Incorrectos Restablezca su Cuenta EMGE";
                    return Login;
                }
            }
            else
            {
                if (persona.Password == Login.Password)
                {
                    Login.UAT = common.GenerarToken(30) + common.Encrypt(DateTime.Now.ToString("ffffssmmHHddMMyyyy") + persona.Id.ToString(), "MicPersonas20");
                    ;
                }
                else
                {
                    Login.Status = 500;
                    Login.Mensaje = "DNI o Password Incorrectos Restablezca su Cuenta CGE";
                    return Login;
                }
            }
            UAT uat = new UAT();
            uat.Persona = persona;
            uat.Token = Login.UAT;
            uat.IPAddress = HttpContext.Connection.RemoteIpAddress.MapToIPv4().ToString();
            uat.FechaHora = DateTime.Now;
            var user = await _userManager.FindByEmailAsync(persona.DNI.ToString());
            uat.TokenPersona = user.Id;
            uat.FechaHora = DateTime.Now;
            Login.Token = uat.Token;
            Context.UAT.Add(uat);
            Context.SaveChanges();
            Login.Password = null;
            return Login;
        }
        [HttpPost]
        [Route("RenuevaUATToken")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MLoginMAEDTO> RenuevaUATToken([FromBody] MLoginMAEDTO Login)
        {
            var uatvieja = Context.UAT.FirstOrDefault(x => x.Token==Login.UAT && x.FechaHora>DateTime.Now.AddHours(-1));
            if (uatvieja == null)
            {
                Login.Status = 500;
             
                Login.Mensaje = "Token Invalido";
                return Login;
            }
            uatvieja.FechaHora = DateTime.Now.AddHours(-2);
            Context.UAT.Update(uatvieja);
            var uatnueva = new UAT();
            uatnueva.Persona = uatvieja.Persona;
            uatnueva.Token = common.GenerarToken(30) + common.Encrypt(DateTime.Now.ToString("ffffssmmHHddMMyyyy") + uatvieja.Persona.Id.ToString(), "MicPersonas20");
            uatnueva.IPAddress = HttpContext.Connection.RemoteIpAddress.MapToIPv4().ToString();
            uatnueva.FechaHora = DateTime.Now;
            uatnueva.TokenPersona = uatvieja.TokenPersona;
            Context.UAT.Add(uatnueva);
            Context.SaveChanges();
            Login.Token = uatnueva.Token;
            Login.Status = 200;
            Login.Mensaje = "Renovacion Correcta";
            return Login;
        }
        [HttpPost]
        [Route("LoginSAS")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MLoginMAEDTO> LoginSAS([FromBody] MLoginMAEDTO Login)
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
            Login.Mensaje = "Ingreso Correcto";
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
                Login.Foto = null;
            }
            else
            {
                Login.Foto = "data:image/jpeg;base64," + Convert.ToBase64String(persona.Foto);
            }
            Login.Mail = persona.Email;
            Login.Celular = persona.Celular;
            if (persona.Device != Login.DeviceId)
            {
                persona.Device = Login.DeviceId;
                Context.Personas.Update(persona);
            }
            UAT uat = new UAT();
            uat.Persona = persona;
            uat.Token = Login.UAT;
            uat.IPAddress = HttpContext.Connection.RemoteIpAddress.MapToIPv4().ToString();
            uat.FechaHora = DateTime.Now;
            var user = await _userManager.FindByEmailAsync(persona.DNI.ToString());
            uat.TokenPersona = user.Id;
            uat.FechaHora = DateTime.Now;
            var liquidacion = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Tipo.Principal == true && x.Liquidacion.FechaEmisionRecibo != null).OrderByDescending(x => x.Liquidacion.Periodo).FirstOrDefault();
            if (liquidacion!=null)
            {
                var smvm=Context.SMVM.OrderByDescending(x=>x.Hasta).FirstOrDefault();
                Login.Disponible = liquidacion.Neto - smvm.Importe;
                if (Login.Disponible<0)
                {
                    Login.Disponible = 0;
                }
            }
            Login.Token = uat.Token;
            Context.UAT.Add(uat);
            Context.SaveChanges();
            Login.Password = null;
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
            uat.DNI = Convert.ToInt32( persona.DNI);
            uat.Status = 200;
            if (persona.Unidad.Id!=null)
            {
                uat.CodigoUnidad = persona.Unidad.Codigo;
                uat.Unidad = persona.Unidad.Nombre;
                uat.LugarCobranza = persona.Unidad.SucursalBNA.CodigoHtml;
            }
            uat.Categoria = persona.Categoria.Abreviatura;
            if (persona.Foto != null)
            {
                uat.Foto = persona.Foto;
                uat.FotoString = "data:image/jpeg;base64," + Convert.ToBase64String(persona.Foto);
            }
            if (persona.Entidad!=null)
            {
                uat.CodigoCF3 = persona.Entidad.CodigoCGE;
            }
            uat.Mail = persona.Email;
            uat.Celular = persona.Celular;
            uat.Telefono = persona.Telefono;
            if (persona.SucursalBNA != null)
            {
                uat.LugarCobranza = persona.SucursalBNA.CodigoHtml;
            }
            uat.DeviceId = persona.Device;
            if(persona.Categoria.Escalafon!=null)
            {
                uat.EsMilitar = persona.Categoria.Escalafon.Militar;
            }
            return uat;
        }
        [HttpPost]
        [Route("ActualizaDatosUsuario")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MTraeDatosUsuarioDTO> ActualizaDatosUsuario([FromBody] MTraeDatosUsuarioDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var persona = Uat.Persona;
            persona.Email = uat.Mail;
            persona.Celular = uat.Celular;
            persona.Telefono = uat.Telefono;
            uat.Status = 200;
            Context.Personas.Update(persona);
            Context.SaveChanges();
            return uat;
        }
        [HttpPost]
        [Route("ActualizaFotoMateo")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MTraeDatosUsuarioDTO> ActualizaFotoMateo([FromBody] MTraeDatosUsuarioDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var persona = Uat.Persona;
            if (uat.Foto != null)
            {
                persona.Foto = uat.Foto;
            }
            uat.Status = 200;
            Context.Personas.Update(persona);
            Context.SaveChanges();
            return uat;
        }
        [HttpPost]
        [Route("ActaConfidencialidad")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MGrabaConfidencialidadDTO> ActaConfidencialidad([FromBody] MGrabaConfidencialidadDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            PersonasConfidencialidad acta=new PersonasConfidencialidad();
            acta.Persona = Uat.Persona;
            acta.FechaHora = DateTime.Now;
            acta.Firma=uat.Firma;
            Context.PersonasConfidencialidad.Add(acta);
            Context.SaveChanges();
            uat.Status = 200;
            uat.Mensaje = "Acta de Confidencialidad Grabada Correctamente";
            return uat;
        }
        [HttpPost]
        [Route("TraeRecibosAlquiler")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<TraeRecibosAlquilerDTO> TraeRecibosAlquiler([FromBody] TraeRecibosAlquilerDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var persona = Uat.Persona;
            var contrato=Context.ContratosAlquiler.FirstOrDefault(x=>x.Persona.Id==persona.Id && x.MensajeMilitarDesde<=DateTime.Today && x.MensajeMilitarHasta>=DateTime.Today);
            var recibos=Context.RecibosAlquiler.Where(x=>x.Contrato.Id==contrato.Id).OrderByDescending(x=>x.Periodo.Periodo).ToList();
            List<DTOReciboAlquiler> lista = new List<DTOReciboAlquiler>();
            foreach (var recibo in recibos)
            {
                var nuevo= new DTOReciboAlquiler();
                nuevo.Recibo = recibo.Recibo;
                nuevo.Periodo = recibo.Periodo.Nombre;
                lista.Add(nuevo);
            }
            uat.Lista = lista;
            return uat;
        }
        [HttpPost]
        [Route("RegistraGoogle")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MTraeDatosUsuarioDTO> RegistraGoogle([FromBody] MTraeDatosUsuarioDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var persona = Uat.Persona;
            persona.GoogleAutenticator = uat.GoogleAutenticator;
            uat.Status = 200;
            uat.Mensaje = "Registrado Correctamente";
            Context.Personas.Update(persona);
            Context.SaveChanges();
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
            uat.Password1 = null;
            uat.Password2 = null;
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
            var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == Uat.Id && (x.Concepto.Debe==true || x.Concepto.Haber==true)).OrderBy(x => x.Concepto.Codigo).ThenBy(x => x.Concepto.SubCodigo).Select(x => new MLiquidacionesRenglones { Codigo = x.Concepto.Codigo.ToString() + x.Concepto.SubCodigo, Nombre = x.Concepto.Nombre, Haberes = x.Concepto.Tipo.ColumnaHaberes == true ? x.Importe : 0, Descuentos = x.Concepto.Tipo.ColumnaDescuentos == true ? x.Importe : 0 }).ToList();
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
            if (uat.DNI!=0)
            {
                 
                liquidacionpersona = Context.LiquidacionesPersonas.OrderByDescending(x=>x.Liquidacion.Periodo).FirstOrDefault(x => x.Persona.DNI == uat.DNI && x.Liquidacion.Tipo.Principal==true && x.Liquidacion.FechaEmisionRecibo!=null );
                uat.Token = liquidacionpersona.Id.ToString();
            }
            string parametros = "&token=" + uat.UAT;
            parametros += "&id=" + liquidacionpersona.Id.ToString();
            parametros += "&convenio=false";
            parametros += "&Provisorio=0";
            uat.Recibo = common.Reporting("RecibosHaberesPersona", parametros, "PDF", Context);
            return uat;
        }
        [HttpPost]
        [Route("TraeReciboBase64")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MReciboDTO TraeReciboBase64([FromBody] MReciboDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;

            var ultimaliquidacion = Context.LiquidacionesPersonas.OrderByDescending(x => x.Liquidacion.Periodo).FirstOrDefault(x => x.Persona.DNI == uat.DNI && x.Liquidacion.Tipo.Principal == true && x.Liquidacion.FechaEmisionRecibo != null);
            string parametros = "";
            parametros = "&personaid=" + ultimaliquidacion.Persona.Id.ToString();
            parametros += "&id=" + ultimaliquidacion.Id.ToString();
            parametros += "&periodoinicial=" + ultimaliquidacion.Liquidacion.Periodo.ToString();
            parametros += "&periodofinal=" + ultimaliquidacion.Liquidacion.Periodo.ToString();
            parametros += "&completo=1";
            parametros += "&SoloMensual=1";
            parametros += "&Provisorio=0";
            uat.Recibo = common.Reporting("RecibosHaberesPersonaULh", parametros, "PDF", Context);
            uat.ReciboBase64 = "data:application/pdf;base64," + Convert.ToBase64String(uat.Recibo);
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
        [HttpGet]
        [Route("FirmaDocumentoMail")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public string FirmaDocumentoMail([FromQuery] string UAT,string Token)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == UAT);
            if (Uat == null)
            {
                return "UAT Invalida";
            }
            ApiIntranetEA api = new ApiIntranetEA();
            var firma=Context.DocumentosFirmas.FirstOrDefault(x => x.Documento.Token == Token && x.Firmada==null);
            if (firma==null)
            {
                return "Sin Documento Para Firmar";
            }
            firma.Firmada = DateTime.Now;
            firma.TokenFirma = firma.Documento.Token;
            firma.QRFirma = firma.Documento.QR;
            Context.DocumentosFirmas.Update(firma);
            Context.SaveChanges();
            var firmante = firma.Firmante;
            var solicitante = firma.SolicitaFirma;
            string html = "";
            html = "<br/>Estimado : " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres + "<br/><br/>";
            html += "Nos Agrada Comunicarle que su documento fue firmado Correctamente segun detalle:<br/><br/>";
            html += "<b>Descripcion:</b> " + firma.Documento.Descripcion + "<br/>";
            html += "<b>Firmante:</b> " + firmante.Categoria.Abreviatura + " " + firmante.Apellido + ", " + firmante.Nombres + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(firmante.Email, "Documento Firmado Correctamente  - Firmante: " + firmante.Categoria.Abreviatura + " " + firmante.Apellido + ", " + firmante.Nombres, html, "");
            return "Documento Firmado Correctamente!!!";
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
        [Route("GeneraDocumentoConFirma")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public GeneraDocumentoConFirmaDTO GeneraDocumentoConFirma([FromBody] GeneraDocumentoConFirmaDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == uat.DNIFirma && x.Baja == null);
            if (persona == null)
            {
                uat.Status = 500;
                uat.Mensaje = "DNI de Firma Inexistente";
                return uat;
            }
            uat.Status = 200;
            ApiMicPersonas20 api = new ApiMicPersonas20();
            var documentonuevo = api.GeneraDocumentoEA(uat.UAT, uat.Documento, uat.Descripcion, uat.TipoDocumentoId, uat.DNIFirma);
            var stream = new MemoryStream();
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(documentonuevo.Token, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);
            qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
            uat.QR = stream.ToArray();
            uat.TokenDocumento = documentonuevo.Token;
            if(uat.EnviaMail==true)
            {
                string html = "";
                html = "<br/>Estimado: " + persona.Apellido + ", " + persona.Nombres + "<br/><br/>";
                html += "Se adjunta documento Para Firmar<br/><br/>";
                html += "<a\r\n  href=\"https://haberes20.cge.mil.ar/api/intranetea/FirmaDocumentoMail?UAT=" + uat.UAT+"&Token=" + documentonuevo.Token + "\"\r\n  style=\"\r\n    display: inline-block;\r\n    background-color: #007bff;\r\n    color: white;\r\n    text-decoration: none;\r\n    padding: 12px 24px;\r\n    font-size: 16px;\r\n    border-radius: 6px;\r\n  \">\r\n  Firmar Documento\r\n</a><br/><br/>";
                html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
                common.EnviarMail(persona.Email, "Firma de "+uat.Descripcion, html, "",uat.Documento,"Documento.pdf");
            }
            return uat;
        }
        [HttpPost]
        [Route("TraeFirmasDocumento")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MFirmasDocumentoDTO TraeFirmasDocumento([FromBody] MFirmasDocumentoDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var listafirmas = Context.DocumentosFirmas.Where(x => x.Documento.Token == uat.Token);
            var documento = Context.Documentos.FirstOrDefault(x => x.Token == uat.Token);
            List<MMisFirmas> firmas = new List<MMisFirmas>();
            foreach (var firma in listafirmas)
            {
                MMisFirmas firmado = new MMisFirmas();
                firmado.Firmado = firma.Firmada == null ? false : true;
                firmado.FechaFirmado = firma.Firmada;
                firmado.Fecha = firma.Solicitada;
                if (firma.SolicitaFirma!=null)
                {
                    firmado.DNISolicitante = firma.SolicitaFirma.DNI.ToString();
                    if (firma.SolicitaFirma.Categoria!=null)
                    {
                        firmado.Solicitante = firma.SolicitaFirma.Categoria.Abreviatura.Trim() + " " + firma.SolicitaFirma.Apellido.Trim() + ", " + firma.SolicitaFirma.Nombres.Trim();
                    }
                    else
                    {
                        firmado.Solicitante =  firma.SolicitaFirma.Apellido + ", " + firma.SolicitaFirma.Nombres;
                    }
                }
                firmado.Firmante=firma.Firmante.Categoria.Abreviatura.Trim()+" "+firma.Firmante.Apellido.Trim() + ", " + firma.Firmante.Nombres.Trim() ;
                firmado.DNIFirmante=firma.Firmante.DNI.ToString();
                firmado.TokenDocumento = uat.Token;
                firmado.Descripcion = documento.Descripcion;
                firmado.Tipo = documento.TipoDocumento.Nombre;
                firmado.QR=firma.QRFirma;
                firmado.FotoFirmante=firma.Firmante.Foto;
                firmado.FotoSolicitante = firma.SolicitaFirma.Foto;
                firmas.Add(firmado);
            }
            if (firmas.Count > 0)
            {
                uat.FirmasDocumento = firmas.OrderBy(x => x.Fecha).ToList();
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
        [Route("TraeListaLibreDeuda")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraeLibreDeudaDTO TraeListaLibreDeuda([FromBody] MTraeLibreDeudaDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var lista = Context.CertificadosLibreDeuda.Where(x => x.Persona.Id == Uat.Persona.Id).OrderBy(x => x.Fecha);
            List<MLibreDeudaDTO> certificados = new List<MLibreDeudaDTO>();
            foreach (var fila in lista)
            {
                MLibreDeudaDTO certificado = new MLibreDeudaDTO();
                certificado.Certificado=fila.Binario;
                certificado.Fecha= fila.Fecha;
                certificado.Descripcion = fila.Observaciones;
                certificado.Id = fila.Id;
                certificados.Add(certificado);
            }
            uat.Certificados = certificados;
            return uat;
        }
        [HttpPost]
        [Route("SolicitaLibreDeuda")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MAgregaLibreDeudaDTO SolicitaLibreDeuda([FromBody] MAgregaLibreDeudaDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var certificado=new CertificadosLibreDeuda();
            certificado.Persona = Uat.Persona;
            certificado.Observaciones = uat.Observaciones;
            certificado.Fecha = DateTime.Now;
            certificado.Firma = uat.Firma;
            Context.CertificadosLibreDeuda.Add(certificado);
            Context.SaveChanges();

            return uat;
        }
        [HttpPost]
        [Route("CancelaLibreDeuda")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MCancelaibreDeudaDTO CancelaLibreDeuda([FromBody] MCancelaibreDeudaDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var certificado = Context.CertificadosLibreDeuda.Find(uat.Id);
            Context.CertificadosLibreDeuda.Remove(certificado);
            Context.SaveChanges();
            return uat;
        }
        [HttpPost]
        [Route("TraeBiblioteca")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraeBibliotecaDTO TraeBiblioteca([FromBody] MTraeBibliotecaDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            BaseDataAccess db = new BaseDataAccess();
            string sql = "";
            sql += "select dir_id,dir_fecha,dir_descripcion,dir_filename,tid_nombre,dir_titulo,tdg_sis_codigo ";
            sql += "	from sce..Directivas ";
            sql += "		inner join sce..Tipos_Directivas on dir_tid_id=tid_id ";
            sql += "		inner join sce..Tipos_Directivas_Grupos on tid_grupo=tdg_id ";
            sql += "		where (tdg_sis_codigo='DIR' and @dir=1) or (tdg_sis_codigo='AYR' and @ayr=1) or (tdg_sis_codigo='PON' and @pon=1) or (tdg_sis_codigo='PAT' and @pat=1) or (tdg_sis_codigo='MAC' and @mac=1) or (tdg_sis_codigo='REG' and @reg=1) ";
            sql += "	order by dir_Fecha desc ";
            DataTable filas= db.GetDataTable(sql, db.GetParameter("dir", uat.DIR, "ayr",uat.AYR, "pon",uat.PON, "pat",uat.PAT, "mac",uat.MAC, "reg",uat.REG));
            List<MBibliotecaDTO> directivas = new List<MBibliotecaDTO>();
            foreach (DataRow fila in filas.Rows)
            {
                MBibliotecaDTO dir = new MBibliotecaDTO();
                dir.Id = Convert.ToInt32(fila["dir_id"]);
                dir.Descripcion = fila["dir_descripcion"].ToString();
                dir.Fecha = Convert.ToDateTime(fila["dir_fecha"]);
                dir.NombreArchivo = fila["dir_filename"].ToString();
                dir.Tipo = fila["tid_nombre"].ToString();
                dir.Titulo = fila["dir_titulo"].ToString();
                dir.TipoCodigo = fila["tdg_sis_codigo"].ToString();
                directivas.Add(dir);
            }
            uat.Biblioteca = directivas;
            return uat;
        }
        [HttpPost]
        [Route("TraeTiposBiblioteca")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraeTiposBibliotecaDTO TraeTiposBiblioteca([FromBody] MTraeTiposBibliotecaDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            BaseDataAccess db = new BaseDataAccess();
            string sql = "";
            sql += "select tid_id,tid_nombre ";
            sql += "		from sce..Tipos_Directivas ";
            sql += "	order by tid_id ";
            DataTable filas = db.GetDataTable(sql, null);
            List<TiposBibliotecaDTO> directivas = new List<TiposBibliotecaDTO>();
            foreach (DataRow fila in filas.Rows)
            {
                TiposBibliotecaDTO dir = new TiposBibliotecaDTO();
                dir.Id = Convert.ToInt32(fila["tid_id"]);
                dir.Nombre = fila["tid_nombre"].ToString();
                directivas.Add(dir);
            }
            uat.Tipos = directivas;
            return uat;
        }
        [HttpPost]
        [Route("EditaBiblioteca")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MAgregaBibliotecaDTO EditaBiblioteca([FromBody] MAgregaBibliotecaDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            BaseDataAccess db = new BaseDataAccess();
            string sql = "";
            sql += "update sce..directivas set dir_fecha=@fecha,dir_descripcion=@descripcion,dir_binario=@binario,dir_tid_id=@tid_id,dir_filename=@filename where dir_id=@id";
            db.ExecuteNonQuery(sql, db.GetParameter("fecha",uat.Fecha,"descripcion",uat.Descripcion,"binario",uat.Archivo,"tid_id",uat.TipoId,"filename",uat.FileName,"id",uat.Id));
            return uat;
        }
        [HttpPost]
        [Route("EliminaBiblioteca")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MAgregaBibliotecaDTO EliminaBiblioteca([FromBody] MAgregaBibliotecaDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            BaseDataAccess db = new BaseDataAccess();
            string sql = "";
            sql += "delete from sce..directivas where dir_id=@id";
            db.ExecuteNonQuery(sql, db.GetParameter("id", uat.Id));
            return uat;
        }
        [HttpPost]
        [Route("AgregaBiblioteca")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MAgregaBibliotecaDTO AgregaBiblioteca([FromBody] MAgregaBibliotecaDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            BaseDataAccess db = new BaseDataAccess();
            string sql = "";
            sql += "insert into sce..directivas (dir_fecha,dir_descripcion,dir_binario,dir_tid_id,dir_filename,dir_activo) values (@fecha,@descripcion,@binario,@tid_id,@filename,1)";
            db.ExecuteNonQuery(sql, db.GetParameter("fecha", uat.Fecha, "descripcion", uat.Descripcion, "binario", uat.Archivo, "tid_id", uat.TipoId, "filename", uat.FileName));
            return uat;
        }
        [HttpPost]
        [Route("TraeItemBiblioteca")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraeOtemBibliotecaDTO TraeItemBiblioteca([FromBody] MTraeOtemBibliotecaDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            BaseDataAccess db = new BaseDataAccess();
            string sql = "";
            sql += "select dir_binario,dir_tid_id,dir_descripcion,dir_filename,dir_fecha ";
            sql += "	from sce..Directivas ";
            sql += "		where dir_id=@id ";
            DataTable filas = db.GetDataTable(sql, db.GetParameter("id", uat.Id));
            uat.Fecha = Convert.ToDateTime(filas.Rows[0]["dir_fecha"]);
            uat.TipoId = Convert.ToInt32(filas.Rows[0]["dir_tid_id"]);
            uat.Descripcion = filas.Rows[0]["dir_descripcion"].ToString();
            uat.Archivo = (byte[])filas.Rows[0]["dir_binario"];
            uat.FileName = filas.Rows[0]["dir_filename"].ToString();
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
            var notificaciones = Context.Avisos.Where(x => x.SoloMensaje==false &&( x.Perfil == null || Context.PerfilesPersonas.Any(z => z.Persona.Id == Uat.Persona.Id && z.Perfil.Id == x.Perfil.Id))).OrderByDescending(x => x.Fecha).Select(x => new MNotificaciones { Fecha = x.Fecha, Descripcion = x.Texto, Id = x.Id, Titulo = x.Titulo, TomaConocimiento = false }).ToList();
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
        [Route("TraeAvisosActivos")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraeNotificacionesDTO TraeAvisosActivos([FromBody] MTraeNotificacionesDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            uat.Mensaje = "Correctamente";
            var notificaciones = Context.Avisos.Where(x => x.Baja==null).OrderByDescending(x => x.Fecha).Select(x => new MNotificaciones { Fecha = x.Fecha, Descripcion = x.Texto, Id = x.Id, Titulo = x.Titulo,Vencimiento=x.Vencimiento}).OrderByDescending(x=>x.Fecha).ToList();
            uat.Notificaciones = notificaciones;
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
        [Route("GrabaAviso")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MAgregaAvisoDTO GrabaAviso([FromBody] MAgregaAvisoDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            uat.Mensaje = "Aviso Grabado Correctamente";
            var aviso = new Avisos();
            if (uat.Id != 0)
            {
                aviso = Context.Avisos.Find(uat.Id);
            }
            aviso.Persiste = uat.Persiste;
            aviso.SoloMensaje = uat.SoloMensaje;
            aviso.TodosConceptos = true;
            aviso.Archivo1 = uat.Archivo1;
            aviso.Archivo2=uat.Archivo2;
            aviso.Fecha=DateTime.Now;
            aviso.Fondo = Context.Colores.FirstOrDefault(x=>x.Nombre==uat.Color);
            aviso.NombreArchivo1 = uat.NombreArchivo1;
            aviso.NombreArchivo2= uat.NombreArchivo2;
            aviso.Texto=uat.Texto;
            aviso.Titulo = uat.Titulo;
            aviso.Vencimiento = uat.Vencimiento;
            if (uat.Id==0)
            {
                Context.Avisos.Add(aviso);
            }
            else
            {
                Context.Avisos.Update(aviso);
            }
            Context.SaveChanges();
            return uat;
        }
        [HttpPost]
        [Route("BorraAviso")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MAgregaAvisoDTO BorraAviso([FromBody] MAgregaAvisoDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            uat.Mensaje = "Aviso Grabado Correctamente";
            var aviso = new Avisos();
            if (uat.Id != 0)
            {
                aviso = Context.Avisos.Find(uat.Id);
            }
            aviso.Baja=DateTime.Now;
            Context.Avisos.Update(aviso);
            Context.SaveChanges();
            return uat;
        }
        [HttpPost]
        [Route("TraeAviso")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MAgregaAvisoDTO TraeAviso([FromBody] MAgregaAvisoDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            uat.Mensaje = "Aviso Leido Correctamente";
            var aviso = Context.Avisos.FirstOrDefault(x=> x.Id==uat.Id);
            if (aviso == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Aviso Inexistente";
                return uat;
            }
            uat.Persiste = aviso.Persiste;
            uat.SoloMensaje = aviso.SoloMensaje;
            uat.Archivo1 = aviso.Archivo1;
            uat.Archivo2 = aviso.Archivo2;
            uat.Fecha = aviso.Fecha;
            if (aviso.Fondo!=null)
            {
                uat.Color = aviso.Fondo.Nombre;
            }
            uat.NombreArchivo1 = aviso.NombreArchivo1;
            uat.NombreArchivo2 = aviso.NombreArchivo2;
            uat.Texto = aviso.Texto;
            uat.Titulo = aviso.Titulo;
            uat.Vencimiento = aviso.Vencimiento;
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
        [Route("DenunciaDebito")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MDenunciaDebitoDTO DenunciaDebito([FromBody] MDenunciaDebitoDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            uat.Mensaje = "Debito Informado";
            var denuncia = new DenuncuaDebito();
            denuncia.Persona = Uat.Persona;
            denuncia.Descripcion = uat.Descripcion;
            denuncia.FechaDebito = uat.FechaDebito;
            denuncia.Monto = uat.Monto;
            denuncia.Imagen=uat.Imagen;
            Context.DenuncuaDebito.Add(denuncia);
            Context.SaveChanges();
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
        [Route("BuscaPersona")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public TraePersonasDTO BuscaPersonas([FromBody] TraePersonasDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var Persona = uat.TextoABuscar;
            var persona = Uat.Persona;
            int LiquidacionId = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.FechaPublicacionDGAF != null).Id;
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
                var personas = Context.Personas
                    .Where(x => x.Categoria.LiquidaHaberes == true && (x.Unidad.ULH.Id == persona.Unidad.ULH.Id || persona.EsAdministrador == true || persona.Perfil.NivelEjercito == true) && x.FechaAltaProvisoria == null && x.Apellido.Contains(apellido) && x.Nombres.Contains(nombres))
                    .Select(x => new ListaPersonasDTO
                    {
                        Apellido=x.Apellido,
                        Id = x.Id,
                        Nombres=x.Nombres,
                        Categoria=x.Categoria.Abreviatura,
                        Unidad=x.Unidad.Abreviatura
                    }).Take(50).ToList();
                uat.Personas = personas;
            }
            else
            {
                var personas = Context.Personas
                    .Where(x => x.Categoria.LiquidaHaberes == true && (x.Unidad.ULH.Id == persona.Unidad.ULH.Id || persona.EsAdministrador == true || persona.Perfil.NivelEjercito == true) && x.FechaAltaProvisoria == null && x.DNI == DNI)
                    .Select(x => new ListaPersonasDTO
                    {
                        Apellido = x.Apellido,
                        Id = x.Id,
                        Nombres = x.Nombres,
                        Categoria = x.Categoria.Abreviatura,
                        Unidad = x.Unidad.Abreviatura
                    }).Take(50).ToList();
                uat.Personas = personas;
            }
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
        [Route("EjecucionMAPEA")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public TraeMAPEADTO EjecucionMAPEA([FromBody] TraeMAPEADTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            BaseDataAccess db = new BaseDataAccess();
            string sql = "";
            sql += "		select sum(ejs_disponible) as credito,ejs_inciso,cen.uni_codigo as cen_codigo,cen.uni_nombre as cen_nombre,des.uni_codigo as des_codigo,des.uni_nombre as des_nombre  ";
            sql += "			from sce..Ejecucion_SLU_Actual ";
            sql += "				inner join (select aiu_acf_id,max(aiu_uni_des) as aiu_uni_des,max(aiu_uni_cen) as aiu_uni_cen from sce..Actividades_Internas_Unidades group by aiu_acf_id) as aiu on ejs_acf_id=aiu_acf_id  ";
            sql += "				left outer join sce..unidades as cen on aiu_uni_cen=cen.uni_codigo ";
            sql += "				left outer join sce..unidades as des on aiu_uni_des=des.uni_codigo ";
            sql += "				where ejs_fte_fin=11 and ejs_inciso>1 and (ejs_disponible>0) ";
            sql += "				group by ejs_inciso,cen.uni_codigo,cen.uni_nombre,des.uni_codigo,des.uni_nombre ";
            DataTable dtEje = db.GetDataTable(sql, null);
            List<ListaMAPEADTO> lista=new List<ListaMAPEADTO>();
            foreach (DataRow fila in dtEje.Rows)
            {
                ListaMAPEADTO dato = new ListaMAPEADTO();
                dato.CodigoUnidad = Convert.ToInt32(fila["des_codigo"]);
                dato.DescripcionUnidad = fila["des_nombre"].ToString();
                dato.CodigoCentralizada = Convert.ToInt32(fila["cen_codigo"]);
                dato.DescripcionCentralizada = fila["cen_nombre"].ToString();
                dato.Inciso = Convert.ToInt32(fila["ejs_inciso"]);
                dato.CreditoVigente = Convert.ToDecimal(fila["credito"]);
                lista.Add(dato);
            }
            uat.Lista = lista;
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

        [Route("_ValidaRecibo")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public IActionResult _ValidaRecibo(string token)
        {
            var liquidacion = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Token == token);
            string parametros = "&id=" + liquidacion.Id.ToString();
            parametros += "&convenio=false";
            parametros += "&completo=0";
            parametros += "&Provisorio=0";
            return new FileContentResult(common.Reporting("ReciboHaberComprobacion", parametros, "PDF", Context), "application/pdf");
        }
        [HttpPost]
        [Route("MateoTraeDatosPersonaToken")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoTraeDatosPersonaTokenDTO MateoTraeDatosPersonaToken([FromBody] MateoTraeDatosPersonaTokenDTO uat)
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == uat.DNI && x.Password == uat.Password && x.Baja==null && x.FechaAltaProvisoria==null && x.NOU>0);
            if (persona == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona No Encontrada o Clave Erronea!!!";
                return uat;
            }
            uat.Apellido = persona.Apellido;
            uat.Nombres = persona.Nombres;
            uat.Status = 200;
            if (persona.Unidad.SAF!=null)
            {
                uat.Unidad = persona.Unidad.SAF.Codigo;
                uat.NombreUnidad = persona.Unidad.SAF.Nombre;
            }
            uat.DNI = Convert.ToInt32(persona.DNI);
            uat.Categoria = persona.Categoria.Abreviatura;
            uat.Token = common.GenerarToken(10);
            uat.Email = persona.Email;
            uat.Mail = persona.Email;
            if (persona.Foto != null)
            {
                uat.Foto = persona.Foto;
                uat.FotoString = "data:image/jpeg;base64," + Convert.ToBase64String(persona.Foto);
            }
            uat.TableroSimplificado = false;
            var perfilsimplificado = Context.PerfilesPersonas.FirstOrDefault(x => x.Persona.Id == persona.Id && x.Perfil.Sistema.Id == 11);
            var perfilnormal= Context.PerfilesPersonas.FirstOrDefault(x => x.Persona.Id == persona.Id && x.Perfil.Sistema.Id == 9);
            if (perfilsimplificado != null && perfilnormal == null)
            {
                uat.TableroSimplificado = true;
            }
            return uat;
        }

        [HttpPost]
        [Route("MateoTraeTiposPersonaToken")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoTraeTiposPersonaTokenDTO MateoTraeTiposPersonaToken([FromBody] MateoTraeTiposPersonaTokenDTO uat)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT).Persona;
            if (persona == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona No Encontrada o Clave Erronea!!!";
                return uat;
            }
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && x.FechaEmisionRecibo != null);
            List<MateoTraeTiposPersonaTokenListaDTO> lista = new List<MateoTraeTiposPersonaTokenListaDTO>();
            MateoTraeTiposPersonaTokenListaDTO registro=new MateoTraeTiposPersonaTokenListaDTO();
            registro.Categoria = "Oficiales";
            registro.Cantidad = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id==liquidacion.Id && (x.Unidad.SAF.Codigo == uat.SAF.ToString() || uat.NivelEjercito==true) && x.Categoria.Oficial == true);
            registro.TotalRetribucion = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && (x.Unidad.SAF.Codigo == uat.SAF.ToString() || uat.NivelEjercito == true) && x.Categoria.Oficial == true).Sum(x=>x.Bruto);
            lista.Add(registro);
            MateoTraeTiposPersonaTokenListaDTO registro2 = new MateoTraeTiposPersonaTokenListaDTO();
            registro2.Categoria = "Suboficiales";
            registro2.Cantidad = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && (x.Unidad.SAF.Codigo == uat.SAF.ToString() || uat.NivelEjercito == true) && x.Categoria.Suboficial == true);
            registro2.TotalRetribucion = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && (x.Unidad.SAF.Codigo == uat.SAF.ToString() || uat.NivelEjercito == true) && x.Categoria.Suboficial == true).Sum(x => x.Bruto);
            lista.Add(registro2);
            MateoTraeTiposPersonaTokenListaDTO registro3 = new MateoTraeTiposPersonaTokenListaDTO();
            registro3.Categoria = "Soldados";
            registro3.Cantidad = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && (x.Unidad.SAF.Codigo == uat.SAF.ToString() || uat.NivelEjercito == true) && x.Categoria.Soldado == true);
            registro3.TotalRetribucion = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && (x.Unidad.SAF.Codigo == uat.SAF.ToString() || uat.NivelEjercito == true) && x.Categoria.Soldado == true).Sum(x => x.Bruto);
            lista.Add(registro3);
            MateoTraeTiposPersonaTokenListaDTO registro4 = new MateoTraeTiposPersonaTokenListaDTO();
            registro4.Categoria = "Clero";
            registro4.Cantidad = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && (x.Unidad.SAF.Codigo == uat.SAF.ToString() || uat.NivelEjercito == true) && x.Categoria.Clero == true);
            registro4.TotalRetribucion = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && (x.Unidad.SAF.Codigo == uat.SAF.ToString() || uat.NivelEjercito == true) && x.Categoria.Clero == true).Sum(x => x.Bruto);
            lista.Add(registro4);
            MateoTraeTiposPersonaTokenListaDTO registro5 = new MateoTraeTiposPersonaTokenListaDTO();
            registro5.Categoria = "Civiles";
            registro5.Cantidad = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && (x.Unidad.SAF.Codigo == uat.SAF.ToString() || uat.NivelEjercito == true) && x.Categoria.Escalafon.Civil == true);
            registro5.TotalRetribucion = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && (x.Unidad.SAF.Codigo == uat.SAF.ToString() || uat.NivelEjercito == true) && x.Categoria.Escalafon.Civil == true).Sum(x => x.Bruto);
            lista.Add(registro5);
            MateoTraeTiposPersonaTokenListaDTO registro6 = new MateoTraeTiposPersonaTokenListaDTO();
            registro6.Categoria = "Docentes";
            registro6.Cantidad = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && (x.Unidad.SAF.Codigo == uat.SAF.ToString() || uat.NivelEjercito == true) && x.Categoria.Escalafon.Docente == true);
            registro6.TotalRetribucion = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && (x.Unidad.SAF.Codigo == uat.SAF.ToString() || uat.NivelEjercito == true) && x.Categoria.Escalafon.Docente == true).Sum(x => x.Bruto);
            lista.Add(registro6);
            uat.Lista = lista;
            uat.Status = 200;
            return uat;
        }
        [HttpPost]
        [Route("MateoTraeDatosTiposPersonaToken")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoTraeDatosTiposPersonaTokenDTO MateoTraeDatosTiposPersonaToken([FromBody] MateoTraeDatosTiposPersonaTokenDTO uat)
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == uat.DNI && x.Password == uat.Password);
            if (persona == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona No Encontrada o Clave Erronea!!!";
                return uat;
            }
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && x.FechaEmisionRecibo != null);
            if (uat.Tipo=="Oficiales")
            {
                uat.Lista = Context.LiquidacionesPersonas.Where(x => (x.Unidad.SAF.Id == persona.Unidad.SAF.Id || uat.NivelEjercito==true) && x.Categoria.Oficial == true && x.Liquidacion.Id==liquidacion.Id).OrderBy(x=>x.Categoria.CodigoCGE).ThenBy(x=>x.Persona.Apellido).Select(x => new MateoTraeDatosTiposPersonaTokenListaDTO { DNI = Convert.ToInt32(x.Persona.DNI),Apellido=x.Persona.Apellido,Nombres=x.Persona.Nombres,Bruto=x.Bruto,Descuentos=x.Descuentos,Neto=x.Neto,Grado=x.Categoria.Abreviatura,Unidad=x.Unidad.Abreviatura }).ToList();
            }
            if (uat.Tipo == "Suboficiales")
            {
                uat.Lista = Context.LiquidacionesPersonas.Where(x => (x.Unidad.SAF.Id == persona.Unidad.SAF.Id || uat.NivelEjercito == true) && x.Categoria.Suboficial == true && x.Liquidacion.Id == liquidacion.Id).OrderBy(x => x.Categoria.CodigoCGE).ThenBy(x => x.Persona.Apellido).Select(x => new MateoTraeDatosTiposPersonaTokenListaDTO { DNI = Convert.ToInt32(x.Persona.DNI), Apellido = x.Persona.Apellido, Nombres = x.Persona.Nombres, Bruto = x.Bruto, Descuentos = x.Descuentos, Neto = x.Neto, Grado = x.Categoria.Abreviatura, Unidad = x.Unidad.Abreviatura }).ToList();
            }
            if (uat.Tipo == "Soldados")
            {
                uat.Lista = Context.LiquidacionesPersonas.Where(x => (x.Unidad.SAF.Id == persona.Unidad.SAF.Id || uat.NivelEjercito == true) && x.Categoria.Soldado == true && x.Liquidacion.Id == liquidacion.Id).OrderBy(x => x.Categoria.CodigoCGE).ThenBy(x => x.Persona.Apellido).Select(x => new MateoTraeDatosTiposPersonaTokenListaDTO { DNI = Convert.ToInt32(x.Persona.DNI), Apellido = x.Persona.Apellido, Nombres = x.Persona.Nombres, Bruto = x.Bruto, Descuentos = x.Descuentos, Neto = x.Neto, Grado = x.Categoria.Abreviatura, Unidad = x.Unidad.Abreviatura }).ToList();
            }
            if (uat.Tipo == "Clero")
            {
                uat.Lista = Context.LiquidacionesPersonas.Where(x => (x.Unidad.SAF.Id == persona.Unidad.SAF.Id || uat.NivelEjercito == true) && x.Categoria.Clero == true && x.Liquidacion.Id == liquidacion.Id).OrderBy(x => x.Categoria.CodigoCGE).ThenBy(x => x.Persona.Apellido).Select(x => new MateoTraeDatosTiposPersonaTokenListaDTO { DNI = Convert.ToInt32(x.Persona.DNI), Apellido = x.Persona.Apellido, Nombres = x.Persona.Nombres, Bruto = x.Bruto, Descuentos = x.Descuentos, Neto = x.Neto, Grado = x.Categoria.Abreviatura, Unidad = x.Unidad.Abreviatura }).ToList();
            }
            if (uat.Tipo == "Civiles")
            {
                uat.Lista = Context.LiquidacionesPersonas.Where(x => (x.Unidad.SAF.Id == persona.Unidad.SAF.Id || uat.NivelEjercito == true) && x.Categoria.Escalafon.Civil == true && x.Liquidacion.Id == liquidacion.Id).OrderBy(x => x.Categoria.CodigoCGE).ThenBy(x => x.Persona.Apellido).Select(x => new MateoTraeDatosTiposPersonaTokenListaDTO { DNI = Convert.ToInt32(x.Persona.DNI), Apellido = x.Persona.Apellido, Nombres = x.Persona.Nombres, Bruto = x.Bruto, Descuentos = x.Descuentos, Neto = x.Neto, Grado = x.Categoria.Abreviatura, Unidad = x.Unidad.Abreviatura }).ToList();
            }
            if (uat.Tipo == "Docentes")
            {
                uat.Lista = Context.LiquidacionesPersonas.Where(x => (x.Unidad.SAF.Id == persona.Unidad.SAF.Id || uat.NivelEjercito == true) && x.Categoria.Escalafon.Docente == true && x.Liquidacion.Id == liquidacion.Id).OrderBy(x => x.Categoria.CodigoCGE).ThenBy(x => x.Persona.Apellido).Select(x => new MateoTraeDatosTiposPersonaTokenListaDTO { DNI = Convert.ToInt32(x.Persona.DNI), Apellido = x.Persona.Apellido, Nombres = x.Persona.Nombres, Bruto = x.Bruto, Descuentos = x.Descuentos, Neto = x.Neto, Grado = x.Categoria.Abreviatura, Unidad = x.Unidad.Abreviatura }).ToList();
            }
            uat.Status = 200;
            return uat;
        }
        [HttpPost]
        [Route("MateoTraeDatosPobrezaToken")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoTraeDatosPobrezaTokenDTO MateoTraeDatosPobrezaToken([FromBody] MateoTraeDatosPobrezaTokenDTO uat)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token==uat.UAT).Persona;
            if (persona == null)
            {
                uat.Status = 500; 
                uat.Mensaje = "Persona No Encontrada o Clave Erronea!!!";
                return uat;
            }
            List< MateoTraeDatosPobrezaTokenListaDTO> lista = new List<MateoTraeDatosPobrezaTokenListaDTO>();
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && x.FechaEmisionRecibo != null);
            var oficiales = new MateoTraeDatosPobrezaTokenListaDTO();
            oficiales.Efectivo = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Categoria.Oficial == true && (uat.NivelEjercito==true || x.Unidad.SAF.Codigo==uat.SAF.ToString()));
            oficiales.Indigencia= Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial == false && x.Categoria.Oficial == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto < uat.CanastaAlimentariax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto < uat.CanastaAlimentariax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto < uat.CanastaAlimentariax3 && x.CantidadPersonasCCD == 3) || (x.Bruto < uat.CanastaAlimentariax4 && x.CantidadPersonasCCD == 4) || (x.Bruto < uat.CanastaAlimentariax5 && x.CantidadPersonasCCD > 4)));
            oficiales.Sobre = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial == false && x.Categoria.Oficial == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto >= uat.CanastaBasicax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto >= uat.CanastaBasicax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto >= uat.CanastaBasicax3 && x.CantidadPersonasCCD == 3) || (x.Bruto >= uat.CanastaBasicax4 && x.CantidadPersonasCCD == 4) || (x.Bruto >= uat.CanastaBasicax5 && x.CantidadPersonasCCD > 4)));
            oficiales.Pobreza = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial == false && x.Categoria.Oficial == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto < uat.CanastaBasicax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto < uat.CanastaBasicax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto < uat.CanastaBasicax3 && x.CantidadPersonasCCD == 3) || (x.Bruto < uat.CanastaBasicax4 && x.CantidadPersonasCCD == 4) || (x.Bruto < uat.CanastaBasicax5 && x.CantidadPersonasCCD > 4)));
            oficiales.FueraDeAnalisis = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && (x.Persona.Baja != null || x.Persona.SituacionEspecial==true) && x.Categoria.Oficial == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()));
            oficiales.Tipo = "Oficiales";
            lista.Add(oficiales);
            var suboficiales = new MateoTraeDatosPobrezaTokenListaDTO();
            suboficiales.Efectivo = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Categoria.Suboficial == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()));
            suboficiales.Indigencia = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial == false && x.Categoria.Suboficial == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto < uat.CanastaAlimentariax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto < uat.CanastaAlimentariax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto < uat.CanastaAlimentariax3 && x.CantidadPersonasCCD == 3) || (x.Bruto < uat.CanastaAlimentariax4 && x.CantidadPersonasCCD == 4) || (x.Bruto < uat.CanastaAlimentariax5 && x.CantidadPersonasCCD > 4)));
            suboficiales.Sobre = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial == false && x.Categoria.Suboficial == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto >= uat.CanastaBasicax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto >= uat.CanastaBasicax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto >= uat.CanastaBasicax3 && x.CantidadPersonasCCD == 3) || (x.Bruto >= uat.CanastaBasicax4 && x.CantidadPersonasCCD == 4) || (x.Bruto >= uat.CanastaBasicax5 && x.CantidadPersonasCCD > 4)));
            suboficiales.Pobreza = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial == false && x.Categoria.Suboficial == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto < uat.CanastaBasicax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto < uat.CanastaBasicax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto < uat.CanastaBasicax3 && x.CantidadPersonasCCD == 3) || (x.Bruto < uat.CanastaBasicax4 && x.CantidadPersonasCCD == 4) || (x.Bruto < uat.CanastaBasicax5 && x.CantidadPersonasCCD > 4)));
            suboficiales.FueraDeAnalisis = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && (x.Persona.Baja != null || x.Persona.SituacionEspecial == true) && x.Categoria.Suboficial == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()));
            suboficiales.Tipo = "Suboficiales";
            lista.Add(suboficiales);
            var soldados = new MateoTraeDatosPobrezaTokenListaDTO();
            soldados.Efectivo = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id  && x.Categoria.Soldado == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()));
            soldados.Indigencia = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial == false && x.Categoria.Soldado == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto < uat.CanastaAlimentariax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto < uat.CanastaAlimentariax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto < uat.CanastaAlimentariax3 && x.CantidadPersonasCCD == 3) || (x.Bruto < uat.CanastaAlimentariax4 && x.CantidadPersonasCCD == 4) || (x.Bruto < uat.CanastaAlimentariax5 && x.CantidadPersonasCCD > 4)));
            soldados.Sobre = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial == false && x.Categoria.Soldado == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto >= uat.CanastaBasicax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto >= uat.CanastaBasicax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto >= uat.CanastaBasicax3 && x.CantidadPersonasCCD == 3) || (x.Bruto >= uat.CanastaBasicax4 && x.CantidadPersonasCCD == 4) || (x.Bruto >= uat.CanastaBasicax5 && x.CantidadPersonasCCD > 4)));
            soldados.Pobreza = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial == false && x.Categoria.Soldado == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto < uat.CanastaBasicax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto < uat.CanastaBasicax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto < uat.CanastaBasicax3 && x.CantidadPersonasCCD == 3) || (x.Bruto < uat.CanastaBasicax4 && x.CantidadPersonasCCD == 4) || (x.Bruto < uat.CanastaBasicax5 && x.CantidadPersonasCCD > 4)));
            soldados.FueraDeAnalisis = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && (x.Persona.Baja != null || x.Persona.SituacionEspecial == true) && x.Categoria.Soldado == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()));
            soldados.Tipo = "Soldados";
            lista.Add(soldados);
            var clero = new MateoTraeDatosPobrezaTokenListaDTO();
            clero.Efectivo = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Categoria.Clero == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()));
            clero.Indigencia = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial == false && x.Categoria.Clero == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto < uat.CanastaAlimentariax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto < uat.CanastaAlimentariax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto < uat.CanastaAlimentariax3 && x.CantidadPersonasCCD == 3) || (x.Bruto < uat.CanastaAlimentariax4 && x.CantidadPersonasCCD == 4) || (x.Bruto < uat.CanastaAlimentariax5 && x.CantidadPersonasCCD > 4)));
            clero.Sobre = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial == false && x.Categoria.Clero == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto >= uat.CanastaBasicax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto >= uat.CanastaBasicax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto >= uat.CanastaBasicax3 && x.CantidadPersonasCCD == 3) || (x.Bruto >= uat.CanastaBasicax4 && x.CantidadPersonasCCD == 4) || (x.Bruto >= uat.CanastaBasicax5 && x.CantidadPersonasCCD > 4)));
            clero.Pobreza = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial == false && x.Categoria.Clero == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto < uat.CanastaBasicax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto < uat.CanastaBasicax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto < uat.CanastaBasicax3 && x.CantidadPersonasCCD == 3) || (x.Bruto < uat.CanastaBasicax4 && x.CantidadPersonasCCD == 4) || (x.Bruto < uat.CanastaBasicax5 && x.CantidadPersonasCCD > 4)));
            clero.FueraDeAnalisis = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja != null && x.Categoria.Clero == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()));
            clero.Tipo = "Clero";
            lista.Add(clero);
            var civiles = new MateoTraeDatosPobrezaTokenListaDTO();
            civiles.Efectivo = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Categoria.Escalafon.Civil == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()));
            civiles.Indigencia = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial==false && x.Categoria.Escalafon.Civil == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto < uat.CanastaAlimentariax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto < uat.CanastaAlimentariax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto < uat.CanastaAlimentariax3 && x.CantidadPersonasCCD == 3) || (x.Bruto < uat.CanastaAlimentariax4 && x.CantidadPersonasCCD == 4) || (x.Bruto < uat.CanastaAlimentariax5 && x.CantidadPersonasCCD > 4)));
            civiles.Sobre = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial == false && x.Categoria.Escalafon.Civil == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto >= uat.CanastaBasicax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto >= uat.CanastaBasicax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto >= uat.CanastaBasicax3 && x.CantidadPersonasCCD == 3) || (x.Bruto >= uat.CanastaBasicax4 && x.CantidadPersonasCCD == 4) || (x.Bruto >= uat.CanastaBasicax5 && x.CantidadPersonasCCD > 4)));
            civiles.Pobreza = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial == false && x.Categoria.Escalafon.Civil == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto < uat.CanastaBasicax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto < uat.CanastaBasicax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto < uat.CanastaBasicax3 && x.CantidadPersonasCCD == 3) || (x.Bruto < uat.CanastaBasicax4 && x.CantidadPersonasCCD == 4) || (x.Bruto < uat.CanastaBasicax5 && x.CantidadPersonasCCD > 4)));
            civiles.FueraDeAnalisis = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && (x.Persona.Baja != null || x.Persona.SituacionEspecial == true) && x.Categoria.Escalafon.Civil == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()));
            civiles.Tipo = "Civiles";
            lista.Add(civiles);
            var docentes = new MateoTraeDatosPobrezaTokenListaDTO();
            docentes.Efectivo = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Categoria.Escalafon.Docente == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()));
            docentes.Indigencia = 0;
            docentes.Sobre = 0;
            docentes.Pobreza = 0;
            docentes.FueraDeAnalisis = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Categoria.Escalafon.Docente == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()));
            docentes.Tipo = "Docentes";
            lista.Add(docentes);
            uat.Lista = lista;
            uat.Status = 200;
            return uat;
        }
        [HttpPost]
        [Route("MateoTraeDatosQuiebrasToken")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoTraeDatosQuiebrasTokenDTO MateoTraeDatosQuiebrasToken([FromBody] MateoTraeDatosQuiebrasTokenDTO uat)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT).Persona;
            if (persona == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona No Encontrada o Clave Erronea!!!";
                return uat;
            }
            List<MateoTraeDatosQuiebrasTokenListaDTO> lista = new List<MateoTraeDatosQuiebrasTokenListaDTO>();
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && x.FechaEmisionRecibo != null);
            var oficiales = new MateoTraeDatosQuiebrasTokenListaDTO();
            oficiales.Efectivo = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Categoria.Oficial == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()));
            oficiales.SinQuiebra = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Categoria.Oficial == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && !(x.Persona.QuiebraDesde!=null && x.Persona.QuiebraDesde<=x.Liquidacion.FechaPeriodoInicio && x.Persona.QuiebraHasta>=x.Liquidacion.FechaPeriodoFinal));
            oficiales.ConQuiebra = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Categoria.Oficial == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && (x.Persona.QuiebraDesde != null && x.Persona.QuiebraDesde <= x.Liquidacion.FechaPeriodoInicio && x.Persona.QuiebraHasta >= x.Liquidacion.FechaPeriodoFinal));
            oficiales.Tipo = "Oficiales";
            lista.Add(oficiales);
            var suboficiales = new MateoTraeDatosQuiebrasTokenListaDTO();
            suboficiales.Efectivo = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Categoria.Suboficial == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()));
            suboficiales.SinQuiebra = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Categoria.Suboficial == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && !(x.Persona.QuiebraDesde != null && x.Persona.QuiebraDesde <= x.Liquidacion.FechaPeriodoInicio && x.Persona.QuiebraHasta >= x.Liquidacion.FechaPeriodoFinal));
            suboficiales.ConQuiebra = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Categoria.Suboficial == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && (x.Persona.QuiebraDesde != null && x.Persona.QuiebraDesde <= x.Liquidacion.FechaPeriodoInicio && x.Persona.QuiebraHasta >= x.Liquidacion.FechaPeriodoFinal));
            suboficiales.Tipo = "Suboficiales";
            lista.Add(suboficiales);
            var soldados = new MateoTraeDatosQuiebrasTokenListaDTO();
            soldados.Efectivo = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Categoria.Soldado == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()));
            soldados.SinQuiebra = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Categoria.Soldado == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && !(x.Persona.QuiebraDesde != null && x.Persona.QuiebraDesde <= x.Liquidacion.FechaPeriodoInicio && x.Persona.QuiebraHasta >= x.Liquidacion.FechaPeriodoFinal));
            soldados.ConQuiebra = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Categoria.Soldado == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && (x.Persona.QuiebraDesde != null && x.Persona.QuiebraDesde <= x.Liquidacion.FechaPeriodoInicio && x.Persona.QuiebraHasta >= x.Liquidacion.FechaPeriodoFinal));
            soldados.Tipo = "Soldados";
            lista.Add(soldados);
            var clero = new MateoTraeDatosQuiebrasTokenListaDTO();
            clero.Efectivo = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Categoria.Clero == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()));
            clero.SinQuiebra = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Categoria.Clero == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && !(x.Persona.QuiebraDesde != null && x.Persona.QuiebraDesde <= x.Liquidacion.FechaPeriodoInicio && x.Persona.QuiebraHasta >= x.Liquidacion.FechaPeriodoFinal));
            clero.ConQuiebra = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Categoria.Clero == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && (x.Persona.QuiebraDesde != null && x.Persona.QuiebraDesde <= x.Liquidacion.FechaPeriodoInicio && x.Persona.QuiebraHasta >= x.Liquidacion.FechaPeriodoFinal));
            clero.Tipo = "Clero";
            lista.Add(clero);
            var civiles = new MateoTraeDatosQuiebrasTokenListaDTO();
            civiles.Efectivo = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Categoria.Escalafon.Civil == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()));
            civiles.SinQuiebra = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Categoria.Escalafon.Civil == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && !(x.Persona.QuiebraDesde != null && x.Persona.QuiebraDesde <= x.Liquidacion.FechaPeriodoInicio && x.Persona.QuiebraHasta >= x.Liquidacion.FechaPeriodoFinal));
            civiles.ConQuiebra = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Categoria.Escalafon.Civil == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && (x.Persona.QuiebraDesde != null && x.Persona.QuiebraDesde <= x.Liquidacion.FechaPeriodoInicio && x.Persona.QuiebraHasta >= x.Liquidacion.FechaPeriodoFinal));
            civiles.Tipo = "Civiles";
            lista.Add(civiles);
            var docentes = new MateoTraeDatosQuiebrasTokenListaDTO();
            docentes.Efectivo = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Categoria.Escalafon.Docente == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()));
            docentes.SinQuiebra = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Categoria.Escalafon.Docente == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && !(x.Persona.QuiebraDesde != null && x.Persona.QuiebraDesde <= x.Liquidacion.FechaPeriodoInicio && x.Persona.QuiebraHasta >= x.Liquidacion.FechaPeriodoFinal));
            docentes.ConQuiebra = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Categoria.Escalafon.Docente == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && (x.Persona.QuiebraDesde != null && x.Persona.QuiebraDesde <= x.Liquidacion.FechaPeriodoInicio && x.Persona.QuiebraHasta >= x.Liquidacion.FechaPeriodoFinal));
            docentes.Tipo = "Docentes";
            lista.Add(docentes);
            uat.Lista = lista;
            uat.Status = 200;
            return uat;
        }
        [HttpPost]
        [Route("MateoTraeDatosPobrezaDetalleToken")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoTraeDatosPobrezaTokenDTO MateoTraeDatosPobrezaDetalleToken([FromBody] MateoTraeDatosPobrezaTokenDTO uat)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT).Persona;
            if (persona == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona No Encontrada o Clave Erronea!!!";
                return uat;
            }
            List<MateoTraeDatosPobrezaTokenListaDTO> lista = new List<MateoTraeDatosPobrezaTokenListaDTO>();
            var listadetalle = new MateoTraeDatosPobrezaTokenListaDTO();
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && x.FechaEmisionRecibo != null);
            List<MateoTraeDatosPobrezaTokenListaPersonalDTO> listado = new List<MateoTraeDatosPobrezaTokenListaPersonalDTO>();
            if (uat.Tipo==1)
            {
                var basica = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial == false && x.Categoria.Oficial == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto < uat.CanastaBasicax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto < uat.CanastaBasicax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto < uat.CanastaBasicax3 && x.CantidadPersonasCCD == 3) || (x.Bruto < uat.CanastaBasicax4 && x.CantidadPersonasCCD == 4) || (x.Bruto < uat.CanastaBasicax5 && x.CantidadPersonasCCD > 4))).OrderBy(x=>x.Categoria.CodigoCGE);
                foreach (var item in basica)
                {
                    var detalle = new MateoTraeDatosPobrezaTokenListaPersonalDTO();
                    detalle.Apellido = item.Persona.Apellido;
                    detalle.Nombres = item.Persona.Nombres;
                    detalle.Bruto = item.Bruto;
                    detalle.Grado = item.Categoria.Abreviatura;
                    detalle.Unidad = item.Unidad.Abreviatura;
                    detalle.GrupoFamiliar = item.CantidadPersonasCCD==0?1:item.CantidadPersonasCCD;
                    detalle.Tipo = "Oficiales";
                    listado.Add(detalle);
                }
                basica = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial == false && x.Categoria.Suboficial == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto < uat.CanastaBasicax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto < uat.CanastaBasicax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto < uat.CanastaBasicax3 && x.CantidadPersonasCCD == 3) || (x.Bruto < uat.CanastaBasicax4 && x.CantidadPersonasCCD == 4) || (x.Bruto < uat.CanastaBasicax5 && x.CantidadPersonasCCD > 4))).OrderBy(x => x.Categoria.CodigoCGE);
                foreach (var item in basica)
                {
                    var detalle = new MateoTraeDatosPobrezaTokenListaPersonalDTO();
                    detalle.Apellido = item.Persona.Apellido;
                    detalle.Nombres = item.Persona.Nombres;
                    detalle.Bruto = item.Bruto;
                    detalle.Grado = item.Categoria.Abreviatura;
                    detalle.GrupoFamiliar = item.CantidadPersonasCCD == 0 ? 1 : item.CantidadPersonasCCD;
                    detalle.Unidad = item.Unidad.Abreviatura;
                    detalle.Tipo = "Subficiales";
                    listado.Add(detalle);
                }
                basica = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial == false && x.Categoria.Soldado == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto < uat.CanastaBasicax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto < uat.CanastaBasicax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto < uat.CanastaBasicax3 && x.CantidadPersonasCCD == 3) || (x.Bruto < uat.CanastaBasicax4 && x.CantidadPersonasCCD == 4) || (x.Bruto < uat.CanastaBasicax5 && x.CantidadPersonasCCD > 4))).OrderBy(x => x.Categoria.CodigoCGE);
                foreach (var item in basica)
                {
                    var detalle = new MateoTraeDatosPobrezaTokenListaPersonalDTO();
                    detalle.Apellido = item.Persona.Apellido;
                    detalle.Nombres = item.Persona.Nombres;
                    detalle.Bruto = item.Bruto;
                    detalle.Grado = item.Categoria.Abreviatura;
                    detalle.GrupoFamiliar = item.CantidadPersonasCCD == 0 ? 1 : item.CantidadPersonasCCD;
                    detalle.Unidad = item.Unidad.Abreviatura;
                    detalle.Tipo = "Soldados";
                    listado.Add(detalle);
                }
                basica = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial == false && x.Categoria.Escalafon.Civil == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto < uat.CanastaBasicax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto < uat.CanastaBasicax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto < uat.CanastaBasicax3 && x.CantidadPersonasCCD == 3) || (x.Bruto < uat.CanastaBasicax4 && x.CantidadPersonasCCD == 4) || (x.Bruto < uat.CanastaBasicax5 && x.CantidadPersonasCCD > 4))).OrderBy(x => x.Categoria.CodigoCGE);
                foreach (var item in basica)
                {
                    var detalle = new MateoTraeDatosPobrezaTokenListaPersonalDTO();
                    detalle.Apellido = item.Persona.Apellido;
                    detalle.Nombres = item.Persona.Nombres;
                    detalle.Bruto = item.Bruto;
                    detalle.Grado = item.Categoria.Abreviatura;
                    detalle.GrupoFamiliar = item.CantidadPersonasCCD == 0 ? 1 : item.CantidadPersonasCCD;
                    detalle.Unidad = item.Unidad.Abreviatura;
                    detalle.Tipo = "Civiles";
                    listado.Add(detalle);
                }
                basica = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial == false && x.Categoria.Clero == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto < uat.CanastaBasicax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto < uat.CanastaBasicax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto < uat.CanastaBasicax3 && x.CantidadPersonasCCD == 3) || (x.Bruto < uat.CanastaBasicax4 && x.CantidadPersonasCCD == 4) || (x.Bruto < uat.CanastaBasicax5 && x.CantidadPersonasCCD > 4))).OrderBy(x => x.Categoria.CodigoCGE);
                foreach (var item in basica)
                {
                    var detalle = new MateoTraeDatosPobrezaTokenListaPersonalDTO();
                    detalle.Apellido = item.Persona.Apellido;
                    detalle.Nombres = item.Persona.Nombres;
                    detalle.Bruto = item.Bruto;
                    detalle.Grado = item.Categoria.Abreviatura;
                    detalle.GrupoFamiliar = item.CantidadPersonasCCD == 0 ? 1 : item.CantidadPersonasCCD;
                    detalle.Unidad = item.Unidad.Abreviatura;
                    detalle.Tipo = "Clero";
                    listado.Add(detalle);
                }
            }
            if (uat.Tipo == 2)
            {
                var alimentaria = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial == false && x.Categoria.Oficial == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto < uat.CanastaAlimentariax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto < uat.CanastaAlimentariax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto < uat.CanastaAlimentariax3 && x.CantidadPersonasCCD == 3) || (x.Bruto < uat.CanastaAlimentariax4 && x.CantidadPersonasCCD == 4) || (x.Bruto < uat.CanastaAlimentariax5 && x.CantidadPersonasCCD > 4))).OrderBy(x => x.Categoria.CodigoCGE);
                foreach (var item in alimentaria)
                {
                    var detalle = new MateoTraeDatosPobrezaTokenListaPersonalDTO();
                    detalle.Apellido = item.Persona.Apellido;
                    detalle.Nombres = item.Persona.Nombres;
                    detalle.Bruto = item.Bruto;
                    detalle.Grado = item.Categoria.Abreviatura;
                    detalle.Unidad = item.Unidad.Abreviatura;
                    detalle.GrupoFamiliar = item.CantidadPersonasCCD == 0 ? 1 : item.CantidadPersonasCCD;
                    detalle.Tipo = "Oficiales";
                    listado.Add(detalle);
                }
                alimentaria = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial == false && x.Categoria.Suboficial == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto < uat.CanastaAlimentariax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto < uat.CanastaAlimentariax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto < uat.CanastaAlimentariax3 && x.CantidadPersonasCCD == 3) || (x.Bruto < uat.CanastaAlimentariax4 && x.CantidadPersonasCCD == 4) || (x.Bruto < uat.CanastaAlimentariax5 && x.CantidadPersonasCCD > 4))).OrderBy(x => x.Categoria.CodigoCGE);
                foreach (var item in alimentaria)
                {
                    var detalle = new MateoTraeDatosPobrezaTokenListaPersonalDTO();
                    detalle.Apellido = item.Persona.Apellido;
                    detalle.Nombres = item.Persona.Nombres;
                    detalle.Bruto = item.Bruto;
                    detalle.Grado = item.Categoria.Abreviatura;
                    detalle.Unidad = item.Unidad.Abreviatura;
                    detalle.GrupoFamiliar = item.CantidadPersonasCCD == 0 ? 1 : item.CantidadPersonasCCD;
                    detalle.Tipo = "Subficiales";
                    listado.Add(detalle);
                }
                alimentaria = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial == false && x.Categoria.Soldado == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto < uat.CanastaAlimentariax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto < uat.CanastaAlimentariax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto < uat.CanastaAlimentariax3 && x.CantidadPersonasCCD == 3) || (x.Bruto < uat.CanastaAlimentariax4 && x.CantidadPersonasCCD == 4) || (x.Bruto < uat.CanastaAlimentariax5 && x.CantidadPersonasCCD > 4))).OrderBy(x => x.Categoria.CodigoCGE);
                foreach (var item in alimentaria)
                {
                    var detalle = new MateoTraeDatosPobrezaTokenListaPersonalDTO();
                    detalle.Apellido = item.Persona.Apellido;
                    detalle.Nombres = item.Persona.Nombres;
                    detalle.Bruto = item.Bruto;
                    detalle.Grado = item.Categoria.Abreviatura;
                    detalle.GrupoFamiliar = item.CantidadPersonasCCD == 0 ? 1 : item.CantidadPersonasCCD;
                    detalle.Unidad = item.Unidad.Abreviatura;
                    detalle.Tipo = "Soldados";
                    listado.Add(detalle);
                }
                alimentaria = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial == false && x.Categoria.Escalafon.Civil == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto < uat.CanastaAlimentariax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto < uat.CanastaAlimentariax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto < uat.CanastaAlimentariax3 && x.CantidadPersonasCCD == 3) || (x.Bruto < uat.CanastaAlimentariax4 && x.CantidadPersonasCCD == 4) || (x.Bruto < uat.CanastaAlimentariax5 && x.CantidadPersonasCCD > 4))).OrderBy(x => x.Categoria.CodigoCGE);
                foreach (var item in alimentaria)
                {
                    var detalle = new MateoTraeDatosPobrezaTokenListaPersonalDTO();
                    detalle.Apellido = item.Persona.Apellido;
                    detalle.Nombres = item.Persona.Nombres;
                    detalle.Bruto = item.Bruto;
                    detalle.Grado = item.Categoria.Abreviatura;
                    detalle.Unidad = item.Unidad.Abreviatura;
                    detalle.GrupoFamiliar = item.CantidadPersonasCCD == 0 ? 1 : item.CantidadPersonasCCD;
                    detalle.Tipo = "Civiles";
                    listado.Add(detalle);
                }
                alimentaria = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Persona.SituacionEspecial == false && x.Categoria.Clero == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && ((x.Bruto < uat.CanastaAlimentariax1 && x.CantidadPersonasCCD <= 1) || (x.Bruto < uat.CanastaAlimentariax1 * 2 && x.CantidadPersonasCCD == 2) || (x.Bruto < uat.CanastaAlimentariax3 && x.CantidadPersonasCCD == 3) || (x.Bruto < uat.CanastaAlimentariax4 && x.CantidadPersonasCCD == 4) || (x.Bruto < uat.CanastaAlimentariax5 && x.CantidadPersonasCCD > 4))).OrderBy(x => x.Categoria.CodigoCGE);
                foreach (var item in alimentaria)
                {
                    var detalle = new MateoTraeDatosPobrezaTokenListaPersonalDTO();
                    detalle.Apellido = item.Persona.Apellido;
                    detalle.Nombres = item.Persona.Nombres;
                    detalle.Bruto = item.Bruto;
                    detalle.Grado = item.Categoria.Abreviatura;
                    detalle.Unidad = item.Unidad.Abreviatura;
                    detalle.GrupoFamiliar = item.CantidadPersonasCCD == 0 ? 1 : item.CantidadPersonasCCD;
                    detalle.Tipo = "Clero";
                    listado.Add(detalle);
                }
            }
            uat.ListaPersonal=listado;
            uat.Status = 200;
            return uat;
        }


        [HttpPost]
        [Route("MateoTraeDatosQuiebrasDetalleToken")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoTraeDatosQuiebrasTokenDTO MateoTraeDatosQuiebrasDetalleToken([FromBody] MateoTraeDatosQuiebrasTokenDTO uat)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT).Persona;
            if (persona == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona No Encontrada o Clave Erronea!!!";
                return uat;
            }
            List<MateoTraeDatosQuiebrasTokenListaDTO> lista = new List<MateoTraeDatosQuiebrasTokenListaDTO>();
            var listadetalle = new MateoTraeDatosQuiebrasTokenListaDTO();
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && x.FechaEmisionRecibo != null);
            List<MateoTraeDatosQuiebrasTokenListaPersonalDTO> listado = new List<MateoTraeDatosQuiebrasTokenListaPersonalDTO>();
            var basica = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Categoria.Oficial == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && (x.Persona.QuiebraDesde != null && x.Persona.QuiebraDesde <= x.Liquidacion.FechaPeriodoInicio && x.Persona.QuiebraHasta >= x.Liquidacion.FechaPeriodoFinal)).OrderBy(x => x.Categoria.CodigoCGE);
            foreach (var item in basica)
            {
                var detalle = new MateoTraeDatosQuiebrasTokenListaPersonalDTO();
                detalle.Apellido = item.Persona.Apellido;
                detalle.Nombres = item.Persona.Nombres;
                detalle.Grado = item.Categoria.Abreviatura;
                detalle.Unidad = item.Unidad.Abreviatura;
                detalle.Tipo = "Oficiales";
                listado.Add(detalle);
            }
            basica = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Categoria.Suboficial == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && (x.Persona.QuiebraDesde != null && x.Persona.QuiebraDesde <= x.Liquidacion.FechaPeriodoInicio && x.Persona.QuiebraHasta >= x.Liquidacion.FechaPeriodoFinal)).OrderBy(x => x.Categoria.CodigoCGE);
            foreach (var item in basica)
            {
                var detalle = new MateoTraeDatosQuiebrasTokenListaPersonalDTO();
                detalle.Apellido = item.Persona.Apellido;
                detalle.Nombres = item.Persona.Nombres;
                detalle.Grado = item.Categoria.Abreviatura;
                detalle.Unidad = item.Unidad.Abreviatura;
                detalle.Tipo = "Subficiales";
                listado.Add(detalle);
            }
            basica = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Categoria.Soldado == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && (x.Persona.QuiebraDesde != null && x.Persona.QuiebraDesde <= x.Liquidacion.FechaPeriodoInicio && x.Persona.QuiebraHasta >= x.Liquidacion.FechaPeriodoFinal)).OrderBy(x => x.Categoria.CodigoCGE);
            foreach (var item in basica)
            {
                var detalle = new MateoTraeDatosQuiebrasTokenListaPersonalDTO();
                detalle.Apellido = item.Persona.Apellido;
                detalle.Nombres = item.Persona.Nombres;
                detalle.Grado = item.Categoria.Abreviatura;
                detalle.Unidad = item.Unidad.Abreviatura;
                detalle.Tipo = "Soldados";
                listado.Add(detalle);
            }
            basica = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Categoria.Escalafon.Civil == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && (x.Persona.QuiebraDesde != null && x.Persona.QuiebraDesde <= x.Liquidacion.FechaPeriodoInicio && x.Persona.QuiebraHasta >= x.Liquidacion.FechaPeriodoFinal)).OrderBy(x => x.Categoria.CodigoCGE);
            foreach (var item in basica)
            {
                var detalle = new MateoTraeDatosQuiebrasTokenListaPersonalDTO();
                detalle.Apellido = item.Persona.Apellido;
                detalle.Nombres = item.Persona.Nombres;
                detalle.Grado = item.Categoria.Abreviatura;
                detalle.Unidad = item.Unidad.Abreviatura;
                detalle.Tipo = "Civiles";
                listado.Add(detalle);
            }
            basica = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Categoria.Escalafon.Docente == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && (x.Persona.QuiebraDesde != null && x.Persona.QuiebraDesde <= x.Liquidacion.FechaPeriodoInicio && x.Persona.QuiebraHasta >= x.Liquidacion.FechaPeriodoFinal)).OrderBy(x => x.Categoria.CodigoCGE);
            foreach (var item in basica)
            {
                var detalle = new MateoTraeDatosQuiebrasTokenListaPersonalDTO();
                detalle.Apellido = item.Persona.Apellido;
                detalle.Nombres = item.Persona.Nombres;
                detalle.Grado = item.Categoria.Abreviatura;
                detalle.Unidad = item.Unidad.Abreviatura;
                detalle.Tipo = "Docentes";
                listado.Add(detalle);
            }
            basica = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Baja == null && x.Categoria.Clero == true && (uat.NivelEjercito == true || x.Unidad.SAF.Codigo == uat.SAF.ToString()) && (x.Persona.QuiebraDesde != null && x.Persona.QuiebraDesde <= x.Liquidacion.FechaPeriodoInicio && x.Persona.QuiebraHasta >= x.Liquidacion.FechaPeriodoFinal)).OrderBy(x => x.Categoria.CodigoCGE);
            foreach (var item in basica)
            {
                var detalle = new MateoTraeDatosQuiebrasTokenListaPersonalDTO();
                detalle.Apellido = item.Persona.Apellido;
                detalle.Nombres = item.Persona.Nombres;
                detalle.Grado = item.Categoria.Abreviatura;
                detalle.Unidad = item.Unidad.Abreviatura;
                detalle.Tipo = "Clero";
                listado.Add(detalle);
            }
            uat.ListaPersonal = listado;
            uat.Status = 200;
            return uat;
        }


        [HttpPost]
        [Route("MateoTraeUltimoReciboToken")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoTraeUltimoReciboTokenDTO MateoTraeUltimoReciboToken([FromBody] MateoTraeUltimoReciboTokenDTO uat)
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == uat.DNI && x.Password == uat.Password);
            if (persona == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona No Encontrada o Clave Erronea!!!";
                return uat;
            }
            var ultimaliquidacion = Context.LiquidacionesPersonas.OrderByDescending(x => x.Liquidacion.Periodo).ThenByDescending(x=>x.Liquidacion.FechaEmisionRecibo).FirstOrDefault(x => x.Persona.DNI == uat.DNIPersona && (x.Liquidacion.Tipo.Principal == true || x.Liquidacion.Tipo.SAC==true || x.Liquidacion.Tipo.Id==2) && x.Liquidacion.FechaEmisionRecibo != null);
            if (ultimaliquidacion == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona Sin Recibos!!!";
                return uat;
            }
            string parametros = "";
            parametros = "&personaid=" + ultimaliquidacion.Persona.Id.ToString();
            parametros += "&id=" + ultimaliquidacion.Id.ToString();
            parametros += "&periodoinicial=" + ultimaliquidacion.Liquidacion.Periodo.ToString();
            parametros += "&periodofinal=" + ultimaliquidacion.Liquidacion.Periodo.ToString();
            parametros += "&completo=1";
            parametros += "&SoloMensual=1";
            parametros += "&Provisorio=0";
            uat.UltimoRecibo=common.Reporting("RecibosHaberesPersonaULh", parametros, "PDF", Context);
            uat.Status = 200;
            return uat;
        }
        [Route("MateoTraeUltimoRecibo")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public IActionResult MateoTraeUltimoRecibo([FromQuery(Name = "Whatsapp")] string Whatsapp, [FromQuery(Name = "CantidadRecibos")] int CantidadRecibos, [FromQuery(Name = "TipoRecibo")] int TipoRecibo, [FromQuery(Name = "Token")] string Token)
        {
            string parametros = "";
            Whatsapp = common.Right(common.sin_simbolos(Whatsapp), 8);
            switch (TipoRecibo)
            {
                case 1:
                    var persona = Context.Personas.FirstOrDefault(x => x.Whatsapp == Whatsapp && x.Baja == null && x.NOU > 0);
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
                        return File(stream, "image/jpeg", "SinReciboDisponible.jpg");
                    }

                    parametros = "&personaid=" + persona.Id.ToString();
                    parametros += "&id=" + ultimaliquidacion.Id.ToString();
                    parametros += "&periodoinicial=" + common.SumaRestaPeriodos(ultimaliquidacion.Liquidacion.Periodo, (CantidadRecibos - 1) * -1).ToString();
                    parametros += "&periodofinal=" + ultimaliquidacion.Liquidacion.Periodo.ToString();
                    parametros += "&completo=1";
                    parametros += "&SoloMensual=1";
                    parametros += "&Provisorio=0";

                    String texto = ultimaliquidacion.Liquidacion.Nombre;
                    if (CantidadRecibos > 1)
                    {
                        texto = "Liquidaciones del " + common.SumaRestaPeriodos(ultimaliquidacion.Liquidacion.Periodo, (CantidadRecibos - 1) * -1).ToString() + "al " + ultimaliquidacion.Liquidacion.Periodo.ToString();
                    }
                    return File(common.Reporting("RecibosHaberesPersonaMateo", parametros, "PDF", Context), "application/pdf", "UltimoRecibo.pdf");
                case 2:
                    var persona2 = Context.Personas.FirstOrDefault(x => x.Whatsapp == Whatsapp && x.Baja == null && x.NOU > 0);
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
                    parametros += "&periodoinicial=0";
                    parametros += "&periodofinal=0";
                    parametros += "&completo=1";
                    parametros += "&Provisorio=0";
                    return File(common.Reporting("RecibosHaberesPersonaMateo", parametros, "PDF", Context), "application/pdf", "UltimosTresRecibos.pdf");
                case 3:
                    var persona3 = Context.Personas.FirstOrDefault(x => x.Whatsapp == Whatsapp && x.Baja == null && x.NOU > 0);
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
                    if (liquidacion.Count() == 0)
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
                    return File(stream4, "image/jpeg", "SinReciboDisponible.jpgf");
                case 5:
                    var stream5 = System.IO.File.OpenRead("c:/inetpub/wwwroot/images/sinrecibo.jpeg");
                    return File(stream5, "image/jpeg", "SinReciboDisponible.jpg");
            }
            return null;
        }
        [HttpPost]
        [Route("MateoTraeUltimoReciboDevice")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoReciboDTO MateoTraeUltimoReciboDevice([FromBody] MateoReciboDTO recibo)
        {
            int TipoRecibo = recibo.TipoRecibo;
            int CantidadRecibos = recibo.CantidadRecibos;
            string parametros = "";
            var persona = Context.UAT.FirstOrDefault(x => x.Token == recibo.Token && x.FechaHora>DateTime.Now.AddMinutes(-20)).Persona;
            if (persona == null)
            {
                recibo.Status = 500;
                recibo.Mensaje = "Sin Recibo Disponible";
                return recibo;
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            switch (TipoRecibo)
            {
                case 1:
                    if (persona.InicioMateo == null)
                    {
                        persona.InicioMateo = DateTime.Now;
                        Context.Personas.Update(persona);
                        Context.SaveChanges();
                    }
                    var ultimaliquidacion = Context.LiquidacionesPersonas.OrderByDescending(x => x.Liquidacion.Periodo).ThenByDescending(x => x.Liquidacion.FechaEmisionRecibo).FirstOrDefault(x => x.Persona.DNI == persona.DNI && (x.Liquidacion.Tipo.Principal == true || x.Liquidacion.Tipo.SAC == true || x.Liquidacion.Tipo.Id == 2) && (x.Liquidacion.FechaEmisionRecibo != null));
                    if (ultimaliquidacion == null)
                    {
                        recibo.Status = 500;
                        recibo.Mensaje = "Sin Recibo Disponible";
                        return recibo;
                    }
                    if (ultimaliquidacion.Certificado==null)
                    {
                        ultimaliquidacion.Certificado = DateTime.Now;
                        Context.LiquidacionesPersonas.Update(ultimaliquidacion);
                        Context.SaveChanges();
                    }
                    parametros = "&personaid=" + persona.Id.ToString();
                    parametros += "&id=" + ultimaliquidacion.Id.ToString();
                    parametros += "&periodoinicial=" + common.SumaRestaPeriodos(ultimaliquidacion.Liquidacion.Periodo, (CantidadRecibos - 1) * -1).ToString();
                    parametros += "&periodofinal=" + ultimaliquidacion.Liquidacion.Periodo.ToString();
                    parametros += "&completo=1";
                    parametros += "&SoloMensual=1";
                    parametros += "&Provisorio=0";
                    String texto = ultimaliquidacion.Liquidacion.Nombre;
                    if (CantidadRecibos > 1)
                    {
                        texto = "Liquidaciones del " + common.SumaRestaPeriodos(ultimaliquidacion.Liquidacion.Periodo, (CantidadRecibos - 1) * -1).ToString() + "al " + ultimaliquidacion.Liquidacion.Periodo.ToString();
                    }
                    recibo.Recibo=common.Reporting("RecibosHaberesPersonaMateo", parametros, "PDF", Context);
                    recibo.Status = 200;
                    recibo.Mensaje = "Ok";
                    if (CantidadRecibos==1)
                    {
                        recibo.NombreArchivo = "Ultimo_Recibo_" + persona.Apellido + "_" + persona.Nombres + ".pdf";
                    }
                    else
                    {
                        recibo.NombreArchivo = "Ultimos_3_Recibos_" + persona.Apellido + "_" + persona.Nombres + ".pdf";
                    }
                    return recibo;
                case 2:
                    var ultimaliquidacionccd = Context.LiquidacionesPersonas.OrderByDescending(x => x.Liquidacion.Periodo).FirstOrDefault(x => x.Persona.DNI == persona.DNI && x.Liquidacion.Tipo.GestionCCD == true && x.Liquidacion.FechaEmisionRecibo != null);
                    if (ultimaliquidacionccd == null)
                    {
                        recibo.Status = 500;
                        recibo.Mensaje = "Sin Recibo Disponible";
                        return recibo;
                    }
                    parametros = "&personaid=" + persona.Id.ToString();
                    parametros += "&id=" + ultimaliquidacionccd.Id.ToString();
                    parametros += "&periodoinicial=0";
                    parametros += "&periodofinal=0";
                    parametros += "&completo=1";
                    parametros += "&Provisorio=0";
                    recibo.Recibo = common.Reporting("RecibosHaberesPersonaMateo", parametros, "PDF", Context);
                    recibo.Status = 200;
                    recibo.Mensaje = "Ok";
                    recibo.NombreArchivo = "Ultimo_Recibo CCD_" + persona.Apellido + "_" + persona.Nombres + ".pdf";
                    return recibo;
                case 3:
                    LiquidacionesService servicio = new LiquidacionesService();
                    var liquidacion = servicio.TraeLiquidacionesViaticos(persona.DNI.ToString(), false).OrderByDescending(x => x.Fecha).AsQueryable();
                    if (liquidacion.Count() == 0)
                    {
                        recibo.Status = 500;
                        recibo.Mensaje = "Sin Recibo Disponible";
                        return recibo;
                    }
                    parametros = "&leg_id=" + liquidacion.FirstOrDefault().PersonaId.ToString();
                    parametros += "&liq_id=" + liquidacion.FirstOrDefault().Id.ToString();
                    parametros += "&tipo=2";
                    recibo.Recibo = common.Reporting("shw_comprobante_liquidacion", parametros, "PDF", Context);
                    recibo.Status = 200;
                    recibo.Mensaje = "Ok";
                    recibo.NombreArchivo = "Ultimo_Recibo_Viaticos_" + persona.Apellido + "_" + persona.Nombres + ".pdf";
                    return recibo;
                case 4:
                    var ultimo572 = Context.PresentacionesGanancias.OrderByDescending(x => x.FechaPresentacion).FirstOrDefault(x => x.Persona.DNI == persona.DNI && x.PDF != null);
                    if (ultimo572 == null)
                    {
                        recibo.Status = 500;
                        recibo.Mensaje = "Sin 572 Disponible";
                        return recibo;
                    }
                    recibo.Status = 200;
                    recibo.Mensaje = "Ok";
                    recibo.Recibo = ultimo572.PDF;
                    recibo.NombreArchivo= "Ultimo_Formulario_572_" + persona.Apellido + "_" + persona.Nombres + ".pdf";
                    return recibo;
                case 5:
                    parametros = "&id=" + persona.Id;
                    recibo.Recibo = common.Reporting("DatosFamiliaDDJJ", parametros, "PDF", Context);
                    recibo.Status = 200;
                    recibo.Mensaje = "Ok";
                    recibo.NombreArchivo = "Ultima_DDJJ_" + persona.Apellido + "_" + persona.Nombres + ".pdf";
                    return recibo;
                case 6:
                    var persona2 = Context.CertificacionesGanancias.OrderByDescending(x => x.LiquidacionMensual.Periodo).FirstOrDefault(x => x.Persona.DNI == persona.DNI && x.LiquidacionMensual.FechaEmisionRecibo != null);
                    if (persona2 == null)
                    {
                        recibo.Status = 500;
                        recibo.Mensaje = "Sin F1359 Mensual Disponible";
                        return recibo;
                    }
                    parametros = "&id=" + persona2.Id;
                    recibo.Recibo = common.Reporting("DetalleExplicativoGanancias", parametros, "PDF", Context);
                    recibo.Status = 200;
                    recibo.Mensaje = "Ok";
                    recibo.NombreArchivo = "Ingresos_Deducciones_e_Impuesto_a_las_Ganancias_" + persona.Apellido + "_" + persona.Nombres + ".pdf";
                    return recibo;
                case 7:
                   var persona3 = Context.CertificacionesGanancias.OrderByDescending(x => x.Ejercicio).FirstOrDefault(x => x.Persona.DNI == persona.DNI && x.Ejercicio > 0 && x.Fechabaja == null);
                   if (persona3 == null)
                    {
                        recibo.Status = 500;
                        recibo.Mensaje = "Sin F1359 Anual Disponible";
                        return recibo;
                    }
                    if (persona3.Binario != null)
                    {
                        recibo.Recibo = persona3.Binario;
                    }
                    else
                    {
                        parametros = "&id=" + persona3.Id;
                        recibo.Recibo = common.Reporting("formulario13592024", parametros, "PDF", Context);
                    }
                    recibo.Status = 200;
                    recibo.Mensaje = "Ok";
                    recibo.NombreArchivo = "Ultimo_F1359_Anual_" + persona.Apellido + "_" + persona.Nombres + ".pdf";
                    return recibo;
                case 8:
                    var persona4 = Context.PersonasEmbargos.FirstOrDefault(x => x.Persona.DNI == persona.DNI && x.FechaBaja==null && x.Hasta>DateTime.Today);
                    if (persona4 == null)
                    {
                        recibo.Status = 500;
                        recibo.Mensaje = "Sin Embargos Activos";
                        return recibo;
                    }
                    parametros = "&id=" + persona4.Persona.Id;
                    recibo.Recibo = common.Reporting("EmbargosVigentes", parametros, "PDF", Context);
                    recibo.Status = 200;
                    recibo.Mensaje = "Ok";
                    recibo.NombreArchivo = "Embargos_" + persona.Apellido + "_" + persona.Nombres + ".pdf";
                    return recibo;
                case 9:
                    parametros = "&dni=" + persona.DNI.ToString();
                    recibo.Recibo = common.Reporting("UltimasOtrasLiquidaciones", parametros, "PDF", Context);
                    recibo.Status = 200;
                    recibo.Mensaje = "Ok";
                    recibo.NombreArchivo = "Ultimas_Otras_Liquidaciones_" + persona.Apellido + "_" + persona.Nombres + ".pdf";
                    return recibo;
            }
            recibo.Status = 500;
            recibo.Mensaje = "Error de Parametro";
            return recibo;
        }

        [Route("MateoTraeUltimo572")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public IActionResult MateoTraeUltimo572(string Whatsapp, [FromQuery(Name = "Token")] string Token)
        {
            Whatsapp = common.Right(common.sin_simbolos(Whatsapp), 8);
            var persona = Context.Personas.FirstOrDefault(x => x.Whatsapp == Whatsapp && x.Baja == null && x.NOU > 0);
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
            var ultimo572 = Context.PresentacionesGanancias.OrderByDescending(x => x.FechaPresentacion).FirstOrDefault(x => x.Persona.DNI == persona.DNI && x.PDF != null);
            if (ultimo572 == null)
            {
                var stream = System.IO.File.OpenRead("c:/inetpub/wwwroot/images/sin572.jpeg");
                return File(stream, "image/jpeg");
            }
            return File(ultimo572.PDF, "application/pdf", "formulario572ARCA.pdf");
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
        [Route("CargaQR")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MLiquidaHaberes CargaQR([FromBody] MLiquidaHaberes uat)
        {
            LiquidaHaberesService liquida = new LiquidaHaberesService(Context);
            liquida.CargaQR(uat.LiquidacionId, uat.Desde, uat.Hasta, 0);
            uat.Status = 200;
            uat.Mensaje = "Ok";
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
            try
            {
                haberes.LiquidaHaberes(uat.LiquidacionId, 0, uat.Desde, uat.Hasta);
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
        [Route("LiquidaGanancias")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MLiquidaGanancias LiquidaGanancias([FromBody] MLiquidaGanancias uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            LiquidaHaberesService haberes = new LiquidaHaberesService(Context);
            List<string> cuil = uat.Cuil;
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

        [Route("MateoTraeUltimaDDJJ")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public IActionResult MateoTraeUltimaDDJJ(string Whatsapp, [FromQuery(Name = "Token")] string Token)
        {
            Whatsapp = common.Right(common.sin_simbolos(Whatsapp), 8);
            var persona = Context.Personas.FirstOrDefault(x => x.Whatsapp == Whatsapp && x.Baja == null && x.NOU > 0);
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
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            servicio.ActualizaFamiliares(persona);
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
            var persona = Context.CertificacionesGanancias.OrderByDescending(x => x.LiquidacionMensual.Periodo).FirstOrDefault(x => x.Persona.Whatsapp == Whatsapp && x.LiquidacionMensual.FechaEmisionRecibo != null);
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
        [Route("MateoTrae1359")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public IActionResult MateoTrae1359(string Whatsapp, [FromQuery(Name = "Token")] string Token)
        {
            Whatsapp = common.Right(common.sin_simbolos(Whatsapp), 8);
            var persona = Context.CertificacionesGanancias.OrderByDescending(x => x.Ejercicio).FirstOrDefault(x => x.Persona.Whatsapp == Whatsapp && x.Ejercicio>0 && x.Fechabaja==null);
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
            if (persona.Binario!=null)
            {
                return File(persona.Binario, "application/pdf", "Formulario F1359 ARCA.pdf");
            }
            else
            {
                string parametros = "";
                parametros = "&id=" + persona.Id.ToString();
                return File(common.Reporting("DetalleExplicativoGanancias", parametros, "PDF", Context), "application/pdf", "Formlario F1359 ARCA.pdf");
            }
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
                texto += renglon.ToString() + ". " + entidad.Nombre + "\n";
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
            var persona = Context.Personas.FirstOrDefault(x => x.Whatsapp == Whatsapp && x.Baja == null && x.NOU > 0);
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
            Prestamos prestamo = Context.Prestamos.FirstOrDefault(x => x.EstadoActual.Id == 1 && x.Persona.Id == persona.Id);
            bool nuevo = false;
            if (prestamo == null)
            {
                prestamo = new Prestamos();
                prestamo.Persona = persona;
                prestamo.FechaHora = DateTime.Now;
                prestamo.EstadoActual = Context.EstadosPrestamos.Find(1);
                nuevo = true;
            }
            prestamo.Entidad = Entidades[Entidad - 1];
            if (nuevo == true)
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
            var persona = Context.Personas.FirstOrDefault(x => x.Whatsapp == Whatsapp && x.Baja == null && x.NOU > 0);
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
        public int MateoGrabaDNIAnverso(string Whatsapp, [FromQuery(Name = "Token")] string Token, [FromQuery(Name = "DNIAnverso")] byte[] DNIAnverso)
        {
            Whatsapp = common.Right(common.sin_simbolos(Whatsapp), 8);
            var persona = Context.Personas.FirstOrDefault(x => x.Whatsapp == Whatsapp && x.Baja == null && x.NOU > 0);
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
            prestamo.DNIFrente = DNIAnverso;
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            return prestamo.Id;
        }
        [Route("MateoIniciaFichaSeguro")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public IniciaFichaSeguroDTO MateoIniciaFichaSeguro([FromBody] IniciaFichaSeguroDTO recibo)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == recibo.Token && x.FechaHora > DateTime.Now.AddMinutes(-20)).Persona;
            if (persona == null)
            {
                recibo.Status = 500;
                recibo.Mensaje = "UAT Incorrecta";
                return recibo;
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            FichasSeguros ficha=new FichasSeguros();
            ficha.Persona = persona;
            ficha.Token = common.GenerarToken(10);
            Context.FichasSeguros.Add(ficha);
            Context.SaveChanges();
            recibo.Status = 200;
            recibo.Mensaje = "ok";
            recibo.TokenFicha = ficha.Token;
            return recibo;
        }
        [HttpPost]
        [Route("GrabaFichaSeguro")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public FichasSegurosDTO GrabaFichaSeguro( [FromBody] FichasSegurosDTO Ficha)
        {
            var ficha = Context.FichasSeguros.FirstOrDefault(x=>x.Token==Ficha.Token);
            if (ficha == null)
            {
                Ficha.Status = 500;
                Ficha.Mensaje = "Ficha de Seguro No Encontrada";
                return Ficha;
            }
            ficha.FirmaOlografica = Ficha.FirmaOlografica;
            ficha.Provincia=Ficha.Provincia;
            ficha.Localidad = Ficha.Localidad;
            ficha.CodigoPostal=Ficha.CodigoPostal;
            ficha.Calle = Ficha.Calle;
            ficha.Piso = Ficha.Piso;
            ficha.Departamento = ficha.Departamento;
            ficha.PDF = Ficha.PDF;
            ficha.EsZurdo = Ficha.EsZurdo;
            ficha.FechaHora = DateTime.Now;
            ficha.CapitalAsegurado= Context.ConceptosHaberes.FirstOrDefault(x => x.Codigo == 85 && x.SubCodigo == "").SumaFija * 1000;
            Context.FichasSeguros.Update(ficha);
            Context.FichaBeneficiarios.RemoveRange(Context.FichaBeneficiarios.Where(x => x.Cabecera.Id == ficha.Id));
            foreach (var renglon in Ficha.Beneficiarios)
            {
                var beneficiario = new FichaBeneficiarios();
                beneficiario.Parentesco = renglon.Parentesco;
                beneficiario.TipoyNumeroDocumento = renglon.TipoyNumeroDocumento;
                beneficiario.ApellidoyNombres = renglon.ApellidoyNombres;
                beneficiario.Cabecera = ficha;
                beneficiario.Domicilio=renglon.Domicilio;
                beneficiario.Porcentaje=renglon.Porcentaje;
                Context.FichaBeneficiarios.Add(beneficiario);
            }    
            Ficha.Status = 200;
            Ficha.Mensaje = "Ficha de Seguro Actualizada Correctamente";
            Context.SaveChanges();
            return Ficha;
        }
        [HttpPost]
        [Route("GrabaFichaSeguroS1")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public FichasSegurosDTO GrabaFichaSeguroS1([FromBody] FichasSegurosDTO Ficha)
        {
            var ficha = Context.FichasSeguros.FirstOrDefault(x => x.Token == Ficha.Token);
            if (ficha == null)
            {
                Ficha.Status = 500;
                Ficha.Mensaje = "Ficha de Seguro No Encontrada";
                return Ficha;
            }
            ficha.FirmaOlograficaS1 = Ficha.FirmaOlograficaS1;
            ficha.FechaHoraFirmaS1 = DateTime.Now;
            ficha.PDF = Ficha.PDF;
            Context.FichasSeguros.Update(ficha);
            Ficha.Status = 200;
            Ficha.Mensaje = "Ficha de Seguro Actualizada Correctamente";
            var persona = ficha.Persona;
            persona.NumeroFichaSeguro =Convert.ToInt32(persona.DNI);
            persona.NumerosFichaSeguros = "FD - " + persona.DNI.ToString().Trim();
            Context.SaveChanges();
            return Ficha;
        }
        [HttpPost]
        [Route("TraeDatosFicha")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public TraeDatosFichaDTO TraeDatosFicha([FromBody] TraeDatosFichaDTO Ficha)
        {
            var ficha = Context.FichasSeguros.FirstOrDefault(x => x.Token == Ficha.Token);
            if (ficha == null)
            {
                Ficha.Status = 500;
                Ficha.Mensaje = "Ficha de Seguro No Encontrada" ;
                return Ficha;
            }
            Ficha.AnoNacimiento = ficha.Persona.FechaNacimiento.Year;
            Ficha.AnoIngreso=ficha.Persona.FechaIngreso.Year;
            Ficha.ApellidoYNombres = ficha.Persona.Apellido + ", " + ficha.Persona.Nombres;
            if (ficha.FirmanteS1!=null)
            {
                Ficha.NombreFirmante = ficha.FirmanteS1.Categoria.Abreviatura.Trim()+" "+ ficha.FirmanteS1.Nombres.Trim() + " " + ficha.FirmanteS1.Apellido.Trim();
                var firmantefrecuente = Context.FirmantesFrecuentes.FirstOrDefault(x => x.Firmante.Id == ficha.FirmanteS1.Id && x.FirmaPropia==true);
                if (firmantefrecuente != null)
                {
                    Ficha.CargoFirmante = firmantefrecuente.Cargo;
                }
                else
                {
                    Ficha.CargoFirmante = "S1";
                }
            }
            if (ficha.Persona.Cuil==null)
            {
                Ficha.Status = 500;
                Ficha.Mensaje = "Persona Sin CUIL Informado!!!";
                return Ficha;
            }
            Ficha.CUIL=ficha.Persona.Cuil.ToString();
            Ficha.DiaIngreso= ficha.Persona.FechaIngreso.Day;
            Ficha.DiaNacimiento= ficha.Persona.FechaNacimiento.Day;
            Ficha.MesIngreso = ficha.Persona.FechaIngreso.Month;
            Ficha.MesNacimiento= ficha.Persona.FechaNacimiento.Month;
            Ficha.CapitalAsegurado = Context.ConceptosHaberes.FirstOrDefault(x=>x.Codigo==85 && x.SubCodigo=="").SumaFija*1000;
            if (ficha.PDF!=null)
            {
                Ficha.PDF = "data:application/pdf;base64," + Convert.ToBase64String(ficha.PDF);
            }
            Ficha.Status = 200;
            Ficha.Mensaje = "Datos Ok" ;
            if(ficha.FechaHora!=null)
            {
                Ficha.SoloFirmaS1 = true;
            }
            else
            {
                Ficha.SoloFirmaS1 = false;
            }
            Context.SaveChanges();
            return Ficha;
        }
        [HttpPost]
        [Route("TraeDatosSocio")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public TraeDatosSocioDTO TraeDatosSocio([FromBody] TraeDatosSocioDTO Socio)
        {
            var ficha = Context.UAT.FirstOrDefault(x => x.Token == Socio.Token);
            if (ficha == null)
            {
                Socio.Status = 500;
                Socio.Mensaje = "UAT No Encontrada";
                return Socio;
            }
            var persona=Context.Personas.FirstOrDefault(x => x.DNI == Socio.DNI && x.Baja==null && x.NOU!=0);
            Socio.Apellido=persona.Apellido;
            Socio.Nombres = persona.Nombres;
            Socio.eMail = persona.Email;    
            Socio.Unidad= persona.Unidad.Codigo.ToString()+" - "+ persona.Unidad.Nombre;
            Socio.Grado = persona.Categoria.Nombre;
            Socio.CodigoGrado = persona.Categoria.CodigoCGE;
            Socio.AbreviaturaGrado = persona.Categoria.Abreviatura;
            Socio.Status = 200;
            Socio.Mensaje = "Datos Ok";
            return Socio;
        }
        [HttpPost]
        [Route("TraeIngresosMensualesCF3")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public TraeIngresosDTO TraeIngresosMensualesCF3([FromBody] TraeIngresosDTO Socio)
        {
            var ficha = Context.UAT.FirstOrDefault(x => x.Token == Socio.Token);
            if (ficha == null)
            {
                Socio.Status = 500;
                Socio.Mensaje = "UAT No Encontrada";
                return Socio;
            }
            BaseDataAccess db = new BaseDataAccess();
            string sql = "";
            sql += "select lm.periodo,sum(lr.importe) as total";
            sql += "    from MicPersonas20..liquidacionesRenglones lr ";
            sql += "	     inner join MicPersonas20..ConceptosHaberes co on lr.ConceptoId=co.id ";
            sql += "         inner join MicPersonas20..LiquidacionesMensuales lm on lr.LiquidacionId=lm.id ";
            sql += "         inner join MicPersonas20..entidades en on co.EntidadId=en.id ";
            sql += "	where en.CodigoCGE=@codigo and lm.periodo>=202603 and lm.tipoid=1 and lm.fechaemisionrecibo is not null ";
            sql += "     group by lm.periodo ";

            DataTable dtIngresos= db.GetDataTable(sql, db.GetParameter("codigo", ficha.Persona.Entidad.CodigoCGE));
            List<PeriodosIngressoDTO> lista= new List<PeriodosIngressoDTO>();
            foreach (DataRow row in dtIngresos.Rows)
            {
                PeriodosIngressoDTO periodo=new PeriodosIngressoDTO();
                periodo.Periodo = Convert.ToInt32( row["periodo"]);
                periodo.Importe = Convert.ToDecimal(row["total"]);
                lista.Add(periodo);
            }
            Socio.Periodos = lista;
            Socio.Status = 200;
            Socio.Mensaje = "Datos Ok";
            return Socio;
        }

        [HttpPost]
        [Route("MateoIniciaLegajoDescuento")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoIniciaDescuentoDTO MateoIniciaLegajoDescuento([FromBody] MateoIniciaDescuentoDTO Inicio)
        {
            var uat = Context.UAT.FirstOrDefault(x => x.Token == Inicio.Token && x.FechaHora > DateTime.Now.AddMinutes(-20));
            if (uat == null)
            {
                Inicio.Status = 500;
                Inicio.Mensaje = "Persona Inexistente";
                return Inicio;
            }
            var persona = uat.Persona;
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            Prestamos prestamo = new Prestamos();
            prestamo.Persona = persona;
            prestamo.Token= common.GenerarToken(10);
            prestamo.FechaHora = DateTime.Now;
            Inicio.TokenDescuento = prestamo.Token;
            Inicio.Status = 200;
            Inicio.Mensaje = "Prestamo Iniciado Correctamente";
            Context.Prestamos.Add(prestamo);
            Context.SaveChanges();
            return Inicio;
        }
        [HttpPost]
        [Route("LoginMateo")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MLoginDTO> LoginMateo([FromBody] MLoginDTO Login)
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == Login.DNI && x.FechaAltaProvisoria == null && x.Baja==null);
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
                    Login.Password = null;
                    return Login;
                }
            }
            else
            {
                if (persona.Password == Login.Password)
                {
                    Login.UAT = Login.UAT = common.GenerarToken(30) +  common.Encrypt(DateTime.Now.ToString("ffffssmmHHddMMyyyy") + persona.Id.ToString(), "MicPersonas20");
                    ;
                }
                else
                {
                    Login.Status = 500;
                    Login.Mensaje = "DNI o Password Incorrectos";
                    Login.Password = null;
                    return Login;
                }
            }
            Login.GoogleAutenticator = persona.GoogleAutenticator;
            Login.AsistenteIAHumanoEnabled = Context.DatosBNA.FirstOrDefault().AsistenteIAHumano;
            Login.Apellido = persona.Apellido.Trim();
            Login.Nombres = persona.Nombres.Trim();
            Login.Status = 200;
            Login.Mensaje = "Ingreso Correcto";
            if (persona.Perfil.Id==22 || persona.EsAdministrador==true || persona.Perfil.Id==28 || persona.Perfil.Id== 3 || persona.Perfil.Id== 110)
            {
                Login.AltaProvisoria = true;
            }
            if (persona.Unidad!=null)
            {
                Login.Unidad = persona.Unidad.Nombre.Trim();
            }
            if (persona.Categoria!=null)
            {
                Login.Categoria = persona.Categoria.Abreviatura.Trim();
            }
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
            UAT uat = new UAT();
            uat.Persona = persona;
            uat.Token = Login.UAT;
            uat.IPAddress = HttpContext.Connection.RemoteIpAddress.MapToIPv4().ToString();
            uat.FechaHora = DateTime.Now;
            var user = await _userManager.FindByEmailAsync(persona.DNI.ToString());
            if (user == null)
            {
                var newuser = new DAL.Data.User() { UserName =persona.DNI.ToString(), Email =persona.DNI.ToString() };
                var result1 = await _userManager.CreateAsync(newuser, persona.Password);
                user = await _userManager.FindByEmailAsync(persona.ToString());
            }
            else
            {
                var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                var result2 = await _userManager.ResetPasswordAsync(user, code, persona.Password);
            }
            uat.TokenPersona = user.Id;
            uat.FechaHora = DateTime.Now;
            Context.UAT.Add(uat);
            Context.SaveChanges();
            Login.Token = uat.Token;
            Login.UAT = uat.Token;
            var perfil=Context.PerfilesPersonas.FirstOrDefault(x=>x.Persona.Id==persona.Id && x.Perfil.Id == 119);
            if (perfil!=null)
            {
                Login.OperadorIA = true;
            }
            Login.PermiteVivienda = false;
            if (persona.Categoria.Oficial==true || persona.Categoria.Suboficial==true)
            {
                Login.PermiteVivienda = true;
            }
            Login.Password = null;
            return Login;
        }
        [Route("MateoTraeDatosPrestamo")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public TraeDatosPrestamoDTO MateoTraeDatosPrestamo(string Token)
        {
            var traedatos = new TraeDatosPrestamoDTO();
            var prestamo = Context.Prestamos.FirstOrDefault(x => x.Token == Token);
            if (prestamo == null)
            {
                traedatos.Status = 500;
                traedatos.Mensaje = "Solicitud No Encontrada";
                return traedatos ;
            }
            var entidades = Context.Entidades.Where(x => x.PorcentajeDisponible > 0 && x.ActivaDisponible == true);
            traedatos.Entidades = entidades.OrderByDescending(x=>x.PorcentajeDisponible).ThenBy(x => x.Nombre).Select(x=> new TraeDatosPrestamoEntidadesDTO {Id=x.Id,Nombre=x.Nombre}).ToList();
            
            Negocio comon=new Negocio();
            var dispo=comon.Disponible(0, prestamo.Persona.DNI, Context);
            traedatos.DisponibleEntidades = dispo.CuotaMaximoa30;
            traedatos.DisponibleIAF = dispo.CuotaMaximoa40;
            traedatos.Status = 200;
            traedatos.Mensaje = "Datos Ok";
            traedatos.Apellido = prestamo.Persona.Apellido.Trim();
            traedatos.Nombres = prestamo.Persona.Nombres.Trim();
            traedatos.Token = prestamo.Token;
            traedatos.DNI = Convert.ToInt32(prestamo.Persona.DNI);
            traedatos.Grado = prestamo.Persona.Categoria.Nombre;
            traedatos.Unidad = prestamo.Persona.Unidad.Nombre;

            prestamo.Disponible = traedatos.DisponibleEntidades;
            prestamo.MontoDisponible30 = traedatos.DisponibleEntidades;
            prestamo.MontoDisponible40 = traedatos.DisponibleIAF;
            prestamo.RetribucionBrutaMensual = dispo.RetribucionBruta;
            prestamo.RetribucionMensual = dispo.RetribucionMensual;
            prestamo.DescuentosdeLey = dispo.DescuentosLey;
            prestamo.LegajoId = prestamo.Persona.LegajoId;
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            return traedatos;
        }
        [Route("MateoTraeDatosPersona")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public TraeDatosPrestamoDTO MateoTraeDatosPersona([FromBody] TraeDatosPrestamoDTO traedatos)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == traedatos.Token).Persona;
            if (persona == null)
            {
                traedatos.Status = 500;
                traedatos.Mensaje = "Persona No Encontrada";
                return traedatos;
            }
            traedatos.Status = 200;
            traedatos.Mensaje = "Datos Ok";
            traedatos.Apellido =persona.Apellido.Trim();
            traedatos.Nombres = persona.Nombres.Trim();
            traedatos.DNI = Convert.ToInt32(persona.DNI);
            traedatos.Grado = persona.Categoria.Nombre;
            traedatos.Unidad = persona.Unidad.Nombre;
            traedatos.SinNegativaAlquiler = false;
            if (persona.Categoria.CodigoCGE==2101 || persona.Categoria.CodigoCGE == 2102 || persona.Categoria.CodigoCGE == 2103 || persona.Categoria.CodigoCGE == 2104 || persona.Categoria.CodigoCGE == 2201)
            {
                traedatos.SinNegativaAlquiler = true;
            }
            return traedatos;
        }
        [Route("MateoTraeDatosPersonaCGE")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public TraeDatosPrestamoDTO MateoTraeDatosPersonaCGE([FromBody] TraeDatosPrestamoDTO traedatos)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == traedatos.Token).Persona;
            if (persona == null)
            {
                traedatos.Status = 500;
                traedatos.Mensaje = "Persona No Encontrada";
                return traedatos;
            }
            var busca=Context.Personas.FirstOrDefault(x=>x.DNI==traedatos.DNI && x.Baja== null && x.NOU > 0);
            if (busca==null)
            {
                traedatos.Status = 500;
                traedatos.Mensaje = "Persona No Pertenece a la Lista de Haberes de CGE";
                return traedatos;
            }
            traedatos.Status = 200;
            traedatos.Mensaje = "Datos Ok";
            traedatos.Apellido = busca.Apellido.Trim();
            traedatos.Nombres = busca.Nombres.Trim();
            traedatos.DNI = Convert.ToInt32(busca.DNI);
            traedatos.Celular=busca.Celular;
            traedatos.eMail= busca.Email;
            if (busca.Categoria!=null)
            {
                traedatos.Grado = busca.Categoria.Nombre;
            }
            if (busca.Unidad!=null)
            {
                traedatos.Unidad = busca.Unidad.Nombre;
            }
            return traedatos;
        }
        [Route("MateoConfirmaPrestamo")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoConfirmaPrestamoDTO MateoConfirmaPrestamo([FromBody] MateoConfirmaPrestamoDTO confirma)
        {
            var prestamo = Context.Prestamos.FirstOrDefault(x => x.Token == confirma.Token);
            if (prestamo == null)
            {
                confirma.Status = 500;
                confirma.Mensaje = "Solicitud No Encontrada";
                return confirma;
            }
            prestamo.FirmaOlografica = confirma.Firma;
            prestamo.DNIFrente=confirma.DNIFrente;
            prestamo.DNIReverso = confirma.DNIReverso;
            prestamo.DNIConFoto = confirma.Selfie;
            prestamo.EstadoActual = Context.EstadosPrestamos.Find(3);
            prestamo.FechaHoraSolicitaAutorizacionULH = DateTime.Now;
            prestamo.MontoDeseado = confirma.MontoSolicitado;
            prestamo.Tipo = Context.TiposDescuentos.Find(1);
            prestamo.Entidad = Context.Entidades.Find(confirma.EntidadId);
            if (prestamo.Entidad.PorcentajeDisponible==30)
            {
                prestamo.MontoDisponible = prestamo.MontoDisponible30;
            }
            else
            {
                prestamo.MontoDisponible = prestamo.MontoDisponible40;
            }
            Negocio comon = new Negocio();
            var dispo = comon.Disponible(0, prestamo.Persona.DNI, Context);
            
            if (dispo.Descuentos != null)
            {
                foreach (var renglon in dispo.Descuentos)
                {
                    PrestamosCertificado rengloncertificado = new PrestamosCertificado();
                    if (renglon.PrestamodId > 0)
                    {
                        rengloncertificado.Prestamo = Context.Prestamos.Find(renglon.PrestamodId);
                    }
                    rengloncertificado.Cabecera = prestamo;
                    rengloncertificado.NumeroConvenio = renglon.NumeroConvenio;
                    rengloncertificado.Observaciones = renglon.Observaciones;
                    rengloncertificado.ValorCuota = renglon.ValorCuota;
                    if (rengloncertificado.Prestamo == null)
                    {
                        Context.PrestamosCertificados.Add(rengloncertificado);
                    }
                    else
                    {
                        if (prestamo.Entidad.PorcentajeDisponible == rengloncertificado.Prestamo.Entidad.PorcentajeDisponible)
                        {
                            Context.PrestamosCertificados.Add(rengloncertificado);
                        }
                    }
                }
            }
            if (dispo.Descuentos != null)
            {
                foreach (var precancelacion in dispo.Descuentos)
                {
                    PrestamosPrecancelados precancelado = new PrestamosPrecancelados();
                    var prestamocancela = Context.Prestamos.Find(precancelacion.PrestamodId);
                    precancelado.NumeroConvenio = precancelacion.NumeroConvenio;
                    precancelado.Precancelar = false;
                    precancelado.Prestamo = prestamo;
                    precancelado.PrestamoCancela = prestamocancela;
                    precancelado.ValorCuota = precancelacion.ValorCuota;
                    Context.PrestamosPrecancelados.Add(precancelado);
                }
            }
            prestamo.ValidadoIA = true;
            prestamo.TokenAutorizacionULH = common.NiumeroRandom(0, 999999).ToString();
            prestamo.ULH = prestamo.Persona.Unidad.ULH;
            var QRHash = common.Encrypt(prestamo.Id.ToString() + DateTime.Now.ToString(), "MIC");
            prestamo.QR = common.TraeQR(QRHash);
            prestamo.Token = QRHash;
            QRHash = common.Encrypt(prestamo.Id.ToString() + DateTime.Now.ToString(), "JSA");
            prestamo.TokenAutorizacionJSAF = QRHash;
            string parametros = "";
            var persona = prestamo.Persona;
            var recibo = Context.LiquidacionesPersonas.OrderByDescending(x => x.Liquidacion.Periodo).FirstOrDefault(x => x.Persona.Id == persona.Id && x.Liquidacion.Tipo.Principal == true && x.Liquidacion.FechaEmisionRecibo != null);
            parametros = "&personaid=" + persona.Id;
            parametros += "&id=" + recibo.Id.ToString();
            parametros += "&periodoinicial=0";
            parametros += "&periodofinal=0";
            parametros += "&completo=0";
            parametros += "&Provisorio=0";
            prestamo.ReciboHaberes = common.Reporting("RecibosHaberesPersonaULH", parametros, "IMAGE", Context);
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            parametros = "&prestamoid=" + prestamo.Token;
            parametros = parametros + "&ActualizaGrado=0";
            prestamo.LegajoElectronico = common.Reporting("cre_legajo", parametros, "PDF", Context);
            parametros = "";
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            confirma.Status = 200;
            confirma.Mensaje = "Prestamo Solicitado Correctamente";
            string html = "";
            html = "<br/>Estimado Encargado de ULH: " + prestamo.Persona.Unidad.ULH.Nombre + "<br/><br/>";
            html += "Nos Agrada Comunicarle que ha recibido en su bandeja de Haberes 2.0 la siguiente solicitud de descuento por Decreto 14/12 segun detalle:<br/><br/>";
            html += "<b>Persona:</b> " + prestamo.Persona.Grado + " " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + " DNI: " + prestamo.Persona.DNI.ToString() + "<br/>";
            html += "<b>Entidad Crediticia:</b> " + prestamo.Entidad.Nombre + "<br/>";
            html += "<b>Importe Solicitado:</b> " + prestamo.MontoDeseado.ToString() + "<br/>";
            html += "<b>Cuota Maxima Mensual Disponible:</b> " + prestamo.MontoDisponible.ToString() + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(prestamo.ULH.eMail, "Solicitud de Descuento - Causante: " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + " - Entidad: " + prestamo.Entidad.Nombre, html, "");
            html = "<br/>Estimado: " + prestamo.Persona.Grado + " " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + "<br/><br/>";
            html += "Nos Agrada Comunicarle que ha enviado a la ULH que Ud.Pertenece la solicitud de descuento por Decreto 14/12 segun detalle:<br/><br/>";
            html += "<b>Persona:</b> " + prestamo.Persona.Grado + " " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + " DNI: " + prestamo.Persona.DNI.ToString() + "<br/>";
            html += "<b>ULH:</b> " + prestamo.ULH.Nombre + "<br/>";
            html += "<b>Entidad Crediticia:</b> " + prestamo.Entidad.Nombre + "<br/>";
            html += "<b>Importe Solicitado:</b> " + prestamo.MontoDeseado.ToString() + "<br/>";
            html += "<b>Cuota Maxima Mensual Disponible:</b> " + prestamo.MontoDisponible.ToString() + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(prestamo.Persona.Email, "Solicitud de Descuento - Causante: " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + " - Entidad: " + prestamo.Entidad.Nombre, html, "");
            string pdfurl = "https://www.cge.mil.ar/images/descuentoPDF" + prestamo.Id.ToString() + ".pdf";
            string texto = "Solicitud de Descuento Realizada Causante: " + prestamo.Persona.Apellido + ", " + prestamo.Persona.Nombres + " - Token Autorizacion: " + prestamo.TokenAutorizacionULH + " - Recuerde Que Luego de 24hs este token expira y solo su J Unidad puede Firmar su Rehabilitacion";
            try
            {
                System.IO.File.Delete(Path.Combine("c:/inetpub/wwwroot/images/descuentoPDF" + prestamo.Id.ToString() + ".pdf"));
            }
            catch
            {

            }
            FileStream pdf = System.IO.File.Create("c:/inetpub/wwwroot/images/descuentoPDF" + prestamo.Id.ToString() + ".pdf");
            pdf.Write(prestamo.LegajoElectronico);
            pdf.Close();
            var datos = Context.DatosBNA.FirstOrDefault();
            if (prestamo.Persona.Unidad.ULH.Whatsapp1 != null)
            {
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp1, datos.LineaWP, datos.TokenWP, texto, null, pdfurl, "", "legajo.pdf");
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp1, datos.LineaWP, datos.TokenWP, "ATENCION!!! - Esta Solicitud Esta Aprobada por Asistente IA CGE Confirmando Veracidad de Foto de DNI Anverso Reverso Entidad Importe y SELFIE!!!!!", null, null, "", null);
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp1, datos.LineaWP, datos.TokenWP, "Click Aqui Para Autorizar: https://haberes20.cge.mil.ar/api/mentidades/aprueba?token=" + prestamo.Token, null, null, "", null);
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp1, datos.LineaWP, datos.TokenWP, "Click Aqui Para Rechazar por Fotos y/o Monto Solicitado Incorrectos: https://haberes20.cge.mil.ar/api/mentidades/rechaza?token=" + prestamo.Token, null, null, "", null);
            }
            if (prestamo.Persona.Unidad.ULH.Whatsapp2 != null)
            {
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp2, datos.LineaWP, datos.TokenWP, texto, null, pdfurl, "", "legajo.pdf");
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp2, datos.LineaWP, datos.TokenWP, "ATENCION!!! - Esta Solicitud Esta Aprobada por Asistente IA CGE Confirmando Veracidad de Foto de DNI Anverso Reverso Entidad Importe y Foto Sosteniendo DNI!!!", null, null, "", null);
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp2, datos.LineaWP, datos.TokenWP, "Click Aqui Para Autorizar: https://haberes20.cge.mil.ar/api/mentidades/aprueba?token=" + prestamo.TokenAutorizacionJSAF, null, null, "", null);
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp2, datos.LineaWP, datos.TokenWP, "Click Aqui Para Rechazar por Fotos y/o Monto Solicitado Incorrectos: https://haberes20.cge.mil.ar/api/mentidades/rechaza?token=" + prestamo.TokenAutorizacionJSAF, null, null, "", null);
            }
            common.EnviaWhatsApp(prestamo.Persona.Whatsapp, datos.LineaWateo, datos.TokenMateo, texto, null, pdfurl, "", "legajo.pdf");
            common.EnviaWhatsApp(prestamo.Persona.Whatsapp, datos.LineaWateo, datos.TokenMateo, "Solicitud Realizada Con Exito - Consultar Con Encargado ULH Por su Autorizacion, la misma fue Aprobada por IA!!!", null, null, "", null);
            return confirma;
        }
        [HttpPost]
        [Route("MateoGrabaMensaje")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoGrabaMensajeDTO MateoGrabaMensaje([FromBody] MateoGrabaMensajeDTO Inicio)
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DeviceIAId == Inicio.DeviceId && x.Baja == null && x.NOU > 0);
            if (persona == null)
            {
                persona = Context.Personas.FirstOrDefault(x => x.DeviceIAId == Inicio.DeviceId);
                if (persona==null)
                {
                    Inicio.Status = 500;
                    Inicio.Mensaje = "Persona Inexistente";
                    return Inicio;
                }
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            Inicio.Status = 200;
            Inicio.Mensaje = "Mensaje Guardado Correctamente";
            var mensaje = new MensajesMateo();
            mensaje.Persona = persona;
            mensaje.FechaHora=DateTime.Now;
            mensaje.Causante = true;
            mensaje.TextoMensaje = Inicio.TextoMensaje;
            Context.MensajesMateo.Add(mensaje);
            Context.SaveChanges();
            return Inicio;
        }
        [HttpPost]
        [Route("MateoTraeMensajesPendientesCabecera")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoTraeMensajesPendientesDTO MateoTraeMensajesPendientesCabecera([FromBody] MateoTraeMensajesPendientesDTO Inicio)
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DeviceIAId == Inicio.DeviceId && x.Baja == null && x.NOU > 0);
            if (persona == null)
            {
                persona = Context.Personas.FirstOrDefault(x => x.DeviceIAId == Inicio.DeviceId);
                if (persona == null)
                {
                    Inicio.Status = 500;
                    Inicio.Mensaje = "Persona Inexistente";
                    return Inicio;
                }
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            var mensajes=Context.MensajesMateo
                    .Where(x => x.Causante == true && x.FechaHora >= DateTime.Now.AddDays(-3))
                    .GroupBy(p=>p.Persona)
                   .Select(x=> new {Causante= x.Key.Apellido.Trim()+", "+x.Key.Nombres.Trim(),SinLeer=x.Count(z=>z.Leido==null),
                                   DNI=Convert.ToInt32(x.Key.DNI),Leido=x.Min(z=>z.Leido),FechaHora=x.Min(z=>z.FechaHora),Unidad=x.Min(z=>z.Persona.Unidad.Nombre),Categoria=x.Min(z=>z.Persona.Categoria.Nombre)})
                    .OrderBy(x=>x.Leido).ThenBy(x=>x.FechaHora);
            Inicio.Status = 200;
            Inicio.Mensaje =  "Mensaje Guardado Correctamente";
            List<MensajesMateoCabeceraDTO> lista = new List<MensajesMateoCabeceraDTO>();
            foreach(var mensaje in mensajes)
            {
                var mensajedto = new MensajesMateoCabeceraDTO();
                mensajedto.DNI = mensaje.DNI;
                mensajedto.Causante = mensaje.Causante;
                mensajedto.FechaHora = mensaje.FechaHora;
                mensajedto.SinLeer=mensaje.SinLeer;
                mensajedto.Unidad = mensaje.Unidad;
                mensajedto.Categoria = mensaje.Categoria;
                lista.Add(mensajedto);
            }
            Inicio.Causantes = lista;
            return Inicio;
        }
        [HttpPost]
        [Route("MateoTraeMensajesPendientesDetalle")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoTraeMensajesPersonaDTO MateoTraeMensajesPendientesDetalle([FromBody] MateoTraeMensajesPersonaDTO Inicio)
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DeviceIAId == Inicio.DeviceId && x.Baja == null && x.NOU > 0);
            if (persona == null)
            {
                persona = Context.Personas.FirstOrDefault(x => x.DeviceIAId == Inicio.DeviceId);
                if (persona == null)
                {
                    Inicio.Status = 500;
                    Inicio.Mensaje = "Persona Inexistente";
                    return Inicio;
                }
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            var mensajes = Context.MensajesMateo.Where(x => x.Persona.DNI==Inicio.DNI || x.Origen.DNI==Inicio.DNI).OrderBy(x => x.FechaHora);
            Inicio.Status = 200;
            Inicio.Mensaje = "Mensajes Ok";
            List<MensajesMateoDetalleDTO> lista = new List<MensajesMateoDetalleDTO>();
            foreach (var mensaje in mensajes)
            {
                var mensajedto = new MensajesMateoDetalleDTO();
                mensajedto.Id = mensaje.Id;
                mensajedto.FechaHora = mensaje.FechaHora;
                mensajedto.TextoMensaje = mensaje.TextoMensaje;
                mensajedto.Causante = mensaje.Causante; 
                mensajedto.Operador = mensaje.Operador;
                lista.Add(mensajedto);
            }
            Inicio.Mensajes = lista;
            return Inicio;
        }
        [HttpPost]
        [Route("MateoTraePreguntasRespuestas")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoTraePreguntasRespuestasDTO MateoTraePreguntasRespuestas([FromBody] MateoTraePreguntasRespuestasDTO Inicio)
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DeviceIAId == Inicio.DeviceId && x.Baja == null && x.NOU > 0);
            if (persona == null)
            {
                persona = Context.Personas.FirstOrDefault(x => x.DeviceIAId == Inicio.DeviceId);
                if (persona == null)
                {
                    Inicio.Status = 500;
                    Inicio.Mensaje = "Persona Inexistente";
                    return Inicio;
                }
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            var preguntas = Context.MateoPreguntasFrecuentes.Where(x => x.Baja==null).OrderByDescending(x => x.CantidadUsada).ThenByDescending(x=>x.FechaHora);
            Inicio.Status = 200;
            Inicio.Mensaje = "Mensajes Ok";
            List<PreguntasRespuestasDTO> lista = new List<PreguntasRespuestasDTO>();
            foreach (var pregunta in preguntas)
            {
                var pregres = new PreguntasRespuestasDTO();
                pregres.Id = pregunta.Id;
                pregres.Respuesta = pregunta.Respuesta;
                pregres.Pregunta = pregunta.Pregunta;
                pregres.FechaHora = pregunta.FechaHora;
                lista.Add(pregres);
            }
            Inicio.Lista = lista;
            return Inicio;
        }
        [HttpPost]
        [Route("MateoAgregaPreguntasRespuestas")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoPreguntasRespuestasDTO MateoAgregaPreguntasRespuestas([FromBody] MateoPreguntasRespuestasDTO Inicio)
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DeviceIAId == Inicio.DeviceId && x.Baja == null && x.NOU > 0);
            if (persona == null)
            {
                persona = Context.Personas.FirstOrDefault(x => x.DeviceIAId == Inicio.DeviceId);
                if (persona == null)
                {
                    Inicio.Status = 500;
                    Inicio.Mensaje = "Persona Inexistente";
                    return Inicio;
                }
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            var pregunta = new MateoPreguntasFrecuentes();
            pregunta.Respuesta = Inicio.Respuesta;
            pregunta.Pregunta = Inicio.Pregunta;
            pregunta.FechaHora = DateTime.Now;
            Context.MateoPreguntasFrecuentes.Add(pregunta);
            Context.SaveChanges();
            Inicio.Status = 200;
            Inicio.Mensaje = "Grabacion Ok";
            return Inicio;
        }
        [HttpPost]
        [Route("MateoEditaPreguntasRespuestas")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoPreguntasRespuestasDTO MateoEditaPreguntasRespuestas([FromBody] MateoPreguntasRespuestasDTO Inicio)
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DeviceIAId == Inicio.DeviceId && x.Baja == null && x.NOU > 0);
            if (persona == null)
            {
                persona = Context.Personas.FirstOrDefault(x => x.DeviceIAId == Inicio.DeviceId);
                if (persona == null)
                {
                    Inicio.Status = 500;
                    Inicio.Mensaje = "Persona Inexistente";
                    return Inicio;
                }
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            var pregunta = Context.MateoPreguntasFrecuentes.Find(Inicio.Id);
            pregunta.Respuesta = Inicio.Respuesta;
            pregunta.Pregunta = Inicio.Pregunta;
            Context.MateoPreguntasFrecuentes.Update(pregunta);
            Context.SaveChanges();
            Inicio.Status = 200;
            Inicio.Mensaje = "Grabacion Ok";
            return Inicio;
        }
        [HttpPost]
        [Route("MateoBorraPreguntasRespuestas")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoPreguntasRespuestasDTO MateoBorraPreguntasRespuestas([FromBody] MateoPreguntasRespuestasDTO Inicio)
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DeviceIAId == Inicio.DeviceId && x.Baja == null && x.NOU > 0);
            if (persona == null)
            {
                persona = Context.Personas.FirstOrDefault(x => x.DeviceIAId == Inicio.DeviceId);
                if (persona == null)
                {
                    Inicio.Status = 500;
                    Inicio.Mensaje = "Persona Inexistente";
                    return Inicio;
                }
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            var pregunta = Context.MateoPreguntasFrecuentes.Find(Inicio.Id);
            pregunta.Baja=DateTime.Now;
            Context.MateoPreguntasFrecuentes.Update(pregunta);
            Context.SaveChanges();
            Inicio.Status = 200;
            Inicio.Mensaje = "Grabacion Ok";
            return Inicio;
        }

        [HttpPost]
        [Route("MateoActivaAsistente")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoActivaAsistenteDTO MateoActivaAsistente([FromBody] MateoActivaAsistenteDTO Inicio)
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DeviceIAId == Inicio.DeviceId && x.Baja == null && x.NOU > 0);
            if (persona == null)
            {
                persona = Context.Personas.FirstOrDefault(x => x.DeviceIAId == Inicio.DeviceId);
                if (persona == null)
                {
                    Inicio.Status = 500;
                    Inicio.Mensaje = "Persona Inexistente";
                    return Inicio;
                }
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            var datosbna = Context.DatosBNA.FirstOrDefault();
            Inicio.Status = 200;
            if (Inicio.ActivaAsistente == true)
            {
                Inicio.Mensaje = "Activacion Correcta";
                datosbna.AsistenteIAHumano=true;
            }
            else
            {
                Inicio.Mensaje = "Desactivacion Correcta";
                datosbna.AsistenteIAHumano = false;
            }
            Context.DatosBNA.Update(datosbna);
            Context.SaveChanges();
            return Inicio;
        }
        [HttpPost]
        [Route("MateoContestaMensaje")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoContestaMensajeDTO MateoContestaMensaje([FromBody] MateoContestaMensajeDTO Inicio)
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DeviceIAId == Inicio.DeviceId && x.Baja == null && x.NOU > 0);
            if (persona == null)
            {
                persona = Context.Personas.FirstOrDefault(x => x.DeviceIAId == Inicio.DeviceId);
                if (persona == null)
                {
                    Inicio.Status = 500;
                    Inicio.Mensaje = "Persona Inexistente";
                    return Inicio;
                }
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            Inicio.Status = 200;
            Inicio.Mensaje = "Mensaje Guardado Correctamente";
            var mensaje = Context.MensajesMateo.Where(x=>x.Id==Inicio.MensajeId).FirstOrDefault();
            mensaje.Leido = DateTime.Now;
            mensaje.FechaHoraContestado = DateTime.Now;
            Context.MensajesMateo.Update(mensaje);
            var respuesta=new MensajesMateo();
            respuesta.Persona = persona;
            respuesta.FechaHora = DateTime.Now;
            respuesta.Operador = true;
            respuesta.TextoMensaje = Inicio.TextoMensaje;
            respuesta.Origen = mensaje.Persona;
            if (Inicio.PreguntaFrecuenteId > 0)
            {
                respuesta.MateoPreguntaFrecuente = Context.MateoPreguntasFrecuentes.Find(Inicio.PreguntaFrecuenteId);
            }
            Context.MensajesMateo.Add(respuesta);
            Context.SaveChanges();
            return Inicio;
        }
        [HttpPost]
        [Route("MateoEstadisticas")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoEstadisticasDTO MateoEstadisticas([FromBody] MateoEstadisticasDTO Inicio)
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DeviceIAId == Inicio.DeviceId && x.Baja == null && x.NOU > 0);
            if (persona == null)
            {
                persona = Context.Personas.FirstOrDefault(x => x.DeviceIAId == Inicio.DeviceId);
                if (persona == null)
                {
                    Inicio.Status = 500;
                    Inicio.Mensaje = "Persona Inexistente";
                    return Inicio;
                }
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            Inicio.Status = 200;
            Inicio.Mensaje = "Estadisticas Ok";
            var mensajes = Context.MensajesMateo.Where(x => x.FechaHora.Date >= Inicio.Desde.Date && x.FechaHora.Date <= Inicio.Hasta.Date).OrderBy(x=>x.FechaHora);
            DateTime fecha=Inicio.Desde.AddDays(-1);
            var nuevomensaje=new EstadisticasDTO();
            int cantidad = 0;
            List<EstadisticasDTO> lista=new List<EstadisticasDTO>();
            foreach (var mensaje in mensajes)
            {
                if (mensaje.FechaHora.Date > fecha)
                {
                    fecha = mensaje.FechaHora.Date;
                    if (cantidad > 0)
                    {
                        nuevomensaje.TiempoRespuestaPromedio = nuevomensaje.TiempoRespuestaPromedio / cantidad;
                        lista.Add(nuevomensaje);
                    }
                    nuevomensaje = new EstadisticasDTO();
                    cantidad = 0;
                }
                nuevomensaje.Fecha=mensaje.FechaHora.Date;
                if (mensaje.Operador == true)
                    {
                        nuevomensaje.CantidadRespuestas++;
                    }
                    if (mensaje.Causante == true)
                    {
                        nuevomensaje.CantidadPreguntas++;
                    if (mensaje.FechaHoraContestado != null)
                    {
                        nuevomensaje.TiempoRespuestaPromedio += (int)(Convert.ToDateTime(mensaje.FechaHoraContestado) - Convert.ToDateTime(mensaje.FechaHora)).TotalMinutes;
                        cantidad++;
                    }
                }
            }
            lista.Add(nuevomensaje);
            Inicio.Lista = lista;
            return Inicio;
        }
        [HttpPost]
        [Route("MateoBuscaRespuesta")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MateoContestaMensajeDTO MateoBuscaRespuesta([FromBody] MateoContestaMensajeDTO Inicio)
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DeviceIAId == Inicio.DeviceId && x.Baja == null && x.NOU > 0);
            if (persona == null)
            {
                persona = Context.Personas.FirstOrDefault(x => x.DeviceIAId == Inicio.DeviceId);
                if (persona == null)
                {
                    Inicio.Status = 500;
                    Inicio.Mensaje = "Persona Inexistente";
                    return Inicio;
                }
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            var mensaje = Context.MensajesMateo.Where(x => x.Origen.Id==persona.Id && x.Operador== true && x.Leido==null).FirstOrDefault();
            if (mensaje==null)
            {
                Inicio.Status = 500;
                Inicio.Mensaje = "No Hay Mensajes Pendientes";
            }
            Inicio.Status = 200;
            Inicio.Mensaje = "Mensaje Leido Correctamente";
            Inicio.TextoMensaje = mensaje.TextoMensaje;
            mensaje.Leido = DateTime.Now;
            Context.MensajesMateo.Update(mensaje);
            Context.SaveChanges();
            return Inicio;
        }
        [HttpPost]
        [Route("ContratoAlquiler")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public ContratosAlquilerDTO ContratoAlquiler([FromBody] ContratosAlquilerDTO contrato)
        {
            var UAT = Context.UAT.FirstOrDefault(x => x.Token == contrato.Token && x.FechaHora>DateTime.Now.AddMinutes(-40));
            if (UAT == null)
            {
                contrato.Status = 500;
                contrato.Mensaje = "Token Invalido";
                return contrato;
            }
            var persona = UAT.Persona;
            var Contrato = Context.ContratosAlquiler.FirstOrDefault(x=>x.Persona.Id==persona.Id  && x.Cancelado==null && x.Hasta>DateTime.Now && x.Baja==null);
            if (Contrato!=null)
            {
                contrato.Status = 200;
                contrato.Mensaje = "Contrato Ok";
                contrato.MensajeMilitar = Contrato.MensajeMilitar;
                contrato.CUIT = Contrato.CUIT;
                contrato.Desde = Contrato.Desde;
                contrato.Hasta = Contrato.Hasta;
                contrato.Fecha = Contrato.Fecha;
                contrato.FechaEnviado=Contrato.Enviado;
                contrato.Direccion = Contrato.Direccion;
                contrato.Locatario = Contrato.Locatario;
                contrato.Locatario_2 = Contrato.Locatario_2;
                contrato.Locatario_3 = Contrato.Locatario_3;
                contrato.Inmobiliaria = Contrato.Inmobiliaria;
                contrato.MensajeMilitar = Contrato.MensajeMilitar;
                contrato.Id = Contrato.Id;
                contrato.MensajeMilitarHasta = Contrato.MensajeMilitarHasta;
                contrato.MensajeMilitarDesde = Contrato.MensajeMilitarDesde;
                contrato.NumeroMensajeMilitar = Contrato.NumeroMensajeMilitar;
                contrato.Resolucion = Contrato.Resolucion;
                contrato.ValorMensual = Contrato.ValorMensual;
                contrato.NuevoValorMensual = Contrato.NuevoValorMensual;
                contrato.CUIT_2 = Contrato.CUIT_2;
                contrato.CUIT_3 = Contrato.CUIT_3;
                contrato.ActaCareceVivienda = Contrato.ActaCareceVivienda;
                contrato.ComprobantePrimerPago=Contrato.ComprobantePrimerPago;
                contrato.CUIT_Inmobiliaria = Contrato.CUIT_Inmobiliaria;
                if (Contrato.Autorizado!=null && Contrato.Nivel==null)
                {
                    var esposa = Context.Familiares.FirstOrDefault(x => x.Persona.Id == persona.Id && x.Parentesco.Esposa == true && x.FechaBaja == null);
                    if (persona.CantidadPersonasCCD <= 1)
                    {
                        Contrato.Nivel = Context.NivelesAlquileres.Find(1);
                    }
                    else if (persona.CantidadPersonasCCD == 2)
                    {
                        Contrato.Nivel = Context.NivelesAlquileres.Find(2);
                    }
                    else if (persona.CantidadPersonasCCD == 3 || (persona.CantidadPersonasCCD == 4 && esposa != null))
                    {
                        Contrato.Nivel = Context.NivelesAlquileres.Find(3);
                    }
                    else
                    {
                        Contrato.Nivel = Context.NivelesAlquileres.Find(4);
                    }
                    Context.ContratosAlquiler.Update(Contrato);
                    Context.SaveChanges();
                }
                if (Contrato.Nivel!=null)
                {
                    contrato.Nivel = Contrato.Nivel.Nombre.ToString();
                }
                contrato.Contrato=Contrato.Contrato;
                contrato.NegacionVivienda = Contrato.NegacionVivienda;
                if (Contrato.Rechazado!=null)
                {
                    contrato.Rechazado = Contrato.Rechazado;
                    contrato.MotivoRechazo = Contrato.MotivoRechazo;
                }
            }
            else
            {
                var fechainicioano= Convert.ToDateTime(DateTime.Today.Year.ToString()+"-01-01");
                var fechainicio = DateTime.Now.AddMonths(-3);
                var reintegro=Context.LiquidacionesRenglones.FirstOrDefault(x => x.Persona.Persona.Id == persona.Id && x.Concepto.Codigo==34 && x.Liquidacion.Tipo.Principal==true && x.Liquidacion.FechaEmisionRecibo!=null && x.Liquidacion.FechaPeriodoInicio >= fechainicio && x.PersonaConceto.HastaOrigen>fechainicioano);
                if (reintegro==null)
                {
                    contrato.Status = 300;
                    contrato.Mensaje = "Sin Contrato Activo";
                }
                else
                {
                    contrato.Status = 400;
                    contrato.Mensaje = "Sin Contrato Ingresado Con Autorizacion Vigente";
                }
            }
            return contrato;
        }
        [HttpPost]
        [Route("GrabaContrato")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public GrabaContratoDTO GrabaContrato([FromBody] GrabaContratoDTO contrato)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == contrato.Token).Persona;
            if (persona == null)
            {
                contrato.Status = 500;
                contrato.Mensaje = "Persona No Econtrada";
                return contrato;
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            var Contrato = new ContratosAlquiler();
            contrato.Status = 200;
            contrato.Mensaje = "Grabacion Ok";
            Contrato.Persona = persona;
            Contrato.Hasta=contrato.Hasta.Date;
            Contrato.CUIT=contrato.CUIT;
            Contrato.CUIT_2 = contrato.CUIT_2;
            Contrato.CUIT_3 = contrato.CUIT_3;
            Contrato.CUIT_Inmobiliaria = contrato.CUIT_Inmobiliaria;
            if (contrato.Contrato != null)
            {
                Contrato.Contrato = contrato.Contrato;
            }
            if (contrato.NegacionVivienda != null)
            {
                Contrato.NegacionVivienda = contrato.NegacionVivienda;
            }
            if (contrato.ComprobantePrimerPago != null)
            {
                Contrato.ComprobantePrimerPago = contrato.ComprobantePrimerPago;
            }
            if (contrato.ActaCareceVivienda != null)
            {
                Contrato.ActaCareceVivienda = contrato.ActaCareceVivienda;
            }
            if (contrato.Resolucion != null)
            {
                Contrato.Resolucion = contrato.Resolucion;
                Contrato.MensajeMilitarDesde = contrato.FechaPrimerComprobante;
                Contrato.MensajeMilitarHasta = contrato.MensajeMilitarHasta;
            }
            Contrato.Desde= contrato.Desde.Date;
            Contrato.Direccion=contrato.Direccion;
            Contrato.Fecha = contrato.Fecha;
            Contrato.FechaCarga = DateTime.Now;
            Contrato.Locatario = contrato.Locatario;
            Contrato.Locatario_2 = contrato.Locatario_2;
            Contrato.Locatario_3 = contrato.Locatario_3;
            Contrato.Inmobiliaria = contrato.Inmobiliaria;
            Contrato.ValorMensual=contrato.ValorMensual;
            Contrato.Enviado = null;
            Contrato.Rechazado = null;
            Contrato.MotivoRechazo = null;
            Contrato.AutorizadorS1 = null;
            Contrato.AutorizadoS1 = null;
            Context.ContratosAlquiler.Add(Contrato);
            Context.SaveChanges();
            return contrato;
        }
        [HttpPost]
        [Route("ActualizaContrato")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public GrabaContratoDTO ActualizaContrato([FromBody] GrabaContratoDTO contrato)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == contrato.Token).Persona;
            if (persona == null)
            {
                contrato.Status = 500;
                contrato.Mensaje = "Persona No Econtrada";
                return contrato;
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            var Contrato = Context.ContratosAlquiler.Find(contrato.Id);
            contrato.Status = 200;
            contrato.Mensaje = "Grabacion Ok";
            Contrato.Persona = persona;
            Contrato.Hasta = contrato.Hasta.Date;
            Contrato.CUIT = contrato.CUIT;
            if (contrato.Contrato!=null)
            {
                Contrato.Contrato = contrato.Contrato;
            }
            if (contrato.NegacionVivienda != null)
            {
                Contrato.NegacionVivienda = contrato.NegacionVivienda;
            }
            if (contrato.ComprobantePrimerPago != null)
            {
                Contrato.ComprobantePrimerPago = contrato.ComprobantePrimerPago;
            }
            if (contrato.ActaCareceVivienda != null)
            {
                Contrato.ActaCareceVivienda = contrato.ActaCareceVivienda;
            }
            Contrato.Fecha = contrato.Fecha;
            if (contrato.Resolucion != null)
            {
                Contrato.Resolucion = contrato.Resolucion;
                Contrato.MensajeMilitarDesde = contrato.FechaPrimerComprobante;
                Contrato.MensajeMilitarHasta = contrato.MensajeMilitarHasta;
                Contrato.Fecha = contrato.Desde;
            }
            Contrato.Desde = contrato.Desde.Date;
            Contrato.Direccion = contrato.Direccion;
            Contrato.Locatario = contrato.Locatario;
            Contrato.ValorMensual = contrato.ValorMensual;
            Contrato.Rechazado = null;
            Contrato.Locatario_2 = contrato.Locatario_2;
            Contrato.Locatario_3 = contrato.Locatario_3;
            Contrato.Inmobiliaria = contrato.Inmobiliaria;
            Contrato.CUIT_2 = contrato.CUIT_2;
            Contrato.CUIT_3 = contrato.CUIT_3;
            Contrato.CUIT_Inmobiliaria = contrato.CUIT_Inmobiliaria;
            Contrato.Enviado = null;
            Contrato.MotivoRechazo = null;
            Contrato.AutorizadorS1 = null;
            Contrato.AutorizadoS1 = null;
            Context.ContratosAlquiler.Update(Contrato);
            Context.SaveChanges();
            return contrato;
        }
        [HttpPost]
        [Route("ActualizaImporte")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public GrabaContratoDTO ActualizaImporte([FromBody] GrabaContratoDTO contrato)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == contrato.Token).Persona;
            if (persona == null)
            {
                contrato.Status = 500;
                contrato.Mensaje = "Persona No Econtrada";
                return contrato;
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            var Contrato = Context.ContratosAlquiler.Find(contrato.Id);
            contrato.Status = 200;
            contrato.Mensaje = "Grabacion Ok";
            Contrato.NuevoValorMensual = contrato.NuevoValorMensual;
            Context.ContratosAlquiler.Update(Contrato);
            Context.SaveChanges();
            return contrato;
        }
        [HttpPost]
        [Route("EnviaContrato")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public GrabaContratoDTO EnviaContrato([FromBody] GrabaContratoDTO contrato)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == contrato.Token).Persona;
            if (persona == null)
            {
                contrato.Status = 500;
                contrato.Mensaje = "Persona No Econtrada";
                return contrato;
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            var Contrato = Context.ContratosAlquiler.Find(contrato.Id);
            Contrato.Enviado= DateTime.Now;
            Contrato.Rechazado = null;
            Contrato.MotivoRechazo = null;
            Contrato.AutorizadorS1 = null;
            Contrato.AutorizadoS1 = null;
            Context.ContratosAlquiler.Update(Contrato);
            contrato.Status = 200;
            contrato.Mensaje = "Envio Ok";
            Context.SaveChanges();
            return contrato;
        }
        [HttpPost]
        [Route("MateoTraeRecibosAlquiler")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public ListaRecibosAlquilerDTO MateoTraeRecibosAlquiler([FromBody] ListaRecibosAlquilerDTO recibos)
        {
            var cultura = new CultureInfo("es-AR");
            var persona = Context.UAT.FirstOrDefault(x => x.Token == recibos.Token).Persona;
            if (persona == null)
            {
                recibos.Status = 500;
                recibos.Mensaje = "Persona No Econtrada";
                return recibos;
            }
            var Contrato = Context.ContratosAlquiler.FirstOrDefault(x => x.Persona.Id == persona.Id && x.Hasta > DateTime.Now && x.Baja==null && x.Cancelado==null && x.Autorizado!=null);
            if (Contrato != null)
            {
                if (Contrato.MensajeMilitarDesde == null)
                {
                    recibos.Status = 300;
                    recibos.Mensaje = "Contrato Aun No Autorizado";
                }
                else
                {
                    recibos.CUITPersona = Contrato.Persona.Cuil;
                    recibos.PeriodosDesde = cultura.TextInfo.ToTitleCase(Convert.ToDateTime(Contrato.MensajeMilitarDesde).ToString("MMMM yyyy"));
                    recibos.PeriodosHasta = cultura.TextInfo.ToTitleCase(Convert.ToDateTime(Contrato.MensajeMilitarHasta).ToString("MMMM yyyy"));
                    recibos.Status = 200;
                    recibos.Mensaje = "Contrato Ok";
                    var reciboslista = Context.RecibosAlquiler.Where(x => x.Contrato.Id == Contrato.Id).OrderBy(x => x.Periodo);
                    List<ReciboAlquilerDTO> lista = new List<ReciboAlquilerDTO>();
                    foreach (var recibo in reciboslista)
                    {
                        var recibodto = new ReciboAlquilerDTO();
                        recibodto.Id = recibo.Id;
                        recibodto.Periodo = cultura.TextInfo.ToTitleCase(recibo.Periodo.FechaPeriodoInicio.ToString("MMMM yyyy", new CultureInfo("es-ES"))); 
                        recibodto.ValorMensual = recibo.Importe;
                        if (recibo.Pagado==null)
                        {
                            recibodto.Estado = "Pendiente de Liquidacion";
                        }
                        else if (recibo.Pagado.FechaEmisionRecibo==null)
                        {
                            recibodto.Estado = "En Proceso de Liquidacion";
                        }
                        else
                        {
                            recibodto.Estado ="Liquidado en " + recibo.Pagado.Nombre;
                        }
                        recibodto.Editable = true;
                        if (recibo.Pagado!=null)
                        {
                            if (recibo.Pagado.FechaPublicacionDGAF!=null)
                            {
                                recibodto.Editable = false;
                            }
                        }
                        recibodto.Recibo = recibo.Recibo;
                        lista.Add(recibodto);
                    }
                    recibos.Recibos = lista;
                    if (Contrato.Autorizado!=null)
                    {
                        var ultimoRecibo = Context.RecibosAlquiler.Where(x => x.Contrato.Id == Contrato.Id).OrderByDescending(x => x.Periodo).FirstOrDefault();
                        if (ultimoRecibo == null)
                        {
                            var liquidacion = Context.LiquidacionesMensuales.OrderBy(x => x.Periodo).FirstOrDefault(x => x.FechaPeriodoInicio >= Contrato.MensajeMilitarDesde && x.Tipo.Principal == true);
                            recibos.ProximoPeriodoId = liquidacion.Id;
                            recibos.ProximoPeriodoNombre = cultura.TextInfo.ToTitleCase(liquidacion.FechaPeriodoInicio.ToString("MMMM yyyy", new CultureInfo("es-ES")));
                        }
                        else
                        {
                            var liquidacion = Context.LiquidacionesMensuales.OrderBy(x => x.Periodo).FirstOrDefault(x => x.FechaPeriodoInicio > ultimoRecibo.Periodo.FechaPeriodoInicio && x.Tipo.Principal == true);
                            if (liquidacion == null)
                            {
                                recibos.ProximoPeriodoId = 0;
                                recibos.ProximoPeriodoNombre = "Sin Periodos Disponibles";
                            }
                            else
                            {
                                recibos.ProximoPeriodoId = liquidacion.Id;
                                recibos.ProximoPeriodoNombre = cultura.TextInfo.ToTitleCase(liquidacion.FechaPeriodoInicio.ToString("MMMM yyyy", new CultureInfo("es-ES")));
                            }
                        }
                    }
                }
            }
            else
            {
                recibos.Status = 300;
                recibos.Mensaje = "Sin Contrato Activo";
            }
            return recibos;
        }
        [HttpPost]
        [Route("IniciaFichaSeguro")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public GeneraFichaSeguroDTO IniciaFichaSeguro([FromBody] GeneraFichaSeguroDTO contrato)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == contrato.Token).Persona;
            if (persona == null)
            {
                contrato.Status = 500;
                contrato.Mensaje = "Persona No Econtrada";
                return contrato;
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            var ficha = Context.FichasSeguros.FirstOrDefault(x => x.Persona.Id == persona.Id && x.PDF == null);
            if (ficha == null)
            {
                ficha = new FichasSeguros();
                ficha.Persona = persona;
                ficha.Token = common.GenerarToken(10);
                Context.FichasSeguros.Add(ficha);
                Context.SaveChanges();
                contrato.TokenFicha=ficha.Token;
            }
            else
            {
                contrato.TokenFicha = ficha.Token;
            }
            return contrato;
        }
        [HttpPost]
        [Route("GrabaRecibo")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public GrabaReciboDTO GrabaRecibo([FromBody] GrabaReciboDTO recibo)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == recibo.Token).Persona;
            if (persona == null)
            {
                recibo.Status = 500;
                recibo.Mensaje = "Persona No Econtrada";
                return recibo;
            }
            var reciboexistente=Context.RecibosAlquiler.FirstOrDefault(x=>x.Contrato.Persona.Id == persona.Id && x.Periodo.Id == recibo.PeriodoId);
            if (reciboexistente != null)
            {
                recibo.Status = 500;
                recibo.Mensaje = "Persona Ya Existente";
                return recibo;
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            var Recibo = new RecibosAlquiler();
            recibo.Status = 200;
            recibo.Mensaje = "Grabacion Ok";
            Recibo.Recibo = recibo.Recibo;
            Recibo.Contrato=Context.ContratosAlquiler.Find(recibo.ContratoId);
            Recibo.Observaciones= recibo.Observaciones;
            Recibo.ImporteComprobante=recibo.Importe;
            Recibo.Periodo= Context.LiquidacionesMensuales.Find(recibo.PeriodoId);
            Recibo.NumeroComprobante = recibo.NumeroComprobante;
            Recibo.Nivel=Recibo.Contrato.Nivel;
            Recibo.FirmaOlografica=recibo.FirmaOlografica;
            Recibo.Unidad = persona.Unidad;
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            servicio.ActualizaFamiliares(persona);
            var familiaresccd = Context.Familiares.Where(x => x.Persona.Id == persona.Id && x.FechaBaja == null && x.Convive == true);
            int cantidadanterior = persona.CantidadPersonasCCD;
            persona.CantidadPersonasCCD = 1;
            foreach (var familiarccd in familiaresccd)
            {
                if (familiarccd.ConEmbargo == false)
                {
                    if (familiarccd.Discapacidad == true)
                    {
                        persona.CantidadPersonasCCD = persona.CantidadPersonasCCD + 1;
                    }
                    else if (familiarccd.Parentesco.Hijo == true && common.Edad(Convert.ToDateTime(familiarccd.FechaNacimiento)) < 21)
                    {
                        persona.CantidadPersonasCCD = persona.CantidadPersonasCCD + 1;
                    }
                    else if (familiarccd.Parentesco.Hijo == true && common.Edad(Convert.ToDateTime(familiarccd.FechaNacimiento)) < 26 && (familiarccd.NielEscolaridad.Id == 4 || familiarccd.NielEscolaridad.Id == 5))
                    {
                        persona.CantidadPersonasCCD = persona.CantidadPersonasCCD + 1;
                    }
                    else if (familiarccd.Parentesco.Esposa == true || familiarccd.Parentesco.Padre == true)
                    {
                        persona.CantidadPersonasCCD = persona.CantidadPersonasCCD + 1;
                    }
                }
            }
            var contrato = Recibo.Contrato;
            var esposa = Context.Familiares.FirstOrDefault(x => x.Persona.Id == persona.Id && x.Parentesco.Esposa == true && x.FechaBaja == null);
            Context.Personas.Update(persona);
            Context.SaveChanges();
            if (persona.CantidadPersonasCCD <= 1)
            {
                contrato.Nivel = Context.NivelesAlquileres.Find(1);
            }
            else if (persona.CantidadPersonasCCD == 2)
            {
                contrato.Nivel = Context.NivelesAlquileres.Find(2);
            }
            else if (persona.CantidadPersonasCCD == 3 || (persona.CantidadPersonasCCD == 4 && esposa!=null))
            {
                contrato.Nivel = Context.NivelesAlquileres.Find(3);
            }
            else
            {
                contrato.Nivel = Context.NivelesAlquileres.Find(4);
            }
            Recibo.Nivel = contrato.Nivel;
            Context.ContratosAlquiler.Update(contrato);
            Context.SaveChanges();
            var escala =Context.EscalasAlquileres.FirstOrDefault(x=>x.Nivel.Id==Recibo.Nivel.Id && x.Zona.Id==Recibo.Unidad.Zona.Id && x.Hasta>=Recibo.Periodo.Periodo);
            if (escala!=null)
            {
                Recibo.ImporteComprobante = contrato.ValorMensual;
                Recibo.ImporteMaximo=escala.ImporteTope;
                if (Recibo.ImporteComprobante > Recibo.ImporteMaximo)
                {
                    Recibo.Importe = Recibo.ImporteMaximo;
                }
                else
                {
                    Recibo.Importe = Recibo.ImporteComprobante;
                }
            }
            Context.RecibosAlquiler.Add(Recibo);
            Context.SaveChanges();
            return recibo;
        }
        [HttpPost]
        [Route("ActualizaRecibo")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public GrabaReciboDTO ActualizaRecibo([FromBody] GrabaReciboDTO recibo)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == recibo.Token).Persona;
            if (persona == null)
            {
                recibo.Status = 500;
                recibo.Mensaje = "Persona No Econtrada";
                return recibo;
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            var Recibo = Context.RecibosAlquiler.Find(recibo.Id);
            recibo.Status = 200;
            recibo.Mensaje = "Grabacion Ok";
            if(recibo.EliminaRecibo==true)
            {
                Context.RecibosAlquiler.Remove(Recibo);
                Context.SaveChanges();
                return recibo;
            }
            Recibo.Contrato = Context.ContratosAlquiler.Find(recibo.ContratoId);
            Recibo.Observaciones = recibo.Observaciones;
            Recibo.ImporteComprobante = recibo.Importe;
            Recibo.Periodo = Context.LiquidacionesMensuales.Find(recibo.PeriodoId);
            Recibo.NumeroComprobante = recibo.NumeroComprobante;
            Recibo.Nivel = Recibo.Contrato.Nivel;
            Recibo.Unidad = persona.Unidad;
            Recibo.Recibo = recibo.Recibo;
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            servicio.ActualizaFamiliares(persona);
            var familiaresccd = Context.Familiares.Where(x => x.Persona.Id == persona.Id && x.FechaBaja == null && x.Convive == true);
            int cantidadanterior = persona.CantidadPersonasCCD;
            persona.CantidadPersonasCCD = 1;
            foreach (var familiarccd in familiaresccd)
            {
                if (familiarccd.ConEmbargo == false)
                {
                    if (familiarccd.Discapacidad == true)
                    {
                        persona.CantidadPersonasCCD = persona.CantidadPersonasCCD + 1;
                    }
                    else if (familiarccd.Parentesco.Hijo == true && common.Edad(Convert.ToDateTime(familiarccd.FechaNacimiento)) < 21)
                    {
                        persona.CantidadPersonasCCD = persona.CantidadPersonasCCD + 1;
                    }
                    else if (familiarccd.Parentesco.Hijo == true && common.Edad(Convert.ToDateTime(familiarccd.FechaNacimiento)) < 26 && (familiarccd.NielEscolaridad.Id == 4 || familiarccd.NielEscolaridad.Id == 5))
                    {
                        persona.CantidadPersonasCCD = persona.CantidadPersonasCCD + 1;
                    }
                    else if (familiarccd.Parentesco.Esposa == true || familiarccd.Parentesco.Padre == true)
                    {
                        persona.CantidadPersonasCCD = persona.CantidadPersonasCCD + 1;
                    }
                }
            }
            var contrato = Recibo.Contrato;
            var esposa = Context.Familiares.FirstOrDefault(x => x.Persona.Id == persona.Id && x.Parentesco.Esposa == true && x.FechaBaja==null);
            Context.Personas.Update(persona);
            Context.SaveChanges();
            if (persona.CantidadPersonasCCD <= 1)
            {
                contrato.Nivel = Context.NivelesAlquileres.Find(1);
            }
            else if (persona.CantidadPersonasCCD == 2)
            {
                contrato.Nivel = Context.NivelesAlquileres.Find(2);
            }
            else if (persona.CantidadPersonasCCD == 3 || (persona.CantidadPersonasCCD == 4 && esposa != null))
            {
                contrato.Nivel = Context.NivelesAlquileres.Find(3);
            }
            else
            {
                contrato.Nivel = Context.NivelesAlquileres.Find(4);
            }
            Recibo.Nivel = contrato.Nivel;
            Context.ContratosAlquiler.Update(contrato);
            Context.SaveChanges();
            var escala = Context.EscalasAlquileres.FirstOrDefault(x => x.Nivel.Id == Recibo.Nivel.Id && x.Zona.Id == Recibo.Unidad.Zona.Id && x.Hasta >= Recibo.Periodo.Periodo);
            if (escala != null)
            {
                Recibo.ImporteComprobante = contrato.ValorMensual;
                Recibo.ImporteMaximo = escala.ImporteTope;
                if (Recibo.ImporteComprobante > Recibo.ImporteMaximo)
                {
                    Recibo.Importe = Recibo.ImporteMaximo;
                }
                else
                {
                    Recibo.Importe = Recibo.ImporteComprobante;
                }
            }
            Context.RecibosAlquiler.Update(Recibo);
            Context.SaveChanges();
            return recibo;
        }
        [HttpPost]
        [Route("TraeDatosParaAlta")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public TraeDatosAltasDTO TraeDatosParaAlta([FromBody] TraeDatosAltasDTO contrato)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == contrato.Token).Persona;
            if (persona == null)
            {
                contrato.Status = 500;
                contrato.Mensaje = "Persona No Econtrada";
                return contrato;
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            var datos = new TraeDatosAltasDTO();
            var unidades = Context.Unidades.Where(x => x.ULH.Id == persona.Unidad.ULH.Id && x.FuenteFinanciamiento!=13).OrderBy(x=>x.Codigo);
            var listaunidades = new List<UnidadesDTO>();
            foreach (var unidad in unidades)
            {
                var unidaddto = new UnidadesDTO();
                unidaddto.Id = unidad.Id;
                unidaddto.Nombre = unidad.Codigo + " - " + unidad.Nombre;
                listaunidades.Add(unidaddto);
            }
            var grados = Context.Categorias.Where(x => x.AltaProvisoria==true).OrderBy(x => x.CodigoCGE);
            var listagrados = new List<CategoriasDTO>();
            foreach (var grado in grados)
            {
                var gradodto = new CategoriasDTO();
                gradodto.Id = grado.Id;
                gradodto.Nombre = grado.CodigoCGE.ToString() + " - " + grado.Nombre;
                listagrados.Add(gradodto);
            }
            var estadosciviles = Context.TiposEstadosCiviles.OrderBy(x => x.Id);
            var listaestadosciviles = new List<EstadosCivilesDTO>();
            foreach (var estadocivil in estadosciviles)
            {
                var estadocivildto = new EstadosCivilesDTO();
                estadocivildto.Id = estadocivil.Id;
                estadocivildto.Nombre = estadocivil.Nombre;
                listaestadosciviles.Add(estadocivildto);
            }
            datos.Unidades = listaunidades;
            datos.Categorias = listagrados;
            datos.EstadosCiviles = listaestadosciviles;
            datos.Status = 200;
            datos.Mensaje = "Datos OK";
            return datos;
        }
        [HttpPost]
        [Route("GrabarAltaProvisoria")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public GrabaAltasProvisoriasDTO GrabarAltaProvisoria([FromBody] GrabaAltasProvisoriasDTO contrato)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == contrato.Token).Persona;
            if (persona == null)
            {
                contrato.Status = 500;
                contrato.Mensaje = "Persona No Econtrada";
                return contrato;
            }
            if (persona.InicioMateo == null)
            {
                persona.InicioMateo = DateTime.Now;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            var existente = Context.Personas.Where(x => x.DNI == contrato.DNI && x.Baja == null && x.NOU != 0);
            if (existente.Count() > 0)
            {
                contrato.Status = 500;
                contrato.Mensaje = "Persona Ya Existente!!!";
                return contrato;
            }
            var personanueva = new Personas();
            personanueva.DNI = contrato.DNI;
            personanueva.Apellido = contrato.Apellido;
            personanueva.FechaIngreso = Convert.ToDateTime(contrato.FechaIngreso);
            personanueva.Nombres = contrato.Nombres;
            personanueva.Categoria = Context.Categorias.Find(contrato.GradoId);
            personanueva.Celular = contrato.Whatsapp;
            personanueva.Whatsapp = contrato.Whatsapp;
            personanueva.Cuil = contrato.CUIL;
            personanueva.CUIT = contrato.CUIL;
            personanueva.Email = contrato.eMail;
            personanueva.FechaAltaProvisoria = DateTime.Now;
            personanueva.FechaNacimiento = contrato.FechaNacimiento;
            personanueva.Foto = contrato.Foto;
            personanueva.NOU = Convert.ToInt32(personanueva.DNI.ToString().Substring(0, 7));
            while (Context.Personas.Count(x => x.NOU == personanueva.NOU && x.Id != personanueva.Id) > 0)
            {
                personanueva.NOU = personanueva.NOU + 1;
            }
            personanueva.Perfil = Context.Perfiles.Find(2);
            personanueva.TipoLogin = Context.TiposLogin.Find(2);
            personanueva.Unidad = Context.Unidades.Find(contrato.UnidadId);
            personanueva.UsuarioActualizador = persona;
            personanueva.EstadoCivil=Context.TiposEstadosCiviles.Find(contrato.EstadoCivilId);
            personanueva.Sexo = Context.TiposSexo.FirstOrDefault(x => x.Nombre == contrato.Sexo);
            if (personanueva.Sexo==null)
            {
                contrato.Status = 500;
                contrato.Mensaje = "Error en Carga de Sexo!!!";
                return contrato;
            }
            personanueva.TipoDocumento = Context.TiposDocumento.FirstOrDefault();
            personanueva.EmisionDNI = contrato.EmisionDNI;
            personanueva.FotoDNI=contrato.FotoDNI;
            personanueva.Planta=Context.TiposPlantas.Find(7);
            personanueva.EjemplarDNI = contrato.EjemplarDNI;
            personanueva.NumeroTramiteDNI=contrato.NumeroTramite;
            if (personanueva.Categoria.Soldado==true)
            {
                personanueva.ArmaEspecialidad = Context.ArmasEspecialidades.Find(117);
            }
            else
            {
                personanueva.ArmaEspecialidad = Context.ArmasEspecialidades.Find(19);
            }
            Context.Personas.Add(personanueva);
            Context.SaveChanges();
            if (personanueva.Email!=null)
            {
                _BlanqueaClave(personanueva.Id);
            }
            contrato.Status = 200;
            contrato.Mensaje = "Alta Provisoria Confirmada!";
            return contrato;
        }
        [ValidarPermisos]
        public async void _BlanqueaClave(long id)
        {
            var persona = Context.Personas.Find(id);
            var user = await _userManager.FindByEmailAsync(persona.DNI.ToString());
            if (user == null)
            {
                UsuariosService serviciousuario = new UsuariosService();
                Usuarios usuario = serviciousuario.TraeUsuario(Convert.ToInt32(persona.DNI));
                var newuser = new DAL.Data.User() { UserName = persona.DNI.ToString(), Email = persona.DNI.ToString() };
                var result1 = await _userManager.CreateAsync(newuser, "sinclave2020");
                usuario.EnMicPersonas20 = true;
                serviciousuario.UpdateEstado(usuario);
                user = await _userManager.FindByEmailAsync(persona.DNI.ToString());
            }
            var code = await _userManager.GeneratePasswordResetTokenAsync(user);

            string token = Uri.EscapeDataString(common.Encrypt(user.Id + DateTime.Now.ToString("yyyyMMddHHmmssffff"), "Personas"));
            var callbackUrl = string.Concat(
                "https://haberes20.cge.mil.ar/Identity/Account/ResetPassword?",
                "&code=" + token);
            persona.TokenRecupero = token;
            Context.Personas.Update(persona);
            Context.SaveChanges();
            string sHTML = $"Para Poder Recuperar Su Contraseña <a href = '{HtmlEncoder.Default.Encode(callbackUrl)}'> Haga Click Aqui</a>.";
            sHTML = sHTML + "</br></br><b> Recuerde Ingresar una Password de al menos 8 caracteres, al menos una mayuscula, al menos una minuscula y al menos un numero</b> ";
            common.EnviarMail(persona.Email, "Ejercito Argentino - Contaduria General - Haberes 2.0 - Recuperacion de Contraseña", sHTML, "");
            return;
        }
        [HttpPost]
        [Route("TraeDocumentosValidacion")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public ListaDocumentosValidacionDTO TraeDocumentosValidacion([FromBody] ListaDocumentosValidacionDTO documentos)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == documentos.UAT).Persona;
            if (persona == null)
            {
                documentos.Status = 500;
                documentos.Mensaje = "Persona No Econtrada";
                return documentos;
            }
            var perfil = Context.PerfilesPersonas.FirstOrDefault(x => x.Persona.Id == persona.Id && x.Perfil.Sistema.Id == 14);
            if (perfil.Perfil.Nivel==1)
            {
                documentos.Administrador = true;
            }
            var lista = Context.DocumentosValidacion.Where(x => ((x.SAF.Id==persona.Unidad.SAF.Id && documentos.Administrador==false) || (documentos.Administrador==true && (documentos.FiltroSAFId==x.SAF.Id || documentos.FiltroSAFId==0))) && x.Baja==null && (documentos.FiltroEquipoId==0 || x.Equipo.Id==documentos.FiltroEquipoId || (x.Equipo==null && documentos.FiltroEquipoId==-1)));
            List<DocumentoValidacionDTO> documentoValidacionDTOs = new List<DocumentoValidacionDTO>();
            foreach (var documento in lista)
            {
                DocumentoValidacionDTO docu= new DocumentoValidacionDTO();
                docu.Id=documento.Id;
                docu.Fecha= documento.Fecha;
                docu.Tipo = documento.TipoDocumento.Nombre;
                docu.FechaValidadoIA = documento.ValidadoIA;
                docu.FechaValidadoPersona=documento.ValidadoPersona;
                docu.Observaciones= documento.Observaciones;
                docu.Editable = false;
                docu.SAF=documento.SAF.Codigo+ " - " + documento.SAF.Abreviatura;
                docu.ParametrosValidacion = documento.TipoDocumento.ParametrosValidacion;
                if (documento.ValidadoIA != null)
                {
                    docu.Estado = "Validado por IA";
                    docu.Analsis = documento.MotivoAprobacion;
                }
                else if (documento.ValidadoPersona != null)
                {
                    docu.Estado = "Validado por Persona";
                    docu.Analsis = documento.MotivoAprobacion;
                }
                else if (documento.Rechazado!=null)
                {
                    docu.Estado = "Rechazado ";
                    docu.Analsis = documento.MotivoRechazo;
                }
                else
                {
                    docu.Estado = "Pendiente de Validacion";
                    docu.Editable = true;
                }
                var listadocumentos=Context.ArchivosTiposDocumentosValidacion.Where(x => x.Tipo.Id == documento.TipoDocumento.Id).ToList();
                if (listadocumentos.Count()>=1)
                {
                    docu.Archivo1 = listadocumentos[0].NombreArchivo;
                }
                if (listadocumentos.Count() >= 2)
                {
                    docu.Archivo2 = listadocumentos[1].NombreArchivo;
                }
                if (listadocumentos.Count() >= 3)
                {
                    docu.Archivo3 = listadocumentos[2].NombreArchivo;
                }
                if (listadocumentos.Count() >= 4)
                {
                    docu.Archivo4 = listadocumentos[3].NombreArchivo;
                }
                if (listadocumentos.Count() >= 5)
                {
                    docu.Archivo5 = listadocumentos[4].NombreArchivo;
                }
                documentoValidacionDTOs.Add(docu);
            }
            documentos.Documentos=documentoValidacionDTOs;
            documentos.Status = 200;
            return documentos;
        }
        [HttpPost]
        [Route("TraeSAF")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraeSAFDTO TraeSAF([FromBody] MTraeSAFDTO documentos)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == documentos.UAT).Persona;
            if (persona == null)
            {
                documentos.Status = 500;
                documentos.Mensaje = "Persona No Econtrada";
                return documentos;
            }
            var lista = Context.SAF.OrderBy(x=>x.Codigo);
            List<SAFDTO> listasaf = new List<SAFDTO>();
            foreach (var saf in lista)
            {
                SAFDTO docu = new SAFDTO();
                docu.Id = saf.Id;
                docu.Nombre = saf.Codigo+" - "+saf.Abreviatura;
                listasaf.Add(docu);
            }
            documentos.SAF = listasaf;
            documentos.Status = 200;
            return documentos;
        }
        [HttpPost]
        [Route("TraeTiposDocumentoValidacion")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraeTiposDocumentoValidacionDTO TraeTiposDocumentoValidacion([FromBody] MTraeTiposDocumentoValidacionDTO documentos)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == documentos.UAT).Persona;
            if (persona == null)
            {
                documentos.Status = 500;
                documentos.Mensaje = "Persona No Econtrada";
                return documentos;
            }

            var tipos = Context.TiposDocumentosValidacion.OrderBy(x => x.Nombre);
            List<TiposDocumentoValidacionDTO> listatipo = new List<TiposDocumentoValidacionDTO>();
            foreach (var tipo in tipos)
            {
                TiposDocumentoValidacionDTO docu = new TiposDocumentoValidacionDTO();
                docu.Id = tipo.Id;
                docu.Nombre = tipo.Nombre;
                docu.ParametrosValidacion = tipo.ParametrosValidacion;
                listatipo.Add(docu);
            }
            documentos.TiposDocumentoValidacion = listatipo;
            documentos.Status = 200;
            return documentos;
        }
        [HttpPost]
        [Route("TraeArchivosTiposDocumentoValidacion")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraeArchivosTiposDocumentoValidacionDTO TraeArchivosTiposDocumentoValidacion([FromBody] MTraeArchivosTiposDocumentoValidacionDTO documentos)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == documentos.UAT).Persona;
            if (persona == null)
            {
                documentos.Status = 500;
                documentos.Mensaje = "Persona No Econtrada";
                return documentos;
            }

            var tipos = Context.ArchivosTiposDocumentosValidacion.Where(x=>x.Tipo.Id==documentos.TipoId).OrderBy(x => x.NombreArchivo);
            List<ArchivosTiposDocumentoValidacionDTO> listatipo = new List<ArchivosTiposDocumentoValidacionDTO>();
            foreach (var tipo in tipos)
            {
                ArchivosTiposDocumentoValidacionDTO docu = new ArchivosTiposDocumentoValidacionDTO();
                docu.Id = tipo.Id;
                docu.Nombre = tipo.NombreArchivo;
                listatipo.Add(docu);
            }
            documentos.ArchivosTiposDocumentoValidacion = listatipo;
            documentos.Status = 200;
            return documentos;
        }
        [HttpPost]
        [Route("GrabaDocumentoValidacion")]
        [EnableCors("CorsPolicy")]  
        [AllowAnonymous]
        public GuardaDocumentoValidacionDTO GrabaDocumentoValidacion([FromBody] GuardaDocumentoValidacionDTO documentos)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == documentos.UAT).Persona;
            if (persona == null)
            {
                documentos.Status = 500;
                documentos.Mensaje = "Persona No Econtrada";
                return documentos;
            }
            var documento = Context.DocumentosValidacion.Find(documentos.Id);  
            if (documento==null)
            {
                documento = new DocumentosValidacion();
            }
            documento.TipoDocumento=Context.TiposDocumentosValidacion.FirstOrDefault(x=>x.Id== documentos.TipoDocumentoId);
            if (documentos.IFGFC != null)
            {
                documento.IFGFC = documentos.IFGFC;
            }
            if (documentos.Archivo1 != null)
            {
                documento.Archivo1 = documentos.Archivo1;
            }
            if (documentos.Archivo2 != null)
            {
                documento.Archivo2 = documentos.Archivo2;
            }
            if (documentos.Archivo3 != null)
            {
                documento.Archivo3 = documentos.Archivo3;
            }
            if (documentos.Archivo4 != null)
            {
                documento.Archivo4 = documentos.Archivo4;
            }
            if (documentos.Archivo5 != null)
            {
                documento.Archivo5 = documentos.Archivo5;
            }
            if (documentos.ValidadoIA == true)
            {
                documento.ValidadoIA = DateTime.Now;
                documento.MotivoAprobacion = documentos.ObservacionesIA;
            }
            else if (documentos.RechazadoIA == true)
            {
                documento.Rechazado = DateTime.Now;
                documento.MotivoRechazo = documentos.ObservacionesIA;
            }
            else if (documentos.ValidadoPersona == true)
            {
                documento.ValidadoPersona = DateTime.Now;
                documento.MotivoAprobacion = documentos.ObservacionesPersona;
            }
            else if (documentos.RechazadoPersona == true)
            {
                documento.Rechazado = DateTime.Now;
                documento.MotivoRechazo = documentos.ObservacionesPersona;
            }
            else
            {
                documento.Persona = persona;
                documento.SAF = persona.Unidad.SAF;
                documento.Fecha = DateTime.Now;
                documento.Observaciones = documentos.Observaciones;
            }
            if (documento.Id==0)
            {
                Context.DocumentosValidacion.Add(documento);
            }
            else
            {
                Context.DocumentosValidacion.Update(documento);
            }
            Context.SaveChanges();
            documentos.Status = 200;
            return documentos;
        }
        [HttpPost]
        [Route("EliminarDocumentoValidacion")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public GuardaDocumentoValidacionDTO EliminarDocumentoValidacion([FromBody] GuardaDocumentoValidacionDTO documentos)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == documentos.UAT).Persona;
            if (persona == null)
            {
                documentos.Status = 500;
                documentos.Mensaje = "Persona No Econtrada";
                return documentos;
            }
            var documento = Context.DocumentosValidacion.Find(documentos.Id);
            documento.Baja = DateTime.Now;
            if (documentos.ValidadoIA==true)
            {
                documento.ValidadoIA = DateTime.Now;
                documento.MotivoAprobacion = documentos.ObservacionesIA;
            }
            if (documentos.RechazadoIA==true)
            {
                documento.Rechazado = DateTime.Now;
                documento.MotivoRechazo = documentos.ObservacionesIA;
            }
            Context.DocumentosValidacion.Update(documento);
            Context.SaveChanges();
            documentos.Status = 200;
            return documentos;
        }
        [HttpPost]
        [Route("TraeDocumentoValidacion")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public GuardaDocumentoValidacionDTO TraeDocumentoValidacion([FromBody] GuardaDocumentoValidacionDTO documentos)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == documentos.UAT).Persona;
            if (persona == null)
            {
                documentos.Status = 500;
                documentos.Mensaje = "Persona No Econtrada";
                return documentos;
            }
            var documento = Context.DocumentosValidacion.Find(documentos.Id);
            documentos.Fecha = documento.Fecha;
            documentos.Observaciones = documento.Observaciones;
            documentos.IFGFC = documento.IFGFC;
            documentos.Archivo1 = documento.Archivo1;
            documentos.Archivo2 = documento.Archivo2;
            documentos.Archivo3 = documento.Archivo3;
            documentos.Archivo4 = documento.Archivo4;
            documentos.Archivo5 = documento.Archivo5;
            documentos.Status = 200;
            return documentos;
        }
        [HttpPost]
        [Route("TraeEquiposValidacion")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraeEquiposValidacionDTO TraeEquiposValidacion([FromBody] MTraeEquiposValidacionDTO documentos)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == documentos.UAT).Persona;
            if (persona == null)
            {
                documentos.Status = 500;
                documentos.Mensaje = "Persona No Econtrada";
                return documentos;
            }
            var tipos = Context.EquiposValidacion.Where(x=>x.Baja==null).OrderBy(x => x.Nombre);
            List<EquiposValidacionDTO> lista = new List<EquiposValidacionDTO>();
            foreach (var tipo in tipos)
            {
                EquiposValidacionDTO docu = new EquiposValidacionDTO();
                docu.Id = tipo.Id;
                docu.Nombre = tipo.Nombre;
                lista.Add(docu);
            }
            documentos.EquiposValidacion = lista;
            documentos.Status = 200;
            return documentos;
        }
        [HttpPost]
        [Route("GrabaEquipoValidacion")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public GuardaEquipoValidacionDTO GrabaEquipoValidacion([FromBody] GuardaEquipoValidacionDTO documentos)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == documentos.UAT).Persona;
            if (persona == null)
            {
                documentos.Status = 500;
                documentos.Mensaje = "Persona No Econtrada";
                return documentos;
            }
            if (documentos.Id==0)
            {
                var equipo=new EquiposValidacion();
                equipo.Nombre = documentos.Nombre;
                Context.EquiposValidacion.Add(equipo);
            }
            else
            {
                var equipo = Context.EquiposValidacion.Find(documentos.Id);
                equipo.Nombre = documentos.Nombre;
                Context.EquiposValidacion.Update(equipo);
            }
            Context.SaveChanges();
            documentos.Status = 200;
            return documentos;
        }
        [HttpPost]
        [Route("EliminaEquipoValidacion")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public GuardaEquipoValidacionDTO EliminaEquipoValidacion([FromBody] GuardaEquipoValidacionDTO documentos)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == documentos.UAT).Persona;
            if (persona == null)
            {
                documentos.Status = 500;
                documentos.Mensaje = "Persona No Econtrada";
                return documentos;
            }
            var equipo = Context.EquiposValidacion.Find(documentos.Id);
            equipo.Baja = DateTime.Now;
            Context.EquiposValidacion.Update(equipo);
            Context.SaveChanges();
            documentos.Status = 200;
            return documentos;
        }
        [HttpPost]
        [Route("AsignaEquipoValidacion")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public AsignaEquipoValidacionDTO AsignaEquipoValidacion([FromBody] AsignaEquipoValidacionDTO documentos)
        {
            var persona = Context.UAT.FirstOrDefault(x => x.Token == documentos.UAT).Persona;
            if (persona == null)
            {
                documentos.Status = 500;
                documentos.Mensaje = "Persona No Econtrada";
                return documentos;
            }
            var documento = Context.DocumentosValidacion.FirstOrDefault(x => x.Id == documentos.DocumentoId);
            documento.Equipo=Context.EquiposValidacion.Find(documentos.EquipoId);
            Context.DocumentosValidacion.Update(documento);
            Context.SaveChanges();
            documentos.Status = 200;
            return documentos;
        }
    }
}