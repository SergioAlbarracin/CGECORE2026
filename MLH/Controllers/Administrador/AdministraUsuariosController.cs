using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System;
using System.Drawing;
using Microsoft.AspNetCore.Identity;
using System.Text.Encodings.Web;
using DAL.Security;

namespace MicPersonas20.Controllers
{
    public class AdministraUsuariosController : BaseController
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        public AdministraUsuariosController(MicPersonas20Context context, SignInManager<User> signInManager,UserManager<User> userManager,IHttpContextAccessor httpContextAccessor) : base(context, signInManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var persona = _common.TraePersona();
            ViewBag.NoAgrega = persona.Perfil.Local;
            //var personas = Context.Personas.Where(x => x.FotoDNI != null && x.Baja == null).ToList();
            //for (int x=0;x<personas.Count();x++)
            //{
            //    BlanqueaClave(personas[x].Id);
            //}
            return View();
        }
        public void BlanqueaClave(long id)
        {
            var persona = Context.Personas.Find(id);

            string token = Uri.EscapeDataString(common.Encrypt(persona.Id + DateTime.Now.ToString("yyyyMMddHHmmssffff"), "Personas"));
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
        [ValidarPermisos]
        public IActionResult AdministraUsuariosDataTable(int EstadoId, Int64 Personaid)
        {
            var persona = _common.TraePersona();
            if (persona.EsAdministrador == true || persona.Perfil.NivelEjercito == true)
            {
                var personas = Context.Personas.Where(x => (x.NOU > 0 || x.Entidad!=null) && x.Nombres!="API" && x.FechaAltaProvisoria == null && (Personaid == 0 || x.Id == Personaid) && (x.Categoria.LiquidaHaberes == true || x.Entidad!=null || persona.EsAdministrador==true) && (EstadoId == 3 || (EstadoId == 1 && x.Baja == null) || (EstadoId == 2 && x.Baja != null))).OrderBy(x => x.Apellido).ThenBy(x => x.Nombres).Select(x => new UsuariosDTO { Apellido = x.Apellido, GradoAbreviatura = x.Categoria.Abreviatura, CodigoUnidad = x.Unidad.Codigo, DNI = x.DNI.ToString(), eMail = x.Email, Id = x.Id, Nombres = x.Nombres, EsAdministrador = persona.EsAdministrador });
                return DataTable(personas);
            }
            else
            {
                var personas = Context.Personas.Where(x => x.NOU > 0 && x.FechaAltaProvisoria == null && (Personaid == 0 || x.Id == Personaid) && x.Categoria.LiquidaHaberes == true && (x.Unidad.ULH.Id == persona.Unidad.ULH.Id || persona.EsAdministrador == true || persona.NivelEjercito == true) && (EstadoId == 3 || (EstadoId == 1 && x.Baja == null) || (EstadoId == 2 && x.Baja != null))).OrderBy(x => x.Apellido).ThenBy(x => x.Nombres).Select(x => new UsuariosDTO { Apellido = x.Apellido, GradoAbreviatura = x.Categoria.Abreviatura, CodigoUnidad = x.Unidad.Codigo, DNI = x.DNI.ToString(), eMail = x.Email, Id = x.Id, Nombres = x.Nombres, EsAdministrador = persona.EsAdministrador });
                return DataTable(personas);
            }
        }
        [ValidarPermisos]
        public IActionResult _ActualizaUnidades(int id, int unidadid)
        {
            var perfil = Context.Perfiles.Find(id);
            if (perfil.Unidad == true)
            {
                if (unidadid > 0)
                {
                    var unidad = Context.Unidades.Find(unidadid);
                    @ViewBag.UnidadId = unidadid;
                    @ViewBag.UnidadNombre = unidad.Nombre;
                }
                var unidades = Context.Unidades.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
                return PartialView(unidades);
            }
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _ActualizaEntidades(int id)
        {
            var perfil = Context.Perfiles.Find(id);
            if (perfil.Entidad == true)
            {
                var entidades = Context.Entidades.Where(x => x.Id == x.DependeDe.Id).OrderBy(x => x.CodigoCGE).Select(g => new SelectListItem() { Text = g.CodigoCGE.ToString() + " - " + g.Nombre, Value = g.Id.ToString() });
                return PartialView(entidades);
            }
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _ActualizaTipoLogin(int id, int tipoid)
        {
            var perfil = Context.Perfiles.Find(id);
            if (perfil.CGE == true && perfil.LDAP==false)
            {
                var tipologincge = Context.TiposLogin.Where(x => x.Id == 2).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
                @ViewBag.TipoLoginId = tipologincge.FirstOrDefault().Value;
                @ViewBag.TipoLoginNombre = tipologincge.FirstOrDefault().Text;
                return PartialView(tipologincge);
            }
            if (perfil.LDAP == true)
            {
                var tipologinldap = Context.TiposLogin.Where(x => x.Id == 1).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
                @ViewBag.TipoLoginId = tipologinldap.FirstOrDefault().Value;
                @ViewBag.TipoLoginNombre = tipologinldap.FirstOrDefault().Text;
                return PartialView(tipologinldap);
            }
            var tipologinanterior = Context.TiposLogin.Find(tipoid);
            var tipologin = Context.TiposLogin.Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            @ViewBag.TipoLoginId = tipologinanterior.Id;
            @ViewBag.TipoLoginNombre = tipologinanterior.Nombre;
            return PartialView(tipologin);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            var persona = _common.TraePersona();
            ViewBag.PerfilesHaberes = Context.Perfiles.Where(x => (x.Sistema.Id == 4 || x.Sistema.Id == 1) && (x.Nivel > persona.Perfil.Nivel || x.Nivel == 10)).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Sistema.Nombre + " - " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.PerfilesSAF = Context.Perfiles.Where(x => (x.Nivel > persona.PerfilSAF.Nivel || x.Nivel == 10) && x.Sistema.Id == 2).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Unidades = Context.Unidades.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.Entidades = Context.Entidades.Where(x => x.Id == x.DependeDe.Id).OrderBy(x => x.CodigoCGE).Select(g => new SelectListItem() { Text = g.CodigoCGE.ToString()+" - "+g.Nombre, Value = g.Id.ToString() });
            ViewBag.TipoLogin = Context.TiposLogin.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Categorias = Context.Categorias.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            var usuario = new Personas();
            return PartialView(usuario);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Create(Personas usuario)
        {
            var existente = Context.Personas.Count(x => x.DNI == usuario.DNI);
            if (existente > 0)
            {
                AddPageAlerts(PageAlertType.Error, "DNI Ya Existente Debe Editarlo!!!");
                return RedirectToAction("Index", "AdministraUsuarios");
            }
            if (usuario.Unidad.Id > 0)
            {
                usuario.Unidad = Context.Unidades.Find(usuario.Unidad.Id);
            }
            if (usuario.Entidad != null)
            {
                if (usuario.Entidad.Id > 0)
                {
                    usuario.Entidad = Context.Entidades.Find(usuario.Entidad.Id);
                }
            }
            usuario.Perfil = Context.Perfiles.Find(usuario.Perfil.Id);
            usuario.PerfilSAF = Context.Perfiles.Find(usuario.PerfilSAF.Id);
            var categoria = Context.Categorias.Find(usuario.Categoria.Id);
            usuario.TipoLogin = Context.TiposLogin.Find(usuario.TipoLogin.Id);
            usuario.Categoria = categoria;
            Context.Personas.Add(usuario);
            Context.SaveChanges();
            if (usuario.Perfil.Id > 0)
            {
                usuario.Perfil = Context.Perfiles.Find(usuario.Perfil.Id);
                var perfil = Context.Perfiles.FirstOrDefault(x => x.Id == usuario.Perfil.Id || usuario.EsAdministrador==true);
                if (perfil != null)
                {
                    PerfilesPersonas haberes = new PerfilesPersonas();
                    haberes.Persona = usuario;
                    haberes.Perfil = perfil;
                    Context.PerfilesPersonas.Add(haberes);
                }
            }
            if (usuario.PerfilSAF.Id > 0)
            {
                usuario.PerfilSAF = Context.Perfiles.Find(usuario.PerfilSAF.Id);
                var perfilSAF = Context.Perfiles.FirstOrDefault(x => x.Id == usuario.PerfilSAF.Id);
                if (perfilSAF != null)
                {
                    PerfilesPersonas saf = new PerfilesPersonas();
                    saf.Persona = usuario;
                    saf.Perfil = perfilSAF;
                    Context.PerfilesPersonas.Add(saf);
                }
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Usuario Agregado Correctamente!!!");
            return RedirectToAction("Index", "AdministraUsuarios");
        }
        [ValidarPermisos]
        public ActionResult _Edit(long id)
        {
            var usuario = Context.Personas.Find(id);
            if (usuario.Perfil==null)
            {
                usuario.Perfil = Context.Perfiles.Find(6);
            }
            if (usuario.Perfil.Entidad == true)
            {
                ViewBag.Entidades = Context.Entidades.Where(x => x.Id == x.DependeDe.Id).OrderBy(x => x.CodigoCGE).Select(g => new SelectListItem() { Text = g.CodigoCGE.ToString() + " - " + g.Nombre, Value = g.Id.ToString() });
            }
            if (usuario.Perfil.Unidad == true)
            {
                ViewBag.Unidades = Context.Unidades.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre, Value = g.Id.ToString() });
            }
            var persona = _common.TraePersona();
            ViewBag.PerfilesHaberes = Context.Perfiles.Where(x => (x.Sistema.Id == 4 || x.Sistema.Id==1) && (x.Nivel > persona.Perfil.Nivel || x.Nivel == 10)).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Sistema.Nombre+" - "+ g.Nombre, Value = g.Id.ToString() });
            ViewBag.PerfilesSAF = Context.Perfiles.Where(x => (x.Nivel > persona.PerfilSAF.Nivel || x.Nivel == 10) && x.Sistema.Id == 2).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.PerfilesMAE = Context.Perfiles.Where(x =>  x.Sistema.Id == 5).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.PerfilesTCIA = Context.Perfiles.Where(x => x.Sistema.Id == 9).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.TipoLogin = Context.TiposLogin.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Categorias = Context.Categorias.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(usuario);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Edit(Personas usuario)
        {
            var persona = Context.Personas.Find(usuario.Id);
            var personas = Context.Personas.Where(x => x.DNI == persona.DNI);
            foreach (var d in personas)
            {
                d.Email = usuario.Email;
                d.Apellido = usuario.Apellido;
                d.DNI = usuario.DNI;
                d.Nombres = usuario.Nombres;
                var perfilespersona = Context.PerfilesPersonas.Where(x => x.Persona.DNI == usuario.DNI);
                Context.PerfilesPersonas.RemoveRange(perfilespersona);
                if (d.Perfil==null)
                {
                    d.Perfil = Context.Perfiles.Find(usuario.Perfil.Id);
                }
                var perfil = Context.Perfiles.FirstOrDefault(x => x.Id == usuario.Perfil.Id);
                if (d.Perfil.Id!=usuario.Perfil.Id)
                {
                    PersonasEventos evento = new PersonasEventos();
                    evento.IP = common.TraeIP(Request);
                    evento.Descripcion = "Asigna Permiso: " + perfil.Nombre;
                    evento.Autorizable = false;
                    evento.FechaHora = DateTime.Now;
                    evento.Persona = d;
                    evento.Aprobado = DateTime.Now;
                    evento.Tipo = Context.TiposEventos.Find(13);
                    evento.Usuario = _common.TraePersona();
                    evento.UsuarioAprobador = evento.Usuario;
                    Context.PersonasEventos.Add(evento);
                }
                if (usuario.Perfil.Id > 0)
                {
                    d.Perfil = perfil;
                    PerfilesPersonas haberes = new PerfilesPersonas();
                    haberes.Persona = d;
                    haberes.Perfil = perfil;
                    Context.PerfilesPersonas.Add(haberes);
                }
                if (usuario.PerfilSAF.Id > 0)
                {
                    var perfilSAF = Context.Perfiles.FirstOrDefault(x => x.Id == usuario.PerfilSAF.Id);
                    PerfilesPersonas saf = new PerfilesPersonas();
                    saf.Persona = d;
                    saf.Perfil = perfilSAF;
                    d.PerfilSAF = perfilSAF;
                    Context.PerfilesPersonas.Add(saf);
                }
                else
                {
                    d.PerfilSAF = Context.Perfiles.FirstOrDefault(x => x.Id == usuario.PerfilSAF.Id);
                    AddPageAlerts(PageAlertType.Success, "ok");
                }
                if (usuario.PerfilMAE.Id==0)
                {
                    if (d.PerfilMAE!=null)
                    {
                        d.PerfilMAE = null;
                    }
                }
                else
                {
                    d.PerfilMAE = Context.Perfiles.Find(usuario.PerfilMAE.Id);
                }
                if (d.Id == persona.Id)
                {
                    if (usuario.Unidad != null)
                    {
                        d.Unidad = Context.Unidades.Find(usuario.Unidad.Id);
                    }
                    else
                    {
                        d.Unidad = null;
                    }
                    if (usuario.Entidad != null)
                    {
                        d.Entidad = Context.Entidades.Find(usuario.Entidad.Id);
                    }
                    else
                    {
                        d.Entidad = null;
                    }
                    d.TipoLogin = Context.TiposLogin.Find(usuario.TipoLogin.Id);
                    d.Categoria = Context.Categorias.Find(usuario.Categoria.Id);
                }
                Context.Personas.Update(d);
            }
            Context.SaveChanges();
            return RedirectToAction("Index", "AdministraUsuarios");
        }
        [ValidarPermisos]
        public ActionResult _Copy(long id)
        {
            var usuario = Context.Personas.Find(id);
            if (usuario.Perfil.Entidad == true)
            {
                ViewBag.Entidades = Context.Entidades.Where(x => x.Id == x.DependeDe.Id).OrderBy(x => x.CodigoCGE).Select(g => new SelectListItem() { Text = g.CodigoCGE.ToString() + " - " + g.Nombre, Value = g.Id.ToString() });
            }
            if (usuario.Perfil.Unidad == true)
            {
                ViewBag.Unidades = Context.Unidades.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre, Value = g.Id.ToString() });
            }
            var persona = _common.TraePersona();
            ViewBag.PerfilesHaberes = Context.Perfiles.Where(x => (x.Sistema.Id == 4 || x.Sistema.Id == 1) && (x.Nivel > persona.Perfil.Nivel || x.Nivel == 10)).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Sistema.Nombre + " - " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.PerfilesSAF = Context.Perfiles.Where(x => (x.Nivel > persona.PerfilSAF.Nivel || x.Nivel == 10) && x.Sistema.Id == 2).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.PerfilesMAE = Context.Perfiles.Where(x => x.Sistema.Id == 5).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.PerfilesTCIA = Context.Perfiles.Where(x => x.Sistema.Id == 9).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.TipoLogin = Context.TiposLogin.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Categorias = Context.Categorias.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            usuario.DNI = 900000000 + usuario.DNI;
            usuario.Categoria = Context.Categorias.Find(1318);
            usuario.PerfilSAF = Context.Perfiles.Find(usuario.PerfilSAF.Id);
            usuario.PerfilMAE = null;
            usuario.Perfil = null;
            usuario.TipoLogin = Context.TiposLogin.Find(2);
            return PartialView(usuario);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Copy(Personas usuario)
        {
            var persona = Context.Personas.Find(usuario.Id);
            var personas = Context.Personas.FirstOrDefault(x => x.DNI == usuario.DNI);
            var personanueva = new Personas();
            bool agrega = true;
            if (personas != null)
            {
                personanueva = personas;
                agrega= false;
            }
            personanueva.Apellido = usuario.Apellido;
            personanueva.Nombres=usuario.Nombres;
            personanueva.Unidad = Context.Unidades.Find(usuario.Unidad.Id);
            personanueva.DNI = usuario.DNI;
            personanueva.Categoria = Context.Categorias.Find(1318);
            personanueva.Password= persona.Password;
            personanueva.Email = usuario.Email;
            personanueva.Perfil = Context.Perfiles.Find(6);
            personanueva.TipoLogin = Context.TiposLogin.Find(2);
            personanueva.PerfilSAF = Context.Perfiles.Find(usuario.PerfilSAF.Id);
            personanueva.NOU = Convert.ToInt32(usuario.DNI);
            if (agrega==false)
            {
                Context.Personas.Update(personanueva);
            }
            else
            {
                Context.Personas.Add(personanueva);
                var perfil = new PerfilesPersonas();
                perfil.Persona = personanueva;
                perfil.Perfil = personanueva.PerfilSAF;
                Context.PerfilesPersonas.Add(perfil);
            }
            Context.SaveChanges();
            return RedirectToAction("Index", "AdministraUsuarios");
        }
        [ValidarPermisos]
        public IActionResult _Delete(Int64 id)
        {
            var persona = Context.Personas.Find(id);
            persona.Baja = DateTime.Now;
            Context.Personas.Update(persona);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Persona Dada De Baja Correctamente!");
            return RedirectToAction(nameof(Index));
        }
        public bool ActualizaFotos()

        {
            var fotos = Context.Prestamos.Select(x => new { id = x.Id });
            int errores = 0;
            int subidas = 0;
            foreach (var Foto in fotos)
            {
                var foto = Context.Prestamos.Find(Foto.id);
                try
                {
                    if (foto.DNIConFoto != null)
                    {
                        foto.DNIConFoto = common.imageaByte(common.resizeImage(common.ByteaImage(foto.DNIConFoto), new Size(300, 300)));
                        subidas = subidas + 1;
                    }
                }
                catch
                {
                    errores = errores + 1;
                }
                try
                {
                    if (foto.DNIFrente != null)
                    {
                        foto.DNIFrente = common.imageaByte(common.resizeImage(common.ByteaImage(foto.DNIFrente), new Size(300, 300)));
                        subidas = subidas + 1;
                    }
                }
                catch
                {
                    errores = errores + 1;
                }
                try
                {
                    if (foto.DNIReverso != null)
                    {
                        foto.DNIReverso = common.imageaByte(common.resizeImage(common.ByteaImage(foto.DNIReverso), new Size(300, 300)));
                        subidas = subidas + 1;
                    }
                }
                catch
                {
                    errores = errores + 1;
                }
                try
                {
                    if (foto.ComprobanteTransferencia != null)
                    {
                        foto.ComprobanteTransferencia = common.imageaByte(common.resizeImage(common.ByteaImage(foto.ComprobanteTransferencia), new Size(300, 300)));
                        subidas = subidas + 1;
                    }
                }
                catch
                {
                    errores = errores + 1;
                }
                Context.Prestamos.Update(foto);
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, errores.ToString() + " - " + subidas.ToString());
            return true;
        }

        [ValidarPermisos]
        public async Task<ActionResult> _BlanqueaClave(long id)
        {
            var persona = Context.Personas.Find(id);
            var user = await _userManager.FindByEmailAsync(persona.DNI.ToString());
            if (user == null)
            {
                UsuariosService serviciousuario = new UsuariosService();
                Usuarios usuario = serviciousuario.TraeUsuario(Convert.ToInt32(persona.DNI));
                var newuser = new User() { UserName = persona.DNI.ToString(), Email = persona.DNI.ToString() };
                var result1 = await _userManager.CreateAsync(newuser, "sinclave2020");
                usuario.EnMicPersonas20 = true;
                serviciousuario.UpdateEstado(usuario);
                user = await _userManager.FindByEmailAsync(persona.DNI.ToString());
            }
            var code = await _userManager.GeneratePasswordResetTokenAsync(user);

            var request = _httpContextAccessor.HttpContext.Request;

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
            AddPageAlerts(PageAlertType.Success, "Se Ha enviado un Mail de Recuperacion de Contrasena a la casilla: " + persona.Email);
            return RedirectToAction("Index", "AdministraUsuarios");
        }
        [ValidarPermisos]
        [HttpPost]
        public JsonResult BuscarPersonas(string Persona)
        {
            var persona = _common.TraePersona();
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
                var personas = Context.Personas.Where(x => x.Categoria.LiquidaHaberes == true && (x.Unidad.ULH.Id == persona.Unidad.ULH.Id || persona.EsAdministrador == true) && x.FechaAltaProvisoria == null && x.Apellido.Contains(apellido) && x.Nombres.Contains(nombres)).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim() + " - NOU: " + x.NOU.ToString()}",
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
            else
            {
                var personas = Context.Personas.Where(x => x.Categoria.LiquidaHaberes == true && (x.Unidad.ULH.Id == persona.Unidad.ULH.Id || persona.EsAdministrador == true) && x.FechaAltaProvisoria == null && x.DNI == DNI).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim() + " - NOU: " + x.NOU.ToString()}",
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }
        [ValidarPermisos]
        public async Task<ActionResult> _IngresaComo(long id)
        {
            var persona = Context.Personas.Find(id);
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
                uat.Token = common.Encrypt(user.Id + DateTime.Now.ToString("yyyyMMddHHmmssffff"), "Personas");
                Context.UAT.Add(uat);
                Context.SaveChanges();
            }
            var result = await _signInManager.PasswordSignInAsync(persona.DNI.ToString(), persona.Password, false, lockoutOnFailure: true);
            return Redirect("/");
        }
    }
}