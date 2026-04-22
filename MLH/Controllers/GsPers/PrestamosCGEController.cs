using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class PrestamosCGEController : BaseController
    {
        public PrestamosCGEController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var persona = _common.TraePersona();
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.OrderByDescending(x=>x.FechaCierreSubida).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return View();
        }
        [ValidarPermisos]
        public IActionResult PrestamosCGEDataTable(int liquidacionId)
        {
            var persona = _common.TraePersona();
            var entidades = Context.DescuentosMensuales.Where(x => x.Liquidacion.Id==liquidacionId).OrderBy(x => x.Entidad.Nombre).Select(x => new PrestamosCGEDTO { EntidadId=x.Entidad.Id,Entidad=x.Entidad.Nombre,Estado=x.Estado(),EstadoId=x.EstadoId(),LiquidacionId=x.Liquidacion.Id,Registros=x.CantidadRegistros,Solicitado=x.MontoSubido,Id=x.Id,FechaAprobacion = x.FechaHoraAprobacion == null ? "" : Convert.ToDateTime(x.FechaHoraAprobacion).ToString("dd/MM/yyyy"),UsuarioAprobacion=x.UsuarioAprobacion == null ? "" : x.UsuarioAprobacion.Apellido+", "+x.UsuarioAprobacion.Nombres,FechaHoraSubida=x.FechaHoraSubida == null ? "" : Convert.ToDateTime(x.FechaHoraSubida).ToString("dd/MM/yyyy"),UsuarioSubida=x.UsuarioSubida == null ? "" : x.UsuarioSubida.Apellido+", "+x.UsuarioSubida.Nombres,CodigoEntidad=x.Entidad.CodigoCGE,Admin=persona.EsAdministrador }).OrderBy(x=>x.EstadoId).ThenBy(x=>x.CodigoEntidad);
            return DataTable(entidades);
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
            var descuento = Context.DescuentosMensuales.Find(Id);
            if (descuento.Entidad.BBMM == true || descuento.Entidad.Casino == true || descuento.Entidad.CentrosRecreativos==true)
            {
                return new FileContentResult(common.Reporting("ResumenSolicitudDescuentosCasinos", parametros, "PDF", Context), "application/pdf");
            }
            else
            {
                return new FileContentResult(common.Reporting("SolicitudDescuentos", parametros, "PDF", Context), "application/pdf");
            }
        }
        [ValidarPermisos]
        public IActionResult _DocumentoAprobado(int Id)
        {
            var descuento = Context.DescuentosMensuales.Find(Id);
            return new FileContentResult(descuento.BinarioSubida, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _AprobarDescuentos(int Id)
        {
            var persona = _common.TraePersona();
            var descuento = Context.DescuentosMensuales.Find(Id);
            string parametros = "&id=" + Id.ToString();
            if (descuento.Entidad.BBMM == true || descuento.Entidad.Casino == true || descuento.Entidad.CentrosRecreativos == true)
            {
                descuento.BinarioSubida = common.Reporting("ResumenSolicitudDescuentosCasinos", parametros, "PDF", Context);
            }
            else
            {
                descuento.BinarioSubida = common.Reporting("SolicitudDescuentos", parametros, "PDF", Context);
            }
            descuento.FechaHoraAprobacion = DateTime.Now;
            descuento.UsuarioAprobacion = persona;
            Context.DescuentosMensuales.Update(descuento);
            Context.SaveChanges();
            ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _DesaprobarDescuentos(int Id)
        {
            var persona=_common.TraePersona();
            var descuento = Context.DescuentosMensuales.Find(Id);
            descuento.BinarioSubida = null;
            descuento.FechaHoraAprobacion = null;
            descuento.UsuarioDesaprobacion = persona;
            descuento.FechaHoraDesaprobacion = DateTime.Now;
            descuento.UsuarioAprobacion = new Personas();

            Context.DescuentosMensuales.Update(descuento);
            Context.SaveChanges();
            return Redirect("Index");
        }
        [ValidarPermisos]
        public IActionResult _DescargaDescuentos(int Id)
        {
            var descuento = Context.DescuentosMensuales.Find(Id);
            return File(descuento.BinarioSubida, "application/pdf","BinarioDescuentos.PDF");
        }
        [ValidarPermisos]
        public IActionResult _ReporteBajada(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _DocumentoBajada(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            var descuento = Context.DescuentosMensuales.Find(Id);
            if (descuento.Entidad.BBMM==true || descuento.Entidad.Casino==true)
            {
                return new FileContentResult(common.Reporting("DescontadosCasinos", parametros, "PDF", Context), "application/pdf");
            }
            else
            {
                var persona = _common.TraePersona();
                if ((persona.Perfil.VerConId == true || Request.Cookies["IngresaComo"] == "SI"))
                {
                    parametros += "&conid=1";
                }
                else
                {
                    parametros += "&conid=0";
                }
                return new FileContentResult(common.Reporting("Descontados", parametros, "PDF", Context), "application/pdf");
            }
        }
        [ValidarPermisos]
        public IActionResult _BinarioSubida(int Id)
        {
            var descuento = Context.DescuentosMensuales.Find(Id);
            return File(descuento.BinarioSubida , "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", descuento.Entidad.CodigoCGE.ToString() + "_" + descuento.Liquidacion.Nombre + ".XLSX", true);
        }
        [ValidarPermisos]
        public IActionResult _DescargaExcel(int Id)
        {
            var descuento = Context.DescuentosMensuales.Find(Id);
            string parametros = "&id=" + Id.ToString();
            var persona = _common.TraePersona();
            if ((persona.Perfil.VerConId == true || Request.Cookies["IngresaComo"] == "SI"))
            {
                parametros += "&conid=1";
            }
            else
            {
                parametros += "&conid=0";
            }
            return File(common.Reporting("Descontado", parametros, "PDF", Context), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", descuento.Entidad.CodigoCGE.ToString()+"_"+descuento.Liquidacion.Nombre+".XLSX", true);
        }
    }
}