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
using Microsoft.CodeAnalysis.VisualBasic.Syntax;
using QRCoder;
using System.Drawing;

namespace MicPersonas20.Controllers
{
    public class AuditoriaULHController : BaseController
    {
        ApiIntranetEA api = new ApiIntranetEA();
        ApiMicPersonas20 api2 = new ApiMicPersonas20();
        public AuditoriaULHController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index(int LiquidacionId)
        {
            var persona = _common.TraePersona();
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.Where(x => x.FechaPublicacionULH != null || persona.EsAdministrador == true).OrderByDescending(x => x.Periodo).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            if(LiquidacionId==0)
            {
                LiquidacionId = Context.LiquidacionesMensuales.Where(x => x.FechaPublicacionULH != null || persona.EsAdministrador == true).OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.FechaPublicacionDGAF != null).Id;
            }
            ViewBag.LiquidacionId = LiquidacionId;
            ViewBag.EsAdministrador = _common.TraePersona().EsAdministrador;
            return View();
        }

        [ValidarPermisos]
        public IActionResult AuditoriaDataTable(int liquidacionId)
        {
            var anexos = Context.AnexosDGAF.Where(x=> x.Auditoria==true).OrderBy(x => x.Orden).Select(x => new AnexosDGAFDTO { Id=x.Id,Nombre=x.Nombre,Administrador= _common.TraePersona().EsAdministrador.ToString(), Orden=x.Orden });
            return DataTable(anexos);
        }

        [ValidarPermisos]
        public IActionResult _VerAnexo(int liquidacionid,int anexoid)
        {
            var persona = _common.TraePersona();
            byte[] anexo = null;
            var anexonombre = Context.AnexosDGAF.Find(anexoid);
            string parametros = "&liquidacionid=" + liquidacionid.ToString() + "&ulhid=" + ((persona.NivelEjercito == true || persona.EsAdministrador == true) ? "0" : persona.Unidad.ULH.Id.ToString());
            switch (anexoid)
            {
                case 91:
                    {
                        anexo = common.Reporting("AuditoriaLiquidacion", parametros, "EXCELOPENXML", Context);
                        break;
                    }
            }
            var auditorialiquidacion = Context.DocumentosGlobales.FirstOrDefault(x => x.Liquidacion.Id == liquidacionid && x.ULH.Id == persona.Unidad.ULH.Id && x.Token != null && x.Baja == null && x.Observaciones.Contains("Auditoria Liquidacion"));
            if (auditorialiquidacion == null)
            {
                var auditorianuevo = new DocumentosGlobales();
                auditorianuevo.FechaHora = DateTime.Now;
                auditorianuevo.Liquidacion = Context.LiquidacionesMensuales.Find(liquidacionid);
                auditorianuevo.ULH = persona.Unidad.ULH;
                auditorianuevo.UsuarioActualizador = persona;
                auditorianuevo.Observaciones = "Auditoria de Liquidacion de Haberes " + persona.Unidad.ULH.Abreviatura + " - Periodo: " + auditorianuevo.Liquidacion.Nombre;
                auditorianuevo.Binario = anexo;
                auditorianuevo.Token = "PendAiente Generacion";
                Context.DocumentosGlobales.Add(auditorianuevo);
                Context.SaveChanges();
            }
            else if (auditorialiquidacion.Token == "Pendiente Generacion")
            {
                auditorialiquidacion.FechaHora = DateTime.Now;
                auditorialiquidacion.UsuarioActualizador = persona;
                auditorialiquidacion.Observaciones = "Auditoria de Liquidacion de Haberes " + persona.Unidad.ULH.Abreviatura + " - Periodo: " + auditorialiquidacion.Liquidacion.Nombre;
                auditorialiquidacion.Binario = anexo;
                Context.DocumentosGlobales.Update(auditorialiquidacion);
                Context.SaveChanges();
            }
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
                case 91:
                    {
                        anexo = common.Reporting("AuditoriaLiquidacion", parametros, "PDF", Context);
                        break;
                    }
            }
            return new FileContentResult(anexo, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _DescargaExcel(int liquidacionid, int anexoid)
        {
            var persona = _common.TraePersona();
            byte[] anexo = null;
            var anexonombre = Context.AnexosDGAF.Find(anexoid);
            string parametros = "&liquidacionid=" + liquidacionid.ToString() + "&ulhid=" + ((persona.NivelEjercito == true || persona.EsAdministrador == true) ? "0" : persona.Unidad.ULH.Id.ToString());
            switch (anexoid)
            {
                case 91:
                    {
                        anexo = common.Reporting("AuditoriaLiquidacion", parametros, "EXCELOPENXML", Context);
                        break;
                    }
            }
            var auditorialiquidacion = Context.DocumentosGlobales.FirstOrDefault(x => x.Liquidacion.Id == liquidacionid && x.ULH.Id == persona.Unidad.ULH.Id && x.Token != null && x.Baja == null && x.Observaciones.Contains("Auditoria Liquidacion"));
            if (auditorialiquidacion == null)
            {
                var auditorianuevo = new DocumentosGlobales();
                auditorianuevo.FechaHora = DateTime.Now;
                auditorianuevo.Liquidacion = Context.LiquidacionesMensuales.Find(liquidacionid);
                auditorianuevo.ULH = persona.Unidad.ULH;
                auditorianuevo.UsuarioActualizador = persona;
                auditorianuevo.Observaciones = "Auditoria de Liquidacion de Haberes " + persona.Unidad.ULH.Abreviatura + " - Periodo: " + auditorianuevo.Liquidacion.Nombre;
                auditorianuevo.Binario = anexo;
                auditorianuevo.Token = "PendAiente Generacion";
                Context.DocumentosGlobales.Add(auditorianuevo);
                Context.SaveChanges();
            }
            else if (auditorialiquidacion.Token == "Pendiente Generacion")
            {
                auditorialiquidacion.FechaHora = DateTime.Now;
                auditorialiquidacion.UsuarioActualizador = persona;
                auditorialiquidacion.Observaciones = "Auditoria de Liquidacion de Haberes " + persona.Unidad.ULH.Abreviatura + " - Periodo: " + auditorialiquidacion.Liquidacion.Nombre;
                auditorialiquidacion.Binario = anexo;
                Context.DocumentosGlobales.Update(auditorialiquidacion);
                Context.SaveChanges();
            }
                    return File(anexo, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", anexonombre.Nombre + ".XLSX");
        }
        [ValidarPermisos]
        public IActionResult _DescargaPDF(int liquidacionid, int anexoid)
        {
            byte[] anexo = null;
            string parametros = "&liquidacionid=" + liquidacionid.ToString() + "&ulhid=" + ((_common.TraePersona().NivelEjercito == true || _common.TraePersona().EsAdministrador == true) ? "0" : _common.TraePersona().Unidad.ULH.Id.ToString());
            var anexonombre = Context.AnexosDGAF.Find(anexoid);
            switch (anexoid)
            {
                case 91:
                    {
                        anexo = common.Reporting("AuditoriaLiquidacion", parametros, "PDF", Context);
                        break;
                    }
            }
            return File(anexo, "application/pdf", anexonombre.Nombre + ".PDF");
        }
        [ValidarPermisos]
        public IActionResult _SolicitaFirma(int liquidacionid, int anexoid)
        {
            var persona = _common.TraePersona();
            string parametros = "&liquidacionid=" + liquidacionid.ToString() + "&ulhid=" + ((persona.NivelEjercito == true || persona.EsAdministrador == true) ? "0" : persona.Unidad.ULH.Id.ToString());
            List<String> documentos = new List<String>();
            var auditorialiquidacion = Context.DocumentosGlobales.FirstOrDefault(x => x.Liquidacion.Id == liquidacionid && x.ULH.Id == persona.Unidad.ULH.Id && x.Token != null && x.Baja == null && x.Observaciones.Contains("Auditoria de Liquidacion de Haberes"));
            var documentonuevo = api2.GeneraDocumentoEA2(common.TraeUsuario(User.Identity.Name, Context).UAT, common.Reporting("AuditoriaLiquidacion", parametros, "PDF", Context), "Auditoria Haheres Correspondiente a:  " + auditorialiquidacion.Liquidacion.Nombre+" - "+auditorialiquidacion.ULH.Nombre, 23, Convert.ToInt32(persona.DNI), documentos);
            auditorialiquidacion.Token = documentonuevo.Token;
            var stream = new MemoryStream();
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            Context.DocumentosGlobales.Update(auditorialiquidacion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Cadena de Firmas Iniciada Con Exito!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public ActionResult _EnviaCGE(int liquidacionid, int anexoid)
        {
            var persona = _common.TraePersona();
            var auditorialiquidacion = Context.DocumentosGlobales.FirstOrDefault(x => x.Liquidacion.Id == liquidacionid && x.ULH.Id == persona.Unidad.ULH.Id && x.Token != null && x.Baja == null && x.Observaciones.Contains("Auditoria de Liquidacion de Haberes"));
            int firmas = Context.DocumentosFirmas.Count(x => x.Documento.Token == auditorialiquidacion.Token && x.Baja == null && x.Firmada != null);
            if (firmas < 2)
            {
                AddPageAlerts(PageAlertType.Error, "Para Enviar Auditoria de Liquidacion a CGE el Mismo debe Contar con las 2 Firmas Correspondientes!!!");
                return RedirectToAction("index");
            }
            string parametros = "&liquidacionid=" + liquidacionid.ToString() + "&ulhid=" + ((persona.NivelEjercito == true || persona.EsAdministrador == true) ? "0" : persona.Unidad.ULH.Id.ToString());
            auditorialiquidacion.Binario = common.Reporting("AuditoriaLiquidacion", parametros, "PDF", Context);
            auditorialiquidacion.UsuarioEnvioCGE = _common.TraePersona();
            auditorialiquidacion.EnviadoCGE = DateTime.Now;
            Context.DocumentosGlobales.Update(auditorialiquidacion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Auditoria Liquidacion Enviada a CGE Con Exito!!!");
            return RedirectToAction("index");
        }
    }
}