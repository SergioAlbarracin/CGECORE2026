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
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using System.Text.Encodings.Web;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;

namespace MicPersonas20.Controllers
{
    public class ConsultaRecibosController : BaseController
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<DAL.Data.User> _userManager;
        public ConsultaRecibosController(MicPersonas20Context context, SignInManager<DAL.Data.User> signInManager, UserManager<DAL.Data.User> userManager, IHttpContextAccessor httpContextAccessor) : base(context, signInManager)
        {
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var persona = _common.TraePersona();
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.Where(x => x.FechaPublicacionULH != null || persona.EsAdministrador==true || (persona.Perfil.NivelEjercito==true)).OrderByDescending(x => x.Periodo).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.LiquidacionesInicio = Context.LiquidacionesMensuales.Where(x => x.FechaPublicacionULH != null || persona.EsAdministrador == true).OrderByDescending(x => x.Periodo).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return View();
        }
        [ValidarPermisos]
        public IActionResult LegajosDataTable(int liquidacionId,Int64 Personaid)
        {
           var liquidacion = Context.LiquidacionesMensuales.Find(liquidacionId);
            var persona = _common.TraePersona();
            if (liquidacion.LiquidacionId == 0)
            {
                if (persona.EsAdministrador == true || persona.Perfil.NivelEjercito == true)
                {
                    var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacionId && x.Bloqueado==false && (Personaid==0 || x.Persona.Id==Personaid)).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new LegajosDTO { NOU = x.Persona.NOU.ToString(), Apellido = x.Persona.Apellido, Categoria = x.Categoria.CodigoCGE.ToString()+" - "+ x.Categoria.Abreviatura, Unidad = x.Unidad.Codigo.ToString() + " - " + x.Unidad.Abreviatura, DNI = x.Persona.DNI.ToString(), FechaIngreso = x.Persona.FechaIngreso, Id = x.Id, Nombres = x.Persona.Nombres });
                    return DataTable(personas);
                }
                else
                {
                    var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacionId && (x.Unidad.ULH.Id == persona.Unidad.ULH.Id || x.UnidadDestino.ULH.Id== persona.Unidad.ULH.Id)  && (Personaid == 0 || x.Persona.Id == Personaid)).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new LegajosDTO { NOU = x.Persona.NOU.ToString(), Apellido = x.Persona.Apellido, Categoria =x.Categoria.CodigoCGE.ToString()+" - "+ x.Categoria.Abreviatura, Unidad = x.Unidad.Codigo.ToString() + " - " + x.Unidad.Abreviatura, DNI = x.Persona.DNI.ToString(), FechaIngreso = x.Persona.FechaIngreso, Id = x.Id, Nombres = x.Persona.Nombres });
                    return DataTable(personas);
                }
            }
            else
            {
                HaberesService servicio = new HaberesService();
                if (persona.EsAdministrador == true || persona.Perfil.NivelEjercito == true)
                {
                    var personas = servicio.TraePersonas(liquidacion.LiquidacionId,"").OrderBy(x => x.Apellido).ThenBy(x => x.Nombres);
                    return DataTable(personas);
                }
                else
                {
                    var personas = servicio.TraePersonas(liquidacion.LiquidacionId, persona.Unidad.ULH.Codigo).OrderBy(x => x.Apellido).ThenBy(x => x.Nombres);
                    return DataTable(personas);
                }
            }
        }
        [ValidarPermisos]
        public ActionResult _VerRecibo(int Id, int liquidacionId, int liquidacionInicioId)
        {
            ViewBag.Id = Id;
            ViewBag.liquidacionId = liquidacionId;
            ViewBag.liquidacionInicioId = liquidacionInicioId;
            var recibo = new ReciboHaberes();
            return PartialView(recibo);
        }
        [ValidarPermisos]
        public ActionResult _TraeRecibo(int Id,int liquidacionId,int liquidacionInicioId)
        {
            byte[] Recibo ;
            var liquidacion = Context.LiquidacionesMensuales.Find(liquidacionId);
            var liquidacioniniocio = Context.LiquidacionesMensuales.Find(liquidacionInicioId);
            var persona = _common.TraePersona();
            string parametros = "";
            var recibo = new ReciboHaberes();
            var liquidacionpersona = Context.LiquidacionesPersonas.Find(Convert.ToInt64(Id));
            if (liquidacionInicioId==0)
            {
                if (liquidacion.LiquidacionId == 0)
                {
                    parametros = "&personaid=" + liquidacionpersona.Persona.Id;
                    parametros += "&id=" + Id.ToString();
                    parametros += "&periodoinicial=0";
                    parametros += "&periodofinal=0";
                    parametros += "&completo=1";
                    if (persona.Perfil.NivelEjercito==true)
                    {
                        parametros += "&Provisorio=0";
                    }
                    else
                    {
                        parametros += "&Provisorio=1";
                    }
                    if ((persona.Perfil.VerConId == true || Request.Cookies["IngresaComo"] == "SI") && liquidacionpersona.Liquidacion.FechaPublicacionDGAF != null)
                    {
                        parametros += "&conid=1";
                    }
                    Recibo = common.Reporting("RecibosHaberesPersonaULh", parametros, "PDF", Context);
                }
                else
                {
                    HaberesService servicio = new HaberesService();
                    parametros = "&leg_nou=" + servicio.TraePersonas(liquidacion.LiquidacionId, persona.Unidad.ULH.Codigo).FirstOrDefault(x => x.Id == Id).NOU.ToString();
                    parametros += "&liq_id=" + liquidacion.LiquidacionId.ToString();
                    Recibo=common.Reporting("RecibosHaberesPersonalULHLegacy", parametros, "PDF", Context);
                }
            }
            else
            {
                parametros = "&personaid=" + liquidacionpersona.Persona.Id;
                parametros += "&id=" + Id.ToString();
                parametros += "&periodoinicial="+liquidacioniniocio.Periodo.ToString();
                parametros += "&periodofinal="+liquidacionpersona.Liquidacion.Periodo.ToString();
                parametros += "&completo=1";
                parametros += "&SoloMensual=0";
                if (persona.Perfil.NivelEjercito == true)
                {
                    parametros += "&Provisorio=0";
                }
                else
                {
                    parametros += "&Provisorio=1";
                }
                if ((persona.Perfil.VerConId == true || Request.Cookies["IngresaComo"] == "SI") && liquidacionpersona.Liquidacion.FechaPublicacionDGAF != null)
                {
                    parametros += "&conid=1";
                }
                Recibo = common.Reporting("RecibosHaberesPersonaULh", parametros, "PDF", Context);
            }
            return new FileContentResult(Recibo, "application/pdf");
        }

        [ValidarPermisos]
        public ActionResult _VerReciboMensual(int Id, int liquidacionId, int liquidacionInicioId)
        {
            ViewBag.Id = Id;
            ViewBag.liquidacionId = liquidacionId;
            ViewBag.liquidacionInicioId = liquidacionInicioId;
            var recibo = new ReciboHaberes();
            return PartialView(recibo);
        }
        [ValidarPermisos]
        public ActionResult _TraeReciboMensual(int Id, int liquidacionId, int liquidacionInicioId)
        {
            byte[] Recibo;
            var liquidacion = Context.LiquidacionesMensuales.Find(liquidacionId);
            var liquidacioniniocio = Context.LiquidacionesMensuales.Find(liquidacionInicioId);
            var persona = _common.TraePersona();
            string parametros = "";
            var recibo = new ReciboHaberes();
            var liquidacionpersona = Context.LiquidacionesPersonas.Find(Convert.ToInt64(Id));
            if (liquidacionInicioId == 0)
            {
                if (liquidacion.LiquidacionId == 0)
                {
                    parametros = "&personaid=" + liquidacionpersona.Persona.Id;
                    parametros += "&id=" + Id.ToString();
                    parametros += "&periodoinicial=0";
                    parametros += "&periodofinal=0";
                    parametros += "&completo=1";
                    if (persona.Perfil.NivelEjercito == true)
                    {
                        parametros += "&Provisorio=0";
                    }
                    else
                    {
                        parametros += "&Provisorio=1";
                    }
                    parametros += "&SoloMensual=1";
                    if ((persona.Perfil.VerConId == true || Request.Cookies["IngresaComo"] == "SI") && liquidacionpersona.Liquidacion.FechaPublicacionDGAF != null)
                    {
                        parametros += "&conid=1";
                    }
                    Recibo = common.Reporting("RecibosHaberesPersonaULh", parametros, "PDF", Context);
                }
                else
                {
                    HaberesService servicio = new HaberesService();
                    parametros = "&leg_nou=" + servicio.TraePersonas(liquidacion.LiquidacionId, persona.Unidad.ULH.Codigo).FirstOrDefault(x => x.Id == Id).NOU.ToString();
                    parametros += "&liq_id=" + liquidacion.LiquidacionId.ToString();
                    Recibo = common.Reporting("RecibosHaberesPersonalULHLegacy", parametros, "PDF", Context);
                }
            }
            else
            {
                parametros = "&personaid=" + liquidacionpersona.Persona.Id;
                parametros += "&id=" + Id.ToString();
                parametros += "&periodoinicial=" + liquidacioniniocio.Periodo.ToString();
                parametros += "&periodofinal=" + liquidacionpersona.Liquidacion.Periodo.ToString();
                parametros += "&completo=1";
                parametros += "&SoloMensual=1";
                if (persona.Perfil.NivelEjercito == true)
                {
                    parametros += "&Provisorio=0";
                }
                else
                {
                    parametros += "&Provisorio=1";
                }
                if ((persona.Perfil.VerConId == true || Request.Cookies["IngresaComo"] == "SI") && liquidacionpersona.Liquidacion.FechaPublicacionDGAF != null)
                {
                    parametros += "&conid=1";
                }
                Recibo = common.Reporting("RecibosHaberesPersonaULh", parametros, "PDF", Context);
            }
            return new FileContentResult(Recibo, "application/pdf");
        }

        [ValidarPermisos]
        public ActionResult _Edit(long id)
        {
            var usuario = Context.LiquidacionesPersonas.Find(id).Persona;
            return PartialView(usuario);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Edit(Personas usuario)
        {
            var persona = _common.TraePersona();
            var d = Context.LiquidacionesPersonas.Find(usuario.Id).Persona;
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
            var persona = Context.LiquidacionesPersonas.Find(id).Persona;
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
        [ValidarPermisos]
        public ActionResult _BorraFoto(long id)
        {
            var persona = Context.LiquidacionesPersonas.Find(id).Persona;
            persona.Foto = null;
            Context.Personas.Update(persona);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Foto Borrada Con Exito !!!");
            return RedirectToAction("Index", "ConsultaRecibos");
        }
        [ValidarPermisos]
        public ActionResult _Borra2FA(long id)
        {
            var persona = Context.LiquidacionesPersonas.Find(id).Persona;
            persona.GoogleAutenticator = null;
            Context.Personas.Update(persona);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "2FA Resesetado Con Exito !!!");
            return RedirectToAction("Index", "ConsultaRecibos");
        }
        [ValidarPermisos]
        [HttpPost]
        public JsonResult BuscarPersonas(string Persona)
        {
            var persona = _common.TraePersona();
            int LiquidacionId = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.FechaPublicacionDGAF != null && x.Tipo.Principal==true).Id;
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
                var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id==LiquidacionId && (x.Unidad.ULH.Id == persona.Unidad.ULH.Id || persona.EsAdministrador == true || persona.Perfil.NivelEjercito == true) && x.Persona.FechaAltaProvisoria == null && x.Persona.Apellido.Contains(apellido) && x.Persona.Nombres.Contains(nombres)).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Persona.Apellido.Trim()}, {x.Persona.Nombres.Trim()}",
                    Value = x.Persona.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
            else
            {
                var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id==LiquidacionId && (x.Unidad.ULH.Id == persona.Unidad.ULH.Id || persona.EsAdministrador == true || persona.Perfil.NivelEjercito == true)  && x.Persona.FechaAltaProvisoria == null && x.Persona.DNI == DNI).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Persona.Apellido.Trim()}, {x.Persona.Nombres.Trim()}",
                    Value = x.Persona.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }
        [ValidarPermisos]
        public ActionResult _Renglones(int PersonaId, int LiquidacionId)
        {
            ViewBag.PersonalId = PersonaId;
            ViewBag.LiquidacionId = LiquidacionId;
            var liquidacion = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Id == PersonaId && x.Liquidacion.Id == LiquidacionId);
            ViewBag.DatosPersona = liquidacion.Persona.Categoria.CodigoCGE.ToString() + " - " + liquidacion.Persona.Categoria.Abreviatura + " - " + liquidacion.Persona.Apellido + ", " + liquidacion.Persona.Nombres + " - DNI: " + liquidacion.Persona.DNI.ToString() + " - NOU: " + liquidacion.Persona.NOU.ToString();
            return PartialView();
        }
        [ValidarPermisos]
        public ActionResult RenglonesIndividualDataTable(int PersonaId, int LiquidacionId)
        {
            var persona = _common.TraePersona();
            var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == PersonaId && x.Liquidacion.Id == LiquidacionId && x.Concepto.Signo <= 2 && (persona.Perfil.DiferenciaConceptosReciboAparte == false || x.Concepto.ReciboAparte == false)).OrderBy(x => x.Concepto.Codigo).ThenBy(x => x.Concepto.SubCodigo).Select(x => new LiquidacionesRenglonesDTO { Concepto = x.Concepto.Codigo.ToString().PadLeft(4, '0'), SubConcepto = x.Concepto.SubCodigo, Descripcion = x.Concepto.Nombre, Id = x.Id, Observaciones = x.Observaciones, Ingresos = ((x.Concepto.Haber == true) ? x.Importe : 0) * (x.Concepto.Signo == 1 ? 1 : -1), Egresos = ((x.Concepto.Debe == true) ? x.Importe : 0) * (x.Concepto.Signo == 2 ? 1 : -1), Orden = 0, Administrador = persona.EsAdministrador, Bloqueado = x.ImporteBloqueado }).ToList();
            var liquidacionpersona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Id == PersonaId && x.Liquidacion.Id == LiquidacionId);
            var conceptosreciboaparte = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == PersonaId && x.Liquidacion.Id == LiquidacionId && x.Concepto.Signo == 4);
            if (conceptosreciboaparte.Count() > 0)
            {
                if ((persona.Perfil.VerConId == true || Request.Cookies["IngresaComo"] == "SI") && liquidacionpersona.Liquidacion.FechaPublicacionDGAF != null)
                {
                    var renglon61 = renglones.FirstOrDefault(x => x.Concepto == "0061" && x.SubConcepto.Trim() == "");
                    if (renglon61 != null)
                    {
                        renglon61.Ingresos = renglon61.Ingresos + conceptosreciboaparte.Sum(x => x.Importe);
                    }
                    else
                    {
                        renglones.Add(new LiquidacionesRenglonesDTO { Concepto = "0061", SubConcepto = "", Descripcion = "SUPLEMENTO DE ZONA.", Ingresos = conceptosreciboaparte.Sum(x => x.Importe), Egresos = 0, Orden = 0, Administrador = persona.EsAdministrador });
                    }
                    renglones.Add(new LiquidacionesRenglonesDTO { Concepto = conceptosreciboaparte.FirstOrDefault().Concepto.DependeDe.Codigo.ToString().PadLeft(4, '0'), SubConcepto = conceptosreciboaparte.FirstOrDefault().Concepto.DependeDe.SubCodigo, Descripcion = conceptosreciboaparte.FirstOrDefault().Concepto.DependeDe.Abreviatura, Id = conceptosreciboaparte.FirstOrDefault().Id, Observaciones = conceptosreciboaparte.FirstOrDefault().Observaciones, Ingresos = 0, Egresos = conceptosreciboaparte.Sum(x => x.Importe), Orden = 0, Administrador = persona.EsAdministrador, Bloqueado = 0 });
                }
            }
            renglones.Add(new LiquidacionesRenglonesDTO { Orden = 2, SubConcepto = "", Descripcion = "Subtotales", Ingresos = renglones.Sum(x => x.Ingresos), Egresos = renglones.Sum(x => x.Egresos), Administrador = false });
            renglones.Add(new LiquidacionesRenglonesDTO { Orden = 3, SubConcepto = "", Descripcion = "Neto a Cobrar", Egresos = renglones.Where(x => x.Orden == 0).Sum(x => x.Ingresos) - renglones.Where(x => x.Orden == 0).Sum(x => x.Egresos), Administrador = false });
            return DataTable(renglones.OrderBy(x => x.Orden).ThenBy(x => x.Concepto).ThenBy(x => x.SubConcepto).ToList().AsQueryable());
        }
    }
}