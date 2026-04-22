using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using PDFtoImage;
using System.Linq;
using static MicPersonas20.common;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System;
using DAL.Security;
using Microsoft.AspNetCore.Identity;
using System.IO;
using OfficeOpenXml;
using System.Collections.Generic;
using Microsoft.CodeAnalysis.VisualBasic.Syntax;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Logical;
using Microsoft.CodeAnalysis.Options;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;

namespace MicPersonas20.Controllers
{
    public class LegajosController : BaseController
    {
        public LegajosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            if (Request.Cookies["SeleccionFiltroLegajos"] == null)
            {
                Response.Cookies.Append("SeleccionFiltroLegajos", "1");
            }
            var vm = new MiViewModel
            {
                IdSeleccionado = Convert.ToInt32(Request.Cookies["SeleccionFiltroLegajos"]),
                Opciones = new List<SelectListItem>
                {
                        new SelectListItem{ Value="1", Text="Solo Activos"},
                        new SelectListItem{ Value="2", Text="Solo de Baja"},
                        new SelectListItem{ Value="3", Text="Solo Provisorios"},
                        new SelectListItem{ Value="4", Text="Todos"}
                }
            };
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && (x.FechaCierreCargaNovedades > DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0)).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            ViewBag.PermiteExcel = false;
            if (liquidacion == null)
            {
                if (_common.TraePersona().Perfil.NivelEjercito == true || _common.TraePersona().EsAdministrador==true)
                {
                    liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
                    ViewBag.PermiteAgregar = true;
                }
                else
                {
                    AddPageAlerts(PageAlertType.Error, "Periodo Cerrado - Proximamente se Habilitara la Subida del Proximo Periodo!!!");
                    ViewBag.PermiteAgregar = false;
                    ViewBag.PermiteExcel = true;
                }
            }
            else
            {
                AddPageAlerts(PageAlertType.Warning, "Cierre de Altas del Periodo " + liquidacion.Nombre + ": " + Convert.ToDateTime(liquidacion.FechaCierreCargaNovedades).ToString("ddHHmmMMMyy").ToUpper());
                ViewBag.PermiteAgregar = true;
            }
            ViewBag.PermiteGrados = false;
            if (_common.TraePersona().Perfil.NivelEjercito == true || _common.TraePersona().EsAdministrador == true)
            {
                ViewBag.PermiteGrados = true;
                ViewBag.PermiteExcel = true;
            }
            return View(vm);
        }
        [ValidarPermisos]
        public IActionResult LegajosDataTable(int EstadoId, Int64 Personaid)
        {
            Response.Cookies.Append("SeleccionFiltroLegajos", EstadoId.ToString());
            int liquidacionpermitidaid = 0;
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && (x.FechaCierreCargaNovedades > DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0)).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            var persona = _common.TraePersona();
            ViewBag.NivelEjercito =false;
            if (persona.NivelEjercito==true || persona.EsAdministrador==true)
            {
                ViewBag.NivelEjercito = true;
            }
            if (liquidacion != null)
            {
                liquidacionpermitidaid = liquidacion.Id;
            }
            else
            {
                if (persona.EsAdministrador == true || persona.Perfil.NivelEjercito == true)
                {
                    liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
                    liquidacionpermitidaid = liquidacion.Id;
                }
            }
            bool NivelEjercito = false;
            if (persona.Perfil.NivelEjercito == true || persona.EsAdministrador == true)
            {
                NivelEjercito = true;
            }
            if (persona.EsAdministrador == true || persona.Perfil.NivelEjercito == true)
            {
                var personas = Context.Personas.Where(x => (x.NOU>0 || EstadoId==3 || EstadoId==4) && (Personaid == 0 || x.Id == Personaid) && x.Categoria.LiquidaHaberes == true && (EstadoId == 4 || (EstadoId == 1 && x.Baja == null && x.FechaAltaProvisoria == null) || (EstadoId == 2 && x.Baja != null && x.FechaAltaProvisoria == null) || (EstadoId == 3 && x.FechaAltaProvisoria != null && x.Baja == null))).OrderBy(x => x.Apellido).ThenBy(x => x.Nombres).Select(x => new LegajosDTO { UltimaActualizacionDDJJ = x.UltimaActualizacionDDJJ == null ? "Sin Actualizacion" : ("Actualizado el "+Convert.ToDateTime(x.UltimaActualizacionDDJJ).ToString("dd/MM/yyyy")), Provisoria = x.FechaAltaProvisoria == null ? "" : Convert.ToDateTime(x.FechaAltaProvisoria).ToString("dd/MM/yyyy"), NivelEjercito=NivelEjercito, NOU = x.NOU.ToString(), Apellido = x.Apellido, Categoria = x.Categoria.CodigoCGE.ToString() + "-" + x.Categoria.Abreviatura, Unidad = x.Unidad.Codigo.ToString() + " - " + x.Unidad.Abreviatura, DNI = x.DNI.ToString(), FechaIngreso = x.FechaIngreso, Id = x.Id, CantidadCCD = x.CantidadPersonasCCD == 0 ? 1 : x.CantidadPersonasCCD, Nombres = x.Nombres, PermiteEditar = liquidacionpermitidaid > 0 ? true : false, PermiteLiquidar = true, Baja = x.Baja == null ? "" : Convert.ToDateTime(x.Baja).ToString("dd/MM/yyyy"), EstadoProvisoriaId=(x.FechaAltaProvisoria==null && persona.Perfil.NivelEjercito==true)?0:1 });
                return DataTable(personas);
            }
            else
            {
                var personas = Context.Personas.Where(x => x.NOU > 0 && x.FechaAltaProvisoria == null && (Personaid == 0 || x.Id == Personaid) && x.Categoria.LiquidaHaberes == true && (x.Unidad.ULH.Id == persona.Unidad.ULH.Id || persona.EsAdministrador == true || persona.NivelEjercito == true) && (EstadoId == 4 || (EstadoId == 1 && x.Baja == null && x.FechaAltaProvisoria == null) || (EstadoId == 2 && x.Baja != null && x.FechaAltaProvisoria == null) || (EstadoId == 3 && x.FechaAltaProvisoria != null && x.Baja == null))).OrderBy(x => x.Apellido).ThenBy(x => x.Nombres).Select(x => new LegajosDTO { UltimaActualizacionDDJJ = x.UltimaActualizacionDDJJ == null ? "Sin Actualizacion" : ("Actualizado el " + Convert.ToDateTime(x.UltimaActualizacionDDJJ).ToString("dd/MM/yyyy")), Provisoria = x.FechaAltaProvisoria == null ? "" : Convert.ToDateTime(x.FechaAltaProvisoria).ToString("dd/MM/yyyy"), NOU = x.NOU.ToString(), NivelEjercito = NivelEjercito, Apellido = x.Apellido, Categoria = x.Categoria.CodigoCGE.ToString() + "-" + x.Categoria.Abreviatura, Unidad = x.Unidad.Codigo.ToString() + " - " + x.Unidad.Abreviatura, DNI = x.DNI.ToString(), FechaIngreso = x.FechaIngreso, Id = x.Id, CantidadCCD = x.CantidadPersonasCCD == 0 ? 1 : x.CantidadPersonasCCD, Nombres = x.Nombres, PermiteEditar = liquidacionpermitidaid > 0 ? true : false, PermiteLiquidar = false, Baja = x.Baja == null ? "" : Convert.ToDateTime(x.Baja).ToString("dd/MM/yyyy"), EstadoProvisoriaId = (x.FechaAltaProvisoria == null && persona.Perfil.NivelEjercito == true) ? 0 : 1 });
                return DataTable(personas);
            }
        }
        [ValidarPermisos]
        public IActionResult AcreditacionesDataTable(int LegajoId)
        {
            bool nivelejercito = false;
            if (_common.TraePersona().NivelEjercito==true || _common.TraePersona().EsAdministrador==true)
            {
                nivelejercito = true;
            }
            var persona = Context.Personas.FirstOrDefault(x=> x.Id==Convert.ToInt64(LegajoId));
            var renglones = Context.EnviosBNARenglones.Where(x => x.Persona.DNI == persona.DNI).OrderByDescending(x => x.Cabecera.Fecha).Select(x => new EnviosBNARenglonesDTO { Apellido = x.Persona.Apellido, DNI = x.Persona.DNI.ToString(), Grado = x.Persona.Categoria.Abreviatura, Id = x.Id, Importe = x.Importe, Nombres = x.Persona.Nombres, Estado = x.FechaPagado != null ? "Pagado" : x.FechaRechazado != null ? "Rechazado" : "Pendiente", EstadoId = x.FechaPagado != null ? 2 : x.FechaRechazado != null ? 3 : 1, CuentaBNA = x.Embargos == true ? "Embargo CBU:" + x.CBU.ToString() + " Cuenta/Subcta: " + x.Embargo.Cuenta.ToString() + "/" + x.Embargo.SubCuenta.ToString() : x.NumeroCuentaBNA == null ? ("Ventanilla: " + x.Persona.Unidad.SucursalBNA.Nombre + " - " + x.Persona.Unidad.SucursalBNA.Domicilio + " - " + x.Persona.Unidad.SucursalBNA.Codigo.ToString()) : " - Cta Haberes: " + x.NumeroCuentaBNA, Tipo = x.Embargos == true ? "Embargo" : "Haber", TipoRenglon = x.Devuelto == true ? "Devuelto" : "Pagado",Liquidacion=x.Cabecera.Liquidacion.Nombre,Fecha=x.Cabecera.Fecha,NivelEjercito=nivelejercito }).AsQueryable();
            return DataTable(renglones);
        }
        [ValidarPermisos]
        public IActionResult _Conceptos(int Id)
        {
            var conceptos = Context.PersonasConceptos.Where(x => x.Persona.Id == Id && x.FechaBaja == null).OrderByDescending(x => x.Desde).ThenBy(x => x.Conceptos.Codigo).ToList();
            ViewBag.PersonaId = Id;
            var persona= Context.Personas.Find(Convert.ToInt64(Id));
            ViewBag.PersonaModifica = persona.Apellido + ", " + persona.Nombres;
            return PartialView(conceptos);
        }
        [ValidarPermisos]
        public IActionResult _Familiares(int Id)
        {
            var persona = _common.TraePersona();
            var Personaactualiza = Context.Personas.Find(Convert.ToInt64(Id));
            if (persona.EsAdministrador || persona.Perfil.NivelEjercito==true || persona.Categoria.Escalafon.Militar==false )
            {
                ViewBag.CGE = true;
            }
            else
            {
                ViewBag.CGE = false;
            }
            if (Personaactualiza.Categoria.Escalafon.Militar==true)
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
            var familiares = Context.Familiares.Where(x => x.Persona.Id == Id && x.FechaBaja == null).OrderBy(x => x.Apellido).ThenBy(x => x.Nombres).ToList();
            ViewBag.PersonaId = Id;
            ViewBag.PersonaModifica = Personaactualiza.Apellido + ", " + Personaactualiza.Nombres;
            return PartialView(familiares);
        }
        [ValidarPermisos]
        public IActionResult _Eventos(int Id)
        {
            ViewBag.PersonaId = Id;
            var persona = Context.Personas.Find(Convert.ToInt64(Id));
            ViewBag.PersonaModifica = persona.Apellido + ", " + persona.Nombres;
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && (x.FechaCierreCargaNovedades > DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0)).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            bool PermiteEditar = false;
            if (liquidacion != null)
            {
                PermiteEditar=true;
            }
            else
            {
                if (_common.TraePersona().EsAdministrador == true || _common.TraePersona().Perfil.NivelEjercito == true)
                {
                    PermiteEditar = true;
                }
            }
            var eventos = Context.PersonasEventos.Where(x => x.Persona.Id == Id && x.FechaBaja == null).OrderByDescending(x => x.FechaHora).Select(x => new PersonasEventosDTO { PermiteEditar=PermiteEditar, Aprobador = x.Aprobado == null ? "" : (x.UsuarioAprobador.Apellido + ", " + x.UsuarioAprobador.Nombres), Descripcion = x.Descripcion, Estado = x.Estado(), FechaHora = x.FechaHora.ToString("dd/MM/yyyy HH:mm"), Id = x.Id, Solicitante = x.Usuario.Apellido + ", " + x.Usuario.Nombres, Tipo = x.Tipo.Nombre, ConDocumento = x.DocumentoRespaldatorio == null ? false : true }).ToList();
            return PartialView(eventos);
        }

        [ValidarPermisos]
        public IActionResult _Documentos(int Id)
        {
            var eventos = Context.PersonasEventos.Where(x => x.Persona.Id == Id && x.FechaBaja == null && x.DocumentoRespaldatorio != null).OrderByDescending(x => x.FechaHora).Select(x => new PersonasDocumentosDTO { Descripcion = x.Descripcion, FechaHora = x.FechaHora.ToString("dd/MM/yyyy HH:mm"), Id = x.Id, Tipo = x.Tipo.Nombre, ConDocumento = x.DocumentoRespaldatorio == null ? false : true }).ToList();
            ViewBag.PersonaId = Id;
            return PartialView(eventos);
        }

        [ValidarPermisos]
        public ActionResult _Create()
        {
            var persona = _common.TraePersona();
            if (persona.EsAdministrador == true || persona.Perfil.NivelEjercito == true)
            {
                ViewBag.Unidades = Context.Unidades.Where(x => x.Codigo != null && x.FechaBaja == null).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre, Value = g.Id.ToString() });
            }
            else
            {
                ViewBag.Unidades = Context.Unidades.Where(x => x.FechaBaja == null && x.ULH.Id == persona.Unidad.ULH.Id).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre, Value = g.Id.ToString() });
            }
            ViewBag.ZonaEspecifica=persona.Unidad.PermiteZonaEspecifica == true;
                ViewBag.Dependencias = Context.DependenciasULH.Where(x => x.ULH.Id == persona.Unidad.ULH.Id).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Categorias = Context.Categorias.Where(x => x.LiquidaHaberes == true).OrderBy(x => x.Abreviatura).Select(g => new SelectListItem() { Text = g.CodigoCGE.ToString() + " - " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.SucursalesBNA = Context.SucursalesBNA.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + " - " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.Sexos = Context.TiposSexo.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.EstadosCiviles = Context.TiposEstadosCiviles.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.TiposDocumento = Context.TiposDocumento.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.TiposDocente = Context.TiposDocentes.OrderBy(x => x.Codigo.ToString() + " - " + x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.TiposSituacionEspecial = Context.TiposSituacionesEspeciales.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.TiposDocenteCargo = Context.TiposDocentesCargo.OrderBy(x => x.Nombre + " - " + x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Armas = Context.ArmasEspecialidades.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.TiposAFIP = Context.CondicionesAFIP.OrderBy(x => x.Nombre + " - " + x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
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
            if (usuario.DNI == 0 || usuario.Cuil == null || usuario.FechaNacimiento == null || usuario.FechaIngreso == null || usuario.Apellido == null || usuario.Nombres == null)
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
            if (usuario.FechaIngreso.Year < 1900)
            {
                return BadRequest("Fecha de Ingreso Erronea!!!");
            }
            if (usuario.SucursalBNA.Id == 0)
            {
                return BadRequest("Debe Selecionar Sucursal BNA");
            }
            if (usuario.EstadoCivil.Id == 0)
            {
                return BadRequest("Debe Selecionar Estado Civil");
            }
            if (usuario.Sexo.Id == 0)
            {
                return BadRequest("Debe Selecionar Sexo");
            }
            if (usuario.TipoSituacionEspecial == null && usuario.SituacionEspecial == true)
            {
                return BadRequest("Debe Selecionar Tipo Situacion Especial");
            }
            var categoria = Context.Categorias.Find(usuario.Categoria.Id);
            if (usuario.NOU > 99999999 && categoria.Escalafon.Civil == false)
            {
                return BadRequest("Nro de NOU Incorrecto debe ser menor a 99.999.999!!!");
            }
            var persona = _common.TraePersona();
            usuario.Id = 0;
            usuario.Categoria = categoria;
            if (usuario.Unidad.Id > 0)
            {
                usuario.Unidad = Context.Unidades.Find(usuario.Unidad.Id);
            }
            if (categoria.Escalafon.Docente == true)
            {
                if (usuario.TipoDocenteCargo.Id == 2 && usuario.CantidadHorasDocente == 0)
                {
                    return BadRequest("Debe Completar Las Horas Catedra Docente!!!");
                }
                if (usuario.TipoDocenteCargo.Id == 1)
                {
                    usuario.CantidadHorasDocente = 0;
                }
            }
            usuario.UsuarioActualizador = persona;
            usuario.TipoDocente = Context.TiposDocentes.Find(usuario.TipoDocente.Id);
            usuario.FechaHoraActualizacion = DateTime.Now;
            usuario.EstadoCivil = Context.TiposEstadosCiviles.Find(usuario.EstadoCivil.Id);
            usuario.Sexo = Context.TiposSexo.Find(usuario.Sexo.Id);
            usuario.SucursalBNA = Context.SucursalesBNA.Find(usuario.SucursalBNA.Id);
            usuario.Perfil = Context.Perfiles.Find(2);
            usuario.TipoDocumento = Context.TiposDocumento.Find(usuario.TipoDocumento.Id);
            usuario.ArmaEspecialidad = Context.ArmasEspecialidades.Find(usuario.ArmaEspecialidad.Id);
            usuario.CondicionAFIP = Context.CondicionesAFIP.Find(usuario.CondicionAFIP.Id);
            if (usuario.TipoDocenteCargo != null)
            {
                usuario.TipoDocenteCargo = Context.TiposDocentesCargo.Find(usuario.TipoDocenteCargo.Id);
            }
            if (usuario.Dependencia != null)
            {
                usuario.Dependencia = Context.DependenciasULH.Find(usuario.Dependencia.Id);
            }
            if (usuario.NOU == 0)
            {
                usuario.NOU = Convert.ToInt32(usuario.DNI.ToString().Substring(0, 7));
                while (Context.Personas.Count(x => x.NOU == usuario.NOU && x.Id != usuario.Id) > 0)
                {
                    usuario.NOU = usuario.NOU + 1;
                }
            }
            else
            {
                if (Context.Personas.Count(x => x.NOU == usuario.NOU && x.Id != usuario.Id) > 0)
                {
                    return BadRequest("NOU Ya Existente Debe Editarlo!!!");
                }
            }
            if (usuario.SituacionEspecial == true)
            {
                usuario.TipoSituacionEspecial = Context.TiposSituacionesEspeciales.Find(usuario.TipoSituacionEspecial.Id);
            }
            else
            {
                usuario.TipoSituacionEspecial = null;
            }
            if (Context.Categorias.Find(usuario.Categoria.Id).Escalafon.Docente == true)
            {
                int horas = Context.Personas.Where(x => x.Baja == null && x.DNI == usuario.DNI && x.Id != usuario.Id).Sum(x => x.CantidadHorasDocente);
                if (horas + usuario.CantidadHorasDocente > 48)
                {
                    return BadRequest("Supera las 48 Horas Docentes (" + (horas + usuario.CantidadHorasDocente).ToString() + ")!!!");
                }
            }
            if (usuario.PorcentajeLiquidacion == 0)
            {
                usuario.PorcentajeLiquidacion = 100;
            }
            if (usuario.Categoria.Escalafon.Docente == true)
            {
                DateTime fechaingreso = usuario.FechaIngreso;

                if (usuario.AnosExtras > 0)
                {
                    fechaingreso = fechaingreso.AddYears(usuario.AnosExtras * -1);
                }
                if (usuario.MesesExtras > 0)
                {
                    fechaingreso = fechaingreso.AddMonths(usuario.MesesExtras * -1);
                }
                if (usuario.AnosDescuento > 0)
                {
                    fechaingreso = fechaingreso.AddYears(usuario.AnosExtras);
                }
                if (usuario.MesesDescuento > 0)
                {
                    fechaingreso = fechaingreso.AddMonths(usuario.MesesExtras);
                }
                usuario.Antiguedad = (DateTime.Today.Year - fechaingreso.Year) - (DateTime.Today.Month >= fechaingreso.Month ? 0 : 1);
            }
            else
            {
                usuario.Antiguedad = ((usuario.FechaIngreso.Month <= 6 ? (DateTime.Today.Year - usuario.FechaIngreso.Year) : (DateTime.Today.Year - (usuario.FechaIngreso.Year + 1))) < 0 ? 0 : usuario.FechaIngreso.Month <= 6 ? (DateTime.Today.Year - usuario.FechaIngreso.Year) : (DateTime.Today.Year - (usuario.FechaIngreso.Year + 1)));
                usuario.Antiguedad = usuario.Antiguedad + usuario.AnosExtras + (usuario.MesesExtras >= 6 ? 1 : 0);
                usuario.Antiguedad = usuario.Antiguedad - (usuario.AnosDescuento + (usuario.MesesDescuento >= 6 ? 1 : 0));
            }
            if (usuario.Antiguedad<0)
            {
                return BadRequest("No Puede Generar Antiguedad menor a 0)!!!");
            }
            Context.Personas.Add(usuario);
            Context.SaveChanges();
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
            historial.DescripcionEvento = usuario.DescripcionEvento;
            historial.Baja = usuario.Baja;
            historial.AnosDescuento = usuario.AnosDescuento;
            historial.MesesDescuento = usuario.MesesDescuento;
            historial.FechaReincorporacion = usuario.FechaReincorporacion;
            historial.BajaReal = usuario.BajaReal;
            historial.CondicionAFIP = usuario.CondicionAFIP;
            Context.PersonasVersiones.Add(historial);
            Context.SaveChanges();
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && (x.FechaCierreCargaNovedades >= DateTime.Now || _common.TraePersona().Perfil.CGE == true || _common.TraePersona().EsAdministrador == true || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0));
            var evento = new PersonasEventos();
            evento.Liquidacion = liquidacion;
            evento.Persona = usuario;
            evento.FechaHora = DateTime.Now;
            evento.Tipo = Context.TiposEventos.Find(3);
            evento.Usuario = persona;
            evento.IP = common.TraeIP(Request);
            evento.Descripcion = "Agrega Legajo: " + usuario.Categoria.Nombre + " - DNI: " + usuario.DNI.ToString() + " - Apellido y Nombres: " + usuario.Apellido + ", " + usuario.Nombres + " - Fecha de Nacimiento: " + usuario.FechaNacimiento.ToString("dd/MM/yyyy") + " - Fecha de Ingreso: " + usuario.FechaIngreso.ToString("dd/MM/yyyy") + " - Unidad: " + usuario.Unidad.Codigo + " " + usuario.Unidad.Nombre + " " + usuario.DescripcionEvento;
            evento.Autorizable = true;
            evento.Usuario = persona;
            evento.PersonaNuevo = historial;
            evento.Autorizable = true;
            Context.PersonasEventos.Add(evento);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Persona Agregada Correctamente!!!");
            return RedirectToAction("Index", "Legajos");
        }
        [ValidarPermisos]
        public ActionResult _Edit(long id)
        {
            var persona = _common.TraePersona();
            var usuario = Context.Personas.Find(id);
            ViewBag.ZonaEspecifica = persona.Unidad.PermiteZonaEspecifica == true;
            if (persona.EsAdministrador==true || persona.Perfil.NivelEjercito==true)
            {
                ViewBag.PermiteModificar = true;
            }
            else
            {
                ViewBag.PermiteModificar = false;
            }
            if (persona.EsAdministrador == true || persona.Perfil.NivelEjercito == true)
            {
                ViewBag.Unidades = Context.Unidades.Where(x => x.FechaBaja == null && x.Codigo != null).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre, Value = g.Id.ToString() });
            }
            else
            {
                ViewBag.Unidades = Context.Unidades.Where(x => x.FechaBaja == null && x.ULH.Id == persona.Unidad.ULH.Id).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre, Value = g.Id.ToString() });
            }
            ViewBag.Dependencias = Context.DependenciasULH.Where(x => x.ULH.Id == persona.Unidad.ULH.Id).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Categorias = Context.Categorias.Where(x => x.LiquidaHaberes == true).OrderBy(x => x.Abreviatura).Select(g => new SelectListItem() { Text = g.CodigoCGE.ToString() + " - " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.SucursalesBNA = Context.SucursalesBNA.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + " - " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.Sexos = Context.TiposSexo.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.EstadosCiviles = Context.TiposEstadosCiviles.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.TiposDocumento = Context.TiposDocumento.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.TiposSituacionEspecial = Context.TiposSituacionesEspeciales.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.TiposDocenteCargo = Context.TiposDocentesCargo.OrderBy(x => x.Nombre + " - " + x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Armas = Context.ArmasEspecialidades.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.TiposAFIP = Context.CondicionesAFIP.OrderBy(x => x.Nombre + " - " + x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            if (usuario.Baja != null)
            {
                ViewBag.TiposBaja = Context.TiposBajas.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            }
            ViewBag.TiposDocente = Context.TiposDocentes.OrderBy(x => x.Codigo.ToString() + " - " + x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Plantas = Context.TiposPlantas.Where(x => x.Elegible == true).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            int liquidacionpermitidaid = 0;
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && (x.FechaCierreCargaNovedades > DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0)).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            if (liquidacion != null)
            {
                liquidacionpermitidaid = liquidacion.Id;
            }
            else
            {
                if (persona.EsAdministrador == true || persona.Perfil.NivelEjercito == true)
                {
                    liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
                    liquidacionpermitidaid = liquidacion.Id;
                }
            }
            ViewBag.PermiteEditar = liquidacionpermitidaid;
            return PartialView(usuario);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Edit(Personas usuario)
        {
            var categoria = Context.Categorias.Find(usuario.Categoria.Id);
            if (usuario.NOU > 99999999 && categoria.Escalafon.Civil == false)
            {
                usuario.NOU = Convert.ToInt32(usuario.DNI.ToString().Substring(0, 7));
                while (Context.Personas.Count(x => x.NOU == usuario.NOU && x.Id != usuario.Id) > 0)
                {
                    usuario.NOU = usuario.NOU + 1;
                }
            }
            if ((usuario.Baja==null && usuario.BajaReal!=null) || (usuario.BajaReal==null && usuario.Baja!=null))
            {
                return BadRequest("Debe Completar de Manera Obligatoria la Baja y Baja Real al Grabar una Baja!!!");
            }
            if (usuario.Baja != null && usuario.TipoBaja.Id==0)
            {
                return BadRequest("Debe Completar de Manera Obligatoria el Tipo de Baja al Grabar una Baja!!!");
            }
            if (usuario.DNI == 0 || usuario.Cuil == null || usuario.FechaNacimiento == null || usuario.FechaIngreso == null || usuario.Apellido == null || usuario.Nombres == null)
            {
                return BadRequest("Debe Completar de Manera Obligatoria el DNI, CUIL, Fecha de Nacimiento, Fecha de Ingreso, Apellido, Nombres!!!");
            }
            if (DateTime.Now.Year - usuario.FechaNacimiento.Year < 16)
            {
                return BadRequest("Fecha de Nacimiento Erronea");
            }
            if (common.validacuit(usuario.Cuil, usuario.DNI) == false)
            {
                return BadRequest("CUIL Invalido");
            }
            if(usuario.Baja!=null && usuario.TipoBaja.Id==0)
            {
				return BadRequest("Debe Especificar Motivo de Baja");
			}
			if (usuario.FechaIngreso.Year < 1900)
            {
                return BadRequest("Fecha de Ingreso Erronea");
            }
            if (usuario.SucursalBNA.Id==0)
            {
                return BadRequest("Debe Selecionar Sucursal BNA");
            }
            if (usuario.EstadoCivil.Id == 0)
            {
                return BadRequest("Debe Selecionar Estado Civil");
            }
            if (usuario.Sexo.Id == 0)
            {
                return BadRequest("Debe Selecionar Sexo");
            }
            if (usuario.TipoSituacionEspecial == null && usuario.SituacionEspecial==true)
            {
                return BadRequest("Debe Selecionar Tipo Situacion Especial");
            }
            if (categoria.Escalafon.Docente == true)
            {
                if (usuario.TipoDocenteCargo != null)
                {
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
            var persona = _common.TraePersona();
            var d = Context.Personas.Find(usuario.Id);
            string modificaciones = "";
            if (usuario.PorcentajeZonaIntegrada != d.PorcentajeZonaIntegrada)
            {
                if (usuario.PorcentajeZonaIntegrada > 0)
                {
                    modificaciones += "Setea Porcentaje Zona Integrado: " + usuario.PorcentajeZonaIntegrada.ToString() + " - ";
                }
                else
                {
                    modificaciones += "Elimina Porcentaje Zona Integrado - ";
                }
            }
            d.PorcentajeZonaIntegrada = usuario.PorcentajeZonaIntegrada;
            if (usuario.CorrespondeZonaIntegrada != d.CorrespondeZonaIntegrada)
            {
                if (usuario.CorrespondeZonaIntegrada == true)
                {
                    modificaciones += "Activa Zona Integrado - ";
                }
                else
                {
                    modificaciones += "Desactiva Zona Integrado - ";
                }
            }
            d.CorrespondeZonaIntegrada  = usuario.CorrespondeZonaIntegrada;
            if (d.FechaUltimoAscenso != usuario.FechaUltimoAscenso)
            {
                modificaciones += "Ultimo Ascenso Anterior: " + Convert.ToDateTime(d.FechaUltimoAscenso).ToString("dd/MM/yyyy") + " Nuevo: " + Convert.ToDateTime(usuario.FechaUltimoAscenso).ToString("dd/MM/yyyy") + " - ";
            }
            if (d.ArmaEspecialidad != null || usuario.ArmaEspecialidad != null)
            {
                if (d.ArmaEspecialidad == null && usuario.ArmaEspecialidad != null)
                {
                    d.ArmaEspecialidad = Context.ArmasEspecialidades.Find(usuario.ArmaEspecialidad.Id);
                    modificaciones += "Arma / Especialidad Nueva: " + d.ArmaEspecialidad.Nombre;
                }
                else if (d.ArmaEspecialidad.Id != usuario.ArmaEspecialidad.Id)
                {
                    modificaciones += "Arma / Especialidad Anterior: " + d.ArmaEspecialidad.Nombre + " Nueva: " + usuario.ArmaEspecialidad.Nombre + " - ";
                }
            }
            if (d.CondicionAFIP == null && usuario.CondicionAFIP != null)
            {
                modificaciones += "Condicion AFIP Nueva: " + usuario.CondicionAFIP.Nombre + " - ";
            }
            else
            {
                if (d.CondicionAFIP.Id != usuario.CondicionAFIP.Id)
                {
                    modificaciones += "Condicion AFIP Anterior: " + d.CondicionAFIP.Nombre + " Nueva: " + usuario.CondicionAFIP.Nombre + " - ";
                }
            }
            d.CondicionAFIP = Context.CondicionesAFIP.Find(usuario.CondicionAFIP.Id);
            d.ArmaEspecialidad = Context.ArmasEspecialidades.Find(usuario.ArmaEspecialidad.Id);
            d.FechaUltimoAscenso = usuario.FechaUltimoAscenso;
            if (d.Apellido != usuario.Apellido)
            {
                modificaciones += "Apellido Anterior: " + d.Apellido + " Nuevo: " + usuario.Apellido + " - ";
            }
            d.Apellido = usuario.Apellido;
            if (d.DNI != usuario.DNI)
            {
                modificaciones += "DNI Anterior: " + d.DNI.ToString() + " Nuevo: " + usuario.DNI.ToString() + " - ";
            }
            d.DNI = usuario.DNI;
            if (d.EximeSeguros != usuario.EximeSeguros)
            {
                modificaciones += (d.EximeSeguros==false?"Activa":"Desactiva") + "Exime Seguro Obligatorio - ";
            }
            d.EximeSeguros = usuario.EximeSeguros;
            if (d.Nombres != usuario.Nombres)
            {
                modificaciones += "Nombres Anterior: " + d.Nombres + " Nuevo: " + usuario.Nombres + " - ";
            }
            d.Nombres = usuario.Nombres;
            if (d.DocenteJubilado != usuario.DocenteJubilado)
            {
                if (usuario.DocenteJubilado == true)
                {
                    modificaciones += "Activa Docente Jubilado - ";
                }
                else
                {
                    modificaciones += "Desactiva Docente Jubilado - ";
                }
            }
            d.DocenteJubilado = usuario.DocenteJubilado;
            if (d.Unidad.Id != usuario.Unidad.Id)
            {
                modificaciones += "Unidad Anterior: " + d.Unidad.Nombre + " Nuevo: " + usuario.Unidad.Nombre + " - ";
            }
            d.Unidad = Context.Unidades.Find(usuario.Unidad.Id);
            if (d.Baja != usuario.Baja)
            {
                d.FechaBajaActualizada = DateTime.Now;
                if (Context.Prestamos.Count(x => x.Persona.Id == d.Id && x.Entidad.Id == 3) > 0)
                {
                    var amma = new Services.ApiAMMA();
                    Services.ApiAMMA.MBajaClienteDTO dto = new Services.ApiAMMA.MBajaClienteDTO();
                    dto.NumeroDocumento = Convert.ToInt32(d.DNI);
                    dto.FechaBaja = usuario.Baja;
                    var resultado = amma.BajaCliente(dto);
                    if (usuario.Baja != null)
                    {
                        common.EnviarMail("cobranza.amma@gmail.com", "Persona de Baja", "Causante: DNI " + d.DNI.ToString() + " - " + d.Apellido + ", " + d.Nombres + " - Fecha: " + Convert.ToDateTime(usuario.Baja).ToString("dd/MM/yyyy"), "");

                    }
                    else
                    {
                        common.EnviarMail("cobranza.amma@gmail.com", "Persona de Alta", "Causante: DNI " + d.DNI.ToString() + " - " + d.Apellido + ", " + d.Nombres, "");
                    }
                }
                if (d.Baja != null)
                {
                    modificaciones += "Baja Anterior: " + Convert.ToDateTime(d.Baja).ToString("dd/MM/yyyy") + " - ";
                }
                if (usuario.Baja != null)
                {
                    modificaciones += "Baja Nueva: " + Convert.ToDateTime(usuario.Baja).ToString("dd/MM/yyyy") + " - ";
                }
                else
                {
                    var conceptos = Context.PersonasConceptos.Where(x => x.Persona.Id == d.Id && x.FechaBaja == null && x.Anulaconcepto == true);
                    if (conceptos.Count()>0)
                    {
                        foreach (var concepto in conceptos)
                        {
                            concepto.FechaBaja = DateTime.Now;
                            Context.PersonasConceptos.Update(concepto);
                            modificaciones += "Anulacion de Concepto: " + concepto.Conceptos.Codigo.ToString()+" - "+concepto.Conceptos.Nombre+" - ";
                        }
                        AddPageAlerts(PageAlertType.Warning, "Se dieron de baja Conceptos que tenian Anulacion de descuento!!!");
                    }

                }
            }
            d.NumeroResolucionBaja = usuario.NumeroResolucionBaja;
            if (d.NumeroResolucionBaja != usuario.NumeroResolucionBaja)
            {
                modificaciones += "Nro Resolucion Baja Anterior: " + d.NumeroResolucionBaja + " Nuevo: " + usuario.NumeroResolucionBaja + " - ";
            }
            d.Baja = usuario.Baja;
            if (d.BajaReal != usuario.BajaReal)
            {
                if (d.BajaReal != null)
                {
                    modificaciones += "Baja Real Anterior: " + Convert.ToDateTime(d.BajaReal).ToString("dd/MM/yyyy") + " - ";
                }
                if (usuario.BajaReal != null)
                {
                    modificaciones += "Baja Real Nueva: " + Convert.ToDateTime(usuario.BajaReal).ToString("dd/MM/yyyy") + " - ";
                }
            }
            d.DesdeZonaEspecifica = usuario.DesdeZonaEspecifica;
            if (d.DesdeZonaEspecifica != usuario.DesdeZonaEspecifica)
            {
                if (d.DesdeZonaEspecifica != null)
                {
                    modificaciones += "Desde Zona Especifica Anterior: " + Convert.ToDateTime(d.DesdeZonaEspecifica).ToString("dd/MM/yyyy") + " - ";
                }
                if (usuario.DesdeZonaEspecifica != null)
                {
                    modificaciones += "Desde Zona Especifica Nueva: " + Convert.ToDateTime(usuario.DesdeZonaEspecifica).ToString("dd/MM/yyyy") + " - ";
                }
            }
            d.HastaZonaEspecifica = usuario.HastaZonaEspecifica;
            if (d.HastaZonaEspecifica != usuario.HastaZonaEspecifica)
            {
                if (d.HastaZonaEspecifica != null)
                {
                    modificaciones += "Hasta Zona Especifica Anterior: " + Convert.ToDateTime(d.HastaZonaEspecifica).ToString("dd/MM/yyyy") + " - ";
                }
                if (usuario.HastaZonaEspecifica != null)
                {
                    modificaciones += "Hasta Zona Especifica Nueva: " + Convert.ToDateTime(usuario.HastaZonaEspecifica).ToString("dd/MM/yyyy") + " - ";
                }
            }
            d.PagarSACUltimaLiquidacion = usuario.PagarSACUltimaLiquidacion;
            d.BajaReal = usuario.BajaReal;
            if (d.CantidadPersonasCCD != usuario.CantidadPersonasCCD)
            {
                modificaciones += "Cantidad Personas CCD Anterior: " + d.CantidadPersonasCCD.ToString() + " Nuevo: " + usuario.CantidadPersonasCCD.ToString() + " - ";
            }
            d.CantidadPersonasCCD = usuario.CantidadPersonasCCD;
            if (d.Baja != null)
            {
                if (usuario.TipoBaja != null)
                {
                    d.TipoBaja = Context.TiposBajas.Find(usuario.TipoBaja.Id);
                }
            }
            if (d.SituacionEspecial == true)
            {
                if (usuario.TipoSituacionEspecial != null)
                {
                    d.TipoSituacionEspecial = Context.TiposSituacionesEspeciales.Find(usuario.TipoSituacionEspecial.Id);
                }
            }
            if (d.Categoria.Escalafon.Docente == true)
            {
                if (usuario.TipoDocenteCargo == null)
                {
                    return BadRequest("Debe Completar Tipo Docente!!!");
                }
                if (d.TipoDocenteCargo?.Id != usuario.TipoDocenteCargo?.Id)
                {
                    usuario.TipoDocenteCargo = Context.TiposDocentesCargo.Find(usuario.TipoDocenteCargo.Id);
                    modificaciones += "Tipo Docente Cargo Anterior: " + d.TipoDocenteCargo?.Nombre + " Nuevo: " + usuario.TipoDocenteCargo.Nombre + " - ";
                }
                if (usuario.TipoDocenteCargo != null)
                {
                    d.TipoDocenteCargo = Context.TiposDocentesCargo.Find(usuario.TipoDocenteCargo.Id);
                }
            }
            if (d.Categoria.Id != usuario.Categoria.Id)
            {
                usuario.Categoria = Context.Categorias.Find(usuario.Categoria.Id);
                modificaciones += "Categoria Anterior: " + d.Categoria.Nombre + " Nuevo: " + usuario.Categoria.Nombre + " - ";
            }
            d.Categoria = Context.Categorias.Find(usuario.Categoria.Id);
            if (d.Planta != null || usuario.Planta != null && d.Categoria.Escalafon != null)
            {
                if (d.Categoria.Escalafon.Militar == true)
                {
                    d.Planta = Context.TiposPlantas.Find(7);
                }
                else
                {
                    if (d.Planta == null && usuario.Planta != null)
                    {
                        d.Planta = Context.TiposPlantas.Find(usuario.Planta.Id);
                        modificaciones += "Planta Nueva: " + d.Planta.Nombre;
                    }
                    else if (d.Planta.Id != usuario.Planta.Id)
                    {
                        modificaciones += "Planta Anterior: " + d.Planta.Nombre + " Nueva: " + usuario.Planta.Nombre + " - ";
                    }
                    d.Planta = Context.TiposPlantas.Find(usuario.Planta.Id);
                }
            }
            d.UsuarioActualizador = persona;
            if (d.PorcentajeZonaEspecifico != usuario.PorcentajeZonaEspecifico)
            {
                modificaciones += "% Zona Especifico Anterior: " + d.PorcentajeZonaEspecifico.ToString() + " Nuevo: " + usuario.PorcentajeZonaEspecifico.ToString() + " - ";
            }
            d.PorcentajeZonaEspecifico = usuario.PorcentajeZonaEspecifico;
            d.FechaHoraActualizacion = DateTime.Now;
            if (d.CantidadHorasDocente != usuario.CantidadHorasDocente)
            {
                modificaciones += "Cantidad Horas Docente Anterior: " + d.CantidadHorasDocente.ToString() + " Nuevo: " + usuario.CantidadHorasDocente.ToString() + " - ";
            }
            d.CantidadHorasDocente = usuario.CantidadHorasDocente;
            if (d.Categoria.Escalafon.Docente == true && usuario.TipoDocente != null)
            {
                d.TipoDocente = Context.TiposDocentes.Find(usuario.TipoDocente.Id);
            }
            if (usuario.Dependencia != null)
            {
                d.Dependencia = Context.DependenciasULH.Find(usuario.Dependencia.Id);
            }
            d.EstadoCivil = Context.TiposEstadosCiviles.Find(usuario.EstadoCivil.Id);
            d.Sexo = Context.TiposSexo.Find(usuario.Sexo.Id);
            d.SucursalBNA = Context.SucursalesBNA.Find(usuario.SucursalBNA.Id);
            if (d.Cuil != usuario.Cuil)
            {
                modificaciones += "CUIL Anterior: " + d.Cuil + " Nuevo: " + usuario.Cuil + " - ";
            }
            d.Cuil = usuario.Cuil;
            if (usuario.NOU == 0 && d.NOU == 0)
            {
                usuario.NOU = Convert.ToInt32(usuario.DNI.ToString().Substring(0, 7));
                while (Context.Personas.Count(x => x.NOU == usuario.NOU && x.Id != usuario.Id) > 0)
                {
                    usuario.NOU = usuario.NOU + 1;
                }
            }
            else
            {
                if (Context.Personas.Count(x => x.NOU == usuario.NOU && x.Id != usuario.Id) > 0)
                {
                    return BadRequest("NOU Ya Existente Debe Editarlo!!!");
                }
            }
            if (d.NOU != usuario.NOU)
            {
                modificaciones += "NOU Anterior: " + d.NOU.ToString() + " Nuevo: " + usuario.NOU.ToString() + " - ";
            }
            d.NOU = usuario.NOU;
            if (d.AnosExtras != usuario.AnosExtras)
            {
                modificaciones += "Anos Extras Anterior: " + d.AnosExtras.ToString() + " Nuevo: " + usuario.AnosExtras.ToString() + " - ";
            }
            d.AnosExtras = usuario.AnosExtras;
            if (d.FechaEgreso != usuario.FechaEgreso)
            {
                modificaciones += "Egreso Anterior: " + Convert.ToDateTime(d.FechaEgreso).ToString("dd/MM/yyyy") + " Nuevo: " + Convert.ToDateTime(usuario.FechaEgreso).ToString("dd/MM/yyyy") + " - ";
            }
            d.FechaEgreso = usuario.FechaEgreso;
            if (d.QuiebraDesde != usuario.QuiebraDesde)
            {
                modificaciones += "Quiebra Desde: " + Convert.ToDateTime(d.QuiebraDesde).ToString("dd/MM/yyyy") + " Nuevo: " + Convert.ToDateTime(usuario.QuiebraDesde).ToString("dd/MM/yyyy") + " - ";
            }
            d.QuiebraDesde = usuario.QuiebraDesde;
            if (d.QuiebraHasta != usuario.QuiebraHasta)
            {
                modificaciones += "Quiebra Hasta: " + Convert.ToDateTime(d.QuiebraHasta).ToString("dd/MM/yyyy") + " Nuevo: " + Convert.ToDateTime(usuario.QuiebraHasta).ToString("dd/MM/yyyy") + " - ";
            }
            d.QuiebraHasta = usuario.QuiebraHasta;
            if (d.MesesExtras != usuario.MesesExtras)
            {
                modificaciones += "Meses Extras Anterior: " + d.MesesExtras.ToString() + " Nuevo: " + usuario.MesesExtras.ToString() + " - ";
            }
            d.MesesExtras = usuario.MesesExtras;
            d.TipoDocumento = Context.TiposDocumento.Find(usuario.TipoDocumento.Id);
            if (d.FechaNacimiento != usuario.FechaNacimiento)
            {
                modificaciones += "Nacimiento Anterior: " + Convert.ToDateTime(d.FechaNacimiento).ToString("dd/MM/yyyy") + " Nuevo: " + Convert.ToDateTime(usuario.FechaNacimiento).ToString("dd/MM/yyyy") + " - ";
            }
            d.FechaNacimiento = usuario.FechaNacimiento;
            if (d.FechaIngreso != usuario.FechaIngreso)
            {
                modificaciones += "Ingreso Anterior: " + Convert.ToDateTime(d.FechaIngreso).ToString("dd/MM/yyyy") + " Nuevo: " + Convert.ToDateTime(usuario.FechaIngreso).ToString("dd/MM/yyyy") + " - ";
            }
            d.FechaIngreso = usuario.FechaIngreso;
            if (d.NumerosFichaSeguros != usuario.NumerosFichaSeguros)
            {
                modificaciones += "Ficha Seguro Anterior: " + d.NumerosFichaSeguros + " Nuevo: " + usuario.NumerosFichaSeguros + " - ";
            }
            d.NumerosFichaSeguros = usuario.NumerosFichaSeguros;
            d.DescripcionEvento = usuario.DescripcionEvento;
            if (usuario.PorcentajeLiquidacion == 0)
            {
                usuario.PorcentajeLiquidacion = 100;
            }
            if (d.PorcentajeLiquidacion != usuario.PorcentajeLiquidacion)
            {
                modificaciones += "% Liquidacion Anterior: " + d.PorcentajeLiquidacion.ToString() + " Nuevo: " + usuario.PorcentajeLiquidacion.ToString() + " - ";
            }
            if (d.SituacionEspecial != usuario.SituacionEspecial)
            {
                if (d.SituacionEspecial == true)
                {
                    modificaciones += "Desaactiva Situacion Especial - ";
                }
                else
                {
                    modificaciones += "Activa Situacion Especial - ";
                }
            }
            if (d.Articulo62 != usuario.Articulo62)
            {
                if (d.Articulo62 == true)
                {
                    modificaciones += "Desaactiva Articulo 62 - ";
                }
                else
                {
                    modificaciones += "Activa Articulo 62 - ";
                }
            }
            d.Articulo62 = usuario.Articulo62;
            if (d.DesdeArticulo62 != usuario.DesdeArticulo62)
            {
                modificaciones += "Desde Art 62 Anterior: " + Convert.ToDateTime(d.DesdeArticulo62).ToString("dd/MM/yyyy") + " Nuevo: " + Convert.ToDateTime(usuario.DesdeArticulo62).ToString("dd/MM/yyyy") + " - ";
            }
            d.DesdeArticulo62 = usuario.DesdeArticulo62;
            if (d.DesdeArticulo62 != usuario.DesdeArticulo62)
            {
                modificaciones += "Hasta Art 62 Anterior: " + Convert.ToDateTime(d.HastaArticulo62).ToString("dd/MM/yyyy") + " Nuevo: " + Convert.ToDateTime(usuario.HastaArticulo62).ToString("dd/MM/yyyy") + " - ";
            }
            d.HastaArticulo62 = usuario.HastaArticulo62;
            if (d.NumeroResolucionArticulo62 != usuario.NumeroResolucionArticulo62)
            {
                modificaciones += "Resolucion Art 62 Anterior: " + d.NumeroResolucionArticulo62 + " Nueva: " + usuario.NumeroResolucionArticulo62 + " - ";
            }
            d.NumeroResolucionArticulo62 = usuario.NumeroResolucionArticulo62;
            if (usuario.SituacionEspecial == true && d.SituacionEspecial == false)
            {
                if (d.TipoSituacionEspecial != null)
                {
                    modificaciones += "Tipo Situacion Especial Anterior: " + d.TipoSituacionEspecial.Nombre + " - ";
                }
                if (usuario.TipoSituacionEspecial != null)
                {
                    d.TipoSituacionEspecial = Context.TiposSituacionesEspeciales.Find(usuario.TipoSituacionEspecial.Id);
                    modificaciones += "Tipo Situacion Especial Nueva: " + d.TipoSituacionEspecial.Nombre + " - ";
                }
            }
            else
            {
                if (usuario.SituacionEspecial == false && d.SituacionEspecial == true)
                {
                    d.TipoSituacionEspecial = null;
                    if (d.TipoSituacionEspecial != null)
                    {
                        modificaciones += "Anula Situacion Especial";
                    }
                }
            }
            d.SituacionEspecial = usuario.SituacionEspecial;
            d.PorcentajeLiquidacion = usuario.PorcentajeLiquidacion;
            if (d.AnosDescuento != usuario.AnosDescuento)
            {
                modificaciones += "Anos Descuento Anterior: " + d.AnosDescuento.ToString() + " Nuevo: " + usuario.AnosDescuento.ToString() + " - ";
            }
            d.AnosDescuento = usuario.AnosDescuento;
            if (d.FechaReincorporacion != usuario.FechaReincorporacion)
            {
                modificaciones += "Fecha Reincorporacion Anterior: ";
                if (d.FechaReincorporacion != null)
                {
                    modificaciones += Convert.ToDateTime(d.FechaReincorporacion).ToString("dd/MM/yyyy");
                }
                modificaciones += " Nuevo: ";
                if (usuario.FechaReincorporacion != null)
                {
                    modificaciones += Convert.ToDateTime(usuario.FechaReincorporacion).ToString("dd/MM/yyyy") + " - ";
                }
            }
            d.FechaReincorporacion = usuario.FechaReincorporacion;
            if (d.MesesDescuento != usuario.MesesDescuento)
            {
                modificaciones += "Meses Descuento Anterior: " + d.MesesDescuento.ToString() + " Nuevo: " + usuario.MesesDescuento.ToString() + " - ";
            }
            d.MesesDescuento = usuario.MesesDescuento;
            if (d.Categoria.Escalafon.Docente == true)
            {
                DateTime fechaingreso = d.FechaIngreso;

                if (d.AnosExtras > 0)
                {
                    fechaingreso = fechaingreso.AddYears(d.AnosExtras * -1);
                }
                if (d.MesesExtras > 0)
                {
                    fechaingreso = fechaingreso.AddMonths(d.MesesExtras * -1);
                }
                if (d.AnosDescuento > 0)
                {
                    fechaingreso = fechaingreso.AddYears(d.AnosExtras);
                }
                if (usuario.MesesDescuento > 0)
                {
                    fechaingreso = fechaingreso.AddMonths(d.MesesExtras);
                }
                d.Antiguedad = (DateTime.Today.Year - fechaingreso.Year) - (DateTime.Today.Month >= fechaingreso.Month ? 0 : 1);
            }
            else
            {
                d.Antiguedad = ((d.FechaIngreso.Month <= 6 ? (DateTime.Today.Year - d.FechaIngreso.Year) : (DateTime.Today.Year - (d.FechaIngreso.Year + 1))) < 0 ? 0 : d.FechaIngreso.Month <= 6 ? (DateTime.Today.Year - d.FechaIngreso.Year) : (DateTime.Today.Year - (d.FechaIngreso.Year + 1)));
                d.Antiguedad = d.Antiguedad + d.AnosExtras + (d.MesesExtras >= 6 ? 1 : 0);
                d.Antiguedad = d.Antiguedad - (d.AnosDescuento + (d.MesesDescuento >= 6 ? 1 : 0));
            }
            if (d.Antiguedad < 0)
            {
                return BadRequest("No Puede Generar Antiguedad menor a 0)!!!");
            }
            if (d.DesdeAntartico != usuario.DesdeAntartico)
            {
                modificaciones += "Desde Antartico Anterior: " + Convert.ToDateTime(d.DesdeAntartico).ToString("dd/MM/yyyy") + " Nuevo: " + Convert.ToDateTime(usuario.DesdeAntartico).ToString("dd/MM/yyyy") + " - ";
            }
            d.DesdeAntartico=usuario.DesdeAntartico;
            if (d.HastaAntartico != usuario.HastaAntartico)
            {
                modificaciones += "Hasta Antartico Anterior: " + Convert.ToDateTime(d.HastaAntartico).ToString("dd/MM/yyyy") + " Nuevo: " + Convert.ToDateTime(usuario.HastaAntartico).ToString("dd/MM/yyyy") + " - ";
            }
            d.HastaAntartico = usuario.HastaAntartico;
            if (d.DesdeBeneficioLey20965 != usuario.DesdeBeneficioLey20965)
            {
                modificaciones += "Desde Beneficio Ley 20965 Anterior: " + Convert.ToDateTime(d.DesdeBeneficioLey20965).ToString("dd/MM/yyyy") + " Nuevo: " + Convert.ToDateTime(usuario.DesdeBeneficioLey20965).ToString("dd/MM/yyyy") + " - ";
            }
            d.DesdeBeneficioLey20965 = usuario.DesdeBeneficioLey20965;
            if (d.HastaBeneficioLey20965 != usuario.HastaBeneficioLey20965)
            {
                modificaciones += "Hasta Beneficio Ley 20965 Anterior: " + Convert.ToDateTime(d.HastaBeneficioLey20965).ToString("dd/MM/yyyy") + " Nuevo: " + Convert.ToDateTime(usuario.HastaBeneficioLey20965).ToString("dd/MM/yyyy") + " - ";
            }
            d.HastaBeneficioLey20965 = usuario.HastaBeneficioLey20965;
            Context.Personas.Update(d);
            Context.SaveChanges();
            var historial = new PersonasVersiones();
            historial.AnosExtras = d.AnosExtras;
            historial.Apellido = d.Apellido;
            historial.ArmaEspecialidad = d.ArmaEspecialidad;
            historial.CantidadHorasDocente = d.CantidadHorasDocente;
            historial.Categoria = d.Categoria;
            historial.Cuil = d.Cuil;
            historial.DNI = d.DNI;
            historial.Email = d.Email;
            historial.MesesExtras = d.MesesExtras;
            historial.Nombres = d.Nombres;
            historial.Persona = d;
            historial.Sexo = d.Sexo;
            historial.Unidad = d.Unidad;
            historial.FechaEgreso = d.FechaEgreso;
            historial.NOU = d.NOU;
            historial.Baja = d.Baja;
            historial.BajaReal = d.BajaReal;
            historial.SituacionEspecial = d.SituacionEspecial;
            historial.AnosDescuento = usuario.AnosDescuento;
            historial.MesesDescuento = usuario.MesesDescuento;
            historial.FechaReincorporacion = usuario.FechaReincorporacion;
            Context.PersonasVersiones.Add(historial);
            Context.SaveChanges();
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && (x.FechaCierreCargaNovedades >= DateTime.Now || _common.TraePersona().Perfil.CGE == true || _common.TraePersona().EsAdministrador == true || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0));
            var evento = new PersonasEventos();
            evento.Liquidacion = liquidacion;
            evento.Persona = usuario;
            evento.FechaHora = DateTime.Now;
            evento.Tipo = Context.TiposEventos.Find(4);
            evento.Usuario = persona;
            evento.IP = common.TraeIP(Request);
            evento.Descripcion = "Edita Legajo: " + d.Categoria.Nombre + " - DNI: " + d.DNI.ToString() + " - Apellido y Nombres: " + d.Apellido + ", " + d.Nombres + " " + d.DescripcionEvento;
            if (modificaciones.Length > 0)
            {
                evento.Descripcion += " - " + modificaciones;
            }
            evento.Usuario = persona;
            evento.PersonaNuevo = historial;
            evento.Autorizable = true;
            var eventoanterior = Context.PersonasVersiones.OrderByDescending(x => x.Id).FirstOrDefault(x => x.Persona.Id == evento.Persona.Id);
            if (eventoanterior != null)
            {
                evento.PersonaAnterior = eventoanterior;
            }
            Context.PersonasEventos.Add(evento);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Persona Actualizada Correctamente!!!");
            return RedirectToAction("Index", "Legajos");
        }
        [ValidarPermisos]
        public IActionResult _Delete(Int64 id)
        {
            var persona = _common.TraePersona();
            if (persona.Perfil.NivelEjercito==false && persona.EsAdministrador==false)
            {
                AddPageAlerts(PageAlertType.Error, "No tiene Permisos para Esta Operacion!!!");
                return RedirectToAction("Index", "Legajos");
            }
            var legajo = Context.Personas.Find(id);
            legajo.Baja = DateTime.Now;
            legajo.UsuarioActualizador = persona;
            legajo.FechaHoraActualizacion = DateTime.Now;
            legajo.NOU = 0;
            Context.Personas.Update(legajo);
            Context.SaveChanges();
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && (x.FechaCierreCargaNovedades >= DateTime.Now || _common.TraePersona().Perfil.CGE == true || _common.TraePersona().EsAdministrador == true || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0));
            var evento = new PersonasEventos();
            evento.Liquidacion = liquidacion;
            evento.Persona = legajo;
            evento.FechaHora = DateTime.Now;
            evento.Tipo = Context.TiposEventos.Find(4);
            evento.Usuario = persona;
            evento.IP = common.TraeIP(Request);
            evento.Descripcion = "Baja Legajo: " + legajo.Categoria.Nombre + " - DNI: " + legajo.DNI.ToString() + " - Apellido y Nombres: " + legajo.Apellido + ", " + legajo.Nombres + " - Fecha de Nacimiento: " + legajo.FechaNacimiento.ToString("dd/MM/yyyy") + " - Fecha de Ingreso: " + legajo.FechaIngreso.ToString("dd/MM/yyyy") + " - Unidad: " + legajo.Unidad.Codigo + " " + legajo.Unidad.Nombre;
            evento.Usuario = persona;
            var eventoanterior = Context.PersonasVersiones.OrderByDescending(x => x.Id).FirstOrDefault(x => x.Persona.Id == evento.Persona.Id);
            if (eventoanterior != null)
            {
                evento.PersonaAnterior = eventoanterior;
            }
            Context.PersonasEventos.Add(evento);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Persona Dada De Baja Correctamente!");
            return RedirectToAction(nameof(Index));
        }
        [ValidarPermisos]
        public ActionResult _CreateConcepto(Int64 Id)
        {
            var admin = _common.TraePersona();
            ViewBag.Conceptos = Context.ConceptosHaberes.OrderBy(x => x.Nombre).OrderBy(x => x.Codigo).ThenBy(x => x.SubCodigo).Where(x=>x.NovedadesPersonas==true || admin.EsAdministrador|| admin.Perfil.NivelEjercito ).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + g.SubCodigo + " - " + g.Nombre, Value = g.Id.ToString() });
            var concepto = new PersonasConceptos();
            concepto.Persona = Context.Personas.Find(Id);
            concepto.Liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && (x.FechaCierreCargaNovedades >= DateTime.Now || _common.TraePersona().Perfil.CGE == true || _common.TraePersona().EsAdministrador == true || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0));
            concepto.Desde = concepto.Liquidacion.FechaPeriodoInicio;
            concepto.Hasta = concepto.Liquidacion.FechaPeriodoFinal;
            return PartialView(concepto);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _CreateConcepto(PersonasConceptos concepto, Int64 PersonaId, IFormFile documentacion)
        {
            var persona = _common.TraePersona();
            concepto.Id = 0;
            concepto.UsuarioActualizador = persona;
            concepto.Conceptos = Context.ConceptosHaberes.Find(concepto.Conceptos.Id);
            concepto.Persona = Context.Personas.Find(concepto.Persona.Id);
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
            if (concepto.Valor > escala.ValorControlConceptos && escala.ValorControlConceptos>0)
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
            if (_common.TraePersona().Perfil.NivelEjercito == true)
            {
                concepto.Liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            }
            else
            {
                var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && (x.FechaCierreCargaNovedades >= DateTime.Now || _common.TraePersona().Perfil.CGE == true || _common.TraePersona().EsAdministrador == true || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0));
                if (liquidacion == null)
                {
                    AddPageAlerts(PageAlertType.Error, "No es Posible Agregar Concepto Ya Que La Liquidacion esta Cerrada !!!");
                    return RedirectToAction("index");
                }
                concepto.Liquidacion = liquidacion;
            }
            concepto.FechaHoraActualizacion = DateTime.Now;
            var existente = Context.PersonasConceptos.FirstOrDefault(x => x.Persona.Id == PersonaId && x.Conceptos.Id == concepto.Conceptos.Id && x.Liquidacion.Id == concepto.Liquidacion.Id && x.FechaBaja == null && x.DesdeOrigen == concepto.DesdeOrigen && x.HastaOrigen == concepto.HastaOrigen && x.Rechazado == null);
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
            return RedirectToAction("Index", "Legajos");
        }

        [ValidarPermisos]
        public ActionResult _EditConcepto(int Id)
        {
            var admin = _common.TraePersona();
            var concepto = Context.PersonasConceptos.Find(Id);
            ViewBag.Conceptos = Context.ConceptosHaberes.OrderBy(x => x.Nombre).OrderBy(x => x.Codigo).ThenBy(x => x.SubCodigo).Where(x=>x.NovedadesPersonas==true || x.Id==concepto.Conceptos.Id || admin.EsAdministrador || admin.Perfil.NivelEjercito==true).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + g.SubCodigo + " - " + g.Nombre, Value = g.Id.ToString() });
            return PartialView(concepto);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _EditConcepto(PersonasConceptos concepto, Int64 PersonaId, IFormFile documentacion, bool Confirmacion)
        {
            var conceptoactualiza = Context.PersonasConceptos.Find(concepto.Id);
            if (_common.TraePersona().Perfil.NivelEjercito == true)
            {
                conceptoactualiza.Liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            }
            else
            {
                var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && (x.FechaCierreCargaNovedades >= DateTime.Now || _common.TraePersona().Perfil.CGE == true || _common.TraePersona().EsAdministrador == true || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0));
                if (liquidacion == null)
                {
                    AddPageAlerts(PageAlertType.Error, "No es Posible Agregar Concepto Ya Que La Liquidacion esta Cerrada !!!");
                    return RedirectToAction("index");
                }
                conceptoactualiza.Liquidacion = liquidacion;
            }
            conceptoactualiza.FechaBaja = DateTime.Now;
            conceptoactualiza.Anulaconcepto = concepto.Anulaconcepto;
            var persona = _common.TraePersona();
            var conceptonuevo = new PersonasConceptos();
            ViewBag.Confirmacion = false;
            conceptonuevo.Liquidacion = conceptoactualiza.Liquidacion;
            conceptonuevo.Persona = conceptoactualiza.Persona;
            conceptonuevo.UsuarioActualizador = persona;
            conceptonuevo.Conceptos = Context.ConceptosHaberes.Find(concepto.Conceptos.Id);
            conceptonuevo.DocumentacionRespaldatoria = conceptoactualiza.DocumentacionRespaldatoria;
            conceptonuevo.Anulaconcepto = conceptoactualiza.Anulaconcepto;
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
            if (conceptonuevo.Valor > escala.ValorControlConceptos && escala.ValorControlConceptos>0)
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
            var existente = Context.PersonasConceptos.FirstOrDefault(x => x.Persona.Id == conceptonuevo.Persona.Id && x.Conceptos.Id == conceptonuevo.Conceptos.Id && x.Liquidacion.Id == conceptonuevo.Liquidacion.Id && x.FechaBaja == null && x.Id != conceptoactualiza.Id && x.DesdeOrigen == conceptoactualiza.DesdeOrigen && x.HastaOrigen == conceptoactualiza.HastaOrigen && x.Rechazado == null);
            if (existente != null)
            {
                AddPageAlerts(PageAlertType.Error, "No es Posible Agregar esta Novedad Ya Existe Este Concepto en Este Periodo!!!");
                return RedirectToAction("index");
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
            return RedirectToAction("Index", "Legajos");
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
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && (_common.TraePersona().Perfil.CGE == true || _common.TraePersona().EsAdministrador == true || x.FechaCierreCargaNovedades >= DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0));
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
            evento.ConceptoNuevo = d;
            evento.Autorizable = true;
            Context.PersonasEventos.Add(evento);
            if (evento.ConceptoAnterior != null)
            {
                var eventoanterior = Context.PersonasEventos.FirstOrDefault(x => x.ConceptoNuevo.Id == evento.ConceptoAnterior.Id);
                if (eventoanterior != null)
                {
                    eventoanterior.Autorizable = false;
                    Context.PersonasEventos.Update(eventoanterior);
                }
            }
            Context.SaveChanges();
            return RedirectToAction("Index", "Legajos");
        }
        [ValidarPermisos]
        public ActionResult _CreateFamiliar(Int64 Id)
        {
            ViewBag.Parentescos = Context.Parentescos.OrderBy(x => x.Nombre).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.NivelesEscolaridad = Context.NivelesEscolaridad.OrderBy(x => x.Nombre).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            var familiar = new Familiares();
            familiar.Persona = Context.Personas.Find(Id);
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
            var familiaresccd = Context.Familiares.Where(x => x.Persona.Id == Personaactualiza.Id && x.FechaBaja == null && x.Convive == true);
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
            Context.Personas.Update(Personaactualiza);
            Context.SaveChanges();
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && (x.FechaCierreCargaNovedades >= DateTime.Now || _common.TraePersona().Perfil.CGE == true || _common.TraePersona().EsAdministrador == true || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0));
            var evento = new PersonasEventos();
            evento.Liquidacion = liquidacion;
            evento.Persona = familiar.Persona;
            evento.FechaHora = DateTime.Now;
            evento.Tipo = Context.TiposEventos.Find(5);
            evento.Usuario = persona;
            evento.IP = common.TraeIP(Request);
            evento.DocumentoRespaldatorio = familiar.Documentacion;
            evento.Descripcion = "Agrega Familiar: " + familiar.Apellido + ", " + familiar.Nombres + " - " + familiar.Parentesco.Nombre + " - " + familiar.NielEscolaridad.Nombre;
            evento.Usuario = persona;
            evento.FamiliarNuevo = familiar;
            evento.Autorizable = true;
            Context.PersonasEventos.Add(evento);
            Context.SaveChanges();
            return RedirectToAction("Index", "Legajos");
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
            d.FechaBaja = DateTime.Now;
            var familiarnuevo = new Familiares();
            familiarnuevo.Persona = d.Persona;
            familiarnuevo.Apellido = familiar.Apellido;
            familiarnuevo.Cuil = familiar.Cuil;
            familiarnuevo.Discapacidad = familiar.Discapacidad;
            familiarnuevo.FechaCasamiento = familiar.FechaCasamiento;
            familiarnuevo.FechaNacimiento = familiar.FechaNacimiento;
            familiarnuevo.Nombres = familiar.Nombres;
            familiarnuevo.ConEmbargo = familiar.ConEmbargo;
            familiarnuevo.NumeroDocumento = familiar.NumeroDocumento;
            familiarnuevo.Discapacidad = familiar.Discapacidad;
            familiarnuevo.Ocupacion = familiar.Ocupacion;
            familiarnuevo.HaberBruto = familiar.HaberBruto;
            familiarnuevo.Parentesco = Context.Parentescos.Find(familiar.Parentesco.Id);
            familiarnuevo.UsuarioActualizador = persona;
            familiarnuevo.FechaHoraActualizacion = DateTime.Now;
            familiarnuevo.NielEscolaridad = Context.NivelesEscolaridad.Find(familiar.NielEscolaridad.Id);
            familiarnuevo.Convive = familiar.Convive;
            if (documentacion != null)
            {
                var memoryStream = new MemoryStream();
                documentacion.CopyTo(memoryStream);
                familiarnuevo.Documentacion = memoryStream.ToArray();
            }
            Context.Familiares.Update(d);
            Context.Familiares.Add(familiarnuevo);
            var Personaactualiza = Context.Personas.Find(d.Persona.Id);
            Context.SaveChanges();
            var familiaresccd = Context.Familiares.Where(x => x.Persona.Id == Personaactualiza.Id && x.FechaBaja == null && x.Convive == true);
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
                    else if (familiarccd.Parentesco.Esposa == true)
                    {
                        Personaactualiza.CantidadPersonasCCD = Personaactualiza.CantidadPersonasCCD + 1;
                    }
                }
            }
            Context.Personas.Update(Personaactualiza);
            Context.SaveChanges();
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && (x.FechaCierreCargaNovedades >= DateTime.Now || _common.TraePersona().Perfil.CGE == true || _common.TraePersona().EsAdministrador == true || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0));
            var evento = new PersonasEventos();
            evento.Liquidacion = liquidacion;
            evento.Persona = familiarnuevo.Persona;
            evento.FechaHora = DateTime.Now;
            evento.Tipo = Context.TiposEventos.Find(6);
            evento.Usuario = persona;
            evento.IP = common.TraeIP(Request);
            evento.DocumentoRespaldatorio = familiarnuevo.Documentacion;
            evento.Descripcion = "Edita Familiar: " + familiarnuevo.Apellido + ", " + familiarnuevo.Nombres + " - " + familiarnuevo.Parentesco.Nombre + " - " + familiarnuevo.NielEscolaridad.Nombre;
            evento.Usuario = persona;
            evento.FamiliarNuevo = familiarnuevo;
            evento.FamiliarAnterior = d;
            evento.Autorizable = true;
            Context.PersonasEventos.Add(evento);
            Context.SaveChanges();
            return RedirectToAction("Index", "Legajos");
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
            Context.SaveChanges();
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && (x.FechaCierreCargaNovedades >= DateTime.Now || _common.TraePersona().Perfil.CGE == true || _common.TraePersona().EsAdministrador == true || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0));
            var evento = new PersonasEventos();
            evento.Liquidacion = liquidacion;
            evento.Persona = d.Persona;
            evento.FechaHora = DateTime.Now;
            evento.Tipo = Context.TiposEventos.Find(9);
            evento.Usuario = persona;
            evento.IP = common.TraeIP(Request);
            evento.DocumentoRespaldatorio = d.Documentacion;
            evento.Descripcion = "Anula Familiar: " + d.Apellido + ", " + d.Nombres + " - " + d.Parentesco.Nombre + " - " + d.NielEscolaridad.Nombre;
            evento.Usuario = persona;
            evento.FamiliarAnterior = d;
            evento.Autorizable = true;
            Context.PersonasEventos.Add(evento);
            var Personaactualiza = Context.Personas.Find(d.Persona.Id);
            Context.SaveChanges();
            Personaactualiza.CantidadPersonasCCD = Context.Familiares.Count(x => x.Persona.Id == Personaactualiza.Id && x.Convive == true) + 1;
            Context.Personas.Update(Personaactualiza);
            Context.SaveChanges();
            return RedirectToAction("Index", "Legajos");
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
            return RedirectToAction("Index", "Legajos");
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
        [ValidarPermisos]
        public ActionResult _TipoBaja(DateTime? FechaBaja)
        {
            var persona = new Personas();
            persona.BajaReal = FechaBaja;
            ViewBag.TiposBaja = Context.TiposBajas.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(persona);
        }
        [ValidarPermisos]
        public ActionResult VerDocumento(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public ActionResult _VerAcreditaciones(int LegajoId)
        {
            @ViewBag.LegajoId = LegajoId;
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
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public ActionResult TraeDocumentoEvento(int Id)
        {
            return new FileContentResult(Context.PersonasEventos.Find(Id).DocumentoRespaldatorio, "application/pdf");
        }
        [ValidarPermisos]
        public ActionResult VerDocumentos(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public ActionResult TraeDocumento(int Id)
        {
            return new FileContentResult(Context.PersonasEventos.Find(Id).DocumentoRespaldatorio, "application/pdf");
        }

        [ValidarPermisos]
        public ActionResult _Renglones(int PersonaId, int LiquidacionId)
        {
            ViewBag.PersonalId = PersonaId;
            ViewBag.LiquidacionId = LiquidacionId;
            return PartialView();
        }
        [ValidarPermisos]
        public ActionResult _LiquidaIndividual(int PersonaId)
        {
            var cabecera = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && x.FechaPublicacionDGAF == null);
            var liquidacion = Context.LiquidacionesPersonas.OrderByDescending(x => x.Id).FirstOrDefault(x => x.Persona.Id == PersonaId && x.Liquidacion.Id==cabecera.Id);
            int LiquidacionId = cabecera.Id;
            ViewBag.PersonalId = PersonaId;
            ViewBag.LiquidacionId = liquidacion.Id;
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            var persona = liquidacion.Persona.Id;
            if (liquidacion.Persona.Baja < liquidacion.Liquidacion.FechaPeriodoInicio && liquidacion.Persona.Baja != null)
            {
                Context.CertificacionesGanancias.Remove(Context.CertificacionesGanancias.FirstOrDefault(x => x.LiquidacionPersona.Id == liquidacion.Id));
                var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == liquidacion.Id);
                Context.LiquidacionesRenglones.RemoveRange(renglones);
                Context.LiquidacionesPersonas.Remove(liquidacion);
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Error, "Persona No Liquidable Dada de Baja en Liquidaciones Previa!!!");
                return RedirectToAction("index");
            }
            else
            {
                if (liquidacion.Liquidacion.LiquidandoGlobal == null)
                {
                    if (liquidacion.Liquidacion.FechaPublicacionDGAF == null)
                    {
                        if (liquidacion.Liquidacion.Tipo.Id != 7)
                        {
                            servicio.LiquidaHaberes(liquidacion.Liquidacion.Id, liquidacion.Persona.Id, 0, 0);
                        }
                        Context.SaveChanges();
                        servicio.ProcesaFinal(liquidacion.Persona.Id, liquidacion.Liquidacion.Id);
                        if ((liquidacion.Liquidacion.Tipo.Principal == true || liquidacion.LiquidaHaberesComplementaria == true || liquidacion.Liquidacion.Tipo.Id == 7) && liquidacion.Persona.Id == Context.LiquidacionesPersonas.OrderBy(x => x.Persona.NOU).FirstOrDefault(x => x.Persona.Id == PersonaId).Persona.Id)
                        {
                            Context.LiquidacionesRenglones.RemoveRange(Context.LiquidacionesRenglones.Where(x => x.Persona.Id == liquidacion.Id && x.Concepto.SubCodigo.Trim() == "" && (x.Concepto.Codigo == 300 || x.Concepto.Codigo == 5300)));
                            List<string> Lista = new List<string>();
                            Lista.Add(liquidacion.Persona.Cuil);
                            servicio.LiquidaGanancias(LiquidacionId, Lista);
                            servicio.ProcesaEmbargosConGanancias(liquidacion.Id, LiquidacionId);
                        }
                    }
                }
                else
                {
                    AddPageAlerts(PageAlertType.Error, "Lioquidando Haberes Global Espere Unos Minutos!!!");
                    return RedirectToAction("index");
                }
            }
            return PartialView();
        }

        [ValidarPermisos]
        public ActionResult RenglonesIndividualDataTable(int PersonaId, int LiquidacionId)
        {
            var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == LiquidacionId && x.Concepto.Signo <= 2).OrderBy(x => x.Concepto.Codigo).ThenBy(x => x.Concepto.SubCodigo).Select(x => new LiquidacionesRenglonesDTO { Concepto = x.Concepto.Codigo.ToString().PadLeft(4, '0'), SubConcepto = x.Concepto.SubCodigo, Descripcion = x.Concepto.Nombre, Id = x.Id, Observaciones = x.Observaciones, Ingresos = ((x.Concepto.Haber == true) ? x.Importe : 0) * (x.Concepto.Signo == 1 ? 1 : -1), Egresos = ((x.Concepto.Debe == true) ? x.Importe : 0) * (x.Concepto.Signo == 2 ? 1 : -1), Orden = 0 }).ToList();
            renglones.Add(new LiquidacionesRenglonesDTO { Orden = 2, SubConcepto = "", Descripcion = "Subtotales", Ingresos = renglones.Sum(x => x.Ingresos), Egresos = renglones.Sum(x => x.Egresos) });
            renglones.Add(new LiquidacionesRenglonesDTO { Orden = 3, SubConcepto = "", Descripcion = "Neto a Cobrar", Egresos = renglones.Where(x => x.Orden == 0).Sum(x => x.Ingresos) - renglones.Where(x => x.Orden == 0).Sum(x => x.Egresos) });
            return DataTable(renglones.AsQueryable());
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
                var personas = Context.Personas.Where(x => x.Categoria.LiquidaHaberes == true && (x.Unidad.ULH.Id == persona.Unidad.ULH.Id || persona.EsAdministrador == true || persona.Perfil.NivelEjercito==true) && x.FechaAltaProvisoria == null && x.Apellido.Contains(apellido) && x.Nombres.Contains(nombres)).Select(x => new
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
                var personas = Context.Personas.Where(x => x.Categoria.LiquidaHaberes == true && (x.Unidad.ULH.Id == persona.Unidad.ULH.Id || persona.EsAdministrador == true || persona.Perfil.NivelEjercito==true) && x.FechaAltaProvisoria == null && x.DNI == DNI).Select(x => new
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
        public IActionResult _DescargaPlantillaLegajos()
        {
            return File("/Plantillas/PlantillaLegajos.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaLegajos.xlsx");
        }
        [ValidarPermisos]
        public IActionResult _DescargaPlantilla()
        {
            return File("/Plantillas/PlantillaActualizaGrado.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaActualizaGrado.xlsx");
        }
        [ValidarPermisos]
        public IActionResult _DescargaPlantillaCiviles()
        {
            return File("/Plantillas/PlantillaActualizaCategoria.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaActualizaCategoriaCiviles.xlsx");
        }
        [ValidarPermisos]
        public ActionResult _ImportaDesdeExcel()
        {
            ImportaExcelDTO importa = new ImportaExcelDTO();
            return PartialView(importa);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _ImportaDesdeExcel(ImportaExcelDTO parametros, IFormFile excel)
        {
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && (x.FechaCierreCargaNovedades > DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0)).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            if (_common.TraePersona().Perfil.NivelEjercito == true)
            {
                liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            }
            else
            {
                AddPageAlerts(PageAlertType.Error, "Periodo Cerrado - Proximamente se Habilitara la Subida del Proximo Periodo!!!");
                return RedirectToAction("Index");
            }
            var memoryStream = new MemoryStream();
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
                        persona = Context.Personas.FirstOrDefault(x => (x.Baja == null || x.Baja > DateTime.Now) && x.FechaAltaProvisoria == null && x.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                        if (persona == null)
                        {
                            persona = Context.Personas.FirstOrDefault(x => (x.Baja == null || x.Baja > DateTime.Now) && x.FechaAltaProvisoria == null && x.NOU == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                            if (persona == null)
                            {
                                AddPageAlerts(PageAlertType.Error, "Persona Inexistente:" + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                                return RedirectToAction("Index");
                            }
                        }
                    }
                    catch
                    {
                        AddPageAlerts(PageAlertType.Error, "Error en Columna DNI - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                    if (persona.Categoria==null)
                    {
                        AddPageAlerts(PageAlertType.Error, "Error en Columna DNI - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                    if (persona.Categoria.Escalafon.Militar == true)
                    {
                        var evento = new PersonasEventos();
                        if (parametros.ActualizaGrados == true)
                        {
                            var grado = Context.Categorias.FirstOrDefault();
                            try
                            {
                                int gradocodigo = 0;
                                Int32.TryParse(workSheet.Cells[renglon, 2].Value.ToString(), out gradocodigo);
                                if (gradocodigo > 0)
                                {
                                    grado = Context.Categorias.FirstOrDefault(x => x.CodigoCGE == gradocodigo);
                                }
                                else
                                {
                                    grado = Context.Categorias.FirstOrDefault(x => x.Abreviatura == workSheet.Cells[renglon, 2].Value.ToString().Trim());
                                    if (grado == null)
                                    {
                                        grado = Context.Categorias.FirstOrDefault(x => x.Nombre == workSheet.Cells[renglon, 2].Value.ToString().Trim());
                                    }
                                }
                                if (grado == null)
                                {
                                    AddPageAlerts(PageAlertType.Error, "Grado Inexistente:" + workSheet.Cells[renglon, 2].Value.ToString() + workSheet.Cells[renglon, 3].Value.ToString() + " - Renglon: " + renglon.ToString());
                                    return RedirectToAction("Index");
                                }
                                evento.Descripcion = "Actualiza Grado  " + grado.CodigoCGE.ToString() + " - " + grado.Abreviatura + " - Anterior: " + persona.Categoria.CodigoCGE.ToString() + " - " + persona.Categoria.Abreviatura;
                                persona.FechaUltimoAscenso = Convert.ToDateTime(workSheet.Cells[renglon, 3].Value);
                                persona.Categoria = grado;
                            }
                            catch
                            {
                                AddPageAlerts(PageAlertType.Error, "Error en Columna Grado - Renglon: " + renglon.ToString());
                                return RedirectToAction("Index");
                            }
                        }
                        if (parametros.ActualizaEspecialidades == true)
                        {
                            var arma = Context.ArmasEspecialidades.FirstOrDefault();
                            try
                            {
                                int armacodigo = 0;
                                Int32.TryParse(workSheet.Cells[renglon, 4].Value.ToString(), out armacodigo);
                                if (armacodigo > 0)
                                {
                                    arma = Context.ArmasEspecialidades.FirstOrDefault(x => x.Id == armacodigo);
                                }
                                else
                                {
                                    arma = Context.ArmasEspecialidades.FirstOrDefault(x => x.Abreviatura == workSheet.Cells[renglon, 4].Value.ToString().Trim());
                                    if (arma == null)
                                    {
                                        arma = Context.ArmasEspecialidades.FirstOrDefault(x => x.Nombre == workSheet.Cells[renglon, 4].Value.ToString().Trim());
                                    }
                                }
                                if (arma != null)
                                {
                                    evento.Descripcion = evento.Descripcion + " - Arma Anterior: " + persona.ArmaEspecialidad.Nombre + " - Nueva: " + arma.Nombre;
                                    persona.ArmaEspecialidad = arma;
                                }
                            }
                            catch
                            {
                                AddPageAlerts(PageAlertType.Error, "Error en Columna Arma / Expecialidad - Renglon: " + renglon.ToString());
                                return RedirectToAction("Index");
                            }
                        }
                        if (parametros.ActualizaDestinos == true)
                        {
                            var unidad = Context.Unidades.FirstOrDefault();
                            try
                            {
                                string unidadcodigo = workSheet.Cells[renglon, 5].Value.ToString();
                                unidad = Context.Unidades.FirstOrDefault(x => x.Codigo == unidadcodigo);
                                if (unidad != null)
                                {
                                    evento.Descripcion = evento.Descripcion + " - Unidad Anterior: " + persona.Unidad.Nombre + " - Nueva: " + unidad.Nombre;
                                    persona.Unidad = unidad;
                                }
                            }
                            catch
                            {
                                AddPageAlerts(PageAlertType.Error, "Error en Columna Unidad - Renglon: " + renglon.ToString());
                                return RedirectToAction("Index");
                            }
                        }
                        try
                        {
                            evento.Persona = persona;
                            evento.Aprobado = DateTime.Now;
                            evento.UsuarioAprobador = _common.TraePersona();
                            evento.FechaHora = DateTime.Now;
                            evento.Tipo = Context.TiposEventos.Find(4);
                            evento.Liquidacion = liquidacion;
                            evento.Usuario = _common.TraePersona();
                            evento.IP = common.TraeIP(Request);
                            evento.Usuario = usuario;
                            evento.Autorizable = true;
                            Context.Personas.Update(persona);
                            Context.PersonasEventos.Add(evento);
                            Context.SaveChanges();
                        }
                        catch
                        {
                            AddPageAlerts(PageAlertType.Error, "Fila Incorrecta DNI: " + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                    }
                    else
                    {
                        AddPageAlerts(PageAlertType.Error, "Personal No Militar DNI: " + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                }
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Success, (iRowCnt - 2).ToString() + " Actualizacion de Grados Importadas Con Exito!!!!");
                return RedirectToAction("Index");
            }
        }
        [ValidarPermisos]
        public ActionResult _ImportaDesdeExcelCiviles()
        {
            ImportaExcelDTO importa = new ImportaExcelDTO();
            return PartialView(importa);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _ImportaDesdeExcelCiviles(ImportaExcelDTO parametros, IFormFile excel)
        {
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && (x.FechaCierreCargaNovedades > DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0)).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            if (_common.TraePersona().Perfil.NivelEjercito == true)
            {
                liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            }
            else
            {
                AddPageAlerts(PageAlertType.Error, "Periodo Cerrado - Proximamente se Habilitara la Subida del Proximo Periodo!!!");
                return RedirectToAction("Index");
            }
            var memoryStream = new MemoryStream();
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
                        persona = Context.Personas.FirstOrDefault(x => (x.Baja == null || x.Baja > DateTime.Now) && x.FechaAltaProvisoria == null && x.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                        if (persona == null)
                        {
                            persona = Context.Personas.FirstOrDefault(x => (x.Baja == null || x.Baja > DateTime.Now) && x.FechaAltaProvisoria == null && x.NOU == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                            if (persona == null)
                            {
                                AddPageAlerts(PageAlertType.Error, "Persona Inexistente:" + workSheet.Cells[renglon, 10].Value.ToString() + " - Renglon: " + renglon.ToString());
                                return RedirectToAction("Index");
                            }
                        }
                    }
                    catch
                    {
                        AddPageAlerts(PageAlertType.Error, "Error en Columna DNI - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                    if (parametros.ActualizaDestinos == true)
                    {
                        var unidad = Context.Unidades.FirstOrDefault();
                        try
                        {
                            string unidadcodigo = "";
                            unidadcodigo = workSheet.Cells[renglon, 4].Value.ToString();
                            if (unidadcodigo != null)
                            {
                                unidad = Context.Unidades.FirstOrDefault(x => x.Codigo == unidadcodigo);
                            }
                            if (unidad == null)
                            {
                                AddPageAlerts(PageAlertType.Error, "Unidad Inexistente:" + workSheet.Cells[renglon, 4].Value.ToString() + " - Renglon: " + renglon.ToString());
                                return RedirectToAction("Index");
                            }
                        }
                        catch
                        {
                            AddPageAlerts(PageAlertType.Error, "Error en Columna Unidad - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                        try
                        {
                            if (persona.Categoria.Escalafon.Militar == false)
                            {
                                var evento = new PersonasEventos();
                                evento.Descripcion = "Actualiza Unidad  " + unidad.Nombre + " - Anterior: " + persona.Unidad.Nombre;
                                persona.FechaUltimoAscenso = Convert.ToDateTime(workSheet.Cells[renglon, 3].Value);
                                persona.Unidad = unidad;
                                Context.Personas.Update(persona);
                                evento.Persona = persona;
                                evento.Aprobado = DateTime.Now;
                                evento.UsuarioAprobador = _common.TraePersona();
                                evento.FechaHora = DateTime.Now;
                                evento.Tipo = Context.TiposEventos.Find(4);
                                evento.Liquidacion = liquidacion;
                                evento.Usuario = _common.TraePersona();
                                evento.IP = common.TraeIP(Request);
                                evento.Usuario = usuario;
                                evento.Autorizable = true;
                                Context.PersonasEventos.Add(evento);
                                Context.SaveChanges();
                            }
                            else
                            {
                                AddPageAlerts(PageAlertType.Error, "Personal No Civil DNI: " + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                                return RedirectToAction("Index");
                            }
                        }
                        catch
                        {
                            AddPageAlerts(PageAlertType.Error, "Fila Incorrecta DNI: " + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                    }
                    if (parametros.ActualizaGrados == true)
                    {
                        var grado = Context.Categorias.FirstOrDefault();
                        try
                        {
                            int gradocodigo = 0;
                            Int32.TryParse(workSheet.Cells[renglon, 2].Value.ToString(), out gradocodigo);
                            if (gradocodigo > 0)
                            {
                                grado = Context.Categorias.FirstOrDefault(x => x.CodigoCGE == gradocodigo);
                            }
                            else
                            {
                                grado = Context.Categorias.FirstOrDefault(x => x.Abreviatura == workSheet.Cells[renglon, 2].Value.ToString().Trim());
                                if (grado == null)
                                {
                                    grado = Context.Categorias.FirstOrDefault(x => x.Nombre == workSheet.Cells[renglon, 2].Value.ToString().Trim());
                                }
                            }
                            if (grado == null)
                            {
                                AddPageAlerts(PageAlertType.Error, "Grado Inexistente:" + workSheet.Cells[renglon, 2].Value.ToString() + workSheet.Cells[renglon, 3].Value.ToString() + " - Renglon: " + renglon.ToString());
                                return RedirectToAction("Index");
                            }
                        }
                        catch
                        {
                            AddPageAlerts(PageAlertType.Error, "Error en Columna Grado - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                        try
                        {
                            if (persona.Categoria.Escalafon.Militar == false)
                            {
                                var evento = new PersonasEventos();
                                evento.Descripcion = "Actualiza Categoria  " + grado.CodigoCGE.ToString() + " - " + grado.Abreviatura + " - Anterior: " + persona.Categoria.CodigoCGE.ToString() + " - " + persona.Categoria.Abreviatura;
                                try
                                {
                                    persona.FechaUltimoAscenso = Convert.ToDateTime(workSheet.Cells[renglon, 3].Value);
                                }
                                catch
                                {
                                    AddPageAlerts(PageAlertType.Error, "Fecha Ultimo Ascenso Incorrecto DNI: " + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                                    return RedirectToAction("Index");
                                }
                                persona.Categoria = grado;
                                Context.Personas.Update(persona);
                                evento.Persona = persona;
                                evento.Aprobado = DateTime.Now;
                                evento.UsuarioAprobador = _common.TraePersona();
                                evento.FechaHora = DateTime.Now;
                                evento.Tipo = Context.TiposEventos.Find(4);
                                evento.Liquidacion = liquidacion;
                                evento.Usuario = _common.TraePersona();
                                evento.IP = common.TraeIP(Request);
                                evento.Usuario = usuario;
                                evento.Autorizable = true;
                                Context.PersonasEventos.Add(evento);
                                Context.SaveChanges();
                            }
                            else
                            {
                                AddPageAlerts(PageAlertType.Error, "Personal No Civil DNI: " + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                                return RedirectToAction("Index");
                            }
                        }
                        catch
                        {
                            AddPageAlerts(PageAlertType.Error, "Fila Incorrecta DNI: " + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                    }
                    if (parametros.ActualizaEspecialidades == true)
                    {
                        try
                        {
                            var horas = 0;
                            Int32.TryParse(workSheet.Cells[renglon, 5].Value.ToString(), out horas);
                            persona.CantidadHorasDocente = horas;
                        }
                        catch
                        {
                            AddPageAlerts(PageAlertType.Error, "Error en Columna Horas - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                        try
                        {
                            var evento = new PersonasEventos();
                            evento.Descripcion = "Actualiza Horas Docente " + persona.CantidadHorasDocente.ToString();
                            Context.Personas.Update(persona);
                            evento.Persona = persona;
                            evento.Aprobado = DateTime.Now;
                            evento.UsuarioAprobador = _common.TraePersona();
                            evento.FechaHora = DateTime.Now;
                            evento.Tipo = Context.TiposEventos.Find(4);
                            evento.Liquidacion = liquidacion;
                            evento.Usuario = _common.TraePersona();
                            evento.IP = common.TraeIP(Request);
                            evento.Usuario = usuario;
                            evento.Autorizable = true;
                            Context.PersonasEventos.Add(evento);
                            Context.SaveChanges();
                        }
                        catch
                        {
                            AddPageAlerts(PageAlertType.Error, "Fila Incorrecta DNI: " + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                    }
                }
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Success, (iRowCnt - 2).ToString() + " Actualizacion de Categorias Civiles Importadas Con Exito!!!!");
                return RedirectToAction("Index");
            }
        }

        [ValidarPermisos]
        public ActionResult _Importar()
        {
            ImportaExcelDTO importa = new ImportaExcelDTO();
            return PartialView(importa);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Importar(ImportaExcelDTO parametros, IFormFile excel)
        {
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && (x.FechaCierreCargaNovedades > DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0)).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            if (_common.TraePersona().Perfil.NivelEjercito == true)
            {
                liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            }
            else
            {
                AddPageAlerts(PageAlertType.Error, "Periodo Cerrado - Proximamente se Habilitara la Subida del Proximo Periodo!!!");
                return RedirectToAction("Index");
            }
            var memoryStream = new MemoryStream();
            DateTime novedadmasiva = DateTime.Now;
            excel.CopyTo(memoryStream);
            var usuario = _common.TraePersona();
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    try
                    {
                        Personas persona = new Personas();
                        var evento = new PersonasEventos();
                        Int64 DNI = 0;
                        Int64.TryParse(workSheet.Cells[renglon, 1].Value.ToString().Replace(".",""), out DNI);
                        if (DNI == 0)
                        {
                            AddPageAlerts(PageAlertType.Error, "Error en Columna DNI - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                        var existente = Context.Personas.FirstOrDefault(x => x.DNI == DNI && x.Baja == null && x.NOU > 0 && x.FechaAltaProvisoria == null);
                        if (existente != null)
                        {
                            AddPageAlerts(PageAlertType.Error, "Error DNI Ya Existente - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                        persona.DNI = DNI;
                        persona.Apellido = workSheet.Cells[renglon, 2].Value.ToString();
                        persona.Nombres = workSheet.Cells[renglon, 3].Value.ToString();
                        var unidad = Context.Unidades.FirstOrDefault(x => x.Codigo == workSheet.Cells[renglon, 4].Value.ToString());
                        if (unidad == null)
                        {
                            AddPageAlerts(PageAlertType.Error, "Error Unidad Inexistente - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                        persona.Unidad = unidad;
                        int categoria = 0;
                        int.TryParse(workSheet.Cells[renglon, 5].Value.ToString(), out categoria);
                        var grado = Context.Categorias.FirstOrDefault(x => x.CodigoCGE == categoria);
                        if (grado == null)
                        {
                            AddPageAlerts(PageAlertType.Error, "Error Grado Inexistente - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                        persona.Categoria = grado;
                        string sexo = workSheet.Cells[renglon, 6].Value.ToString();
                        if (sexo != "F" && sexo != "M")
                        {
                            AddPageAlerts(PageAlertType.Error, "Error Sexo Inexistente - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                        persona.Sexo = Context.TiposSexo.FirstOrDefault(x => x.CodigoBNA == sexo);
                        string estadocivil = workSheet.Cells[renglon, 7].Value.ToString();
                        if (estadocivil != "C" && estadocivil != "S" && estadocivil != "V")
                        {
                            AddPageAlerts(PageAlertType.Error, "Error Estado Civil Inexistente - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                        persona.EstadoCivil = Context.TiposEstadosCiviles.FirstOrDefault(x => x.CodigoBNA == estadocivil);
                        persona.FechaNacimiento = Convert.ToDateTime(workSheet.Cells[renglon, 8].Value);
                        string cuil = workSheet.Cells[renglon, 9].Value.ToString().Replace("-","");
                        if (common.validacuit(cuil, persona.DNI) == false)
                        {
                            AddPageAlerts(PageAlertType.Error, "Cuil Invalido - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                        persona.Cuil = cuil;
                        persona.FechaIngreso = Convert.ToDateTime(workSheet.Cells[renglon, 10].Value);
                        if (workSheet.Cells[renglon, 11].Value!=null)
                        {
                            persona.NumeroFichaSeguro = Convert.ToInt32(workSheet.Cells[renglon, 11].Value.ToString());
                            persona.NumerosFichaSeguros = workSheet.Cells[renglon, 11].Value.ToString();
                        }

                        persona.NOU = Convert.ToInt32(persona.DNI.ToString().Substring(0, 7));
                        while (Context.Personas.Count(x => x.NOU == persona.NOU && x.Id != usuario.Id) > 0)
                        {
                            persona.NOU = persona.NOU + 1;
                        }
                        persona.Perfil = Context.Perfiles.Find(2);
                        persona.TipoDocumento = Context.TiposDocumento.Find(1);
                        persona.ArmaEspecialidad = Context.ArmasEspecialidades.Find(1);
                        persona.CondicionAFIP = Context.CondicionesAFIP.Find(1);
                        persona.PorcentajeLiquidacion = 100;
                        persona.PorcentajeZonaEspecifico = 0;
                        persona.FechaAltaProvisoria = DateTime.Now;
                        persona.UsuarioActualizador = _common.TraePersona();
                        persona.FechaHoraActualizacion = DateTime.Now;
                        Context.Personas.Add(persona);
                        evento.Persona = persona;
                        evento.FechaHora = DateTime.Now;
                        evento.Tipo = Context.TiposEventos.Find(11);
                        evento.Liquidacion = liquidacion;
                        evento.Usuario = _common.TraePersona();
                        evento.IP = common.TraeIP(Request);
                        evento.Usuario = usuario;
                        evento.Autorizable = true;
                        evento.Descripcion = "Agrega Legajo Desde Excel: " + persona.Categoria.Nombre + " - DNI: " + persona.DNI.ToString() + " - Apellido y Nombres: " + persona.Apellido + ", " + persona.Nombres + " - Fecha de Nacimiento: " + persona.FechaNacimiento.ToString("dd/MM/yyyy") + " - Fecha de Ingreso: " + persona.FechaIngreso.ToString("dd/MM/yyyy") + " - Unidad: " + persona.Unidad.Codigo + " " + persona.Unidad.Nombre;
                        Context.PersonasEventos.Add(evento);
                    }
                    catch
                    {
                                                AddPageAlerts(PageAlertType.Error, "Fila Incorrecta DNI: " + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                }
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Success, (iRowCnt - 2).ToString() + " Legajos Importadas Con Exito!!!!");
                return RedirectToAction("Index");
            }
        }
        [ValidarPermisos]
        public ActionResult _PasaDefinitivo(Int64 Id)
        {
            var persona = Context.Personas.Find(Id);
            persona.FechaProvisoriaIntermedia = persona.FechaAltaProvisoria;
            persona.FechaAltaProvisoria = null;
            Context.Personas.Update(persona);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Persona Pasada a Definitivo desde Provisoria Con Exito!!!!");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public ActionResult _Convenios()
        {
            ViewBag.Entidades = Context.Entidades.Where(x=>x.ActivaDisponible==true).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView();
        }
        public class ArchivosPDF
        {
            public int DNI;
            public byte[] Archivo;
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Convenios(ImportaExcelDTO parametros, IFormFile excel, IFormFile zip)
        {
            if (excel==null)
            {
                AddPageAlerts(PageAlertType.Error, "Error Debe Seleccionar Archivo Excel!!!!");
                return RedirectToAction("Index");
            }
            var memoryStreampdf = new MemoryStream();
            List<ArchivosPDF> lista = new List<ArchivosPDF>();
            if (zip!=null)
            {
                zip.CopyTo(memoryStreampdf);
                List<common.InMemoryFile> listapdf = ReadZipArchiveBinary(memoryStreampdf.ToArray());
                foreach (var archivo in listapdf)
                {
                    ArchivosPDF renglonpdf = new ArchivosPDF();
                    string nombre = archivo.FileName.Split(".")[0];
                    renglonpdf.DNI = Convert.ToInt32(nombre);
                    var imagen = PDFtoImage.Conversion.ToImage(Convert.ToBase64String(archivo.Content.ToArray()));
                    renglonpdf.Archivo = imagen.Encode(SkiaSharp.SKEncodedImageFormat.Jpeg, quality: 50).ToArray();
                    lista.Add(renglonpdf);
                }
            }
            var usuario = _common.TraePersona();
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && (x.FechaCierreCargaNovedades > DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0)).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            var memoryStream = new MemoryStream();
            DateTime novedadmasiva = DateTime.Now;
            excel.CopyTo(memoryStream);
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    try
                    {
                        Int64 DNI = 0;
                        Int64.TryParse(workSheet.Cells[renglon, 1].Value.ToString(), out DNI);
                        if (DNI == 0)
                        {
                            AddPageAlerts(PageAlertType.Error, "Error en Columna DNI - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                        var persona = Context.Personas.FirstOrDefault(x => x.DNI == DNI && x.Baja == null && x.NOU > 0 && x.FechaAltaProvisoria == null);
                        if (persona == null)
                        {
                            AddPageAlerts(PageAlertType.Error, "Error DNI No Existente - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                        DateTime fecha = DateTime.Now;
                        var existente = Context.Prestamos.Where(x => x.Persona.Id == persona.Id && x.Tipo.Id==2 && x.Entidad.Id==parametros.Entidad.Id && x.Anulado==null);
                        foreach(var prestamoexiste in existente)
                        {
                            prestamoexiste.Anulado = fecha;
                            Context.Prestamos.Update(prestamoexiste);
                        }
                        var prestamo = new Prestamos();
                        prestamo.Entidad = Context.Entidades.Find(parametros.Entidad.Id);
                        prestamo.FechaHora = fecha;
                        prestamo.FechaAprobado = fecha;
                        prestamo.FechaAprobadoEntidad = fecha;
                        prestamo.FechaTransferido = fecha;
                        prestamo.ULH = persona.Unidad.ULH;
                        prestamo.NumeroConvenioEntidad = persona.DNI.ToString();
                        prestamo.Persona = persona;
                        prestamo.Tipo = Context.TiposDescuentos.Find(2);
                        prestamo.EstadoActual = Context.EstadosPrestamos.Find(11);
                        prestamo.AprobadorEntidad = usuario;
                        prestamo.AprobadorULH = usuario;
                        prestamo.AprobadorUnidad = usuario;
                        var QRHash = common.Encrypt(prestamo.Persona.Id.ToString() + DateTime.Now.ToString(), "MIC");
                        prestamo.QR = common.TraeQR(QRHash);
                        prestamo.Token = QRHash;
                        var recibo = Context.LiquidacionesPersonas.OrderByDescending(x => x.Liquidacion.Periodo).ThenByDescending(x => x.Liquidacion.Id).FirstOrDefault(x => x.Persona.DNI == persona.DNI && x.Liquidacion.Tipo.Principal == true && x.Liquidacion.FechaEmisionRecibo != null);
                        string parametro = "&personaid=" + recibo.Persona.Id;
                        parametro += "&id=" + recibo.Id.ToString();
                        parametro += "&periodoinicial=0";
                        parametro += "&periodofinal=0";
                        parametro += "&completo=1";
                        parametro += "&Provisorio=0";
                        prestamo.ReciboHaberes = common.Reporting("RecibosHaberesPersonaULh", parametro, "IMAGE", Context);
                        if (zip != null)
                        {
                            foreach (var renglonpdf in lista)
                            {
                                if (persona.DNI == renglonpdf.DNI)
                                {
                                    prestamo.ComprobanteTransferencia = renglonpdf.Archivo;
                                }
                            }
                        }
                        Context.Prestamos.Add(prestamo);
                    }
                    catch
                    {
                        AddPageAlerts(PageAlertType.Error, "Fila Incorrecta DNI: " + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                }
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Success, (iRowCnt - 1).ToString() + " Convenios Con Exito!!!!");
                return RedirectToAction("Index");
            }
        }
        [ValidarPermisos]
        public IActionResult _DescargaPlantillaConvenios()
        {
            return File("/Plantillas/PlantillaConvenios.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaConvenios.xlsx");
        }
    }
}