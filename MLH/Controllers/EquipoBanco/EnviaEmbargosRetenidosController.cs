using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using System.IO;
using OfficeOpenXml;
using System.Text;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace MicPersonas20.Controllers
{
    public class EnviaEmbargosRetenidosController : BaseController
    {
        public EnviaEmbargosRetenidosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult IndexRenglones(int Id)
        {
            var cabecera = Context.EnviosBNA.Find(Id);
            @ViewBag.CabeceraId = Id;
            return PartialView("IndexRenglones");
        }
        [ValidarPermisos]
        public IActionResult EnviosEmbargosRetenidosDataTable()
        {
            Personas persona = _common.TraePersona();
            var liquidaciones = Context.EnviosBNA.Where(x => x.Tipo.Id==7 && x.FechaBaja == null).OrderByDescending(x => x.Fecha).Select(x => new EnviosBNADTO { Denominacion = x.Denominacion, Fecha = x.Fecha, FechaCompensacion = x.Fecha, Id = x.Id,ImporteGT=x.ImporteGT,ImporteTR=x.ImporteTR,CantidadGT=x.CantidadGT,CantidadTR=x.CantidadTR }).AsQueryable();
            return DataTable(liquidaciones);
        }
        [ValidarPermisos]
        public IActionResult EnviosBNARenglonesDataTable(int Id)
        {
            var renglones = Context.EnviosBNARenglones.Where(x => x.Cabecera.Id == Id).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new EnviosBNARenglonesDTO { Apellido = x.Persona.Apellido, DNI = x.Persona.DNI.ToString(), Id = x.Id, Importe = x.Importe, Nombres = x.Persona.Nombres, Grado = x.Persona.Categoria.Abreviatura, Estado = x.FechaPagado != null ? "Pagado" : x.FechaRechazado != null ? "Rechazado" : "Pendiente", EstadoId = x.FechaPagado != null ? 2 : x.FechaRechazado != null ? 3 : 1 });
            return DataTable(renglones);
        }
        [ValidarPermisos]
        public IActionResult _CreateEnvio()
        {
            var reenvio = new CrearReenviosBNADTO();
            reenvio.FechaCompensacionGT = DateTime.Today.DayOfWeek == DayOfWeek.Friday ? DateTime.Today.AddDays(5) : DateTime.Today.DayOfWeek == DayOfWeek.Thursday ? DateTime.Today.AddDays(4) : DateTime.Today.AddDays(3);
            reenvio.FechaPagoGT = Convert.ToDateTime(reenvio.FechaCompensacionGT).DayOfWeek == DayOfWeek.Friday ? Convert.ToDateTime(reenvio.FechaCompensacionGT).AddDays(3) : Convert.ToDateTime(reenvio.FechaCompensacionGT).AddDays(1);
            reenvio.FechaInicioTR = DateTime.Today.DayOfWeek == DayOfWeek.Friday ? DateTime.Today.AddDays(5) : DateTime.Today.DayOfWeek == DayOfWeek.Thursday ? DateTime.Today.AddDays(4) : DateTime.Today.AddDays(3);
            reenvio.Denominacion = "Envio de Embargos Retenidos";
            var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Persona.DNI==-1 && x.Embargo!=null && x.EnvioRenglonId==0 && x.Liquidacion.FechaEmisionRecibo!=null).OrderBy(x => x.Persona.Persona.Apellido).ThenBy(x => x.Persona.Persona.Nombres).Select(x => new ReenviosRenglonesDTO { Apellidos = x.Persona.Persona.Apellido, Grado = x.Persona.Categoria.Abreviatura, RenglonId = x.Id, Importe = x.Importe, Nombres = x.Persona.Persona.Nombres, Periodo = x.Liquidacion.Nombre, Selecciona = false, CBU = x.Embargo.CBU, Cuenta = x.Embargo.Cuenta, Subcuenta = x.Embargo.SubCuenta }).ToList();
            if (renglones == null)
            {
                AddPageAlerts(PageAlertType.Error, "Sin Embargos Retenidos Pendientes!!!");
                return RedirectToAction("Index");
            }
            ViewBag.Administrador = false;
                if (_common.TraePersona().EsAdministrador==true)
            {
                ViewBag.Administrador =true;
            }
            reenvio.Renglones = renglones;
            ViewBag.CuentasDebito = Context.TiposEnvios.Where(x => x.Seleccionable == true).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(reenvio);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _CreateEnvio(CrearReenviosBNADTO reenvio)
        {
            Personas persona = _common.TraePersona();
            var nuevo = new EnviosBNA();
            nuevo.Denominacion = reenvio.Denominacion;
            nuevo.Fecha = DateTime.Now;
            nuevo.FechaCompensacion = reenvio.FechaCompensacionGT;
            nuevo.FechaFinalTR = reenvio.FechaFinalTR;
            nuevo.FechaInicioTR = reenvio.FechaInicioTR;
            nuevo.NumerosSIDIF = reenvio.NumeroSIDIF;
            nuevo.FechaPagoGT = reenvio.FechaPagoGT;
            nuevo.Observaciones = reenvio.Observaciones;
            nuevo.Responsable = persona;
            nuevo.Tipo = Context.TiposEnvios.Find(7);
            Context.EnviosBNA.Add(nuevo);
            Context.SaveChanges();
            int numeroenvio = Context.EnviosBNA.Count(x => Convert.ToDateTime(x.FechaInicioTR).ToString("yyyyMM") == Convert.ToDateTime(nuevo.FechaInicioTR).ToString("yyyyMM") && x.ImporteTR > 0);
            string cbuanterior = "";
            foreach (var renglon in reenvio.Renglones.OrderBy(x=>x.Cuenta))
            {
                if (renglon.Selecciona == true)
                {
                    var renglonoriginal = Context.LiquidacionesRenglones.Find(Convert.ToInt64(renglon.RenglonId));
                    var nuevorenglon = new EnviosBNARenglones();
                    nuevorenglon.Cabecera = nuevo;
                    nuevorenglon.LiquidacionRenglon = renglonoriginal;
                    nuevorenglon.CBU = renglonoriginal.Embargo.CBU;
                    if (cbuanterior == "")
                    {
                        cbuanterior = nuevorenglon.CBU;
                    }
                    nuevorenglon.NumeroCuentaBNA = renglonoriginal.Persona.Persona.CuentaBNA;
                    nuevorenglon.Importe = renglon.Importe;
                    nuevorenglon.Persona = renglonoriginal.Persona.Persona;
                    nuevorenglon.Sucursal = nuevorenglon.Persona.Unidad.SucursalBNA;
                    nuevorenglon.Embargos=true;
                    Context.EnviosBNARenglones.Add(nuevorenglon);
                    Context.SaveChanges();
                    if (nuevorenglon.CBU==cbuanterior)
                    renglonoriginal.EnvioRenglonId = nuevorenglon.Id;
                    Context.LiquidacionesRenglones.Update(renglonoriginal);
                }
            }
            nuevo.HashQR = common.Encrypt(nuevo.Id.ToString() + DateTime.Now.ToString(), "ENV");
            nuevo.QR = common.TraeQR(nuevo.HashQR);
            Context.EnviosBNA.Update(nuevo);
            Context.SaveChanges();
            generaGT(nuevo.Id);
            return RedirectToAction("Index");
        }

        public void generaGT(int EnvioId)
        {
            StringBuilder strgt = new StringBuilder();
            StringBuilder strtr = new StringBuilder();
            var bna = Context.DatosBNA.FirstOrDefault();
            decimal totalgt = 0;
            int registrosgt = 0;
            var reenvio = Context.EnviosBNARenglones.Where(x => x.Cabecera.Id == EnvioId);
            var nuevo = Context.EnviosBNA.Find(EnvioId);
            foreach (var renglon in reenvio)
            {
                if (renglon.LiquidacionRenglon.Embargo.CBU != null)
                {
                    registrosgt = registrosgt + 1;
                    totalgt = totalgt + renglon.Importe;
                }
                else
                {
                    AddPageAlerts(PageAlertType.Error, "No Posee Cuenta!!!");
                }
            }
            strgt.AppendLine("1" + bna.CUIT + bna.Sucursal + bna.CBUTesoreria.Substring(8, 14) + "0" + Convert.ToDateTime(nuevo.FechaCompensacion).ToString("yyyyMMdd") + nuevo.Denominacion.PadRight(20, ' ').Substring(0, 20) + "SUE" + "A" + bna.ConvnioTesoreria + (1).ToString().PadLeft(6, '0') + "".PadLeft(121, ' '));
            foreach (var renglon in reenvio.OrderBy(x => x.CBU))
            {
                    string importe = renglon.Importe.ToString("F2").Replace(".", "").PadLeft(10, '0');
                    strgt.AppendLine("20" + renglon.CBU + importe + nuevo.Fecha.ToString("MMyyyy") + "         CUIL" + renglon.Persona.Cuil + "       " + "2" + "02" + renglon.Persona.Cuil + "00" + renglon.Id.ToString().PadLeft(13, '0') + "0000" + "".PadRight(96));
            }
            strgt.AppendLine("3" + totalgt.ToString("F2").Replace(".", "").PadLeft(15, '0') + registrosgt.ToString().PadLeft(7, '0') + "".PadRight(94, '0') + "".PadRight(83, ' '));
            nuevo.Binario = Encoding.UTF8.GetBytes(strgt.ToString());
            nuevo.ImporteGT = totalgt;
            nuevo.CantidadGT = registrosgt;
            Context.EnviosBNA.Update(nuevo);
            Context.SaveChanges();
            return;
        }

        [ValidarPermisos]
        public IActionResult _CreateEnvioHistorico()
        {
            var reenvio = new CrearReenviosBNADTO();
            reenvio.FechaCompensacionGT = DateTime.Today.DayOfWeek == DayOfWeek.Friday ? DateTime.Today.AddDays(5) : DateTime.Today.DayOfWeek == DayOfWeek.Thursday ? DateTime.Today.AddDays(4) : DateTime.Today.AddDays(3);
            reenvio.FechaPagoGT = Convert.ToDateTime(reenvio.FechaCompensacionGT).DayOfWeek == DayOfWeek.Friday ? Convert.ToDateTime(reenvio.FechaCompensacionGT).AddDays(3) : Convert.ToDateTime(reenvio.FechaCompensacionGT).AddDays(1);
            reenvio.FechaInicioTR = DateTime.Today.DayOfWeek == DayOfWeek.Friday ? DateTime.Today.AddDays(5) : DateTime.Today.DayOfWeek == DayOfWeek.Thursday ? DateTime.Today.AddDays(4) : DateTime.Today.AddDays(3);
            reenvio.Denominacion = "Envio de Embargos Retenidos";
            var renglones = Context.PersonasEmbargos.Where(x => x.FechaBaja==null && x.Tipo.NoDescuenta==true).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new ReenviosRenglonesDTO { Apellidos = x.Persona.Apellido, Grado = x.Persona.Categoria.Abreviatura, RenglonId = x.Id, Importe = x.MontoTotal, Nombres = x.Persona.Nombres, Periodo = Convert.ToDateTime(x.Desde).ToString("dd/MM/yyyy"), Selecciona = false, CBU = x.CBU, Cuenta = x.Cuenta, Subcuenta = x.SubCuenta }).ToList();
            if (renglones == null)
            {
                AddPageAlerts(PageAlertType.Error, "Sin Embargos Retenidos Pendientes!!!");
                return RedirectToAction("Index");
            }
            ViewBag.Administrador = false;
            if (_common.TraePersona().EsAdministrador == true)
            {
                ViewBag.Administrador = true;
            }
            reenvio.Renglones = renglones;
            ViewBag.CuentasDebito = Context.TiposEnvios.Where(x => x.Seleccionable == true).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(reenvio);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _CreateEnvioHistorico(CrearReenviosBNADTO reenvio)
        {
            Personas persona = _common.TraePersona();
            var nuevo = new EnviosBNA();
            nuevo.Denominacion = reenvio.Denominacion;
            nuevo.Fecha = DateTime.Now;
            nuevo.FechaCompensacion = reenvio.FechaCompensacionGT;
            nuevo.FechaFinalTR = reenvio.FechaFinalTR;
            nuevo.FechaInicioTR = reenvio.FechaInicioTR;
            nuevo.NumerosSIDIF = reenvio.NumeroSIDIF;
            nuevo.FechaPagoGT = reenvio.FechaPagoGT;
            nuevo.Observaciones = reenvio.Observaciones;
            nuevo.Responsable = persona;
            nuevo.Tipo = Context.TiposEnvios.Find(7);
            Context.EnviosBNA.Add(nuevo);
            Context.SaveChanges();
            StringBuilder strgt = new StringBuilder();
            StringBuilder strtr = new StringBuilder();
            var bna = Context.DatosBNA.FirstOrDefault();
            decimal totalgt = 0;
            int registrosgt = 0;
            decimal totaltr = 0;
            int registrostr = 0;
            int numeroenvio = Context.EnviosBNA.Count(x => Convert.ToDateTime(x.FechaInicioTR).ToString("yyyyMM") == Convert.ToDateTime(nuevo.FechaInicioTR).ToString("yyyyMM") && x.ImporteTR > 0);
            foreach (var renglon in reenvio.Renglones)
            {
                if (renglon.Selecciona == true)
                {
                        registrosgt = registrosgt + 1;
                        totalgt = totalgt + renglon.Importe;
                }
            }
            strgt.AppendLine("1" + bna.CUIT + bna.Sucursal + bna.CBUTesoreria.Substring(8, 14) + "0" + Convert.ToDateTime(nuevo.FechaCompensacion).ToString("yyyyMMdd") + nuevo.Denominacion.PadRight(20, ' ').Substring(0, 20) + "SUE" + "A" + bna.ConvnioTesoreria + (1).ToString().PadLeft(6, '0') + "".PadLeft(121, ' '));
            strtr.AppendLine("00" + bna.ConvenioTR + Convert.ToDateTime(nuevo.FechaInicioTR).ToString("yyyyMM") + bna.Entidad + common.padl0(registrostr.ToString(), 10) + common.padl0d(totaltr, 10, 2) + Convert.ToDateTime(nuevo.FechaInicioTR).ToString("yyyyMMdd") + Convert.ToDateTime(nuevo.FechaFinalTR).ToString("yyyyMMdd") + "".PadLeft(947));
            string cbuanterior = "";
            decimal total = 0;
            foreach (var renglon in reenvio.Renglones.OrderBy(x => x.Cuenta))
            {
                if (renglon.Selecciona == true)
                {
                    var embargo = Context.PersonasEmbargos.Find(Convert.ToInt32(renglon.RenglonId));
                    var nuevorenglon = new EnviosBNARenglones();
                    nuevorenglon.Cabecera = nuevo;
                    nuevorenglon.CBU = embargo.CBU;
                    if (cbuanterior == "")
                    {
                        cbuanterior = nuevorenglon.CBU;
                    }
                    nuevorenglon.NumeroCuentaBNA = embargo.Persona.CuentaBNA;
                    nuevorenglon.Importe = renglon.Importe;
                    nuevorenglon.Persona = embargo.Persona;
                    nuevorenglon.Sucursal = nuevorenglon.Persona.Unidad.SucursalBNA;
                    nuevorenglon.Embargos = true;
                    Context.EnviosBNARenglones.Add(nuevorenglon);
                    Context.SaveChanges();
                    string importe = nuevorenglon.Importe.ToString("F2").Replace(".", "").PadLeft(10, '0');
                    strgt.AppendLine("20" + nuevorenglon.CBU + importe + nuevo.Fecha.ToString("MMyyyy") + "         CUIL" + nuevorenglon.Persona.Cuil + "       " + "2" + "02" + nuevorenglon.Persona.Cuil + "00" + renglon.Id.ToString().PadLeft(13, '0') + "0000" + "".PadRight(96));
                }
            }
            if (totalgt > 0)
            {
                strgt.AppendLine("3" + totalgt.ToString("F2").Replace(".", "").PadLeft(15, '0') + registrosgt.ToString().PadLeft(7, '0') + "".PadRight(94, '0') + "".PadRight(83, ' '));
                nuevo.Binario = Encoding.UTF8.GetBytes(strgt.ToString());
                nuevo.ImporteGT = totalgt;
                nuevo.CantidadGT = registrosgt;
            }
            nuevo.HashQR = common.Encrypt(nuevo.Id.ToString() + DateTime.Now.ToString(), "ENV");
            nuevo.QR = common.TraeQR(nuevo.HashQR);
            Context.EnviosBNA.Update(nuevo);
            Context.SaveChanges();
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _DescargaGT(int Id)
        {
            var envio = Context.EnviosBNA.Find(Id);
            return File(envio.Binario, "APPLICATION/octet-stream", "GTPAGOS.TXT");
        }

        [ValidarPermisos]
        public IActionResult _Delete(int Id)
        {
            var envio = Context.EnviosBNA.Find(Id);
            var renglones = Context.EnviosBNARenglones.Where(x => x.Cabecera.Id == Id);
            foreach (var renglon in renglones)
            {
                if (renglon.LiquidacionRenglon!=null)
                {
                    var renglonmodifica = Context.LiquidacionesRenglones.Find(Convert.ToInt64(renglon.LiquidacionRenglon.Id));
                    renglonmodifica.EnvioRenglonId = 0;
                    Context.LiquidacionesRenglones.Update(renglonmodifica);
                }
            }
            envio.FechaBaja = DateTime.Now;
            Context.EnviosBNA.Update(envio);
            Context.SaveChanges();
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _BorraRenglon(int Id)
        {
            var renglon = Context.EnviosBNARenglones.Find(Id);
            int CabeceraId = renglon.Cabecera.Id;
            Context.EnviosBNARenglones.Remove(renglon);
            Context.SaveChanges();
            generaGT(CabeceraId);
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _NotaGT(int Id)
        {
            string parametros = "&EnvioId=" + Id.ToString();
            @ViewBag.Reporte = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("NotaGT", parametros, "PDF", Context));
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _ReporteGT(int Id)
        {
            string parametros = "&EnvioId=" + Id.ToString();
            @ViewBag.Reporte = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("ReporteGT", parametros, "PDF", Context));
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _BuscarPersona(int id)
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == id && x.NOU>0 && x.Baja==null);
            var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Persona.DNI==id && x.Embargo != null && (x.EnvioRenglonId == 0 || Context.EnviosBNARenglones.FirstOrDefault(z=>z.Id==x.EnvioRenglonId).FechaRechazado!=null) && x.Liquidacion.FechaEmisionRecibo != null).OrderBy(x => x.Persona.Persona.Apellido).ThenBy(x => x.Persona.Persona.Nombres).Select(x => new ReenviosRenglonesDTO { Apellidos = x.Persona.Persona.Apellido, Grado = x.Persona.Categoria.Abreviatura, RenglonId = x.Id, Importe = x.Importe, Nombres = x.Persona.Persona.Nombres, Periodo = x.Liquidacion.Nombre, Selecciona = false, CBU = x.Embargo.CBU, Cuenta = x.Embargo.Cuenta, Subcuenta = x.Embargo.SubCuenta }).ToList();
            var reenvio = new CrearReenviosBNADTO();
            reenvio.Renglones = renglones;
            return PartialView(reenvio);
        }
        [ValidarPermisos]
        public IActionResult _AgregaPersona(int Id)
        {
            var reenvio = new CrearReenviosBNADTO();
            reenvio.Id = Id;
            var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Persona.DNI == -1 && x.Embargo != null && x.EnvioRenglonId == 0 && x.Liquidacion.FechaEmisionRecibo != null).OrderBy(x => x.Persona.Persona.Apellido).ThenBy(x => x.Persona.Persona.Nombres).Select(x => new ReenviosRenglonesDTO { Apellidos = x.Persona.Persona.Apellido, Grado = x.Persona.Categoria.Abreviatura, RenglonId = x.Id, Importe = x.Importe, Nombres = x.Persona.Persona.Nombres, Periodo = x.Liquidacion.Nombre, Selecciona = false, CBU = x.Embargo.CBU, Cuenta = x.Embargo.Cuenta, Subcuenta = x.Embargo.SubCuenta }).ToList();
            if (renglones == null)
            {
                AddPageAlerts(PageAlertType.Error, "Sin Embargos Retenidos Pendientes!!!");
                return RedirectToAction("Index");
            }
            ViewBag.Administrador = false;
            if (_common.TraePersona().EsAdministrador == true)
            {
                ViewBag.Administrador = true;
            }
            reenvio.Renglones = renglones;
            ViewBag.CuentasDebito = Context.TiposEnvios.Where(x => x.Seleccionable == true).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(reenvio);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _AgregaPersona(CrearReenviosBNADTO reenvio)
        {
            var nuevo = Context.EnviosBNA.Find(reenvio.Id);
            StringBuilder strgt = new StringBuilder();
            StringBuilder strtr = new StringBuilder();
            var bna = Context.DatosBNA.FirstOrDefault();
            decimal totalgt = 0;
            int registrosgt = 0;
            decimal totaltr = 0;
            int registrostr = 0;
            int numeroenvio = Context.EnviosBNA.Count(x => Convert.ToDateTime(x.FechaInicioTR).ToString("yyyyMM") == Convert.ToDateTime(nuevo.FechaInicioTR).ToString("yyyyMM") && x.ImporteTR > 0);
            foreach (var renglon in reenvio.Renglones)
            {
                if (renglon.Selecciona == true)
                {
                    var renglonarchivo = Context.LiquidacionesRenglones.Find(renglon.RenglonId);
                    if (renglonarchivo.Embargo.CBU != null)
                    {
                        registrosgt = registrosgt + 1;
                        totalgt = totalgt + renglon.Importe;
                    }
                    else
                    {
                        AddPageAlerts(PageAlertType.Error, "No Posee Cuenta!!!");
                    }
                }
            }
            string cbuanterior = "";
            foreach (var renglon in reenvio.Renglones.OrderBy(x => x.Cuenta))
            {
                if (renglon.Selecciona == true)
                {
                    var renglonoriginal = Context.LiquidacionesRenglones.Find(Convert.ToInt64(renglon.RenglonId));
                    var nuevorenglon = new EnviosBNARenglones();
                    nuevorenglon.Cabecera = nuevo;
                    nuevorenglon.LiquidacionRenglon = renglonoriginal;
                    nuevorenglon.CBU = renglonoriginal.Embargo.CBU;
                    if (cbuanterior == "")
                    {
                        cbuanterior = nuevorenglon.CBU;
                    }
                    nuevorenglon.NumeroCuentaBNA = renglonoriginal.Persona.Persona.CuentaBNA;
                    nuevorenglon.Importe = renglon.Importe;
                    nuevorenglon.Persona = renglonoriginal.Persona.Persona;
                    nuevorenglon.Sucursal = nuevorenglon.Persona.Unidad.SucursalBNA;
                    nuevorenglon.Embargos = true;
                    Context.EnviosBNARenglones.Add(nuevorenglon);
                    if (nuevorenglon.CBU == cbuanterior)
                        renglonoriginal.EnvioRenglonId = nuevorenglon.Id;
                    Context.LiquidacionesRenglones.Update(renglonoriginal);
                }
            }
            Context.SaveChanges();
            generaGT(nuevo.Id);
            return RedirectToAction("Index");
        }
    }
}