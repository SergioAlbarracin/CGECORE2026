using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class ActualizaCuentasBNAController : BaseController
    {
        CreditosService servicio = new CreditosService();
        public ActualizaCuentasBNAController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var persona = _common.TraePersona();
            ViewBag.Unidades = Context.Unidades.Select(g => new SelectListItem() { Text = "Ver Solo " + g.Nombre, Value = g.Id.ToString() });
            return View();
        }
        [ValidarPermisos]
        public IActionResult ActualizaCuentasBNADataTable(int UnidadId)
        {
            Personas persona = _common.TraePersona();
            DateTime FechaCorte = DateTime.Now.AddYears(-2);
            var solicitudes = Context.Personas.Where(x => x.DNI>0 && (x.Baja==null || (DateTime?)x.Baja>FechaCorte) && x.FechaAltaProvisoria==null && (x.Unidad.Id==UnidadId || UnidadId==0) && x.TipoPersonal!= "Retirado IAF").OrderBy(x=>x.Apellido).ThenBy(x=>x.Nombres).Select(x => new PersonasCuentasDTO { Id = x.Id,Apellido=x.Apellido,CBU=x.CBU,DNI=x.DNI.ToString(),Grado=x.Categoria.Abreviatura,Nombres=x.Nombres,NumeroCuenta=x.CuentaBNA,TarjetaDebito=x.NumeroTarjetaDebito,Sucursal=x.SucursalBNA.Nombre });
            return DataTable(solicitudes);
        }
        [ValidarPermisos]
        public IActionResult _BorrarCuenta(Int64 Id)
        {
            var persona = _common.TraePersona();
            var primaria = Context.Personas.Find(Id);
            var solicitudes = Context.Personas.Where(x => x.DNI == primaria.DNI);
            foreach (var solicitud in solicitudes)
            {
                solicitud.NumeroTarjetaDebito = null;
                solicitud.CuentaBNA = null;
                solicitud.CBU = null;
                solicitud.SucursalBNA = null;
                Context.Personas.Update(solicitud);
                var movimiento = new PersonasCuentasHistorial();
                movimiento.Actualizador = persona;
                movimiento.FechaHora = DateTime.Now;
                movimiento.CBU = solicitud.CBU;
                movimiento.Observaciones = "Borrado de Cuenta";
                movimiento.Persona = solicitud;
                movimiento.TarjetaDebito = solicitud.NumeroTarjetaDebito;
                movimiento.NumeroCuenta = solicitud.CuentaBNA;
                Context.PersonasCuentasHistorial.Add(movimiento);
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Cuenta BNA Eliminada!");
            return RedirectToAction(nameof(Index));
        }

        [ValidarPermisos]
        public IActionResult _Edit(Int64 Id)
        {
            var solicitud = Context.Personas.Find(Id);
            ViewBag.Sucursales = Context.SucursalesBNA.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre + " - " + g.Domicilio + " - " + g.Jurisdiccion, Value = g.Id.ToString() }).Distinct().OrderBy(x => x.Value);
            return PartialView(solicitud);
        }

        [ValidarPermisos]
        [HttpPost]
        public IActionResult _Edit(Personas solicitud)
        {
            if (common.EsCbuValida(solicitud.CBU)==false)
            {
                AddPageAlerts(PageAlertType.Error, "CBU Incorrecta!!!!");
                return RedirectToAction(nameof(Index));
            }
            var persona = _common.TraePersona();
            var primaria = Context.Personas.Find(solicitud.Id);
            var sucursal = Context.SucursalesBNA.Find(solicitud.SucursalBNA.Id);
            if (primaria.CuentaBNA!=solicitud.CuentaBNA || primaria.CBU !=solicitud.CBU || primaria.NumeroTarjetaDebito!=solicitud.NumeroTarjetaDebito || primaria.SucursalBNA.Id != sucursal.Id )
            {
                var solicitudes = Context.Personas.Where(x => x.DNI == primaria.DNI);
                foreach (var d in solicitudes)
                {

                    d.CuentaBNA = solicitud.CuentaBNA;
                    d.CBU = solicitud.CBU;
                    d.NumeroTarjetaDebito = solicitud.NumeroTarjetaDebito;
                    d.SucursalBNA = sucursal;
                    if (d.CBU!=null && d.CuentaBNA==null)
                    {
                        d.CuentaBNA=d.CBU.Substring(8, 13);
                    }
                    Context.Personas.Update(d);
                    var movimiento = new PersonasCuentasHistorial();
                    movimiento.Actualizador = persona;
                    movimiento.FechaHora = DateTime.Now;
                    movimiento.CBU = solicitud.CBU;
                    movimiento.Observaciones = "Modifica Datos Bancarios Manual";
                    movimiento.Persona = d;
                    movimiento.TarjetaDebito = solicitud.NumeroTarjetaDebito;
                    movimiento.NumeroCuenta = solicitud.CuentaBNA;
                    movimiento.Sucursal = sucursal;
                    Context.PersonasCuentasHistorial.Add(movimiento);
                }
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Success, "Cambio de Cuenta Realizado Con Exito!");
            }
            return RedirectToAction(nameof(Index));
        }
        [ValidarPermisos]
        public IActionResult _VerMapa(Int64 Id)
        {
            var solicitud = Context.Personas.Find(Id);
            return PartialView(solicitud);
        }

        [ValidarPermisos]
        public ActionResult _VerDatosPersona(Int64 id)
        {
            Personas persona = Context.Personas.Find(id);
            return PartialView(persona);
        }
        [ValidarPermisos]
        public IActionResult HistorialDataTable(Int64 PersonaId)
        {
            var solicitudes = Context.PersonasCuentasHistorial.Where(x => x.Persona.Id==PersonaId).OrderBy(x => x.Id).Select(x => new PersonasCuentasHistorialDTO { Id = x.Id, CBU = x.CBU, NumeroCuenta = x.NumeroCuenta, TarjetaDebito = x.TarjetaDebito,Actualizador=x.Actualizador.Apellido+", "+x.Actualizador.Nombres,FechaHora=Convert.ToDateTime(x.FechaHora).ToString("dd/MM/yyyy HH:mm"),Observaciones=x.Observaciones });
            return DataTable(solicitudes);
        }
        [ValidarPermisos]
        public ActionResult IndexHistorial(Int64 PersonaId)
        {
            ViewBag.PersonaId = PersonaId;
            return PartialView();
        }
    }
}