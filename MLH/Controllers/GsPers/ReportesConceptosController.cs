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
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using System.Data;
using System.Collections.Generic;

namespace MicPersonas20.Controllers
{
    public class ReportesConceptosController : BaseController
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<User> _userManager;
        public ReportesConceptosController(MicPersonas20Context context, SignInManager<User> signInManager, UserManager<User> userManager, IHttpContextAccessor httpContextAccessor) : base(context, signInManager)
        {
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var persona = _common.TraePersona();
            if (Request.Cookies["UnidadId"] == null)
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
            ViewBag.Categorias = Context.Categorias.Where(x => x.LiquidaHaberes == true).OrderBy(x => x.CodigoCGE).Select(g => new SelectListItem() { Text = g.CodigoCGE.ToString()+ " - " + g.Nombre, Value = g.Id.ToString() });
            return View();
        }

        public string TraeEscalafon(int EscalafonId)
        {
            switch (EscalafonId)
            {
                case 1:
                    return "Oficiales";
                case 2:
                    return "Suboficiales";
                case 3:
                    return "Docentes";
                case 4:
                    return "Civiles";
                case 5:
                    return "Clero";
                case 6:
                    return "Soldados";
                case 7:
                    return "Cadetes";
                case 8:
                    return "Aspirantes";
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
                MontoHasta = 9999990999;
            }
            var liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
            var persona = _common.TraePersona();
            int conid = 0;
            if ((persona.Perfil.VerConId == true || Request.Cookies["IngresaComo"] == "SI"))
            {
                conid = 1;
            }
            BaseDataAccess db = new BaseDataAccess();
            string sqlstr = "";
            sqlstr = sqlstr + " select * from ( ";
            sqlstr = sqlstr + " select case when @codigo<0 then null else pc.desdeorigen end as desdeorigen,case when @codigo<0 then null else pc.hastaorigen end as hastaorigen,pe.dni,pe.nou,pe.apellido,pe.nombres,ca.codigocge as codigocategoria,ca.abreviatura as categoria,un.codigo as codigounidad,un.abreviatura as unidad,case when @codigo=-1 then '0' else case when @codigo=-2 then '0' else case when @codigo=-3 then '0' else case when c2.codigo is null then str(co.codigo) else str(c2.codigo) end end end end as codigo,case when @codigo=-1 then '' else case when @codigo=-2 then '' else case when @codigo=-3 then '' else case when c2.subcodigo is null then co.subcodigo else c2.subcodigo end end end end as subcodigo,sum(lr.importe*case when co.signo=1 or (co.signo=4 and @codigo not in (-2)) then 1 else -1 end) as importe,case when @codigo=-1 then 'Bruto' else case when @codigo=-2 then 'Descuentos' else case when @codigo=-3 then 'Neto' else case when c2.codigo is null then co.nombre else c2.nombre end end end end as nombreconcepto  ";
            sqlstr = sqlstr + "	from micpersonas20..personas pe ";
            sqlstr = sqlstr + "		inner join micpersonas20..liquidacionespersonas lp on pe.id=lp.personaid ";
            sqlstr = sqlstr + "		inner join micpersonas20..categorias ca on lp.CategoriaId=ca.id ";
            sqlstr = sqlstr + "		inner join MicPersonas20..unidades un on lp.UnidadId=un.id ";
            sqlstr = sqlstr + "		inner join MicPersonas20..LiquidacionesRenglones lr on lp.id=lr.personaid ";
            sqlstr = sqlstr + "		inner join MicPersonas20..ConceptosHaberes co on lr.ConceptoId=co.id ";
            sqlstr = sqlstr + "		inner join MicPersonas20..escalafones es on ca.escalafonid=es.id ";
            sqlstr = sqlstr + "		left outer join MicPersonas20..conceptoshaberes c2 on co.DependeDeId=c2.id ";
            sqlstr = sqlstr + "		left outer join micpersonas20..personasconceptos pc on lr.personaconcetoid=pc.id ";
            sqlstr = sqlstr + "		where lp.liquidacionid=@liquidacionid and (un.id=@unidadid or @unidadid=0) and (CA.id=@categoriaid or @categoriaid=0) ";
            sqlstr = sqlstr + "			and (((co.codigo=@codigo or co.signo=4 and c2.codigo=@codigo) and (co.signo<3 or (co.signo=4 and @conid=1)) and @codigo>0) or ((co.haber=1 or (co.signo=4 and @conid=1)) and @codigo=-1) or ((co.debe=1 or (co.signo=4 and @conid=1)) and @codigo=-2) or ((co.debe=1 or co.haber=1) and @codigo=-3) or ((co.debe=1 or co.haber=1) and @codigo=0)) ";
            sqlstr = sqlstr + "			and (co.subcodigo=@subcodigo or @subcodigo='Todos') ";
            sqlstr = sqlstr + "			and (@escalafon=0 or (ca.oficial=1 and @escalafon=1) or (ca.suboficial=1 and @escalafon=2) or (es.docente=1 and @escalafon=3) or (es.civil=1 and @escalafon=4) or (ca.clero=1 and @escalafon=5) or (ca.soldado=1 and @escalafon=6) or (ca.cadete=1 and @escalafon=7) or (ca.aspirante=1 or @escalafon=8)) ";
            sqlstr = sqlstr + "		group by case when @codigo<0 then null else pc.hastaorigen end, case when @codigo<0 then null else pc.desdeorigen end,pe.dni,pe.nou,ca.codigocge,ca.abreviatura,un.codigo,un.abreviatura,case when @codigo=-1 then '0' else case when @codigo=-2 then '0' else case when @codigo=-3 then '0' else case when c2.codigo is null then str(co.codigo) else str(c2.codigo) end end end end,case when @codigo=-1 then '' else case when @codigo=-2 then '' else case when @codigo=-3 then '' else case when c2.subcodigo is null then co.subcodigo else c2.subcodigo end end end end,pe.apellido,pe.nombres,case when @codigo=-1 then 'Bruto' else case when @codigo=-2 then 'Descuentos' else case when @codigo=-3 then 'Neto' else case when c2.codigo is null then co.nombre else c2.nombre end end end end ";
            sqlstr = sqlstr + "	) as x where (importe between @montodesde and @montohasta and @codigo<0) or (@codigo>=0 and abs(importe) between @montodesde and @montohasta) ";
            sqlstr = sqlstr + "		order by categoria,apellido,nombres ";
            DataTable dtConceptos = db.GetDataTable(sqlstr, db.GetParameter("liquidacionid",LiquidacionId,"codigo", ConceptoCodigo,"subcodigo",SubCodigo,"escalafon",EscalafonId,"unidadid",UnidadId,"categoriaid",CategoriaId,"montodesde",MontoDesde,"montohasta",MontoHasta,"conid",conid));

            List<ReporteConceptosDTO> ConceptosLiquidados=new List<ReporteConceptosDTO>();
            foreach (DataRow dr in dtConceptos.Rows)
            {
                ReporteConceptosDTO reporteConceptosDTO = new ReporteConceptosDTO();
                reporteConceptosDTO.DNI = dr["dni"].ToString();
                reporteConceptosDTO.NOU = dr["nou"].ToString();
                reporteConceptosDTO.Apellido = dr["apellido"].ToString();
                reporteConceptosDTO.Nombres = dr["nombres"].ToString();
                reporteConceptosDTO.Categoria = dr["categoria"].ToString();
                reporteConceptosDTO.Unidad = dr["unidad"].ToString();
                reporteConceptosDTO.Codigo =Convert.ToInt32(dr["codigo"]);
                reporteConceptosDTO.SubCodigo = dr["subcodigo"].ToString();
                reporteConceptosDTO.Importe = Convert.ToDecimal(dr["importe"]);
                reporteConceptosDTO.NombreConcepto = dr["nombreconcepto"].ToString();
                if (dr["desdeorigen"] != DBNull.Value && dr["desdeorigen"] != null)
                {
                    reporteConceptosDTO.DesdeOrigen = dr["desdeorigen"].ToString();
                }
                if (dr["hastaorigen"] != DBNull.Value && dr["hastaorigen"] != null)
                {
                    reporteConceptosDTO.HastaOrigen = dr["hastaorigen"].ToString();
                }
                reporteConceptosDTO.Id = 0;
                ConceptosLiquidados.Add(reporteConceptosDTO);
            }
            return DataTable(ConceptosLiquidados.AsQueryable());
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
            int conid = 0;
            if ((persona.Perfil.VerConId == true || Request.Cookies["IngresaComo"] == "SI"))
            {
                conid = 1;
            }
            BaseDataAccess db = new BaseDataAccess();
            string sqlstr = "";
            sqlstr = sqlstr + " select * from ( ";
            sqlstr = sqlstr + " select case when @codigo<0 then null else pc.desdeorigen end as desdeorigen,case when @codigo<0 then null else pc.hastaorigen end as hastaorigen,pe.dni,pe.nou,pe.apellido,pe.nombres,ca.codigocge as codigocategoria,ca.abreviatura as categoria,un.codigo as codigounidad,un.abreviatura as unidad,case when @codigo=-1 then '0' else case when @codigo=-2 then '0' else case when @codigo=-3 then '0' else case when c2.codigo is null then str(co.codigo) else str(c2.codigo) end end end end as codigo,case when @codigo=-1 then '' else case when @codigo=-2 then '' else case when @codigo=-3 then '' else case when c2.subcodigo is null then co.subcodigo else c2.subcodigo end end end end as subcodigo,sum(lr.importe*case when co.signo=1 or (co.signo=4 and @codigo not in (-2)) then 1 else -1 end) as importe,case when @codigo=-1 then 'Bruto' else case when @codigo=-2 then 'Descuentos' else case when @codigo=-3 then 'Neto' else case when c2.codigo is null then co.nombre else c2.nombre end end end end as nombreconcepto  ";
            sqlstr = sqlstr + "	from micpersonas20..personas pe ";
            sqlstr = sqlstr + "		inner join micpersonas20..liquidacionespersonas lp on pe.id=lp.personaid ";
            sqlstr = sqlstr + "		inner join micpersonas20..categorias ca on lp.CategoriaId=ca.id ";
            sqlstr = sqlstr + "		inner join MicPersonas20..unidades un on lp.UnidadId=un.id ";
            sqlstr = sqlstr + "		inner join MicPersonas20..LiquidacionesRenglones lr on lp.id=lr.personaid ";
            sqlstr = sqlstr + "		inner join MicPersonas20..ConceptosHaberes co on lr.ConceptoId=co.id ";
            sqlstr = sqlstr + "		inner join MicPersonas20..escalafones es on ca.escalafonid=es.id ";
            sqlstr = sqlstr + "		left outer join MicPersonas20..conceptoshaberes c2 on co.DependeDeId=c2.id ";
            sqlstr = sqlstr + "		left outer join micpersonas20..personasconceptos pc on lr.personaconcetoid=pc.id ";
            sqlstr = sqlstr + "		where lp.liquidacionid=@liquidacionid and (un.id=@unidadid or @unidadid=0) and (CA.id=@categoriaid or @categoriaid=0) ";
            sqlstr = sqlstr + "			and (((co.codigo=@codigo or co.signo=4 and c2.codigo=@codigo) and (co.signo<3 or (co.signo=4 and @conid=1)) and @codigo>0) or ((co.haber=1 or (co.signo=4 and @conid=1)) and @codigo=-1) or ((co.debe=1 or (co.signo=4 and @conid=1)) and @codigo=-2) or ((co.debe=1 or co.haber=1) and @codigo=-3) or ((co.debe=1 or co.haber=1) and @codigo=0)) ";
            sqlstr = sqlstr + "			and (co.subcodigo=@subcodigo or @subcodigo='Todos') ";
            sqlstr = sqlstr + "			and (@escalafon=0 or (ca.oficial=1 and @escalafon=1) or (ca.suboficial=1 and @escalafon=2) or (es.docente=1 and @escalafon=3) or (es.civil=1 and @escalafon=4) or (ca.clero=1 and @escalafon=5) or (ca.soldado=1 and @escalafon=6) or (ca.cadete=1 and @escalafon=7) or (ca.aspirante=1 or @escalafon=8)) ";
            sqlstr = sqlstr + "		group by case when @codigo<0 then null else pc.hastaorigen end, case when @codigo<0 then null else pc.desdeorigen end,pe.dni,pe.nou,ca.codigocge,ca.abreviatura,un.codigo,un.abreviatura,case when @codigo=-1 then '0' else case when @codigo=-2 then '0' else case when @codigo=-3 then '0' else case when c2.codigo is null then str(co.codigo) else str(c2.codigo) end end end end,case when @codigo=-1 then '' else case when @codigo=-2 then '' else case when @codigo=-3 then '' else case when c2.subcodigo is null then co.subcodigo else c2.subcodigo end end end end,pe.apellido,pe.nombres,case when @codigo=-1 then 'Bruto' else case when @codigo=-2 then 'Descuentos' else case when @codigo=-3 then 'Neto' else case when c2.codigo is null then co.nombre else c2.nombre end end end end ";
            sqlstr = sqlstr + "	) as x where (importe between @montodesde and @montohasta and @codigo<0) or (@codigo>=0 and abs(importe) between @montodesde and @montohasta) ";
            sqlstr = sqlstr + "		order by categoria,apellido,nombres ";
            DataTable dtConceptos = db.GetDataTable(sqlstr, db.GetParameter("liquidacionid", LiquidacionId, "codigo", ConceptoCodigo, "subcodigo", SubCodigo, "escalafon", EscalafonId, "unidadid", UnidadId, "categoriaid", CategoriaId, "montodesde", MontoDesde, "montohasta", MontoHasta, "conid", conid));
            var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/Plantillas/PlantillaReporteConceptos.xlsx"));
                int renglon = 2;
                using (var package = new ExcelPackage(memoryStream))
                {
                    var workSheet = package.Workbook.Worksheets[1];
                    foreach (DataRow concepto in dtConceptos.Rows)
                    {
                        workSheet.Cells[renglon, 1].Value = concepto["dni"].ToString();
                        workSheet.Cells[renglon, 2].Value = concepto["nou"].ToString();
                        workSheet.Cells[renglon, 3].Value = concepto["unidad"].ToString();
                        workSheet.Cells[renglon, 4].Value = concepto["categoria"].ToString();
                        workSheet.Cells[renglon, 5].Value = concepto["apellido"].ToString();
                        workSheet.Cells[renglon, 6].Value = concepto["nombres"].ToString();
                        workSheet.Cells[renglon, 7].Value = concepto["codigo"].ToString();
                        workSheet.Cells[renglon, 8].Value = concepto["subcodigo"].ToString();
                        workSheet.Cells[renglon, 9].Value = concepto["nombreconcepto"].ToString();
                        workSheet.Cells[renglon, 10].Value = Convert.ToDecimal(concepto["importe"]);
                       if (concepto["desdeorigen"] != DBNull.Value && concepto["desdeorigen"] != null)
                        {
                            workSheet.Cells[renglon, 11].Value = Convert.ToDateTime(concepto["desdeorigen"]);
                    }
                    if (concepto["hastaorigen"] != DBNull.Value && concepto["hastaorigen"] != null)
                        {
                            workSheet.Cells[renglon, 12].Value = Convert.ToDateTime(concepto["hastaorigen"]);
                        }
                        renglon = renglon + 1;
                    }
                    return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ReportexConcepto.xlsx");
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