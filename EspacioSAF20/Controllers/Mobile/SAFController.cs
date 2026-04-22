using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Authorization;
using DAL.Models;
using DAL.Data;
using Commons.Identity.Services;
using EspacioSAF20.Services;
using System.Collections.Generic;

namespace EspacioSAF20.Controllers
{
    [Route("api/[controller]")]

    public class SAF : Controller
    {
        private readonly UserService<User> _userManager;
        public MicPersonas20Context Context;

        public SAF(MicPersonas20Context context, UserService<User> userManager)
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
        [Route("TraeTiposContrataciones")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MTraeTiposContratacionesDTO> TraeTiposContrataciones([FromBody] MTraeTiposContratacionesDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            uat.Mensaje = "Ok";
            uat.TiposContrataciones = Context.TiposContrataciones.ToList();
            return uat;
        }

        [HttpPost]
        [Route("TraeTiposOrdenesCompra")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MTraeTiposOrdenesCompraDTO> TraeTiposOrdenesCompra([FromBody] MTraeTiposOrdenesCompraDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            uat.Mensaje = "Ok";
            uat.TiposOrdenesCompra = Context.TiposOrdenesCompra.ToList();
            return uat;
        }
        [HttpPost]
        [Route("TraeSAF")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MTraeSAFDTO> TraeSAF([FromBody] MTraeSAFDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            uat.Mensaje = "Ok";
            List<SAFDTO> SAFs = new List<SAFDTO>();
            foreach (var saf in Context.SAF)
            {
                SAFDTO sAFDTO = new SAFDTO();
                sAFDTO.Id = saf.Id;
                sAFDTO.Nombre = saf.Codigo+" - "+saf.Abreviatura;
                SAFs.Add(sAFDTO);
            }
            uat.SAF = SAFs;
            return uat;
        }
        [HttpPost]
        [Route("TraeContrataciones")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MTraeContratacionesDTO> TraeContrataciones([FromBody] MTraeContratacionesDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            uat.Mensaje = "Ok";
            uat.Contrataciones = Context.ActosContractuales.Where(x => (x.BAPIN == uat.BAPIN || uat.BAPIN==null) && (x.FechaAdjudicacion>=uat.Desde || uat.Desde==null) && (x.FechaAdjudicacion<=uat.Hasta || uat.Hasta==null)).ToList();
            return uat;
        }
        [HttpPost]
        [Route("TraeOrdenesCompra")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MTraeOrdenesCompraDTO> TraeOrdenesCompra([FromBody] MTraeOrdenesCompraDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            uat.Mensaje = "Ok";
            uat.OrdenesCompra = Context.OrdenesCompraCabecera.Where(x => (x.Proveedor.RazonSocial.Contains(uat.Proveedor) || uat.Proveedor == null) && (x.Fecha >= uat.Desde || uat.Desde == null) && (x.Fecha <= uat.Hasta || uat.Hasta == null)).ToList();
            return uat;
        }
        [HttpPost]
        [Route("TraeProveedores")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MTraeProveedoresDTO> TraeProveedores([FromBody] MTraeProveedoresDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            uat.Mensaje = "Ok";
            uat.Proveedores = Context.Proveedores.ToList();
            return uat;
        }

    }
}