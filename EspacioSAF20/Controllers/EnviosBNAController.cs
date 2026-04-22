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

namespace EspacioSAF20.Controllers
{
    public class EnviosBNAController : BaseController
    {
        public EnviosBNAController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index(int Id)
        {
            ViewBag.PermiteAgregar=false;
            if (Context.ElevacionCGEViaticos.Count(x=>x.EnvioEquipoBanco!=null && x.EnviadoBNA==null)>0)
            {
                ViewBag.PermiteAgregar = true;
            }
            ViewBag.Id = Id;
            return View();
        }
        [ValidarPermisos]
        public ActionResult IndexRenglones(int Id)
        {
            ViewBag.LiquidacionId = Id;
            return PartialView("IndexRenglones");
        }
        [ValidarPermisos]
        public IActionResult EnviosBNADataTable()
        {
            var liquidaciones = Context.EnviosBNA.OrderByDescending(x=>x.Fecha).Where(x=>x.Tipo.Id==4 && x.FechaAnulado==null).Select(x => new EnviosBNADTO {CantidadGT=x.CantidadGT,CantidadTR=x.CantidadTR,Denominacion=x.Denominacion,Fecha=x.Fecha,FechaCompensacion=x.FechaCompensacion,Id=x.Id,ImporteGT=x.ImporteGT, ImporteTR=x.ImporteTR }).AsQueryable();
            return DataTable(liquidaciones);
        }
        [ValidarPermisos]
        public IActionResult EnviosBNARenglonesDataTable(int Id)
        {
            var renglones = Context.EnviosBNARenglones.Where(x => x.Cabecera.Id == Id).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new EnviosBNARenglonesDTO { Apellido = x.Persona.Apellido, DNI = x.Persona.DNI.ToString(), Grado = x.Persona.Categoria.Abreviatura, Id = x.Id, Importe = x.Importe, Nombres = x.Persona.Nombres, Estado = x.FechaPagado != null ? "Pagado" : x.FechaRechazado != null ? "Rechazado" : "Pendiente", EstadoId = x.FechaPagado != null ? 2 : x.FechaRechazado != null ? 3 : 1,Tipo=x.Haberes==true?"Haberes":"Embargo" }).AsQueryable();
            return DataTable(renglones);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            var rendiciones = Context.ElevacionCGEViaticos.Where(x => x.EnviadoBNA == null && x.EnvioEquipoBanco!=null).OrderBy(x => x.EnvioEquipoBanco).Select(x => new ElevacionViaticosDTO { Id = x.Id, Descripcion = x.Descripcion,AnoOP=x.AnoOP,FechaOP=x.ConfeccionOP,NumeroOP=x.NumeroOP,Seleccionar=true,Importe=x.Importe.ToString("c2")  }).ToList();
            EnvioBNAViaticosDTO elevacion = new EnvioBNAViaticosDTO();
            elevacion.Renglones = rendiciones;
            return PartialView(elevacion);
        }
        [HttpPost]
        [ValidarPermisos]
        public ActionResult _Create(EnvioBNAViaticosDTO elevaciondto)
        {
            if (elevaciondto.Descripcion==null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Especificar Una Descripcion!!!");
                return RedirectToAction("index");
            }
            EnviosBNA envio = new EnviosBNA();
            envio.Denominacion = elevaciondto.Descripcion;
            envio.Fecha = DateTime.Now;
            envio.Tipo = Context.TiposEnvios.Find(4);
            Context.EnviosBNA.Add(envio);
            Context.SaveChanges();
            foreach (var renglon in elevaciondto.Renglones)
            {
                if (renglon.Seleccionar == true)
                {
                    var elevacion = Context.ElevacionCGEViaticos.Find(renglon.Id);
                    elevacion.EnvioBNA = envio;
                    elevacion.EnviadoBNA = DateTime.Now;
                    Context.ElevacionCGEViaticos.Update(elevacion);
                }
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Envio a BNA Generado Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult _DatosEnvio(int Id)
        {
            var envio = Context.EnviosBNA.Find(Id);
            if (envio.FechaCompensacion==null)
            {
                envio.FechaCompensacion = envio.FechaPagoGT = Convert.ToDateTime(envio.Fecha).DayOfWeek == DayOfWeek.Friday ? Convert.ToDateTime(envio.Fecha).AddDays(3) : Convert.ToDateTime(envio.Fecha).AddDays(1);
                envio.FechaPagoGT = Convert.ToDateTime(envio.FechaCompensacion).DayOfWeek == DayOfWeek.Friday ? Convert.ToDateTime(envio.FechaCompensacion).AddDays(3) : Convert.ToDateTime(envio.FechaCompensacion).AddDays(1);
                envio.FechaInicioTR =  envio.FechaPagoGT;
                envio.FechaFinalTR = Convert.ToDateTime(Convert.ToDateTime(envio.FechaInicioTR).ToString("MM") + "/" + common.DiasDelMes(Convert.ToDateTime(envio.FechaInicioTR).Month).ToString() + "/" + Convert.ToDateTime(envio.FechaInicioTR).ToString("yyyy"));
                Context.EnviosBNA.Update(envio);
                Context.SaveChanges();
            }
            return PartialView(envio);
        }
        [HttpPost]
        [ValidarPermisos]
        public IActionResult _DatosEnvio(EnviosBNA envio)
        {
            var actualizaenvio = Context.EnviosBNA.Find(envio.Id);
            actualizaenvio.Denominacion = envio.Denominacion;
            actualizaenvio.FechaCompensacion = envio.FechaCompensacion; 
            actualizaenvio.FechaInicioTR = envio.FechaInicioTR;
            actualizaenvio.FechaFinalTR = envio.FechaFinalTR;
            actualizaenvio.FechaPagoGT = envio.FechaPagoGT;
            actualizaenvio.NumerosSIDIF = envio.NumerosSIDIF;
            actualizaenvio.Observaciones = envio.Observaciones;
            actualizaenvio.Responsable =_common.TraePersona();
            actualizaenvio.Fecha = DateTime.Now;
            Context.EnviosBNA.Update(actualizaenvio);
            Context.SaveChanges();
            return RedirectToAction("Index", "EnviosBNA");
        }

        [ValidarPermisos]
        public IActionResult _GeneraBinarios(int Id)
        {
            DateTime arranca = DateTime.Now;
            var envio = Context.EnviosBNA.Find(Id);
            if (envio==null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Completar Los Datos Del Envio!!!");
                return RedirectToAction("Index", "EnviosBNA");
            }
            var renglonesborra = Context.EnviosBNARenglones.Where(x => x.Cabecera.Id == envio.Id);
            Context.EnviosBNARenglones.RemoveRange(renglonesborra);
            Context.SaveChanges();
            StringBuilder strgt = new StringBuilder();
            StringBuilder strtr = new StringBuilder();
            StringBuilder strtrtotal = new StringBuilder();
            var bna = Context.DatosBNA.FirstOrDefault();
            int numeroenvio = Context.EnviosBNA.Count(x => Convert.ToDateTime(x.FechaInicioTR).ToString("yyyyMM") == Convert.ToDateTime(envio.FechaInicioTR).ToString("yyyyMM") && x.ImporteTR > 0);
            var renglones = Context.ViaticosRenglones
                .Where(x => x.ViaticoCabecera.Rendicion.Elevacion.EnvioBNA.Id==Id)
                .GroupBy(x => new { x.Persona.Id })
                .Select(z => new EnviosRenglonesDTO { DNI = z.Key.Id, Importe = Convert.ToDecimal(z.Sum(x => x.Importe))});

            int registrosgt = 0;
            int registrostr = 0;
            decimal totalgt = 0;
            decimal totaltr = 0;
            foreach (var renglon in renglones)
            {
                var nuevorenglon = new EnviosBNARenglones();
                nuevorenglon.Cabecera = envio;
                nuevorenglon.Importe = renglon.Importe;
                try
                {
                    var persona = Context.Personas.Find(renglon.DNI);
                    if (persona.Baja!=null)
                    {
                        persona = Context.Personas.FirstOrDefault(x => x.DNI == persona.DNI && x.Baja == null && x.Unidad != null);
                        if (persona == null)
                        {
                            AddPageAlerts(PageAlertType.Error, "DNI: " + renglon.DNI.ToString() + " De Baja");
                        }
                    }
                    if (persona != null)
                    {
                        nuevorenglon.Persona = persona;
                        nuevorenglon.CBU = nuevorenglon.Persona.CBU;
                        nuevorenglon.NumeroCuentaBNA = nuevorenglon.Persona.CuentaBNA;
                        nuevorenglon.Sucursal = nuevorenglon.Persona.Unidad.SucursalBNA;
                        nuevorenglon.Haberes = true;
                        Context.EnviosBNARenglones.Add(nuevorenglon);
                        string importe = nuevorenglon.Importe.ToString("F2").Replace(".", "").PadLeft(10, '0');
                        if (nuevorenglon.Persona.CBU != null)
                        {
                            strgt.AppendLine("20" + nuevorenglon.Persona.CBU + importe + nuevorenglon.Persona.NOU.ToString().PadLeft(15, '0') + nuevorenglon.Persona.DNI.ToString().PadRight(22, ' ') + "1" + "02" + nuevorenglon.Persona.Cuil + "00" + nuevorenglon.Persona.Id.ToString().PadLeft(13, '0') + "0000" + "".PadRight(96));
                            registrosgt = registrosgt + 1;
                            totalgt = totalgt + renglon.Importe;
                        }
                        else
                        {
                            var sucursal = common.padl0(nuevorenglon.Persona.Unidad.SucursalBNA.Codigo.ToString(), 4);
                            var personasucursal = Context.PersonasCuentasBancarias.Where(x => x.Persona.Id == nuevorenglon.Persona.Id && x.FechaCGE != null).OrderByDescending(x => x.FechaCGE).FirstOrDefault();
                            if (personasucursal != null)
                            {
                                sucursal = common.padl0(personasucursal.Sucursal.Codigo.ToString(), 4);
                            }
                            strtr.AppendLine("01" + Convert.ToDateTime(envio.FechaInicioTR).ToString("yyyyMMdd") + Convert.ToDateTime(envio.FechaFinalTR).ToString("yyyyMMdd") + common.padl0("0", 11) + common.padl0(nuevorenglon.Persona.DNI.ToString(), 20) + common.padr(nuevorenglon.Persona.Apellido.Trim() + " " + nuevorenglon.Persona.Nombres.Trim(), 27) + nuevorenglon.Persona.TipoDocumento.CodigoBNATR + common.padl0(nuevorenglon.Persona.DNI.ToString(), 8) + common.padl0("0", 11) + "".PadRight(27) + common.padl0("0", 10) + "001000" + importe + "".PadRight(384) + "00" + importe + common.padl0("0", 14) + importe + Convert.ToDateTime(envio.FechaInicioTR).ToString("yyyyMM") + common.padl0(numeroenvio.ToString(), 2) + "0" + sucursal + "000000000000" + "".PadRight(368) + Convert.ToDateTime(envio.FechaInicioTR).ToString("yyyyMMdd") + "".PadRight(29));
                            registrostr = registrostr + 1;
                            totaltr = totaltr + renglon.Importe;
                        }
                    }
                }
                catch 
                {
                    AddPageAlerts(PageAlertType.Error, "DNI: " + renglon.DNI.ToString() + " De Baja");
                }            
            }
            if (totalgt > 0)
            {
                strgt.AppendLine("3" + totalgt.ToString("F2").Replace(".", "").PadLeft(15, '0') + registrosgt.ToString().PadLeft(7, '0') + "".PadRight(94, '0') + "".PadRight(83, ' '));
                StringBuilder strgttotal = new StringBuilder();
                strgttotal.AppendLine("1" + bna.CUIT + bna.Sucursal + bna.CBU.Substring(8, 14) + "0" + Convert.ToDateTime(envio.FechaCompensacion).ToString("yyyyMMdd") + envio.Denominacion.PadRight(20, ' ').Substring(0, 20) + "SUE" + "1" + bna.Convenio + envio.Id.ToString().PadLeft(6, '0') + "".PadLeft(121, ' '));
                strgttotal.AppendJoin("",strgt);
                envio.Binario = Encoding.UTF8.GetBytes(strgttotal.ToString());
                envio.ImporteGT = totalgt;
                envio.CantidadGT = registrosgt;
            }
            if (totaltr > 0)
            {
                StringBuilder strgttotal = new StringBuilder();
                strtrtotal.AppendLine("00" + bna.ConvenioTR + Convert.ToDateTime(envio.FechaInicioTR).ToString("yyyyMM") + bna.Entidad + common.padl0(registrostr.ToString(), 10) + common.padl0d(totaltr, 10, 2) + Convert.ToDateTime(envio.FechaInicioTR).ToString("yyyyMMdd") + Convert.ToDateTime(envio.FechaFinalTR).ToString("yyyyMMdd") + "".PadLeft(947));
                strtrtotal.AppendJoin("", strtr);
                envio.BinarioTR = Encoding.UTF8.GetBytes(strtrtotal.ToString());
                envio.ImporteTR = totaltr;
                envio.CantidadTR = registrostr;
            }
            envio.HashQR = common.Encrypt(envio.Id.ToString() + DateTime.Now.ToString(), "ENV");
            envio.QR = common.TraeQR(envio.HashQR);
            Context.EnviosBNA.Update(envio);
            Context.SaveChanges();
            ViewBag.TiempoCalculo = Convert.ToInt32((DateTime.Now - arranca).TotalMinutes);
            return PartialView(envio);
        }

        [ValidarPermisos]
        public IActionResult _Pagador(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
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
        public IActionResult _NotaGT(int Id)
        {
            var envio = Context.EnviosBNA.Find(Id);
            string parametros = "&EnvioId=" + envio.Id.ToString();
            @ViewBag.Reporte = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("NotaGT", parametros, "PDF", Context));
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _ReporteGT(int Id)
        {
            var envio = Context.EnviosBNA.Find(Id);
            string parametros = "&EnvioId=" + envio.Id.ToString();
            @ViewBag.Reporte = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("ReporteGT", parametros, "PDF", Context));
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _NotaTR(int Id)
        {
            var envio = Context.EnviosBNA.Find(Id);
            string parametros = "&EnvioId=" + envio.Id.ToString();
            @ViewBag.Reporte = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("NotaTR", parametros, "PDF", Context));
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _ReporteTR(int Id)
        {
            var envio = Context.EnviosBNA.Find(Id);
            string parametros = "&EnvioId=" + envio.Id.ToString();
            @ViewBag.Reporte = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("ReporteTR", parametros, "PDF", Context));
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _MarcaRechazado(int Id)
        {
            Personas persona = _common.TraePersona();
            var renglon = Context.EnviosBNARenglones.Find(Id);
            renglon.RechazadoResponsable = persona;
            renglon.FechaRechazado = DateTime.Now;
            Context.EnviosBNARenglones.Update(renglon);
            Context.SaveChanges();
            return RedirectToAction("Index", new { Id = renglon.Cabecera.Liquidacion.Id });
        }
        [ValidarPermisos]
        public IActionResult _MarcaPagado(int Id)
        {
            Personas persona = _common.TraePersona();
            var renglon = Context.EnviosBNARenglones.Find(Id);
            renglon.PagadoResponsable = persona;
            renglon.FechaPagado = DateTime.Now;
            Context.EnviosBNARenglones.Update(renglon);
            Context.SaveChanges();
            return RedirectToAction("Index", new { Id = renglon.Cabecera.Liquidacion.Id });
        }
        [ValidarPermisos]
        public IActionResult _MarcaPendiente(int Id)
        {
            Personas persona = _common.TraePersona();
            var renglon = Context.EnviosBNARenglones.Find(Id);
            renglon.PagadoResponsable = null;
            renglon.FechaPagado = null;
            renglon.RechazadoResponsable = null;
            renglon.FechaRechazado = null;
            Context.EnviosBNARenglones.Update(renglon);
            Context.SaveChanges();
            return RedirectToAction("Index", new { Id = renglon.Cabecera.Liquidacion.Id });
        }
        [ValidarPermisos]
        public IActionResult _Anular(int Id)
        {
            var envio = Context.EnviosBNA.Find(Id);
            envio.FechaAnulado = DateTime.Now;
            envio.PersonaAnulado = _common.TraePersona();
            Context.EnviosBNA.Update(envio);
            var renglones = Context.ElevacionCGEViaticos.Where(x => x.EnvioBNA.Id == Id);
            foreach (var renglon in renglones)
            {
                renglon.EnvioBNA = null;
                renglon.EnviadoBNA = null;
                Context.ElevacionCGEViaticos.Update(renglon);
            }
            Context.SaveChanges();
           return RedirectToAction("Index");
        }
    }
}