using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System.Threading.Tasks;
using DAL.Security;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using MicPersonas20.Services;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Net.Http;
using Microsoft.AspNetCore.Identity;
using OfficeOpenXml;

namespace MicPersonas20.Controllers
{
    public class ExportaArchivosController : BaseController
    {
        public ExportaArchivosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult ExportaArchivosDataTable()
        {
            var liquidaciones = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).Select(x => new LiquidacionesDTO { FechaAperturaSubida = x.FechaAperturaSubida, FechaCierreSubida = x.FechaCierreSubida, Id = x.Id, LiquidacionId = x.LiquidacionId, Nombre = x.Nombre,Tipo=x.Tipo.Id,FechaInicio=x.FechaPeriodoInicio});
            return DataTable(liquidaciones);
        }
        [ValidarPermisos]
        public ActionResult _GeneraExportacion(int Id)
        {
            var exporta = new ExportaArchivoDTO();
            exporta.LiquidacionId = Id;
            return PartialView(exporta);
        }

        [ValidarPermisos]
        public IActionResult _SegurosVida(int LiquidacionId)
        {
            var seguros73 = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == LiquidacionId && x.Concepto.Codigo == 73);
            var seguros72 = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == LiquidacionId && x.Concepto.Codigo == 72);
            var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.haberes20.com.ar/wwwroot/Plantillas/PlantillaSeguros.xlsx"));
            int renglon = 2;
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                foreach (var seguro in seguros72)
                {
                    workSheet.Cells[renglon, 1].Value = renglon - 6;
                    workSheet.Cells[renglon, 2].Value = seguro.Persona.Persona.NumeroFichaSeguro;
                    workSheet.Cells[renglon, 3].Value = seguro.Importe;
                    renglon ++;
                }
                var workSheet2 = package.Workbook.Worksheets[2];
                renglon = 2;
                foreach (var seguro in seguros73)
                {
                    workSheet2.Cells[renglon, 1].Value = renglon - 6;
                    workSheet2.Cells[renglon, 2].Value = seguro.Persona.Persona.NumeroFichaSeguro;
                    workSheet2.Cells[renglon, 3].Value = seguro.Persona.Persona.FechaNacimiento;
                    workSheet2.Cells[renglon, 4].Value = Context.LiquidacionesRenglones.FirstOrDefault(x=>x.Persona.Id==seguro.Persona.Id && x.Concepto.Codigo==1).Importe;
                    workSheet2.Cells[renglon, 5].Value = Convert.ToDouble(seguro.Importe)/0.0009;
                    workSheet2.Cells[renglon, 6].Value = seguro.Importe;
                    renglon++;
                }
                return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Seguros.xlsx");
            }
        }
        [ValidarPermisos]
        public IActionResult _CajaPolicial(int LiquidacionId)
        {
            var caja = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == LiquidacionId);
            var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.haberes20.com.ar/wwwroot/Plantillas/PlantillaCajaPolicial.xlsx"));
            int renglon = 2;

            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                foreach (var renglonpersona in caja)
                {
                    var aporte = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == renglonpersona.Id && x.Concepto.Codigo == 51).Sum(x => x.Importe);
                    var primermes = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == renglonpersona.Id && x.Concepto.Codigo == 52).Sum(x => x.Importe);
                    var ascenso = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == renglonpersona.Id && x.Concepto.Codigo == 53).Sum(x => x.Importe);
                    var licencia = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == renglonpersona.Id && (x.Concepto.Codigo == 54 || x.Concepto.Codigo==55 || x.Concepto.Codigo == 58)).Sum(x => x.Importe);
                    var contribuciones = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == renglonpersona.Id && x.Concepto.Codigo == 1001).Sum(x => x.Importe);
                    var haberes = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == renglonpersona.Id && x.Concepto.Remunerativo==true).Sum(x => x.Importe*(x.Concepto.Signo==1?1:-1));
                    if (aporte+primermes+ascenso+licencia+contribuciones>0)
                    {
                        workSheet.Cells[renglon, 1].Value = renglonpersona.Liquidacion.Periodo.ToString().Substring(4,2);
                        workSheet.Cells[renglon, 2].Value = renglonpersona.Liquidacion.Periodo.ToString().Substring(0, 2);
                        workSheet.Cells[renglon, 3].Value = "DGIEMG";
                        workSheet.Cells[renglon, 4].Value = renglonpersona.Persona.NumeroAfiliado;
                        workSheet.Cells[renglon, 5].Value = renglonpersona.Persona.Categoria.CodigoIAF;
                        workSheet.Cells[renglon, 6].Value = "1.MENSUAL";
                        workSheet.Cells[renglon, 7].Value = renglonpersona.Persona.NOU;
                        workSheet.Cells[renglon, 8].Value =  renglonpersona.Persona.Apellido + " " + renglonpersona.Persona.Nombres;
                        workSheet.Cells[renglon, 9].Value = 30;
                        workSheet.Cells[renglon, 10].Value = haberes;
                        workSheet.Cells[renglon, 11].Value = 0;
                        workSheet.Cells[renglon, 12].Value = aporte;
                        workSheet.Cells[renglon, 13].Value = primermes;
                        workSheet.Cells[renglon, 14].Value = ascenso;
                        workSheet.Cells[renglon, 15].Value = licencia;
                        workSheet.Cells[renglon, 16].Value = contribuciones;
                        renglon++;
                    }
                }
                return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "CajaPolicial.xlsx");
            }
        }
        [ValidarPermisos]
        public IActionResult _PedidoFondos(int LiquidacionId)
        {
            var pedido = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == LiquidacionId);
            var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.haberes20.com.ar/wwwroot/Plantillas/PlantillaPedidoFondos.xlsx"));
            int renglon = 2;

            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                foreach (var renglonpersona in pedido)
                {
                    var bruto = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == renglonpersona.Id && x.Concepto.Signo==1).Sum(x => x.Importe);
                    var descuentos = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == renglonpersona.Id && x.Concepto.Signo == 2).Sum(x => x.Importe);
                    var crjppf = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == renglonpersona.Id && x.Concepto.Codigo == 1001).Sum(x => x.Importe);
                    var iosfa = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == renglonpersona.Id && x.Concepto.Codigo == 1002).Sum(x => x.Importe);
                    if (bruto  > 0)
                    {
                        workSheet.Cells[renglon, 1].Value = renglonpersona.Persona.NOU;
                        workSheet.Cells[renglon, 2].Value = renglonpersona.Persona.DNI;
                        workSheet.Cells[renglon, 3].Value = renglonpersona.Persona.Apellido;
                        workSheet.Cells[renglon, 4].Value = renglonpersona.Persona.Nombres;
                        workSheet.Cells[renglon, 5].Value = renglonpersona.Persona.Categoria.Nombre;
                        workSheet.Cells[renglon, 6].Value = renglonpersona.Persona.Unidad.Nombre;
                        workSheet.Cells[renglon, 7].Value = bruto;
                        workSheet.Cells[renglon, 8].Value = descuentos;
                        workSheet.Cells[renglon, 9].Value = bruto-descuentos;
                        workSheet.Cells[renglon, 10].Value = crjppf;
                        workSheet.Cells[renglon, 11].Value = iosfa;
                        workSheet.Cells[renglon, 12].Value = crjppf+iosfa;
                        workSheet.Cells[renglon, 13].Value = bruto+iosfa+crjppf;
                        renglon++;
                    }
                }
                return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PedidoFondos.xlsx");
            }
        }
    }
}
