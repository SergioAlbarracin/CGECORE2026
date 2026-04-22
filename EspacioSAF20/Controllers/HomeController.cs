using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using DAL.Models;
using DAL.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.Net.Http;
using System.IO;
using EspacioSAF20.Services;
using Commons.Identity.Services;
using Microsoft.AspNetCore.Identity;

namespace EspacioSAF20.Controllers
{
    public class HomeController : BaseController
    {
        UsuariosService serviciousuario = new UsuariosService();
        private IHostingEnvironment _env;
        private readonly UserService<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        public HomeController(SignInManager<User> signInManager, MicPersonas20Context context, IHostingEnvironment env, UserService<User> userManager) : base(context, env)
        {
            _env = env;
            _signInManager = signInManager;
            _userManager = userManager;
        }
        public IActionResult Index()
        {
            common _common = new common(Context,User);
            var persona = _common.TraePersona();
            if (persona.Id>0)
            {
                AddPageAlerts(PageAlertType.Info, $"Bienvenido {persona.Categoria.Abreviatura} {persona.Apellido} {persona.Nombres}!");
                ViewBag.ConDatos = true;
            }
            else
            {
                ViewBag.ConDatos = false;
                Usuarios usuario = serviciousuario.TraeUsuario(Convert.ToInt32(User.Identity.Name));
                AddPageAlerts(PageAlertType.Info, $"Bienvenido {usuario.FullName}!");
            }
            if (_common.TraeUsuarioUAT()!=null)
            {
                var personalogueada = _common.TraePersona();
                if (personalogueada.PerfilSAF.CGE==false)
                {
                    ApiIntranetEA api = new ApiIntranetEA();
                    var documentos = api.MisDocumentosEA(_common.TraeUsuarioUAT());
                    var firmas = api.MisFirmasEA(_common.TraeUsuarioUAT());
                    ViewBag.CantidadViaticos = Context.ViaticosCabecera.Where(x => x.Unidad.Id == persona.Unidad.Id).Count();
                    if (documentos != null)
                    {
                        ViewBag.CantidadDocumentos = documentos.Count();
                    }
                    if (firmas != null)
                    {
                        ViewBag.FirmasPendientes = firmas.Count(x => x.TokenFirmado == null);
                        ViewBag.Firmas = firmas.Count;
                    }
                }
                var eventos = Context.EventosCalendario.Where(x => x.Modulo.Id==2 && x.Fecha > DateTime.Today.AddDays(-30)).OrderBy(x=>x.Fecha);
                if (eventos.Count()>0)
                {
                    string listaeventos = "";
                    foreach (var evento in eventos)
                    {
                        listaeventos = listaeventos+ "{title: '" + evento.Descripcion + "',start: '" + evento.Fecha.ToString("yyyy-MM-dd") + "',color: '" + evento.Color.ColorBack + "',textColor: '" + evento.Color.ColorFont + "'},";
                    }
                    ViewBag.Eventos =listaeventos.Substring(0,listaeventos.Length-1);
                }
            }
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public async Task<IActionResult> _ChangeUser(string DNI)
        {
            var persona = Context.Personas.FirstOrDefault(x=>x.DNI==Convert.ToInt64(DNI));
            if (persona != null)
            {
                if (persona.Password == null)
                {
                    persona.Password = persona.DNI.ToString();
                    Context.Personas.Update(persona);
                }
                var user = await _userManager.FindByEmailAsync(persona.DNI.ToString());
                if (user == null)
                {
                    var newuser = new User() { UserName = persona.DNI.ToString(), Email = persona.DNI.ToString() };
                    var result1 = await _userManager.CreateAsync(newuser, persona.Password);
                    user = await _userManager.FindByEmailAsync(persona.DNI.ToString());
                }
                UAT uat = new UAT();
                uat.Persona = persona;
                uat.FechaHora = DateTime.Now;
                uat.TokenPersona = user.Id;
                uat.Token = common.Encrypt(user.Id + DateTime.Now.ToString("yyyyMMddHHmmssffff"), "Personas");
                Context.UAT.Add(uat);
                Context.SaveChanges();
            }
            var result = await _signInManager.PasswordSignInAsync(persona.DNI.ToString(), persona.Password, false, lockoutOnFailure: true);
            return Redirect("/");
        }
    }
}
