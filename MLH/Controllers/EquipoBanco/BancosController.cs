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
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class BancosController : BaseController
    {
        public BancosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            ViewBag.TiposEnvios=Context.TiposPagos.OrderBy(x=>x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return View();
        }
        [ValidarPermisos]
        public IActionResult BancosDataTable()
        {
            Personas persona = _common.TraePersona();
            var liquidaciones = Context.LiquidacionesMensuales.OrderByDescending(x => x.FechaAperturaSubida).Select(x => new LiquidacionesMensualesDTO { FechaAperturaBajada = x.FechaAperturaBajada, FechaAperturaSubida = x.FechaAperturaSubida, FechaCierreSubida = x.FechaCierreSubida, Id = x.Id, Nombre = x.Nombre, Periodo = x.Periodo }).AsQueryable();
            return DataTable(liquidaciones);
        }
        [ValidarPermisos]
        public IActionResult _ArchivoAltas()
        {
            var bna = Context.DatosBNA.FirstOrDefault();
            var altas = Context.Personas.Where(x => x.CBU == null && x.Baja == null && x.DNI > 0 && x.Categoria.LiquidaHaberes==true);
            StringBuilder str = new StringBuilder();
            foreach (var alta in altas)
            {
                string sucursal = alta.Unidad.SucursalBNA.Codigo.PadLeft(4, '0');
                string nou = alta.NOU.ToString().PadLeft(20, '0');
                string apellido = alta.Apellido.PadRight(40, ' ').Substring(0, 40);
                string nombres = alta.Nombres.PadRight(40, ' ').Substring(0, 40);
                if (alta.TipoDocumento == null)
                {
                    AddPageAlerts(PageAlertType.Error, "Debe Seleccionar el Tipo de Documento de " + apellido + ", " + nombres + "!!!!");
                    return RedirectToAction("Index", "Bancos");
                }
                string tipodocumento = alta.TipoDocumento.CodigoBNA.PadRight(2, ' ').Substring(0, 2);
                string dni = alta.DNI.ToString().PadLeft(8, '0');
                string cuil = alta.Cuil.ToString().PadLeft(11, '0');
                string fechanacimiento = alta.FechaNacimiento.ToString("yyyyMMdd");
                string sexo = alta.Sexo.CodigoBNA;
                string estadocivil = alta.EstadoCivil.CodigoBNA;
                string calle = alta.Unidad.Calle.PadRight(30, ' ').Substring(0, 30);
                string numero = alta.Unidad.Numero.Trim().PadLeft(6, '0').Substring(0, 6);
                string espacio1 = "".PadRight(7, ' ');
                string codigopostal = alta.Unidad.CodigoPostal.PadLeft(5, '0').Substring(0, 5);
                string localidad = alta.Unidad.Localidad.PadRight(20, ' ').Substring(0, 20);
                string provincia = alta.Unidad.Provincia.CodigoBNA.Substring(0, 2);
                string telefono = alta.Unidad.Telefono.PadRight(15, ' ').Substring(0, 15);
                string fax = alta.Unidad.FAX.PadRight(15, ' ').Substring(0, 15);
                string domicilio = calle + numero + espacio1 + codigopostal + localidad + provincia + telefono + fax;
                string calle2 = bna.Calle.PadRight(30, ' ').Substring(0, 30);
                string numero2 = bna.Numero.PadRight(6, ' ').Substring(0, 6);
                string codigopostal2 = bna.CodigoPostal.PadLeft(5, '0');
                string localidad2 = bna.Localidad.PadRight(20, ' ').Substring(0, 20);
                string provincia2 = bna.Provincia;
                string telefono2 = bna.telefono.PadRight(15, ' ').Substring(0, 15);
                string fax2 = bna.FAX.PadRight(15, ' ').Substring(0, 15);
                string domicilio2 = calle2 + numero2 + espacio1 + codigopostal2 + localidad2 + provincia2 + telefono2 + fax2;
                string espacio2 = "".PadRight(347, ' ');
                str.AppendLine("AH" + bna.Sigla + sucursal + nou + "P" + "SF" + "06" + "F" + apellido + nombres + tipodocumento + dni + "CFI2" + cuil + fechanacimiento + "AR" + sexo + estadocivil + domicilio + domicilio2 + espacio2);
            }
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
                        var persona = Context.Personas.FirstOrDefault(x => x.Cuil == linea.Substring(114, 11));
                        if (persona == null)
                        {
                            errores += linea.Substring(114, 11) + " - ";
                        }
                        else
                        {
                            persona.CBU = linea.Substring(33, 22);
                            persona.CuentaBNA = linea.Substring(55, 14);
                            persona.NumeroTarjetaDebito = linea.Substring(74, 18);
                            Context.Personas.Update(persona);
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
            return RedirectToAction("Index", "Bancos");
        }
        [ValidarPermisos]
        public IActionResult _ArchivoGT(int Id)
        {
            var envio = Context.EnviosBNA.FirstOrDefault(x => x.Liquidacion.Id == Id);
            EnviosBNADTO enviodto = new EnviosBNADTO();
            if (envio == null)
            {
                EnviosBNA nuevoenvio = new EnviosBNA();
                nuevoenvio.Liquidacion = Context.LiquidacionesMensuales.Find(Id);
                nuevoenvio.Denominacion = nuevoenvio.Liquidacion.Nombre.PadRight(20, ' ');
                nuevoenvio.FechaCompensacion = DateTime.Today.DayOfWeek == DayOfWeek.Thursday ? DateTime.Today.AddDays(5) : DateTime.Today.DayOfWeek == DayOfWeek.Friday ? DateTime.Today.AddDays(4) : DateTime.Today.AddDays(3);
                Context.EnviosBNA.Add(nuevoenvio);
                Context.SaveChanges();
                enviodto.Denominacion = nuevoenvio.Denominacion;
                enviodto.Id = nuevoenvio.Id;
                enviodto.LiquidacionId = nuevoenvio.Liquidacion.Id;
                enviodto.FechaCompensacion = nuevoenvio.FechaCompensacion;
            }
            else
            {
                enviodto.Denominacion = envio.Denominacion;
                enviodto.Id = envio.Id;
                enviodto.LiquidacionId = envio.Liquidacion.Id;
                enviodto.FechaCompensacion = envio.FechaCompensacion;
            }
            return PartialView(enviodto);
        }

        [ValidarPermisos]
        [HttpPost]
        public IActionResult _ArchivoGT(EnviosBNADTO datosenvio)
        {
            var envio = Context.EnviosBNA.Find(datosenvio.Id);
            var liquidacion = Context.LiquidacionesMensuales.Find(datosenvio.LiquidacionId);
            envio.Liquidacion = liquidacion;
            envio.FechaCompensacion = datosenvio.FechaCompensacion;
            envio.Denominacion = datosenvio.Denominacion;
            var bna = Context.DatosBNA.FirstOrDefault();
            StringBuilder str = new StringBuilder();
            var renglones = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == datosenvio.LiquidacionId && x.Persona.CBU != null);
            str.AppendLine("1" + bna.CUIT + bna.Sucursal + bna.CBU.Substring(8, 14) + "0" + Convert.ToDateTime(envio.FechaCompensacion).ToString("yyyyMMdd") + envio.Denominacion.PadRight(20, ' ').Substring(0, 20) + "SUE" + "1" + bna.Convenio + envio.Id.ToString().PadLeft(6, '0') + "".PadLeft(121, ' '));
            decimal total = 0;
            int registros = 0;
            foreach (var renglon in renglones)
            {
                decimal valor = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == renglon.Id && x.Concepto.Signo<=2).Sum(x => x.Importe * (x.Concepto.Signo == 1 ? 1 : -1));
                if (valor > 0)
                {
                    total = total + valor;
                    string importe = valor.ToString("F2").Replace(".", "").PadLeft(10, '0');
                    str.AppendLine("2" + bna.Entidad + renglon.Persona.CBU.Substring(3, 4) + renglon.Persona.CBU.Substring(7, 1) + renglon.Persona.CBU.Substring(8, 14) + importe + renglon.Persona.NOU.ToString().PadLeft(15, '0') + renglon.Persona.DNI.ToString().PadRight(22, ' ') + "1" + "02" + renglon.Persona.Cuil + "00" + renglon.Id.ToString().PadLeft(13, '0') + "0000" + "".PadRight(96));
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
                decimal valor = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == renglon.Id && x.Concepto.Signo<=2).Sum(x => x.Importe * (x.Concepto.Signo == 1 ? 1 : -1));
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
    }
}