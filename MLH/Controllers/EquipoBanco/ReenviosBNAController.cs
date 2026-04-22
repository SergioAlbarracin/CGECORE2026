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

namespace MicPersonas20.Controllers
{
    public class ReenviosBNAController : BaseController
    {
        public ReenviosBNAController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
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
        public IActionResult ReenviosBNADataTable()
        {
            Personas persona = _common.TraePersona();
            var liquidaciones = Context.EnviosBNA.Where(x => x.Tipo.Reenvio == true && x.FechaBaja == null).OrderByDescending(x => x.Fecha).Select(x => new EnviosBNADTO { Denominacion = x.Denominacion, Fecha = x.Fecha, FechaCompensacion = x.Fecha, Id = x.Id,ImporteGT=x.ImporteGT,ImporteTR=x.ImporteTR,CantidadGT=x.CantidadGT,CantidadTR=x.CantidadTR,Estado = x.FechaEnviado == null ? "En Proceso" : x.FechaRendido == null ? "Enviado" : "Rendido",
                EstadoId = x.FechaEnviado == null ? 1 : x.FechaRendido == null ? 2 : 3,
            }).AsQueryable();
            return DataTable(liquidaciones);
        }
        [ValidarPermisos]
        public IActionResult EnviosBNARenglonesDataTable(int Id)
        {
            var renglones = Context.EnviosBNARenglones.Where(x => x.Cabecera.Id == Id).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new EnviosBNARenglonesDTO { Apellido = x.Persona.Apellido, DNI = x.Persona.DNI.ToString(), Id = x.Id, Importe = x.Importe, Nombres = x.Persona.Nombres, Grado = x.Persona.Categoria.Abreviatura, Estado = x.FechaPagado != null ? "Pagado" : x.FechaRechazado != null ? "Rechazado" : "Pendiente", EstadoId = x.FechaPagado != null ? 2 : x.FechaRechazado != null ? 3 : 1 });
            return DataTable(renglones);
        }
        [ValidarPermisos]
        public IActionResult _CreateReenvioBNA()
        {
            var reenvio = new CrearReenviosBNADTO();
            reenvio.FechaCompensacionGT = DateTime.Today.DayOfWeek == DayOfWeek.Friday ? DateTime.Today.AddDays(5) : DateTime.Today.DayOfWeek == DayOfWeek.Thursday ? DateTime.Today.AddDays(4) : DateTime.Today.AddDays(3);
            reenvio.FechaPagoGT = Convert.ToDateTime(reenvio.FechaCompensacionGT).DayOfWeek == DayOfWeek.Friday ? Convert.ToDateTime(reenvio.FechaCompensacionGT).AddDays(3) : Convert.ToDateTime(reenvio.FechaCompensacionGT).AddDays(1);
            reenvio.FechaInicioTR = DateTime.Today.DayOfWeek == DayOfWeek.Friday ? DateTime.Today.AddDays(5) : DateTime.Today.DayOfWeek == DayOfWeek.Thursday ? DateTime.Today.AddDays(4) : DateTime.Today.AddDays(3);
            ViewBag.CuentasDebito = Context.TiposEnvios.Where(x => x.Reenvio == true).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            var renglones = Context.EnviosBNARenglones.Where(x => x.FechaRechazado != null && (x.FechaReenviado == null || (x.FechaReenviado!=null && x.FechaRechazado>x.FechaReenviado))).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new ReenviosRenglonesDTO { Apellidos = x.Persona.Apellido, Grado = x.Persona.Categoria.Abreviatura, Id = x.Id, Importe = x.Importe, Nombres = x.Persona.Nombres, Periodo = x.Cabecera.Denominacion, Selecciona = true }).ToList();
            if (renglones == null)
            {
                AddPageAlerts(PageAlertType.Error, "Sin Reenvios Pendientes!!!");
                return RedirectToAction("Index");
            }
            ViewBag.Administrador = false;
                if (_common.TraePersona().EsAdministrador==true)
            {
                ViewBag.Administrador =true;
            }
            reenvio.Renglones = renglones;
            return PartialView(reenvio);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _CreateReenvioBNA(CrearReenviosBNADTO reenvio)
        {
            Personas persona = _common.TraePersona();
            var nuevo = new EnviosBNA();
            nuevo.Denominacion = "Reenvio de Haberes";
            nuevo.Fecha = DateTime.Now;
            nuevo.FechaCompensacion = reenvio.FechaCompensacionGT;
            nuevo.FechaFinalTR = reenvio.FechaFinalTR;
            nuevo.FechaInicioTR = reenvio.FechaInicioTR;
            nuevo.NumerosSIDIF = reenvio.NumeroSIDIF;
            nuevo.FechaPagoGT = reenvio.FechaPagoGT;
            nuevo.Observaciones = reenvio.Observaciones;
            nuevo.Responsable = persona;
            nuevo.Tipo = Context.TiposEnvios.Find(reenvio.Tipo.Id);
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
                    var renglonarchivo = Context.EnviosBNARenglones.Find(renglon.Id);
                    if (renglonarchivo.Persona.CBU != null)
                    {
                        registrosgt = registrosgt + 1;
                        totalgt = totalgt + renglonarchivo.Importe;
                    }
                    else
                    {
                        registrostr = registrostr + 1;
                        totaltr = totaltr + renglonarchivo.Importe;
                    }
                }
            }
            strgt.AppendLine("1" + bna.CUIT + bna.Sucursal + bna.CBU.Substring(8, 14) + "0" + Convert.ToDateTime(nuevo.FechaCompensacion).ToString("yyyyMMdd") + nuevo.Denominacion.PadRight(20, ' ').Substring(0, 20) + "SUE" + "1" + bna.Convenio + nuevo.Id.ToString().PadLeft(6, '0') + "".PadLeft(121, ' '));
            strtr.AppendLine("00" + bna.ConvenioTR + Convert.ToDateTime(nuevo.FechaInicioTR).ToString("yyyyMM")  + bna.Entidad + common.padl0(registrostr.ToString(),10) + common.padl0d(totaltr,10,2) + Convert.ToDateTime(nuevo.FechaInicioTR).ToString("yyyyMMdd")+ Convert.ToDateTime(nuevo.FechaFinalTR).ToString("yyyyMMdd")+"".PadLeft(947));
            foreach (var renglon in reenvio.Renglones)
            {
                if (renglon.Selecciona == true)
                {
                    var renglonoriginal = Context.EnviosBNARenglones.Find(renglon.Id);
                    var nuevorenglon = new EnviosBNARenglones();
                    nuevorenglon.Cabecera = nuevo;
                    nuevorenglon.ReenvioDe = renglonoriginal;
                    if (nuevo.Tipo.Haberes==true)
                    {
                        nuevorenglon.CBU = renglonoriginal.Persona.CBU;
                        nuevorenglon.NumeroCuentaBNA = renglonoriginal.Persona.CuentaBNA;
                    }
                    if (nuevo.Tipo.Embargos==true)
                    {
                        nuevorenglon.CBU = renglonoriginal.Embargo.CBU;
                        nuevorenglon.NumeroCuentaBNA = renglonoriginal.Persona.CuentaBNA;
                    }
                    nuevorenglon.Importe = renglonoriginal.Importe;
                    nuevorenglon.Persona = renglonoriginal.Persona;
                    nuevorenglon.Sucursal = nuevorenglon.Persona.Unidad.SucursalBNA;
                    nuevorenglon.Haberes = true;
                    renglonoriginal.ReenviadoResponsable = persona;
                    renglonoriginal.FechaReenviado = DateTime.Now;
                    Context.EnviosBNARenglones.Update(renglonoriginal);
                    Context.EnviosBNARenglones.Add(nuevorenglon);
                    string importe = nuevorenglon.Importe.ToString("F2").Replace(".", "").PadLeft(10, '0');
                    if (nuevorenglon.Persona.CBU != null)
                    {
                        strgt.AppendLine("20" + nuevorenglon.CBU + importe + nuevorenglon.Persona.NOU.ToString().PadLeft(15, '0') + nuevorenglon.Persona.DNI.ToString().PadRight(22, ' ') + "1" + "02" + nuevorenglon.Persona.Cuil + "00" + renglon.Id.ToString().PadLeft(13, '0') + "0000" + "".PadRight(96));
                    }
                    else
                    {
                        var sucursal = common.padl0(nuevorenglon.Persona.Unidad.SucursalBNA.Codigo.ToString(), 4);
                        var personasucursal = Context.PersonasCuentasBancarias.Where(x => x.Persona.Id == nuevorenglon.Persona.Id && x.FechaCGE != null).OrderByDescending(x => x.FechaCGE).FirstOrDefault();
                        if (personasucursal != null)
                        {
                            sucursal = common.padl0(personasucursal.Sucursal.Codigo.ToString(), 4);
                        }
                        strtr.AppendLine("01" + Convert.ToDateTime(nuevo.FechaInicioTR).ToString("yyyyMMdd") + Convert.ToDateTime(nuevo.FechaFinalTR).ToString("yyyyMMdd") + common.padl0("0", 11) + common.padl0(nuevorenglon.Persona.DNI.ToString(), 20) + common.padr(nuevorenglon.Persona.Apellido.Trim() + " " + nuevorenglon.Persona.Nombres.Trim(), 27) + nuevorenglon.Persona.TipoDocumento.CodigoBNATR + common.padl0(nuevorenglon.Persona.DNI.ToString(), 8) + common.padl0("0", 11) + "".PadRight(27) + common.padl0("0", 10) + "001000" + importe + "".PadRight(384) + "00" + importe + common.padl0("0", 14) + importe + Convert.ToDateTime(nuevo.FechaInicioTR).ToString("yyyyMM") + common.padl0(numeroenvio.ToString(), 2) + "0" + sucursal + "000000000000" + "".PadRight(368) + Convert.ToDateTime(nuevo.FechaInicioTR).ToString("yyyyMMdd") + "".PadRight(29));
                    }
                }
            }
            if (totalgt > 0)
            {
                strgt.AppendLine("3" + totalgt.ToString("F2").Replace(".", "").PadLeft(15, '0') + registrosgt.ToString().PadLeft(7, '0') + "".PadRight(94, '0') + "".PadRight(83, ' '));
                nuevo.Binario = Encoding.UTF8.GetBytes(strgt.ToString());
                nuevo.ImporteGT = totalgt;
                nuevo.CantidadGT = registrosgt;
            }
            if (totaltr > 0)
            {
                nuevo.BinarioTR = Encoding.UTF8.GetBytes(strtr.ToString());
                nuevo.ImporteTR = totaltr;
                nuevo.CantidadTR = registrostr;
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
        public IActionResult _DescargaTR(int Id)
        {
            var envio = Context.EnviosBNA.Find(Id);
            return File(envio.BinarioTR, "APPLICATION/octet-stream", "TRPAGOS.TXT");
        }

        [ValidarPermisos]
        public IActionResult _DatosEnvio(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Id == Id);
            EnviosBNADTO enviodto = new EnviosBNADTO();
            if (envio == null)
            {
                EnviosBNA nuevoenvio = new EnviosBNA();
                nuevoenvio.Denominacion = nuevoenvio.Liquidacion.Nombre;
                nuevoenvio.FechaCompensacion = nuevoenvio.Liquidacion.FechaPeriodoFinal;
                nuevoenvio.FechaPagoGT = Convert.ToDateTime(nuevoenvio.FechaCompensacion).DayOfWeek == DayOfWeek.Friday ? Convert.ToDateTime(nuevoenvio.FechaCompensacion).AddDays(3) : Convert.ToDateTime(nuevoenvio.FechaCompensacion).AddDays(1);
                nuevoenvio.FechaInicioTR = DateTime.Today.DayOfWeek == DayOfWeek.Thursday ? DateTime.Today.AddDays(5) : DateTime.Today.DayOfWeek == DayOfWeek.Friday ? DateTime.Today.AddDays(4) : DateTime.Today.AddDays(3);
                nuevoenvio.FechaFinalTR = Convert.ToDateTime(Convert.ToDateTime(nuevoenvio.FechaInicioTR).ToString("MM") + "/" + common.DiasDelMes(Convert.ToDateTime(nuevoenvio.FechaInicioTR).Month).ToString() + "/" + Convert.ToDateTime(nuevoenvio.FechaInicioTR).ToString("yyyy"));
                nuevoenvio.Fecha = DateTime.Now;
                Context.EnviosBNA.Add(nuevoenvio);
                Context.SaveChanges();
                envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            }
            ViewBag.CuentasDebito = Context.TiposEnvios.Where(x => x.Seleccionable == true).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(envio);
        }
        [HttpPost]
        [ValidarPermisos]
        public IActionResult _DatosEnvio(EnviosBNA envio)
        {
            Personas persona = _common.TraePersona();
            var actualizaenvio = Context.EnviosBNA.Find(envio.Id);
            actualizaenvio.Denominacion = envio.Denominacion;
            actualizaenvio.FechaCompensacion = envio.FechaCompensacion;
            actualizaenvio.FechaInicioTR = envio.FechaInicioTR;
            actualizaenvio.FechaFinalTR = envio.FechaFinalTR;
            actualizaenvio.FechaPagoGT = envio.FechaPagoGT;
            actualizaenvio.NumerosSIDIF = envio.NumerosSIDIF;
            actualizaenvio.Responsable = persona;
            actualizaenvio.Fecha = DateTime.Now;
            Context.EnviosBNA.Update(actualizaenvio);
            Context.SaveChanges();
            return RedirectToAction("Index", "EnviosBNA");
        }
        [ValidarPermisos]
        public IActionResult _Delete(int Id)
        {
            var envio = Context.EnviosBNA.Find(Id);
            var renglones = Context.EnviosBNARenglones.Where(x => x.Cabecera.Id == Id);
            foreach (var renglon in renglones)
            {
                var renglonmodifica = renglon.ReenvioDe;
                renglonmodifica.ReenviadoResponsable = null;
                renglonmodifica.FechaReenviado = null;
                Context.EnviosBNARenglones.Update(renglonmodifica);
            }
            envio.FechaBaja = DateTime.Now;
            Context.EnviosBNA.Update(envio);
            Context.SaveChanges();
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
        public IActionResult _NotaTR(int Id)
        {
            string parametros = "&EnvioId=" + Id.ToString();
            @ViewBag.Reporte = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("NotaTR", parametros, "PDF", Context));
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _ReporteTR(int Id)
        {
            string parametros = "&EnvioId=" + Id.ToString();
            @ViewBag.Reporte = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("ReporteTR", parametros, "PDF", Context));
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _EnviaLote(int Id)
        {
            Personas persona = _common.TraePersona();
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Id == Id);
            envio.EnviadoPor = persona;
            envio.FechaEnviado = DateTime.Now;
            Context.EnviosBNA.Update(envio);
            Context.SaveChanges();
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _RendirLote(int Id)
        {
            Personas persona = _common.TraePersona();
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Id == Id);
            envio.RendidaPor = persona;
            envio.FechaRendido = DateTime.Now;
            Context.EnviosBNA.Update(envio);
            Context.SaveChanges();
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _SubeRendicion(int Id)
        {
            var liquidacion = Context.EnviosBNA.Find(Id);
            return PartialView(liquidacion);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _SubeRendicion(EnviosBNA liquidacion, IFormFile rendicion)
        {
            var persona = _common.TraePersona();
            var envio = Context.EnviosBNA.Find(liquidacion.Id);
            if (Path.GetExtension(rendicion.FileName).ToUpper() != ".TXT")
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar un Archivo TXT!!!!");
                return Redirect("/");
            }
            using (var reader = new StreamReader(rendicion.OpenReadStream()))
            {
                string errores = "";
                while (reader.Peek() >= 0)
                {
                    string linea = reader.ReadLine();
                    if (linea.Substring(0, 1) == "2")
                    {
                        var renglon = Context.EnviosBNARenglones.FirstOrDefault(x => x.Haberes == true && x.Cabecera.Id == liquidacion.Id && x.Persona.DNI == Convert.ToInt32(linea.Substring(49, 8)));
                        if (renglon != null)
                        {
                            if (linea.Substring(123, 8) == "ACEPTADO")
                            {
                                renglon.PagadoResponsable = persona;
                                renglon.FechaPagado = DateTime.Now;
                            }
                            else
                            {
                                renglon.RechazadoResponsable = persona;
                                renglon.FechaRechazado = DateTime.Now;
                            }
                            Context.EnviosBNARenglones.Update(renglon);
                        }
                        else
                        {
                            errores += linea.Substring(49, 8) + " ,";
                        }
                    }
                }
                if (errores != "")
                {
                    AddPageAlerts(PageAlertType.Error, "Rendicion Ingresada Con Los Siguientes Errores: DNIs " + errores + " No Encontrados!!!!");
                }
                else
                {
                    AddPageAlerts(PageAlertType.Success, "Rendicion Ingresada Exitosamente!!!");
                }
            }
            Context.SaveChanges();
            return RedirectToAction("Index", "EnviosBNA");
        }
    }
}