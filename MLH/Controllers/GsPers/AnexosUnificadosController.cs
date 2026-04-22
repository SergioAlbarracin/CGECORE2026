using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using System;
using MicPersonas20.Services;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace MicPersonas20.Controllers
{
    public class AnexosUnificadosController : BaseController
    {
        ApiIntranetEA api = new ApiIntranetEA();
        public AnexosUnificadosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index(int LiquidacionId)
        {
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).Where(x => x.FechaPublicacionDGAF != null).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            if (LiquidacionId == 0)
            {
                LiquidacionId = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.FechaPublicacionDGAF != null).Id;
            }
            ViewBag.LiquidacionId = LiquidacionId;
            ViewBag.EsAdministrador = false;
            if (_common.TraePersona().EsAdministrador==true || _common.TraePersona().NivelEjercito==true)
            {
                ViewBag.EsAdministrador = true;
            }
            return View();
        }
        public ActionResult _SubirAnexo(int id)
        {
            var docu = new DocumentosGlobalesDTO();
            docu.Id = id;
            return PartialView();
        }
        [HttpPost]
        [ValidarPermisos]
        public async Task<ActionResult> _SubirAnexo(DocumentosGlobales documento, IFormFile PDF, IFormFile EXCEL)
        {
            var d = Context.LiquidacionesAnexosDGAF.Find(documento.Id);
            d.Binario = common.CargaDocumento( PDF);
            d.Excel = common.CargaDocumento(EXCEL);
            Context.LiquidacionesAnexosDGAF.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se modifico corretamente el Anexo");
            return RedirectToAction("Index", "AnexosUnificados");
        }

        [ValidarPermisos]
        public IActionResult AnexosDataTable(int liquidacionId)
        {
            var anexos = Context.LiquidacionesAnexosDGAF.Where(x => x.Liquidacion.Id == liquidacionId && x.Unificados == true).OrderBy(x => x.Anexo.Id).Select(x => new AnexosDGAFDTO {PermiteSubir=true, Id = x.Id, Nombre = x.Anexo.Nombre, Administrador = _common.TraePersona().EsAdministrador.ToString(), Orden = x.Anexo.Orden, FechaHora = x.FechaHoraGeneracion.ToString("dd/MM/yyyy HH:mm"), Binario = x.Anexo.Binario, PDF = x.Anexo.PDF, Excel = x.Anexo.Excel, VistaPrevia = x.Anexo.VistaPrevia });
            return DataTable(anexos);
        }

        [ValidarPermisos]
        public ActionResult _Calculo(int liquidacionId)
        {
            var anexos = new CalculoAnexosDPTO();
            var nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 1);
            anexos.NombreAnexo1 = nombre.Nombre;
            anexos.Anexo1 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 2);
            anexos.NombreAnexo2 = nombre.Nombre;
            anexos.Anexo2 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 3);
            anexos.NombreAnexo3 = nombre.Nombre;
            anexos.Anexo3 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 4);
            anexos.NombreAnexo4 = nombre.Nombre;
            anexos.Anexo4 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 5);
            anexos.NombreAnexo5 = nombre.Nombre;
            anexos.Anexo5 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 6);
            anexos.NombreAnexo6 = nombre.Nombre;
            anexos.Anexo6 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 7);
            anexos.NombreAnexo7 = nombre.Nombre;
            anexos.Anexo7 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 8);
            anexos.NombreAnexo8 = nombre.Nombre;
            anexos.Anexo8 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 9);
            anexos.NombreAnexo9 = nombre.Nombre;
            anexos.Anexo9 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 10);
            anexos.NombreAnexo10 = nombre.Nombre;
            anexos.Anexo10 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 11);
            anexos.NombreAnexo11 = nombre.Nombre;
            anexos.Anexo11 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 12);
            anexos.NombreAnexo12 = nombre.Nombre;
            anexos.Anexo12 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 13);
            anexos.NombreAnexo13 = nombre.Nombre;
            anexos.Anexo13 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 14);
            anexos.NombreAnexo14 = nombre.Nombre;
            anexos.Anexo14 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 15);
            anexos.NombreAnexo15 = nombre.Nombre;
            anexos.Anexo15 = true;
            anexos.LiquidacionId = liquidacionId;
            return PartialView(anexos);
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Calculo(CalculoAnexosDPTO anexos)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(anexos.LiquidacionId);
            liquidacion.TokenUnificados = null;
            liquidacion.QRUnificados = null;
            Context.LiquidacionesMensuales.Update(liquidacion);
            Context.SaveChanges();
            if (anexos.Anexo1 == true)
            {
                CalculaAnexo(1, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo2 == true)
            {
                CalculaAnexo(2, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo3 == true)
            {
                CalculaAnexo(3, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo4 == true)
            {
                CalculaAnexo(4, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo5 == true)
            {
                CalculaAnexo(5, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo6 == true)
            {
                CalculaAnexo(6, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo7 == true)
            {
                CalculaAnexo(7, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo8 == true)
            {
                CalculaAnexo(8, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo9 == true)
            {
                CalculaAnexo(9, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo10 == true)
            {
                CalculaAnexo(10, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo11 == true)
            {
                CalculaAnexo(11, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo12 == true)
            {
                CalculaAnexo(12, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo13 == true)
            {
                CalculaAnexo(13, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo14 == true)
            {
                CalculaAnexo(14, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo15 == true)
            {
                CalculaAnexo(15, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            AddPageAlerts(PageAlertType.Success, "Se Calcularon correctamente Los Anexos");

            return RedirectToAction("Index", "AnexosUnificados");
        }
        public void CalculaAnexo(int Anexo, int LiquidacionId, bool SoloExcel)
        {
            var existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Unificados == true && x.Anexo.Orden == Anexo);
            if (existente == null)
            {
                var anexo = new LiquidacionesAnexosDGAF();
                anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == Anexo);
                anexo.DPTO = false;
                anexo.DGAF = false;
                anexo.Unificados = true;
                anexo.Binario = common.Reporting("UnificadoAnexo" + Anexo.ToString(), "&id=" + LiquidacionId.ToString(), "PDF", Context);
                anexo.Excel = common.Reporting("UnificadoAnexo" + Anexo.ToString(), "&id=" + LiquidacionId.ToString(), "EXCELOPENXML", Context);
                anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                anexo.UsuarioGenerador = _common.TraePersona();
                anexo.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Add(anexo);
            }
            else
            {
                existente.Binario = common.Reporting("UnificadoAnexo" + Anexo.ToString(), "&id=" + LiquidacionId.ToString(), "PDF", Context);
                existente.Excel = common.Reporting("UnificadoAnexo" + Anexo.ToString(), "&id=" + LiquidacionId.ToString(), "EXCELOPENXML", Context);
                existente.UsuarioGenerador = _common.TraePersona();
                existente.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Update(existente);
            }
        }
        [ValidarPermisos]
        public IActionResult _VerAnexo(int id)
        {
            ViewBag.Id=id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeAnexo(int id)
        {
            var anexo=Context.LiquidacionesAnexosDGAF.Find(id);
            return new FileContentResult(anexo.Binario, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _DescargaExcel(int id)
        {
            var anexo = Context.LiquidacionesAnexosDGAF.Find(id);
            return File(anexo.Excel, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", anexo.Anexo.Nombre + ".XLS", true);
        }
        [ValidarPermisos]
        public IActionResult _DescargaPDF(int id)
        {
            var anexo = Context.LiquidacionesAnexosDGAF.Find(id);
            return File(anexo.Binario, "application/pdf", anexo.Anexo.Nombre + ".PDF");
        }
        [ValidarPermisos]
        public ActionResult _SolicitaFirma(int liquidacionId)
        {
            SolicitarFirmaDTO docu = new SolicitarFirmaDTO();
            docu.Id = liquidacionId;
            ViewBag.FirmantesFrecuentes = Context.FirmantesFrecuentes.Where(x => x.Baja == null && x.Usuario.DNI == Convert.ToInt64(User.Identity.Name)).OrderBy(x => x.Firmante.Apellido).ThenBy(x => x.Firmante.Nombres).Select(g => new SelectListItem() { Text = g.Firmante.Apellido + ", " + g.Firmante.Nombres + " - " + g.Cargo, Value = g.Firmante.DNI.ToString() });
            return PartialView(docu);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _SolicitaFirma(SolicitarFirmaDTO docu)
        {
            List<String> documentos = new List<String>();
            var planillas = Context.LiquidacionesAnexosDGAF.Where(x => x.Liquidacion.Id == docu.Id && x.Unificados == true).OrderBy(x=>x.Anexo.Orden);
            foreach (var planilla in planillas)
            {
                DocumentosSubidaDTO docuinterno = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, (planilla.Binario == null && planilla.Excel != null) ? planilla.Excel : planilla.Binario, planilla.Anexo.Nombre, 27, 0,null,(planilla.Binario == null && planilla.Excel != null)? planilla.Anexo.Nombre + ".xlsx" : planilla.Anexo.Nombre + ".pdf");
                documentos.Add(docuinterno.Token);
            }
            DocumentosSubidaDTO docunuevo = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, null , "Anexos Unificados Correspondientes a "+planillas.FirstOrDefault().Liquidacion.Nombre, 13, docu.FirmanteDNI, documentos);
            var liquidacion = Context.LiquidacionesMensuales.Find(docu.Id);
            liquidacion.TokenUnificados = docunuevo.Token;
            liquidacion.QRUnificados = docunuevo.QR;
            Context.LiquidacionesMensuales.Update(liquidacion);
            Context.SaveChanges();

            var firmante = Context.Personas.FirstOrDefault(x => x.DNI == docu.FirmanteDNI);
            var docufirmante = api.SolicitaFirmaEA(_common.TraeUsuarioUAT(), docunuevo.Token, docu.FirmanteDNI);
            var solicitante = _common.TraePersona();
            string html = "";
            html = "<br/>Estimado : " + firmante.Categoria.Abreviatura + " " + firmante.Apellido + ", " + firmante.Nombres + "<br/><br/>";
            html += "Nos Agrada Comunicarle que ha recibido en su bandeja de Firmas Un Documento segun detalle:<br/><br/>";
            html += "<b>Descripcion:</b> " + docunuevo.Descripcion + "<br/>";
            html += "<b>Solicitante:</b> " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(firmante.Email, "Solicitud de Firma - Causante: " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres, html, "");
            if (docunuevo.Status == 200)
            {
                AddPageAlerts(PageAlertType.Success, "Firma solicitada Correctamente!!!");
            }
            else
            {
                AddPageAlerts(PageAlertType.Error, docunuevo.Mensaje);
            }
            return RedirectToAction("Index", "AnexosUnificados");
        }

        [ValidarPermisos]
        public ActionResult _GeneraDocumentos(int liquidacionId)
        {
            var anexos = new CalculoAnexosDPTO();
            var nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 1);
            anexos.NombreAnexo1 = nombre.Nombre;
            anexos.Anexo1 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 2);
            anexos.NombreAnexo2 = nombre.Nombre;
            anexos.Anexo2 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 3);
            anexos.NombreAnexo3 = nombre.Nombre;
            anexos.Anexo3 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 4);
            anexos.NombreAnexo4 = nombre.Nombre;
            anexos.Anexo4 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 5);
            anexos.NombreAnexo5 = nombre.Nombre;
            anexos.Anexo5 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 6);
            anexos.NombreAnexo6 = nombre.Nombre;
            anexos.Anexo6 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 7);
            anexos.NombreAnexo7 = nombre.Nombre;
            anexos.Anexo7 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 8);
            anexos.NombreAnexo8 = nombre.Nombre;
            anexos.Anexo8 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 9);
            anexos.NombreAnexo9 = nombre.Nombre;
            anexos.Anexo9 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 10);
            anexos.NombreAnexo10 = nombre.Nombre;
            anexos.Anexo10 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 11);
            anexos.NombreAnexo11 = nombre.Nombre;
            anexos.Anexo11 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 12);
            anexos.NombreAnexo12 = nombre.Nombre;
            anexos.Anexo12 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 13);
            anexos.NombreAnexo13 = nombre.Nombre;
            anexos.Anexo13 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 14);
            anexos.NombreAnexo14 = nombre.Nombre;
            anexos.Anexo14 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Unificados == true && x.Orden == 15);
            anexos.NombreAnexo15 = nombre.Nombre;
            anexos.Anexo15 = true;
            anexos.LiquidacionId = liquidacionId;
            return PartialView(anexos);
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _GeneraDocumentos(CalculoAnexosDPTO anexos)
        {
            if (anexos.Anexo1 == true)
            {
                CalculaAnexo(1, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo2 == true)
            {
                CalculaAnexo(2, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo3 == true)
            {
                CalculaAnexo(3, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo4 == true)
            {
                CalculaAnexo(4, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo5 == true)
            {
                CalculaAnexo(5, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo6 == true)
            {
                CalculaAnexo(6, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo7 == true)
            {
                CalculaAnexo(7, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo8 == true)
            {
                CalculaAnexo(8, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo9 == true)
            {
                CalculaAnexo(9, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo10 == true)
            {
                CalculaAnexo(10, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo11 == true)
            {
                CalculaAnexo(11, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo12 == true)
            {
                CalculaAnexo(12, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo13 == true)
            {
                CalculaAnexo(13, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo14 == true)
            {
                CalculaAnexo(14, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            if (anexos.Anexo15 == true)
            {
                CalculaAnexo(15, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            AddPageAlerts(PageAlertType.Success, "Se Genero Correctamente el Documento");
            return RedirectToAction("Index", "AnexosUnificados");
        }
    }
}