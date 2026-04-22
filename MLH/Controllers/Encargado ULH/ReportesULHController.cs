using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.IO;
using Microsoft.AspNetCore.Identity;
using System;
using MicPersonas20.Services;
using System.Collections.Generic;
using OfficeOpenXml;
using Microsoft.SqlServer.Management.XEvent;

namespace MicPersonas20.Controllers
{
    public class ReportesULHController : BaseController
    {
        ApiIntranetEA api = new ApiIntranetEA();
        public ReportesULHController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index(int LiquidacionId)
        {
            var persona = _common.TraePersona();
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.Where(x => x.Tipo.SAC==true || x.Tipo.Principal==true || persona.EsAdministrador == true).OrderByDescending(x => x.Periodo).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            if(LiquidacionId==0)
            {
                LiquidacionId = Context.LiquidacionesMensuales.Where(x => x.FechaPublicacionULH != null || persona.EsAdministrador == true).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.FechaPublicacionDGAF != null).Id;
            }
            ViewBag.LiquidacionId = LiquidacionId;
            ViewBag.EsAdministrador = _common.TraePersona().EsAdministrador;
            return View();
        }

        [ValidarPermisos]
        public IActionResult AnexosDataTable(int liquidacionId)
        {
            var liquidacion=Context.LiquidacionesMensuales.FirstOrDefault(x => x.Id == liquidacionId);
            var anexos = Context.AnexosDGAF.Where(x=> x.ULH==true && (x.IndependienteLiquidacion==true || liquidacion.FechaPublicacionULH!=null)).OrderBy(x => x.Orden).Select(x => new AnexosDGAFDTO { Id=x.Id,Nombre=x.Nombre,Administrador= _common.TraePersona().EsAdministrador.ToString(), Orden=x.Orden });
            return DataTable(anexos);
        }

        [ValidarPermisos]
        public IActionResult _VerAnexo(int liquidacionid,int anexoid)
        {
            ViewBag.LiquidacionId=liquidacionid;
            ViewBag.AnexoId = anexoid;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeAnexo(int liquidacionid,int anexoid)
        {
            byte[] anexo = null;
            string parametros = "&liquidacionid=" + liquidacionid.ToString() + "&ulhid=" + ((_common.TraePersona().Perfil.NivelEjercito == true || _common.TraePersona().EsAdministrador==true) ? "0" : _common.TraePersona().Unidad.ULH.Id.ToString());
            switch (anexoid)
            {
                case 40:
                    {
                        anexo = common.Reporting("ImportesLiquidados", parametros, "PDF", Context);
                        break;
                    }
                case 41:
                    {
                        anexo = common.Reporting("ResumenEfectivo", parametros, "PDF", Context);
                        break;
                    }
                case 42:
                    {
                        anexo = common.Reporting("ResumenConceptos", parametros, "PDF", Context);
                        break;
                    }
                case 74:
                    {
                        anexo = common.Reporting("ZonasPorGrado", parametros, "PDF", Context);
                        break;
                    }
                case 75:
                    {
                        anexo = common.Reporting("TotalesTMCAntiguedad", parametros, "PDF", Context);
                        break;
                    }
                case 79:
                    {
                        anexo = common.Reporting("Soldados28Anos", parametros, "PDF", Context);
                        break;
                    }
                case 80:
                    {
                        anexo = common.Reporting("ListadoDependencias", parametros, "PDF", Context);
                        break;
                    }
                case 81:
                    {
                        anexo = common.Reporting("ResumenConceptosDescuento", parametros, "PDF", Context);
                        break;
                    }
                case 88:
                    {
                        anexo = common.Reporting("AntiguedadesPersonalCivilDocente", parametros, "PDF", Context);
                        break;
                    }
                case 97:
                    {
                        anexo = common.Reporting("AltasProvisorias", parametros, "PDF", Context);
                        break;
                    }
                case 98:
                    {
                        anexo = common.Reporting("Quiebras", parametros, "PDF", Context);
                        break;
                    }
                case 99:
                    {
                        anexo = common.Reporting("SituacionPersonal", parametros, "PDF", Context);
                        break;
                    }
            }
            return new FileContentResult(anexo, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _DescargaExcel(int liquidacionid, int anexoid)
        {
            byte[] anexo = null;
            var anexonombre = Context.AnexosDGAF.Find(anexoid);
            string parametros = "&liquidacionid=" + liquidacionid.ToString() + "&ulhid=" + ((_common.TraePersona().Perfil.NivelEjercito == true || _common.TraePersona().EsAdministrador == true) ? "0" : _common.TraePersona().Unidad.ULH.Id.ToString());

            switch (anexoid)
            {
                case 40:
                    {
                        anexo = common.Reporting("ImportesLiquidados", parametros, "EXCELOPENXML", Context);
                        break;
                    }
                case 41:
                    {
                        anexo = common.Reporting("EfectivoPorUnidad", parametros, "EXCELOPENXML", Context);
                        break;
                    }
                case 42:
                    {
                        anexo = common.Reporting("ResumenConceptos", parametros, "EXCELOPENXML", Context);
                        break;
                    }
                case 74:
                    {
                        anexo = common.Reporting("ZonasPorGrado", parametros, "EXCELOPENXML", Context);
                        break;
                    }
                case 75:
                    {
                        anexo = common.Reporting("TotalesTMCAntiguedad", parametros, "EXCELOPENXML", Context);
                        break;
                    }
                case 79:
                    {
                        anexo = common.Reporting("Soldados28Anos", parametros, "EXCELOPENXML", Context);
                        break;
                    }
                case 80:
                    {
                        anexo = common.Reporting("ListadoDependencias", parametros, "EXCELOPENXML", Context);
                        break;
                    }
                case 81:
                    {
                        anexo = common.Reporting("ResumenConceptosDescuento", parametros, "EXCELOPENXML", Context);
                        break;
                    }
                case 88:
                    {
                        anexo = common.Reporting("AntiguedadesPersonalCivilDocente", parametros, "EXCELOPENXML", Context);
                        break;
                    }
                case 96:
                    {
                        return GeneraReporteSeguros(liquidacionid);
                    }
                case 97:
                    {
                        anexo = common.Reporting("AltasProvisorias", parametros, "EXCELOPENXML", Context);
                        break;
                    }
                case 98:
                    {
                        anexo = common.Reporting("Quiebras", parametros, "EXCELOPENXML", Context);
                        break;
                    }
                case 99:
                    {
                        anexo = common.Reporting("SituacionPersonal", parametros, "EXCELOPENXML", Context);
                        break;
                    }
            }
            return File(anexo, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",anexonombre.Nombre+".XLSX");
        }
        [ValidarPermisos]
        public Microsoft.AspNetCore.Mvc.FileContentResult GeneraReporteSeguros(int LiquidacionId)
        {
            var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/Plantillas/PlantillaReportesSeguros.xlsx"));
            var codigo85 = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == LiquidacionId && x.Concepto.Codigo == 85);
            var liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int renglon = 2;
                foreach (var persona in codigo85)
                {
                    workSheet.Cells[renglon, 1].Value = "DNI";
                    workSheet.Cells[renglon, 2].Value = persona.Persona.Persona.DNI;
                    workSheet.Cells[renglon, 3].Value = persona.Persona.Persona.Apellido;
                    workSheet.Cells[renglon, 4].Value = persona.Persona.Persona.Nombres;
                    workSheet.Cells[renglon, 5].Value = Convert.ToDateTime(persona.Persona.Persona.FechaNacimiento).ToString("dd/MM/yyyy");
                    if (persona.Persona.Persona.Sexo == null)
                        workSheet.Cells[renglon, 6].Value = "";
                    else
                        workSheet.Cells[renglon, 6].Value = persona.Persona.Persona.Sexo.Nombre;
                    if (persona.Persona.Persona.EstadoCivil == null)
                        workSheet.Cells[renglon, 7].Value = "";
                    else
                        workSheet.Cells[renglon, 7].Value = persona.Persona.Persona.EstadoCivil.Nombre;
                    workSheet.Cells[renglon, 8].Value = Convert.ToDateTime(persona.Persona.Persona.FechaIngreso).ToString("dd/MM/yyyy");
                    renglon = renglon + 1;
                }
                return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlanillaSeguros.xlsx");
            }
        }
        [ValidarPermisos]
        public IActionResult _DescargaPDF(int liquidacionid, int anexoid)
        {
            byte[] anexo = null;
            string parametros = "&liquidacionid=" + liquidacionid.ToString() + "&ulhid=" + ((_common.TraePersona().Perfil.NivelEjercito == true || _common.TraePersona().EsAdministrador == true) ? "0" : _common.TraePersona().Unidad.ULH.Id.ToString());
            var anexonombre = Context.AnexosDGAF.Find(anexoid);
            switch (anexoid)
            {
                case 40:
                    {
                        anexo = common.Reporting("ImportesLiquidados", parametros, "PDF", Context);
                        break;
                    }
                case 41:
                    {
                        anexo = common.Reporting("EfectivoPorUnidad", parametros, "PDF", Context);
                        break;
                    }
                case 42:
                    {
                        anexo = common.Reporting("ResumenConceptos", parametros, "PDF", Context);
                        break;
                    }
                case 74:
                    {
                        anexo = common.Reporting("ZonasPorGrado", parametros, "PDF", Context);
                        break;
                    }
                case 75:
                    {
                        anexo = common.Reporting("TotalesTMCAntiguedad", parametros, "PDF", Context);
                        break;
                    }
                case 79:
                    {
                        anexo = common.Reporting("Soldados28Anos", parametros, "PDF", Context);
                        break;
                    }
                case 80:
                    {
                        anexo = common.Reporting("ListadoDependencias", parametros, "PDF", Context);
                        break;
                    }
                case 81:
                    {
                        anexo = common.Reporting("ResumenConceptosDescuento", parametros, "PDF", Context);
                        break;
                    }
                case 97:
                    {
                        anexo = common.Reporting("AltasProvisorias", parametros, "PDF", Context);
                        break;
                    }
                case 98:
                    {
                        anexo = common.Reporting("Quiebras", parametros, "PDF", Context);
                        break;
                    }
                case 99:
                    {
                        anexo = common.Reporting("SituacionPersonal", parametros, "PDF", Context);
                        break;
                    }
            }
            return File(anexo, "application/pdf", anexonombre.Nombre + ".PDF");
        }

    }
}