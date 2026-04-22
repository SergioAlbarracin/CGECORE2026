using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System;
using Microsoft.AspNetCore.Identity;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using OfficeOpenXml;
using System.IO;
using Microsoft.SqlServer.Management.XEvent;
using MessagePack.Formatters;
using System.Data;
using System.Text;
using System.Net;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.DataProtection.XmlEncryption;

namespace MicPersonas20.Controllers
{
    public class ConsultaRecibosHistoricosController : BaseController
    {
        public ConsultaRecibosHistoricosController(MicPersonas20Context context, SignInManager<DAL.Data.User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            ViewBag.Categorias = Context.Categorias.Where(x => x.Escalafon.Militar==true).OrderBy(x => x.CodigoCGE).Select(g => new SelectListItem() { Text = g.CodigoCGE.ToString()  + " - " + g.Nombre, Value = g.Id.ToString() });
            return View("ConsultaRecibosHistoricos");
        }

        [ValidarPermisos]
        public IActionResult ConsultaMilitares(DateTime Desde,DateTime Hasta,int DNI)
        {
            ViewBag.Desde = Desde;
            ViewBag.Hasta = Hasta;
            ViewBag.DNI = DNI;
            return View("_VerRecibosMilitares");
        }
        [ValidarPermisos]
        public IActionResult ConsultaCCD(DateTime Desde, DateTime Hasta, int DNI)
        {
            ViewBag.Desde = Desde;
            ViewBag.Hasta = Hasta;
            ViewBag.DNI = DNI;
            return View("_VerRecibosCCD");
        }
        [ValidarPermisos]
        public IActionResult ConsultaCiviles(DateTime Desde, DateTime Hasta, int DNI)
        {
            ViewBag.Desde = Desde;
            ViewBag.Hasta = Hasta;
            ViewBag.DNI = DNI;
            return View("_VerRecibosCiviles");
        }
        [ValidarPermisos]
        public IActionResult ConsultaMLH(DateTime Desde, DateTime Hasta, int DNI)
        {
            ViewBag.Desde = Desde;
            ViewBag.Hasta = Hasta;
            ViewBag.DNI = DNI;
            return View("_VerRecibosMLH");
        }
        [ValidarPermisos]
        public IActionResult _TraeRecibosMilitares(DateTime Desde, DateTime Hasta, string DNI)
        {
            string parametros="";
            parametros += "&Desde="+Desde.ToString("yyyyMM");
            parametros += "&Hasta=" + Hasta.ToString("yyyyMM");
            parametros += "&DNI=" + DNI;
            parametros += "&TipoId=0";
            return new FileContentResult(common.Reporting("RecibosHistoricosMilitares", parametros, "PDF", Context), "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _TraeRecibosCCD(DateTime Desde, DateTime Hasta, string DNI)
        {
            string parametros = "";
            parametros += "&Desde=" + Desde.ToString("yyyyMM");
            parametros += "&Hasta=" + Hasta.ToString("yyyyMM");
            parametros += "&DNI=" + DNI;
            parametros += "&TipoId=5";
            return new FileContentResult(common.Reporting("RecibosHistoricosMilitares", parametros, "PDF", Context), "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _TraeRecibosMLH(DateTime Desde, DateTime Hasta, int DNI)
        {
            string parametros = "";
            parametros += "&Desde=" + Desde.ToString("yyyyMM");
            parametros += "&Hasta=" + Hasta.ToString("yyyyMM");
            parametros += "&DNI=" + DNI.ToString();
            return new FileContentResult(common.Reporting("RecibosHistoricosMLH", parametros, "PDF", Context), "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _TraeRecibosCiviles(DateTime Desde, DateTime Hasta, int DNI)
        {
            string parametros = "";
            parametros += "&Desde=" + Desde.ToString("yyyyMM");
            parametros += "&Hasta=" + Hasta.ToString("yyyyMM");
            parametros += "&DNI=" + DNI.ToString();
            return new FileContentResult(common.Reporting("RecibosHistoricosCiviles", parametros, "PDF", Context), "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _Extrae931( DateTime Desde, DateTime Hasta,string DNI)
        {
            string cuil = DNI;
            int periodoinicial = Convert.ToInt32(Desde.ToString("yyyyMM"));
            int periodofinal = Convert.ToInt32(Hasta.ToString("yyyyMM"));
            var liquidaciones = Context.LiquidacionesMensuales.Where(x => x.Tipo.Id == 1 && x.Periodo >= periodoinicial && x.Periodo <= periodofinal);
            StringBuilder str = new StringBuilder();
            foreach (var liquidacion in liquidaciones)
            {
                var anexo = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == liquidacion.Id && x.Anexo.Id == 38).Binario;
                var lista = common.ConvertBinaryToLines(anexo);
                foreach (string renglon in lista)
                {
                    if (renglon.Substring(0, 11) == cuil)
                    {
                        str.AppendLine(liquidacion.Periodo.ToString());
                        str.AppendLine(renglon);
                    }
                }
            }
            return File(Encoding.ASCII.GetBytes(str.ToString()), "text/plain", cuil + ".txt");
        }
        [ValidarPermisos]
        public IActionResult _TraeExcel(DateTime Desde, DateTime Hasta, string DNI)
        {
            var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/Plantillas/PlantillaListadoLiquidaciones.xlsx"));
            using (var package = new ExcelPackage(memoryStream))
            {
                foreach (string valor in DNI.Split(","))
                {
                    int dni = Convert.ToInt32(valor);
                    var recibos = Context.LiquidacionesPersonas.Where(x => x.Persona.DNI == dni && x.Liquidacion.Tipo.Id == 5 && x.UnidadOrigen != null && x.Liquidacion.FechaPeriodoInicio >= Desde && x.Liquidacion.FechaPeriodoInicio <= Hasta).OrderBy(x => x.Liquidacion.NumeroCCD);
                    {
                        var workSheet = package.Workbook.Worksheets[1];
                        int renglon = 2;
                        foreach (var persona in recibos)
                        {
                            workSheet.Cells[renglon, 1].Value = persona.Persona.DNI;
                            workSheet.Cells[renglon, 2].Value = persona.Persona.Apellido.Trim() + ", " + persona.Persona.Nombres.Trim();
                            workSheet.Cells[renglon, 3].Value = persona.Liquidacion.Nombre;
                            workSheet.Cells[renglon, 4].Value = persona.Liquidacion.FechaEmisionRecibo;
                            workSheet.Cells[renglon, 5].Value = persona.Categoria.Nombre;
                            workSheet.Cells[renglon, 6].Value = persona.Persona.Categoria.Nombre;
                            if (persona.UnidadOrigen != null)
                            {
                                workSheet.Cells[renglon, 7].Value = persona.UnidadOrigen.Codigo + " - " + persona.UnidadOrigen.Nombre;
                            }
                            if (persona.UnidadDestino != null)
                            {
                                workSheet.Cells[renglon, 8].Value = persona.UnidadDestino.Codigo + " - " + persona.UnidadDestino.Nombre;
                            }
                            workSheet.Cells[renglon, 9].Value = persona.CantidadPersonasCCD;
                            workSheet.Cells[renglon, 10].Value = persona.Persona.Baja == null ? "SI" : "NO";

                            var pasaje = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == persona.Id && x.Concepto.Codigo == 600).Sum(x => x.Importe);
                            workSheet.Cells[renglon, 11].Value = pasaje;
                            var traslado = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == persona.Id && x.Concepto.Codigo == 601).Sum(x => x.Importe);
                            workSheet.Cells[renglon, 12].Value = traslado;
                            var carga = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == persona.Id && x.Concepto.Codigo == 602).Sum(x => x.Importe);
                            workSheet.Cells[renglon, 13].Value = carga;
                            var viaje = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == persona.Id && x.Concepto.Codigo == 603).Sum(x => x.Importe);
                            workSheet.Cells[renglon, 14].Value = viaje;
                            var diferencia = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == persona.Id && x.Concepto.Codigo == 610).Sum(x => x.Importe);
                            workSheet.Cells[renglon, 15].Value = diferencia;
                            var neto = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == persona.Id).Sum(x => (x.Concepto.Codigo == 610 ? -1 : 1) * x.Importe);
                            workSheet.Cells[renglon, 16].Value = neto;
                            renglon = renglon + 1;
                        }
                    }
                }
                return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Descuentos_CCD_DNI_" + DNI.ToString() + ".xlsx");
            }
        }
        [ValidarPermisos]
        public IActionResult _Simulacion(DateTime Desde, DateTime Hasta, int DNI,int CategoriaId)
        {
            var recibos = Context.LiquidacionesPersonas.Where(x => x.Persona.DNI == DNI && x.Liquidacion.FechaPeriodoInicio>=Desde && (x.Liquidacion.Tipo.Id==1 || x.Liquidacion.Tipo.Id==3) && x.Liquidacion.FechaPeriodoFinal<=Hasta).OrderBy(x => x.Liquidacion.Periodo);
            var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/Plantillas/PlantillaSimulacion.xlsx"));
            var categoria = Context.Categorias.Find(CategoriaId);
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int renglon = 2;
                decimal totalbruto = 0;
                decimal totalaportes = 0;
                decimal totalneto = 0;
                var categoriaanterior = 0;
                decimal coeficiente = 0;
                foreach (var persona in recibos)
                {
                    var personasimular = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == persona.Liquidacion.Id && x.Categoria.Id == CategoriaId && x.Persona.Baja == null);
                    decimal escalasimular = 0;
                    if (personasimular == null)
                    {
                        var escala = Context.EscalasRenglones.FirstOrDefault(x => x.Cabecera.Desde <= persona.Liquidacion.FechaPeriodoInicio && x.Cabecera.Hasta >= persona.Liquidacion.FechaPeriodoFinal && x.Categoria.Id == CategoriaId);
                        if (escala != null)
                        {
                            escalasimular = Convert.ToDecimal(escala.Haber);
                        }
                    }
                    else
                    {
                        escalasimular = Convert.ToDecimal(Context.LiquidacionesRenglones.FirstOrDefault(x => x.Importe > 0 && x.Persona.Id == personasimular.Id && ((x.Concepto.Codigo == 1 && persona.Liquidacion.Tipo.Id == 1) || (x.Concepto.Codigo == 10 && persona.Liquidacion.Tipo.Id == 3)) && x.Concepto.SubCodigo == "").Importe);
                    }
                    if (escalasimular>0)
                    {
                        if (persona.Categoria.Id != categoriaanterior)
                        {
                            categoriaanterior = persona.Categoria.Id;
                            decimal escalaoriginal = Convert.ToDecimal(Context.LiquidacionesRenglones.FirstOrDefault(x => x.Persona.Id == persona.Id && ((x.Concepto.Codigo == 1 && persona.Liquidacion.Tipo.Id == 1) || (x.Concepto.Codigo == 10 && persona.Liquidacion.Tipo.Id == 3)) && x.Concepto.SubCodigo == "").Importe);
                            coeficiente = (escalasimular / escalaoriginal) - 1;
                        }
                        workSheet.Cells[renglon, 1].Value = persona.Persona.DNI;
                        workSheet.Cells[renglon, 2].Value = persona.Persona.Apellido.Trim() + ", " + persona.Persona.Nombres.Trim();
                        workSheet.Cells[renglon, 3].Value = persona.Liquidacion.Nombre;
                        workSheet.Cells[renglon, 4].Value = persona.Categoria.CodigoCGE;
                        workSheet.Cells[renglon, 5].Value = persona.Categoria.Nombre;
                        workSheet.Cells[renglon, 6].Value = categoria.CodigoCGE;
                        workSheet.Cells[renglon, 7].Value = categoria.Nombre;
                        decimal bruto = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == persona.Id && x.Concepto.Haber == true && x.Concepto.SubCodigo != "T" && x.Concepto.Codigo != 86 && x.Concepto.Codigo != 31).Sum(x => x.Importe);
                        decimal diferenciabruto = bruto * coeficiente;
                        decimal diferenciaaportes = diferenciabruto * Convert.ToDecimal(0.17);
                        decimal diferencianeto = diferenciabruto - diferenciaaportes;
                        workSheet.Cells[renglon, 8].Value = bruto;
                        workSheet.Cells[renglon, 9].Value = coeficiente;
                        workSheet.Cells[renglon, 10].Value = diferenciabruto;
                        workSheet.Cells[renglon, 11].Value = diferenciaaportes;
                        workSheet.Cells[renglon, 12].Value = diferencianeto;
                        totalbruto += diferenciabruto;
                        totalaportes += diferenciaaportes;
                        totalneto += diferencianeto;
                        renglon = renglon + 1;
                    }
                }
                workSheet.Cells[renglon, 9].Value = "Totales";
                workSheet.Cells[renglon, 10].Value = totalbruto;
                workSheet.Cells[renglon, 11].Value = totalaportes;
                workSheet.Cells[renglon, 12].Value = totalneto;
                return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Simulacion_" + DNI.ToString()+"_"+recibos.FirstOrDefault().Persona.Apellido.Trim()+"_"+recibos.FirstOrDefault().Persona.Nombres.Trim() + ".xlsx");
            }
        }
    }
}