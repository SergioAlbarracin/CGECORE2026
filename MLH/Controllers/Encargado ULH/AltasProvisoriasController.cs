using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System;
using DAL.Security;
using System.IO;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.AspNetCore.Identity;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace MicPersonas20.Controllers
{
    public class AltasProvisoriasController : BaseController
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        public AltasProvisoriasController(MicPersonas20Context context, SignInManager<User> signInManager, UserManager<User> userManager, IHttpContextAccessor httpContextAccessor) : base(context, signInManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            ViewBag.PermiteAlta = true;
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && (x.FechaCierreCargaNovedades > DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0)).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            if(liquidacion==null)
            {
                liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && x.FechaPublicacionDGAF==null);
                if (liquidacion==null)
                {
                    AddPageAlerts(PageAlertType.Error, "Periodo Cerrado Para Carga de Legajos Provisorios");
                    ViewBag.PermiteAlta = false;
                }
                else
                {
                    AddPageAlerts(PageAlertType.Warning, "Las Altas Cargadas Integraran el parde de " + liquidacion.Nombre + " y Quedan Sujetas a Confirmacion del Liquidador CGE Correspondiente");
                }
            }
            else
            {
                AddPageAlerts(PageAlertType.Info, "Cierre de Altas del Periodo " + liquidacion.Nombre + ": " + Convert.ToDateTime(liquidacion.FechaCierreCargaNovedades).ToString("ddHHmmMMMyy").ToUpper());
            }
            return View();
        }
        [ValidarPermisos]
        public IActionResult LegajosDataTable(int estadoId)
        {
            var persona = _common.TraePersona();
            var personas = Context.Personas.Where(x => x.Baja == null && (x.FechaAltaProvisoria!=null || x.FechaProvisoriaIntermedia!=null) && (x.Unidad.ULH.Id == persona.Unidad.ULH.Id || persona.EsAdministrador==true || persona.Perfil.NivelEjercito==true) && (estadoId==0 || x.EstadoAltaId()==estadoId)).OrderBy(x => x.Apellido).ThenBy(x => x.Nombres).Select(x => new LegajosDTO {NOU=x.NOU.ToString(), Apellido = x.Apellido, Categoria = x.Categoria.Abreviatura, Unidad = x.Unidad.Codigo.ToString()+" - "+x.Unidad.Abreviatura, DNI = x.DNI.ToString(), FechaIngreso=x.FechaIngreso, Id =x.Id, Nombres = x.Nombres,EstadoAlta=x.EstadoAlta(),EstadoAltaId=x.EstadoAltaId(),EstadoProvisoria=x.LiquidacionAlta==null?"Esperando CGE":"Procesado CGE",EstadoProvisoriaId=(x.LiquidacionAlta==null || persona.NivelEjercito==true || persona.EsAdministrador==true)?1:2 ,FechaAltaProvisoria=x.FechaAltaProvisoria==null?x.FechaProvisoriaIntermedia:x.FechaAltaProvisoria});
            return DataTable(personas);
        }
        [ValidarPermisos]
        public IActionResult _Binarios(int Id)
        {
            ViewBag.PersonaId = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult BinariosDataTable(int Id)
        {
            var binarios = Context.PersonasBinarios.Where(x => x.Persona.Id == Id).OrderBy(x => x.Tipo.Nombre).Select(x => new PersonasBinariosDTO { Tipo=x.Tipo.Nombre, Id=x.Id,Descripcion=x.Descripcion });
            ViewBag.PersonaId = Id;
            return DataTable(binarios);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            var persona = _common.TraePersona();
            ViewBag.Unidades = Context.Unidades.Where(x => x.ULH.Id == persona.Unidad.ULH.Id || persona.EsAdministrador == true).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.Categorias = Context.Categorias.Where(x=>x.AltaProvisoria==true).OrderBy(x => x.Abreviatura).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Sexos = Context.TiposSexo.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.EstadosCiviles = Context.TiposEstadosCiviles.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.TiposDocumento = Context.TiposDocumento.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            var usuario = new Personas();
            return PartialView(usuario);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Create(Personas usuario)
        {
            if (usuario.Unidad.Id == 0)
            {
                return BadRequest("Debe Seleccionar Una Unidad!!!");
            }
            if (usuario.Categoria.Id == 0)
            {
                return BadRequest("Debe Seleccionar Una Categoria!!!");
            }
            var persona = _common.TraePersona();
            if (usuario.DNI == 0 || usuario.Cuil == null || usuario.FechaNacimiento == null || usuario.FechaAltaProvisoria == null || usuario.Apellido == null || usuario.Nombres == null)
            {
                return BadRequest("Debe Completar de Manera Obligatoria el DNI, CUIL, Fecha de Nacimiento, Fecha de Ingreso, Apellido, Nombres!!!");
            }
            usuario.FechaIngreso = Convert.ToDateTime(usuario.FechaAltaProvisoria);
            if (DateTime.Now.Year - usuario.FechaNacimiento.Year < 16)
            {
                return BadRequest("Fecha de Nacimiento Erronea!!!");
            }
            if (common.validacuit(usuario.Cuil, usuario.DNI) == false)
            {
                return BadRequest("CUIL Invalido");
            }
            if (usuario.FechaIngreso.Year < 1900)
            {
                return BadRequest("Fecha de Ingreso Erronea!!!");
            }
            var existente = Context.Personas.Count(x => x.DNI == usuario.DNI && x.Baja == null && x.LiquidacionAlta==null);
            if (existente > 0)
            {
                AddPageAlerts(PageAlertType.Error, "DNI Ya Existente Debe Editarlo!!!");
                return RedirectToAction("Index", "AltasProvisorias");
            }
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && x.FechaCierreCargaNovedades >= DateTime.Now);
            if (liquidacion==null)
            {
                usuario.FechaIngreso = Convert.ToDateTime( usuario.FechaAltaProvisoria);
                usuario.FechaProvisoriaIntermedia = usuario.FechaAltaProvisoria;
                usuario.FechaAltaProvisoria = null;
                liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
                usuario.LiquidacionAlta = liquidacion;
            }
            else 
            {
                if (usuario.FechaAltaProvisoria == null)
                {
                    return BadRequest("Debe Completar Fecha de Alta!!!");
                }
            }
            if (usuario.Unidad.Id > 0)
            {
                usuario.Unidad = Context.Unidades.Find(usuario.Unidad.Id);
            }
            usuario.NOU = Convert.ToInt32(usuario.DNI.ToString().Substring(0, 7));
            while (Context.Personas.Count(x => x.NOU == usuario.NOU && x.Id != usuario.Id) > 0)
            {
                usuario.NOU = usuario.NOU + 1;
            }
            var categoria = Context.Categorias.Find(usuario.Categoria.Id);
            usuario.Categoria = categoria;
            usuario.UsuarioActualizador = persona;
            usuario.FechaHoraActualizacion = DateTime.Now;
            usuario.EstadoCivil = Context.TiposEstadosCiviles.Find(usuario.EstadoCivil.Id);
            usuario.Sexo = Context.TiposSexo.Find(usuario.Sexo.Id);
            usuario.Perfil = Context.Perfiles.Find(2);
            usuario.TipoDocumento = Context.TiposDocumento.Find(usuario.TipoDocumento.Id);
            usuario.SucursalBNA = usuario.Unidad.SucursalBNA;
            usuario.Planta = Context.TiposPlantas.Find(7);
            if (usuario.PorcentajeLiquidacion==0)
            {
                usuario.PorcentajeLiquidacion = 100;
            }
            Context.Personas.Add(usuario);
            Context.SaveChanges();
            if (liquidacion==null)
            {
                var historial = new PersonasVersiones();
                historial.AnosExtras = usuario.AnosExtras;
                historial.Apellido = usuario.Apellido;
                historial.ArmaEspecialidad = usuario.ArmaEspecialidad;
                historial.CantidadHorasDocente = usuario.CantidadHorasDocente;
                historial.Categoria = usuario.Categoria;
                historial.Cuil = usuario.Cuil;
                historial.DNI = usuario.DNI;
                historial.Email = usuario.Email;
                historial.MesesExtras = usuario.MesesExtras;
                historial.Nombres = usuario.Nombres;
                historial.Persona = usuario;
                historial.Sexo = usuario.Sexo;
                historial.Unidad = usuario.Unidad;
                historial.NOU = usuario.NOU;
                Context.PersonasVersiones.Add(historial);
                Context.SaveChanges();
                liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && x.FechaPublicacionDGAF==null);
                var evento = new PersonasEventos();
                evento.Liquidacion = liquidacion;
                evento.Persona = usuario;
                evento.FechaHora = DateTime.Now;
                evento.Tipo = Context.TiposEventos.Find(10);
                evento.Usuario = persona;
                evento.IP = common.TraeIP(Request);
                evento.Descripcion = "Agrega Legajo: " + usuario.Categoria.Nombre + " - DNI: " + usuario.DNI.ToString() + " - Apellido y Nombres: " + usuario.Apellido + ", " + usuario.Nombres + " - Fecha de Nacimiento: " + usuario.FechaNacimiento.ToString("dd/MM/yyyy") + " - Fecha de Ingreso: " + usuario.FechaIngreso.ToString("dd/MM/yyyy") + " - Unidad: " + usuario.Unidad.Codigo + " " + usuario.Unidad.Nombre;
                evento.Autorizable = true;
                evento.Usuario = persona;
                evento.PersonaNuevo = historial;
                evento.Autorizable = true;
                Context.PersonasEventos.Add(evento);
                Context.SaveChanges();
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Persona Agregada Correctamente!!!");
            return RedirectToAction("Index", "AltasProvisorias");
        }
        [ValidarPermisos]
        public ActionResult _Edit(long id)
        {
            var persona = _common.TraePersona();
            var usuario = Context.Personas.Find(id);
            ViewBag.Unidades = Context.Unidades.Where(x => x.ULH.Id == persona.Unidad.ULH.Id || persona.EsAdministrador == true).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.Categorias = Context.Categorias.Where(x => x.AltaProvisoria == true).OrderBy(x => x.Abreviatura).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.SucursalesBNA = Context.SucursalesBNA.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + " - " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.Sexos = Context.TiposSexo.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.EstadosCiviles = Context.TiposEstadosCiviles.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.TiposDocumento = Context.TiposDocumento.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(usuario);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Edit(Personas usuario)
        {
            var persona = _common.TraePersona();
            var d = Context.Personas.Find(usuario.Id);
            if (usuario.DNI == 0 || usuario.Cuil == null || usuario.FechaNacimiento == null || usuario.FechaAltaProvisoria == null || usuario.Apellido == null || usuario.Nombres == null)
            {
                return BadRequest("Debe Completar de Manera Obligatoria el DNI, CUIL, Fecha de Nacimiento, Fecha de Ingreso, Apellido, Nombres!!!");
            }
            if (DateTime.Now.Year - usuario.FechaNacimiento.Year < 16)
            {
                return BadRequest("Fecha de Nacimiento Erronea!!!");
            }
            if (common.validacuit(usuario.Cuil, usuario.DNI) == false)
            {
                return BadRequest("CUIL Invalido");
            }
            usuario.FechaIngreso = Convert.ToDateTime(usuario.FechaAltaProvisoria);
            if (usuario.FechaIngreso.Year < 1900)
            {
                return BadRequest("Fecha de Ingreso Erronea!!!");
            }
            if (d.NOU == 0)
            {
                d.NOU = Convert.ToInt32(usuario.DNI.ToString().Substring(0, 7));
                while (Context.Personas.Count(x => x.NOU == d.NOU && x.Id != d.Id) > 0)
                {
                    d.NOU = d.NOU + 1;
                }
            }
            else
            {
                if (Context.Personas.Count(x => x.NOU == d.NOU && x.Id != d.Id) > 0)
                {
                    return BadRequest("NOU Ya Existente Debe Editarlo!!!");
                }
            }
            d.Email = usuario.Email;
            d.Apellido = usuario.Apellido;
            d.DNI = usuario.DNI;
            d.Nombres = usuario.Nombres;
            d.Unidad = Context.Unidades.Find(usuario.Unidad.Id);
            d.Categoria = Context.Categorias.Find(usuario.Categoria.Id);
            d.UsuarioActualizador = persona;
            d.FechaHoraActualizacion = DateTime.Now;
            d.EstadoCivil = Context.TiposEstadosCiviles.Find(usuario.EstadoCivil.Id);
            d.Sexo = Context.TiposSexo.Find(usuario.Sexo.Id);
            d.NumeroTarjetaDebito = usuario.NumeroTarjetaDebito;
            d.CuentaBNA = usuario.CuentaBNA;
            d.CBU = usuario.CBU;
            d.Cuil = usuario.Cuil;
            d.SucursalBNA = d.Unidad.SucursalBNA;
            d.NOU = usuario.NOU;
            d.AnosExtras = usuario.AnosExtras;
            d.MesesExtras = usuario.MesesExtras;
            d.TipoDocumento = Context.TiposDocumento.Find(usuario.TipoDocumento.Id);
            d.FechaAltaProvisoria = usuario.FechaAltaProvisoria;
            d.NumerosFichaSeguros = usuario.NumerosFichaSeguros;
            if (d.FechaAltaProvisoria == null)
            {
                return BadRequest("Debe Completar Fecha de Alta!!!");
            }
            d.FechaIngreso = Convert.ToDateTime( usuario.FechaAltaProvisoria);
            if (common.validacuit(d.Cuil,d.DNI)==false)
            {
                return BadRequest("CUIL Invalido!!!");
            }
            Context.Personas.Update(d);
            Context.SaveChanges();
            var documentos = Context.PersonasBinarios.Where(x => x.Persona.Id == d.Id).Select(x => new { Id = x.Tipo.Id });
            var documentosobligatorios = Context.TiposBinariosPersonas.Where(x => x.Obligatorio == true);
            bool completo = true;
            foreach (var documento in documentosobligatorios)
            {
                if (documentos.FirstOrDefault(x => x.Id == documento.Id) == null)
                {
                    completo = false;
                }
            }
            if (completo == true)
            {
                d.DocumentacionCompleta = DateTime.Now;
            }
            else
            {
                d.DocumentacionCompleta = null;
            }
            Context.Personas.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Actualizacion Correcta!!!");
            return RedirectToAction("Index", "AltasProvisorias");
        }
        [ValidarPermisos]
        public IActionResult _Delete(Int64 id)
        {
            var persona = _common.TraePersona();
            var legajo = Context.Personas.Find(id);
            legajo.Baja = DateTime.Now;
            legajo.UsuarioActualizador = persona;
            legajo.FechaHoraActualizacion = DateTime.Now;
            Context.Personas.Update(legajo);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Persona Dada De Baja Correctamente!");
            return RedirectToAction(nameof(Index));
        }
        [ValidarPermisos]
        public ActionResult _CreateBinario(Int64 Id)
        {
            ViewBag.TiposBinarios = Context.TiposBinariosPersonas.OrderBy(x => x.Nombre).OrderBy(x=>x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            var binario = new PersonasBinarios();
            binario.Persona = Context.Personas.Find(Id);
            return PartialView(binario);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _CreateBinario(PersonasBinarios creabinario,IFormFile binario)
        {
            var persona = _common.TraePersona();
            creabinario.Persona = Context.Personas.Find(creabinario.Persona.Id);
            creabinario.Tipo = Context.TiposBinariosPersonas.Find(creabinario.Tipo.Id);
            creabinario.Id = 0;
            creabinario.FechaHora = DateTime.Now;
            if (binario != null)
            {
                var memoryStream = new MemoryStream();
                binario.CopyTo(memoryStream);
                creabinario.Binario = memoryStream.ToArray();
                creabinario.NombreArchivo = binario.FileName;
            }
            Context.PersonasBinarios.Add(creabinario);
            Context.SaveChanges();
            var documentos = Context.PersonasBinarios.Where(x => x.Persona.Id == creabinario.Persona.Id).Select(x => new { Id = x.Id });
            var documentosobligatorios = Context.TiposBinariosPersonas.Where(x => x.Obligatorio == true);
            bool completo = true;
            foreach (var documento in documentosobligatorios)
            {
                if (documentos.FirstOrDefault(x => x.Id == documento.Id) == null)
                {
                    completo = false;
                }
            }
            if (completo == true)
            {
                creabinario.Persona.DocumentacionCompleta = DateTime.Now;
            }
            else
            {
                creabinario.Persona.DocumentacionCompleta = null;
            }
            Context.Personas.Update(creabinario.Persona);
            Context.SaveChanges();
            return RedirectToAction("Index", "AltasProvisorias");
        }
        [ValidarPermisos]
        public ActionResult _EditBinario(int Id)
        {
            ViewBag.TiposBinarios = Context.TiposBinariosPersonas.OrderBy(x => x.Nombre).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            var binario = Context.PersonasBinarios.Find(Id);
            return PartialView(binario);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _EditBinario(PersonasBinarios editabinario, IFormFile binario)
        {
            var persona = _common.TraePersona();
            var d = Context.PersonasBinarios.Find(editabinario.Id);
            d.Descripcion = editabinario.Descripcion;
            if (binario != null)
            {
                var memoryStream = new MemoryStream();
                binario.CopyTo(memoryStream);
                d.NombreArchivo = binario.FileName;
                d.Binario = memoryStream.ToArray();
            }
            d.Tipo = Context.TiposBinariosPersonas.Find(editabinario.Tipo.Id);
            Context.PersonasBinarios.Update(d);
            Context.SaveChanges();
            var documentos = Context.PersonasBinarios.Where(x => x.Persona.Id == d.Persona.Id).Select(x => new { Id = x.Id});
            var documentosobligatorios = Context.TiposBinariosPersonas.Where(x=>x.Obligatorio==true);
            bool completo = true;
            foreach (var documento in documentosobligatorios)
            {
                if (documentos.FirstOrDefault(x=>x.Id==documento.Id)==null)
                {
                    completo = false;
                }
            }
            if (completo == true)
            {
                d.Persona.DocumentacionCompleta = DateTime.Now;
            }
            else
            {
                d.Persona.DocumentacionCompleta = null;
            }
            Context.Personas.Update(d.Persona);
            Context.SaveChanges();
            return RedirectToAction("Index", "AltasProvisorias");
        }
        [ValidarPermisos]
        public ActionResult _DeleteBinario(int Id)
        {
            var persona = _common.TraePersona();
            var d = Context.PersonasBinarios.Find(Id);
            Context.PersonasBinarios.Remove(d);
            Context.SaveChanges();
            var documentos = Context.PersonasBinarios.Where(x => x.Persona.Id == d.Persona.Id).Select(x => new { Id = x.Id });
            var documentosobligatorios = Context.TiposBinariosPersonas.Where(x => x.Obligatorio == true);
            bool completo = true;
            foreach (var documento in documentosobligatorios)
            {
                if (documentos.FirstOrDefault(x => x.Id == documento.Id) == null)
                {
                    completo = false;
                }
            }
            if (completo == true)
            {
                d.Persona.DocumentacionCompleta = DateTime.Now;
            }
            else
            {
                d.Persona.DocumentacionCompleta = null;
            }
            Context.Personas.Update(d.Persona);
            Context.SaveChanges();
            return RedirectToAction("Index", "AltasProvisorias");
        }

        [ValidarPermisos]
        public ActionResult _DescargaBinario(int Id)
        {
            var binario = Context.PersonasBinarios.Find(Id);
            return File(binario.Binario, "APPLICATION/octet-stream", binario.NombreArchivo);
        }
        [ValidarPermisos]
        public ActionResult _EditUsuario(long id)
        {
            var usuario = Context.LiquidacionesPersonas.Find(id).Persona;
            return PartialView(usuario);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _EditUsuario(Personas usuario)
        {
            var persona = _common.TraePersona();
            var d = Context.Personas.Find(usuario.Id);
            d.Email = usuario.Email;
            d.Celular = usuario.Celular;
            d.Telefono = usuario.Telefono;
            Context.Personas.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Actualizacion Correcta!!!");
            return RedirectToAction("Index", "ConsultaRecibos");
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

            var callbackUrl = string.Concat(
                request.Scheme,
                "://",
                request.Host.ToUriComponent(),
                "/Identity/Account/ResetPassword?",
                "&code=",
                Uri.EscapeDataString(code));

            string sHTML = $"Para Poder Recuperar Su Contraseña <a href = '{HtmlEncoder.Default.Encode(callbackUrl)}'> Haga Click Aqui</a>.";
            sHTML = sHTML + "</br></br><b> Recuerde Ingresar una Password de al menos 8 caracteres, al menos una mayuscula, al menos una minuscula y al menos un numero</b> ";
            common.EnviarMail(persona.Email, "Ejercito Argentino - Contaduria General - Haberes 2.0 - Recuperacion de Contraseña", sHTML, "");
            AddPageAlerts(PageAlertType.Success, "Se Ha enviado un Mail de Recuperacion de Contrasena a la casilla: " + persona.Email);
            return RedirectToAction("Index", "ConsultaRecibos");
        }
    }
}