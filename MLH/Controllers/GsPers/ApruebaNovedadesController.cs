using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System.IO;
using OfficeOpenXml;

namespace MicPersonas20.Controllers
{
    public class ApruebaNovedadesController : BaseController
    {
        public ApruebaNovedadesController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.Where(x=>x.Tipo.GestionCCD==false).OrderByDescending(x => x.Periodo).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Unidades = Context.ULH.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre, Value = g.Id.ToString() });
            int UnidadId = 0;
            int EstadoId = 0;
            if (Request.Cookies["UnidadId"] == null)
            {
                Response.Cookies.Append("UnidadId", "0");
                Response.Cookies.Append("EstadoId", "0");
                Response.Cookies.Append("LiquidacionId", "0");
            }
            else
            {
                UnidadId = Convert.ToInt32(Request.Cookies["UnidadId"]);
                EstadoId = Convert.ToInt32(Request.Cookies["EstadoId"]);
            }
            var unidad = Context.ULH.Find(UnidadId);
            if (unidad!=null)
            {
                ViewBag.UnidadId = UnidadId;
                ViewBag.UnidadNombre = unidad.Codigo+" - "+ unidad.Nombre;
            }
            switch(EstadoId)
            {
                case 1:
                    ViewBag.EstadoNombre = "Ver Solo Pendientes";
                    break;
                case 2:
                    ViewBag.EstadoNombre = "Ver Solo Aprobadas";
                    break;
                case 3:
                    ViewBag.EstadoNombre = "Ver Solo Rechazadas";
                    break;
                case 4:
                    ViewBag.EstadoNombre = "Ver Todas";
                    break;
            }
            ViewBag.EstadoId = EstadoId;
            var persona = _common.TraePersona();
            ViewBag.Administrador = persona.EsAdministrador;
            return View();
        }
        [ValidarPermisos]
        public IActionResult ApruebaNovedadesDataTable(int EstadoId, int UnidadId, int LiquidacionId)
        {
            var persona = _common.TraePersona();
            var novedades = Context.PersonasEventos.Where(x => x.Autorizable == true && x.Descripcion != null && x.FechaBaja == null && (EstadoId == 4 || (EstadoId == 1 && x.Aprobado == null && x.Rechazado == null) || (EstadoId == 5 && (x.Aprobado != null || (x.Rechazado == null && x.Aprobado == null))) || (EstadoId == 2 && x.Aprobado != null) || (EstadoId == 3 && x.Rechazado != null && x.Aprobado == null)) && (UnidadId == 0 || x.Persona.Unidad.ULH.Id == UnidadId) && (LiquidacionId == 0 || x.Liquidacion.Id == LiquidacionId))
                    .Select(x => new PersonasConceptosDTO
                    {
                        NOU = x.Persona.NOU.ToString(),
                        Apellido = x.Persona.Apellido,
                        Concepto = x.Descripcion,
                        Categoria = x.Persona.Categoria.Abreviatura,
                        FechaCarga = x.FechaHora,
                        UsuarioCarga = x.Usuario.Apellido + ", " + x.Usuario.Nombres,
                        DNI = x.Persona.DNI.ToString(),
                        Id = x.Id,
                        Nombres = x.Persona.Nombres,
                        Unidad = x.Persona.Unidad.Codigo + " - " + x.Persona.Unidad.Abreviatura,
                        Estado = x.FechaBaja==null?((x.Aprobado == null && x.Rechazado == null) ? "Sin Evaluar" : (x.Aprobado != null && (x.Rechazado==null || x.Aprobado>x.Rechazado)) ? "Autorizado" : "Rechazado " + (x.MotivoRechazo == null ? "" : x.MotivoRechazo)):"Anulada",
                        EstadoId = x.FechaBaja==null?( (x.Aprobado == null && x.Rechazado == null) ? 1 : (x.Aprobado != null && (x.Rechazado==null || x.Aprobado>x.Rechazado)) ? 2 : 3):3,
                        DesdeOrigen = x.ConceptoNuevo.DesdeOrigen == null || x.ConceptoNuevo.Conceptos.SubCodigo != "T" ? "" : Convert.ToDateTime(x.ConceptoNuevo.DesdeOrigen).ToString("dd/MM/yyyy"),
                        HastaOrigen = (x.ConceptoNuevo.HastaOrigen == null || x.ConceptoNuevo.Conceptos.SubCodigo != "T") ? "" : Convert.ToDateTime(x.ConceptoNuevo.HastaOrigen).ToString("dd/MM/yyyy"),
                        ConBinario = (x.ConceptoNuevo.DocumentacionRespaldatoria == null && x.FamiliarNuevo.Documentacion == null) ? false : true,
                        Desde = Convert.ToDateTime(x.ConceptoNuevo.Desde).ToString("dd/MM/yyyy"),
                        Hasta = Convert.ToDateTime(x.ConceptoNuevo.Hasta).ToString("dd/MM/yyyy"),
                        Masiva = (x.ConceptoNuevo.CargaMasiva == null && x.Tipo.Id != 10 && x.Tipo.Id != 11) ? false : true,
                        Codigo = x.ConceptoNuevo.Conceptos.Codigo.ToString(),
                        SubCodigo = x.ConceptoNuevo.Conceptos.SubCodigo,
                        Valor = x.ConceptoNuevo == null ? "" : x.ConceptoNuevo.Valor.ToString("c2"),
                        SubTotal = x.ConceptoNuevo == null ? "" : Convert.ToDecimal((x.ConceptoNuevo.Valor * (common.DiferenciaEnMeses(Convert.ToDateTime(x.ConceptoNuevo.DesdeOrigen), Convert.ToDateTime(x.ConceptoNuevo.HastaOrigen)) + 1))).ToString("c2")
                    });

            Response.Cookies.Append("LiquidacionId",LiquidacionId.ToString());
            Response.Cookies.Append("UnidadId", UnidadId.ToString());
            Response.Cookies.Append("EstadoId", EstadoId.ToString());
            return DataTable(novedades);
        }
        [ValidarPermisos]
        public IActionResult _DocumentosRespaldatorios(int Id)
        {
            ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _Familiares(int Id)
        {
            var persona = Context.PersonasEventos.Find(Id).Persona;
            var Personaactualiza = Context.PersonasEventos.Find(Id).Persona;
            if (persona.EsAdministrador || persona.Perfil.NivelEjercito == true || persona.Categoria.Escalafon.Militar == false)
            {
                ViewBag.CGE = true;
            }
            else
            {
                ViewBag.CGE = false;
            }
            if (Personaactualiza.Categoria.Escalafon.Militar == true)
            {
                ViewBag.Militar = true;
                LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
                if (servicio.ActualizaFamiliares(Personaactualiza) == false)
                {
                    AddPageAlerts(PageAlertType.Error, "Error API DGP!!!");
                }
                else
                {
                    AddPageAlerts(PageAlertType.Success, "Familiares Actualizados desde API DGP Correctamente!!!");
                }
                var familiaresccd = Context.Familiares.Where(x => x.Persona.Id == Personaactualiza.Id && x.FechaBaja == null && x.Convive == true);
                int cantidadanterior = Personaactualiza.CantidadPersonasCCD;
                Personaactualiza.CantidadPersonasCCD = 1;
                foreach (var familiarccd in familiaresccd)
                {
                    if (familiarccd.ConEmbargo == false)
                    {
                        if (familiarccd.Discapacidad == true)
                        {
                            Personaactualiza.CantidadPersonasCCD = Personaactualiza.CantidadPersonasCCD + 1;
                        }
                        else if (familiarccd.Parentesco.Hijo == true && common.Edad(Convert.ToDateTime(familiarccd.FechaNacimiento)) < 21)
                        {
                            Personaactualiza.CantidadPersonasCCD = Personaactualiza.CantidadPersonasCCD + 1;
                        }
                        else if (familiarccd.Parentesco.Hijo == true && common.Edad(Convert.ToDateTime(familiarccd.FechaNacimiento)) < 26 && (familiarccd.NielEscolaridad.Id == 4 || familiarccd.NielEscolaridad.Id == 5))
                        {
                            Personaactualiza.CantidadPersonasCCD = Personaactualiza.CantidadPersonasCCD + 1;
                        }
                        else if (familiarccd.Parentesco.Esposa == true || familiarccd.Parentesco.Padre == true)
                        {
                            Personaactualiza.CantidadPersonasCCD = Personaactualiza.CantidadPersonasCCD + 1;
                        }
                    }
                }
                if (cantidadanterior != Personaactualiza.CantidadPersonasCCD)
                {
                    Context.Personas.Update(Personaactualiza);
                    Context.SaveChanges();
                }
            }
            else
            {
                ViewBag.Militar = false;
            }
            var familiares = Context.Familiares.Where(x => x.Persona.Id == Personaactualiza.Id && x.FechaBaja == null).OrderBy(x => x.Apellido).ThenBy(x => x.Nombres).ToList();
            ViewBag.PersonaId = Id;
            ViewBag.PersonaModifica = Personaactualiza.Apellido + ", " + Personaactualiza.Nombres;
            return PartialView(familiares);
        }
        [ValidarPermisos]
        public IActionResult _Conceptos(int Id)
        {
            var Persona = Context.PersonasEventos.Find(Id).Persona;
            var conceptos = Context.PersonasConceptos.Where(x => x.Persona.Id == Persona.Id && x.FechaBaja == null).OrderByDescending(x => x.Conceptos.Debe).ThenBy(x => x.Conceptos.Codigo).ToList();
            ViewBag.PersonaId = Id;
            ViewBag.Persona = Persona.Apellido + ", " + Persona.Nombres;
            return PartialView(conceptos);
        }
        [ValidarPermisos]
        public IActionResult _ConceptosFecha(int Id)
        {
            var Persona = Context.PersonasEventos.Find(Id).Persona;
            var conceptos = Context.PersonasConceptos.Where(x => x.Persona.Id == Persona.Id && x.FechaBaja == null).OrderByDescending(x => x.Desde).ThenBy(x => x.Conceptos.Codigo).ToList();
            ViewBag.PersonaId = Id;
            ViewBag.Persona = Persona.Apellido + ", " + Persona.Nombres;
            return PartialView(conceptos);
        }
        [ValidarPermisos]
        public IActionResult _Eventos(int Id)
        {
            var Persona = Context.PersonasEventos.Find(Id).Persona;
            var eventos = Context.PersonasEventos.Where(x => x.Persona.Id == Persona.Id && x.FechaBaja == null).OrderByDescending(x => x.FechaHora).Select(x => new PersonasEventosDTO { Aprobador = x.Aprobado == null ? "" : (x.UsuarioAprobador.Apellido + ", " + x.UsuarioAprobador.Nombres), Descripcion = x.Descripcion, Estado = x.Estado(), FechaHora = x.FechaHora.ToString("dd/MM/yyyy HH:mm"), Id = x.Id, Solicitante = x.Usuario.Apellido + ", " + x.Usuario.Nombres, Tipo = x.Tipo.Nombre, ConDocumento = x.DocumentoRespaldatorio == null ? false : true }).ToList();
            ViewBag.PersonaId = Persona.Id;
            ViewBag.Persona = Persona.Apellido + ", " + Persona.Nombres;
            return PartialView(eventos);
        }
        [ValidarPermisos]
        public ActionResult VerDocumento(int Id)
        {
            if (Context.PersonasEventos.Find(Id).ConceptoNuevo!=null)
            {
                return new FileContentResult(Context.PersonasEventos.Find(Id).ConceptoNuevo.DocumentacionRespaldatoria, "application/pdf");
            }
            else if (Context.PersonasEventos.Find(Id).FamiliarNuevo!=null)
            {
                return new FileContentResult(Context.PersonasEventos.Find(Id).FamiliarNuevo.Documentacion, "application/pdf");
            }
            return null;
        }
        [ValidarPermisos]
        public ActionResult _Edit(int Id)
        {
            var concepto = Context.PersonasEventos.Find(Id);
            var usuario = Context.Personas.Find(concepto.Persona.Id);
            var persona = _common.TraePersona();
            if (persona.EsAdministrador == true || persona.Perfil.NivelEjercito == true)
            {
                ViewBag.Unidades = Context.Unidades.Where(x => x.Codigo != null).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre, Value = g.Id.ToString() });
            }
            else
            {
                ViewBag.Unidades = Context.Unidades.Where(x => x.ULH.Id == persona.Unidad.ULH.Id).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre, Value = g.Id.ToString() });
            }
            ViewBag.Dependencias = Context.DependenciasULH.Where(x => x.ULH.Id == persona.Unidad.ULH.Id).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Categorias = Context.Categorias.OrderBy(x => x.Abreviatura).Select(g => new SelectListItem() { Text = g.CodigoCGE.ToString() + " - " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.SucursalesBNA = Context.SucursalesBNA.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + " - " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.Sexos = Context.TiposSexo.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.EstadosCiviles = Context.TiposEstadosCiviles.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.TiposDocumento = Context.TiposDocumento.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.TiposDocenteCargo = Context.TiposDocentesCargo.OrderBy(x => x.Nombre + " - " + x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            if (usuario.Baja != null)
            {
                ViewBag.TiposBaja = Context.TiposBajas.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            }
            ViewBag.TiposDocente = Context.TiposDocentes.OrderBy(x => x.Codigo.ToString() + " - " + x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Armas = Context.ArmasEspecialidades.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.TiposAFIP = Context.CondicionesAFIP.OrderBy(x => x.Nombre + " - " + x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Plantas = Context.TiposPlantas.Where(x => x.Elegible == true).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(usuario);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Edit(Personas usuario)
        {
            var persona = _common.TraePersona();
            var concepto = Context.PersonasEventos.Find(Convert.ToInt32(usuario.Id));
            var d = Context.Personas.Find(concepto.Persona.Id);
            d.FechaUltimoAscenso = usuario.FechaUltimoAscenso;
            d.Apellido = usuario.Apellido;
            d.DNI = usuario.DNI;
            d.Nombres = usuario.Nombres;
            d.Unidad = Context.Unidades.Find(usuario.Unidad.Id);
            d.Baja = usuario.Baja;
            d.BajaReal = usuario.BajaReal;
            d.PorcentajeZonaEspecifico = usuario.PorcentajeZonaEspecifico;
            d.CantidadPersonasCCD = usuario.CantidadPersonasCCD;
            var categoria = Context.Categorias.Find(usuario.Categoria.Id);
            d.DocenteJubilado = usuario.DocenteJubilado;
            if (d.ArmaEspecialidad != null || usuario.ArmaEspecialidad != null)
            {
                if (d.ArmaEspecialidad == null && usuario.ArmaEspecialidad != null)
                {
                    d.ArmaEspecialidad = Context.ArmasEspecialidades.Find(usuario.ArmaEspecialidad.Id);
                }
            }
            if (d.Planta != null || usuario.Planta != null)
            {
                if (d.Planta == null && usuario.Planta != null)
                {
                    d.Planta = Context.TiposPlantas.Find(usuario.Planta.Id);
                }
            }
            d.Planta = Context.TiposPlantas.Find(usuario.Planta.Id);
            if (d.Baja!=usuario.Baja)
            {
                if (Context.Prestamos.Count(x => x.Persona.Id == d.Id && x.Entidad.Id == 3) > 0)
                {
                    if (usuario.Baja != null)
                    {
                        common.EnviarMail("cobranza.amma@gmail.com", "Persona de Baja", "Causante: DNI " + d.DNI.ToString() + " - " + d.Apellido + ", " + d.Nombres + " - Fecha: " + Convert.ToDateTime(usuario.Baja).ToString("dd/MM/yyyy"), "");
                    }
                    else
                    {
                        common.EnviarMail("cobranza.amma@gmail.com", "Persona de Alta", "Causante: DNI " + d.DNI.ToString() + " - " + d.Apellido + ", " + d.Nombres, "");
                    }
                }
            }
            if (d.Baja != null)
            {
                if (usuario.TipoBaja != null)
                {
                    d.TipoBaja = Context.TiposBajas.Find(usuario.TipoBaja.Id);
                }
            }
            d.Categoria = Context.Categorias.Find(usuario.Categoria.Id);
            d.UsuarioActualizador = persona;
            d.FechaHoraActualizacion = DateTime.Now;
            if (categoria.Escalafon.Docente == true)
            {
                if (usuario.TipoDocenteCargo != null)
                {
                    d.TipoDocenteCargo = Context.TiposDocentesCargo.Find(usuario.TipoDocenteCargo.Id);
                    if (usuario.TipoDocenteCargo.Id == 2 && usuario.CantidadHorasDocente == 0)
                    {
                        return BadRequest("Debe Completar Las Horas Catedra Docente!!!");
                    }
                    if (usuario.TipoDocenteCargo.Id == 1)
                    {
                        usuario.CantidadHorasDocente = 0;
                    }
                }
                else
                {
                    usuario.TipoDocenteCargo = Context.TiposDocentesCargo.Find(1);
                }
            }
            if (Context.Categorias.Find(usuario.Categoria.Id).Escalafon.Docente == true)
            {
                int horas = Context.Personas.Where(x => x.Baja == null && x.DNI == usuario.DNI && x.Id != usuario.Id).Sum(x => x.CantidadHorasDocente);
                if (horas + usuario.CantidadHorasDocente > 48)
                {
                    return BadRequest("Supera las 48 Horas Docentes (" + (horas + usuario.CantidadHorasDocente).ToString() + ")!!!");
                }
            }
            if (usuario.TipoDocente!=null)
            {
                d.TipoDocente = Context.TiposDocentes.Find(usuario.TipoDocente.Id);
            }
            d.NumeroResolucionBaja = usuario.NumeroResolucionBaja;
            d.Dependencia = Context.DependenciasULH.Find(usuario.Dependencia.Id);
            d.EstadoCivil = Context.TiposEstadosCiviles.Find(usuario.EstadoCivil.Id);
            d.Sexo = Context.TiposSexo.Find(usuario.Sexo.Id);
            d.SucursalBNA = Context.SucursalesBNA.Find(usuario.SucursalBNA.Id);
            d.NumeroTarjetaDebito = usuario.NumeroTarjetaDebito;
            d.CuentaBNA = usuario.CuentaBNA;
            d.CBU = usuario.CBU;
            d.Cuil = usuario.Cuil;
            d.NOU = usuario.NOU;
            d.AnosExtras = usuario.AnosExtras;
            d.MesesExtras = usuario.MesesExtras;
            d.TipoDocumento = Context.TiposDocumento.Find(usuario.TipoDocumento.Id);
            d.FechaNacimiento = usuario.FechaNacimiento;
            d.FechaIngreso = usuario.FechaIngreso;
            d.NumerosFichaSeguros = usuario.NumerosFichaSeguros;
            d.PorcentajeLiquidacion = usuario.PorcentajeLiquidacion;
            d.CantidadHorasDocente = usuario.CantidadHorasDocente;
            d.SituacionEspecial = usuario.SituacionEspecial;
            Context.Personas.Update(d);
            Context.SaveChanges();
            return RedirectToAction("Index", "ApruebaNovedades");
        }

        [ValidarPermisos]
        public IActionResult _AprobarNovedad(int Id)
        {
            var persona = _common.TraePersona();
            var novedad = Context.PersonasEventos.Find(Id);
            novedad.UsuarioAprobador = persona;
            novedad.Aprobado = DateTime.Now;
            novedad.Rechazado = null;
            Context.PersonasEventos.Update(novedad);
            if (novedad.ConceptoNuevo!=null)
            {
                var concepto = Context.PersonasConceptos.Find(novedad.ConceptoNuevo.Id);
                concepto.UsuarioAutorizador = persona;
                concepto.Autorizado = novedad.Aprobado;
                concepto.Rechazado = null;
                Context.PersonasConceptos.Update(concepto);
            }
            Context.SaveChanges();
            //if (novedad.Persona.Unidad.ULH.eMail != null && novedad.Persona.Unidad.ULH.eMailAprobaciones==true)
            //{
            //    string html = "";
            //    html = "<br/>Estimado Encargado de ULH: " + novedad.Persona.Unidad.ULH.Nombre + "<br/><br/>";
            //    html += "Nos complace comunicarle que ha recibido en su bandeja de Novedades de PErsonas la siguiente Aprobacion:<br/><br/>";
            //    html += "<b>Persona:</b> " + novedad.Persona.Categoria.Nombre + " " + novedad.Persona.Apellido.Trim() + ", " + novedad.Persona.Nombres.Trim() + " DNI: " + novedad.Persona.DNI.ToString() + "<br/>";
            //    html += "<b>Detalle Novedad:</b> " + novedad.Descripcion + "<br/>";
            //    html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            //    common.EnviarMail(novedad.Persona.Unidad.ULH.eMail, "Aprobacion de Novedad - Causante: " + novedad.Persona.Apellido.Trim() + ", " + novedad.Persona.Nombres.Trim(), html, "");
            //}
            AddPageAlerts(PageAlertType.Success, "Novedad Aprobada Correctamente!!!");
            return RedirectToAction("Index", "ApruebaNovedades");
        }
        [ValidarPermisos]
        public bool _AprobarNovedad1(int Id)
        {
            var persona = _common.TraePersona();
            var novedad = Context.PersonasEventos.Find(Id);
            novedad.UsuarioAprobador = persona;
            novedad.Aprobado = DateTime.Now;
            novedad.Rechazado = null;
            Context.PersonasEventos.Update(novedad);
            if (novedad.ConceptoNuevo != null)
            {
                var concepto = Context.PersonasConceptos.Find(novedad.ConceptoNuevo.Id);
                concepto.UsuarioAutorizador = persona;
                concepto.Autorizado = novedad.Aprobado;
                concepto.Rechazado = null;
                Context.PersonasConceptos.Update(concepto);
            }
            Context.SaveChanges();
            if (novedad.Persona.Unidad.ULH.eMail != null)
            {
                string html = "";
                html = "<br/>Estimado Encargado de ULH: " + novedad.Persona.Unidad.ULH.Nombre + "<br/><br/>";
                html += "Nos complace comunicarle que ha recibido en su bandeja de Novedades de PErsonas la siguiente Aprobacion:<br/><br/>";
                html += "<b>Persona:</b> " + novedad.Persona.Categoria.Nombre + " " + novedad.Persona.Apellido.Trim() + ", " + novedad.Persona.Nombres.Trim() + " DNI: " + novedad.Persona.DNI.ToString() + "<br/>";
                html += "<b>Detalle Novedad:</b> " + novedad.Descripcion + "<br/>";
                html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
                common.EnviarMail(novedad.Persona.Unidad.ULH.eMail, "Aprobacion de Novedad - Causante: " + novedad.Persona.Apellido.Trim() + ", " + novedad.Persona.Nombres.Trim(), html, "");
            }
            return true;
        }
        [ValidarPermisos]
        public IActionResult _AprobarNovedadMasiva(int Id)
        {
            var persona = _common.TraePersona();
            var novedadaprobar = Context.PersonasEventos.Find(Id);
            var novedades = Context.PersonasEventos.Where(x => x.ConceptoNuevo.CargaMasiva == novedadaprobar.ConceptoNuevo.CargaMasiva);
            if (novedadaprobar.Tipo.Id== 10)
            {
                novedades = Context.PersonasEventos.Where(x => x.Tipo.Id==10 && x.Aprobado==null && x.Rechazado==null && x.FechaBaja==null && x.Persona.Unidad.ULH.Id==novedadaprobar.Persona.Unidad.ULH.Id);
            }
            if (novedadaprobar.Tipo.Id == 11)
            {
                novedades = Context.PersonasEventos.Where(x => x.Tipo.Id == 11 && x.Aprobado == null && x.Rechazado == null && x.FechaBaja == null && x.Persona.Unidad.ULH.Id == novedadaprobar.Persona.Unidad.ULH.Id);
            }
            foreach (var novedad in novedades)
            {
                novedad.UsuarioAprobador = persona;
                novedad.Aprobado = DateTime.Now;
                novedad.Rechazado = null;
                Context.PersonasEventos.Update(novedad);
                if (novedad.ConceptoNuevo != null)
                {
                    var concepto = Context.PersonasConceptos.Find(novedad.ConceptoNuevo.Id);
                    concepto.UsuarioAutorizador = persona;
                    concepto.Autorizado = novedad.Aprobado;
                    concepto.Rechazado = null;
                    Context.PersonasConceptos.Update(concepto);
                }
            }
            Context.SaveChanges();
            //if (novedadaprobar.Persona.Unidad.ULH.eMail != null && novedadaprobar.Persona.Unidad.ULH.eMailAprobaciones==true)
            //{
            //    string html = "";
            //    html = "<br/>Estimado Encargado de ULH: " + novedadaprobar.Persona.Unidad.ULH.Nombre + "<br/><br/>";
            //    html += "Nos complace comunicarle que ha recibido en su bandeja de Novedades de Personas la siguiente Aprobacion:<br/><br/>";
            //    html += "<b>Carga Masiva:</b> " + novedadaprobar.ConceptoNuevo.CargaMasiva.ToString()+ "<br/>";
            //    html += "<b>Detalle Novedad:</b> " + novedadaprobar.Descripcion + "<br/>";
            //    html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            //    common.EnviarMail(novedadaprobar.Persona.Unidad.ULH.eMail, "Aprobacion de Novedad - Causantes Masivos" , html, "");
            //}
            AddPageAlerts(PageAlertType.Success, "Novedades Masivas Aprobadas Correctamente!!!");
            return RedirectToAction("Index", "ApruebaNovedades");
        }
        [ValidarPermisos]
        public IActionResult _RechazaNovedad(int Id)
        {
            var novedad = Context.PersonasEventos.Find(Id);
            return PartialView(novedad);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _RechazaNovedad(PersonasEventos novedad, IFormFile documentacion)
        {
            var persona = _common.TraePersona();
            var novedadactualizar = Context.PersonasEventos.Find(novedad.Id);
            novedadactualizar.UsuarioAprobador = persona;
            novedadactualizar.Rechazado = DateTime.Now;
            novedadactualizar.MotivoRechazo = novedad.MotivoRechazo;
            novedadactualizar.Aprobado = null;
            if (documentacion != null)
            {
                var memoryStream = new MemoryStream();
                documentacion.CopyTo(memoryStream);
                novedadactualizar.DocumentoRespaldatorioRechazo = memoryStream.ToArray();
            }
            Context.PersonasEventos.Update(novedadactualizar);
            if (novedadactualizar.ConceptoNuevo != null)
            {
                var concepto = Context.PersonasConceptos.Find(novedadactualizar.ConceptoNuevo.Id);
                concepto.UsuarioAutorizador = persona;
                concepto.Rechazado = novedadactualizar.Rechazado;
                concepto.ObservacionesRechazo = novedadactualizar.MotivoRechazo;
                concepto.Autorizado = null;
                Context.PersonasConceptos.Update(concepto);
            }
            Context.SaveChanges();
            if (novedadactualizar.Persona.Unidad.ULH.eMail!=null)
            {
                string html = "";
                html = "<br/>Estimado Encargado de ULH: " + novedadactualizar.Persona.Unidad.ULH.Nombre + "<br/><br/>";
                html += "Le Comunicamos que ha recibido en su bandeja de Novedades de PErsonas el siguiente rechazo segun detalle:<br/><br/>";
                html += "<b>Persona:</b> " + novedadactualizar.Persona.Categoria.Nombre + " " + novedadactualizar.Persona.Apellido.Trim() + ", " + novedadactualizar.Persona.Nombres.Trim() + " DNI: " + novedadactualizar.Persona.DNI.ToString() + "<br/>";
                html += "<b>Detalle Novedad:</b> " + novedadactualizar.Descripcion + "<br/>";
                html += "<b>Motivo Del Rechazo:</b> " + novedadactualizar.MotivoRechazo + "<br/>";
                html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
                common.EnviarMail(novedadactualizar.Persona.Unidad.ULH.eMail, "Rechazo de Novedad - Causante: " + novedadactualizar.Persona.Apellido.Trim() + ", " + novedadactualizar.Persona.Nombres.Trim(), html, "");
            }
            return RedirectToAction("Index", "ApruebaNovedades");
        }
        [ValidarPermisos]
        public IActionResult _RechazaNovedadMasiva(int Id)
        {
            var novedad = Context.PersonasEventos.Find(Id);
            return PartialView(novedad);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _RechazaNovedadMasiva(PersonasEventos novedad, IFormFile documentacion)
        {
            var persona = _common.TraePersona();
            var novedada = Context.PersonasEventos.Find(novedad.Id);
            if (novedada.Descripcion.Contains("Agrega Legajo Desde Excel")==true)
            {
                var actualizarrango = Context.PersonasEventos.Where(x => x.FechaHora.Date==novedada.FechaHora.Date && x.Descripcion.Contains("Agrega Legajo Desde Excel"));
                foreach (var novedadactualizar in actualizarrango)
                {
                    novedadactualizar.UsuarioAprobador = persona;
                    novedadactualizar.Rechazado = DateTime.Now;
                    novedadactualizar.MotivoRechazo = novedad.MotivoRechazo;
                    Context.PersonasEventos.Update(novedadactualizar);
                    novedadactualizar.Persona.NOU = 0;
                    novedadactualizar.Persona.Baja = novedad.FechaHora.AddMonths(-1);
                    novedadactualizar.Persona.BajaReal = novedad.FechaHora.AddMonths(-1);
                    Context.Personas.Update(novedadactualizar.Persona);
                }
            }
            else
            {
                var actualizarrango = Context.PersonasEventos.Where(x => x.ConceptoNuevo.CargaMasiva == novedada.ConceptoNuevo.CargaMasiva);
                foreach (var novedadactualizar in actualizarrango)
                {
                    novedadactualizar.UsuarioAprobador = persona;
                    novedadactualizar.Rechazado = DateTime.Now;
                    novedadactualizar.MotivoRechazo = novedad.MotivoRechazo;
                    if (documentacion != null)
                    {
                        var memoryStream = new MemoryStream();
                        documentacion.CopyTo(memoryStream);
                        novedadactualizar.DocumentoRespaldatorioRechazo = memoryStream.ToArray();
                    }
                    Context.PersonasEventos.Update(novedadactualizar);
                    if (novedadactualizar.ConceptoNuevo != null)
                    {
                        var concepto = Context.PersonasConceptos.Find(novedadactualizar.ConceptoNuevo.Id);
                        concepto.UsuarioAutorizador = persona;
                        concepto.Rechazado = novedadactualizar.Rechazado;
                        concepto.ObservacionesRechazo = novedadactualizar.MotivoRechazo;
                        Context.PersonasConceptos.Update(concepto);
                        if (novedadactualizar.Persona.Unidad.ULH.eMail != null && novedadactualizar.Persona.Categoria != null)
                        {
                            string html = "";
                            html = "<br/>Estimado Encargado de ULH: " + novedadactualizar.Persona.Unidad.ULH.Nombre + "<br/><br/>";
                            html += "Le Comunicamos que ha recibido en su bandeja de Novedades de PErsonas el siguiente rechazo segun detalle:<br/><br/>";
                            html += "<b>Persona:</b> " + novedadactualizar.Persona.Categoria.Nombre + " " + novedadactualizar.Persona.Apellido.Trim() + ", " + novedadactualizar.Persona.Nombres.Trim() + " DNI: " + novedadactualizar.Persona.DNI.ToString() + "<br/>";
                            html += "<b>Detalle Novedad:</b> " + novedadactualizar.Descripcion + "<br/>";
                            html += "<b>Motivo Del Rechazo:</b> " + novedadactualizar.MotivoRechazo + "<br/>";
                            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
                            common.EnviarMail(novedadactualizar.Persona.Unidad.ULH.eMail, "Rechazo de Novedad - Causante: " + novedadactualizar.Persona.Apellido.Trim() + ", " + novedadactualizar.Persona.Nombres.Trim(), html, "");
                        }
                    }
                }
            }
            Context.SaveChanges();
            return RedirectToAction("Index", "ApruebaNovedades");
        }
        [ValidarPermisos]
        public ActionResult _EditFamiliar(int Id)
        {
            ViewBag.Parentescos = Context.Parentescos.OrderBy(x => x.Nombre).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.NivelesEscolaridad = Context.NivelesEscolaridad.OrderBy(x => x.Nombre).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            var familiar = Context.Familiares.Find(Id);
            return PartialView(familiar);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _EditFamiliar(Familiares familiar, IFormFile documentacion)
        {
            var persona = _common.TraePersona();
            var d = Context.Familiares.Find(familiar.Id);
            d.Apellido = familiar.Apellido;
            d.Cuil = familiar.Cuil;
            d.Discapacidad = familiar.Discapacidad;
            d.FechaCasamiento = familiar.FechaCasamiento;
            d.FechaNacimiento = familiar.FechaNacimiento;
            d.Nombres = familiar.Nombres;
            d.NumeroDocumento = familiar.NumeroDocumento;
            d.Discapacidad = familiar.Discapacidad;
            d.Ocupacion = familiar.Ocupacion;
            d.HaberBruto = familiar.HaberBruto;
            d.Convive = familiar.Convive;
            d.Parentesco = Context.Parentescos.Find(familiar.Parentesco.Id);
            d.UsuarioActualizador = persona;
            d.FechaHoraActualizacion = DateTime.Now;
            d.NielEscolaridad = Context.NivelesEscolaridad.Find(familiar.NielEscolaridad.Id);
            if (documentacion != null)
            {
                var memoryStream = new MemoryStream();
                documentacion.CopyTo(memoryStream);
                d.Documentacion = memoryStream.ToArray();
            }
            Context.Familiares.Update(d);
            var Personaactualiza = Context.Personas.Find(d.Persona.Id);
            Context.SaveChanges();
            Personaactualiza.CantidadPersonasCCD = Context.Familiares.Count(x => x.Persona.Id == Personaactualiza.Id && x.Convive == true) + 1;
            Context.Personas.Update(Personaactualiza);
            Context.SaveChanges();
            return RedirectToAction("Index", "ApruebaNovedades");
        }
        [ValidarPermisos]
        public ActionResult _DeleteFamiliar(int Id)
        {
            var persona = _common.TraePersona();
            var d = Context.Familiares.Find(Id);
            d.FechaBaja = DateTime.Now;
            d.UsuarioActualizador = persona;
            d.FechaHoraActualizacion = DateTime.Now;
            Context.Familiares.Update(d);
            var Personaactualiza = Context.Personas.Find(d.Persona.Id);
            Context.SaveChanges();
            Personaactualiza.CantidadPersonasCCD = Context.Familiares.Count(x => x.Persona.Id == Personaactualiza.Id && x.Convive == true) + 1;
            Context.Personas.Update(Personaactualiza);
            Context.SaveChanges();
            return RedirectToAction("Index", "ApruebaNovedades");
        }
        [ValidarPermisos]
        public ActionResult _CreateFamiliar(Int64 Id)
        {
            ViewBag.Parentescos = Context.Parentescos.OrderBy(x => x.Nombre).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.NivelesEscolaridad = Context.NivelesEscolaridad.OrderBy(x => x.Nombre).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            var familiar = new Familiares();
            familiar.Persona = Context.PersonasEventos.Find(Id).Persona;
            return PartialView(familiar);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _CreateFamiliar(Familiares familiar, IFormFile documentacion)
        {
            var persona = _common.TraePersona();
            familiar.Persona = Context.Personas.Find(familiar.Persona.Id);
            familiar.Parentesco = Context.Parentescos.Find(familiar.Parentesco.Id);
            familiar.Id = 0;
            familiar.UsuarioActualizador = persona;
            familiar.FechaHoraActualizacion = DateTime.Now;
            familiar.NielEscolaridad = Context.NivelesEscolaridad.Find(familiar.NielEscolaridad.Id);
            if (documentacion != null)
            {
                var memoryStream = new MemoryStream();
                documentacion.CopyTo(memoryStream);
                familiar.Documentacion = memoryStream.ToArray();
            }
            Context.Familiares.Add(familiar);
            var Personaactualiza = Context.Personas.Find(familiar.Persona.Id);
            Context.SaveChanges();
            Personaactualiza.CantidadPersonasCCD = Context.Familiares.Count(x => x.Persona.Id == Personaactualiza.Id && x.Convive == true) + 1;
            Context.Personas.Update(Personaactualiza);
            Context.SaveChanges();
            return RedirectToAction("Index", "ApruebaNovedades");
        }
        [ValidarPermisos]
        public ActionResult VerDocumentoFamiliar(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public ActionResult TraeDocumentoFamiliar(int Id)
        {
            return new FileContentResult(Context.Familiares.Find(Id).Documentacion, "application/pdf");
        }
        [ValidarPermisos]
        public ActionResult VerDocumentoEvento(int Id)
        {
            @ViewBag.documentacion = "data:application/pdf;base64," + Convert.ToBase64String(Context.PersonasEventos.Find(Id).DocumentoRespaldatorio);
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _AnulaApruebaNovedad(int Id)
        {
            var persona = _common.TraePersona();
            var novedad = Context.PersonasEventos.Find(Id);
            novedad.UsuarioAprobador = null;
            novedad.Aprobado = null;
            novedad.Rechazado = null;
            Context.PersonasEventos.Update(novedad);
            if (novedad.ConceptoNuevo != null)
            {
                var concepto = Context.PersonasConceptos.Find(novedad.ConceptoNuevo.Id);
                concepto.UsuarioAutorizador = null;
                concepto.Autorizado = null;
                concepto.Rechazado = null;
                Context.PersonasConceptos.Update(concepto);
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Aprobacion/Rechazo Anulado Correctamente!!!");
            return RedirectToAction("Index", "ApruebaNovedades");
        }
        [ValidarPermisos]
        public IActionResult _AnulaApruebaNovedadMasiva(int Id)
        {
            var persona = _common.TraePersona();
            var novedadoriginal = Context.PersonasEventos.Find(Id);
            if (novedadoriginal.Descripcion.Contains("Agrega Legajo Desde Excel") == true)
            {
                var actualizarrango = Context.PersonasEventos.Where(x => x.FechaHora.Date == novedadoriginal.FechaHora.Date && x.Descripcion.Contains("Agrega Legajo Desde Excel"));
                foreach (var novedadactualizar in actualizarrango)
                {
                    novedadactualizar.UsuarioAprobador = persona;
                    novedadactualizar.Rechazado = DateTime.Now;
                    novedadactualizar.MotivoRechazo = "Carga Erronea";
                    Context.PersonasEventos.Update(novedadactualizar);
                    novedadactualizar.Persona.NOU = 0;
                    novedadactualizar.Persona.Baja = novedadactualizar.FechaHora.AddMonths(-1);
                    novedadactualizar.Persona.BajaReal = novedadactualizar.FechaHora.AddMonths(-1);
                    Context.Personas.Update(novedadactualizar.Persona);
                }
            }
            else
            {
                var novedadmasiva = Context.PersonasEventos.Where(x => x.ConceptoNuevo.CargaMasiva == novedadoriginal.ConceptoNuevo.CargaMasiva);
                foreach (var novedad in novedadmasiva)
                {
                    novedad.UsuarioAprobador = null;
                    novedad.Aprobado = null;
                    novedad.Rechazado = null;
                    Context.PersonasEventos.Update(novedad);
                    if (novedad.ConceptoNuevo != null)
                    {
                        var concepto = Context.PersonasConceptos.Find(novedad.ConceptoNuevo.Id);
                        concepto.UsuarioAutorizador = null;
                        concepto.Autorizado = null;
                        concepto.Rechazado = null;
                        Context.PersonasConceptos.Update(concepto);
                    }
                }
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Aprobacion/Rechazo Masivo Anulado Correctamente!!!");
            return RedirectToAction("Index", "ApruebaNovedades");
        }
        [ValidarPermisos]
        public ActionResult _CreateConcepto(Int64 Id)
        {
            ViewBag.Conceptos = Context.ConceptosHaberes.OrderBy(x => x.Nombre).OrderBy(x => x.Codigo).ThenBy(x => x.SubCodigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + g.SubCodigo + " - " + g.Nombre, Value = g.Id.ToString() });
            var concepto = new PersonasConceptos();
            concepto.Persona = Context.PersonasEventos.Find(Convert.ToInt32(Id)).Persona;
            concepto.Desde = DateTime.Today.AddDays((DateTime.Today.Day - 1) * -1);
            concepto.Hasta = DateTime.Today.AddMonths(1).AddDays(DateTime.Today.Day * -1);
            return PartialView(concepto);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _CreateConcepto(PersonasConceptos concepto, Int64 PersonaId, IFormFile documentacion)
        {
            var persona = _common.TraePersona();
            concepto.UsuarioActualizador = persona;
            concepto.Conceptos = Context.ConceptosHaberes.Find(concepto.Conceptos.Id);
            concepto.Persona = Context.Personas.Find(concepto.Persona.Id);
            concepto.Id = 0;
            if (PersonaId > 0)
            {
                concepto.Persona = Context.Personas.Find(PersonaId);
            }
            if (concepto.Conceptos.TipoFamiliar != null)
            {
                var familiares = Context.Familiares.Where(x => x.Persona.Id == concepto.Persona.Id && x.Parentesco.Id == concepto.Conceptos.TipoFamiliar.Id);
                if (familiares.Count() == 0)
                {
                    AddPageAlerts(PageAlertType.Error, "No es Posible Agregar esta Novedad Ya que No Posee el Tipo de Familiar Especificado: " + concepto.Conceptos.TipoFamiliar.Nombre + " !!!");
                    return RedirectToAction("index");
                }
            }
            var escala = Context.EscalasCabecera.OrderByDescending(x => x.Desde).FirstOrDefault();
            if (concepto.Valor > escala.ValorControlConceptos)
            {
                AddPageAlerts(PageAlertType.Warning, "Atencion!!! El Valor del Concepto Excede El Tope Previsto de: $ " + escala.ValorControlConceptos.ToString() + " Reviose Nuevamente Si es Correcto");
            }
            var cabecera = Context.ConceptosExcluyentesRenglones.FirstOrDefault(x => x.Concepto.Id == concepto.Conceptos.Id);
            if (cabecera != null)
            {
                var excluidos = Context.ConceptosExcluyentesRenglones.Where(x => x.Cabecera.Id == cabecera.Cabecera.Id && x.Concepto.Id != concepto.Conceptos.Id);
                foreach (var excluido in excluidos)
                {
                    var existe = Context.PersonasConceptos.FirstOrDefault(x => x.Persona.Id == concepto.Persona.Id && x.Conceptos.Id == excluido.Concepto.Id && (concepto.DesdeOrigen == x.DesdeOrigen && x.Conceptos.SubCodigo == excluido.Concepto.SubCodigo));
                    if (existe != null)
                    {
                        //AddPageAlerts(PageAlertType.Error, "No es Posible Agregar esta Novedad Ya que el Concepto seleccionado Se Encuentra Excluido con "+excluido.Concepto.Codigo.ToString()+" - "+excluido.Concepto.Nombre+" Por un Importe de: $"+existe.Valor.ToString()+" !!!");
                        //return RedirectToAction("index");
                    }
                }
            }
            concepto.Liquidacion = Context.LiquidacionesMensuales.Find(Convert.ToInt32(Convert.ToInt32(Request.Cookies["LiquidacionId"])));
            concepto.FechaHoraActualizacion = DateTime.Now;
            var existente = Context.PersonasConceptos.FirstOrDefault(x => x.Persona.Id == concepto.Persona.Id && x.Conceptos.Id == concepto.Conceptos.Id && x.Liquidacion.Id == concepto.Liquidacion.Id && x.FechaBaja == null && x.DesdeOrigen == concepto.DesdeOrigen && x.HastaOrigen == concepto.HastaOrigen && x.Rechazado == null);
            if (existente != null)
            {
                AddPageAlerts(PageAlertType.Error, "No es Posible Agregar esta Novedad Ya Existe Este Concepto en Este Periodo!!!");
                return RedirectToAction("index");
            }
            if (documentacion != null)
            {
                var memoryStream = new MemoryStream();
                documentacion.CopyTo(memoryStream);
                concepto.DocumentacionRespaldatoria = memoryStream.ToArray();
            }
            Context.PersonasConceptos.Add(concepto);
            Context.SaveChanges();
            var evento = new PersonasEventos();
            evento.Persona = concepto.Persona;
            evento.FechaHora = DateTime.Now;
            evento.Tipo = Context.TiposEventos.Find(1);
            evento.Liquidacion = concepto.Liquidacion;
            evento.Usuario = persona;
            evento.IP = common.TraeIP(Request);
            evento.DocumentoRespaldatorio = concepto.DocumentacionRespaldatoria;
            evento.Descripcion = "Agrega Concepto: " + concepto.Conceptos.Codigo.ToString() + "" + concepto.Conceptos.SubCodigo + " - " + concepto.Conceptos.Nombre + " - " + concepto.Observaciones + " Valor: " + concepto.Valor.ToString();
            evento.Usuario = persona;
            evento.ConceptoNuevo = concepto;
            evento.Autorizable = true;
            Context.PersonasEventos.Add(evento);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Novedad Agregada Correctamente - Recuerde Completar Documentacion Respaldatoria!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public ActionResult _EditConcepto(int Id)
        {
            ViewBag.Conceptos = Context.ConceptosHaberes.OrderBy(x => x.Nombre).OrderBy(x => x.Codigo).ThenBy(x => x.SubCodigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + g.SubCodigo + " - " + g.Nombre, Value = g.Id.ToString() });
            var concepto = Context.PersonasConceptos.Find(Id);
            return PartialView(concepto);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _EditConcepto(PersonasConceptos concepto, Int64 PersonaId, IFormFile documentacion, bool Confirmacion)
        {
            var conceptoactualiza = Context.PersonasConceptos.Find(concepto.Id);
            conceptoactualiza.FechaBaja = DateTime.Now;
            var persona = _common.TraePersona();
            var conceptonuevo = new PersonasConceptos();
            ViewBag.Confirmacion = false;
            conceptonuevo.Liquidacion = conceptoactualiza.Liquidacion;
            conceptonuevo.Persona = conceptoactualiza.Persona;
            conceptonuevo.UsuarioActualizador = persona;
            conceptonuevo.Conceptos = Context.ConceptosHaberes.Find(concepto.Conceptos.Id);
            conceptonuevo.DocumentacionRespaldatoria = conceptoactualiza.DocumentacionRespaldatoria;
            if (PersonaId > 0)
            {
                conceptonuevo.Persona = Context.Personas.Find(PersonaId);
            }
            if (documentacion != null)
            {
                var memoryStream = new MemoryStream();
                documentacion.CopyTo(memoryStream);
                conceptonuevo.DocumentacionRespaldatoria = memoryStream.ToArray();
            }
            conceptonuevo.Desde = concepto.Desde;
            conceptonuevo.Hasta = concepto.Hasta;
            conceptonuevo.FechaHoraActualizacion = DateTime.Now;
            conceptonuevo.Observaciones = concepto.Observaciones;
            conceptonuevo.Valor = concepto.Valor;
            conceptonuevo.DesdeOrigen = concepto.DesdeOrigen;
            conceptonuevo.HastaOrigen = concepto.HastaOrigen;
            if (conceptonuevo.Conceptos.TipoFamiliar != null)
            {
                var familiares = Context.Familiares.Where(x => x.Persona.Id == conceptonuevo.Persona.Id && x.Parentesco.Id == conceptonuevo.Conceptos.TipoFamiliar.Id);
                if (familiares.Count() == 0)
                {
                    AddPageAlerts(PageAlertType.Error, "No es Posible Agregar esta Novedad Ya que No Posee el Tipo de Familiar Especificado: " + conceptonuevo.Conceptos.TipoFamiliar.Nombre + " !!!");
                    return RedirectToAction("index");
                }
            }
            var escala = Context.EscalasCabecera.OrderByDescending(x => x.Desde).FirstOrDefault();
            if (conceptonuevo.Valor > escala.ValorControlConceptos)
            {
                AddPageAlerts(PageAlertType.Warning, "Atencion!!! El Valor del Concepto Excede El Tope Previsto de: $ " + escala.ValorControlConceptos.ToString() + " Reviose Nuevamente Si es Correcto");
            }
            var cabecera = Context.ConceptosExcluyentesRenglones.FirstOrDefault(x => x.Concepto.Id == conceptonuevo.Conceptos.Id);
            if (cabecera != null)
            {
                var excluidos = Context.ConceptosExcluyentesRenglones.Where(x => x.Cabecera.Id == cabecera.Cabecera.Id && x.Concepto.Id != conceptonuevo.Conceptos.Id);
                foreach (var excluido in excluidos)
                {
                    var existe = Context.PersonasConceptos.FirstOrDefault(x => x.Id != conceptoactualiza.Id && x.Persona.Id == conceptonuevo.Persona.Id && x.Conceptos.Id == excluido.Concepto.Id && x.Conceptos.SubCodigo == excluido.Concepto.SubCodigo && (conceptonuevo.DesdeOrigen == x.DesdeOrigen));
                    if (existe != null)
                    {
                        //AddPageAlerts(PageAlertType.Error, "No es Posible Agregar esta Novedad Ya que el Concepto seleccionado Se Encuentra Excluido con " + excluido.Concepto.Codigo.ToString() + " - " + excluido.Concepto.Nombre+" Por un Importe de: $" + existe.Valor.ToString() + "!!!");
                        //return RedirectToAction("index");
                    }
                }
            }
            Context.PersonasConceptos.Update(conceptoactualiza);
            Context.PersonasConceptos.Add(conceptonuevo);
            Context.SaveChanges();
            var evento = new PersonasEventos();
            evento.Persona = conceptoactualiza.Persona;
            evento.FechaHora = DateTime.Now;
            evento.Tipo = Context.TiposEventos.Find(2);
            evento.Liquidacion = conceptoactualiza.Liquidacion;
            evento.Usuario = persona;
            evento.IP = common.TraeIP(Request);
            evento.DocumentoRespaldatorio = conceptoactualiza.DocumentacionRespaldatoria;
            evento.Descripcion = "Edita Concepto: " + conceptonuevo.Conceptos.Codigo.ToString() + "" + conceptonuevo.Conceptos.SubCodigo + " - " + conceptonuevo.Conceptos.Nombre + " - " + conceptonuevo.Observaciones + " Valor: " + conceptonuevo.Valor.ToString();
            evento.Usuario = persona;
            evento.ConceptoAnterior = conceptoactualiza;
            evento.ConceptoNuevo = conceptonuevo;
            evento.Autorizable = true;
            Context.PersonasEventos.Add(evento);
            if (evento.ConceptoAnterior != null)
            {
                var eventoanterior = Context.PersonasEventos.FirstOrDefault(x => x.ConceptoNuevo.Id == evento.ConceptoAnterior.Id);
                eventoanterior.Autorizable = false;
                Context.PersonasEventos.Update(eventoanterior);
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Novedad Actualizada Correctamente - Recuerde Completar Documentacion Respaldatoria!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public ActionResult _DeleteConcepto(int Id)
        {
            var persona = _common.TraePersona();
            var d = Context.PersonasConceptos.Find(Id);
            d.Hasta = DateTime.Today.AddDays(DateTime.Today.Day * -1);
            d.FechaBaja = DateTime.Now;
            d.UsuarioActualizador = persona;
            d.FechaHoraActualizacion = DateTime.Now;
            Context.PersonasConceptos.Update(d);
            Context.SaveChanges();
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && x.FechaCierreCargaNovedades >= DateTime.Now);
            var evento = new PersonasEventos();
            evento.Liquidacion = liquidacion;
            evento.Persona = d.Persona;
            evento.FechaHora = DateTime.Now;
            evento.Tipo = Context.TiposEventos.Find(8);
            evento.Usuario = persona;
            evento.IP = common.TraeIP(Request);
            evento.DocumentoRespaldatorio = d.DocumentacionRespaldatoria;
            evento.Descripcion = "Anula Concepto: " + d.Conceptos.Codigo.ToString() + "" + d.Conceptos.SubCodigo + " - " + d.Conceptos.Nombre + " - " + d.Observaciones + " Valor: " + d.Valor.ToString();
            evento.Usuario = persona;
            evento.ConceptoAnterior = d;
            evento.Autorizable = true;
            Context.PersonasEventos.Add(evento);
            if (evento.ConceptoAnterior != null)
            {
                var eventoanterior = Context.PersonasEventos.FirstOrDefault(x => x.ConceptoNuevo.Id == evento.ConceptoAnterior.Id);
                eventoanterior.Autorizable = false;
                Context.PersonasEventos.Update(eventoanterior);
            }
            Context.SaveChanges();
            return RedirectToAction("Index", "ApruebaNovedades");
        }
        [ValidarPermisos]
        public ActionResult _Recibos(int Id)
        {
            ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public ActionResult _TraeRecibos(int Id)
        {
            var evento = Context.PersonasEventos.Find(Id);
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Id == 1 && x.FechaPublicacionDGAF != null);
            var persona = evento.Persona;
            var liquidacionpersona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Id == persona.Id);
            string parametros = "";
            var recibo = new ReciboHaberes();
            parametros = "&personaid=" + persona.Id;
            parametros += "&id=" + liquidacionpersona.Id.ToString();
            parametros += "&periodoinicial=" + liquidacion.Periodo.ToString().Substring(0,4)+"01";
            parametros += "&periodofinal=" + liquidacion.Periodo.ToString();
            parametros += "&completo=1";
            parametros += "&Provisorio=1";
            return new FileContentResult(common.Reporting("RecibosHaberesPersonaULh", parametros, "PDF", Context), "application/pdf");
        }
        [ValidarPermisos]
        [HttpPost]
        public JsonResult BuscarPersonas(string Persona)
        {
            var persona = _common.TraePersona();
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
                var personas = Context.Personas.Where(x => x.Apellido.Contains(apellido) && x.Nombres.Contains(nombres) && x.NOU > 0 && x.Unidad.ULH.Id == persona.Unidad.ULH.Id && x.Baja == null && x.FechaAltaProvisoria == null).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()} - NOU: " + x.NOU.ToString(),
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
            else
            {
                var personas = Context.Personas.Where(x => x.DNI == DNI && x.Unidad.ULH.Id == persona.Unidad.ULH.Id && x.NOU > 0 && x.Baja == null && x.FechaAltaProvisoria == null).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()} - NOU: " + x.NOU.ToString(),
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }
        [ValidarPermisos]
        public IActionResult _DescargaPlantilla()
        {
            return File("/Plantillas/PlantillaMasivas.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaMasivas.xlsx");
        }
        [ValidarPermisos]
        public ActionResult _ImportaDesdeExcel()
        {
            ImportaExcelDTO importa = new ImportaExcelDTO();
            return PartialView(importa);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _ImportaDesdeExcel(IFormFile excel)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(Convert.ToInt32(Request.Cookies["LiquidacionId"]));
            var memoryStream = new MemoryStream();
            int CantidadMultiplicados = 0;
            DateTime novedadmasiva = DateTime.Now;
            excel.CopyTo(memoryStream);
            var usuario = _common.TraePersona();
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    var persona = Context.Personas.FirstOrDefault();
                    try
                    {
                        persona = Context.Personas.FirstOrDefault(x => (x.Baja == null || x.Baja>=liquidacion.FechaPeriodoInicio) && x.FechaAltaProvisoria == null && x.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                        if (persona == null)
                        {
                            AddPageAlerts(PageAlertType.Error, "DNI Inexistente:" + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                    }
                    catch
                    {
                        AddPageAlerts(PageAlertType.Error, "Error en Columna DNI - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                    try
                    {
                        if (workSheet.Cells[renglon, 10].Value!=null)
                        {
                            persona = Context.Personas.FirstOrDefault(x => ( x.NOU == Convert.ToInt32(workSheet.Cells[renglon, 10].Value)));
                            if (persona == null)
                            {
                                AddPageAlerts(PageAlertType.Error, "NOU Inexistente:" + workSheet.Cells[renglon, 10].Value.ToString() + " - Renglon: " + renglon.ToString());
                                return RedirectToAction("Index");
                            }
                        }
                    }
                    catch
                    {
                        AddPageAlerts(PageAlertType.Error, "Error en Columna NOU - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                    var concepto = Context.ConceptosHaberes.FirstOrDefault();
                    try
                    {
                        if (workSheet.Cells[renglon, 3].Value == null)
                        {
                            workSheet.Cells[renglon, 3].Value = "";
                        }
                        concepto = Context.ConceptosHaberes.FirstOrDefault(x => x.NovedadesPersonas == true && x.Codigo == Convert.ToInt32(workSheet.Cells[renglon, 2].Value) && x.SubCodigo == workSheet.Cells[renglon, 3].Value.ToString());
                        if (concepto == null)
                        {
                            AddPageAlerts(PageAlertType.Error, "Concepto Inexistente:" + workSheet.Cells[renglon, 2].Value.ToString() + workSheet.Cells[renglon, 3].Value.ToString() + " - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                    }
                    catch
                    {
                        AddPageAlerts(PageAlertType.Error, "Error en Columna Concepto - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                    try
                    {
                        PersonasConceptos conceptonuevo = new PersonasConceptos();
                        conceptonuevo.Liquidacion = liquidacion;
                        conceptonuevo.Persona = persona;
                        conceptonuevo.UsuarioActualizador = _common.TraePersona();
                        conceptonuevo.Conceptos = concepto;
                        conceptonuevo.FechaHoraActualizacion = novedadmasiva;
                        conceptonuevo.Desde = Convert.ToDateTime(workSheet.Cells[renglon, 4].Value);
                        if (conceptonuevo.Desde < liquidacion.FechaPeriodoInicio)
                        {
                            AddPageAlerts(PageAlertType.Error, "Error en Fecha Desde Menor Al Periodo Actual - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                        conceptonuevo.Hasta = Convert.ToDateTime(workSheet.Cells[renglon, 5].Value);
                        if (conceptonuevo.Hasta<liquidacion.FechaPeriodoInicio)
                        {
                            AddPageAlerts(PageAlertType.Error, "Error en Fecha Hasta Menor Al Periodo Actual - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                        conceptonuevo.DesdeOrigen = Convert.ToDateTime(workSheet.Cells[renglon, 6].Value);
                        conceptonuevo.HastaOrigen = Convert.ToDateTime(workSheet.Cells[renglon, 7].Value);
                        conceptonuevo.Autorizado = DateTime.Now;
                        conceptonuevo.UsuarioAutorizador = _common.TraePersona();
                        if (conceptonuevo.DesdeOrigen != null && conceptonuevo.HastaOrigen != null)
                        {
                            if (common.DiferenciaEnMeses(Convert.ToDateTime(conceptonuevo.DesdeOrigen), Convert.ToDateTime(conceptonuevo.HastaOrigen)) > 0)
                            {
                                CantidadMultiplicados = CantidadMultiplicados + 1;
                            }
                        }
                        if (workSheet.Cells[renglon, 11].Value == null)
                        {
                            workSheet.Cells[renglon, 11].Value = "NO";
                        }
                        if (workSheet.Cells[renglon, 11].Value.ToString()=="SI")
                        {
                            conceptonuevo.Anulaconcepto = true;
                        }
                        var existente = Context.PersonasConceptos.Where(x => x.Rechazado == null && x.FechaBaja == null && x.Persona.Id == persona.Id && x.Conceptos.Id == concepto.Id && x.Desde == conceptonuevo.Desde && x.Hasta == conceptonuevo.Hasta && x.DesdeOrigen == conceptonuevo.DesdeOrigen && x.HastaOrigen == conceptonuevo.HastaOrigen && x.Liquidacion.Id == liquidacion.Id);
                        if (existente.Count() > 0)
                        {
                            AddPageAlerts(PageAlertType.Error, "Persona: " + persona.DNI.ToString() + " - " + persona.Apellido + ", " + persona.Nombres + " - Concepto: " + concepto.Codigo.ToString() + concepto.SubCodigo + " - Renglon: " + renglon.ToString() + " Ya Existente!!!");
                            return RedirectToAction("Index");
                        }
                        conceptonuevo.CargaMasiva = novedadmasiva;
                        if (workSheet.Cells[renglon, 8].Value != null)
                        {
                            conceptonuevo.Observaciones = workSheet.Cells[renglon, 8].Value.ToString();
                        }
                        conceptonuevo.Valor = Convert.ToDecimal(workSheet.Cells[renglon, 9].Value);
                        Context.PersonasConceptos.Add(conceptonuevo);
  //                      Context.SaveChanges();
                        var evento = new PersonasEventos();
                        evento.Persona = conceptonuevo.Persona;
                        evento.FechaHora = DateTime.Now;
                        evento.Tipo = Context.TiposEventos.Find(1);
                        evento.Liquidacion = conceptonuevo.Liquidacion;
                        evento.Usuario = conceptonuevo.UsuarioActualizador;
                        evento.IP = common.TraeIP(Request);
                        evento.Descripcion = "Agrega Concepto: " + conceptonuevo.Conceptos.Codigo.ToString() + "" + conceptonuevo.Conceptos.SubCodigo + " - " + conceptonuevo.Conceptos.Nombre + " - " + conceptonuevo.Observaciones + " Valor: " + conceptonuevo.Valor.ToString();
                        evento.Usuario = usuario;
                        evento.ConceptoNuevo = conceptonuevo;
                        evento.Autorizable = true;
                        evento.Aprobado = conceptonuevo.Autorizado;
                        evento.UsuarioAprobador = conceptonuevo.UsuarioAutorizador;
                        Context.PersonasEventos.Add(evento);
//                        Context.SaveChanges();
                    }
                    catch
                    {
                        AddPageAlerts(PageAlertType.Error, "Fila Incorrecta DNI: " + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                }
                if (CantidadMultiplicados == 0)
                {
                    AddPageAlerts(PageAlertType.Success, (iRowCnt - 2).ToString() + " Novedades Masivas Importadas Con Exito!!!!");
                }
                else
                {
                    AddPageAlerts(PageAlertType.Warning, (iRowCnt - 2).ToString() + " Novedades Masivas Importadas Con Exito - " + CantidadMultiplicados.ToString() + " Con Meses Multiples!!!");
                }
                Context.SaveChanges();
                return RedirectToAction("Index");
            }
        }
        [ValidarPermisos]
        public IActionResult _ApruebaPendientes(int UnidadId,int LiquidacionId)
        {
            if (LiquidacionId==0)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar Filtro de Liquidacion!!!");
                return RedirectToAction("Index", "ApruebaNovedades");
            }
            var persona = _common.TraePersona();
            var novedades = Context.PersonasEventos.Where(x=>(x.Persona.Unidad.ULH.Id==UnidadId || UnidadId==0) && x.Liquidacion.Id==LiquidacionId && x.Aprobado==null && x.Rechazado==null && x.Autorizable==true);
            int cantidad = 0;
            foreach (var novedad in novedades)
            {
                cantidad++;
                novedad.UsuarioAprobador = persona;
                novedad.Aprobado = DateTime.Now;
                Context.PersonasEventos.Update(novedad);
                if (novedad.ConceptoNuevo != null)
                {
                    var concepto = Context.PersonasConceptos.Find(novedad.ConceptoNuevo.Id);
                    concepto.UsuarioAutorizador = persona;
                    concepto.Autorizado = novedad.Aprobado;
                    Context.PersonasConceptos.Update(concepto);
                }
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success,cantidad.ToString()+ " Novedades Aprobada Correctamente!!!");
            return RedirectToAction("Index", "ApruebaNovedades");
        }
        [HttpPost]
        [ValidarPermisos]
        public IActionResult _RechazaPendientes(int UnidadId, int LiquidacionId)
        {
            if (UnidadId == 0 || LiquidacionId == 0)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar Filtro de Unidad y Liquidacion!!!");
                return RedirectToAction("Index", "ApruebaNovedades");
            }
            var persona = _common.TraePersona();
            var novedades = Context.PersonasEventos.Where(x => x.Persona.Unidad.ULH.Id == UnidadId && x.Liquidacion.Id == LiquidacionId && x.Aprobado == null && x.Rechazado == null && x.Autorizable == true);
            int cantidad = 0;
            foreach (var novedad in novedades)
            {
                cantidad++;
                novedad.UsuarioAprobador = persona;
                novedad.Rechazado = DateTime.Now;
                novedad.MotivoRechazo = "Rechazado por CGE (Novedades Pendientes)";
                Context.PersonasEventos.Update(novedad);
                if (novedad.ConceptoNuevo != null)
                {
                    var concepto = Context.PersonasConceptos.Find(novedad.ConceptoNuevo.Id);
                    concepto.UsuarioAutorizador = persona;
                    concepto.Rechazado = novedad.Rechazado;
                    concepto.ObservacionesRechazo = "Rechazado por CGE (Novedades Pendientes)";
                    Context.PersonasConceptos.Update(concepto);
                }
                if (novedad.Persona.Unidad.ULH.eMail != null && novedad.Persona.Unidad.ULH.eMailAprobaciones == true)
                {
                    string html = "";
                    html = "<br/>Estimado Encargado de ULH: " + novedad.Persona.Unidad.ULH.Nombre + "<br/><br/>";
                    html += "Nos complace comunicarle que ha recibido en su bandeja de Novedades de Personas el siguiente Rechazo:<br/><br/>";
                    html += "<b>Persona:</b> " + novedad.Persona.Categoria.Nombre + " " + novedad.Persona.Apellido.Trim() + ", " + novedad.Persona.Nombres.Trim() + " DNI: " + novedad.Persona.DNI.ToString() + "<br/>";
                    html += "<b>Detalle Novedad:</b> " + novedad.Descripcion + "<br/>";
                    html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
                    common.EnviarMail(novedad.Persona.Unidad.ULH.eMail, "Rechazo de Novedad - Causante: " + novedad.Persona.Apellido.Trim() + ", " + novedad.Persona.Nombres.Trim(), html, "");
                }
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, cantidad.ToString() + " Novedades Rechazadas Correctamente!!!");
            return RedirectToAction("Index", "ApruebaNovedades");
        }
        [ValidarPermisos]
        public ActionResult _LiquidacionIndividual(int Id)
        {
            var evento = Context.PersonasEventos.Find(Id);
            if (evento.Liquidacion.FechaPublicacionDGAF==null)
            {
                LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
                LiquidaHaberesService liquida = new LiquidaHaberesService(Context);
                liquida.CargaPersonas(evento.Liquidacion.Id, 0, 0, evento.Persona.Id);
                var liquidacionpersona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Persona.Id == evento.Persona.Id && x.Liquidacion.Id == evento.Liquidacion.Id);
                servicio.LiquidaHaberes(liquidacionpersona.Liquidacion.Id, liquidacionpersona.Persona.Id, 0, 0);
            }
            ViewBag.LiquidacionId = evento.Liquidacion.Id;
            ViewBag.PersonalId = evento.Persona.Id;
            return PartialView();
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult LiquidacionIndividualDataTable(int PersonaId,int LiquidacionId)
        {
            var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Persona.Id == PersonaId && x.Liquidacion.Id == LiquidacionId && x.Concepto.Signo <= 2).OrderBy(x => x.Concepto.Codigo).ThenBy(x => x.Concepto.SubCodigo).Select(x => new LiquidacionesRenglonesDTO { Concepto = x.Concepto.Codigo.ToString().PadLeft(4, '0'), SubConcepto = x.Concepto.SubCodigo, Descripcion = x.Concepto.Nombre, Id = x.Id, Observaciones = x.Observaciones, Ingresos = (x.Concepto.Signo == 1) ? x.Importe : 0, Egresos = (x.Concepto.Signo == 2) ? x.Importe : 0, Orden = 0 }).ToList();
            renglones.Add(new LiquidacionesRenglonesDTO { Orden = 2, SubConcepto = "", Descripcion = "Subtotales", Ingresos = renglones.Sum(x => x.Ingresos), Egresos = renglones.Sum(x => x.Egresos) });
            renglones.Add(new LiquidacionesRenglonesDTO { Orden = 3, SubConcepto = "", Descripcion = "Neto a Cobrar", Egresos = renglones.Where(x => x.Orden == 0).Sum(x => x.Ingresos) - renglones.Where(x => x.Orden == 0).Sum(x => x.Egresos) });
            return DataTable(renglones.AsQueryable());
        }
        [ValidarPermisos]
        public ActionResult _CreateEvento(Int64 Id)
        {
            var evento = new PersonasEventos();
            evento.Persona = Context.Personas.Find(Id);
            return PartialView(evento);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _CreateEvento(PersonasEventos evento, IFormFile Documento)
        {
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && (x.FechaCierreCargaNovedades >= DateTime.Now || _common.TraePersona().Perfil.CGE == true || _common.TraePersona().EsAdministrador == true || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0));
            var persona = _common.TraePersona();
            evento.Liquidacion = liquidacion;
            evento.Persona = Context.Personas.Find(evento.Persona.Id);
            evento.Id = 0;
            evento.Usuario = persona;
            evento.FechaHora = DateTime.Now;
            evento.Tipo = Context.TiposEventos.Find(4);
            evento.DocumentoRespaldatorio = common.CargaDocumento(Documento);
            evento.Autorizable = true;
            Context.PersonasEventos.Add(evento);
            Context.SaveChanges();
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public ActionResult _EditEvento(int Id)
        {
            var evento = Context.PersonasEventos.Find(Id);
            return PartialView(evento);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _EditEvento(PersonasEventos evento, IFormFile Documento)
        {
            var persona = _common.TraePersona();
            var d = Context.PersonasEventos.Find(evento.Id);
            d.Descripcion = evento.Descripcion;
            if (Documento != null)
            {
                d.DocumentoRespaldatorio = common.CargaDocumento(Documento);
            }
            d.Usuario = persona;
            Context.PersonasEventos.Update(d);
            Context.SaveChanges();
            return RedirectToAction("Index", "Legajos");
        }
        [ValidarPermisos]
        public ActionResult _DeleteEvento(int Id)
        {
            var persona = _common.TraePersona();
            var d = Context.PersonasEventos.Find(Id);
            d.FechaBaja = DateTime.Now;
            d.Usuario = persona;
            Context.PersonasEventos.Update(d);
            Context.SaveChanges();
            return RedirectToAction("Index", "Legajos");
        }
    }
}