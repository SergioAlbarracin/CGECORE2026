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
using Commons.Identity.Services;
using Microsoft.AspNetCore.Identity;
using System.Data;
using System.ServiceModel;
using PingeRecauda;
using MessagePack.Formatters;

namespace MicPersonas20.Controllers
{
    public class HomeController : BaseController
    {
        private IHostingEnvironment _env;
        private readonly UserService<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        public HomeController(SignInManager<User> signInManager, MicPersonas20Context context, IHostingEnvironment env, UserService<User> userManager) : base(context, env)
        {
            _signInManager = signInManager;
            _env = env;
            _userManager = userManager;
        }
        public async Task<IActionResult> Index(string UAT = null,string Token=null)
        {
            //int fila = 1;
            //BaseDataAccess db = new BaseDataAccess();
            //DataTable dtlp = db.GetDataTable("select lp.id from micpersonas20..LiquidacionesPersonas lp inner join MicPersonas20..categorias ca on lp.CategoriaId=ca.id inner join micpersonas20..unidades un on lp.UnidadId=un.id where ca.soldado=1 and un.ProvinciaId not in (1,2) and lp.LiquidacionId=5022 and not exists (select * from micpersonas20..liquidacionesrenglones r2 inner join micpersonas20..ConceptosHaberes co on r2.ConceptoId=co.id where lp.id=r2.PersonaId and co.signo=4)", null);
            //DataTable dtLiq = db.GetDataTable("select dni,cuil from personal_civil..importa_bloqueos order by cuil", null);
            //Int64 lpid = 0;
            //foreach (DataRow row in dtLiq.Rows)
            //{
            //    if (lpid == Convert.ToInt64(row["cuil"]))
            //    {
            //        var renglon = Context.LiquidacionesRenglones.FirstOrDefault(x => x.Id == Convert.ToInt64(row["dni"]));
            //        renglon.Persona= Context.LiquidacionesPersonas.Find(Convert.ToInt64(dtlp.Rows[fila]["id"]));
            //        fila = fila + 1;
            //        Context.LiquidacionesRenglones.Update(renglon);
            //    }
            //    else
            //    {
            //        lpid = Convert.ToInt64(row["cuil"]);
            //    }
            //}
            //Context.SaveChanges();
            //var personas = Context.Personas.Where(x => x.Whatsapp.Length == 7 && x.Celular.Length>7);
            //foreach (var pers in personas) 
            //{
            //    if (common.sin_simbolos(pers.Celular).Length>7)
            //    {
            //        pers.Whatsapp = common.Right(common.sin_simbolos(pers.Celular), 8);
            //    }
            //    Context.Personas.Update(pers);
            //}
            //Context.SaveChanges();
            var datos = Context.DatosBNA.FirstOrDefault();
            common _common = new common(Context, User);
            if (UAT != null)
            {
                MicPersonas20Service servicioEA = new MicPersonas20Service();
                var ValidaUAT = servicioEA.ValidaApiEA(UAT);
                if (ValidaUAT.status == 200)
                {
                    var persona20 = Context.Personas.Select(x=> new {Id=x.Id,DNI=x.DNI,FechaAltaProvisoria=x.FechaAltaProvisoria,Baja=x.Baja } ).FirstOrDefault(x => x.DNI == ValidaUAT.DNI && x.Baja == null && x.FechaAltaProvisoria == null);
                    if (persona20 == null)
                    {
                        persona20 = Context.Personas.Select(x => new {Id=x.Id, DNI = x.DNI, FechaAltaProvisoria = x.FechaAltaProvisoria, Baja = x.Baja }).FirstOrDefault(x => x.DNI == ValidaUAT.DNI && x.FechaAltaProvisoria == null);
                    }
                    var user = await _userManager.FindByEmailAsync(ValidaUAT.DNI.ToString());
                    var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var result2 = await _userManager.ResetPasswordAsync(user, code, persona20.Id.ToString());
                    var result = await _signInManager.PasswordSignInAsync(ValidaUAT.DNI.ToString(), persona20.Id.ToString(), false, lockoutOnFailure: true);
                }
            }
            var persona = Context.Personas.Select(x=>new {Id=x.Id,EsAdministrador=x.EsAdministrador,Categoria=x.Categoria,Unidad=x.Unidad,Nombres=x.Nombres,Apellido=x.Apellido }).FirstOrDefault(x=>x.Id==_common.TraePersona().Id);
            if (persona.Id > 0 && persona.Unidad != null)
            {
                string categoria = "";
                if (persona.Categoria != null)
                {
                    categoria = persona.Categoria.Nombre;
                }
                AddPageAlerts(PageAlertType.Success, $"Bienvenido {categoria} {persona.Nombres} {persona.Apellido} !");
                if (persona.EsAdministrador == true)
                {
                    LiquidaHaberesService servicio = new LiquidaHaberesService(Context);

                    if (servicio.CompruebaConexionDGP() == false)
                    {
                        AddPageAlerts(PageAlertType.Error, "Error API DGP!!!");
                    }
                    else
                    {
                        AddPageAlerts(PageAlertType.Success, "API DGP en Linea!!!");
                    }
                }
            }
            ViewBag.ConDatos = true;

            // mensajes

            var mensajes = Context.Avisos
                .FirstOrDefault(x => x.Baja == null && x.Vencimiento >= DateTime.Today
                    && x.SoloMensaje==false
                    && (x.Todos == true || Context.PerfilesPersonas.Any(y => y.Perfil.Id == x.Perfil.Id && y.Persona.Id == persona.Id))
                    && (!Context.AvisosVisto.Any(z => z.Aviso.Id == x.Id && z.Persona.Id == persona.Id) || x.Persiste == true)
                    && (x.TodosConceptos == true || Context.LiquidacionesRenglones.Count(z => z.Liquidacion.Id == x.Liquidacion.Id && z.Concepto.Id == x.Concepto.Id && z.Persona.Persona.Id == persona.Id && z.Importe >= x.ImporteDesde && z.Importe <= x.ImporteHasta) > 0));

            if (mensajes != null)
            {
                ViewBag.Texto = mensajes.Texto;
                ViewBag.Titulo = mensajes.Titulo;
                switch (mensajes.Fondo.Id)
                {
                    case 3:
                        ViewBag.Color = Commons.TagHelpers.UiColor.Danger;
                        break;
                    case 2:
                        ViewBag.Color = Commons.TagHelpers.UiColor.Success;
                        break;
                    case 6:
                        ViewBag.Color = Commons.TagHelpers.UiColor.Default;
                        break;
                    case 7:
                        ViewBag.Color = Commons.TagHelpers.UiColor.Info;
                        break;
                    case 1:
                        ViewBag.Color = Commons.TagHelpers.UiColor.Primary;
                        break;
                    case 4:
                        ViewBag.Color = Commons.TagHelpers.UiColor.Warning;
                        break;
                    case 5:
                        ViewBag.Color = Commons.TagHelpers.UiColor.None;
                        break;
                }
                ViewBag.Id = mensajes.Id.ToString();
                if (mensajes.Persiste == false)
                {
                    AvisosVisto visto = new AvisosVisto();
                    visto.Persona = Context.Personas.Find( persona.Id);
                    visto.Fecha = DateTime.Now;
                    visto.Aviso = mensajes;
                    Context.AvisosVisto.Add(visto);
                    Context.SaveChanges();
                }
            }
            var perfil = Context.PerfilesPersonas.FirstOrDefault(x => x.Persona.Id == persona.Id && x.Perfil.Sistema.Id==1);
            if (perfil==null)
            {
                PerfilesPersonas perfilnuevo = new PerfilesPersonas();
                perfilnuevo.Persona = Context.Personas.Find( persona.Id);
                perfilnuevo.Perfil = Context.Perfiles.Find(2);
                Context.PerfilesPersonas.Add(perfilnuevo);
                Context.SaveChanges();
                perfil = Context.PerfilesPersonas.FirstOrDefault(x => x.Persona.Id == persona.Id && x.Perfil.Sistema.Id == 1);
            }
            if (perfil.Perfil.MenuULH == true)
            {
                var novedades = Context.PersonasEventos.OrderBy(x => x.Rechazado).Where(x => x.Rechazado != null && x.AvisadoULH == null && x.Persona.Unidad.ULH.Id==persona.Unidad.ULH.Id);
                foreach (var novedad in novedades)
                {
                    AddPageAlerts(PageAlertType.Error, "Novedad Rechazada: " + novedad.Persona.Apellido + ", " + novedad.Persona.Nombres + " - DNI: " + novedad.Persona.DNI.ToString() + " - Evento: " + novedad.Descripcion + " - Motivo Rechazo: " + novedad.MotivoRechazo);
                    novedad.AvisadoULH = DateTime.Now;
                    Context.PersonasEventos.Update(novedad);
                }
                var aprobados = Context.PersonasEventos.OrderBy(x => x.Rechazado).Where(x => x.Aprobado != null && x.AvisadoULH == null && x.Persona.Unidad.ULH.Id == persona.Unidad.ULH.Id);
                foreach (var novedad in aprobados)
                {
                    AddPageAlerts(PageAlertType.Success, "Novedad Aprobada: " + novedad.Persona.Apellido + ", " + novedad.Persona.Nombres + " - DNI: " + novedad.Persona.DNI.ToString() + " - Evento: " + novedad.Descripcion);
                    novedad.AvisadoULH = DateTime.Now;
                    Context.PersonasEventos.Update(novedad);
                }
                Context.SaveChanges();
            }
            var eventos = Context.EventosCalendario.Where(x => x.Modulo.Id == 4 && x.Fecha > DateTime.Today.AddDays(-30)).OrderBy(x => x.Fecha);
            if (eventos.Count() > 0)
            {
                string listaeventos = "";
                foreach (var evento in eventos)
                {
                    if (_common.TraePersona().Perfil.CGE==true || evento.EventoSoloCGE==false || _common.TraePersona().EsAdministrador==true)
                    {
                        listaeventos = listaeventos + "{title: '" + evento.Descripcion + "',start: '" + evento.Fecha.ToString("yyyy-MM-dd") + "',color: '" + evento.Color.ColorBack + "',textColor: '" + evento.Color.ColorFont + "'},";
                    }
                }
                if (listaeventos!="")
                {
                    ViewBag.Eventos = listaeventos.Substring(0, listaeventos.Length - 1);
                }
            }
            //common.EnviarWhatsapp("5491162020310", "prueba");
            //var entidades = Context.Prestamos.Where(x => x.Anulado == null && x.CuotasAprobadas > 1).Select(x => new { EntidadId=x.Entidad.Id }).Distinct();
            //foreach(var entidad in entidades)
            //{
            //    var prestamo = Context.Prestamos.OrderByDescending(x => x.Id).FirstOrDefault(x => x.Entidad.Id == entidad.EntidadId && x.CuotasAprobadas>1 && x.Anulado==null);
            //    var tasa1 = common.CalculaCFT(Convert.ToDouble(prestamo.MontoAprobado), prestamo.CuotasAprobadas, Convert.ToDouble(prestamo.MontoCuota));
            //    string texto =(prestamo.Entidad.Nombre + " ; " + tasa1.ToString());
            //}
            //common.EnviarMail();

            //var coneccion = common.abreodbc("c:/temp");
            //var tablaquiebra = common.leeodbc("SELECT a.nou from [legcon-h] as b inner JOIN [legmae-h] as a ON a.cuil01=b.cuil01 where b.codcon between 1200 AND 1250 AND b.fecdde<=date() AND (b.fechta is null OR b.fechta>date())", coneccion);
            //foreach (DataRow renglon in tablaquiebra.Rows)
            //{
            //    var personaquiebra = Context.Personas.FirstOrDefault(x => x.NOU == Convert.ToInt32(renglon["nou"]));
            //    if (personaquiebra != null)
            //    {
            //        personaquiebra.Quiebra = true;
            //        Context.Personas.Update(personaquiebra);
            //    }
            //}
            //var tablasituacion = common.leeodbc("SELECT a.nou from [legcon-h] as b inner JOIN [legmae-h] as a ON a.cuil01=b.cuil01 where b.codcon=90 AND b.fecdde<=date() AND (b.fechta is null OR b.fechta>date())", coneccion);
            //foreach (DataRow renglon in tablasituacion.Rows)
            //{
            //    var personasituacion = Context.Personas.FirstOrDefault(x => x.NOU == Convert.ToInt32(renglon["nou"]));
            //    if (personasituacion != null)
            //    {
            //        personasituacion.SituacionEspecial = true;
            //        Context.Personas.Update(personasituacion);
            //    }
            //}
            //Context.SaveChanges();
            //var tabla = common.leeodbc("select motbaj,nou,fecbaj,reabaj from [legmae-h] where year(fecbaj)>="+(DateTime.Today.Year-1).ToString()+ " or year(reabaj)>=" + (DateTime.Today.Year - 1).ToString() , coneccion);
            //foreach (DataRow renglon in tabla.Rows)
            //{
            //    var personabaja = Context.Personas.FirstOrDefault(x => x.NOU == Convert.ToInt32(renglon["nou"]) && x.Baja == null);
            //    if (personabaja != null)
            //    {
            //        personabaja.Baja = Convert.ToDateTime(renglon["fecbaj"]);
            //        personabaja.BajaReal = Convert.ToDateTime(renglon["reabaj"]);
            //        personabaja.TipoBaja = Context.TiposBajas.Find(Convert.ToInt32(renglon["motbaj"]));
            //        Context.Personas.Update(personabaja);
            //    }
            //}
            //Context.SaveChanges();
            //    common.EnviarMailCiber();



            //var personas = Context.Personas.Where(x => x.DNI== 41911869).ToList();
            //Negocio negocio = new Negocio();
            //var renglones = negocio.MultiplesDisponibles(personas, Context, 0, 50000000);

            //BaseDataAccess db = new BaseDataAccess();
            //string sql = "";
            //sql += "select leg_nro_legajo,leg_mob_id,leg_fec_baja from personal_civil..legajos_cabecera where leg_nro_legajo is not null and (leg_fec_baja is null or year(leg_fec_baja)>year(getdate())-1)";
            //DataTable tablaciviles = db.GetDataTable(sql, null);
            //foreach (DataRow renglon in tablaciviles.Rows)
            //{
            //    var personabaja = Context.Personas.FirstOrDefault(x => x.NOU == Convert.ToInt32(renglon["leg_nro_legajo"]));
            //    if (personabaja != null)
            //    {
            //        if (renglon["leg_fec_baja"] == DBNull.Value)
            //        {
            //            if (personabaja.Baja != null)
            //            {
            //                personabaja.Baja = null;
            //                personabaja.BajaReal = null;
            //                personabaja.TipoBaja = null;
            //                Context.Personas.Update(personabaja);
            //            }
            //        }
            //        else
            //        {
            //            if (personabaja.Baja == null)
            //            {
            //                personabaja.Baja = Convert.ToDateTime(renglon["leg_fec_baja"]);
            //                personabaja.BajaReal = Convert.ToDateTime(renglon["leg_fec_baja"]);
            //                personabaja.TipoBaja = Context.TiposBajas.Find(Convert.ToInt32(renglon["leg_mob_id"]));
            //                Context.Personas.Update(personabaja);
            //                if (Context.Prestamos.Count(x => x.Persona.Id == personabaja.Id && x.Entidad.Id == 3) > 0)
            //                {
            //                    common.EnviarMail("cobranza.amma@gmail.com", "Persona de Baja", "Causante: DNI " + personabaja.DNI.ToString() + " - " + personabaja.Apellido + ", " + personabaja.Nombres + " - Fecha: " + Convert.ToDateTime(personabaja.Baja).ToString("dd/MM/yyyy"), "");
            //                }
            //            }
            //        }
            //    }
            //}
            //BaseDataAccess db = new BaseDataAccess();
            //string sql = "";
            //sql += "select * from (select personaid,max(id) as id,count(*) as cantidad from micpersonas20..LiquidacionesRenglones where liquidacionid=435 and conceptoid=866 group by personaid ) as x where cantidad>1 order by 3 desc";
            //var tabla = db.GetDataTable(sql,null);
            //foreach(DataRow dr in tabla.Rows)
            //{
            //    var renglon = Context.LiquidacionesRenglones.Find(Convert.ToInt64(dr["id"]));
            //    var personaid = Context.LiquidacionesPersonas.OrderByDescending(x => x.Disponible).FirstOrDefault(x => x.Liquidacion.Id==435 && x.Unidad.Provincia.Id > 2 && Context.LiquidacionesRenglones.Count(z => z.Persona.Id == x.Id && (z.Concepto.Id == 865 || z.Concepto.Id == 866)) == 0);
            //    if (personaid!=null)
            //    {
            //        renglon.Persona = personaid;
            //        Context.LiquidacionesRenglones.Update(renglon);
            //        Context.SaveChanges();
            //    }
            //}
            //            EnviaWPAutorizacionesVencidas();
            ViewBag.EsAdministrador = _common.TraePersona().EsAdministrador;
            return View();
        }
        private void EnviaWPAutorizacionesVencidas()
        {
            var ulhs = Context.ULH.Where(x => x.Whatsapp1 != null && x.Whatsapp2 != null);
            var datos = Context.DatosBNA.FirstOrDefault();
            foreach (var ulh in ulhs)
            {
                var envios = Context.Prestamos.Where(x => x.Anulado == null && x.EstadoActual.Id == 3 && x.FechaHoraSolicitaAutorizacionULH != null && Convert.ToDateTime(x.FechaHoraSolicitaAutorizacionULH).AddHours(24) < DateTime.Now);
                if (envios.Count() > 0)
                {
                    string texto = "Ud. Adeuda la autorizacion de los siguientes certificados de haberes: ";
                    foreach (var envio in envios)
                    {
                        texto = texto + envio.Persona.DNI.ToString() + " - " + envio.Persona.Apellido + ", " + envio.Persona.Nombres + ", ";
                    }
                    common.EnviaWhatsApp(ulh.Whatsapp1, datos.LineaWP, datos.TokenWP, texto, null, null, "", null);
                    common.EnviaWhatsApp(ulh.Whatsapp2, datos.LineaWP, datos.TokenWP, texto, null, null, "", null);
                }
            }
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
        [HttpPost]
        public async Task<IActionResult> _IngresaComo(Int64 PersonaId)
        {
            var personaanterior = Context.Personas.FirstOrDefault(x=>x.DNI== Convert.ToInt64( User.Identity.Name));
            Response.Cookies.Delete("IngresaComo");
            if (personaanterior.Perfil.VerConId == true)
            {
                Response.Cookies.Append("IngresaComo", "SI");
            }
            var persona = Context.Personas.Find(PersonaId);
            if (persona != null)
            {
                if (persona.Password==null)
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
                else
                {
                    var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var result2 = await _userManager.ResetPasswordAsync(user, code, persona.Password);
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
        public IActionResult _VerAviso(int Id)
        {
            var aviso = Context.Avisos.Find(Id);
            return PartialView(aviso);
        }
        public IActionResult _DescargaArchivo1(int Id)
        {
            var avisovisto = Context.Avisos.Find(Id);
            return File(avisovisto.Archivo1, "application/pdf", avisovisto.NombreArchivo1);
        }
        public IActionResult _DescargaArchivo2(int Id)
        {
            var avisovisto = Context.Avisos.Find(Id);
            return File(avisovisto.Archivo2, "application/pdf",avisovisto.NombreArchivo2);
        }
        public IActionResult _IngresaComo()
        {
            return PartialView();
        }


        [HttpPost]
        public JsonResult BuscarPersonas(string Persona)
        {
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
                var personas = Context.Personas.Where(x => (x.Baja==null || Context.Personas.Count(z=>z.DNI==x.DNI)==1) && x.FechaAltaProvisoria==null && x.Apellido.Contains(apellido) && x.Nombres.Contains(nombres)).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()}",
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
            else
            {
                var personas = Context.Personas.Where(x => (x.Baja==null || Context.Personas.Count(z=>z.DNI==x.DNI)==1) && x.FechaAltaProvisoria == null && x.DNI == DNI).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()}",
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }
    }
}