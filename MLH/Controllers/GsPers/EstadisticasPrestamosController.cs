using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using System.Globalization;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using Commons.Models;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class EstadisticasPrestamosController : BaseController
    {
        public EstadisticasPrestamosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            @ViewBag.CantidadSolicitados = Context.Prestamos.Where(x => x.Entidad.PorcentajeDisponible>0 && x.FechaHora > DateTime.Today.AddDays(-30) && x.Anulado == null).Count();
            @ViewBag.CantidadAnulados = Context.Prestamos.Where(x => x.Entidad.PorcentajeDisponible>0 && x.FechaHora > DateTime.Today.AddDays(-30) && x.Anulado != null).Count();
            @ViewBag.ImportePrestado = Context.Prestamos.Where(x => x.Entidad.PorcentajeDisponible>0 && x.FechaHora > DateTime.Today.AddDays(-30) && x.Anulado == null).Sum(x=>x.MontoAprobado);
            @ViewBag.ImporteSolicitado = Context.Prestamos.Where(x => x.Entidad.PorcentajeDisponible>0 && x.FechaHora > DateTime.Today.AddDays(-30) && x.Anulado == null && x.FechaAprobado!=null).Sum(x => x.MontoDeseado);
            return View();
        }
        [ValidarPermisos]
        public IActionResult _PrestamosSolicitadosCantidadesBar(Page<LiquidacionesMensuales> page)
        {
            ViewBag.Fecha = DateTime.Today.ToString("dd/MM/yyy");
            var solicitudes = Context.Prestamos
                        .Where(x => x.Entidad.PorcentajeDisponible>0 && x.FechaHora > DateTime.Today.AddDays(-30) && x.Anulado == null)
                        .GroupBy(x => x.Entidad.Nombre)
                        .Select(x => new { Entidad = x.Key, Cantidad = x.Count()})
                        .OrderByDescending(x => x.Cantidad)
                        .Take(10);
            int totalpedidos = 0;
            string grafico = "[['Entidad', 'Cantidad Solicitada'],";
            foreach (var Valor in solicitudes)
            {
                grafico += "['" + Valor.Entidad + "'," + Valor.Cantidad.ToString("N0", CultureInfo.GetCultureInfo("es-AR")).Replace(".", "") + "],";
                totalpedidos += Valor.Cantidad;
            }
            grafico = grafico.Substring(0, grafico.Length - 1) + "]";
            ViewBag.Footer1 = "Total de Prestamos Solicitados: " + totalpedidos.ToString("N0", CultureInfo.GetCultureInfo("es-AR"));
            ViewBag.Series = grafico;
            return PartialView("_PrestamosSolicitadosCantidadesBar", page);
        }
        [ValidarPermisos]
        public IActionResult _PrestamosSolicitadosImportesBar(Page<LiquidacionesMensuales> page)
        {
            ViewBag.Fecha = DateTime.Today.ToString("dd/MM/yyy");
            var solicitudes = Context.Prestamos
                        .Where(x => x.Entidad.PorcentajeDisponible > 0 && x.FechaHora > DateTime.Today.AddDays(-30) && x.Anulado == null)
                        .GroupBy(x => x.Entidad.Nombre)
                        .Select(x => new { Entidad = x.Key, Importe = x.Sum(c => c.MontoAprobado) })
                        .OrderByDescending(x => x.Importe)
                        .Take(10);
            Int64 totalimporte = 0;
            string grafico = "[['Entidad','Importe Aprobado'],";
            foreach (var Valor in solicitudes)
            {
                grafico += "['" + Valor.Entidad + "',"  + Valor.Importe.ToString("N0", CultureInfo.GetCultureInfo("es-AR")).Replace(".", "") + "],";
                totalimporte += Convert.ToInt64(Valor.Importe);
            }
            grafico = grafico.Substring(0, grafico.Length - 1) + "]";
            ViewBag.Footer1 = "Total Importe Aprobado: " + totalimporte.ToString("N0", CultureInfo.GetCultureInfo("es-AR"));
            ViewBag.Series = grafico;
            return PartialView("_PrestamosSolicitadosImportesBar", page);
        }
        [ValidarPermisos]
        public IActionResult _CuotasDescontadasCantidadesBar(Page<LiquidacionesMensuales> page)
        {
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.Tipo.Id == 1).OrderByDescending(x => x.FechaPublicacionDGAF).FirstOrDefault();
            ViewBag.Liquidacion = liquidacion.Nombre;
            var solicitudes = Context.DescuentosMensualesRenglones
                        .Where(x => x.Prestamo.Entidad.PorcentajeDisponible > 0 && x.Cabecera.Liquidacion.Id==liquidacion.Id)
                        .GroupBy(x => x.Prestamo.Entidad.Nombre)
                        .Select(x => new { Entidad = x.Key, Cantidad = x.Count() })
                        .OrderByDescending(x => x.Cantidad)
                        .Take(10);
            int totaldescontados = 0;
            string grafico = "[['Entidad', 'Cantidad Cuotas Descontadas'],";
            foreach (var Valor in solicitudes)
            {
                grafico += "['" + Valor.Entidad + "'," + Valor.Cantidad.ToString("N0", CultureInfo.GetCultureInfo("es-AR")).Replace(".", "") + "],";
                totaldescontados += Valor.Cantidad;
            }
            grafico = grafico.Substring(0, grafico.Length - 1) + "]";
            ViewBag.Footer1 = "Total de Cuotas Descontadas: " + totaldescontados.ToString("N0", CultureInfo.GetCultureInfo("es-AR"));
            ViewBag.Series = grafico;
            return PartialView("_CuotasDescontadasCantidadesBar", page);
        }
        [ValidarPermisos]
        public IActionResult _CuotasDescontadasImportesBar(Page<LiquidacionesMensuales> page)
        {
            var liquidacion = Context.LiquidacionesMensuales.Where(x=>x.Tipo.Id==1).OrderByDescending(x => x.FechaPublicacionDGAF).FirstOrDefault();
            ViewBag.Liquidacion = liquidacion.Nombre;
            var solicitudes = Context.DescuentosMensualesRenglones
                        .Where(x => x.Prestamo.Entidad.PorcentajeDisponible > 0 && x.Cabecera.Liquidacion.Id == liquidacion.Id)
                        .GroupBy(x => x.Prestamo.Entidad.Nombre)
                        .Select(x => new { Entidad = x.Key, Importe = x.Sum(z=>z.ImporteDescontado) })
                        .OrderByDescending(x => x.Importe)
                        .Take(10);
            Int64 totalimporte = 0;
            string grafico = "[['Entidad','Importe Descontado'],";
            foreach (var Valor in solicitudes)
            {
                grafico += "['" + Valor.Entidad + "'," + Valor.Importe.ToString("N0", CultureInfo.GetCultureInfo("es-AR")).Replace(".", "") + "],";
                totalimporte += Convert.ToInt64(Valor.Importe);
            }
            grafico = grafico.Substring(0, grafico.Length - 1) + "]";
            ViewBag.Footer1 = "Total Importe Descontado: " + totalimporte.ToString("N0", CultureInfo.GetCultureInfo("es-AR"));
            ViewBag.Series = grafico;
            return PartialView("_CuotasDescontadasImportesBar", page);
        }
        [ValidarPermisos]
        public IActionResult _EvolucionEntidadLine1(Page<LiquidacionesMensuales> page)
        {
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.Tipo.Id == 1).OrderByDescending(x => x.FechaPublicacionDGAF).FirstOrDefault();
            ViewBag.Liquidacion = liquidacion.Nombre;
            var solicitudes = Context.DescuentosMensualesRenglones
                        .Where(x => x.Prestamo.Entidad.PorcentajeDisponible > 0 && x.Cabecera.Liquidacion.Id == liquidacion.Id)
                        .GroupBy(x => x.Prestamo.Entidad.Id)
                        .Select(x => new { Entidad = x.Key, Importe = x.Sum(z => z.ImporteDescontado) })
                        .OrderByDescending(x => x.Importe)
                        .Take(1).ToList();

            int Entidad = solicitudes[0].Entidad;
            ViewBag.Entidad = Context.Entidades.Find(Entidad).Nombre;
            var evolucion=Context.DescuentosMensualesRenglones
                .Where(x=>x.Cabecera.Entidad.Id==Entidad && x.Cabecera.Liquidacion.FechaPublicacionDGAF !=null)
                .GroupBy(x=> x.Cabecera.Liquidacion.FechaPublicacionDGAF)
                .Select(x => new { Periodo = x.Key, Importe = x.Sum(z => z.ImporteDescontado) })
                .OrderByDescending(x => x.Periodo)
                .Take(12);

            Int64 totalimporte = 0;
            string grafico = "[['Periodo','Importe Descontado'],";
            foreach (var Valor in evolucion.OrderBy(x=>x.Periodo))
            {
                string Periodo = Convert.ToDateTime(Valor.Periodo).ToString("MMMM yyyy", CultureInfo.GetCultureInfo("es-AR"));
                Periodo = Periodo.Substring(0, 1).ToUpper() + Periodo.Substring(1, Periodo.Length-1);
                grafico += "['" + Periodo + "'," + Valor.Importe.ToString("N0", CultureInfo.GetCultureInfo("es-AR")).Replace(".", "") + "],";
                totalimporte += Convert.ToInt64(Valor.Importe);
            }
            grafico = grafico.Substring(0, grafico.Length - 1) + "]";
            ViewBag.Footer1 = "Total Importe Descontado: " + totalimporte.ToString("N0", CultureInfo.GetCultureInfo("es-AR"));
            ViewBag.Series = grafico;
            return PartialView("_EvolucionEntidadLine1", page);
        }
        [ValidarPermisos]
        public IActionResult _EvolucionEntidadLine2(Page<LiquidacionesMensuales> page)
        {
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.Tipo.Id == 1).OrderByDescending(x => x.FechaPublicacionDGAF).FirstOrDefault();
            ViewBag.Liquidacion = liquidacion.Nombre;
            var solicitudes = Context.DescuentosMensualesRenglones
                        .Where(x => x.Prestamo.Entidad.PorcentajeDisponible > 0 && x.Cabecera.Liquidacion.Id == liquidacion.Id)
                        .GroupBy(x => x.Prestamo.Entidad.Id)
                        .Select(x => new { Entidad = x.Key, Importe = x.Sum(z => z.ImporteDescontado) })
                        .OrderByDescending(x => x.Importe)
                        .Take(2).ToList();

            int Entidad = solicitudes[1].Entidad;
            ViewBag.Entidad = Context.Entidades.Find(Entidad).Nombre;
            var evolucion = Context.DescuentosMensualesRenglones
                .Where(x => x.Cabecera.Entidad.Id == Entidad && x.Cabecera.Liquidacion.FechaPublicacionDGAF != null)
                .GroupBy(x => x.Cabecera.Liquidacion.FechaPublicacionDGAF)
                .Select(x => new { Periodo = x.Key, Importe = x.Sum(z => z.ImporteDescontado) })
                .OrderByDescending(x => x.Periodo)
                .Take(12);

            Int64 totalimporte = 0;
            string grafico = "[['Periodo','Importe Descontado'],";
            foreach (var Valor in evolucion.OrderBy(x => x.Periodo))
            {
                string Periodo = Convert.ToDateTime(Valor.Periodo).ToString("MMMM yyyy", CultureInfo.GetCultureInfo("es-AR"));
                Periodo = Periodo.Substring(0, 1).ToUpper() + Periodo.Substring(1, Periodo.Length - 1);
                grafico += "['" + Periodo + "'," + Valor.Importe.ToString("N0", CultureInfo.GetCultureInfo("es-AR")).Replace(".", "") + "],";
                totalimporte += Convert.ToInt64(Valor.Importe);
            }
            grafico = grafico.Substring(0, grafico.Length - 1) + "]";
            ViewBag.Footer1 = "Total Importe Descontado: " + totalimporte.ToString("N0", CultureInfo.GetCultureInfo("es-AR"));
            ViewBag.Series = grafico;
            return PartialView("_EvolucionEntidadLine2", page);
        }
        [ValidarPermisos]
        public IActionResult _EvolucionEntidadLine3(Page<LiquidacionesMensuales> page)
        {
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.Tipo.Id == 1).OrderByDescending(x => x.FechaPublicacionDGAF).FirstOrDefault();
            ViewBag.Liquidacion = liquidacion.Nombre;
            var solicitudes = Context.DescuentosMensualesRenglones
                        .Where(x => x.Prestamo.Entidad.PorcentajeDisponible > 0 && x.Cabecera.Liquidacion.Id == liquidacion.Id)
                        .GroupBy(x => x.Prestamo.Entidad.Id)
                        .Select(x => new { Entidad = x.Key, Importe = x.Sum(z => z.ImporteDescontado) })
                        .OrderByDescending(x => x.Importe)
                        .Take(3).ToList();

            int Entidad = solicitudes[2].Entidad;
            ViewBag.Entidad = Context.Entidades.Find(Entidad).Nombre;
            var evolucion = Context.DescuentosMensualesRenglones
                .Where(x => x.Cabecera.Entidad.Id == Entidad && x.Cabecera.Liquidacion.FechaPublicacionDGAF != null)
                .GroupBy(x => x.Cabecera.Liquidacion.FechaPublicacionDGAF)
                .Select(x => new { Periodo = x.Key, Importe = x.Sum(z => z.ImporteDescontado) })
                .OrderByDescending(x => x.Periodo)
                .Take(12);

            Int64 totalimporte = 0;
            string grafico = "[['Periodo','Importe Descontado'],";
            foreach (var Valor in evolucion.OrderBy(x => x.Periodo))
            {
                string Periodo = Convert.ToDateTime(Valor.Periodo).ToString("MMMM yyyy", CultureInfo.GetCultureInfo("es-AR"));
                Periodo = Periodo.Substring(0, 1).ToUpper() + Periodo.Substring(1, Periodo.Length - 1);
                grafico += "['" + Periodo + "'," + Valor.Importe.ToString("N0", CultureInfo.GetCultureInfo("es-AR")).Replace(".", "") + "],";
                totalimporte += Convert.ToInt64(Valor.Importe);
            }
            grafico = grafico.Substring(0, grafico.Length - 1) + "]";
            ViewBag.Footer1 = "Total Importe Descontado: " + totalimporte.ToString("N0", CultureInfo.GetCultureInfo("es-AR"));
            ViewBag.Series = grafico;
            return PartialView("_EvolucionEntidadLine3", page);
        }
        [ValidarPermisos]
        public IActionResult _EvolucionEntidadLine4(Page<LiquidacionesMensuales> page)
        {
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.Tipo.Id == 1).OrderByDescending(x => x.FechaPublicacionDGAF).FirstOrDefault();
            ViewBag.Liquidacion = liquidacion.Nombre;
            var solicitudes = Context.DescuentosMensualesRenglones
                        .Where(x => x.Prestamo.Entidad.PorcentajeDisponible > 0 && x.Cabecera.Liquidacion.Id == liquidacion.Id)
                        .GroupBy(x => x.Prestamo.Entidad.Id)
                        .Select(x => new { Entidad = x.Key, Importe = x.Sum(z => z.ImporteDescontado) })
                        .OrderByDescending(x => x.Importe)
                        .Take(4).ToList();

            int Entidad = solicitudes[3].Entidad;
            ViewBag.Entidad = Context.Entidades.Find(Entidad).Nombre;
            var evolucion = Context.DescuentosMensualesRenglones
                .Where(x => x.Cabecera.Entidad.Id == Entidad && x.Cabecera.Liquidacion.FechaPublicacionDGAF != null)
                .GroupBy(x => x.Cabecera.Liquidacion.FechaPublicacionDGAF)
                .Select(x => new { Periodo = x.Key, Importe = x.Sum(z => z.ImporteDescontado) })
                .OrderByDescending(x => x.Periodo)
                .Take(12);

            Int64 totalimporte = 0;
            string grafico = "[['Periodo','Importe Descontado'],";
            foreach (var Valor in evolucion.OrderBy(x => x.Periodo))
            {
                string Periodo = Convert.ToDateTime(Valor.Periodo).ToString("MMMM yyyy", CultureInfo.GetCultureInfo("es-AR"));
                Periodo = Periodo.Substring(0, 1).ToUpper() + Periodo.Substring(1, Periodo.Length - 1);
                grafico += "['" + Periodo + "'," + Valor.Importe.ToString("N0", CultureInfo.GetCultureInfo("es-AR")).Replace(".", "") + "],";
                totalimporte += Convert.ToInt64(Valor.Importe);
            }
            grafico = grafico.Substring(0, grafico.Length - 1) + "]";
            ViewBag.Footer1 = "Total Importe Descontado: " + totalimporte.ToString("N0", CultureInfo.GetCultureInfo("es-AR"));
            ViewBag.Series = grafico;
            return PartialView("_EvolucionEntidadLine4", page);
        }
        [ValidarPermisos]
        public IActionResult _EvolucionEntidadLine5(Page<LiquidacionesMensuales> page)
        {
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.Tipo.Id == 1).OrderByDescending(x => x.FechaPublicacionDGAF).FirstOrDefault();
            ViewBag.Liquidacion = liquidacion.Nombre;
            var solicitudes = Context.DescuentosMensualesRenglones
                        .Where(x => x.Prestamo.Entidad.PorcentajeDisponible > 0 && x.Cabecera.Liquidacion.Id == liquidacion.Id)
                        .GroupBy(x => x.Prestamo.Entidad.Id)
                        .Select(x => new { Entidad = x.Key, Importe = x.Sum(z => z.ImporteDescontado) })
                        .OrderByDescending(x => x.Importe)
                        .Take(5).ToList();

            int Entidad = solicitudes[4].Entidad;
            ViewBag.Entidad = Context.Entidades.Find(Entidad).Nombre;
            var evolucion = Context.DescuentosMensualesRenglones
                .Where(x => x.Cabecera.Entidad.Id == Entidad && x.Cabecera.Liquidacion.FechaPublicacionDGAF != null)
                .GroupBy(x => x.Cabecera.Liquidacion.FechaPublicacionDGAF)
                .Select(x => new { Periodo = x.Key, Importe = x.Sum(z => z.ImporteDescontado) })
                .OrderByDescending(x => x.Periodo)
                .Take(12);

            Int64 totalimporte = 0;
            string grafico = "[['Periodo','Importe Descontado'],";
            foreach (var Valor in evolucion.OrderBy(x => x.Periodo))
            {
                string Periodo = Convert.ToDateTime(Valor.Periodo).ToString("MMMM yyyy", CultureInfo.GetCultureInfo("es-AR"));
                Periodo = Periodo.Substring(0, 1).ToUpper() + Periodo.Substring(1, Periodo.Length - 1);
                grafico += "['" + Periodo + "'," + Valor.Importe.ToString("N0", CultureInfo.GetCultureInfo("es-AR")).Replace(".", "") + "],";
                totalimporte += Convert.ToInt64(Valor.Importe);
            }
            grafico = grafico.Substring(0, grafico.Length - 1) + "]";
            ViewBag.Footer1 = "Total Importe Descontado: " + totalimporte.ToString("N0", CultureInfo.GetCultureInfo("es-AR"));
            ViewBag.Series = grafico;
            return PartialView("_EvolucionEntidadLine5", page);
        }
        [ValidarPermisos]
        public IActionResult _EvolucionEntidadLine6(Page<LiquidacionesMensuales> page)
        {
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.Tipo.Id == 1).OrderByDescending(x => x.FechaPublicacionDGAF).FirstOrDefault();
            ViewBag.Liquidacion = liquidacion.Nombre;
            var solicitudes = Context.DescuentosMensualesRenglones
                        .Where(x => x.Prestamo.Entidad.PorcentajeDisponible > 0 && x.Cabecera.Liquidacion.Id == liquidacion.Id)
                        .GroupBy(x => x.Prestamo.Entidad.Id)
                        .Select(x => new { Entidad = x.Key, Importe = x.Sum(z => z.ImporteDescontado) })
                        .OrderByDescending(x => x.Importe)
                        .Take(6).ToList();

            int Entidad = solicitudes[5].Entidad;
            ViewBag.Entidad = Context.Entidades.Find(Entidad).Nombre;
            var evolucion = Context.DescuentosMensualesRenglones
                .Where(x => x.Cabecera.Entidad.Id == Entidad && x.Cabecera.Liquidacion.FechaPublicacionDGAF != null)
                .GroupBy(x => x.Cabecera.Liquidacion.FechaPublicacionDGAF)
                .Select(x => new { Periodo = x.Key, Importe = x.Sum(z => z.ImporteDescontado) })
                .OrderByDescending(x => x.Periodo)
                .Take(12);

            Int64 totalimporte = 0;
            string grafico = "[['Periodo','Importe Descontado'],";
            foreach (var Valor in evolucion.OrderBy(x => x.Periodo))
            {
                string Periodo = Convert.ToDateTime(Valor.Periodo).ToString("MMMM yyyy", CultureInfo.GetCultureInfo("es-AR"));
                Periodo = Periodo.Substring(0, 1).ToUpper() + Periodo.Substring(1, Periodo.Length - 1);
                grafico += "['" + Periodo + "'," + Valor.Importe.ToString("N0", CultureInfo.GetCultureInfo("es-AR")).Replace(".", "") + "],";
                totalimporte += Convert.ToInt64(Valor.Importe);
            }
            grafico = grafico.Substring(0, grafico.Length - 1) + "]";
            ViewBag.Footer1 = "Total Importe Descontado: " + totalimporte.ToString("N0", CultureInfo.GetCultureInfo("es-AR"));
            ViewBag.Series = grafico;
            return PartialView("_EvolucionEntidadLine6", page);
        }
    }
}