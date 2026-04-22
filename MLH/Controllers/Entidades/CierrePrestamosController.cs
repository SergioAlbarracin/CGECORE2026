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
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Dependency;
using System.Data;
using OfficeOpenXml.FormulaParsing.Utilities;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class CierrePrestamosController : BaseController
    {
        public CierrePrestamosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            Personas persona = _common.TraePersona();
            ViewBag.ConReportes = persona.Entidad.ConReportes;
            var liquidacion = Context.LiquidacionesMensuales.Where(x => x.FechaBaja == null && x.Tipo.Principal == true && (x.FechaCierreFondosTerceros > DateTime.Now)).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            if (liquidacion == null)
            {
                AddPageAlerts(PageAlertType.Error, "Periodo Cerrado - Proximamente se Habilitara la Subida del Proximo Periodo!!!");
                ViewBag.PermiteAgregar = false;
            }
            else
            {
                AddPageAlerts(PageAlertType.Warning, "Cierre de Presentacion de Descuentos del Periodo " + liquidacion.Nombre + ": " + Convert.ToDateTime(liquidacion.FechaCierreCargaNovedades).ToString("ddHHmmMMMyy").ToUpper());
            }
            return View();
        }
        [ValidarPermisos]
        public IActionResult CierrePrestamosDataTable()
        {
            Personas persona = _common.TraePersona();
            var agregar = Context.LiquidacionesMensuales.FirstOrDefault(x => x.FechaCierreSubida >= DateTime.Today && x.Tipo.Principal==true);
            if (agregar != null)
            {
                var liquidacion = Context.DescuentosMensuales.FirstOrDefault(x => x.Liquidacion.Id == agregar.Id && x.Entidad.Id == persona.Entidad.Id);
                if (liquidacion == null && persona.Entidad.Id == persona.Entidad.DependeDe.Id)
                {
                    var entidades = Context.Entidades.Where(x => x.DependeDe.Id == persona.Entidad.Id);
                    foreach (var entidad in entidades)
                    {
                        liquidacion = new DescuentosMensuales();
                        liquidacion.Entidad = entidad;
                        liquidacion.Liquidacion = agregar;
                        Context.DescuentosMensuales.Add(liquidacion);
                    }
                    Context.SaveChanges();
                }
            }
            List<DescuentosMensualesDTO> liquidaciones = new List<DescuentosMensualesDTO>();
            var concentradas = Context.EntidadesConcentradas.Where(x => x.Concentradora.Id == persona.Entidad.Id);
            bool concentradora = false;
            if (concentradas.Count() > 0)
            {
                concentradora = true;
            }
            if (persona.Entidad.Id == persona.Entidad.DependeDe.Id)
            {
                liquidaciones = Context.DescuentosMensuales.Where(x => x.Entidad.DependeDe.Id == persona.Entidad.Id).Select(x => new DescuentosMensualesDTO { UsuarioAprobacion = x.UsuarioAprobacion == null ? "" : x.UsuarioAprobacion.Apellido + ", " + x.UsuarioAprobacion.Nombres, CantidadLiquidado = x.Renglones.Count(z => z.ImporteDescontado > 0), CantidadRechazado = x.Renglones.Count(z => z.ImporteRechazado > 0), CantidadRegistros = x.Renglones.Count, Estado = x.Estado(), EstadoId = x.EstadoId(), FechaCierre = x.Liquidacion.FechaCierreSubida, FechaHoraSubida = x.FechaHoraSubida == null ? "" : Convert.ToDateTime(x.FechaHoraSubida).ToString("dd/MM/yyyy"), Id = x.Id, ImporteLiquidado = x.Renglones.Sum(z => z.ImporteDescontado), ImporteRechazado = x.Renglones.Sum(z => z.ImporteRechazado), ImporteSubida = x.Renglones.Sum(z => z.ImporteCuota), LiquidacionNombre = x.Liquidacion.Nombre, UsuarioSubida = x.UsuarioSubida == null ? "" : x.UsuarioSubida.Apellido + ", " + x.UsuarioSubida.Nombres, FechaAprobacion = x.FechaHoraAprobacion == null ? "" : Convert.ToDateTime(x.FechaHoraAprobacion).ToString("dd/MM/yyyy"), FechaHabilitacion = x.Liquidacion.FechaAperturaSubida, Codigo = x.Entidad.CodigoCGE, Concentradora = concentradora, IOSFA = x.Entidad.IOSFA, ConReportes = x.Entidad.ConReportes, Retirados = x.Entidad.Retirados, Seguros = false }).OrderByDescending(x => x.FechaHoraSubida).ToList();
            }
            else
            {
                liquidaciones = Context.DescuentosMensuales.Where(x => x.Entidad.Id == persona.Entidad.Id).Select(x => new DescuentosMensualesDTO { UsuarioAprobacion = x.UsuarioAprobacion == null ? "" : x.UsuarioAprobacion.Apellido + ", " + x.UsuarioAprobacion.Nombres, CantidadLiquidado = x.Renglones.Count(z => z.ImporteDescontado > 0), CantidadRechazado = x.Renglones.Count(z => z.ImporteRechazado > 0), CantidadRegistros = x.Renglones.Count, Estado = x.Estado(), EstadoId = x.EstadoId(), FechaCierre = x.Liquidacion.FechaCierreSubida, FechaHoraSubida = x.FechaHoraSubida == null ? "" : Convert.ToDateTime(x.FechaHoraSubida).ToString("dd/MM/yyyy"), Id = x.Id, ImporteLiquidado = x.Renglones.Sum(z => z.ImporteDescontado), ImporteRechazado = x.Renglones.Sum(z => z.ImporteRechazado), ImporteSubida = x.Renglones.Sum(z => z.ImporteCuota), LiquidacionNombre = x.Liquidacion.Nombre, UsuarioSubida = x.UsuarioSubida == null ? "" : x.UsuarioSubida.Apellido + ", " + x.UsuarioSubida.Nombres, FechaAprobacion = x.FechaHoraAprobacion == null ? "" : Convert.ToDateTime(x.FechaHoraAprobacion).ToString("dd/MM/yyyy"), FechaHabilitacion = x.Liquidacion.FechaAperturaSubida, Codigo = x.Entidad.CodigoCGE, Concentradora = concentradora, IOSFA = x.Entidad.IOSFA, ConReportes = x.Entidad.ConReportes, Retirados = x.Entidad.Retirados, Seguros = false }).OrderByDescending(x => x.FechaHoraSubida).ToList();
            }
            return DataTable(liquidaciones.AsQueryable());
        }
        [ValidarPermisos]
        public IActionResult _DescargaPlantilla()
        {
            return File("/Plantillas/PlantillaDescuentosEntidades20.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaDescuentos20.xlsx");
        }
        [ValidarPermisos]
        public IActionResult _SubeMensual(int Id)
        {
            var liquidacion = Context.DescuentosMensuales.Find(Id);
            return PartialView(liquidacion);
        }
        public IActionResult _ComprobarLegajos()
        {
            return PartialView();
        }
        [HttpPost]
        [ValidarPermisos]
        public ActionResult _ComprobarLegajos(IFormFile excel)
        {
            if (!excel.FileName.ToUpper().Contains(".XLSX"))
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar una Archivo de Excel!!!!");
                return Redirect("/");
            }
            var memoryStream = new MemoryStream();
            excel.CopyTo(memoryStream);
            List<CompruebaLegajosDTO> Tabla = new List<CompruebaLegajosDTO>();
            Negocio negocio = new Negocio();
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    var persona = Context.Personas.FirstOrDefault(x => x.DNI == Convert.ToInt64(workSheet.Cells[renglon, 1].Value));
                    if (persona != null)
                    {
                        var tabla = negocio.Disponible(persona.LegajoId, persona.DNI, Context);
                        var elemento = new CompruebaLegajosDTO();
                        elemento.Id = persona.Id;
                        elemento.DNI = persona.DNI.ToString();
                        elemento.Apellido = persona.Apellido;
                        elemento.Nombres = persona.Nombres;
                        elemento.Disponible = tabla.MontoAutorizado30;
                        Tabla.Add(elemento);
                    }
                }
            }
            ViewBag.Lista = Tabla.AsJson();
            return View("_TablaComprobacion", Tabla);
        }
        [HttpPost]
        [ValidarPermisos]
        public async Task<ActionResult> _SubeMensual(IFormFile excel, int id)
        {
            var liquidacion = Context.DescuentosMensuales.Find(id);
            Personas persona = _common.TraePersona();
            if (excel.FileName.ToUpper().Contains(".DBF") && persona.Entidad.PorcentajeDisponible == 40)
            {
                await ProcesaIAF(excel, persona, liquidacion, id);
                return Redirect("/");
            }
            if (!excel.FileName.ToUpper().Contains(".XLSX"))
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar una Archivo de Excel!!!!");
                return Redirect("/");
            }
            var Renglones = Context.DescuentosMensualesRenglones.Where(x => x.Cabecera.Id == id);
            Context.DescuentosMensualesRenglones.RemoveRange(Renglones);
            Context.SaveChanges();
            var memoryStream = new MemoryStream();
            excel.CopyTo(memoryStream);
            var cabecera = Context.DescuentosMensuales.Find(id);
            var estadooficio = Context.EstadosPrestamos.Find(14);
            var estadodescontando = Context.EstadosPrestamos.Find(8);
            var predescuento = Context.EstadosPrestamos.Find(16);
            var estadodofinalizado = Context.EstadosPrestamos.Find(15);
            List<DescuentosMensualesRenglones> lista = new List<DescuentosMensualesRenglones>();
            int exito = 0;
            int errores = 0;
            var conceptos = Context.ConceptosDescuentos.Where(x => x.Entidad.DependeDe.Id == persona.Entidad.DependeDe.Id);
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    if (workSheet.Cells[renglon, 9] == null || workSheet.Cells[renglon, 9].Value == null || workSheet.Cells[renglon, 9].Value.ToString().Trim() == "")
                    {
                        workSheet.Cells[renglon, 9].Value = 0;
                    }
                    if (workSheet.Cells[renglon, 7] == null || workSheet.Cells[renglon, 7].Value == null || workSheet.Cells[renglon, 7].Value.ToString().Trim() == "")
                    {
                        workSheet.Cells[renglon, 7].Value = 0;
                    }
                    if (workSheet.Cells[renglon, 10] == null || workSheet.Cells[renglon, 10].Value == null || workSheet.Cells[renglon, 10].Value.ToString().Trim() == "")
                    {
                        workSheet.Cells[renglon, 10].Value = 0;
                    }
                    if (workSheet.Cells[renglon, 5] == null || workSheet.Cells[renglon, 5].Value == null || workSheet.Cells[renglon, 5].Value.ToString().Trim() == "")
                    {
                        workSheet.Cells[renglon, 5].Value = 0;
                    }
                    if (workSheet.Cells[renglon, 1] == null || workSheet.Cells[renglon, 1].Value == null || workSheet.Cells[renglon, 1].Value.ToString().Trim() == "")
                    {
                        workSheet.Cells[renglon, 1].Value = 0;
                    }
                    if (Convert.ToInt32(workSheet.Cells[renglon, 1].Value) > 0 || Convert.ToInt32(workSheet.Cells[renglon, 10].Value) > 0)
                    {
                        var prestamo = new Prestamos();
                        var prestatario = new Personas();
                        if (workSheet.Cells[renglon, 10] != null && workSheet.Cells[renglon, 10].Value != null && Convert.ToInt32(workSheet.Cells[renglon, 10].Value) > 0)
                        {
                            prestatario = Context.Personas.FirstOrDefault(x => x.NOU == Convert.ToInt32(workSheet.Cells[renglon, 10].Value) && x.FechaAltaProvisoria == null);
                        }
                        else
                        {
                            prestatario = Context.Personas.OrderBy(x => x.Baja).FirstOrDefault(x => x.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value) && x.FechaAltaProvisoria == null);
                        }
                        DescuentosMensualesRenglones Renglon = new DescuentosMensualesRenglones();
                        if (workSheet.Cells[renglon, 4].Value == null)
                        {
                            workSheet.Cells[renglon, 4].Value = "";
                        }
                        var concepto = conceptos.FirstOrDefault(x => x.Codigo == Convert.ToInt32(workSheet.Cells[renglon, 3].Value) && x.SubCodigo == workSheet.Cells[renglon, 4].Value.ToString());
                        if (concepto == null)
                        {
                            Renglon.Error = "Concepto Inexistente ";
                            Renglon.LineaError = renglon;
                            if (workSheet.Cells[renglon, 10] != null && workSheet.Cells[renglon, 10].Value != null && Convert.ToInt32(workSheet.Cells[renglon, 10].Value) > 0)
                            {
                                Renglon.DNIError = "NOU " + workSheet.Cells[renglon, 10].Value.ToString();
                            }
                            else
                            {
                                Renglon.DNIError = workSheet.Cells[renglon, 1].Value.ToString();
                            }
                            errores += 1;
                        }
                        else
                        {
                            if (concepto.Entidad.Id != liquidacion.Entidad.Id)
                            {
                                Renglon.Error = "Concepto Incorrecto ";
                                Renglon.LineaError = renglon;
                                if (workSheet.Cells[renglon, 10] != null && workSheet.Cells[renglon, 10].Value != null && Convert.ToInt32(workSheet.Cells[renglon, 10].Value) > 0)
                                {
                                    Renglon.DNIError = "NOU " + workSheet.Cells[renglon, 10].Value.ToString();
                                }
                                else
                                {
                                    Renglon.DNIError = workSheet.Cells[renglon, 1].Value.ToString();
                                }
                                errores += 1;
                            }
                            else
                            {
                                Renglon.ConceptoDescuento = concepto;
                            }
                        }
                        if (Renglon.Error == null)
                        {
                                if (prestatario != null)
                                {
                                    if (workSheet.Cells[renglon, 10] != null && workSheet.Cells[renglon, 10].Value != null && Convert.ToInt32(workSheet.Cells[renglon, 10].Value) > 0)
                                    {
                                    prestamo = Context.Prestamos.FirstOrDefault(x => x.Persona.NOU == Convert.ToInt64(workSheet.Cells[renglon, 10].Value) && x.Entidad.CodigoCGE == concepto.Codigo && Convert.ToInt64(x.NumeroConvenioEntidad) == Convert.ToInt64(workSheet.Cells[renglon, 5].Value) && x.Anulado == null);
                                    }
                                else
                                    {
                                        try
                                        {
                                            prestamo = Context.Prestamos.FirstOrDefault(x => x.Persona.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value) && x.Entidad.CodigoCGE == concepto.Codigo && Convert.ToInt64(x.NumeroConvenioEntidad) == Convert.ToInt64(workSheet.Cells[renglon, 5].Value) && x.Anulado == null);
                                        }
                                        catch
                                        {
                                            Renglon.Error = "Error de Formato ";
                                            Renglon.LineaError = renglon;
                                            Renglon.DNIError = prestatario.DNI.ToString();
                                            errores += 1;
                                        }
                                    }
                                    if (prestamo == null && (persona.Entidad.ControlaConvenios == false || workSheet.Cells[renglon, 4].Value.ToString() == "A"))
                                    {
                                        prestamo = new Prestamos();
                                        prestamo.FechaHora = DateTime.Now;
                                        prestamo.LegajoId = prestatario.LegajoId;
                                        prestamo.Persona = prestatario;
                                        prestamo.Entidad = persona.Entidad;
                                        prestamo.Saldo = Convert.ToDecimal(Convert.ToDouble(workSheet.Cells[renglon, 6].Value) * Convert.ToDouble(workSheet.Cells[renglon, 7].Value));
                                        prestamo.cuotasDescontadas = Convert.ToInt32(workSheet.Cells[renglon, 9].Value) - Convert.ToInt32(workSheet.Cells[renglon, 7].Value);
                                        prestamo.MontoCuota = Convert.ToDecimal(workSheet.Cells[renglon, 6].Value);
                                        prestamo.EstadoActual = estadooficio;
                                        prestamo.CuotasAprobadas = Convert.ToInt32(workSheet.Cells[renglon, 9].Value);
                                        prestamo.FechaAprobado = DateTime.Now;
                                        prestamo.NumeroConvenioEntidad = workSheet.Cells[renglon, 5].Value.ToString();
                                        if (workSheet.Cells[renglon, 4].Value.ToString() == "A")
                                        {
                                            prestamo.Tipo = Context.TiposDescuentos.Find(2);
                                        }
                                        Context.Prestamos.Add(prestamo);
                                    }
                                    else
                                    {
                                        if (prestamo != null && Renglon.Error == null)
                                        {
                                            prestamo.Saldo = Convert.ToDecimal(workSheet.Cells[renglon, 6].Value) * Convert.ToDecimal(workSheet.Cells[renglon, 7].Value);
                                            prestamo.cuotasDescontadas = Convert.ToInt32(workSheet.Cells[renglon, 9].Value) - Convert.ToInt32(workSheet.Cells[renglon, 7].Value);
                                            if (prestamo.EstadoActual.Id != estadodescontando.Id && prestamo.EstadoActual.Id != estadodofinalizado.Id)
                                            {
                                                prestamo.EstadoActual = predescuento;
                                            }
                                            else
                                            {
                                                if (prestamo.Saldo >= 0)
                                                {
                                                    prestamo.EstadoActual = estadodescontando;
                                                }
                                                else
                                                {
                                                    prestamo.EstadoActual = estadodofinalizado;
                                                }
                                            }
                                            Context.Prestamos.Update(prestamo);
                                        }
                                    }
                                    if (prestamo == null)
                                    {
                                        if (Renglon.Error == null)
                                        {
                                            Renglon.Error = "Prestamo Inexistente ";
                                            Renglon.LineaError = renglon;
                                            Renglon.DNIError = prestatario.DNI.ToString();
                                            errores += 1;
                                        }
                                    }
                                    else
                                    {
                                        Renglon.Prestamo = prestamo;
                                    }
                                    if (Renglon.Error == null)
                                    {
                                        exito = exito + 1;
                                    }
                                    Renglon.CuotasRestantes = Convert.ToInt32(workSheet.Cells[renglon, 7].Value);
                                    Renglon.ImporteCuota = Convert.ToDecimal(workSheet.Cells[renglon, 6].Value);
                                    Renglon.SaldoRestante = Convert.ToDecimal(Convert.ToDouble(workSheet.Cells[renglon, 6].Value) * Convert.ToDouble(workSheet.Cells[renglon, 7].Value));
                                    if (prestatario.Baja != null)
                                    {
                                        Renglon.ObservacionesSubida = "Persona de Baja el: " + Convert.ToDateTime(prestatario.Baja).ToString("dd/MM/yyyy");
                                        Renglon.LineaError = renglon;
                                    }
                                }
                                else
                                {
                                    Renglon.Error = "DNI Inexistente";
                                    Renglon.LineaError = renglon;
                                    if (workSheet.Cells[renglon, 10] != null && workSheet.Cells[renglon, 10].Value != null && Convert.ToInt32(workSheet.Cells[renglon, 10].Value) > 0)
                                    {
                                        Renglon.DNIError = "NOU " + workSheet.Cells[renglon, 10].Value.ToString();
                                    }
                                    else
                                    {
                                        Renglon.DNIError = workSheet.Cells[renglon, 1].Value.ToString();
                                    }
                                    errores += 1;
                                }
                        }
                        Renglon.Cabecera = liquidacion;
                        lista.Add(Renglon);
                    }
                }
                Context.DescuentosMensualesRenglones.AddRange(lista);
                liquidacion.FechaHoraSubida = DateTime.Now;
                liquidacion.UsuarioSubida = persona;
                Context.DescuentosMensuales.Update(liquidacion);
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Success, exito.ToString() + " Renglones Importados Con Exito. - " + errores.ToString() + " Renglones Importados Con Error.");
                return RedirectToAction("index");
            }
        }
        [ValidarPermisos]
        public IActionResult _Reporte(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _Documento(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            return new FileContentResult(common.Reporting("SolicitudDescuentos", parametros, "PDF", Context), "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _ReporteDescontado(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _DocumentoDescontado(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            return new FileContentResult(common.Reporting("Descontados", parametros, "PDF", Context), "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _BajarArchivo(int Id)
        {
            var liquidacion = Context.DescuentosMensuales.Find(Id);
            liquidacion.FechaHoraBajada = DateTime.Now;
            Context.DescuentosMensuales.Update(liquidacion);
            Context.SaveChanges();
            Personas persona = _common.TraePersona();
            var descuentos = Context.DescuentosMensualesRenglones.Where(x => x.Cabecera.Id == Id && x.Error == null).OrderBy(x => x.ConceptoDescuento.Codigo).ThenBy(x => x.ConceptoDescuento.SubCodigo).ThenBy(x => x.Prestamo.Persona.Apellido).ThenBy(x => x.Prestamo.Persona.Nombres);
            if (descuentos.Count() == 0)
            {
                AddPageAlerts(PageAlertType.Error, "Sin Datos Para Descargar");
                return null;
            }
            var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/Plantillas/PlantillaDescontado.xlsx"));
            int renglon = 2;
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                foreach (var descuento in descuentos)
                {
                    workSheet.SetValue(renglon, 1, descuento.Cabecera.Liquidacion.Periodo);
                    workSheet.Cells[renglon, 2].Value = descuento.ConceptoDescuento.Codigo;
                    workSheet.Cells[renglon, 3].Value = descuento.ConceptoDescuento.SubCodigo;
                    workSheet.Cells[renglon, 4].Value = descuento.Prestamo.NumeroConvenioEntidad;
                    workSheet.Cells[renglon, 5].Value = descuento.Prestamo.Persona.DNI;
                    workSheet.Cells[renglon, 6].Value = descuento.Prestamo.Persona.NOU;
                    workSheet.Cells[renglon, 7].Value = descuento.Prestamo.Persona.Apellido;
                    workSheet.Cells[renglon, 8].Value = descuento.Prestamo.Persona.Nombres;
                    workSheet.Cells[renglon, 9].Value = descuento.ImporteDescontado;
                    workSheet.Cells[renglon, 10].Value = descuento.ImporteRechazado;
                    workSheet.Cells[renglon, 11].Value = descuento.ImporteCuota;
                    workSheet.Cells[renglon, 12].Value = descuento.ObservacionesDescuento;
                    renglon = renglon + 1;
                }
                return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Descontado.xlsx");
            }
        }
        [ValidarPermisos]
        public IActionResult _BajarPadronant(int Id)
        {
            BaseDataAccess db = new BaseDataAccess();
            var liquidacion = Context.DescuentosMensuales.Find(Id);
            string sql = "";
            sql += "select leg_dni,leg_apellido,leg_nombres,leg_nou,leg_iose,uni_codigo,uni_nombre,case when leg_fec_baja is null then '' else isnull(mob_nombre,'') end as mob_nombre,cat_abrev,leg_fec_nac,leg_fec_baja_real,leg_fec_baja ";
            sql += "       from haberes..legajos ";
            sql += "            inner join haberes..liquidaciones_personal on leg_id=lip_leg_id ";
            sql += "            inner join haberes..liquidaciones on lip_liq_id=liq_id ";
            sql += "            inner join haberes..unidades on lip_uni_id=uni_id ";
            sql += "            inner join haberes..categorias on lip_cat_id=cat_id ";
            sql += "            left outer join haberes..motivos_bajas on leg_mob_id=mob_id ";
            sql += "       where liq_til_id=1 and liq_periodo=@periodo and leg_organi_anterior=1 ";
            var dtPadron = db.GetDataTable(sql, db.GetParameter("periodo", liquidacion.Liquidacion.Periodo));
            var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/Plantillas/PlantillaPadron20.xlsx"));
            int renglon = 2;
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                foreach (DataRow drPadron in dtPadron.Rows)
                {
                    workSheet.Cells[renglon, 1].Value = drPadron["leg_dni"];
                    workSheet.Cells[renglon, 2].Value = drPadron["leg_apellido"];
                    workSheet.Cells[renglon, 3].Value = drPadron["leg_nombres"];
                    workSheet.Cells[renglon, 4].Value = drPadron["leg_nou"];
                    workSheet.Cells[renglon, 5].Value = drPadron["leg_iose"];
                    workSheet.Cells[renglon, 6].Value = drPadron["uni_codigo"];
                    workSheet.Cells[renglon, 7].Value = drPadron["uni_nombre"];
                    workSheet.Cells[renglon, 8].Value = drPadron["cat_abrev"];
                    workSheet.Cells[renglon, 9].Value = drPadron["mob_nombre"];
                    workSheet.Cells[renglon, 10].Value = drPadron["leg_fec_nac"];
                    if (drPadron["leg_fec_baja"] != null)
                    {
                        workSheet.Cells[renglon, 11].Value = drPadron["leg_fec_baja"];
                    }
                    if (drPadron["leg_fec_baja_real"]!=null)
                    {
                        workSheet.Cells[renglon, 12].Value = drPadron["leg_fec_baja_real"];
                    }
                    renglon = renglon + 1;
                }
                sql = "select leg_nro_documento as leg_dni,leg_apellido,leg_nombres,leg_nro_legajo as leg_nou,leg_iose,uni_codigo,uni_nombre,isnull(mob_nombre,'') as mob_nombre,'Civil' as cat_abrev,leg_fecha_nacimiento ";
                sql += "      from personal_civil..legajos_cabecera ";
                sql += "            inner join personal_civil..liquidaciones_personal on leg_id=lip_leg_id ";
                sql += "            inner join personal_civil..liquidaciones on lip_liq_id=liq_id ";
                sql += "            inner join personal_civil..unidades on lip_uni_id=uni_id ";
                sql += "            left outer join personal_civil..motivos_baja on leg_mob_id=mob_id ";
                sql += "       where liq_til_id=1 and liq_periodo=@periodo ";
                dtPadron = db.GetDataTable(sql, db.GetParameter("periodo", liquidacion.Liquidacion.Periodo));
                foreach (DataRow drPadron in dtPadron.Rows)
                {
                    workSheet.Cells[renglon, 1].Value = drPadron["leg_dni"];
                    workSheet.Cells[renglon, 2].Value = drPadron["leg_apellido"];
                    workSheet.Cells[renglon, 3].Value = drPadron["leg_nombres"];
                    workSheet.Cells[renglon, 4].Value = drPadron["leg_nou"];
                    workSheet.Cells[renglon, 5].Value = drPadron["leg_iose"];
                    workSheet.Cells[renglon, 6].Value = drPadron["uni_codigo"];
                    workSheet.Cells[renglon, 7].Value = drPadron["uni_nombre"];
                    workSheet.Cells[renglon, 8].Value = drPadron["cat_abrev"];
                    workSheet.Cells[renglon, 9].Value = drPadron["mob_nombre"];
                    workSheet.Cells[renglon, 9].Value = drPadron["leg_fecha_nacimiento"];
                    renglon = renglon + 1;
                }
                return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Padron.xlsx");
            }
        }

        [ValidarPermisos]
        public IActionResult _BajarPadronRetirados(int Id)
        {
            BaseDataAccess db = new BaseDataAccess();
            var liquidacion = Context.DescuentosMensuales.Find(Id);
            string sql = "";
            sql += "select lei_dni,lei_apellido,lei_nombres,lei_fec_nac,cat_nombre,lei_concepto ";
            sql += "       from haberes..legajos_iaf ";
            sql += "            left outer join haberes..categorias on lei_cat_id=cat_id";
            sql += "       where lei_fec_baja is null ";
            var dtPadron = db.GetDataTable(sql, db.GetParameter("periodo", liquidacion.Liquidacion.Periodo));
            var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/Plantillas/PlantillaPadronRetirados20.xlsx"));
            int renglon = 2;
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                foreach (DataRow drPadron in dtPadron.Rows)
                {
                    workSheet.Cells[renglon, 1].Value = drPadron["lei_dni"];
                    workSheet.Cells[renglon, 2].Value = drPadron["lei_apellido"];
                    workSheet.Cells[renglon, 3].Value = drPadron["lei_nombres"];
                    workSheet.Cells[renglon, 4].Value = drPadron["lei_fec_nac"];
                    workSheet.Cells[renglon, 5].Value = drPadron["cat_nombre"];
                    workSheet.Cells[renglon, 6].Value = drPadron["lei_concepto"];
                    renglon = renglon + 1;
                }
                return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PadronRetirados.xlsx");
            }
        }

        [ValidarPermisos]
        public IActionResult _ReporteDependientes(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _DocumentoDependientes(int Id)
        {
            int liquidacionid = Context.DescuentosMensuales.Find(Id).Liquidacion.Id;
            int concentradoraid = Context.DescuentosMensuales.Find(Id).Entidad.Id;
            string parametros = "&liquidacionid=" + liquidacionid.ToString();
            parametros += "&concentradoraid=" + concentradoraid.ToString();
            return new FileContentResult(common.Reporting("EntidadesDependientesDescontado", parametros, "PDF", Context), "application/pdf");
        }
        public async Task<IActionResult> ProcesaIAF(IFormFile dbf, Personas persona, DescuentosMensuales liquidacion, int id)
        {
            if (dbf == null || dbf.Length == 0)
            {
                return RedirectToAction("index");
            }

            var path = "c:/temp/" + dbf.FileName;

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await dbf.CopyToAsync(stream);
            }
            var Renglones = Context.DescuentosMensualesRenglones.Where(x => x.Cabecera.Id == id);
            Context.DescuentosMensualesRenglones.RemoveRange(Renglones);
            Context.SaveChanges();
            var estadooficio = Context.EstadosPrestamos.Find(14);
            var estadodescontando = Context.EstadosPrestamos.Find(8);
            var estadodofinalizado = Context.EstadosPrestamos.Find(15);
            var coneccion = common.abreodbc("c:/temp");
            var tabla = common.leeodbc("select * from " + dbf.FileName, coneccion);
            var fila = 1;
            int errores = 0;
            int exito = 0;
            List<DescuentosMensualesRenglones> lista = new List<DescuentosMensualesRenglones>();
            foreach (DataRow renglon in tabla.Rows)
            {
                var prestamo = new Prestamos();
                var prestatario = new Personas();
                prestatario = Context.Personas.FirstOrDefault(x => x.NOU == Convert.ToInt32(renglon["nou"]));
                DescuentosMensualesRenglones Renglon = new DescuentosMensualesRenglones();
                var concepto = Context.ConceptosDescuentos.FirstOrDefault(x => x.Codigo == Convert.ToInt32(dbf.FileName.Replace('_', '0').Substring(4, 4)) && x.SubCodigo == renglon["subcod"].ToString());
                if (concepto == null)
                {
                    Renglon.Error = "Concepto Inexistente ";
                    Renglon.LineaError = fila;
                    Renglon.DNIError = "NOU " + renglon["nou"].ToString();
                    errores += 1;
                }
                else
                {
                    if (concepto.Codigo != liquidacion.Entidad.CodigoCGE)
                    {
                        Renglon.Error = "Concepto Incorrecto ";
                        Renglon.LineaError = fila;
                        Renglon.DNIError = "NOU " + renglon["nou"].ToString();
                        errores += 1;
                    }
                    else
                    {
                        Renglon.ConceptoDescuento = concepto;
                    }
                }
                if (Renglon.Error == null)
                {
                    if (prestatario != null)
                    {
                        prestamo = Context.Prestamos.FirstOrDefault(x => x.Persona.NOU == Convert.ToInt32(renglon["nou"].ToString()) && x.Entidad.CodigoCGE == concepto.Codigo && Convert.ToInt64(x.NumeroConvenioEntidad) == Convert.ToInt64(renglon["convenio"].ToString()) && x.Anulado == null);
                        if (prestamo == null && (persona.Entidad.ControlaConvenios == false || renglon["subcod"].ToString() == "A"))
                        {
                            prestamo = new Prestamos();
                            prestamo.FechaHora = DateTime.Now;
                            prestamo.LegajoId = prestatario.LegajoId;
                            prestamo.Persona = prestatario;
                            prestamo.Entidad = persona.Entidad;
                            prestamo.Saldo = Convert.ToDecimal(renglon["saldo"]);
                            prestamo.cuotasDescontadas = 0;
                            prestamo.MontoCuota = Convert.ToDecimal(renglon["cuota"]);
                            prestamo.EstadoActual = estadooficio;
                            prestamo.CuotasAprobadas = 0;
                            prestamo.FechaAprobado = DateTime.Now;
                            prestamo.NumeroConvenioEntidad = renglon["convenio"].ToString();
                            if (renglon["subcod"].ToString() == "A")
                            {
                                prestamo.Tipo = Context.TiposDescuentos.Find(2);
                            }
                            Context.Prestamos.Add(prestamo);
                        }
                        else
                        {
                            if (prestamo != null)
                            {
                                prestamo.Saldo = Convert.ToDecimal(renglon["saldo"]);
                                prestamo.cuotasDescontadas = 0;
                                if (prestamo.Saldo >= 0)
                                {
                                    prestamo.EstadoActual = estadodescontando;
                                }
                                else
                                {
                                    prestamo.EstadoActual = estadodofinalizado;
                                }
                                Context.Prestamos.Update(prestamo);
                            }
                        }
                        if (prestamo == null)
                        {
                            Renglon.Error = "Prestamo Inexistente ";
                            Renglon.LineaError = fila;
                            Renglon.DNIError = prestatario.DNI.ToString();
                            errores += 1;
                        }
                        else
                        {
                            Renglon.Prestamo = prestamo;
                        }
                        if (Renglon.Error == null)
                        {
                            exito = exito + 1;
                        }
                        Renglon.CuotasRestantes = 0;
                        Renglon.ImporteCuota = Convert.ToDecimal(renglon["cuota"]);
                        Renglon.SaldoRestante = Convert.ToDecimal(renglon["saldo"]);
                    }
                    else
                    {
                        Renglon.Error = "DNI Inexistente";
                        Renglon.LineaError = fila;
                        Renglon.DNIError = "NOU " + renglon["nou"].ToString();
                        errores += 1;
                    }
                }
                Renglon.Cabecera = liquidacion;
                lista.Add(Renglon);
                fila = fila + 1;
            }
            Context.DescuentosMensualesRenglones.AddRange(lista);
            liquidacion.FechaHoraSubida = DateTime.Now;
            liquidacion.UsuarioSubida = persona;
            Context.DescuentosMensuales.Update(liquidacion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, exito.ToString() + " Renglones Importados Con Exito. - " + errores.ToString() + " Renglones Importados Con Error.");
            common.cierraodbc(coneccion);
            System.IO.File.Delete(path);
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult _BajarDescuentosIOSFA(int Id)
        {
            var liquidacion = Context.DescuentosMensuales.Find(Id);
            liquidacion.FechaHoraBajada = DateTime.Now;
            Context.DescuentosMensuales.Update(liquidacion);
            Context.SaveChanges();
            Personas persona = _common.TraePersona();
            var descuentos = Context.DescuentosMensualesRenglones.Where(x => x.Cabecera.Id == Id && x.Error == null).OrderBy(x => x.ConceptoDescuento.Codigo).ThenBy(x => x.ConceptoDescuento.SubCodigo).ThenBy(x => x.Prestamo.Persona.Apellido).ThenBy(x => x.Prestamo.Persona.Nombres);
            if (descuentos.Count() == 0)
            {
                AddPageAlerts(PageAlertType.Error, "Sin Datos Para Descargar");
                return null;
            }
            MemoryStream ms = new MemoryStream();
            StreamWriter archivo = new StreamWriter(ms);
            var remunerativos = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == liquidacion.Liquidacion.Id && x.Concepto.Remunerativo == true && x.Concepto.Signo == 1);
            var brutos = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == liquidacion.Liquidacion.Id && x.Concepto.Signo == 1);
            foreach (var descuento in descuentos)
            {
                string linea = "";
                linea = descuento.Prestamo.Persona.TipoDocumento.CodigoIOSFA.ToString() + ";";
                linea += descuento.Prestamo.Persona.DNI.ToString() + ";";
                linea += descuento.Prestamo.Persona.Cuil.ToString() + ";";
                linea += descuento.Prestamo.Persona.Sexo.CodigoBNA + ";";
                linea += descuento.Prestamo.Persona.Apellido + ";";
                linea += descuento.Prestamo.Persona.Nombres + ";";
                linea += descuento.Prestamo.Persona.FechaNacimiento.ToString("yyyMMdd") + ";";
                linea += descuento.Prestamo.Persona.NOU.ToString() + ";";
                linea += descuento.Prestamo.Persona.Categoria.Nombre + ";";
                linea += descuento.Prestamo.Persona.Categoria.Escalafon.Tipo.CodigoIOSFA + ";";
                linea += descuento.Prestamo.Persona.FechaIngreso.ToString("yyyyMMdd") + ";";
                linea += Convert.ToDateTime(descuento.Cabecera.Liquidacion.FechaEmisionRecibo).ToString("yyyyMMdd") + ";";
                decimal remunerativo = remunerativos.Where(x => x.Persona.Persona.Id == descuento.Prestamo.Persona.Id).Sum(x => x.Importe);
                decimal bruto = brutos.Where(x => x.Persona.Persona.Id == descuento.Prestamo.Persona.Id).Sum(x => x.Importe);
                linea += remunerativo.ToString("000000000.00") + ";";
                linea += bruto.ToString("000000000.00") + ";";
                linea += descuento.Cabecera.Liquidacion.Tipo.Principal == true ? "300" : "310" + ";";
                linea += descuento.ImporteDescontado.ToString("000000000.00") + ";";
                linea += "6.00;";
                linea += descuento.Cabecera.Liquidacion.Periodo.ToString() + ";";
                linea += ";";
                archivo.WriteLine(linea);
                linea = descuento.Prestamo.Persona.TipoDocumento.CodigoIOSFA.ToString() + ";";
                linea += descuento.Prestamo.Persona.DNI.ToString() + ";";
                linea += descuento.Prestamo.Persona.Cuil.ToString() + ";";
                linea += descuento.Prestamo.Persona.Sexo.CodigoBNA + ";";
                linea += descuento.Prestamo.Persona.Apellido + ";";
                linea += descuento.Prestamo.Persona.Nombres + ";";
                linea += descuento.Prestamo.Persona.FechaNacimiento.ToString("yyyMMdd") + ";";
                linea += descuento.Prestamo.Persona.NOU.ToString() + ";";
                linea += descuento.Prestamo.Persona.Categoria.Nombre + ";";
                linea += descuento.Prestamo.Persona.Categoria.Escalafon.Tipo.CodigoIOSFA + ";";
                linea += descuento.Prestamo.Persona.FechaIngreso.ToString("yyyyMMdd") + ";";
                linea += Convert.ToDateTime(descuento.Cabecera.Liquidacion.FechaEmisionRecibo).ToString("yyyyMMdd") + ";";
                linea += remunerativo.ToString("000000000.00") + ";";
                linea += bruto.ToString("000000000.00") + ";";
                linea += descuento.Cabecera.Liquidacion.Tipo.Principal == true ? "320" : "330" + ";";
                decimal contribucion = bruto * Convert.ToDecimal(.08);
                linea += contribucion.ToString("000000000.00") + ";";
                linea += "8.00;";
                linea += descuento.Cabecera.Liquidacion.Periodo.ToString() + ";";
                linea += ";";
                archivo.WriteLine(linea);
            }
            archivo.Flush();
            return File(ms.ToArray(), "application/force-download", "IOSFA.txt");
        }
        public IActionResult _Excel(List<DAL.Models.CompruebaLegajosDTO> Lista)
        {
            var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/Plantillas/PlantillaBajasActivas20.xlsx"));
            int renglon = 2;
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                foreach (var persona in Lista)
                {
                    workSheet.Cells[renglon, 1].Value = persona.DNI;
                    workSheet.Cells[renglon, 2].Value = persona.Apellido;
                    workSheet.Cells[renglon, 3].Value = persona.Nombres;
                    workSheet.Cells[renglon, 4].Value = persona.Disponible;
                    renglon = renglon + 1;
                }
                return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "BajasActivas.xlsx");
            }
        }
        [ValidarPermisos]
        public IActionResult _ReporteDescontadoExtendido(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _DocumentoDescontadoExtendido(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            return new FileContentResult(common.Reporting("DescontadosExtendido", parametros, "PDF", Context), "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _BajaArchivoIAF(int Id)
        {
            var liquidacion = Context.DescuentosMensuales.Find(Id);
            liquidacion.FechaHoraBajada = DateTime.Now;
            Context.DescuentosMensuales.Update(liquidacion);
            Context.SaveChanges();
            Personas persona = _common.TraePersona();
            var descuentos = Context.DescuentosMensualesRenglones.Where(x => x.Cabecera.Id == Id && x.Error == null && x.Prestamo.Persona.BajaRetiro == null).OrderBy(x => x.ConceptoDescuento.Codigo).ThenBy(x => x.ConceptoDescuento.SubCodigo).ThenBy(x => x.Prestamo.Persona.Apellido).ThenBy(x => x.Prestamo.Persona.Nombres);
            if (descuentos.Count() == 0)
            {
                AddPageAlerts(PageAlertType.Error, "Sin Datos Para Descargar");
                return null;
            }
            MemoryStream ms = new MemoryStream();
            StreamWriter archivo = new StreamWriter(ms);
            foreach (var descuento in descuentos)
            {
                string linea = "";
                linea = descuento.Prestamo.Persona.TipoDocumento.CodigoIAF.ToString() + "00";
                linea += common.padl0(descuento.Prestamo.Persona.DNI.ToString(), 8) + "01A";
                linea += liquidacion.Entidad.CodigoCGE.ToString();
                linea += common.padl0d(descuento.ImporteCuota, 9, 2);
                linea += "000000000000000000";
                archivo.WriteLine(linea);
            }
            archivo.Flush();
            return File(ms.ToArray(), "application/force-download", "LOTE_IAF_" + liquidacion.Entidad.CodigoCGE.ToString() + ".TXT");
        }
        [ValidarPermisos]
        public ActionResult _GeneraSeguros(int id)
        {
            var liquidacion = Context.DescuentosMensuales.Find(id);
            Personas persona = _common.TraePersona();
            if (liquidacion.Entidad.Retirados == false)
            {
                ProcesaActividad(liquidacion, persona);
            }
            else
            {
                ProcesaRetirados(liquidacion, persona);
            }
            return PartialView();
        }
        [HttpPost]
        [ValidarPermisos]
        public ActionResult _GeneraSeguros(LiquidacionesMensuales liquidacion)
        {
            return RedirectToAction("index");
        }

        public void ProcesaActividad(DescuentosMensuales liquidacion, Personas persona)
        {
            List<DescuentosMensualesRenglones> lista = new List<DescuentosMensualesRenglones>();
            var conceptos = Context.Entidades.Where(x => x.Seguros == true && x.Retirados == false).OrderBy(x => x.CodigoCGE).ToList();
            var cabecera1 = Context.DescuentosMensuales.FirstOrDefault(x => x.Entidad.Id == conceptos[0].Id && x.Liquidacion.Id == liquidacion.Liquidacion.Id);
            var cabecera2 = Context.DescuentosMensuales.FirstOrDefault(x => x.Entidad.Id == conceptos[1].Id && x.Liquidacion.Id == liquidacion.Liquidacion.Id);
            var concepto1 = Context.ConceptosDescuentos.FirstOrDefault(x => x.Entidad.Id == conceptos[0].Id);
            var concepto2 = Context.ConceptosDescuentos.FirstOrDefault(x => x.Entidad.Id == conceptos[1].Id);
            var seguros1 = Context.PersonasSeguros.Where(x => x.Confirmado != null && (x.Baja == null || (x.Baja!=null && x.ProcesadaBaja!=null)) && x.ProcesadaBaja == null && x.Persona.TipoPersonal != "Retirado IAF" && (x.Persona.Baja == null || x.Persona.Baja > liquidacion.FechaHoraSubida));
            var escala = Context.TiposSegurosCabecera.OrderByDescending(x => x.Hasta).FirstOrDefault();
            var escalahaberes = Context.EscalasCabecera.OrderByDescending(x => x.Hasta).FirstOrDefault();
            var estado = Context.EstadosPrestamos.Find(8);
            var tipo = Context.TiposDescuentos.Find(2);
            var Renglones = Context.DescuentosMensualesRenglones.Where(x => x.Cabecera.Id == cabecera1.Id || x.Cabecera.Id == cabecera2.Id);
            Context.DescuentosMensualesRenglones.RemoveRange(Renglones);
            Context.SaveChanges();
            decimal importe1 = 0;
            decimal importe2 = 0;
            int cantidad1 = 0;
            int cantidad2 = 0;
            foreach (var seguro1 in seguros1)
            {
                if (seguro1.TipoSeguro != null)
                {
                    var valor = Context.TiposSegurosRenglones.FirstOrDefault(x => x.Cabecera.Id == escala.Id && x.Id == seguro1.TipoSeguro.Id);
                    var escalarenglon = Context.EscalasRenglones.FirstOrDefault(x => x.Cabecera.Id == escalahaberes.Id && x.Categoria.Id == valor.Categoria.Id);
                    decimal Prima = Convert.ToDecimal(valor.CantidadMeses * Convert.ToDouble(escalarenglon.Haber));
                    decimal Cuota = Convert.ToDecimal((((valor.CantidadMeses * Convert.ToDouble(escalarenglon.Haber)) / 1000) * valor.Coeficiente) * (seguro1.Conyuge == true ? 2 : 1));
                    var prestamo = Context.Prestamos.FirstOrDefault(x => x.Persona.Id == seguro1.Persona.Id && x.Entidad.Id == conceptos[0].Id);
                    if (prestamo == null)
                    {
                        Prestamos nuevo = new Prestamos();
                        nuevo.Persona = seguro1.Persona;
                        nuevo.Entidad = conceptos[0];
                        nuevo.EstadoActual = estado;
                        nuevo.FechaAprobado = seguro1.Alta;
                        nuevo.AprobadorEntidad = seguro1.ConfirmadoPersona;
                        nuevo.MontoCuota = Cuota;
                        nuevo.MontoAprobado = Prima;
                        nuevo.Tipo = tipo;
                        Context.Prestamos.Add(nuevo);
                        prestamo = nuevo;
                    }
                    DescuentosMensualesRenglones renglon = new DescuentosMensualesRenglones();
                    renglon.Cabecera = cabecera1;
                    renglon.ConceptoDescuento = concepto1;
                    renglon.ImporteCuota = Cuota;
                    renglon.Prestamo = prestamo;
                    lista.Add(renglon);
                    cantidad1 = cantidad1 + 1;
                    importe1 = importe1 + renglon.ImporteCuota;
                }
                if (seguro1.AmparoFamiliar == true)
                {
                    decimal Amparo = (seguro1.AmparoFamiliar == true ? escala.AmparoFamiliar : 0);
                    var prestamo = Context.Prestamos.FirstOrDefault(x => x.Persona.Id == seguro1.Persona.Id && x.Entidad.Id == conceptos[1].Id);
                    if (prestamo == null)
                    {
                        Prestamos nuevo = new Prestamos();
                        nuevo.Persona = seguro1.Persona;
                        nuevo.Entidad = conceptos[1];
                        nuevo.EstadoActual = estado;
                        nuevo.FechaAprobado = seguro1.Alta;
                        nuevo.AprobadorEntidad = seguro1.ConfirmadoPersona;
                        nuevo.MontoCuota = Amparo;
                        nuevo.MontoAprobado = 0;
                        nuevo.Tipo = tipo;
                        Context.Prestamos.Add(nuevo);
                        prestamo = nuevo;
                    }
                    DescuentosMensualesRenglones renglon = new DescuentosMensualesRenglones();
                    renglon.Cabecera = cabecera2;
                    renglon.ConceptoDescuento = concepto2;
                    renglon.ImporteCuota = Amparo;
                    renglon.Prestamo = prestamo;
                    lista.Add(renglon);
                    cantidad2 = cantidad2 + 1;
                    importe2 = importe2 + renglon.ImporteCuota;
                }
            }
            Context.DescuentosMensualesRenglones.AddRange(lista);
            cabecera1.FechaHoraSubida = DateTime.Now;
            cabecera1.UsuarioSubida = persona;
            Context.DescuentosMensuales.Update(cabecera1);
            cabecera2.FechaHoraSubida = DateTime.Now;
            cabecera2.UsuarioSubida = persona;
            Context.DescuentosMensuales.Update(cabecera2);
            Context.SaveChanges();
            ViewBag.Nombre1 = concepto1.Codigo.ToString() + " - " + concepto1.Nombre;
            ViewBag.Nombre2 = concepto2.Codigo.ToString() + " - " + concepto2.Nombre;
            ViewBag.Importe1 = importe1.ToString("c2");
            ViewBag.Importe2 = importe2.ToString("c2");
            ViewBag.Cantidad1 = cantidad1;
            ViewBag.Cantidad2 = cantidad2;
        }
        public void ProcesaRetirados(DescuentosMensuales liquidacion, Personas persona)
        {
            List<DescuentosMensualesRenglones> lista = new List<DescuentosMensualesRenglones>();
            var conceptos = Context.Entidades.Where(x => x.Seguros == true && x.Retirados == true).OrderBy(x => x.CodigoCGE).ToList();
            var cabecera1 = Context.DescuentosMensuales.FirstOrDefault(x => x.Entidad.Id == conceptos[0].Id && x.Liquidacion.Id == liquidacion.Liquidacion.Id);
            var cabecera2 = Context.DescuentosMensuales.FirstOrDefault(x => x.Entidad.Id == conceptos[1].Id && x.Liquidacion.Id == liquidacion.Liquidacion.Id);
            var concepto1 = Context.ConceptosDescuentos.FirstOrDefault(x => x.Entidad.Id == conceptos[0].Id);
            var concepto2 = Context.ConceptosDescuentos.FirstOrDefault(x => x.Entidad.Id == conceptos[1].Id);
            var seguros1 = Context.PersonasSeguros.Where(x => x.Confirmado != null && x.Baja == null && x.ProcesadaBaja == null && ((x.Persona.Baja != null && x.Persona.Baja < liquidacion.FechaHoraSubida) || x.Persona.TipoPersonal== "Retirado IAF"));
            var escala = Context.TiposSegurosCabecera.OrderByDescending(x => x.Hasta).FirstOrDefault();
            var escalahaberes = Context.EscalasCabecera.OrderByDescending(x => x.Hasta).FirstOrDefault();
            var estado = Context.EstadosPrestamos.Find(8);
            var tipo = Context.TiposDescuentos.Find(2);
            var Renglones = Context.DescuentosMensualesRenglones.Where(x => x.Cabecera.Id == cabecera1.Id || x.Cabecera.Id == cabecera2.Id);
            Context.DescuentosMensualesRenglones.RemoveRange(Renglones);
            Context.SaveChanges();
            decimal importe1 = 0;
            decimal importe2 = 0;
            int cantidad1 = 0;
            int cantidad2 = 0;
            foreach (var seguro1 in seguros1)
            {
                if (seguro1.TipoSeguro != null)
                {
                    var valor = Context.TiposSegurosRenglones.FirstOrDefault(x => x.Cabecera.Id == escala.Id && x.Id == seguro1.TipoSeguro.Id);
                    var escalarenglon = Context.EscalasRenglones.FirstOrDefault(x => x.Cabecera.Id == escalahaberes.Id && x.Categoria.Id == valor.Categoria.Id);
                    decimal Prima = Convert.ToDecimal(valor.CantidadMeses * Convert.ToDouble(escalarenglon.Haber));
                    decimal Cuota = Convert.ToDecimal((((valor.CantidadMeses * Convert.ToDouble(escalarenglon.Haber)) / 1000) * valor.Coeficiente) * (seguro1.Conyuge == true ? 2 : 1));
                    if (seguro1.Persona.FechaNacimiento!=null)
                    {
                        int edad = common.Edad(Convert.ToDateTime(seguro1.Persona.FechaNacimiento));
                        if (edad>=56 && edad<=64)
                        {
                            Cuota = Cuota * (valor.Porcentaje56 / 100);
                        }
                        else if (edad>=65 && edad<=69)
                        {
                            Cuota = Cuota * (valor.Porcentaje65 / 100);
                        }
                        else if (edad>=70 && edad<=79)
                        {
                            Cuota = Cuota * (valor.Porcentaje70 / 100);
                        }
                        else if (edad >= 80)
                        {
                            Cuota = Cuota * (valor.Porcentaje80 / 100);
                        }
                    }
                    var prestamo = Context.Prestamos.FirstOrDefault(x => x.Persona.Id == seguro1.Persona.Id && x.Entidad.Id == conceptos[0].Id);
                    if (prestamo == null)
                    {
                        Prestamos nuevo = new Prestamos();
                        nuevo.Persona = seguro1.Persona;
                        nuevo.Entidad = conceptos[0];
                        nuevo.EstadoActual = estado;
                        nuevo.FechaAprobado = seguro1.Alta;
                        nuevo.AprobadorEntidad = seguro1.ConfirmadoPersona;
                        nuevo.MontoCuota = Cuota;
                        nuevo.MontoAprobado = Prima;
                        nuevo.Tipo = tipo;
                        Context.Prestamos.Add(nuevo);
                        prestamo = nuevo;
                    }
                    DescuentosMensualesRenglones renglon = new DescuentosMensualesRenglones();
                    renglon.Cabecera = cabecera1;
                    renglon.ConceptoDescuento = concepto1;
                    renglon.ImporteCuota = Cuota;
                    renglon.Prestamo = prestamo;
                    lista.Add(renglon);
                    cantidad1 = cantidad1 + 1;
                    importe1 = importe1 + renglon.ImporteCuota;
                }
                if (seguro1.AmparoFamiliar == true)
                {
                    decimal Amparo = (seguro1.AmparoFamiliar == true ? escala.AmparoFamiliar : 0);
                    var prestamo = Context.Prestamos.FirstOrDefault(x => x.Persona.Id == seguro1.Persona.Id && x.Entidad.Id == conceptos[1].Id);
                    if (prestamo == null)
                    {
                        Prestamos nuevo = new Prestamos();
                        nuevo.Persona = seguro1.Persona;
                        nuevo.Entidad = conceptos[1];
                        nuevo.EstadoActual = estado;
                        nuevo.FechaAprobado = seguro1.Alta;
                        nuevo.AprobadorEntidad = seguro1.ConfirmadoPersona;
                        nuevo.MontoCuota = Amparo;
                        nuevo.MontoAprobado = 0;
                        nuevo.Tipo = tipo;
                        Context.Prestamos.Add(nuevo);
                        prestamo = nuevo;
                    }
                    DescuentosMensualesRenglones renglon = new DescuentosMensualesRenglones();
                    renglon.Cabecera = cabecera2;
                    renglon.ConceptoDescuento = concepto2;
                    renglon.ImporteCuota = Amparo;
                    renglon.Prestamo = prestamo;
                    lista.Add(renglon);
                    cantidad2 = cantidad2 + 1;
                    importe2 = importe2 + renglon.ImporteCuota;
                }
            }
            Context.DescuentosMensualesRenglones.AddRange(lista);
            cabecera1.FechaHoraSubida = DateTime.Now;
            cabecera1.UsuarioSubida = persona;
            Context.DescuentosMensuales.Update(cabecera1);
            cabecera2.FechaHoraSubida = DateTime.Now;
            cabecera2.UsuarioSubida = persona;
            Context.DescuentosMensuales.Update(cabecera2);
            Context.SaveChanges();
            ViewBag.Nombre1 = concepto1.Codigo.ToString() + " - " + concepto1.Nombre;
            ViewBag.Nombre2 = concepto2.Codigo.ToString() + " - " + concepto2.Nombre;
            ViewBag.Importe1 = importe1.ToString("c2");
            ViewBag.Importe2 = importe2.ToString("c2");
            ViewBag.Cantidad1 = cantidad1;
            ViewBag.Cantidad2 = cantidad2;
        }
        [ValidarPermisos]
        public IActionResult _BajarPadronUnidades(int Id)
        {
            BaseDataAccess db = new BaseDataAccess();
            var liquidacion = Context.DescuentosMensuales.Find(Id);
            string sql = "";
            sql += "select distinct a.uni_codigo,a.uni_abrev,a.uni_nombre,a.uni_domicilio,a.uni_localidad,a.uni_telefono,a.uni_fax,a.uni_email,a.uni_codigo_postal,prv_nombre,b.uni_codigo as dep_codigo ";
            sql += "       from haberes..unidades as a  ";
            sql += "            inner join haberes..liquidaciones_personal on a.uni_id=lip_uni_id ";
            sql += "            inner join haberes..liquidaciones on lip_liq_id=liq_id ";
            sql += "            inner join haberes..provincias on a.uni_prv_id=prv_id ";
            sql += "            left outer join haberes..unidades as b on a.uni_dep_uni_id=b.uni_id ";
            sql += "       where liq_til_id=1 and liq_periodo=@periodo ";
            sql += "       order by b.uni_codigo,a.uni_codigo ";
            var dtPadron = db.GetDataTable(sql, db.GetParameter("periodo", liquidacion.Liquidacion.Periodo));
            var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/Plantillas/PlantillaPadronUnidades.xlsx"));
            int renglon = 2;
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                foreach (DataRow drPadron in dtPadron.Rows)
                {
                    workSheet.Cells[renglon, 1].Value = drPadron["dep_codigo"];
                    workSheet.Cells[renglon, 2].Value = drPadron["uni_codigo"];
                    workSheet.Cells[renglon, 3].Value = drPadron["uni_abrev"];
                    workSheet.Cells[renglon, 4].Value = drPadron["uni_nombre"];
                    workSheet.Cells[renglon, 5].Value = drPadron["uni_domicilio"];
                    workSheet.Cells[renglon, 6].Value = drPadron["uni_localidad"];
                    workSheet.Cells[renglon, 7].Value = drPadron["uni_telefono"];
                    workSheet.Cells[renglon, 8].Value = drPadron["uni_fax"];
                    workSheet.Cells[renglon, 9].Value = drPadron["uni_email"];
                    workSheet.Cells[renglon, 10].Value = drPadron["uni_codigo_postal"];
                    workSheet.Cells[renglon, 11].Value = drPadron["prv_nombre"];
                    renglon = renglon + 1;
                }
                return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PadronUnidades.xlsx");
            }
        }
        public IActionResult _BajarPadron(int Id)
        {
            BaseDataAccess db = new BaseDataAccess();
            var liquidacion = Context.DescuentosMensuales.Find(Id);
            var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/Plantillas/PlantillaPadron20.xlsx"));
            var vigentes = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Liquidacion.Id).OrderBy(x => x.Persona.Apellido).ThenBy(x=>x.Persona.Nombres);
            var bajas = Context.Personas.Where(x => x.NOU>0 && x.FechaAltaProvisoria==null && x.Baja != null && Convert.ToDateTime(x.Baja).AddDays(360) > DateTime.Today && Context.LiquidacionesPersonas.Count(z => z.Persona.DNI == x.DNI && z.Liquidacion.Id == liquidacion.Liquidacion.Id) == 0);
            int renglon = 2;
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                foreach (var vigente in vigentes)
                {
                    workSheet.Cells[renglon, 1].Value = vigente.Persona.DNI;
                    workSheet.Cells[renglon, 2].Value = vigente.Persona.Apellido;
                    workSheet.Cells[renglon, 3].Value = vigente.Persona.Nombres;
                    workSheet.Cells[renglon, 4].Value = vigente.Persona.NOU;
                    workSheet.Cells[renglon, 5].Value = vigente.Persona.NumeroAfiliado;
                    workSheet.Cells[renglon, 6].Value =vigente.Unidad.Codigo;
                    workSheet.Cells[renglon, 7].Value = vigente.Unidad.Nombre;
                    workSheet.Cells[renglon, 8].Value = vigente.Categoria.Abreviatura;
                    if (vigente.Persona.TipoBaja!=null)
                    {
                        workSheet.Cells[renglon, 9].Value = vigente.Persona.TipoBaja.Nombre;
                    }
                    workSheet.Cells[renglon, 10].Value = vigente.Persona.FechaNacimiento;
                    if (vigente.Persona.Baja != null)
                    {
                        workSheet.Cells[renglon, 11].Value = vigente.Persona.Baja;
                    }
                    if (vigente.Persona.BajaReal != null)
                    {
                        workSheet.Cells[renglon, 12].Value = vigente.Persona.BajaReal;
                    }
                    renglon = renglon + 1;
                }
                foreach (var baja in bajas)
                {
                    workSheet.Cells[renglon, 1].Value = baja.DNI;
                    workSheet.Cells[renglon, 2].Value = baja.Apellido;
                    workSheet.Cells[renglon, 3].Value = baja.Nombres;
                    workSheet.Cells[renglon, 4].Value = baja.NOU;
                    workSheet.Cells[renglon, 5].Value = baja.NumeroAfiliado;
                    workSheet.Cells[renglon, 6].Value = baja.Unidad.Codigo;
                    workSheet.Cells[renglon, 7].Value = baja.Unidad.Nombre;
                    workSheet.Cells[renglon, 8].Value = baja.Categoria.Abreviatura;
                    if (baja.TipoBaja != null)
                    {
                        workSheet.Cells[renglon, 9].Value = baja.TipoBaja.Nombre;
                    }
                    workSheet.Cells[renglon, 10].Value = baja.FechaNacimiento;
                    if (baja.Baja != null)
                    {
                        workSheet.Cells[renglon, 11].Value = baja.Baja;
                    }
                    if (baja.BajaReal != null)
                    {
                        workSheet.Cells[renglon, 12].Value = baja.BajaReal;
                    }
                    renglon = renglon + 1;
                }
                return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Padron.xlsx");
            }
        }

    }
}