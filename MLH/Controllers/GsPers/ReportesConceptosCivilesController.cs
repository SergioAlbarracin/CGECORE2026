using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System;
using DAL.Security;
using System.IO;
using Microsoft.EntityFrameworkCore.Internal;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using System.Text.Encodings.Web;
using OfficeOpenXml;

namespace MicPersonas20.Controllers
{
    public class ReportesConceptosCivilesController : BaseController
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<User> _userManager;
        public ReportesConceptosCivilesController(MicPersonas20Context context, SignInManager<User> signInManager, UserManager<User> userManager, IHttpContextAccessor httpContextAccessor) : base(context, signInManager)
        {
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var persona = _common.TraePersona();
            if (Request.Cookies["UnidadId"] == null)
            {
                Response.Cookies.Append("UnidadId", "0");
                ViewBag.EscalafonId = 0;
                ViewBag.EscalafonNombre = "Todas";
            }
            else
            {
                if (Request.Cookies["UnidadId"] == "0")
                {
                    ViewBag.UnidadId = 0;
                    ViewBag.UnidadNombre = "Todas";
                }
                else
                {
                    var unidad = Context.Unidades.Find(Convert.ToInt32(Request.Cookies["UnidadId"]));
                    ViewBag.UnidadId = unidad.Id;
                    ViewBag.UnidadNombre = unidad.Codigo.ToString() + " - " + unidad.Abreviatura;
                }
            }
            if (Request.Cookies["LiquidacionId"] == null)
            {
                Response.Cookies.Append("LiquidacionId", "0");
                ViewBag.LiquidacionId = 0;
                ViewBag.LiquidacionNombre = "Seleccione Liquidacion";
            }
            else
            {
                var liquidacion = Context.LiquidacionesMensuales.Find(Convert.ToInt32(Request.Cookies["LiquidacionId"]));
                ViewBag.LiquidacionId = liquidacion.Id;
                ViewBag.LiquidacionNombre = liquidacion.Nombre;
            }

            if (Request.Cookies["MontoDesde"] == null)
            {
                Response.Cookies.Append("MontoDesde", "0");
            }
            if (Request.Cookies["MontoHasta"] == null)
            {
                Response.Cookies.Append("MontoHasta", "999999999");
            }
            if (Request.Cookies["CategoriaId"] == null)
            {
                Response.Cookies.Append("CategoriaId", "0");
                ViewBag.CategoriaId = 0;
                ViewBag.CategoriaNombre = "Todas";
            }
            else
            {
                if (Request.Cookies["CategoriaId"] == "0")
                {
                    ViewBag.CategoriaId = 0;
                    ViewBag.CategoriaNombre = "Todos";
                }
                else
                {
                    var categoria = Context.Categorias.Find(Convert.ToInt32(Request.Cookies["CategoriaId"]));
                    ViewBag.CategoriaId = categoria.Id;
                    ViewBag.CategoriaNombre = categoria.CodigoCGE.ToString()+" - "+categoria.Nombre;
                }
            }
            if (Request.Cookies["EscalafonId"] == null)
            {
                Response.Cookies.Append("EscalafonId", "0");
                ViewBag.EscalafonId = 0;
                ViewBag.EscalafonNombre = "Todos";
            }
            else
            {
                if (Request.Cookies["EscalafonId"] == "0")
                {
                    ViewBag.EscalafonId = 0;
                    ViewBag.EscalafonNombre = "Todos";
                }
                else
                {
                    ViewBag.EscalafonId = Request.Cookies["EscalafonId"];
                    ViewBag.EscalafonNombre = TraeEscalafon(Convert.ToInt32(Request.Cookies["EscalafonId"]));
                }
            }
            if (Request.Cookies["ConceptoCodigo"] == null)
            {
                Response.Cookies.Append("ConceptoCodigo", "0");
                ViewBag.ConceptoId = 0;
                ViewBag.ConceptoNombre = "Todos";
            }
            else
            {
                if (Convert.ToInt32(Request.Cookies["ConceptoCodigo"]) <=0)
                {
                    ViewBag.ConceptoCodigo = 0;
                    ViewBag.ConceptoNombre = "Todos";
                }
                else
                {
                    var concepto = Context.ConceptosHaberes.FirstOrDefault(x=>x.Codigo==Convert.ToInt32(Request.Cookies["ConceptoCodigo"]));
                    ViewBag.ConceptoCodigo = concepto.Id;
                    ViewBag.ConceptoNombre = concepto.Codigo.ToString()+" - "+concepto.Nombre;
                }
            }
            if (Request.Cookies["SubCodigo"] == null)
            {
                Response.Cookies.Append("SubCodigo", "Todos");
                ViewBag.Subcodigo = "Todos";
                ViewBag.SubcodigoNombre = "Todos";
            }
            else
            {
                if (Request.Cookies["SubCodigo"] == "Todos")
                {
                    ViewBag.Subcodigo = 0;
                    ViewBag.SubCodigoNombre = "Todos";
                }
                else
                {
                    ViewBag.Subcodigo = Request.Cookies["SubCodigo"].ToString();
                    ViewBag.SubcodigoNombre = Request.Cookies["SubCodigo"].ToString();
                }
            }
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.OrderByDescending(x=>x.Periodo).Where(x => x.FechaPublicacionULH != null || persona.EsAdministrador==true || (persona.Perfil.NivelEjercito==true)).OrderByDescending(x => x.Periodo).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Unidades = Context.Unidades.Where(x=>x.Codigo!=null).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString() + " - " + g.Abreviatura, Value = g.Id.ToString() });
            ViewBag.Conceptos = Context.ConceptosHaberes.Where(x => (x.Haber==true || x.Debe==true) ).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo.ToString(), Value = g.Codigo.ToString() }).Distinct();
            ViewBag.Subcodigos = Context.ConceptosHaberes.Where(x => (x.Haber == true || x.Debe == true)).OrderBy(x => x.SubCodigo).Select(g => new SelectListItem() { Text = g.SubCodigo, Value = g.SubCodigo }).Distinct();
            ViewBag.Categorias = Context.Categorias.Where(x => x.LiquidaHaberes == true && (x.Escalafon.Civil==true || x.Escalafon.Docente==true)).OrderBy(x => x.CodigoCGE).Select(g => new SelectListItem() { Text = g.CodigoCGE.ToString()+ " - " +g.CodigoCGE.ToString()+" - "+ g.Nombre, Value = g.Id.ToString() });
            return View();
        }

        public string TraeEscalafon(int EscalafonId)
        {
            switch (EscalafonId)
            {
                case 3:
                    return "Docentes";
                case 4:
                    return "Civiles";
            }
            return "Todos";
        }
        [ValidarPermisos]
        public IActionResult ReporteConceptosDataTable(int LiquidacionId,int CategoriaId,int EscalafonId,int ConceptoCodigo,string SubCodigo,int UnidadId,decimal MontoDesde,decimal MontoHasta)
        {
            Response.Cookies.Append("LiquidacionId", LiquidacionId.ToString());
            Response.Cookies.Append("UnidadId", UnidadId.ToString());
            Response.Cookies.Append("ConceptoCodigo", ConceptoCodigo.ToString());
            Response.Cookies.Append("SubCodigo", SubCodigo==null?"":SubCodigo.ToString());
            Response.Cookies.Append("CategoriaId", CategoriaId.ToString());
            Response.Cookies.Append("EscalafonId", EscalafonId.ToString());
            Response.Cookies.Append("MontoDesde", MontoDesde.ToString());
            Response.Cookies.Append("MontoHasta", MontoHasta.ToString());
            if (MontoHasta==0)
            {
                MontoHasta = 999999999;
            }
            var liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
            var persona = _common.TraePersona();
            if (ConceptoCodigo==-1)
            {
                var ConceptosLiquidados = Context.LiquidacionesPersonas
                        .Where(x => x.Liquidacion.Id == LiquidacionId
                                    && (CategoriaId == 0 || x.Persona.Categoria.Id == CategoriaId)
                                    && (UnidadId == 0 || x.Persona.Unidad.Id == UnidadId)
                                    && ((EscalafonId == 0 && (x.Persona.Categoria.Escalafon.Civil==true || x.Persona.Categoria.Escalafon.Docente==true)) ||  (EscalafonId == 3 && x.Persona.Categoria.Escalafon.Docente == true) || (EscalafonId == 4 && x.Persona.Categoria.Escalafon.Civil == true) )
                                    && (x.Bruto >= MontoDesde && x.Bruto <= MontoHasta))
                        .OrderBy(x => x.Categoria.CodigoCGE).ThenBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres)
                        .Select(x => new ReporteConceptosDTO { NOU = x.Persona.NOU.ToString(), Apellido = x.Persona.Apellido, Categoria = x.Categoria.CodigoCGE.ToString() + " - " + x.Categoria.Abreviatura, Unidad = x.Unidad.Codigo.ToString() + " - " + x.Unidad.Abreviatura, DNI = x.Persona.DNI.ToString(), Id = x.Id, Nombres = x.Persona.Nombres, Codigo = 0, Importe = x.Bruto, NombreConcepto = "Bruto", SubCodigo = "" });
                return DataTable(ConceptosLiquidados);
            }
            else if (ConceptoCodigo == -2)
            {
                var ConceptosLiquidados = Context.LiquidacionesPersonas
                        .Where(x => x.Liquidacion.Id == LiquidacionId
                                    && (CategoriaId == 0 || x.Persona.Categoria.Id == CategoriaId)
                                    && (UnidadId == 0 || x.Persona.Unidad.Id == UnidadId)
                                    && ((EscalafonId == 0 && (x.Persona.Categoria.Escalafon.Civil == true || x.Persona.Categoria.Escalafon.Docente == true)) || (EscalafonId == 3 && x.Persona.Categoria.Escalafon.Docente == true) || (EscalafonId == 4 && x.Persona.Categoria.Escalafon.Civil == true))
                                    && (x.Descuentos >= MontoDesde && x.Descuentos <= MontoHasta))
                        .OrderBy(x => x.Categoria.CodigoCGE).ThenBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres)
                        .Select(x => new ReporteConceptosDTO { NOU = x.Persona.NOU.ToString(), Apellido = x.Persona.Apellido, Categoria = x.Categoria.CodigoCGE.ToString() + " - " + x.Categoria.Abreviatura, Unidad = x.Unidad.Codigo.ToString() + " - " + x.Unidad.Abreviatura, DNI = x.Persona.DNI.ToString(), Id = x.Id, Nombres = x.Persona.Nombres, Codigo = 0, Importe = x.Descuentos, NombreConcepto = "Descuentos", SubCodigo = "" });
                return DataTable(ConceptosLiquidados);
            }
            else if (ConceptoCodigo == -3)
            {
                var ConceptosLiquidados = Context.LiquidacionesPersonas
                        .Where(x => x.Liquidacion.Id == LiquidacionId
                                    && (CategoriaId == 0 || x.Persona.Categoria.Id == CategoriaId)
                                    && (UnidadId == 0 || x.Persona.Unidad.Id == UnidadId)
                                    && ((EscalafonId == 0 && (x.Persona.Categoria.Escalafon.Civil == true || x.Persona.Categoria.Escalafon.Docente == true)) || (EscalafonId == 3 && x.Persona.Categoria.Escalafon.Docente == true) || (EscalafonId == 4 && x.Persona.Categoria.Escalafon.Civil == true))
                                    && (x.Neto >= MontoDesde && x.Neto <= MontoHasta))
                        .OrderBy(x => x.Categoria.CodigoCGE).ThenBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres)
                        .Select(x => new ReporteConceptosDTO { NOU = x.Persona.NOU.ToString(), Apellido = x.Persona.Apellido, Categoria = x.Categoria.CodigoCGE.ToString() + " - " + x.Categoria.Abreviatura, Unidad = x.Unidad.Codigo.ToString() + " - " + x.Unidad.Abreviatura, DNI = x.Persona.DNI.ToString(), Id = x.Id, Nombres = x.Persona.Nombres, Codigo = 0, Importe = x.Neto, NombreConcepto = "Neto", SubCodigo = "" });
                return DataTable(ConceptosLiquidados);
            }
            else
            {
                var ConceptosLiquidados = Context.LiquidacionesRenglones
                        .Where(x => x.Liquidacion.Id == LiquidacionId
                                    && (x.Concepto.Debe == true || x.Concepto.Haber == true)
                                    && (CategoriaId == 0 || x.Persona.Categoria.Id == CategoriaId)
                                    && (UnidadId == 0 || x.Persona.Unidad.Id == UnidadId)
                                    && ((EscalafonId == 0 && (x.Persona.Categoria.Escalafon.Civil == true || x.Persona.Categoria.Escalafon.Docente == true)) || (EscalafonId == 3 && x.Persona.Categoria.Escalafon.Docente == true) || (EscalafonId == 4 && x.Persona.Categoria.Escalafon.Civil == true))
                                    && (x.Importe >= MontoDesde && x.Importe <= MontoHasta)
                                    && (ConceptoCodigo == 0 || x.Concepto.Codigo == ConceptoCodigo)
                                    && (SubCodigo == "Todos" || x.Concepto.SubCodigo == SubCodigo)
                                    && x.NoPresupuestario == false)
                        .OrderBy(x => x.Persona.Categoria.CodigoCGE).ThenBy(x => x.Persona.Persona.Apellido).ThenBy(x => x.Persona.Persona.Nombres)
                        .Select(x => new ReporteConceptosDTO { NOU = x.Persona.Persona.NOU.ToString(), Apellido = x.Persona.Persona.Apellido, Categoria = x.Persona.Categoria.CodigoCGE.ToString() + " - " + x.Persona.Categoria.Abreviatura, Unidad = x.Persona.Unidad.Codigo.ToString() + " - " + x.Persona.Unidad.Abreviatura, DNI = x.Persona.Persona.DNI.ToString(), Id = x.Id, Nombres = x.Persona.Persona.Nombres, Codigo = x.Concepto.Codigo, Importe = x.Importe, NombreConcepto = x.Concepto.Nombre, SubCodigo = x.Concepto.SubCodigo });
                return DataTable(ConceptosLiquidados);
            }
        }
        [ValidarPermisos]
        public ActionResult _DescargaExcel(int LiquidacionId, int CategoriaId, int EscalafonId, int ConceptoCodigo, string SubCodigo, int UnidadId, decimal MontoDesde, decimal MontoHasta)
        {
            LiquidacionId = Convert.ToInt32( Request.Cookies["LiquidacionId"]);
            CategoriaId = Convert.ToInt32(Request.Cookies["CategoriaId"]);
            EscalafonId = Convert.ToInt32(Request.Cookies["EscalafonId"]);
            ConceptoCodigo = Convert.ToInt32(Request.Cookies["ConceptoCodigo"]);
            SubCodigo=Request.Cookies["SubCodigo"]==null?"":Request.Cookies["Subcodigo"].ToString();
            UnidadId = Convert.ToInt32(Request.Cookies["UnidadId"]);
            MontoDesde = Convert.ToInt32(Request.Cookies["MontoDesde"]);
            MontoHasta = Convert.ToInt32(Request.Cookies["MontoHasta"]);
            if (MontoHasta == 0)
            {
                MontoHasta = 999999999;
            }
            var liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
            var persona = _common.TraePersona();
            if (ConceptoCodigo == -1)
            {
                var ConceptosLiquidados = Context.LiquidacionesPersonas
                        .Where(x => x.Liquidacion.Id == LiquidacionId
                                    && (CategoriaId == 0 || x.Persona.Categoria.Id == CategoriaId)
                                    && (UnidadId == 0 || x.Persona.Unidad.Id == UnidadId)
                                    && (EscalafonId == 0 || (EscalafonId == 1 && x.Persona.Categoria.Oficial == true) || (EscalafonId == 2 && x.Persona.Categoria.Suboficial == true) || (EscalafonId == 3 && x.Persona.Categoria.Escalafon.Docente == true) || (EscalafonId == 4 && x.Persona.Categoria.Escalafon.Civil == true) || (EscalafonId == 5 && x.Persona.Categoria.Clero == true) || (EscalafonId == 6 && x.Persona.Categoria.Soldado == true) || (EscalafonId == 7 && x.Persona.Categoria.Cadete == true) || (EscalafonId == 8 && x.Persona.Categoria.Aspirante == true))
                                    && (x.Bruto >= MontoDesde && x.Bruto <= MontoHasta))
                        .OrderBy(x => x.Categoria.CodigoCGE).ThenBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres)
                        .Select(x => new ReporteConceptosDTO { NOU = x.Persona.NOU.ToString(), Apellido = x.Persona.Apellido, Categoria = x.Categoria.CodigoCGE.ToString() + " - " + x.Categoria.Abreviatura, Unidad = x.Unidad.Codigo.ToString() + " - " + x.Unidad.Abreviatura, DNI = x.Persona.DNI.ToString(), Id = x.Id, Nombres = x.Persona.Nombres, Codigo = 0, Importe = x.Bruto, NombreConcepto = "Bruto", SubCodigo = "" });
                var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/Plantillas/PlantillaReporteConceptos.xlsx"));
                int renglon = 2;
                using (var package = new ExcelPackage(memoryStream))
                {
                    var workSheet = package.Workbook.Worksheets[1];
                    foreach (var concepto in ConceptosLiquidados)
                    {
                        workSheet.Cells[renglon, 1].Value = concepto.DNI;
                        workSheet.Cells[renglon, 2].Value = concepto.NOU;
                        workSheet.Cells[renglon, 3].Value = concepto.Unidad.Trim();
                        workSheet.Cells[renglon, 4].Value = concepto.Categoria.Trim();
                        workSheet.Cells[renglon, 5].Value = concepto.Apellido.Trim();
                        workSheet.Cells[renglon, 6].Value = concepto.Nombres.Trim();
                        workSheet.Cells[renglon, 7].Value = concepto.Codigo;
                        workSheet.Cells[renglon, 8].Value = concepto.SubCodigo.Trim();
                        workSheet.Cells[renglon, 9].Value = concepto.NombreConcepto.Trim();
                        workSheet.Cells[renglon, 10].Value = concepto.Importe;
                        renglon = renglon + 1;
                    }
                    return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ReportexConcepto.xlsx");
                }
            }
            else if (ConceptoCodigo == -2)
            {
                var ConceptosLiquidados = Context.LiquidacionesPersonas
                        .Where(x => x.Liquidacion.Id == LiquidacionId
                                    && (CategoriaId == 0 || x.Persona.Categoria.Id == CategoriaId)
                                    && (UnidadId == 0 || x.Persona.Unidad.Id == UnidadId)
                                    && (EscalafonId == 0 || (EscalafonId == 1 && x.Persona.Categoria.Oficial == true) || (EscalafonId == 2 && x.Persona.Categoria.Suboficial == true) || (EscalafonId == 3 && x.Persona.Categoria.Escalafon.Docente == true) || (EscalafonId == 4 && x.Persona.Categoria.Escalafon.Civil == true) || (EscalafonId == 5 && x.Persona.Categoria.Clero == true) || (EscalafonId == 6 && x.Persona.Categoria.Soldado == true) || (EscalafonId == 7 && x.Persona.Categoria.Cadete == true) || (EscalafonId == 8 && x.Persona.Categoria.Aspirante == true))
                                    && (x.Descuentos >= MontoDesde && x.Descuentos <= MontoHasta))
                        .OrderBy(x => x.Categoria.CodigoCGE).ThenBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres)
                        .Select(x => new ReporteConceptosDTO { NOU = x.Persona.NOU.ToString(), Apellido = x.Persona.Apellido, Categoria = x.Categoria.CodigoCGE.ToString() + " - " + x.Categoria.Abreviatura, Unidad = x.Unidad.Codigo.ToString() + " - " + x.Unidad.Abreviatura, DNI = x.Persona.DNI.ToString(), Id = x.Id, Nombres = x.Persona.Nombres, Codigo = 0, Importe = x.Descuentos, NombreConcepto = "Descuentos", SubCodigo = "" });
                var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/Plantillas/PlantillaReporteConceptos.xlsx"));
                int renglon = 2;
                using (var package = new ExcelPackage(memoryStream))
                {
                    var workSheet = package.Workbook.Worksheets[1];
                    foreach (var concepto in ConceptosLiquidados)
                    {
                        workSheet.Cells[renglon, 1].Value = concepto.DNI;
                        workSheet.Cells[renglon, 2].Value = concepto.NOU;
                        workSheet.Cells[renglon, 3].Value = concepto.Unidad.Trim();
                        workSheet.Cells[renglon, 4].Value = concepto.Categoria.Trim();
                        workSheet.Cells[renglon, 5].Value = concepto.Apellido.Trim();
                        workSheet.Cells[renglon, 6].Value = concepto.Nombres.Trim();
                        workSheet.Cells[renglon, 7].Value = concepto.Codigo;
                        workSheet.Cells[renglon, 8].Value = concepto.SubCodigo.Trim();
                        workSheet.Cells[renglon, 9].Value = concepto.NombreConcepto.Trim();
                        workSheet.Cells[renglon, 10].Value = concepto.Importe;
                        renglon = renglon + 1;
                    }
                    return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ReportexConcepto.xlsx");
                }
            }
            else if (ConceptoCodigo == -3)
            {
                var ConceptosLiquidados = Context.LiquidacionesPersonas
                        .Where(x => x.Liquidacion.Id == LiquidacionId
                                    && (CategoriaId == 0 || x.Persona.Categoria.Id == CategoriaId)
                                    && (UnidadId == 0 || x.Persona.Unidad.Id == UnidadId)
                                    && (EscalafonId == 0 || (EscalafonId == 1 && x.Persona.Categoria.Oficial == true) || (EscalafonId == 2 && x.Persona.Categoria.Suboficial == true) || (EscalafonId == 3 && x.Persona.Categoria.Escalafon.Docente == true) || (EscalafonId == 4 && x.Persona.Categoria.Escalafon.Civil == true) || (EscalafonId == 5 && x.Persona.Categoria.Clero == true) || (EscalafonId == 6 && x.Persona.Categoria.Soldado == true) || (EscalafonId == 7 && x.Persona.Categoria.Cadete == true) || (EscalafonId == 8 && x.Persona.Categoria.Aspirante == true))
                                    && (x.Neto >= MontoDesde && x.Neto <= MontoHasta))
                        .OrderBy(x => x.Categoria.CodigoCGE).ThenBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres)
                        .Select(x => new ReporteConceptosDTO { NOU = x.Persona.NOU.ToString(), Apellido = x.Persona.Apellido, Categoria = x.Categoria.CodigoCGE.ToString() + " - " + x.Categoria.Abreviatura, Unidad = x.Unidad.Codigo.ToString() + " - " + x.Unidad.Abreviatura, DNI = x.Persona.DNI.ToString(), Id = x.Id, Nombres = x.Persona.Nombres, Codigo = 0, Importe = x.Neto, NombreConcepto = "Neto", SubCodigo = "" });
                var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/Plantillas/PlantillaReporteConceptos.xlsx"));
                int renglon = 2;
                using (var package = new ExcelPackage(memoryStream))
                {
                    var workSheet = package.Workbook.Worksheets[1];
                    foreach (var concepto in ConceptosLiquidados)
                    {
                        workSheet.Cells[renglon, 1].Value = concepto.DNI;
                        workSheet.Cells[renglon, 2].Value = concepto.NOU;
                        if (concepto.Unidad==null)
                        {
                            workSheet.Cells[renglon, 3].Value = "UNIDAD INCORRECTA REVISAR";
                        }
                        else
                        {
                            workSheet.Cells[renglon, 3].Value = concepto.Unidad.Trim();
                        }
                        if (concepto.Categoria==null)
                        {
                            workSheet.Cells[renglon, 3].Value = "CATEGORIA INCORRECTA REVISAR";
                        }
                        else
                        {
                            workSheet.Cells[renglon, 4].Value = concepto.Categoria.Trim();
                        }
                        workSheet.Cells[renglon, 5].Value = concepto.Apellido.Trim();
                        workSheet.Cells[renglon, 6].Value = concepto.Nombres.Trim();
                        workSheet.Cells[renglon, 7].Value = concepto.Codigo;
                        if (concepto.SubCodigo == null)
                        {
                            workSheet.Cells[renglon, 8].Value = "";
                        }
                        else
                        {
                            workSheet.Cells[renglon, 8].Value = concepto.SubCodigo.Trim();
                        }
                        workSheet.Cells[renglon, 9].Value = concepto.NombreConcepto.Trim();
                        workSheet.Cells[renglon, 10].Value = concepto.Importe;
                        renglon = renglon + 1;
                    }
                    return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ReportexConcepto.xlsx");
                }
            }
            else
            {
                var ConceptosLiquidados = Context.LiquidacionesRenglones
                        .Where(x => x.Liquidacion.Id == LiquidacionId
                                    && (x.Concepto.Debe == true || x.Concepto.Haber == true)
                                    && (CategoriaId == 0 || x.Persona.Categoria.Id == CategoriaId)
                                    && (UnidadId == 0 || x.Persona.Unidad.Id == UnidadId)
                                    && (EscalafonId == 0 || (EscalafonId == 1 && x.Persona.Categoria.Oficial == true) || (EscalafonId == 2 && x.Persona.Categoria.Suboficial == true) || (EscalafonId == 3 && x.Persona.Categoria.Escalafon.Docente == true) || (EscalafonId == 4 && x.Persona.Categoria.Escalafon.Civil == true) || (EscalafonId == 5 && x.Persona.Categoria.Clero == true) || (EscalafonId == 6 && x.Persona.Categoria.Soldado == true) || (EscalafonId == 7 && x.Persona.Categoria.Cadete == true) || (EscalafonId == 8 && x.Persona.Categoria.Aspirante == true))
                                    && (x.Importe >= MontoDesde && x.Importe <= MontoHasta)
                                    && (ConceptoCodigo == 0 || x.Concepto.Codigo == ConceptoCodigo)
                                    && (SubCodigo == "Todos" || x.Concepto.SubCodigo == SubCodigo)
                                    && x.NoPresupuestario == false)
                        .OrderBy(x => x.Persona.Categoria.CodigoCGE).ThenBy(x => x.Persona.Persona.Apellido).ThenBy(x => x.Persona.Persona.Nombres)
                        .Select(x => new ReporteConceptosDTO { NOU = x.Persona.Persona.NOU.ToString(), Apellido = x.Persona.Persona.Apellido, Categoria = x.Persona.Categoria.CodigoCGE.ToString() + " - " + x.Persona.Categoria.Abreviatura, Unidad = x.Persona.Unidad.Codigo.ToString() + " - " + x.Persona.Unidad.Abreviatura, DNI = x.Persona.Persona.DNI.ToString(), Id = x.Id, Nombres = x.Persona.Persona.Nombres, Codigo = x.Concepto.Codigo, Importe = x.Importe, NombreConcepto = x.Concepto.Nombre, SubCodigo = x.Concepto.SubCodigo });
                var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/Plantillas/PlantillaReporteConceptos.xlsx"));
                int renglon = 2;
                using (var package = new ExcelPackage(memoryStream))
                {
                    var workSheet = package.Workbook.Worksheets[1];
                    foreach (var concepto in ConceptosLiquidados)
                    {
                        workSheet.Cells[renglon, 1].Value = concepto.DNI;
                        workSheet.Cells[renglon, 2].Value = concepto.NOU;
                        if (concepto.Unidad == null)
                        {
                            workSheet.Cells[renglon, 3].Value = "UNIDAD INCORRECTA REVISAR";
                        }
                        else
                        {
                            workSheet.Cells[renglon, 3].Value = concepto.Unidad.Trim();
                        }
                        if (concepto.Categoria == null)
                        {
                            workSheet.Cells[renglon, 3].Value = "CATEGORIA INCORRECTA REVISAR";
                        }
                        else
                        {
                            workSheet.Cells[renglon, 4].Value = concepto.Categoria.Trim();
                        }
                        workSheet.Cells[renglon, 5].Value = concepto.Apellido.Trim();
                        workSheet.Cells[renglon, 6].Value = concepto.Nombres.Trim();
                        workSheet.Cells[renglon, 7].Value = concepto.Codigo;
                        if (concepto.SubCodigo==null)
                        {
                            workSheet.Cells[renglon, 8].Value = "";
                        }
                        else
                        {
                            workSheet.Cells[renglon, 8].Value = concepto.SubCodigo.Trim();
                        }
                        workSheet.Cells[renglon, 9].Value = concepto.NombreConcepto.Trim();
                        workSheet.Cells[renglon, 10].Value = concepto.Importe;
                        renglon = renglon + 1;
                    }
                    return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ReportexConcepto.xlsx");
                }
            }
        }
        [ValidarPermisos]
        public ActionResult _VerReporte(int LiquidacionId, int CategoriaId, int EscalafonId, int ConceptoId, int UnidadId, decimal MontoDesde, decimal MontoHasta)
        {
            ViewBag.liquidacionId = LiquidacionId;
            ViewBag.EscalafonId = EscalafonId;
            ViewBag.CategoriaId = CategoriaId;
            ViewBag.ConceptoId = ConceptoId;
            ViewBag.UnidadId = UnidadId;
            ViewBag.MontoDesde = MontoDesde;
            ViewBag.MontoHasta = MontoHasta;
            var recibo = new ReciboHaberes();
            return PartialView(recibo);
        }
        [ValidarPermisos]
        public ActionResult _TraeReporte(int LiquidacionId, int CategoriaId, int EscalafonId, int ConceptoId, int UnidadId, decimal MontoDesde, decimal MontoHasta)
        {
            byte[] Recibo ;
            string parametros = "";
            var recibo = new ReciboHaberes();
            parametros = "&LiquidacionId=" + LiquidacionId.ToString();
            parametros += "&CategoriaId=" + CategoriaId.ToString();
            parametros += "&EscalafonId="+EscalafonId.ToString();
            parametros += "&UnidadId="+UnidadId.ToString();
            parametros += "&ConceptoId="+ConceptoId.ToString();
            parametros += "&MontoDesde=" + MontoDesde.ToString();
            parametros += "&MontoHasta=" + MontoHasta.ToString();
            Recibo = common.Reporting("ReportexConceptos", parametros, "PDF", Context);
            return new FileContentResult(Recibo, "application/pdf");
        }
    }
}