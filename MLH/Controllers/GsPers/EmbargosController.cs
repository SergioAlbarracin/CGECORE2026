using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System;
using DAL.Security;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class EmbargosController : BaseController
    {
        public EmbargosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.Where(x=>x.Tipo.Principal==true || x.Tipo.SAC==true).OrderByDescending(x => x.Periodo).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Filtro = 0;
            return View();
        }
        [ValidarPermisos]
        public IActionResult EmbargosDataTable(int FiltroId)
        {
            var embargos = Context.PersonasEmbargos.Where(x => x.FechaBaja == null).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).ThenBy(x=>x.Cuenta).ThenBy(x=>x.SubCuenta).Select(x => new EmbargosDTO {Estado=x.Desde==Convert.ToDateTime("2099-12-31")?"Pendiente":x.Hasta>DateTime.Now?"Activo":("Cese: "+Convert.ToDateTime(x.Hasta).ToString("dd/MM/yyyy")), EstadoId = x.Desde== Convert.ToDateTime("2099-12-31") ? 0: x.Hasta > DateTime.Now ? 1 : 2, Apellido = x.Persona.Apellido, Autos = x.Autos, DNI = x.Persona.DNI.ToString(), Id = x.Id, Nombres = x.Persona.Nombres,Cuenta=x.Cuenta.ToString(),Desde=x.Desde,Hasta=x.Hasta,MontoTotal=x.MontoTotal.ToString(),SubCuenta=x.SubCuenta.ToString(),Tipo=x.Tipo.Nombre,Usuario=x.UsuarioModifica!=null?(x.UsuarioModifica.Apellido+", "+x.UsuarioModifica.Nombres):(x.UsuarioAlta.Apellido+", "+x.UsuarioAlta.Nombres),Saldo=x.Saldo.ToString(),CBU=x.CBU!=null?x.CBU.Substring(11,12):"Sin CBU"});
            return DataTable(embargos);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            ViewBag.Tipos = Context.TiposEmbargos.Where(x=>x.FechaBaja==null).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Bancos = Context.Bancos.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.TiposBancos = Context.TipoBancoEmvargo.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView();
        }
        [ValidarPermisos]
        public ActionResult _Acreditaciones(int Id)
        {
            ViewBag.PersonaId = Id;
            return PartialView("_Acreditaciones");
        }
        [ValidarPermisos]
        public IActionResult AcreditacionesDataTable(int Id)
        {
            var renglones = Context.EnviosBNARenglones.Where(x => x.Embargo.Id == Id && x.Embargos==true).OrderBy(x => x.Cabecera.Fecha).Select(x => new EnviosBNARenglonesDTO { Apellido = x.Cabecera.Denominacion, DNI = x.Persona.DNI.ToString(), Grado = x.Persona.Categoria.Abreviatura, Id = x.Id, Importe = x.Importe, Nombres = x.Persona.Nombres, Estado = x.FechaPagado != null ? "Pagado" : x.FechaRechazado != null ? "Rechazado" : "Pendiente", EstadoId = x.FechaPagado != null ? 2 : x.FechaRechazado != null ? 3 : 1, CuentaBNA = x.Embargos == true ? "Embargo CBU:" + x.CBU.ToString() + " Cuenta/Subcta: " + x.Embargo.Cuenta.ToString() + "/" + x.Embargo.SubCuenta.ToString() : x.NumeroCuentaBNA == null ? ("Ventanilla: " + x.Persona.Unidad.SucursalBNA.Nombre + " - " + x.Persona.Unidad.SucursalBNA.Domicilio + " - " + x.Persona.Unidad.SucursalBNA.Codigo.ToString()) : " - Cta Haberes: " + x.NumeroCuentaBNA, Tipo = x.Embargos == true ? "Embargo" : "Haber", TipoRenglon = x.Devuelto == true ? "Devuelto" : "Pagado" }).AsQueryable();
            return DataTable(renglones);
        }

        [ValidarPermisos]
        public IActionResult _ComprobantePago(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            return File(common.Reporting("ComprobantePagoBNA", parametros, "PDF", Context), "application/pdf", "ComprobantePagoBNA.pdf");
        }

        [HttpPost]
        [ValidarPermisos]
        public ActionResult _Create(PersonasEmbargos embargo,Int64 PersonaId)
        {
            embargo.CBU = embargo.CBU.Replace("-", string.Empty);
            embargo.Tipo=Context.TiposEmbargos.Find(embargo.Tipo.Id);
            if (embargo.LocalidadJuzgado == null)
            {
                return BadRequest("Debe Completar Localidad Juzgado!!!");
            }
            if (embargo.PorcentajeBruto > embargo.Tipo.PorcentajeTope)
            {
                return BadRequest("Excede Tope Porcentaje Embargos!!!");
            }
            if (embargo.Desde == null)
            {
                return BadRequest("Debe Completar Fecha Desde!!!");
            }
            if (embargo.Hasta == null)
            {
                return BadRequest("Debe Completar Fecha Hasta!!!");
            }
            embargo.Persona = Context.Personas.Find(PersonaId);
            if (embargo.Persona.Baja != null)
            {
                return BadRequest("No Puede Seleccionar Persona de Baja!!!");
            }
            embargo.Banco = Context.Bancos.Find(embargo.Banco.Id);
            embargo.TipoBanco = Context.TipoBancoEmvargo.Find(embargo.TipoBanco.Id);
            embargo.UsuarioAlta = _common.TraePersona();
            if(embargo.Persona==null)
            {
                return BadRequest("Debe Seleccionar Un Causante!!!");
            }
            if(embargo.CBU!=null && common.sin_simbolos( embargo.CBU.Trim()).Length!=22)
            {
                return BadRequest("CBU Incorrecta!!!");
            }
            if (embargo.Tipo.Concepto.Codigo==922 && embargo.Tipo.PermiteMultiples==false)
            {
                var anteriores = Context.PersonasEmbargos.Where(x => x.Tipo.Concepto.Codigo == 922 && x.Hasta > embargo.Desde && x.FechaBaja == null && x.Persona.DNI==embargo.Persona.DNI);
                if (anteriores.Count()>0 )
                {
                    return BadRequest("Existe Otro Embargo Ejecutivo con el mismo periodo -  " + anteriores.FirstOrDefault().Cuenta.ToString() + "/" + anteriores.FirstOrDefault().SubCuenta.ToString() + "!!!");
                }
            }
            Context.PersonasEmbargos.Add(embargo);
            AddPageAlerts(PageAlertType.Success, "Embargo Agregado Correctamente!!!");
            Context.SaveChanges();
            var evento = new PersonasEventos();
            evento.Persona = embargo.Persona;
            evento.FechaHora = DateTime.Now;
            evento.Tipo = Context.TiposEventos.Find(15);
            evento.Usuario = _common.TraePersona();
            evento.IP = common.TraeIP(Request);
            evento.Descripcion = "Traba Embargo: " + evento.Persona.Categoria.Nombre + " - DNI: " + evento.Persona.DNI.ToString() + " - Apellido y Nombres: " + evento.Persona.Apellido + ", " + evento.Persona.Nombres + " - " + embargo.Autos+" - Cuenta: "+embargo.Cuenta.ToString()+"/"+embargo.SubCuenta.ToString()+" - Tipo: "+embargo.Tipo.Nombre;
            evento.Autorizable = false;
            evento.ReferenciaId = embargo.Id;
            Context.PersonasEventos.Add(evento);
            Context.SaveChanges();
            return RedirectToAction("Index", "Embargos");
        }

        [ValidarPermisos]
        public ActionResult _Edit(int Id)
        {
            var embargo= Context.PersonasEmbargos.Find(Id);
            if (embargo.MontoTotal>0)
            {
                embargo.Saldo = embargo.MontoTotal - Context.LiquidacionesRenglones.Where(x => x.Embargo.Id == Id && (x.Liquidacion.Tipo.SAC==true || x.Liquidacion.Tipo.Principal==true)).Sum(x => x.Importe);
            }
            ViewBag.Tipos = Context.TiposEmbargos.Where(x => x.FechaBaja == null).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.TiposBancos = Context.TipoBancoEmvargo.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Bancos = Context.Bancos.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(embargo);
        }
        [HttpPost]
        [ValidarPermisos]
        public ActionResult _Edit(PersonasEmbargos embargo,Int64 PersonaId)
        {
            if (embargo.LocalidadJuzgado==null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Completar Localidad Juzgado!!!");
                return RedirectToAction("Index", "Embargos");
            }
            string descripcion = "";
            if (embargo.CBU!=null)
            {
                embargo.CBU = embargo.CBU.Replace("-", string.Empty);
                if (embargo.CBU != null && common.sin_simbolos(embargo.CBU.Trim()).Length != 22)
                {
                    AddPageAlerts(PageAlertType.Error, "CBU Incorrecta!!!");
                    return RedirectToAction("Index", "Embargos");
                }
            }
            if (embargo.Desde == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Completar Fecha Desde!!!!!!");
                return RedirectToAction("Index", "Embargos");
            }
            if (embargo.TipoBanco.Id!=4 && embargo.Banco.Id==0)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Completar Banco!!!!!!");
                return RedirectToAction("Index", "Embargos");
            }
            if (embargo.Hasta == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Completar Fecha Hasta!!!!!!");
                return RedirectToAction("Index", "Embargos");
            }
            var d = Context.PersonasEmbargos.Find(embargo.Id);
            if (d.Apellido!=embargo.Apellido)
            {
                descripcion += "Apellido Anterior: " + d.Apellido + " - Nuevo: " + embargo.Apellido + " - ";
            }
            d.Apellido = embargo.Apellido;
            if (d.Autos != embargo.Autos)
            {
                descripcion += "Autos Anterior: " + d.Autos + " - Nuevo: " + embargo.Autos + " - ";
            }
            d.Autos = embargo.Autos;
            if (d.Banco != embargo.Banco)
            {
                descripcion += "Banco Anterior: ";
                if (d.Banco!=null)
                {
                    descripcion += d.Banco.Nombre;
                }
                if (embargo.Banco.Id >0)
                {
                    descripcion += " - Nuevo: " + Context.Bancos.Find(embargo.Banco.Id).Nombre + " - ";
                    d.Banco = Context.Bancos.Find(embargo.Banco.Id);
                }
            }
            if (d.CBU != embargo.CBU)
            {
                descripcion += "CBU Anterior: " ;
                if (d.CBU!=null)
                {
                    descripcion += d.CBU.ToString();
                }
                descripcion += " - Nuevo: " + embargo.CBU.ToString() + " - ";
            }
            d.CBU = embargo.CBU;
            d.UsuarioModifica = _common.TraePersona();
            if (d.CUIT != embargo.CUIT)
            {
                descripcion += "CUIT Anterior: " + d.CUIT.ToString() + " - Nuevo: " + embargo.CUIT.ToString() + " - ";
            }
            d.CUIT=embargo.CUIT;
            if (d.CuotaFija != embargo.CuotaFija)
            {
                descripcion += "Cuota Fija Anterior: " + d.CuotaFija.ToString() + " - Nuevo: " + embargo.CuotaFija.ToString() + " - ";
            }
            d.CuotaFija = embargo.CuotaFija;
            if (d.Desde != embargo.Desde)
            {
                descripcion += "Desde Anterior: " + Convert.ToDateTime(d.Desde).ToString("dd/MM/yyyy") + " - Nuevo: " + Convert.ToDateTime(embargo.Desde).ToString("dd/MM/yyyy") + " - ";
            }
            d.Desde = embargo.Desde;
            if (d.eMail != embargo.eMail)
            {
                descripcion += "eMail Anterior: " + d.eMail + " - Nuevo: " + embargo.eMail + " - ";
            }
            d.eMail = embargo.eMail;
            if (d.Hasta != embargo.Hasta)
            {
                descripcion += "Hasta Anterior: " + Convert.ToDateTime(d.Hasta).ToString("dd/MM/yyyy") + " - Nuevo: " + Convert.ToDateTime(embargo.Hasta).ToString("dd/MM/yyyy") + " - ";
            }
            d.Hasta = embargo.Hasta;
            if (d.Expediente != embargo.Expediente)
            {
                descripcion += "Expediente Anterior: " + d.Expediente + " - Nuevo: " + embargo.Expediente + " - ";
            }
            d.Expediente = embargo.Expediente;
            if (d.Juez != embargo.Juez)
            {
                descripcion += "Juez Anterior: " + d.Juez + " - Nuevo: " + embargo.Juez + " - ";
            }
            d.Juez = embargo.Juez;
            if (d.Juzgado != embargo.Juzgado)
            {
                descripcion += "Juzgado Anterior: " + d.Juzgado + " - Nuevo: " + embargo.Juzgado + " - ";
            }
            d.Juzgado = embargo.Juzgado;
            if (d.MontoTotal != embargo.MontoTotal)
            {
                descripcion += "Monto Total Anterior: " + d.MontoTotal + " - Nuevo: " + embargo.MontoTotal + " - ";
            }
            d.MontoTotal = embargo.MontoTotal;
            if (d.Nombres != embargo.Nombres)
            {
                descripcion += "Mombres Anterior: " + d.Nombres + " - Nuevo: " + embargo.Nombres + " - ";
            }
            d.Nombres = embargo.Nombres;
            if (d.LocalidadJuzgado != embargo.LocalidadJuzgado)
            {
                descripcion += "Localidad Juzgado Anterior: " + d.LocalidadJuzgado + " - Nuevo: " + embargo.LocalidadJuzgado + " - ";
            }
            d.LocalidadJuzgado = embargo.LocalidadJuzgado;
            d.Persona = Context.Personas.Find(PersonaId);
            if (d.FechaRecepcion != embargo.FechaRecepcion)
            {
                descripcion += "Fecha Recepcion Anterior: " + Convert.ToDateTime(d.FechaRecepcion).ToString("dd/MM/yyyy") + " - Nuevo: " + Convert.ToDateTime(embargo.FechaRecepcion).ToString("dd/MM/yyyy") + " - ";
            }
            d.FechaRecepcion = embargo.FechaRecepcion;
            if (d.PorcentajeBruto != embargo.PorcentajeBruto)
            {
                descripcion += "% Bruto Anterior: " + d.PorcentajeBruto.ToString() + " - Nuevo: " + embargo.PorcentajeBruto.ToString() + " - ";
            }
            d.PorcentajeBruto = embargo.PorcentajeBruto;
            if (d.PorcentajeSAC != embargo.PorcentajeSAC)
            {
                descripcion += "% SAC Anterior: " + d.PorcentajeSAC.ToString() + " - Nuevo: " + embargo.PorcentajeSAC.ToString() + " - ";
            }
            d.PorcentajeSAC = embargo.PorcentajeSAC;
            if (d.PorcentajeSAC2 != embargo.PorcentajeSAC2)
            {
                descripcion += "% SAC2 Anterior: " + d.PorcentajeSAC2.ToString() + " - Nuevo: " + embargo.PorcentajeSAC2.ToString() + " - ";
            }
            d.PorcentajeSAC2 = embargo.PorcentajeSAC2;
            if (d.RazonSocial != embargo.RazonSocial)
            {
                descripcion += "Razon Social Anterior: " + d.RazonSocial + " - Nuevo: " + embargo.RazonSocial + " - ";
            }
            d.RazonSocial = embargo.RazonSocial;
            if (d.Telefono != embargo.Telefono)
            {
                descripcion += "Telefono Anterior: " + d.Telefono + " - Nuevo: " + embargo.Telefono + " - ";
            }
            d.Telefono = embargo.Telefono;
            if (d.ImporteAnterior != embargo.ImporteAnterior)
            {
                descripcion += "Importe Anterior: " + d.ImporteAnterior.ToString() + " - Nuevo: " + embargo.ImporteAnterior.ToString() + " - ";
            }
            d.ImporteAnterior = embargo.ImporteAnterior;
            if (d.Tipo.Id != embargo.Tipo.Id)
            {
                descripcion += "Tipo Anterior: " ;
                if (d.Tipo!=null)
                {
                    descripcion += d.Tipo.Nombre ;
                }
                descripcion +=  " - Nuevo: " + Context.TiposEmbargos.Find(embargo.Tipo.Id).Nombre + " - ";
            }
            d.Tipo = Context.TiposEmbargos.Find(embargo.Tipo.Id);
            if (d.PorcentajeBruto > d.Tipo.PorcentajeTope)
            {
                AddPageAlerts(PageAlertType.Error, "Excede Tope Porcentaje Embargos!!!");
                return RedirectToAction("Index", "Embargos");
            }
            d.TipoBanco = Context.TipoBancoEmvargo.Find(embargo.TipoBanco.Id);
            if (d.Cuenta != embargo.Cuenta)
            {
                descripcion += "Cuenta Anterior: " + d.Cuenta.ToString() + " - Nuevo: " + embargo.Cuenta.ToString() + " - ";
            }
            d.Cuenta = embargo.Cuenta;
            if (d.SubCuenta != embargo.SubCuenta)
            {
                descripcion += "Subcuenta Anterior: " + d.SubCuenta.ToString() + " - Nuevo: " + embargo.SubCuenta.ToString() + " - ";
            }
            d.SubCuenta = embargo.SubCuenta;
            if (d.MontoTotal==0)
            {
                d.Saldo = 0;
            }
            else
            {
                d.Saldo = embargo.Saldo;
            }
            d.Observaciones = embargo.Observaciones;
            if (d.CuotaFijaSAC != embargo.CuotaFijaSAC)
            {
                descripcion += "Cuota Fija SAC Anterior: " + d.CuotaFijaSAC.ToString() + " - Nuevo: " + embargo.CuotaFijaSAC.ToString() + " - ";
            }
            d.CuotaFijaSAC = embargo.CuotaFijaSAC;
            Context.PersonasEmbargos.Update(d);
            AddPageAlerts(PageAlertType.Success, "Embargo Actualizado Correctamente!!!");
            Context.SaveChanges();
            var evento = new PersonasEventos();
            evento.Persona = d.Persona;
            evento.FechaHora = DateTime.Now;
            evento.Tipo = Context.TiposEventos.Find(15);
            evento.Usuario = _common.TraePersona();
            evento.IP = common.TraeIP(Request);
            evento.Descripcion = "Edita Embargo: " + descripcion;
            evento.Autorizable = false;
            evento.ReferenciaId = embargo.Id;
            Context.PersonasEventos.Add(evento);
            Context.SaveChanges();
            return RedirectToAction("Index", "Embargos");
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            var embargo = Context.PersonasEmbargos.Find(id);
            embargo.FechaBaja = DateTime.Now;
            embargo.UsuarioBaja = _common.TraePersona();
            Context.PersonasEmbargos.Update(embargo);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Embargo Eliminado Correctamente!!!");
            return RedirectToAction(nameof(Index));
        }
        [ValidarPermisos]
        public IActionResult _Reporte(int liquidacionId)
        {
            var reporte = new ReciboHaberes();
            string parametros = "&id=" + liquidacionId.ToString();
            reporte.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("Embargos", parametros, "PDF", Context));
            return PartialView(reporte);
        }
        [ValidarPermisos]
        public IActionResult _ReporteActivaciones(int liquidacionId)
        {
            var reporte = new ReciboHaberes();
            string parametros = "&id=" + liquidacionId.ToString();
            reporte.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("EmbargosTrabados", parametros, "PDF", Context));
            return PartialView(reporte);
        }
        [ValidarPermisos]
        public ActionResult _TraePersona(Int64 id)
        {
            var persona = Context.Personas.Find(id);
            var embargoanterior = Context.PersonasEmbargos.FirstOrDefault(x => x.Persona.DNI == persona.DNI && x.Cuenta>0 && x.FechaBaja == null);
            PersonasEmbargos embargo = new PersonasEmbargos();
            if (embargoanterior==null)
            {
                embargo.Cuenta = Context.PersonasEmbargos.Where(x=>x.FechaBaja==null).Max(x => x.Cuenta) + 1;
            }
            else
            {
                embargo.Cuenta = embargoanterior.Cuenta;
            }
            if (persona.Baja==null)
            {
                ViewBag.Estado = "Persona Activa";
            }
            else
            {
                ViewBag.Estado=persona.TipoBaja.Nombre+" Desde: "+Convert.ToDateTime(persona.BajaReal).ToString("dd/MM/yyyy");
            }    
                return PartialView(embargo);
        }
        [ValidarPermisos]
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
                var personas = Context.Personas.Where(x => x.Apellido.Contains(apellido) && x.Nombres.Contains(nombres) && x.FechaAltaProvisoria==null).Select(x => new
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
                var personas = Context.Personas.Where(x => x.DNI == DNI && x.FechaAltaProvisoria==null).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()}",
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }
        [ValidarPermisos]
        public IActionResult _Ver(int Id)
        {
            var reporte = new ReciboHaberes();
            string parametros = "&id=" + Id.ToString();
            reporte.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("DetalleEmbargo", parametros, "PDF", Context));
            return PartialView(reporte);
        }
        [ValidarPermisos]
        public IActionResult _Eventos(int Id)
        {
            var eventos = Context.PersonasEventos.Where(x => x.ReferenciaId == Id && x.FechaBaja == null && x.Tipo.Id==15).OrderByDescending(x => x.FechaHora).Select(x => new PersonasEventosDTO { Aprobador = x.Aprobado == null ? "" : (x.UsuarioAprobador.Apellido + ", " + x.UsuarioAprobador.Nombres), Descripcion = x.Descripcion, Estado = x.Estado(), FechaHora = x.FechaHora.ToString("dd/MM/yyyy HH:mm"), Id = x.Id, Solicitante = x.Usuario.Apellido + ", " + x.Usuario.Nombres, Tipo = x.Tipo.Nombre, ConDocumento = x.DocumentoRespaldatorio == null ? false : true }).ToList();
            ViewBag.PersonaId = Id;
            var persona = Context.PersonasEmbargos.FirstOrDefault(x => x.Id == Id).Persona;
            ViewBag.PersonaModifica = persona.Apellido + ", " + persona.Nombres;
            return PartialView(eventos);
        }
    }
}