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
using Microsoft.CodeAnalysis.VisualBasic.Syntax;

namespace MicPersonas20.Controllers
{
    public class EnviosBNAController : BaseController
    {
        public EnviosBNAController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index(int Id)
        {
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
            Personas persona = _common.TraePersona();
            var liquidaciones = Context.LiquidacionesMensuales.Where(x=>x.FechaBaja==null)
                .Select(x => new LiquidacionesMensualesDTO {Fecha = x.FechaPeriodoInicio, FechaAperturaBajada = x.FechaAperturaBajada, FechaAperturaSubida = x.FechaAperturaSubida, FechaCierreSubida = x.FechaCierreSubida, Id = x.Id, Nombre = x.Nombre, Periodo = x.Periodo,
                    ImporteGT = Context.EnviosBNA.FirstOrDefault(z => z.Liquidacion.Id == x.Id)==null?"": Context.EnviosBNA.FirstOrDefault(z => z.Liquidacion.Id == x.Id).ImporteGT.ToString("c2"), 
                    ImporteGT2 = Context.EnviosBNA.FirstOrDefault(z => z.Liquidacion.Id == x.Id) == null ? "" : Context.EnviosBNA.FirstOrDefault(z => z.Liquidacion.Id == x.Id).ImporteGT2.ToString("c2"),
                    ImporteGT3 = Context.EnviosBNA.FirstOrDefault(z => z.Liquidacion.Id == x.Id) == null ? "" : Context.EnviosBNA.FirstOrDefault(z => z.Liquidacion.Id == x.Id).ImporteGT3.ToString("c2"),
                    ImporteGT4 = Context.EnviosBNA.FirstOrDefault(z => z.Liquidacion.Id == x.Id) == null ? "" : Context.EnviosBNA.FirstOrDefault(z => z.Liquidacion.Id == x.Id).ImporteGT4.ToString("c2"),
                    ImporteGT5 = Context.EnviosBNA.FirstOrDefault(z => z.Liquidacion.Id == x.Id) == null ? "" : Context.EnviosBNA.FirstOrDefault(z => z.Liquidacion.Id == x.Id).ImporteGT5.ToString("c2"),
                    ImporteGT6 = Context.EnviosBNA.FirstOrDefault(z => z.Liquidacion.Id == x.Id) == null ? "" : Context.EnviosBNA.FirstOrDefault(z => z.Liquidacion.Id == x.Id).ImporteGT6.ToString("c2"),
                    ImporteGT7 = Context.EnviosBNA.FirstOrDefault(z => z.Liquidacion.Id == x.Id) == null ? "" : Context.EnviosBNA.FirstOrDefault(z => z.Liquidacion.Id == x.Id).ImporteGT7.ToString("c2"),
                    ImporteEM = Context.EnviosBNA.FirstOrDefault(z => z.Liquidacion.Id == x.Id) == null ? "" : Context.EnviosBNA.FirstOrDefault(z => z.Liquidacion.Id == x.Id).ImporteEM.ToString("c2"),
                    Estado=Context.EnviosBNA.FirstOrDefault(z=>z.Liquidacion.Id==x.Id).FechaEnviado==null?"En Proceso": Context.EnviosBNA.FirstOrDefault(z => z.Liquidacion.Id == x.Id).FechaRendido == null?"Enviado":"Rendido",
                    EstadoId = Context.EnviosBNA.FirstOrDefault(z => z.Liquidacion.Id == x.Id).FechaEnviado == null ? 1 : Context.EnviosBNA.FirstOrDefault(z => z.Liquidacion.Id == x.Id).FechaRendido == null ? 2 : 3,
                    ImporteTR = Context.EnviosBNA.FirstOrDefault(z=>z.Liquidacion.Id==x.Id)==null?"": Context.EnviosBNA.FirstOrDefault(z => z.Liquidacion.Id == x.Id).ImporteTR.ToString("c2")}).OrderByDescending(x => x.Periodo).AsQueryable();
            return DataTable(liquidaciones);
        }
        [ValidarPermisos]
        public IActionResult EnviosBNARenglonesDataTable(int Id)
        {
            var renglones = Context.EnviosBNARenglones.Where(x => x.Cabecera.Liquidacion.Id == Id).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new EnviosBNARenglonesDTO { Apellido = x.Persona.Apellido, DNI = x.Persona.DNI.ToString(), Grado = x.Persona.Categoria.Abreviatura, Id = x.Id, Importe = x.Importe, Nombres = x.Persona.Nombres, Estado = x.FechaPagado != null ? "Pagado" : x.FechaRechazado != null ? "Rechazado" : "Pendiente", EstadoId = x.FechaPagado != null ? 2 : x.FechaRechazado != null ? 3 : 1,CuentaBNA=x.Embargos==true?"Embargo CBU:"+x.CBU.ToString()+" Cuenta/Subcta: "+x.Embargo.Cuenta.ToString()+"/"+x.Embargo.SubCuenta.ToString() :x.NumeroCuentaBNA==null?("Ventanilla: "+x.Persona.Unidad.SucursalBNA.Nombre+" - "+x.Persona.Unidad.SucursalBNA.Domicilio+ " - "+ x.Persona.Unidad.SucursalBNA.Codigo.ToString()): " - Cta Haberes: " + x.NumeroCuentaBNA,Tipo=x.Embargos==true?"Embargo":"Haber",TipoRenglon=x.Devuelto==true?"Devuelto":"Pagado"}).AsQueryable();
            return DataTable(renglones);
        }
        [ValidarPermisos]
        public IActionResult _ArchivoAltas(int Id)
        {
            var bna = Context.DatosBNA.FirstOrDefault();
            var altas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id==Id && x.Persona.CBU == null && x.Persona.Baja == null && x.Persona.DNI > 0).Select(x=> new { DNI = x.Persona.DNI } ).Distinct();
            StringBuilder str = new StringBuilder();
            foreach (var altapersona in altas)
            {
                var alta = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == Id && x.Persona.CBU == null && x.Persona.Baja == null && x.Persona.DNI ==altapersona.DNI).Persona;
                if (alta.Categoria.Escalafon.Docente==true)
                {
                    var cuenta = Context.Personas.FirstOrDefault(x => x.DNI == alta.DNI && x.CBU != null);
                    if (cuenta!=null)
                    {
                        alta.CBU = cuenta.CBU;
                        alta.CuentaBNA = cuenta.CuentaBNA;
                        alta.NumeroTarjetaDebito = cuenta.NumeroTarjetaDebito;
                        Context.Personas.Update(alta);
                        continue;
                    }
                }
                if (alta.Unidad.SucursalBNA == null)
                {
                    AddPageAlerts(PageAlertType.Error, "La Unidad "+alta.Unidad.Codigo +" - "+alta.Unidad.Nombre + " No Tiene Sucursal Asignada!!!!");
                    return RedirectToAction("Index", "Bancos");
                }

                string sucursal = alta.Unidad.SucursalBNA.Codigo.PadLeft(4, '0');
                string nou = alta.NOU.ToString().PadLeft(20, '0');
                if (alta.Apellido==null)
                {
                    AddPageAlerts(PageAlertType.Error, alta.DNI.ToString()+" Sin Apellido!!!!");
                    return RedirectToAction("Index", "Bancos");
                }
                string apellido = common.sin_simbolos(alta.Apellido).PadRight(40, ' ').Substring(0, 40);
                if (alta.Nombres == null)
                {
                    AddPageAlerts(PageAlertType.Error, alta.DNI.ToString() + " Sin Nombres!!!!");
                    return RedirectToAction("Index", "Bancos");
                }
                string nombres = common.sin_simbolos( alta.Nombres).PadRight(40, ' ').Substring(0, 40);
                if (alta.TipoDocumento == null)
                {
                    alta.TipoDocumento = Context.TiposDocumento.Find(1);
                    Context.Personas.Update(alta);
                }
                string tipodocumento = alta.TipoDocumento.CodigoBNA.PadRight(2, ' ').Substring(0, 2);
                string dni = alta.DNI.ToString().PadLeft(8, '0');
                string cuil = alta.Cuil.ToString().PadLeft(11, '0');
                string fechanacimiento = alta.FechaNacimiento.ToString("yyyyMMdd");
                if (alta.Sexo==null)
                {
                    var existente = Context.Personas.FirstOrDefault(x => x.DNI == alta.DNI && x.Sexo != null);
                    if (existente != null)
                    {
                        alta.Sexo = existente.Sexo;
                        Context.Personas.Update(alta);
                    }
                    else
                    {
                        AddPageAlerts(PageAlertType.Error, "El Causante " + apellido + ", " + nombres + " - DNI: " + dni + " Debe completar Sexo");
                        return RedirectToAction("Index", "EnviosBNA");
                    }
                }
                string sexo = alta.Sexo.CodigoBNA;
                if (alta.EstadoCivil == null)
                {
                    alta.EstadoCivil = Context.TiposEstadosCiviles.Find(1);
                    Context.Personas.Update(alta);
                }
                string estadocivil = alta.EstadoCivil.CodigoBNA;
                if (alta.Unidad.Calle == null)
                {
                    AddPageAlerts(PageAlertType.Error, alta.Unidad.Codigo.ToString() + " Unidad Sin Calle!!!!");
                    return RedirectToAction("Index", "Bancos");
                }
                string calle = common.sin_simbolos(alta.Unidad.Calle).PadRight(30, ' ').Substring(0, 30);
                string numero = common.sin_simbolos(alta.Unidad.Numero.Trim()).PadLeft(6, '0').Substring(0, 6);
                if (numero.Contains("SN") )
                {
                    numero = "      ";
                }
                string espacio1 = "".PadRight(7, ' ');
                string codigopostal = common.sin_simbolos(alta.Unidad.CodigoPostal).PadLeft(5, ' ').Substring(0, 5);
                if (alta.Unidad.CodigoPostal.ToUpper().Contains("S/N") || alta.Unidad.CodigoPostal.ToUpper().Contains("SN"))
                {
                    codigopostal = "     ";
                }
                string localidad = common.sin_simbolos(alta.Unidad.Localidad).PadRight(20, ' ').Substring(0, 20);
                string provincia = alta.Unidad.Provincia.CodigoBNA.Substring(0, 2);
                string telefono = common.sin_simbolos(alta.Unidad.Telefono).PadRight(15, ' ').Substring(0, 15);
                string fax = common.sin_simbolos(alta.Unidad.FAX).PadRight(15, ' ').Substring(0, 15);
                string domicilio = calle + numero + espacio1 + codigopostal + localidad + provincia + telefono + fax;
                string calle2 = common.sin_simbolos(bna.Calle).PadRight(30, ' ').Substring(0, 30);
                string numero2 = common.sin_simbolos(bna.Numero).PadRight(6, ' ').Substring(0, 6);
                if (numero2.Contains("SN"))
                {
                    numero2 = "      ";
                }
                string codigopostal2 = common.sin_simbolos(bna.CodigoPostal).PadLeft(5, '0');
                string localidad2 = common.sin_simbolos(bna.Localidad).PadRight(20, ' ').Substring(0, 20);
                if (bna.CodigoPostal.ToUpper().Contains("S/N") || bna.CodigoPostal.ToUpper().Contains("SN"))
                {
                    codigopostal2 = "     ";
                }
                string provincia2 = common.sin_simbolos(bna.Provincia);
                string telefono2 =common.sin_simbolos( bna.telefono).PadRight(15, ' ').Substring(0, 15);
                string fax2 = common.sin_simbolos(bna.FAX).PadRight(15, ' ').Substring(0, 15);
                string domicilio2 = calle2 + numero2 + espacio1 + codigopostal2 + localidad2 + provincia2 + telefono2 + fax2;
                str.AppendLine("AH" + bna.Sigla + sucursal + nou + "P" + "SF" + "06" + "F" + apellido + nombres + tipodocumento + dni + "CFI2" + cuil + fechanacimiento + "AR" + sexo + estadocivil + domicilio + domicilio2 );
            }
            Context.SaveChanges();
            return File(Encoding.UTF8.GetBytes(str.ToString()), "APPLICATION/octet-stream", "AltasBNA.txt");
        }
        [ValidarPermisos]
        public IActionResult _SubeRefresh(int Id)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(Id);
            return PartialView(liquidacion);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _SubeRefresh(LiquidacionesMensuales liquidacion, IFormFile refresh)
        {
            var liquidacionmensual = Context.LiquidacionesMensuales.Find(liquidacion.Id);
            if (Path.GetExtension(refresh.FileName).ToUpper() != ".TXT")
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar un Archivo TXT!!!!");
                return Redirect("/");
            }
            using (var reader = new StreamReader(refresh.OpenReadStream()))
            {
                string errores = "";
                while (reader.Peek() >= 0)
                {
                    string linea = reader.ReadLine();
                    if (linea.Length == 130)
                    {
                        var personas = Context.Personas.Where(x => x.Cuil == linea.Substring(114, 11));
                        if (personas.Count() == 0)
                        {
                            errores += linea.Substring(114, 11) + " - ";
                        }
                        else
                        {
                            foreach (var persona in personas)
                            {
                                persona.CBU = linea.Substring(33, 22);
                                persona.CuentaBNA = linea.Substring(55, 14);
                                persona.NumeroTarjetaDebito = linea.Substring(74, 18);
                                persona.SucursalBNA = Context.SucursalesBNA.FirstOrDefault(x => Convert.ToInt32(x.Codigo) == Convert.ToInt32(linea.Substring(55, 4)));
                                Context.Personas.Update(persona);
                            }
                        }
                    }
                }
                if (errores != "")
                {
                    AddPageAlerts(PageAlertType.Error, "Refresh Ingresado Con Los Siguientes Errores: " + errores);
                }
                else
                {
                    AddPageAlerts(PageAlertType.Success, "Refresh Ingresado Exitosamente!!!");
                }
            }
            Context.SaveChanges();
            return RedirectToAction("Index", "EnviosBNA");
        }
        [ValidarPermisos]
        public IActionResult _DatosEnvio(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            EnviosBNADTO enviodto = new EnviosBNADTO();
            if (envio == null)
            {
                EnviosBNA nuevoenvio = new EnviosBNA();
                var liquidacion=Context.LiquidacionesMensuales.Find(Id);
                nuevoenvio.Liquidacion = liquidacion;
                nuevoenvio.Denominacion = nuevoenvio.Liquidacion.Nombre;
                nuevoenvio.FechaCompensacion = nuevoenvio.Liquidacion.FechaPeriodoFinal;
                nuevoenvio.FechaPagoGT = Convert.ToDateTime(nuevoenvio.FechaCompensacion).DayOfWeek == DayOfWeek.Friday ? Convert.ToDateTime(nuevoenvio.FechaCompensacion).AddDays(3) : Convert.ToDateTime(nuevoenvio.FechaCompensacion).AddDays(1);
                nuevoenvio.FechaInicioTR = DateTime.Today.DayOfWeek == DayOfWeek.Thursday ? DateTime.Today.AddDays(5) : DateTime.Today.DayOfWeek == DayOfWeek.Friday ? DateTime.Today.AddDays(4) : DateTime.Today.AddDays(3);
                nuevoenvio.FechaFinalTR = Convert.ToDateTime(Convert.ToDateTime(nuevoenvio.FechaInicioTR).ToString("MM") + "/" + common.DiasDelMes(Convert.ToDateTime(nuevoenvio.FechaInicioTR).Month).ToString() +"/"+ Convert.ToDateTime(nuevoenvio.FechaInicioTR).ToString("yyyy"));
                nuevoenvio.Fecha = DateTime.Now;
                Context.EnviosBNA.Add(nuevoenvio);
                Context.SaveChanges();
                envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            }
            ViewBag.CuentasDebito = Context.TiposEnvios.Where(x=>x.Seleccionable==true).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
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
            actualizaenvio.Observaciones = envio.Observaciones;
            actualizaenvio.Responsable = persona;
            actualizaenvio.Fecha = DateTime.Now;
            actualizaenvio.NumerosSIDIFEM = envio.NumerosSIDIFEM;
            actualizaenvio.FechaEM = envio.FechaEM;
            actualizaenvio.FechaPagoEM = envio.FechaPagoEM;
            actualizaenvio.FechaCompensacionEM = envio.FechaCompensacionEM;
            actualizaenvio.Tipo = Context.TiposEnvios.Find(envio.Tipo.Id);
            Context.EnviosBNA.Update(actualizaenvio);
            Context.SaveChanges();
            return RedirectToAction("Index", "EnviosBNA");
        }

        [ValidarPermisos]
        public IActionResult _GeneraBinarios(int Id)
        {
            DateTime arranca = DateTime.Now;
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            if (envio==null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Completar Los Datos Del Envio!!!");
                return RedirectToAction("Index", "EnviosBNA");
            }
            var renglonesborra = Context.EnviosBNARenglones.Where(x => x.Cabecera.Id == envio.Id && x.Haberes==true);
            Context.EnviosBNARenglones.RemoveRange(renglonesborra);
            Context.SaveChanges();
            StringBuilder strgt = new StringBuilder();
            StringBuilder strgt2 = new StringBuilder();
            StringBuilder strgt3 = new StringBuilder();
            StringBuilder strgt4 = new StringBuilder();
            StringBuilder strgt5 = new StringBuilder();
            StringBuilder strgt6 = new StringBuilder();
            StringBuilder strgt7 = new StringBuilder();
            StringBuilder strtr = new StringBuilder();
            StringBuilder strtrtotal = new StringBuilder();
            var bna = Context.DatosBNA.FirstOrDefault();
            int numeroenvio = Context.EnviosBNA.Count(x => Convert.ToDateTime(x.FechaInicioTR).ToString("yyyyMM") == Convert.ToDateTime(envio.FechaInicioTR).ToString("yyyyMM") && x.ImporteTR > 0);
            var renglones = Context.LiquidacionesRenglones
                .Where(x => x.Liquidacion.Id == envio.Liquidacion.Id && x.NoPresupuestario==false)
                .GroupBy(x => new { x.Persona.Persona.DNI })
                .Select(z => new EnviosRenglonesDTO { DNI = z.Key.DNI,Calde=z.Sum(x=>(x.Concepto.Codigo==36 && x.Concepto.Exterior==true)?x.Importe:0),Ganancias=z.Sum(x=>x.Concepto.Codigo==300?x.Importe:0), ReintegroGanancias = z.Sum(x => x.Concepto.Codigo == 5300 ? x.Importe : 0), Importe = z.Sum(x => x.Concepto.Exterior==false?(x.Importe * (x.Concepto.Signo == 1 ? 1 : x.Concepto.Signo == 2 ? -1 : 0 )):0) });
            
            int registrosgt = 0;
            int registrosgt2 = 0;
            int registrosgt3 = 0;
            int registrosgt4 = 0;
            int registrosgt5 = 0;
            int registrosgt6 = 0;
            int registrosgt7 = 0;
            int registrostr = 0;
            decimal totalgt = 0;
            decimal totalgt2 = 0;
            decimal totalgt3 = 0;
            decimal totalgt4 = 0;
            decimal totalgt5 = 0;
            decimal totalgt6 = 0;
            decimal totalgt7 = 0;
            decimal totaltr = 0;
            int archivo = 1;
            var exterior = Context.PersonasExterior.Where(x => x.FechaBaja == null && ((x.PorcentajeMonedaExtranjera==100 && x.IniciaHaberesMonedaExtranjera <= envio.Liquidacion.FechaPeriodoFinal && x.FinalizaHaberesMonedaExtranjera >= envio.Liquidacion.FechaPeriodoInicio)));
            foreach (var renglon in renglones)
            {
                decimal renglonimporte = renglon.Importe;
                if (renglon.Calde > 0)
                {
                    renglonimporte = renglonimporte + renglon.Ganancias;
                }
                if (!(renglonimporte > 0 && ((exterior.Count(x => x.Persona.DNI == renglon.DNI) == 0) || envio.Liquidacion.Tipo.GestionCCD == true || envio.Liquidacion.Tipo.Adelanto == true)))
                {
                    renglonimporte = 0;
                }
                if (renglonimporte==0 && renglon.ReintegroGanancias>0)
                {
                    renglonimporte = renglon.ReintegroGanancias;
                }
                if (renglonimporte > 0)
                {
                    var nuevorenglon = new EnviosBNARenglones();
                    nuevorenglon.Cabecera = envio;
                    nuevorenglon.Persona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Persona.DNI == renglon.DNI).Persona;
                    if (envio.Liquidacion.Tipo.GestionCCD == true)
                    {
                        renglonimporte=renglonimporte- Context.Bloqueos.Where(x => x.Persona.DNI == nuevorenglon.Persona.DNI && x.Liquidacion.Id == envio.Liquidacion.Id).Sum(x => x.Importe);
                    }
                    if (renglonimporte==0)
                    {
                        continue;
                    }
                    nuevorenglon.Importe = renglonimporte;
                    nuevorenglon.CBU = nuevorenglon.Persona.CBU;
                    nuevorenglon.NumeroCuentaBNA = nuevorenglon.Persona.CuentaBNA;
                    nuevorenglon.Sucursal = nuevorenglon.Persona.Unidad.SucursalBNA;
                    nuevorenglon.Haberes = true;
                    string importe = nuevorenglon.Importe.ToString("F2").Replace(".", "").PadLeft(10, '0');
                    if (nuevorenglon.Persona.CBU != null)
                    {
                        if (common.EsCbuValida(nuevorenglon.Persona.CBU)==false)
                        {
                            AddPageAlerts(PageAlertType.Error, "La CBU " + nuevorenglon.Persona.CBU + " es Invalida - DNI: " + nuevorenglon.Persona.DNI.ToString());
                            return PartialView(envio);
                        }
                        if (archivo == 1)
                        {
                            if (totalgt + renglonimporte < 10000000000)
                            {
                                registrosgt = registrosgt + 1;
                                totalgt = totalgt + renglonimporte;
                                strgt.AppendLine("20" + nuevorenglon.Persona.CBU + importe + nuevorenglon.Persona.NOU.ToString().PadLeft(15, '0') + nuevorenglon.Persona.DNI.ToString().PadRight(22, ' ') + "1" + "02" + nuevorenglon.Persona.Cuil + "00" + nuevorenglon.Persona.Id.ToString().PadLeft(13, '0') + "0000" + "".PadRight(96));
                            }
                            else
                            {
                                archivo = 2;
                            }
                        }
                        if (archivo == 2)
                        {
                            if (totalgt2 + renglonimporte < 10000000000)
                            {
                                archivo = 2;
                                registrosgt2 = registrosgt2 + 1;
                                totalgt2 = totalgt2 + renglonimporte;
                                strgt2.AppendLine("20" + nuevorenglon.Persona.CBU + importe + nuevorenglon.Persona.NOU.ToString().PadLeft(15, '0') + nuevorenglon.Persona.DNI.ToString().PadRight(22, ' ') + "1" + "02" + nuevorenglon.Persona.Cuil + "00" + nuevorenglon.Persona.Id.ToString().PadLeft(13, '0') + "0000" + "".PadRight(96));
                            }
                            else
                            {
                                archivo = 3;
                            }
                        }
                        if (archivo == 3)
                        {
                            if (totalgt3 + renglonimporte < 10000000000)
                            {
                                archivo = 3;
                                registrosgt3 = registrosgt3 + 1;
                                totalgt3 = totalgt3 + renglonimporte;
                                strgt3.AppendLine("20" + nuevorenglon.Persona.CBU + importe + nuevorenglon.Persona.NOU.ToString().PadLeft(15, '0') + nuevorenglon.Persona.DNI.ToString().PadRight(22, ' ') + "1" + "02" + nuevorenglon.Persona.Cuil + "00" + nuevorenglon.Persona.Id.ToString().PadLeft(13, '0') + "0000" + "".PadRight(96));
                            }
                            else
                            {
                                archivo = 4;
                            }
                        }
                        if (archivo == 4)
                        {
                            if (totalgt4 + renglonimporte < 10000000000)
                            {
                                archivo = 4;
                                registrosgt4 = registrosgt4 + 1;
                                totalgt4 = totalgt4 + renglonimporte;
                                strgt4.AppendLine("20" + nuevorenglon.Persona.CBU + importe + nuevorenglon.Persona.NOU.ToString().PadLeft(15, '0') + nuevorenglon.Persona.DNI.ToString().PadRight(22, ' ') + "1" + "02" + nuevorenglon.Persona.Cuil + "00" + nuevorenglon.Persona.Id.ToString().PadLeft(13, '0') + "0000" + "".PadRight(96));
                            }
                            else
                            {
                                archivo = 5;
                            }
                        }
                        if (archivo == 5)
                        {
                            if (totalgt5 + renglonimporte < 10000000000)
                            {
                                archivo = 5;
                                registrosgt5 = registrosgt5 + 1;
                                totalgt5 = totalgt5 + renglonimporte;
                                strgt5.AppendLine("20" + nuevorenglon.Persona.CBU + importe + nuevorenglon.Persona.NOU.ToString().PadLeft(15, '0') + nuevorenglon.Persona.DNI.ToString().PadRight(22, ' ') + "1" + "02" + nuevorenglon.Persona.Cuil + "00" + nuevorenglon.Persona.Id.ToString().PadLeft(13, '0') + "0000" + "".PadRight(96));
                            }
                            else
                            {
                                archivo = 6;
                            }
                        }
                        if (archivo == 6)
                        {
                            if (totalgt6 + renglonimporte < 10000000000)
                            {
                                archivo = 6;
                                registrosgt6 = registrosgt6 + 1;
                                totalgt6 = totalgt6 + renglonimporte;
                                strgt6.AppendLine("20" + nuevorenglon.Persona.CBU + importe + nuevorenglon.Persona.NOU.ToString().PadLeft(15, '0') + nuevorenglon.Persona.DNI.ToString().PadRight(22, ' ') + "1" + "02" + nuevorenglon.Persona.Cuil + "00" + nuevorenglon.Persona.Id.ToString().PadLeft(13, '0') + "0000" + "".PadRight(96));
                            }
                            else
                            {
                                archivo = 7;
                            }
                        }
                        if (archivo == 7)
                        {
                            registrosgt7 = registrosgt7 + 1;
                            totalgt7 = totalgt7 + renglonimporte;
                            strgt7.AppendLine("20" + nuevorenglon.Persona.CBU + importe + nuevorenglon.Persona.NOU.ToString().PadLeft(15, '0') + nuevorenglon.Persona.DNI.ToString().PadRight(22, ' ') + "1" + "02" + nuevorenglon.Persona.Cuil + "00" + nuevorenglon.Persona.Id.ToString().PadLeft(13, '0') + "0000" + "".PadRight(96));
                        }
                    }
                    else
                    {
                        if (nuevorenglon.Persona.Unidad.SucursalBNA == null)
                        {
                            AddPageAlerts(PageAlertType.Error, "La Unidad " + nuevorenglon.Persona.Unidad.Codigo + " - " + nuevorenglon.Persona.Unidad.Nombre + " No Tiene Sucursal Asignada!!!!");
                            return PartialView(envio);
                        }
                        var sucursal = common.padl0(nuevorenglon.Persona.Unidad.SucursalBNA.Codigo.ToString(), 4);
                        var personasucursal = Context.PersonasCuentasBancarias.Where(x => x.Persona.Id == nuevorenglon.Persona.Id && x.FechaCGE != null).OrderByDescending(x => x.FechaCGE).FirstOrDefault();
                        if (personasucursal != null)
                        {
                            sucursal = common.padl0(personasucursal.Sucursal.Codigo.ToString(), 4);
                            nuevorenglon.Sucursal = personasucursal.Sucursal;
                        }
                        else
                        {
                            var personasucursalcge = Context.PersonasCuentasHistorial.OrderByDescending(x => x.FechaHora).FirstOrDefault(x => x.Sucursal != null && x.Persona.Id == nuevorenglon.Persona.Id);
                            if (personasucursalcge != null)
                            {
                                sucursal = common.padl0(personasucursalcge.Sucursal.Codigo.ToString(), 4);
                                nuevorenglon.Sucursal = personasucursalcge.Sucursal;
                            }
                        }
                        if (nuevorenglon.Persona.TipoDocumento == null)
                        {
                            AddPageAlerts(PageAlertType.Error, "DNI: " + nuevorenglon.Persona.DNI.ToString() + " Falta Completar Tipo Documento!!!");
                            return PartialView(envio);
                        }
                        strtr.AppendLine("01" + Convert.ToDateTime(envio.FechaInicioTR).ToString("yyyyMMdd") + Convert.ToDateTime(envio.FechaFinalTR).ToString("yyyyMMdd") + common.padl0("0", 11) + common.padl0(nuevorenglon.Persona.DNI.ToString(), 20) + common.padr(common.sin_simbolos(nuevorenglon.Persona.Apellido).Trim() + " " + common.sin_simbolos(nuevorenglon.Persona.Nombres).Trim(), 27) + nuevorenglon.Persona.TipoDocumento.CodigoBNATR + common.padl0(nuevorenglon.Persona.DNI.ToString(), 8) + common.padl0("0", 11) + "".PadRight(27) + common.padl0("0", 10) + "001000" + importe + "".PadRight(384) + "00" + importe + common.padl0("0", 14) + importe + Convert.ToDateTime(envio.FechaInicioTR).ToString("yyyyMM") + common.padl0(numeroenvio.ToString(), 2) + "0" + sucursal + "000000000000" + "".PadRight(368) + Convert.ToDateTime(envio.FechaInicioTR).ToString("yyyyMMdd") + "".PadRight(29));
                        registrostr = registrostr + 1;
                        totaltr = totaltr + renglonimporte;
                    }
                    Context.EnviosBNARenglones.Add(nuevorenglon);
                }
            }
            if (totalgt > 0)
            {
                strgt.AppendLine("3" + totalgt.ToString("F2").Replace(".", "").PadLeft(15, '0') + registrosgt.ToString().PadLeft(7, '0') + "".PadRight(94, '0') + "".PadRight(83, ' '));
                StringBuilder strgttotal = new StringBuilder();
                if (envio.Tipo.Haberes==true)
                {
                    strgttotal.AppendLine("1" + bna.CUIT + bna.Sucursal + bna.CBU.Substring(8, 14) + "0" + Convert.ToDateTime(envio.FechaCompensacion).ToString("yyyyMMdd") + envio.Denominacion.PadRight(20, ' ').Substring(0, 20) + "SUE" + "1" + bna.Convenio + envio.Id.ToString().PadLeft(6, '0') + "".PadLeft(121, ' '));
                }
                if (envio.Tipo.Tesoreria==true)
                {
                    strgttotal.AppendLine("1" + bna.CUIT + bna.Sucursal + bna.CBUEmbargos.Substring(8, 14) + "0" + Convert.ToDateTime(envio.FechaCompensacion).ToString("yyyyMMdd") + ("EMBARGOS-" + "                    ").PadRight(20, ' ').Substring(0, 20) + "SUE" + "A" + bna.ConvnioEmvargos + envio.Id.ToString().PadLeft(6, '0') + "".PadLeft(121, ' '));
                }
                strgttotal.AppendJoin("",strgt);
                envio.Binario = Encoding.UTF8.GetBytes(strgttotal.ToString());
                envio.ImporteGT = totalgt;
                envio.CantidadGT = registrosgt;
            }
            else
            {
                envio.Binario = null;
                envio.ImporteGT = 0;
                envio.CantidadGT = 0;
            }
            if (totalgt2 > 0)
            {
                strgt2.AppendLine("3" + totalgt2.ToString("F2").Replace(".", "").PadLeft(15, '0') + registrosgt2.ToString().PadLeft(7, '0') + "".PadRight(94, '0') + "".PadRight(83, ' '));
                StringBuilder strgttotal2 = new StringBuilder();
                if (envio.Tipo.Haberes == true)
                {
                    strgttotal2.AppendLine("1" + bna.CUIT + bna.Sucursal + bna.CBU.Substring(8, 14) + "0" + Convert.ToDateTime(envio.FechaCompensacion).ToString("yyyyMMdd") + envio.Denominacion.PadRight(20, ' ').Substring(0, 20) + "SUE" + "1" + bna.Convenio + (envio.Id + 10000).ToString().PadLeft(6, '0') + "".PadLeft(121, ' '));
                }
                if (envio.Tipo.Tesoreria == true)
                {
                    strgttotal2.AppendLine("1" + bna.CUIT + bna.Sucursal + bna.CBUTesoreria.Substring(8, 14) + "0" + Convert.ToDateTime(envio.FechaCompensacion).ToString("yyyyMMdd") + envio.Denominacion.PadRight(20, ' ').Substring(0, 20) + "SUE" + "B" + bna.ConvnioTesoreria + (envio.Id + 10000).ToString().PadLeft(6, '0') + "".PadLeft(121, ' '));
                }
                strgttotal2.AppendJoin("", strgt2);
                envio.BinarioGT2 = Encoding.UTF8.GetBytes(strgttotal2.ToString());
                envio.ImporteGT2 = totalgt2;
                envio.CantidadGT2 = registrosgt2;
            }
            else
            {
                envio.BinarioGT2 = null;
                envio.ImporteGT2 = 0;
                envio.CantidadGT2 = 0;
            }
            if (totalgt3 > 0)
            {
                strgt3.AppendLine("3" + totalgt3.ToString("F2").Replace(".", "").PadLeft(15, '0') + registrosgt3.ToString().PadLeft(7, '0') + "".PadRight(94, '0') + "".PadRight(83, ' '));
                StringBuilder strgttotal3 = new StringBuilder();
                if (envio.Tipo.Haberes == true)
                {
                    strgttotal3.AppendLine("1" + bna.CUIT + bna.Sucursal + bna.CBU.Substring(8, 14) + "0" + Convert.ToDateTime(envio.FechaCompensacion).ToString("yyyyMMdd") + envio.Denominacion.PadRight(20, ' ').Substring(0, 20) + "SUE" + "1" + bna.Convenio + (envio.Id + 20000).ToString().PadLeft(6, '0') + "".PadLeft(121, ' '));
                }
                if (envio.Tipo.Tesoreria == true)
                {
                    strgttotal3.AppendLine("1" + bna.CUIT + bna.Sucursal + bna.CBUTesoreria.Substring(8, 14) + "0" + Convert.ToDateTime(envio.FechaCompensacion).ToString("yyyyMMdd") + envio.Denominacion.PadRight(20, ' ').Substring(0, 20) + "SUE" + "B" + bna.ConvnioTesoreria + (envio.Id + 20000).ToString().PadLeft(6, '0') + "".PadLeft(121, ' '));
                }
                strgttotal3.AppendJoin("", strgt3);
                envio.BinarioGT3 = Encoding.UTF8.GetBytes(strgttotal3.ToString());
                envio.ImporteGT3 = totalgt3;
                envio.CantidadGT3 = registrosgt3;
            }
            else
            {
                envio.BinarioGT3 = null;
                envio.ImporteGT3 = 0;
                envio.CantidadGT3 = 0;
            }
            if (totalgt4 > 0)
            {
                strgt4.AppendLine("3" + totalgt4.ToString("F2").Replace(".", "").PadLeft(15, '0') + registrosgt4.ToString().PadLeft(7, '0') + "".PadRight(94, '0') + "".PadRight(83, ' '));
                StringBuilder strgttotal4 = new StringBuilder();
                if (envio.Tipo.Haberes == true)
                {
                    strgttotal4.AppendLine("1" + bna.CUIT + bna.Sucursal + bna.CBU.Substring(8, 14) + "0" + Convert.ToDateTime(envio.FechaCompensacion).ToString("yyyyMMdd") + envio.Denominacion.PadRight(20, ' ').Substring(0, 20) + "SUE" + "1" + bna.Convenio + (envio.Id + 30000).ToString().PadLeft(6, '0') + "".PadLeft(121, ' '));
                }
                if (envio.Tipo.Tesoreria == true)
                {
                    strgttotal4.AppendLine("1" + bna.CUIT + bna.Sucursal + bna.CBUTesoreria.Substring(8, 14) + "0" + Convert.ToDateTime(envio.FechaCompensacion).ToString("yyyyMMdd") + envio.Denominacion.PadRight(20, ' ').Substring(0, 20) + "SUE" + "B" + bna.ConvnioTesoreria + (envio.Id + 30000).ToString().PadLeft(6, '0') + "".PadLeft(121, ' '));
                }
                strgttotal4.AppendJoin("", strgt4);
                envio.BinarioGT4 = Encoding.UTF8.GetBytes(strgttotal4.ToString());
                envio.ImporteGT4 = totalgt4;
                envio.CantidadGT4 = registrosgt4;
            }
            else
            {
                envio.BinarioGT4 = null;
                envio.ImporteGT4 = 0;
                envio.CantidadGT4 = 0;
            }
            if (totalgt5 > 0)
            {
                strgt5.AppendLine("3" + totalgt5.ToString("F2").Replace(".", "").PadLeft(15, '0') + registrosgt5.ToString().PadLeft(7, '0') + "".PadRight(94, '0') + "".PadRight(83, ' '));
                StringBuilder strgttotal5 = new StringBuilder();
                if (envio.Tipo.Haberes == true)
                {
                    strgttotal5.AppendLine("1" + bna.CUIT + bna.Sucursal + bna.CBU.Substring(8, 14) + "0" + Convert.ToDateTime(envio.FechaCompensacion).ToString("yyyyMMdd") + envio.Denominacion.PadRight(20, ' ').Substring(0, 20) + "SUE" + "1" + bna.Convenio + (envio.Id + 40000).ToString().PadLeft(6, '0') + "".PadLeft(121, ' '));
                }
                if (envio.Tipo.Tesoreria == true)
                {
                    strgttotal5.AppendLine("1" + bna.CUIT + bna.Sucursal + bna.CBUTesoreria.Substring(8, 14) + "0" + Convert.ToDateTime(envio.FechaCompensacion).ToString("yyyyMMdd") + envio.Denominacion.PadRight(20, ' ').Substring(0, 20) + "SUE" + "B" + bna.ConvnioTesoreria + (envio.Id + 40000).ToString().PadLeft(6, '0') + "".PadLeft(121, ' '));
                }
                strgttotal5.AppendJoin("", strgt5);
                envio.BinarioGT5 = Encoding.UTF8.GetBytes(strgttotal5.ToString());
                envio.ImporteGT5 = totalgt5;
                envio.CantidadGT5 = registrosgt5;
            }
            else
            {
                envio.BinarioGT5 = null;
                envio.ImporteGT5 = 0;
                envio.CantidadGT5 = 0;
            }
            if (totalgt6 > 0)
            {
                strgt6.AppendLine("3" + totalgt6.ToString("F2").Replace(".", "").PadLeft(15, '0') + registrosgt6.ToString().PadLeft(7, '0') + "".PadRight(94, '0') + "".PadRight(83, ' '));
                StringBuilder strgttotal6 = new StringBuilder();
                if (envio.Tipo.Haberes == true)
                {
                    strgttotal6.AppendLine("1" + bna.CUIT + bna.Sucursal + bna.CBU.Substring(8, 14) + "0" + Convert.ToDateTime(envio.FechaCompensacion).ToString("yyyyMMdd") + envio.Denominacion.PadRight(20, ' ').Substring(0, 20) + "SUE" + "1" + bna.Convenio + (envio.Id + 50000).ToString().PadLeft(6, '0') + "".PadLeft(121, ' '));
                }
                if (envio.Tipo.Tesoreria == true)
                {
                    strgttotal6.AppendLine("1" + bna.CUIT + bna.Sucursal + bna.CBUTesoreria.Substring(8, 14) + "0" + Convert.ToDateTime(envio.FechaCompensacion).ToString("yyyyMMdd") + envio.Denominacion.PadRight(20, ' ').Substring(0, 20) + "SUE" + "B" + bna.ConvnioTesoreria + (envio.Id + 50000).ToString().PadLeft(6, '0') + "".PadLeft(121, ' '));
                }
                strgttotal6.AppendJoin("", strgt6);
                envio.BinarioGT6 = Encoding.UTF8.GetBytes(strgttotal6.ToString());
                envio.ImporteGT6 = totalgt6;
                envio.CantidadGT6 = registrosgt6;
            }
            else
            {
                envio.BinarioGT6 = null;
                envio.ImporteGT6 = 0;
                envio.CantidadGT6 = 0;
            }
            if (totalgt7 > 0)
            {
                strgt7.AppendLine("3" + totalgt7.ToString("F2").Replace(".", "").PadLeft(15, '0') + registrosgt7.ToString().PadLeft(7, '0') + "".PadRight(94, '0') + "".PadRight(83, ' '));
                StringBuilder strgttotal7 = new StringBuilder();
                if (envio.Tipo.Haberes == true)
                {
                    strgttotal7.AppendLine("1" + bna.CUIT + bna.Sucursal + bna.CBU.Substring(8, 14) + "0" + Convert.ToDateTime(envio.FechaCompensacion).ToString("yyyyMMdd") + envio.Denominacion.PadRight(20, ' ').Substring(0, 20) + "SUE" + "1" + bna.Convenio + (envio.Id + 60000).ToString().PadLeft(6, '0') + "".PadLeft(121, ' '));
                }
                if (envio.Tipo.Tesoreria == true)
                {
                    strgttotal7.AppendLine("1" + bna.CUIT + bna.Sucursal + bna.CBUTesoreria.Substring(8, 14) + "0" + Convert.ToDateTime(envio.FechaCompensacion).ToString("yyyyMMdd") + envio.Denominacion.PadRight(20, ' ').Substring(0, 20) + "SUE" + "B" + bna.ConvnioTesoreria + (envio.Id + 60000).ToString().PadLeft(6, '0') + "".PadLeft(121, ' '));
                }
                strgttotal7.AppendJoin("", strgt7);
                envio.BinarioGT7 = Encoding.UTF8.GetBytes(strgttotal7.ToString());
                envio.ImporteGT7 = totalgt7;
                envio.CantidadGT7 = registrosgt7;
            }
            else
            {
                envio.BinarioGT7 = null;
                envio.ImporteGT7 = 0;
                envio.CantidadGT7 = 0;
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
            else
            {
                envio.BinarioTR = null;
                envio.ImporteTR = 0;
                envio.CantidadTR = 0;
            }
            envio.HashQR = common.Encrypt(envio.Id.ToString() + DateTime.Now.ToString(), "ENV");
            envio.QR = common.TraeQR(envio.HashQR);
            Context.EnviosBNA.Update(envio);
            Context.SaveChanges();
            ViewBag.TiempoCalculo = Convert.ToInt32((DateTime.Now - arranca).TotalMinutes);
            return PartialView(envio);
        }

        [ValidarPermisos]
        public IActionResult _GeneraEmbargos(int Id)
        {
            DateTime arranca = DateTime.Now;
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            if (envio == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Completar Los Datos Del Envio!!!");
                return RedirectToAction("Index", "EnviosBNA");
            }
            var renglonesborra = Context.EnviosBNARenglones.Where(x => x.Cabecera.Id == envio.Id && x.Embargos==true);
            Context.EnviosBNARenglones.RemoveRange(renglonesborra);
            Context.SaveChanges();
            StringBuilder strem = new StringBuilder();
            StringBuilder strtrtotal = new StringBuilder();
            var bna = Context.DatosBNA.FirstOrDefault();
            int numeroenvio = Context.EnviosBNA.Count(x => Convert.ToDateTime(x.FechaInicioTR).ToString("yyyyMM") == Convert.ToDateTime(envio.FechaInicioTR).ToString("yyyyMM") && x.ImporteTR > 0);
            var renglones = Context.LiquidacionesRenglones
                .Where(x => x.Liquidacion.Id == envio.Liquidacion.Id && x.NoPresupuestario == false && x.Embargo != null && x.Embargo.CBU!=null && x.Embargo.CBU.Replace("0","").Length>0 && x.Importe>0 && (x.Concepto.Codigo==921 || x.Concepto.Codigo==922 || x.Concepto.Codigo==923))
                .GroupBy(x => new { x.Persona.Persona.DNI,x.Embargo.CBU })
                .Select(z => new EnviosRenglonesDTO { DNI = z.Key.DNI,CBU=z.Key.CBU, Importe = z.Sum(x => x.Importe ),Id=z.Max(x=>x.Id) });

            int registrosem = 0;
            decimal totalem = 0;
            int archivo = 1;
            string errores = "";
            var bloqueos = Context.Bloqueos.Where(x => x.Embargos == true && x.Liquidacion.Id == Id && x.FechaBaja == null && x.NoPresupuestario == false );
            foreach (var renglon in renglones)
            {
                var bloqueo = bloqueos.Where(x => x.Embargos==true && x.Persona.DNI == renglon.DNI && x.Embargo.CBU==renglon.CBU).Sum(x => x.Importe);
                var bloqueoregistro = bloqueos.Where(x => x.Embargos == true && x.Persona.DNI == renglon.DNI && x.Embargo.CBU == renglon.CBU);
                renglon.Importe = renglon.Importe - bloqueo;
                if (renglon.Importe > 0)
                {
                    if (renglon.CBU.Length!=22)
                    {
                        errores=errores+" - CBU DNI: "+renglon.DNI.ToString()+" - CBU Incorrecto: "+renglon.CBU;
                    }
                    var nuevorenglon = new EnviosBNARenglones();
                    nuevorenglon.Cabecera = envio;
                    nuevorenglon.Importe = renglon.Importe;
                    nuevorenglon.Persona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Persona.DNI == renglon.DNI).Persona;
                    nuevorenglon.LiquidacionRenglon = Context.LiquidacionesRenglones.Find(renglon.Id);
                    nuevorenglon.Embargo = nuevorenglon.LiquidacionRenglon.Embargo;
                    nuevorenglon.CBU = renglon.CBU;
                    nuevorenglon.Devuelto = false;
                    nuevorenglon.NumeroCuentaBNA = nuevorenglon.Persona.CuentaBNA;
                    nuevorenglon.Sucursal = nuevorenglon.Persona.Unidad.SucursalBNA;
                    nuevorenglon.Embargos = true;
                    Context.EnviosBNARenglones.Add(nuevorenglon);
                    string importe = nuevorenglon.Importe.ToString("F2").Replace(".", "").PadLeft(10, '0');
                    strem.AppendLine("20" + renglon.CBU + importe + nuevorenglon.Persona.NOU.ToString().PadLeft(15, '0') + nuevorenglon.Persona.DNI.ToString().PadRight(22, ' ') + "1" + "02" + nuevorenglon.Persona.Cuil + "00" + nuevorenglon.Persona.Id.ToString().PadLeft(13, '0') + "0000" + "".PadRight(96));
                    registrosem = registrosem + 1;
                    totalem = totalem + nuevorenglon.Importe;
                }
                else
                {   if (renglon.Importe<0)
                    {
                        AddPageAlerts(PageAlertType.Error, "DNI: " + renglon.DNI.ToString() + " Bloqueo Superior a Importe");
                        return RedirectToAction("Index", "EnviosBNA");
                    }
                }
                if (bloqueo>0 && bloqueoregistro.FirstOrDefault().Tesoreria==false)
                {
                    var nuevorenglon = new EnviosBNARenglones();
                    nuevorenglon.Cabecera = envio;
                    nuevorenglon.Importe = bloqueo;
                    nuevorenglon.Persona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Persona.DNI == renglon.DNI).Persona;
                    nuevorenglon.LiquidacionRenglon = Context.LiquidacionesRenglones.Find(renglon.Id);
                    nuevorenglon.Embargo = nuevorenglon.LiquidacionRenglon.Embargo;
                    nuevorenglon.CBU = nuevorenglon.Persona.CBU;
                    nuevorenglon.Devuelto = true;
                    nuevorenglon.NumeroCuentaBNA = nuevorenglon.Persona.CuentaBNA;
                    nuevorenglon.Sucursal = nuevorenglon.Persona.Unidad.SucursalBNA;
                    nuevorenglon.Embargos = true;
                    Context.EnviosBNARenglones.Add(nuevorenglon);
                    string importe = nuevorenglon.Importe.ToString("F2").Replace(".", "").PadLeft(10, '0');
                    var sucursal = common.padl0(nuevorenglon.Persona.Unidad.SucursalBNA.Codigo.ToString(), 4);
                    strem.AppendLine("20" + nuevorenglon.CBU + importe + nuevorenglon.Persona.NOU.ToString().PadLeft(15, '0') + nuevorenglon.Persona.DNI.ToString().PadRight(22, ' ') + "1" + "02" + nuevorenglon.Persona.Cuil + "00" + nuevorenglon.Persona.Id.ToString().PadLeft(13, '0') + "0000" + "".PadRight(96));
                    registrosem = registrosem + 1;
                    totalem = totalem + bloqueo ;
                }
            }
            if (errores!="")
            {
                AddPageAlerts(PageAlertType.Error, "Error en: "+errores);
                return RedirectToAction("Index", "EnviosBNA");
            }
            if (totalem > 0)
            {
                strem.AppendLine("3" + totalem.ToString("F2").Replace(".", "").PadLeft(15, '0') + registrosem.ToString().PadLeft(7, '0') + "".PadRight(94, '0') + "".PadRight(83, ' '));
                StringBuilder stremtotal = new StringBuilder();
                stremtotal.AppendLine("1" + bna.CUIT + bna.Sucursal + bna.CBUEmbargos.Substring(8, 14) + "0" + Convert.ToDateTime(envio.FechaCompensacion).ToString("yyyyMMdd") + ("EMBARGOS-"+"                    ").PadRight(20, ' ').Substring(0, 20) + "SUE" + "A" + bna.ConvnioEmvargos + envio.Id.ToString().PadLeft(6, '0') + "".PadLeft(121, ' '));
                stremtotal.AppendJoin("", strem);
                envio.BinarioEmbargos = Encoding.UTF8.GetBytes(stremtotal.ToString());
                envio.ImporteEM = totalem;
                envio.CantidadEM = registrosem;
            }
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
        public IActionResult _Documento(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            return new FileContentResult(common.Reporting("Pagador", parametros, "PDF", Context), "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _ReenviosGT(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            EnviosBNA nuevoenvio = new EnviosBNA();
            nuevoenvio.Liquidacion = Context.LiquidacionesMensuales.Find(Id);
            nuevoenvio.Denominacion = "Reenvio " + nuevoenvio.Liquidacion.Nombre.PadRight(20, ' ');
            nuevoenvio.FechaCompensacion = DateTime.Today.DayOfWeek == DayOfWeek.Thursday ? DateTime.Today.AddDays(5) : DateTime.Today.DayOfWeek == DayOfWeek.Friday ? DateTime.Today.AddDays(4) : DateTime.Today.AddDays(3);
            Context.EnviosBNA.Add(nuevoenvio);
            Context.SaveChanges();
            ReenviosBNADTO enviodto = new ReenviosBNADTO();
            enviodto.Denominacion = nuevoenvio.Denominacion;
            enviodto.Id = nuevoenvio.Id;
            enviodto.LiquidacionId = nuevoenvio.Liquidacion.Id;
            enviodto.FechaCompensacion = Convert.ToDateTime(nuevoenvio.FechaCompensacion);
            enviodto.ListaPersonas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == Id).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new ReenviosPersonasDTO { Apellido = x.Persona.Apellido, Nombres = x.Persona.Nombres, Id = x.Id, DNI = x.Persona.DNI, NOU = x.Persona.NOU, Reenvia = false }).ToList();
            return PartialView(enviodto);
        }

        [ValidarPermisos]
        [HttpPost]
        public IActionResult _ReenviosGT(ReenviosBNADTO datosenvio)
        {
            var envio = Context.EnviosBNA.Find(datosenvio.Id);
            var liquidacion = Context.LiquidacionesMensuales.Find(datosenvio.LiquidacionId);
            envio.Liquidacion = liquidacion;
            envio.FechaCompensacion = datosenvio.FechaCompensacion;
            envio.Denominacion = datosenvio.Denominacion;
            var bna = Context.DatosBNA.FirstOrDefault();
            StringBuilder str = new StringBuilder();
            str.AppendLine("1" + bna.CUIT + bna.Sucursal + bna.CBU.Substring(8, 14) + "0" + Convert.ToDateTime(envio.FechaCompensacion).ToString("yyyyMMdd") + envio.Denominacion.PadRight(20, ' ').Substring(0, 20) + "SUE" + "1" + bna.Convenio + envio.Id.ToString().PadLeft(6, '0') + "".PadLeft(121, ' '));
            decimal total = 0;
            int registros = 0;
            foreach (var renglones in datosenvio.ListaPersonas.Where(x => x.Reenvia == true))
            {
                var renglon = Context.LiquidacionesPersonas.Find(renglones.Id);
                var persona = Context.Personas.Find(renglon.Persona.Id);
                decimal valor = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == renglon.Id).Sum(x => x.Importe * (x.Concepto.Signo == 1 ? 1 : -1));
                if (valor > 0)
                {
                    total = total + valor;
                    string importe = valor.ToString("F2").Replace(".", "").PadLeft(10, '0');
                    str.AppendLine("20" + renglon.Persona.CBU.Substring(0, 7) + renglon.Persona.CBU.Substring(7, 1) + renglon.Persona.CBU.Substring(8, 14) + importe + renglon.Persona.NOU.ToString().PadLeft(15, '0') + renglon.Persona.DNI.ToString().PadRight(22, ' ') + "1" + "02" + renglon.Persona.Cuil + "00" + renglon.Id.ToString().PadLeft(13, '0') + "0000" + "".PadRight(96));
                    registros = registros + 1;
                }
            }
            str.AppendLine("3" + total.ToString("F2").Replace(".", "").PadLeft(15, '0') + registros.ToString().PadLeft(7, '0') + "".PadRight(94, '0') + "".PadRight(83, ' '));
            envio.Binario = Encoding.UTF8.GetBytes(str.ToString());
            Context.EnviosBNA.Update(envio);
            Context.SaveChanges();
            return File(Encoding.UTF8.GetBytes(str.ToString()), "APPLICATION/octet-stream", "GTPAGOS.TXT");
        }
        [ValidarPermisos]
        public IActionResult _DescargaPagador(int Id)
        {
            var liquidacion = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == Id).OrderBy(x => x.Persona.NOU);
            var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.haberes20.com.ar/wwwroot/Plantillas/PlantillaPagador.xlsx"));
            int renglon = 2;
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                foreach (var persona in liquidacion)
                {
                    workSheet.Cells[renglon, 1].Value = persona.Persona.NOU;
                    workSheet.Cells[renglon, 2].Value = persona.Persona.DNI;
                    workSheet.Cells[renglon, 3].Value = persona.Persona.Apellido;
                    workSheet.Cells[renglon, 4].Value = persona.Persona.Nombres;
                    workSheet.Cells[renglon, 5].Value = persona.Antiguedad;
                    workSheet.Cells[renglon, 6].Value = persona.Unidad.Nombre;
                    workSheet.Cells[renglon, 7].Value = persona.Categoria.Nombre;
                    var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == persona.Id);
                    workSheet.Cells[renglon, 8].Value = renglones.Where(x => x.Concepto.Signo == 1).Sum(x => x.Importe);
                    workSheet.Cells[renglon, 9].Value = renglones.Where(x => x.Concepto.Signo == 2).Sum(x => x.Importe);
                    workSheet.Cells[renglon, 10].Value = renglones.Where(x => x.Concepto.Signo == 1).Sum(x => x.Importe) - renglones.Where(x => x.Concepto.Signo == 2).Sum(x => x.Importe);
                    renglon = renglon + 1;
                }
                return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Pagador.xlsx");

            }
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
            return RedirectToAction("Index",new {Id=renglon.Cabecera.Liquidacion.Id });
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
        public IActionResult _DescargaGT(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x=>x.Liquidacion.Id==Id);
            return File(envio.Binario, "APPLICATION/octet-stream", "GTPAGOS_1.TXT");
        }
        [ValidarPermisos]
        public IActionResult _ComprobantePago(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            return File(common.Reporting("ComprobantePagoBNA", parametros, "PDF", Context), "application/pdf", "ComprobantePagoBNA.pdf");
        }
        [ValidarPermisos]
        public IActionResult _DescargaEM(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            return File(envio.BinarioEmbargos, "APPLICATION/octet-stream", "GTPAGOS_Embargos.TXT");
        }
        [ValidarPermisos]
        public IActionResult _DescargaGT2(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            return File(envio.BinarioGT2, "APPLICATION/octet-stream", "GTPAGOS_2.TXT");
        }
        [ValidarPermisos]
        public IActionResult _DescargaGT3(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            return File(envio.BinarioGT3, "APPLICATION/octet-stream", "GTPAGOS_3.TXT");
        }
        [ValidarPermisos]
        public IActionResult _DescargaGT4(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            return File(envio.BinarioGT4, "APPLICATION/octet-stream", "GTPAGOS_4.TXT");
        }
        [ValidarPermisos]
        public IActionResult _DescargaGT7(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            return File(envio.BinarioGT7, "APPLICATION/octet-stream", "GTPAGOS_4.TXT");
        }
        [ValidarPermisos]
        public IActionResult _DescargaGT5(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            return File(envio.BinarioGT5, "APPLICATION/octet-stream", "GTPAGOS_5.TXT");
        }
        [ValidarPermisos]
        public IActionResult _DescargaGT6(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            return File(envio.BinarioGT6, "APPLICATION/octet-stream", "GTPAGOS_6.TXT");
        }
        [ValidarPermisos]
        public IActionResult _DescargaTR(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            return File(envio.BinarioTR, "APPLICATION/octet-stream", "TRPAGOS.TXT");
        }
        [ValidarPermisos]
        public IActionResult _NotaGT(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            string parametros = "&EnvioId=" + envio.Id.ToString();
            @ViewBag.Reporte = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("NotaGT", parametros, "PDF", Context));
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _NotaEM(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            string parametros = "&EnvioId=" + envio.Id.ToString();
            @ViewBag.Reporte = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("NotaEM", parametros, "PDF", Context));
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _NotaGT2(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            string parametros = "&EnvioId=" + envio.Id.ToString();
            @ViewBag.Reporte = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("NotaGT2", parametros, "PDF", Context));
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _NotaGT3(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            string parametros = "&EnvioId=" + envio.Id.ToString();
            @ViewBag.Reporte = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("NotaGT3", parametros, "PDF", Context));
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _NotaGT4(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            string parametros = "&EnvioId=" + envio.Id.ToString();
            @ViewBag.Reporte = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("NotaGT4", parametros, "PDF", Context));
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _NotaGT5(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            string parametros = "&EnvioId=" + envio.Id.ToString();
            @ViewBag.Reporte = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("NotaGT5", parametros, "PDF", Context));
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _NotaGT6(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            string parametros = "&EnvioId=" + envio.Id.ToString();
            @ViewBag.Reporte = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("NotaGT6", parametros, "PDF", Context));
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _NotaGT7(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            string parametros = "&EnvioId=" + envio.Id.ToString();
            @ViewBag.Reporte = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("NotaGT7", parametros, "PDF", Context));
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _ReporteGT(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            string parametros = "&EnvioId=" + envio.Id.ToString();
            @ViewBag.ReporteId = envio.Id.ToString();
            return PartialView();
        }
        public IActionResult _TraeReporteGT(int Id)
        {
            string parametros = "&EnvioId=" + Id.ToString();
            return new FileContentResult(common.Reporting("ReporteGT", parametros, "PDF", Context), "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _ReporteEM(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            string parametros = "&EnvioId=" + envio.Id.ToString();
            @ViewBag.Reporte = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("ReporteEM", parametros, "PDF", Context));
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _NotaTR(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            string parametros = "&EnvioId=" + envio.Id.ToString();
            @ViewBag.Reporte = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("NotaTR", parametros, "PDF", Context));
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _ReporteTR(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            string parametros = "&EnvioId=" + envio.Id.ToString();
            @ViewBag.Reporte = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("ReporteTR", parametros, "PDF", Context));
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _PedidoFondos(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _DocumentoPF(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            return new FileContentResult(common.Reporting("PedidoFondos", parametros, "PDF", Context), "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _DevuelveCausante(int Id)
        {
            var renglon = Context.EnviosBNARenglones.Find(Id);
            renglon.Devuelto = true;
            renglon.CBU = renglon.Persona.CBU;
            Context.EnviosBNARenglones.Update(renglon);
            var liquidacionrenglon = renglon.LiquidacionRenglon;
            liquidacionrenglon.DevolverEmbargo = true;
            Context.LiquidacionesRenglones.Update(liquidacionrenglon);
            Context.SaveChanges();
            return RedirectToAction("Index", new { Id = renglon.Cabecera.Liquidacion.Id });
        }
        [ValidarPermisos]
        public IActionResult _DevuelveEmbargo(int Id)
        {
            var renglon = Context.EnviosBNARenglones.Find(Id);
            renglon.Devuelto =false;
            renglon.CBU = renglon.Embargo.CBU;
            Context.EnviosBNARenglones.Update(renglon);
            var liquidacionrenglon = renglon.LiquidacionRenglon;
            liquidacionrenglon.DevolverEmbargo =false;
            Context.LiquidacionesRenglones.Update(liquidacionrenglon);
            Context.SaveChanges();
            return RedirectToAction("Index", new { Id = renglon.Cabecera.Liquidacion.Id });
        }
        [ValidarPermisos]
        public IActionResult _SubeRendicion(int Id)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(Id);
            return PartialView(liquidacion);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _SubeRendicion(LiquidacionesMensuales liquidacion, IFormFile rendicion)
        {
            var persona = _common.TraePersona();
            var liquidacionmensual = Context.LiquidacionesMensuales.Find(liquidacion.Id);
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
                    if (linea.Substring(0,1) == "2")
                    {
                        var renglon = Context.EnviosBNARenglones.FirstOrDefault(x => x.Haberes==true && x.Cabecera.Liquidacion.Id == liquidacion.Id && x.Persona.DNI == Convert.ToInt32( linea.Substring(49, 8)));
                        if (renglon!=null)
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
                            errores += linea.Substring(49, 8)+" ,";
                        }
                    }
                }
                if (errores != "")
                {
                    AddPageAlerts(PageAlertType.Error, "Rendicion Ingresada Con Los Siguientes Errores: DNIs " + errores+" No Encontrados!!!!");
                }
                else
                {
                    AddPageAlerts(PageAlertType.Success, "Rendicion Ingresada Exitosamente!!!");
                }
            }
            Context.SaveChanges();
            return RedirectToAction("Index", "EnviosBNA");
        }
        [ValidarPermisos]
        public IActionResult _EnviaLote(int Id)
        {
            Personas persona = _common.TraePersona();
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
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
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            envio.RendidaPor = persona;
            envio.FechaRendido = DateTime.Now;
            Context.EnviosBNA.Update(envio);
            Context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}