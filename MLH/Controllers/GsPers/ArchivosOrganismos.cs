using DAL.Data;
using DAL.Models;
using DAL.Security;
using MicPersonas20.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MicPersonas20.Controllers
{
    public class ArchivosOrganismosController : BaseController
    {
        ApiIntranetEA api = new ApiIntranetEA();
        public ArchivosOrganismosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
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
            if (_common.TraePersona().EsAdministrador || _common.TraePersona().Perfil.NivelEjercito==true)
            {
                ViewBag.EsAdministrador = true;
            }

            return View();
        }

        [ValidarPermisos]
        public IActionResult ArchivosDataTable(int liquidacionId)
        {
            var anexos = Context.LiquidacionesAnexosDGAF.Where(x => x.Liquidacion.Id == liquidacionId && x.Organismos == true).OrderBy(x => x.Anexo.Id).Select(x => new AnexosDGAFDTO { Id = x.Id, Nombre = x.Anexo.Nombre, Administrador = _common.TraePersona().EsAdministrador.ToString(), Orden = x.Anexo.Orden, FechaHora = x.FechaHoraGeneracion.ToString("dd/MM/yyyy HH:mm"),Binario=x.Anexo.Binario,PDF=x.Anexo.PDF,Excel=x.Anexo.Excel,VistaPrevia=x.Anexo.VistaPrevia });
            return DataTable(anexos);
        }

        [ValidarPermisos]
        public ActionResult _Calculo(int liquidacionId)
        {
            var archivos = new CalculoArchivosOrganismos();
            var nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 1);
            archivos.NombreArchivo1 = "Archivos IAF Aportes y Contribuciones";
            archivos.Archivo1 = false;
            archivos.NombreArchivo2 = "Reporte IAF Aportes y Contribuciones";
            archivos.Archivo2 = false;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 20);
            archivos.NombreArchivo11 = "Archivos AFIP SICORE";
            archivos.Archivo11 = false;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 11);
            archivos.NombreArchivo12 = "Archivos SIRHU";
            archivos.Archivo12 = false;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 16);
            archivos.NombreArchivo16 = nombre.Nombre;
            archivos.Archivo16 = false;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 17);
            archivos.NombreArchivo17 = nombre.Nombre;
            archivos.Archivo17 = false;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 18);
            archivos.NombreArchivo18 = nombre.Nombre;
            archivos.Archivo18 = false;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 19);
            archivos.NombreArchivo19 = nombre.Nombre;
            archivos.Archivo19 = false;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 29);
            archivos.NombreArchivo29 = nombre.Nombre;
            archivos.Archivo29 = false;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 33);
            archivos.NombreArchivo33 = nombre.Nombre;
            archivos.Archivo33 = false;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 36);
            archivos.NombreArchivo36 = nombre.Nombre;
            archivos.Archivo36 = false;
            archivos.LiquidacionId = liquidacionId;
            archivos.NombreArchivo3 = "Archivos IOSFA Json";
            archivos.Archivo3 = false;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 37);
            archivos.NombreArchivo37 = nombre.Nombre;
            archivos.Archivo37 = false;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 38);
            archivos.NombreArchivo38 = nombre.Nombre;
            archivos.Archivo38 = false;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 41);
            archivos.NombreArchivo41 = nombre.Nombre;
            archivos.Archivo41 = false;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 44);
            archivos.NombreArchivo44 = nombre.Nombre;
            archivos.Archivo44 = false;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 45);
            archivos.NombreArchivo45 = nombre.Nombre;
            archivos.Archivo45 = false;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 46);
            archivos.NombreArchivo46 = nombre.Nombre;
            archivos.Archivo46 = false;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 47);
            archivos.NombreArchivo47 = nombre.Nombre;
            archivos.Archivo47 = false;
            return PartialView(archivos);
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Calculo(CalculoArchivosOrganismos archivos)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(archivos.LiquidacionId);
            liquidacion.TokenDPTO = null;
            liquidacion.QRDPTO = null;
            Context.LiquidacionesMensuales.Update(liquidacion);
            Context.SaveChanges();
            if (archivos.Archivo1 == true)
            {
                CalculaIAF(archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo2 == true)
            {
                CalculaArchivo(10, archivos.LiquidacionId, true);
                Context.SaveChanges();
            }
            if (archivos.Archivo11 == true)
            {
                CalculaSICORE(archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo12 == true)
            {
                CalculaSIRHU(12, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo16 == true)
            {
                CalculaF931Formato4243(16, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo17 == true)
            {
                //string errores = "";
                //var renglones = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == archivos.LiquidacionId);
                //foreach (var renglon in renglones)
                //{
                //    if (common.validacuit(renglon.Persona.Cuil, renglon.Persona.DNI) == false)
                //    {
                //        errores = errores + renglon.Persona.Cuil.ToString() + ", ";
                //    }
                //}
                //if (errores.Length>0)
                //{
                //    AddPageAlerts(PageAlertType.Error, "Cuil Incorrecto: " +errores );
                //    return RedirectToAction("Index", "ArchivosOrganismos");
                //}
                CalculaF931Formato4243(17, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo18 == true)
            {
                CalculaIOSFA(18, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo19 == true)
            {
                CalculaArchivo(19, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo29 == true)
            {
                CalculaArchivo(29, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo33 == true)
            {
                CalculaArchivo(33, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo36 == true)
            {
                CalculaArchivo(36, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo18 == true)
            {
                CalculaIOSFA(18, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo3 == true)
            {
                CalculaIOSFAJson(18, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo37 == true)
            {
                CalculaArchivo(37, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo38 == true)
            {
                CalculaArchivo(38, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo41 == true)
            {
                CalculaGanancias(41, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo44 == true)
            {
                CalculaFormulario1359(41, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo45 == true)
            {
                CalculaArchivo(45, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo46 == true)
            {
                CalculaArchivo(46, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo47 == true)
            {
                CalculaArchivo(47, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se Calcularon correctamente Los Archivos");

            return RedirectToAction("Index", "ArchivosOrganismos");
        }
        public void CalculaArchivo(int Anexo, int LiquidacionId, bool Anterior = false)
        {
            var existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Orden == Anexo);
            var liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
            var anterior = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Periodo < liquidacion.Periodo && x.Tipo.Id == 1);
            if (existente == null)
            {
                var anexo = new LiquidacionesAnexosDGAF();
                anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == Anexo);
                anexo.DPTO = false;
                anexo.DGAF = false;
                anexo.Organismos = true;
                if (Anterior == false)
                {
                    anexo.Binario = common.Reporting("OrganismosAnexo" + Anexo.ToString(), "&id=" + LiquidacionId.ToString(), "PDF", Context);
                    anexo.Excel = common.Reporting("OrganismosAnexo" + Anexo.ToString(), "&id=" + LiquidacionId.ToString(), "EXCELOPENXML", Context);
                }
                else
                {
                    anexo.Binario = common.Reporting("OrganismosAnexo" + Anexo.ToString(), "&id=" + LiquidacionId.ToString() + "&liqant=" + anterior.Id.ToString(), "PDF", Context);
                    anexo.Excel = common.Reporting("OrganismosAnexo" + Anexo.ToString(), "&id=" + LiquidacionId.ToString() + "&liqant=" + anterior.Id.ToString(), "EXCELOPENXML", Context);
                }

                anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                anexo.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Add(anexo);
            }
            else
            {
                if (Anterior == false)
                {
                    existente.Binario = common.Reporting("OrganismosAnexo" + Anexo.ToString(), "&id=" + LiquidacionId.ToString(), "PDF", Context);
                    existente.Excel = common.Reporting("OrganismosAnexo" + Anexo.ToString(), "&id=" + LiquidacionId.ToString(), "EXCELOPENXML", Context);
                }
                else
                {
                    existente.Binario = common.Reporting("OrganismosAnexo" + Anexo.ToString(), "&id=" + LiquidacionId.ToString() + "&liqant=" + anterior.Id.ToString(), "PDF", Context);
                    existente.Excel = common.Reporting("OrganismosAnexo" + Anexo.ToString(), "&id=" + LiquidacionId.ToString() + "&liqant=" + anterior.Id.ToString(), "EXCELOPENXML", Context);
                }
                existente.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Update(existente);
                            }
        }
        [ValidarPermisos]
        public IActionResult _VerArchivo(int id)
        {
            ViewBag.Id = id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _TraeArchivo(int id)
        {
            var anexo = Context.LiquidacionesAnexosDGAF.Find(id);
            return new FileContentResult(anexo.Binario, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _DescargaExcel(int id)
        {
            var anexo = Context.LiquidacionesAnexosDGAF.Find(id);
            return File(anexo.Excel, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", anexo.Anexo.Nombre + ".XLSX");
        }
        [ValidarPermisos]
        public IActionResult _DescargaPDF(int id)
        {
            var anexo = Context.LiquidacionesAnexosDGAF.Find(id);
            return File(anexo.Binario, "application/pdf", anexo.Anexo.Nombre + ".PDF");
        }
        [ValidarPermisos]
        public IActionResult _DescargaTXT(int id)
        {
            var anexo = Context.LiquidacionesAnexosDGAF.Find(id);
            return File(anexo.Binario, "text/plain", anexo.NombreArchivo);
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
            var planillas = Context.LiquidacionesAnexosDGAF.Where(x => x.Liquidacion.Id == docu.Id && x.DPTO == true).OrderBy(x => x.Anexo.Orden);
            foreach (var planilla in planillas)
            {
                DocumentosSubidaDTO docuinterno = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, planilla.Binario, planilla.Anexo.Nombre, 13, 0);
                documentos.Add(docuinterno.Token);
            }
            DocumentosSubidaDTO docunuevo = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, null, "Anexos DPTO Correspondientes a " + planillas.FirstOrDefault().Liquidacion.Nombre, 13, docu.FirmanteDNI, documentos);
            var liquidacion = Context.LiquidacionesMensuales.Find(docu.Id);
            liquidacion.TokenDPTO = docunuevo.Token;
            liquidacion.QRDPTO = docunuevo.QR;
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
            return RedirectToAction("Index", "ArchivosOrganismos");
        }

        [ValidarPermisos]
        public ActionResult _GeneraArchivos(int liquidacionId)
        {
            var archivos = new CalculoArchivosOrganismos();
            archivos.NombreArchivo1 = "Archivos IAF Aportes y Contribuciones";
            archivos.Archivo1 = true;
            var nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 11);
            archivos.NombreArchivo11 = nombre.Nombre;
            archivos.Archivo11 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 12);
            archivos.NombreArchivo12 = nombre.Nombre;
            archivos.Archivo12 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 13);
            archivos.NombreArchivo13 = nombre.Nombre;
            archivos.Archivo13 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 14);
            archivos.NombreArchivo14 = nombre.Nombre;
            archivos.Archivo14 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 15);
            archivos.NombreArchivo15 = nombre.Nombre;
            archivos.Archivo15 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 16);
            archivos.NombreArchivo16 = nombre.Nombre;
            archivos.Archivo16 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 17);
            archivos.NombreArchivo17 = nombre.Nombre;
            archivos.Archivo17 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 18);
            archivos.NombreArchivo18 = nombre.Nombre;
            archivos.Archivo18 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 29);
            archivos.NombreArchivo29 = nombre.Nombre;
            archivos.Archivo29 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 33);
            archivos.NombreArchivo33 = nombre.Nombre;
            archivos.Archivo33 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 36);
            archivos.NombreArchivo36 = nombre.Nombre;
            archivos.Archivo36 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 37);
            archivos.NombreArchivo37 = nombre.Nombre;
            archivos.Archivo37 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 38);
            archivos.NombreArchivo38 = nombre.Nombre;
            archivos.Archivo38 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 41);
            archivos.NombreArchivo41 = nombre.Nombre;
            archivos.Archivo41 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 44);
            archivos.NombreArchivo44 = nombre.Nombre;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 45);
            archivos.NombreArchivo45 = nombre.Nombre;
            archivos.Archivo45 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 46);
            archivos.NombreArchivo46 = nombre.Nombre;
            archivos.Archivo46 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 47);
            archivos.NombreArchivo47 = nombre.Nombre;
            archivos.Archivo47 = true;
            archivos.LiquidacionId = liquidacionId;
            return PartialView(archivos);
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _GeneraArchivos(CalculoArchivosOrganismos archivos)
        {
            if (archivos.Archivo1 == true)
            {
                CalculaIAF(archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo2 == true)
            {
                CalculaArchivo(2, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo13 == true)
            {
                CalculaArchivo(13, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo14 == true)
            {
                CalculaArchivo(14, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo15 == true)
            {
                CalculaArchivo(15, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo16 == true)
            {
                CalculaArchivo(16, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo17 == true)
            {
                CalculaArchivo(17, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo18 == true)
            {
                CalculaIOSFA(18, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo29 == true)
            {
                CalculaArchivo(29, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo33 == true)
            {
                CalculaArchivo(33, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo37 == true)
            {
                CalculaArchivo(37, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo38 == true)
            {
                CalculaArchivo(38, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo41 == true)
            {
                CalculaGanancias(41, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo45 == true)
            {
                CalculaArchivo(45, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo46 == true)
            {
                CalculaArchivo(46, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            if (archivos.Archivo47 == true)
            {
                CalculaArchivo(47, archivos.LiquidacionId);
                Context.SaveChanges();
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se Genero Correctamente el Documento");

            return RedirectToAction("Index", "ArchivosOrganismos");
        }
        //public void CalculaF931(int Anexo, int LiquidacionId)
        //{
        //    var liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
        //    var existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Orden == Anexo);
        //    StringBuilder str = new StringBuilder();
        //    var renglones = Context.LiquidacionesPersonas
        //        .Where(x => x.Liquidacion.Periodo == liquidacion.Periodo && (x.Liquidacion.Tipo.Principal == true || x.Liquidacion.Tipo.Id == 2 || x.Liquidacion.Tipo.SAC == true) && ((x.Unidad.CUIT == "30-54669051-9" && Anexo == 16) || x.Persona.Unidad.CUIT == "30-54669273-2" && Anexo == 17) && x.RemuneracionTotal > 0)
        //        .GroupBy(v => v.Persona.Cuil)
        //        .Select(y => new { Cuil = y.Key, Remunerativo = y.Sum(d => d.Remunerativo), RemunerativoCivil = y.Sum(d => d.RemunerativoCivil), RemunerativoClero = y.Sum(d => d.RemunerativoClero), RemunerativoDocente = y.Sum(d => d.RemunerativoDocente), NoRmunerativo = y.Sum(d => d.NoRemunerativo), RemuneracionTotal = y.Sum(d => d.RemuneracionTotal), ZonaDesfavorable = y.Sum(d => d.ZonaDesfavorable), SAC = y.Sum(d => d.SAC), IncrementoSalarial = y.Sum(d => d.IncrementoSalarial), HorasExtras = y.Sum(d => d.HorasExtras), DescuentosLey = y.Sum(d => d.DescuentosLey), Actividad = "920" }).ToList();
        //    string Cuil, ApellidoNombres, Condicion, Zona, RemuneracionTotal, RemuneracionImponible, Localidad, RemuneracionImponible2, RemuneracionImponible8, RemuneracionImponible9, BrutoSHO, SACImponible, HorasExtras, ZonaDesfavorable, ContribucionTareaDiferencial, RemuneracionAdicional, NoRemunerativos, CantidadHorasExtras, IncrementoSalarial;
        //    string Conyuge = "";
        //    string Hijos = "";
        //    string Situacion = "01";
        //    string Actividad = "017";
        //    string PorcentajeAporteAdicional = "";
        //    string PorcentajeReduccion = "000";
        //    string ModalidadContratacion = "008";
        //    string ObraSocial = "000000";
        //    string NumeroAfiliado = "        ";
        //    string SituacionAFIP2 = "1010101000100";
        //    string CorrespondeReduccion = "";
        //    string CodigoSiniestrado = "";
        //    string Adherentes = "         ";
        //    string TipoEmpresa = "0";
        //    string DiasTrabajados = "";
        //    switch (Context.LiquidacionesMensuales.Find(LiquidacionId).Periodo.ToString().Substring(4, 2))
        //    {
        //        case "01":
        //        case "03":
        //        case "05":
        //        case "07":
        //        case "08":
        //        case "10":
        //        case "12":
        //            DiasTrabajados = "31";
        //            break;
        //        case "04":
        //        case "06":
        //        case "09":
        //        case "11":
        //            DiasTrabajados = "30";
        //            break;
        //        default:
        //            DiasTrabajados = "28";
        //            break;
        //    }
        //    string TipoOperacion = "";
        //    string Adicionales = "";
        //    string Premios = "";
        //    string HorasTrabajadas = "000";
        //    string SeguroColectivo = "T ";
        //    string AsignacionesFamiliaresPagadas = "";
        //    string ImporteAporteVoluntario = "";
        //    string ImporteAdicionalOS = "";
        //    string ImporteExcedentesSS = "";
        //    string ImporteExcedentesOS = "";
        //    string CapitalLRT = "";
        //    string AporteAdicionalOS = "";
        //    string Regimen = "1";
        //    string SituacionRevista1 = "01";
        //    string DiaInicioSituacionRevista1 = "01";
        //    string SituacionRevista2 = "01";
        //    string DiaInicioSituacionRevista2 = "00";
        //    string SituacionRevista3 = "01";
        //    string DiaInicioSituacionRevista3 = "00";
        //    string TrabajadorConvencionado = "";
        //    string RectificacionRemuneracion = "";
        //    string Importe0 = "     0,00";
        //    string Importe02 = "     0,00";
        //    string ImporteMaternidad = "     0,00";
        //    foreach (var renglon in renglones)
        //    {
        //        string RemuneracionImponible3 = "     0,00";
        //        string RemuneracionImponible4 = "     0,00";
        //        string RemuneracionImponible5 = "     0,00";
        //        string RemuneracionImponible6 = "     0,00";
        //        string RemuneracionImponible7 = "     0,00";
        //        RemuneracionImponible8 = "     0,00";
        //        if (renglon != null)
        //        {
        //            var renglonlista = renglon;
        //            decimal Remunerativo = Convert.ToDecimal(renglon.Remunerativo) == Convert.ToDecimal(0) ? Convert.ToDecimal(0.01) : Convert.ToDecimal(renglon.Remunerativo);
        //            var Personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Periodo == liquidacion.Periodo && (x.Liquidacion.Tipo.Principal == true || x.Liquidacion.Tipo.Id == 2 || x.Liquidacion.Tipo.SAC == true) && x.Persona.Cuil == renglonlista.Cuil);
        //            var Persona = Personas.Where(x=>x.Categoria.Escalafon.Civil==true || x.Categoria.Escalafon.Docente==true).FirstOrDefault();
        //            if (Persona==null)
        //            {
        //                Persona = Personas.FirstOrDefault();
        //            }
        //            Cuil = renglonlista.Cuil;
        //            ApellidoNombres = common.padr(common.sin_simbolos(Persona.Persona.Apellido + " " + Persona.Persona.Nombres).ToUpper(), 30);
        //            if (Persona.Persona.CondicionAFIP == null)
        //            {
        //                var personamodifica = Persona.Persona;
        //                personamodifica.CondicionAFIP = Context.CondicionesAFIP.Find(1);
        //                Context.Personas.Update(personamodifica);
        //            }
        //            Condicion = Persona.Persona.CondicionAFIP.Nombre;
        //            Zona = Persona.Unidad.ZonaAFIP.CodigoAFIP;
        //            Actividad = renglon.Actividad;
        //            if (Persona.Categoria.Escalafon.Id == 5)
        //            {
        //                Actividad = "017";
        //                SituacionRevista2 = "00";
        //                SituacionRevista3 = "00";
        //            }
        //            else if (Persona.Categoria.Escalafon.Militar == true)
        //            {
        //                SituacionRevista2 = "00";
        //                SituacionRevista3 = "00";
        //            }
        //            else
        //            {
        //                SituacionRevista2 = "01";
        //                SituacionRevista3 = "01";
        //            }
        //            if (Persona.Categoria.Escalafon.Militar == false)
        //            {
        //                if (Personas.Count(x => x.Categoria.Escalafon.Docente == true) > 0)
        //                {
        //                    Actividad = "035";
        //                }
        //                else if (Persona.Categoria.Escalafon.Civil == true)
        //                {
        //                    Actividad = "017";
        //                }
        //            }
        //            int parametro1 = 7;
        //            int parametro2 = 2;
        //            decimal ValorRemunerativo = Math.Abs(renglon.Remunerativo);
        //            decimal ValorRemuneracionTotal = Math.Abs(renglon.RemuneracionTotal);
        //            decimal ValorRemunerativoCivil = Math.Abs(renglon.RemunerativoCivil);
        //            decimal ValorRemunerativoDocente = Math.Abs(renglon.RemunerativoDocente);
        //            decimal ValorRemunerativoClero = Math.Abs(renglon.RemunerativoClero);
        //            if (ValorRemunerativo == 0)
        //            {
        //                ValorRemunerativo = Convert.ToDecimal(0.01);
        //                ValorRemuneracionTotal = Math.Abs(ValorRemuneracionTotal) + Convert.ToDecimal(0.01);
        //            }
        //            decimal SAC = Math.Abs(renglon.SAC);
        //            decimal Zonadesfavorable = Math.Abs(renglon.ZonaDesfavorable);
        //            decimal Horasextras = Math.Abs(renglon.HorasExtras);
        //            decimal NoRemunerativo = Math.Abs(renglon.NoRmunerativo);
        //            decimal ValorIncrementoSalarial = renglon.IncrementoSalarial / 2;
        //            decimal ValorRemuneracionImponible1 = 0;
        //            if (ValorRemuneracionTotal > 1000000 || ValorRemunerativo + NoRemunerativo > 1000000 || ValorRemuneracionTotal+NoRemunerativo>1000000)
        //            {
        //                parametro1 = 8;
        //                parametro2 = 1;
        //                ValorRemunerativo = Math.Round(ValorRemunerativo, 1);
        //                ValorRemunerativoCivil = Math.Round(ValorRemunerativoCivil, 1);
        //                ValorRemunerativoDocente = Math.Round(ValorRemunerativoDocente, 1);
        //                ValorRemuneracionTotal = Math.Round(ValorRemuneracionTotal, 1);
        //                ValorRemunerativoClero = Math.Round(ValorRemunerativoClero, 1);
        //                NoRemunerativo = ValorRemuneracionTotal - (ValorRemunerativo);
        //                SAC = Math.Round(SAC, 1);
        //                Zonadesfavorable = Math.Round(Zonadesfavorable, 1);
        //                Horasextras = Math.Round(Horasextras, 1);
        //            }
        //            if (Persona.Categoria.Escalafon.Militar==true && Persona.Categoria.Clero==false)
        //            {
        //                NoRemunerativo = ValorRemuneracionTotal - (ValorRemunerativo + Zonadesfavorable);
        //            }
        //            else
        //            {
        //                NoRemunerativo = ValorRemuneracionTotal - (ValorRemunerativo );
        //            }
        //            if (NoRemunerativo < 0)
        //            {
        //                ValorRemuneracionTotal = ValorRemuneracionTotal + NoRemunerativo+Zonadesfavorable;
        //                NoRemunerativo = 0;
        //            }
        //            if (ValorRemunerativo==0)
        //            {
        //                ValorRemunerativo = Convert.ToDecimal(0.01);
        //                if (parametro2==1)
        //                {
        //                    ValorRemunerativo = Convert.ToDecimal(0.1);
        //                }
        //           }
        //            if (Persona.Categoria.Escalafon.Militar == true && Persona.Categoria.Escalafon.Id != 5)
        //            {
        //                RemuneracionImponible = common.padl0dc(ValorRemunerativo + Zonadesfavorable, parametro1, parametro2);
        //                ValorRemuneracionImponible1 = ValorRemunerativo + Zonadesfavorable;
        //                RemuneracionImponible5 = common.padl0dc(ValorRemunerativo + NoRemunerativo+Zonadesfavorable, parametro1, parametro2);
        //                ValorIncrementoSalarial = 0;
        //                RemuneracionImponible2 = common.padl0dc(ValorRemunerativo + Zonadesfavorable, parametro1, parametro2);
        //            }
        //            else
        //            {
        //                RemuneracionImponible2 = common.padl0dc(ValorRemunerativo, parametro1, parametro2);
        //                RemuneracionImponible5 = common.padl0dc(ValorRemunerativo + Zonadesfavorable, parametro1, parametro2);
        //                if (Persona.Categoria.Escalafon.Id == 5)
        //                {
        //                    RemuneracionImponible = common.padl0dc(ValorRemunerativoClero, parametro1, parametro2);
        //                    ValorRemuneracionImponible1 = ValorRemunerativoClero;
        //                }
        //                else if (Personas.Count(x => x.Categoria.Escalafon.Docente == true) > 0)
        //                {
        //                    RemuneracionImponible = common.padl0dc(ValorRemunerativoDocente, parametro1, parametro2);
        //                    ValorRemuneracionImponible1 = ValorRemunerativoDocente+ValorRemunerativoCivil ;
        //                    RemuneracionImponible6 = common.padl0dc(ValorRemunerativoDocente + Zonadesfavorable, parametro1, parametro2);
        //                    RemuneracionImponible7 = common.padl0dc(ValorRemunerativoDocente + Zonadesfavorable, parametro1, parametro2);
        //                }
        //                else
        //                {
        //                    ValorRemuneracionImponible1 =  ValorRemunerativoCivil ;
        //                    RemuneracionImponible = common.padl0dc(ValorRemunerativoCivil, parametro1, parametro2);
        //                }
        //            }
        //            if (ValorRemuneracionTotal<ValorRemuneracionImponible1)
        //            {
        //                ValorRemuneracionTotal = ValorRemuneracionImponible1;
        //            }
        //            Localidad = common.padr(common.sin_simbolos(Persona.Unidad.ZonaAFIP.Nomnre.ToUpper()), 50);
        //            decimal ValorBrutoSHO =ValorRemuneracionTotal - (SAC + Zonadesfavorable + Horasextras+NoRemunerativo);
        //            if (Persona.Categoria.Escalafon.Militar == true && Persona.Categoria.Clero == false)
        //            {
        //                ValorBrutoSHO = ValorRemunerativo - (SAC + Horasextras);
        //            }
        //            if (ValorBrutoSHO < 0 && Zonadesfavorable > Math.Abs(ValorBrutoSHO))
        //            {
        //                Zonadesfavorable = Zonadesfavorable + ValorBrutoSHO;
        //                ValorBrutoSHO = 0;
        //            }
        //            if (ValorBrutoSHO<1 && ValorRemunerativo<1)
        //            {
        //                ValorBrutoSHO = ValorRemunerativo;
        //            }
        //            if (Personas.Count(x => x.Categoria.Escalafon.Docente == true) > 0)
        //            {
        //                RemuneracionImponible = common.padl0dc(ValorRemunerativoCivil, parametro1, parametro2);
        //            }
        //            RemuneracionImponible2 = common.padl0dc(ValorBrutoSHO+Horasextras+Zonadesfavorable+renglon.IncrementoSalarial+SAC, parametro1, parametro2);
        //            BrutoSHO = common.padl0dc(ValorBrutoSHO, parametro1, parametro2);
        //            SACImponible = common.padl0dc(SAC, parametro1, parametro2);
        //            HorasExtras = common.padl0dc(Horasextras, parametro1, parametro2);
        //            ZonaDesfavorable = common.padl0dc(Zonadesfavorable, parametro1, parametro2);
        //            RemuneracionAdicional = common.padl0dc(ValorRemunerativo - (SAC + Zonadesfavorable + renglon.IncrementoSalarial), parametro1, parametro2);
        //            NoRemunerativos = common.padl0dc(NoRemunerativo, parametro1, parametro2);
        //            ContribucionTareaDiferencial = common.padl0dc((Persona.Persona.CondicionAFIP.Id == 5 || Persona.Persona.CondicionAFIP.Id == 6) ? 2 : 0, parametro1, parametro2);
        //            decimal imponible9 = (ValorRemunerativo - (renglon.IncrementoSalarial / 2)) + ValorIncrementoSalarial + NoRemunerativo;
        //            if (Persona.Categoria.Escalafon.Militar == true && Persona.Categoria.Escalafon.Id != 5)
        //            {
        //                imponible9 = (ValorRemunerativo - (renglon.IncrementoSalarial / 2)) + NoRemunerativo + ValorIncrementoSalarial  + Zonadesfavorable;
        //            }
        //            if (imponible9 < 0)
        //            {
        //                imponible9 = Convert.ToDecimal(0.01);
        //            }
        //            IncrementoSalarial = common.padl0dc(renglon.IncrementoSalarial, parametro1, parametro2);
        //            if (imponible9 > 1000000)
        //            {
        //                parametro1 = 8;
        //                parametro2 = 1;
        //            }
        //            RemuneracionImponible9 = common.padl0dc(imponible9, parametro1, parametro2);
        //            RemuneracionTotal = common.padl0dc(ValorRemuneracionTotal, parametro1, parametro2);
        //            CantidadHorasExtras = renglon.HorasExtras == 0 ? "000" : "001";
        //            string Renglon = "";
        //            Renglon += Cuil;
        //            Renglon += ApellidoNombres;
        //            Renglon += Conyuge;
        //            Renglon += Hijos;
        //            Renglon += Situacion;
        //            Renglon += Condicion;
        //            Renglon += Actividad;
        //            Renglon += Zona;
        //            Renglon += PorcentajeAporteAdicional;
        //            Renglon += ModalidadContratacion;
        //            Renglon += ObraSocial;
        //            Renglon += Adherentes;
        //            Renglon += RemuneracionTotal;
        //            Renglon += RemuneracionImponible;
        //            Renglon += AsignacionesFamiliaresPagadas;
        //            Renglon += ImporteAporteVoluntario;
        //            Renglon += ImporteAdicionalOS;
        //            Renglon += ImporteExcedentesSS;
        //            Renglon += ImporteExcedentesOS;
        //            Renglon += Localidad;
        //            Renglon += RemuneracionImponible2;
        //            Renglon += RemuneracionImponible3;
        //            Renglon += RemuneracionImponible4;
        //            Renglon += CodigoSiniestrado;
        //            Renglon += CorrespondeReduccion;
        //            Renglon += CapitalLRT;
        //            Renglon += TipoEmpresa;
        //            Renglon += AporteAdicionalOS;
        //            Renglon += Regimen;
        //            Renglon += SituacionRevista1;
        //            Renglon += DiaInicioSituacionRevista1;
        //            Renglon += SituacionRevista2;
        //            Renglon += DiaInicioSituacionRevista2;
        //            Renglon += SituacionRevista3;
        //            Renglon += DiaInicioSituacionRevista3;
        //            Renglon += BrutoSHO;
        //            Renglon += SACImponible;
        //            Renglon += HorasExtras;
        //            Renglon += ZonaDesfavorable;
        //            Renglon += Importe02;
        //            Renglon += DiasTrabajados;
        //            Renglon += RemuneracionImponible6;
        //            Renglon += TrabajadorConvencionado;
        //            Renglon += RemuneracionImponible8;
        //            Renglon += TipoOperacion;
        //            Renglon += Adicionales;
        //            Renglon += Premios;
        //            Renglon += RemuneracionImponible5;
        //            Renglon += RemuneracionImponible7;
        //            Renglon += NoRemunerativos;
        //            Renglon += ImporteMaternidad;
        //            Renglon += RectificacionRemuneracion;
        //            Renglon += RemuneracionImponible9;
        //            Renglon += ContribucionTareaDiferencial;
        //            Renglon += HorasTrabajadas;
        //            Renglon += SeguroColectivo;
        //            Renglon += CantidadHorasExtras;
        //            Renglon += IncrementoSalarial;
        //            str.AppendLine(Renglon);
        //        }
        //    }
        //    if (existente == null)
        //    {
        //        var anexo = new LiquidacionesAnexosDGAF();
        //        anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == Anexo);
        //        anexo.DPTO = false;
        //        anexo.DGAF = false;
        //        anexo.Organismos = true;
        //        anexo.Binario = Encoding.UTF8.GetBytes(str.ToString());
        //        anexo.FechaHoraGeneracion = DateTime.Now;
        //        anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
        //        anexo.NombreArchivo = "F931_" + anexo.Liquidacion.Nombre + "_" + (Anexo == 16 ? "CGE" : "REMONTA Y VETERINARIA") + ".TXT";
        //        Context.LiquidacionesAnexosDGAF.Add(anexo);
        //    }
        //    else
        //    {
        //        existente.Binario = Encoding.UTF8.GetBytes(str.ToString());
        //        existente.NombreArchivo = "F931_" + existente.Liquidacion.Nombre + "_" + (Anexo == 16 ? "CGE" : "REMONTA Y VETERINARIA") + ".TXT";
        //        existente.FechaHoraGeneracion = DateTime.Now;
        //        Context.LiquidacionesAnexosDGAF.Update(existente);
        //    }
        //}
        public void CalculaFormulario1359(int Anexo,int LiquidacionId)
        {
            string sqlstr = "";
            sqlstr += "select  personaid,Haberes, Aportes, Seguros, obrasocial ,DeduccionEspecial, Pagado, Donaciones, Reintegrado ,Intereses, OtrasDeducciones, MedicinaPrepaga, ServicioDomestico, Viaticos, GastosSepelio ";
            sqlstr += "	   ,HonorariosMedicos, RemuneracionesOtrosEmpleos ,ObraSocialOtrosEmpleos, AportesOtrosEmpleos, ImpuestoDeterminado, Subtotal, APagar, AReintegrar ";
            sqlstr += "       ,DeduccionEspecifica, Esposa, GananciaNeta, GananciaNetaSobreExcedente, GananciaNetaSujetaImpuesto, GananciaNoImponible, Hijos, TotalDeducciones, ValorEscala, TotalDeduccionesEspeciales, Ejercicio ";
            sqlstr += "       ,SAC1,SAC2, RemuneracionComputable, ProrrateoSAC, SindicatoOtrosEmpleos, Alquileres, RetencionesOtrosEmpleos, Adescontar, Sindicato, RetribucionesNoHabituales,cuil,apellido,nombres,desde,hasta ";
            sqlstr += "	   ,otroempleadorcuit,otroempleadorrazonsocial,alicuota,textoganancias,imppuestoretenido,indumentaria,segurosmixtos,segurosretiroprivado,gastoseducacion ";
            sqlstr += "	   ,deduccionincrementada,deduccionanexo4,DoceAvaParteDeduccionAdicional,BeneficiosParaLocadores,sac1+sac2 as sac,cargafamilia ";
            sqlstr += "	   ,BrutoAntertico ";
            sqlstr += "	   ,haberescontran ";
            sqlstr += "	   ,pagomenosreinte ";
            sqlstr += "	   ,ImpuestoRetenidoCedular ";
            sqlstr += "	   ,case when pagoacuenta<0 then 0 else pagoacuenta end as pagoacuenta ";
            sqlstr += "	   ,case when pagoacuenta<0 then pagoacuentaart8+pagoacuenta else PagoACuentaArt8 end as pagoacuentaart8 ";
            sqlstr += "	   ,AlquileresInmuebles10Porciento,Reintegrado5300Ejercicio ";
            sqlstr += "from ( ";
            sqlstr += "select  personaid,Haberes, Aportes, Seguros, obrasocial ,DeduccionEspecial, Pagado, Donaciones, Reintegrado ,Intereses, OtrasDeducciones, MedicinaPrepaga, ServicioDomestico, Viaticos, GastosSepelio ";
            sqlstr += "	   ,HonorariosMedicos, RemuneracionesOtrosEmpleos ,ObraSocialOtrosEmpleos, AportesOtrosEmpleos, ImpuestoDeterminado, Subtotal, APagar, AReintegrar ";
            sqlstr += "       ,DeduccionEspecifica, Esposa, GananciaNeta, GananciaNetaSobreExcedente, GananciaNetaSujetaImpuesto, GananciaNoImponible, Hijos, TotalDeducciones, ValorEscala, TotalDeduccionesEspeciales, Ejercicio ";
            sqlstr += "       ,SAC1,SAC2, RemuneracionComputable, ProrrateoSAC, SindicatoOtrosEmpleos, Alquileres, RetencionesOtrosEmpleos, Adescontar, Sindicato, RetribucionesNoHabituales,cuil,apellido,nombres,desde,hasta ";
            sqlstr += "	   ,otroempleadorcuit,otroempleadorrazonsocial,alicuota,textoganancias,imppuestoretenido,indumentaria,segurosmixtos,segurosretiroprivado,gastoseducacion ";
            sqlstr += "	   ,deduccionincrementada,deduccionanexo4,DoceAvaParteDeduccionAdicional,BeneficiosParaLocadores,pagoacuentaart8,sac1+sac2 as sac,cargafamilia ";
            sqlstr += "	   ,haberescontran ";
            sqlstr += "	   ,pagomenosreinte ";
            sqlstr += "		,BrutoAntertico ";
            sqlstr += "	   ,ImpuestoRetenidoCedular ";
            sqlstr += "	   ,case when pagoacuenta>ImpuestoDeterminado-(pagomenosreinte+impuestoretenidocedular+PagoACuentaArt8) then ImpuestoDeterminado-(pagomenosreinte+impuestoretenidocedular+PagoACuentaArt8) else PagoACuenta end as pagoacuenta ";
            sqlstr += "	   ,AlquileresInmuebles10Porciento,Reintegrado5300Ejercicio ";
            sqlstr += "from ( ";
            sqlstr += "select  personaid,Haberes, Aportes, Seguros, obrasocial ,DeduccionEspecial, Pagado, Donaciones, Reintegrado ,Intereses, OtrasDeducciones, MedicinaPrepaga, ServicioDomestico, Viaticos, GastosSepelio ";
            sqlstr += "	   ,HonorariosMedicos, RemuneracionesOtrosEmpleos ,ObraSocialOtrosEmpleos, AportesOtrosEmpleos, ImpuestoDeterminado, Subtotal, APagar, AReintegrar ";
            sqlstr += "       ,DeduccionEspecifica, Esposa, GananciaNeta, GananciaNetaSobreExcedente, GananciaNetaSujetaImpuesto, GananciaNoImponible, Hijos, TotalDeducciones, ValorEscala, TotalDeduccionesEspeciales, Ejercicio ";
            sqlstr += "       ,SAC1,SAC2, RemuneracionComputable, ProrrateoSAC, SindicatoOtrosEmpleos, Alquileres, RetencionesOtrosEmpleos, Adescontar, Sindicato, RetribucionesNoHabituales,cuil,apellido,nombres,desde,hasta ";
            sqlstr += "	   ,otroempleadorcuit,otroempleadorrazonsocial,alicuota,textoganancias,imppuestoretenido,indumentaria,segurosmixtos,segurosretiroprivado,gastoseducacion ";
            sqlstr += "	   ,deduccionincrementada,deduccionanexo4,DoceAvaParteDeduccionAdicional,BeneficiosParaLocadores,pagoacuentaart8,sac1+sac2 as sac,cargafamilia ";
            sqlstr += "	   ,haberescontran ";
            sqlstr += "	   ,case when pagomenosreinte<0 then 0 else pagomenosreinte end as pagomenosreinte ";
            sqlstr += "	   ,BrutoAntertico ";
            sqlstr += "	   ,case when pagomenosreinte<0 then ImpuestoRetenidoCedular + pagomenosreinte else ImpuestoRetenidoCedular end as ImpuestoRetenidoCedular ";
            sqlstr += "	   ,pagoacuenta ";
            sqlstr += "	   ,AlquileresInmuebles10Porciento,Reintegrado5300Ejercicio ";
            sqlstr += "from ( ";
            sqlstr += "select b.id as personaid,Haberes, Aportes, Seguros, ObraSocial+case when ex.id is not null then a.ObraSocialOtrosEmpleos else 0 end as obrasocial ";
            sqlstr += "	   ,DeduccionEspecial, Pagado+case when apagar>0 then apagar else case when APagar-pagado>0 then apagar-pagado else 0 end end as Pagado, Donaciones, Reintegrado+case when APagar<0 then APagar*-1 else 0 end as Reintegrado ";
            sqlstr += "	   ,Intereses, OtrasDeducciones, MedicinaPrepaga, ServicioDomestico, Viaticos, GastosSepelio, HonorariosMedicos, case when ex.id is null then RemuneracionesOtrosEmpleos else 0 end as RemuneracionesOtrosEmpleos ";
            sqlstr += "	   ,case when ex.id is not null then 0 else a.ObraSocialOtrosEmpleos end as ObraSocialOtrosEmpleos, AportesOtrosEmpleos, ImpuestoDeterminado, Subtotal, case when apagar>0 then apagar-Descontado300Ejercicio else 0 end as APagar, AReintegrar ";
            sqlstr += "       ,DeduccionEspecifica, Esposa, GananciaNeta, GananciaNetaSobreExcedente, GananciaNetaSujetaImpuesto, GananciaNoImponible, Hijos, TotalDeducciones, ValorEscala, TotalDeduccionesEspeciales, a.Ejercicio ";
            sqlstr += "       ,PagoACuenta, SAC1,SAC2, RemuneracionComputable, ProrrateoSAC, SindicatoOtrosEmpleos, Alquileres, RetencionesOtrosEmpleos, Adescontar, Sindicato, RetribucionesNoHabituales,b.cuil,b.apellido,b.nombres,a.desde,a.hasta ";
            sqlstr += "	   ,otroempleadorcuit,otroempleadorrazonsocial,alicuota,c.textoganancias,impuestoretenido-impuestoretenidocedular as imppuestoretenido,indumentaria,segurosmixtos,segurosretiroprivado,gastoseducacion ";
            sqlstr += "	   ,deduccionincrementada,deduccionanexo4,DoceAvaParteDeduccionAdicional,BeneficiosParaLocadores,pagoacuentaart8,sac1+sac2 as sac,a.esposa+a.hijos as cargafamilia ";
            sqlstr += "	   ,a.haberes+retribucionesnohabituales+(case when ex.id is not null then a.RemuneracionesOtrosEmpleos else 0 end) as haberescontran ";
            sqlstr += "	   ,case when apagar<0 then case when Reintegrado5300Ejercicio+(pagado+RetencionesOtrosEmpleos)-(reintegrado+ImpuestoRetenidoCedular)>0 then (pagado+RetencionesOtrosEmpleos)-(reintegrado+ImpuestoRetenidoCedular+Reintegrado5300Ejercicio) else 0 end else (pagado+RetencionesOtrosEmpleos)+Descontado300Ejercicio-(reintegrado+ImpuestoRetenidoCedular+Reintegrado5300Ejercicio) end as pagomenosreinte\r\n ";
            sqlstr += "	   ,BrutoAntertico,a.ImpuestoRetenidoCedular,a.AlquileresInmuebles10Porciento,Reintegrado5300Ejercicio ";
            sqlstr += "from micpersonas20..CertificacionesGanancias as a ";
            sqlstr += "	inner join micpersonas20..personas as b on a.personaid=b.id ";
            sqlstr += "	left outer join micpersonas20..ejercicios as c on a.ejercicio=c.ejercicio ";
            sqlstr += "	left outer join MicPersonas20..PersonasExterior ex on b.id=ex.PersonaId and year(ex.Desde)<=a.Ejercicio and year(ex.Hasta)>=a.ejercicio and ex.FechaBaja is null and ex.NoLiquidaCALDE=0 ";
            sqlstr += "where a.ejercicio=@id) as x) as z) as y ";
            var ejercicio = Context.LiquidacionesMensuales.Find(LiquidacionId);
            BaseDataAccess db = new BaseDataAccess();
            var renglones=db.GetDataTable(sqlstr, db.GetParameter("liq20", LiquidacionId, "id", ejercicio.Periodo.ToString().Substring(0,4)));
            var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/Plantillas/PlantillaF1359.xlsx"));
            var liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int renglon = 2;
                for (int x=0;x<renglones.Rows.Count;x++)
                {
                    var persona = Context.Personas.Find(renglones.Rows[x]["personaid"]);
                    workSheet.Cells[renglon, 1].Value = persona.Cuil;
                    workSheet.Cells[renglon, 2].Value = persona.DNI;
                    workSheet.Cells[renglon, 3].Value = persona.Apellido;
                    workSheet.Cells[renglon, 4].Value = persona.Nombres;
                    workSheet.Cells[renglon, 5].Value = persona.Categoria.Abreviatura;
                    workSheet.Cells[renglon, 6].Value = persona.Unidad.Codigo;
                    workSheet.Cells[renglon, 7].Value = persona.Unidad.Abreviatura;
                    workSheet.Cells[renglon, 8].Value = renglones.Rows[x]["haberescontran"];
                    workSheet.Cells[renglon, 9].Value = renglones.Rows[x]["sac"];
                    workSheet.Cells[renglon, 10].Value = 0;
                    workSheet.Cells[renglon, 11].Value = renglones.Rows[x]["RemuneracionesOtrosEmpleos"];
                    workSheet.Cells[renglon, 12].Value = 0;
                    workSheet.Cells[renglon, 13].Value = 0;
                    workSheet.Cells[renglon, 14].Value = renglones.Rows[x]["RemuneracionComputable"]; ;
                    workSheet.Cells[renglon, 15].Value = 0;
                    workSheet.Cells[renglon, 16].Value = 0;
                    workSheet.Cells[renglon, 17].Value = 0;
                    workSheet.Cells[renglon, 18].Value = renglones.Rows[x]["BrutoAntertico"];
                    workSheet.Cells[renglon, 19].Value = 0;
                    workSheet.Cells[renglon, 20].Value = 0;
                    workSheet.Cells[renglon, 21].Value = 0;
                    workSheet.Cells[renglon, 22].Value = 0;
                    workSheet.Cells[renglon, 23].Value = 0;
                    workSheet.Cells[renglon, 24].Value = 0;
                    workSheet.Cells[renglon, 25].Value = 0;
                    workSheet.Cells[renglon, 26].Value = 0;
                    workSheet.Cells[renglon, 27].Value = 0;
                    workSheet.Cells[renglon, 28].Value = 0;
                    workSheet.Cells[renglon, 29].Value = 0;
                    workSheet.Cells[renglon, 30].Value = 0;
                    workSheet.Cells[renglon, 31].Value = 0;
                    workSheet.Cells[renglon, 32].Value = renglones.Rows[x]["RemuneracionComputable"];
                    workSheet.Cells[renglon, 33].Value = renglones.Rows[x]["Aportes"];
                    workSheet.Cells[renglon, 34].Value = renglones.Rows[x]["AportesOtrosEmpleos"];
                    workSheet.Cells[renglon, 35].Value = 0;
                    workSheet.Cells[renglon, 36].Value = 0;
                    workSheet.Cells[renglon, 37].Value = 0;
                    workSheet.Cells[renglon, 38].Value = renglones.Rows[x]["ObraSocial"];
                    workSheet.Cells[renglon, 39].Value = renglones.Rows[x]["ObraSocialOtrosEmpleos"];
                    workSheet.Cells[renglon, 40].Value = renglones.Rows[x]["Sindicato"];
                    workSheet.Cells[renglon, 41].Value = renglones.Rows[x]["SindicatoOtrosEmpleos"];
                    workSheet.Cells[renglon, 42].Value = renglones.Rows[x]["MedicinaPrepaga"];
                    workSheet.Cells[renglon, 43].Value = renglones.Rows[x]["Seguros"];
                    workSheet.Cells[renglon, 44].Value = renglones.Rows[x]["segurosmixtos"];
                    workSheet.Cells[renglon, 45].Value = 0;
                    workSheet.Cells[renglon, 46].Value = renglones.Rows[x]["GastosSepelio"];
                    workSheet.Cells[renglon, 47].Value = 0;
                    workSheet.Cells[renglon, 48].Value = renglones.Rows[x]["Donaciones"];
                    workSheet.Cells[renglon, 49].Value = renglones.Rows[x]["Alquileres"];
                    workSheet.Cells[renglon, 50].Value = 0;
                    workSheet.Cells[renglon, 51].Value = renglones.Rows[x]["HonorariosMedicos"];
                    workSheet.Cells[renglon, 52].Value = renglones.Rows[x]["Intereses"];
                    workSheet.Cells[renglon, 53].Value = 0;
                    workSheet.Cells[renglon, 54].Value = renglones.Rows[x]["ServicioDomestico"];
                    workSheet.Cells[renglon, 55].Value = 0;
                    workSheet.Cells[renglon, 56].Value = 0;
                    workSheet.Cells[renglon, 57].Value = renglones.Rows[x]["OtrasDeducciones"];
                    workSheet.Cells[renglon, 58].Value = renglones.Rows[x]["segurosretiroprivado"];
                    workSheet.Cells[renglon, 59].Value = renglones.Rows[x]["indumentaria"];
                    workSheet.Cells[renglon, 60].Value = renglones.Rows[x]["gastoseducacion"];
                    workSheet.Cells[renglon, 61].Value = renglones.Rows[x]["AlquileresInmuebles10Porciento"];
                    workSheet.Cells[renglon, 62].Value = 0;
                    workSheet.Cells[renglon, 63].Value = 0;
                    workSheet.Cells[renglon, 64].Value = renglones.Rows[x]["TotalDeducciones"];
                    workSheet.Cells[renglon, 65].Value = renglones.Rows[x]["GananciaNoImponible"];
                    workSheet.Cells[renglon, 66].Value = renglones.Rows[x]["cargafamilia"];
                    workSheet.Cells[renglon, 67].Value = renglones.Rows[x]["DeduccionEspecial"];
                    workSheet.Cells[renglon, 68].Value = renglones.Rows[x]["DoceAvaParteDeduccionAdicional"];
                    workSheet.Cells[renglon, 69].Value = 0;
                    workSheet.Cells[renglon, 70].Value = renglones.Rows[x]["TotalDeduccionesEspeciales"];
                    workSheet.Cells[renglon, 71].Value = renglones.Rows[x]["GananciaNetaSujetaImpuesto"];
                    workSheet.Cells[renglon, 72].Value = renglones.Rows[x]["alicuota"];
                    workSheet.Cells[renglon, 73].Value = renglones.Rows[x]["ImpuestoDeterminado"];
                    workSheet.Cells[renglon, 74].Value = renglones.Rows[x]["pagomenosreinte"];
                    workSheet.Cells[renglon, 75].Value = renglones.Rows[x]["ImpuestoRetenidoCedular"];
                    workSheet.Cells[renglon, 76].Value = renglones.Rows[x]["pagoacuentaart8"];
                    workSheet.Cells[renglon, 77].Value = renglones.Rows[x]["PagoACuenta"];
                    workSheet.Cells[renglon, 78].Value = renglones.Rows[x]["APagar"];
                    renglon = renglon + 1;
                }
                var existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Orden == 44);
                if (existente == null)
                {
                    var anexo = new LiquidacionesAnexosDGAF();
                    anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 44);
                    anexo.DPTO = false;
                    anexo.DGAF = false;
                    anexo.Organismos = true;
                    anexo.NombreArchivo = "Planilla Discriminacion Formulario 1359.xlsx";
                    anexo.Excel = package.GetAsByteArray();
                    anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                    anexo.FechaHoraGeneracion = DateTime.Now;
                    Context.LiquidacionesAnexosDGAF.Add(anexo);
                }
                else
                {
                    existente.Excel = package.GetAsByteArray();
                    existente.NombreArchivo = "Planilla Analisis Impuesto a los Ingresos Personales.xlsx";
                    existente.FechaHoraGeneracion = DateTime.Now;
                    Context.LiquidacionesAnexosDGAF.Update(existente);
                }
                return;
            }
        }
        public void CalculaGanancias(int Anexo, int LiquidacionId)
        {
            var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/Plantillas/PlantillaGanancias.xlsx"));
            var codigo73 = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == LiquidacionId && x.Concepto.Codigo == 73);
            var liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                var Personas = Context.CertificacionesGanancias.Where(x => x.LiquidacionMensual.Id == LiquidacionId).OrderBy(x => x.Persona.Cuil);
                int renglon = 2;
                foreach (var persona in Personas)
                {
                    workSheet.Cells[renglon, 1].Value = persona.Persona.Cuil;
                    workSheet.Cells[renglon, 2].Value = persona.Persona.DNI;
                    workSheet.Cells[renglon, 3].Value = persona.Persona.Apellido;
                    workSheet.Cells[renglon, 4].Value = persona.Persona.Nombres;
                    workSheet.Cells[renglon, 5].Value = persona.Persona.Categoria.Abreviatura;
                    workSheet.Cells[renglon, 6].Value = persona.Persona.Unidad.Codigo;
                    workSheet.Cells[renglon, 7].Value = persona.Persona.Unidad.Abreviatura;
                    workSheet.Cells[renglon, 8].Value = persona.Haberes;
                    workSheet.Cells[renglon, 9].Value = persona.RetribucionesNoHabituales;
                    workSheet.Cells[renglon, 10].Value = persona.ProrrateoSAC;
                    workSheet.Cells[renglon, 11].Value = persona.SAC1;
                    workSheet.Cells[renglon, 12].Value = persona.SAC2;
                    workSheet.Cells[renglon, 13].Value = persona.RemuneracionesOtrosEmpleos;
                    workSheet.Cells[renglon, 14].Value = persona.RemuneracionComputable;
                    workSheet.Cells[renglon, 15].Value = persona.Aportes;
                    workSheet.Cells[renglon, 16].Value = persona.ObraSocial;
                    workSheet.Cells[renglon, 17].Value = persona.Sindicato;
                    workSheet.Cells[renglon, 18].Value = persona.AportesOtrosEmpleos;
                    workSheet.Cells[renglon, 19].Value = persona.ObraSocialOtrosEmpleos;
                    workSheet.Cells[renglon, 20].Value = persona.SindicatoOtrosEmpleos;
                    workSheet.Cells[renglon, 21].Value = persona.MedicinaPrepaga;
                    workSheet.Cells[renglon, 22].Value = persona.Seguros;
                    workSheet.Cells[renglon, 23].Value = persona.SegurosMixtos;
                    workSheet.Cells[renglon, 24].Value = persona.SegurosRetiroPrivado;
                    workSheet.Cells[renglon, 25].Value = persona.GastosSepelio;
                    workSheet.Cells[renglon, 26].Value = persona.Donaciones;
                    workSheet.Cells[renglon, 27].Value = persona.HonorariosMedicos;
                    workSheet.Cells[renglon, 28].Value = persona.Intereses;
                    workSheet.Cells[renglon, 29].Value = persona.ServicioDomestico;
                    workSheet.Cells[renglon, 30].Value = persona.Alquileres;
                    workSheet.Cells[renglon, 31].Value = persona.Indumentaria;
                    workSheet.Cells[renglon, 32].Value = persona.Viaticos;
                    workSheet.Cells[renglon, 33].Value = persona.GastosEducacion;
                    workSheet.Cells[renglon, 34].Value = persona.OtrasDeducciones;
                    workSheet.Cells[renglon, 35].Value = persona.TotalDeducciones;
                    workSheet.Cells[renglon, 36].Value = persona.GananciaNoImponible;
                    workSheet.Cells[renglon, 37].Value = persona.DeduccionEspecial;
                    workSheet.Cells[renglon, 38].Value = persona.Esposa;
                    workSheet.Cells[renglon, 39].Value = persona.Hijos;
                    workSheet.Cells[renglon, 40].Value = persona.DoceAvaParteDeduccionAdicional;
                    workSheet.Cells[renglon, 41].Value = persona.TotalDeduccionesEspeciales;
                    workSheet.Cells[renglon, 42].Value = persona.GananciaNetaSujetaImpuesto;
                    workSheet.Cells[renglon, 43].Value = persona.Alicuota;
                    workSheet.Cells[renglon, 44].Value = persona.ImpuestoDeterminado;
                    workSheet.Cells[renglon, 45].Value = persona.ImpuestoRetenido;
                    workSheet.Cells[renglon, 46].Value = persona.PagoACuenta;
                    workSheet.Cells[renglon, 47].Value = persona.PagoACuentaArt8;
                    workSheet.Cells[renglon, 48].Value = persona.APagar;
                    workSheet.Cells[renglon, 49].Value = persona.Persona.Baja;
                    workSheet.Cells[renglon, 50].Value = persona.Persona.BajaReal;
                    workSheet.Cells[renglon, 55].Value = persona.AportesAlCapitalSocial;
                    workSheet.Cells[renglon, 56].Value = persona.BrutoAntertico;
                    var total=(persona.ImpuestoDeterminado+persona.Reintegrado)- (persona.PagoACuenta + persona.ImpuestoRetenido + persona.PagoACuentaArt8);
                    if (total < 0)
                    {
                        workSheet.Cells[renglon, 58].Value = total * -1;
                    }
                    else
                    {
                        workSheet.Cells[renglon, 57].Value = total;
                    }   
                    if (persona.UltimaPresentacion == null)
                    {
                        workSheet.Cells[renglon, 51].Value = "No Posee";
                        workSheet.Cells[renglon, 54].Value = "NO";
                    }
                    else
                    {
                        workSheet.Cells[renglon, 51].Value = persona.UltimaPresentacion.FechaPresentacion.ToString("dd/MM/yyyy");
                        if (persona.EmpleadorAgenteRetencion != null)
                        {
                            if (persona.EmpleadorAgenteRetencion.AgenteRetencion == true)
                            {
                                workSheet.Cells[renglon, 54].Value = "SI";
                            }
                            else
                            {
                                workSheet.Cells[renglon, 54].Value = "NO";
                            }
                        }
                        else
                        {
                            workSheet.Cells[renglon, 54].Value = "NO";
                        }
                    }
                    if (persona.LiquidacionPersona.Unidad.ExcentoGanancias == true)
                    {
                        workSheet.Cells[renglon, 52].Value = "SI";
                    }
                    else
                    {
                        workSheet.Cells[renglon, 52].Value = "NO";
                    }
                    var buscacodigo73 = codigo73.Count(x => x.Persona.Id == persona.LiquidacionPersona.Id);
                    if (buscacodigo73 > 0)
                    {
                        workSheet.Cells[renglon, 53].Value = "SI";
                    }
                    else
                    {
                        workSheet.Cells[renglon, 53].Value = "NO";
                    }
                    renglon = renglon + 1;
                }
                var existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Orden == 41);
                if (existente == null)
                {
                    var anexo = new LiquidacionesAnexosDGAF();
                    anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 41);
                    anexo.DPTO = false;
                    anexo.DGAF = false;
                    anexo.Organismos = true;
                    anexo.NombreArchivo = "Planilla Analisis Impuesto a los Ingresos Personales.xlsx";
                    anexo.Excel = package.GetAsByteArray();
                    anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                    anexo.FechaHoraGeneracion = DateTime.Now;
                    Context.LiquidacionesAnexosDGAF.Add(anexo);
                }
                else
                {
                    existente.Excel = package.GetAsByteArray();
                    existente.NombreArchivo = "Planilla Analisis Impuesto a los Ingresos Personales.xlsx";
                    existente.FechaHoraGeneracion = DateTime.Now;
                    Context.LiquidacionesAnexosDGAF.Update(existente);
                }
                return;
            }
        }
        public void CalculaIOSFA(int Anexo, int LiquidacionId)
        {
            var existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Orden == Anexo);
            StringBuilder str = new StringBuilder();
            var liquidacionactual = Context.LiquidacionesMensuales.Find(LiquidacionId);
            int LiquidacionAnteriorId = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Periodo < liquidacionactual.Periodo && x.Tipo.Principal == true).Id;
            var bajas = Context.LiquidacionesPersonas
                .Where(x => x.Liquidacion.Id == LiquidacionAnteriorId && Context.LiquidacionesPersonas.Count(z => z.Persona.Id == x.Persona.Id && z.Liquidacion.Id == LiquidacionId) == 0);
            var altas = Context.LiquidacionesPersonas
                .Where(x => x.Liquidacion.Id == LiquidacionId && Context.LiquidacionesPersonas.Count(z => z.Persona.Id == x.Persona.Id && z.Liquidacion.Id == LiquidacionAnteriorId) == 0);
            var renglones = Context.LiquidacionesRenglones
                .Where(x => x.Liquidacion.Id == LiquidacionId && x.NoPresupuestario == false && (x.Concepto.Haber == true || x.Concepto.Codigo == 940 || x.Concepto.Codigo == 10001))
                .GroupBy(v => v.Persona.Persona.Id)
                .Select(y => new { Id = y.Key, Remunerativo = y.Sum(d => d.Concepto.Remunerativo == true && d.Concepto.Haber == true ? d.Importe : 0), Bruto = y.Sum(d => d.Concepto.Haber == true ? d.Importe : 0), Aporte = y.Sum(d => d.Concepto.Codigo == 840 ? d.Importe : 0), Contribucion = y.Sum(d => d.Concepto.Codigo == 10001 ? d.Importe : 0) });

            decimal c300 = 0, c310 = 0, c320 = 0, c330 = 0;
            int cant300 = 0, cant310 = 0, cant320 = 0, cant330 = 0;
            string ImporteContribucion, ConceptoContribucion, TipoDocumento, NroDocumento, CUIT, Sexo, Apellido, Nombres, FechaNacimiento, NOU, Grado, GradoTipo, Destino, FechaIngreso, FechaLiquidacion, HaberRemunerativo, HaberBruto, Concepto, ImporteDescuento, PorcentajeDescuento, PeriodoDevengado, NumeroSolicitud, Nota, Rechazado, MotivoRechazo;
            var liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
            Rechazado = "N";
            MotivoRechazo = common.padr("", 50);
            Nota = common.padr(liquidacion.Nombre, 50);
            PeriodoDevengado = Convert.ToDateTime(liquidacion.FechaPeriodoInicio).ToString("yyyyMMdd");
            FechaLiquidacion = Convert.ToDateTime(liquidacion.FechaPublicacionDGAF).ToString("yyyyMMdd");
            TipoDocumento = "1";
            NumeroSolicitud = common.padr("", 9);
            foreach (var renglon in renglones)
            {
                if (renglon != null)
                {
                    var persona = Context.Personas.Find(renglon.Id);
                    var renglonlista = renglon;
                    HaberRemunerativo = common.padl0p(renglon.Remunerativo, 10, 2);
                    HaberBruto = common.padl0p(renglon.Bruto, 10, 2);
                    ImporteDescuento = common.padl0p(renglon.Aporte, 10, 2);
                    ImporteContribucion = common.padl0p(renglon.Contribucion, 10, 2);
                    NroDocumento = common.padl0(persona.DNI.ToString(), 8);
                    CUIT = persona.Cuil;
                    Apellido = common.padr(persona.Apellido, 40);
                    Nombres = common.padr(persona.Nombres, 40);
                    if (persona.Sexo == null)
                    {
                        AddPageAlerts(PageAlertType.Error, "DNI " + persona.DNI.ToString() + " con Sexo Erronero !!!");
                        return;
                    }
                    else
                    {
                        Sexo = persona.Sexo.Nombre.Substring(0, 1);
                    }
                    FechaNacimiento = Convert.ToDateTime(persona.FechaNacimiento).ToString("yyyyMMdd");
                    NOU = common.padl0(persona.NOU.ToString(), 12);
                    Grado = common.padr(persona.Categoria.Abreviatura, 10);
                    Destino = common.padr(persona.Unidad.Abreviatura, 10);
                    GradoTipo = persona.Categoria.Escalafon.Civil == true || persona.Categoria.Escalafon.Docente == true ? "C" : "M";
                    Destino = common.padr(persona.Unidad.Abreviatura, 10);
                    FechaIngreso = Convert.ToDateTime(persona.FechaIngreso).ToString("yyyyMMdd");
                    if (liquidacion.Tipo.Id == 3)
                    {
                        Concepto = "310";
                        ConceptoContribucion = "330";
                        c310 = c310 + renglon.Aporte;
                        cant310 = cant310 + 1;
                        c330 = c330 + renglon.Contribucion;
                        cant330 = cant330 + 1;
                    }
                    else
                    {
                        Concepto = "300";
                        ConceptoContribucion = "320";
                        c300 = c300 + renglon.Aporte;
                        cant300 = cant300 + 1;
                        c320 = c320 + renglon.Contribucion;
                        cant320 = cant320 + 1;
                    }
                    string Renglon = "";
                    Renglon += TipoDocumento;
                    Renglon += NroDocumento;
                    Renglon += CUIT;
                    Renglon += Sexo;
                    Renglon += Apellido;
                    Renglon += Nombres;
                    Renglon += FechaNacimiento;
                    Renglon += NOU;
                    Renglon += Grado;
                    Renglon += GradoTipo;
                    Renglon += Destino;
                    Renglon += FechaIngreso;
                    Renglon += FechaLiquidacion;
                    Renglon += HaberRemunerativo;
                    Renglon += HaberBruto;
                    Renglon += Concepto;
                    Renglon += ImporteDescuento;
                    Renglon += "08.00";
                    Renglon += PeriodoDevengado;
                    Renglon += NumeroSolicitud;
                    Renglon += Nota;
                    Renglon += Rechazado;
                    Renglon += MotivoRechazo;
                    str.AppendLine(Renglon);
                    Renglon = "";
                    Renglon += TipoDocumento;
                    Renglon += NroDocumento;
                    Renglon += CUIT;
                    Renglon += Sexo;
                    Renglon += Apellido;
                    Renglon += Nombres;
                    Renglon += FechaNacimiento;
                    Renglon += NOU;
                    Renglon += Grado;
                    Renglon += GradoTipo;
                    Renglon += Destino;
                    Renglon += FechaIngreso;
                    Renglon += FechaLiquidacion;
                    Renglon += HaberRemunerativo;
                    Renglon += HaberBruto;
                    Renglon += ConceptoContribucion;
                    Renglon += ImporteContribucion;
                    Renglon += "08.00";
                    Renglon += PeriodoDevengado;
                    Renglon += NumeroSolicitud;
                    Renglon += Nota;
                    Renglon += Rechazado;
                    Renglon += MotivoRechazo;
                    str.AppendLine(Renglon);
                }
            }
            StringBuilder straportestotal = new StringBuilder();
            straportestotal.AppendLine("300" + common.padl0(cant300.ToString(), 6) + common.padl0p(c300, 12, 2));
            straportestotal.AppendLine("310" + common.padl0(cant310.ToString(), 6) + common.padl0p(c310, 12, 2));
            straportestotal.AppendLine("320" + common.padl0(cant320.ToString(), 6) + common.padl0p(c320, 12, 2));
            straportestotal.AppendLine("330" + common.padl0(cant330.ToString(), 6) + common.padl0p(c330, 12, 2));
            StringBuilder strAltas = new StringBuilder();
            foreach (var alta in altas)
            {
                NroDocumento = common.padl0(alta.Persona.DNI.ToString(), 8);
                CUIT = alta.Persona.Cuil;
                Sexo = "";
                if (alta.Persona.Sexo == null)
                {
                    AddPageAlerts(PageAlertType.Error, "DNI " + alta.Persona.DNI.ToString() + " con Sexo Erronero !!!");
                    return;
                }
                else
                {
                    Sexo = alta.Persona.Sexo.Nombre.Substring(0, 1);
                }
                Apellido = common.padr(alta.Persona.Apellido, 40);
                Nombres = common.padr(alta.Persona.Nombres, 40);
                FechaNacimiento = Convert.ToDateTime(alta.Persona.FechaNacimiento).ToString("yyyyMMdd");
                NOU = common.padl0(alta.Persona.NOU.ToString(), 12);
                Grado = common.padr(alta.Persona.Categoria.Abreviatura, 10);
                Destino = common.padr(alta.Persona.Unidad.Abreviatura, 10);
                GradoTipo = alta.Persona.Categoria.Escalafon.Civil == true || alta.Persona.Categoria.Escalafon.Docente == true ? "C" : "M";
                Destino = common.padr(alta.Persona.Unidad.Abreviatura, 10);
                FechaIngreso = Convert.ToDateTime(alta.Persona.FechaIngreso).ToString("yyyyMMdd");
                string Provincia = common.padr(alta.Persona.Unidad.Provincia.Nomnre, 30);
                string Localidad = common.padr(alta.Persona.Unidad.Localidad, 30);
                string CP = common.padr(alta.Persona.Unidad.CodigoPostal.ToString(), 6);
                string Calle = common.padr(alta.Persona.Unidad.Calle, 40);
                string Numero = common.padr(alta.Persona.Unidad.Numero, 6);
                string Opcional = "                                                     ";
                strAltas.AppendLine(TipoDocumento + NroDocumento + CUIT + Sexo + Apellido + Nombres + FechaNacimiento + NOU + Grado + GradoTipo + Destino + FechaIngreso + Provincia + Localidad + CP + Calle + Numero + Opcional);
            }
            StringBuilder strBajas = new StringBuilder();
            foreach (var baja in bajas)
            {
                NroDocumento = common.padl0(baja.Persona.DNI.ToString(), 8);
                CUIT = baja.Persona.Cuil;
                Sexo = "";
                Apellido = common.padr(baja.Persona.Apellido, 40);
                Nombres = common.padr(baja.Persona.Nombres, 40);
                FechaNacimiento = Convert.ToDateTime(baja.Persona.FechaNacimiento).ToString("yyyyMMdd");
                NOU = common.padl0(baja.Persona.NOU.ToString(), 12);
                string FechaBaja = Convert.ToDateTime(baja.Persona.Baja).ToString("yyyyMMdd");
                string MotivoBaja = "No Especificado";
                if (baja.Persona.TipoBaja != null)
                {
                    MotivoBaja = common.padr(baja.Persona.TipoBaja.Nombre, 40);
                }
                FechaLiquidacion = Convert.ToDateTime(liquidacion.FechaPublicacionDGAF).ToString("yyyyMMdd");
                strBajas.AppendLine(TipoDocumento + NroDocumento + CUIT + Sexo + Apellido + Nombres + FechaNacimiento + NOU + FechaBaja + MotivoBaja + FechaLiquidacion);
            }
            if (existente == null)
            {
                var anexo = new LiquidacionesAnexosDGAF();
                anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == Anexo);
                anexo.DPTO = false;
                anexo.DGAF = false;
                anexo.Organismos = true;
                anexo.NombreArchivo = "IOSFA (Aportes).TXT";
                anexo.Binario = Encoding.UTF8.GetBytes(str.ToString());
                anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                anexo.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Add(anexo);
            }
            else
            {
                existente.Binario = Encoding.UTF8.GetBytes(str.ToString());
                existente.NombreArchivo = "IOSFA (Aportes).TXT";
                existente.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Update(existente);
            }
            existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Orden == 26);
            if (existente == null)
            {
                var anexo = new LiquidacionesAnexosDGAF();
                anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 26);
                anexo.DPTO = false;
                anexo.DGAF = false;
                anexo.Organismos = true;
                anexo.NombreArchivo = "IOSFA (Aportes Total).TXT";
                anexo.Binario = Encoding.UTF8.GetBytes(straportestotal.ToString());
                anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                anexo.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Add(anexo);
            }
            else
            {
                existente.Binario = Encoding.UTF8.GetBytes(straportestotal.ToString());
                existente.NombreArchivo = "IOSFA (Aportes Total).TXT";
                existente.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Update(existente);
            }
            existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Orden == 27);
            if (existente == null)
            {
                var anexo = new LiquidacionesAnexosDGAF();
                anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 27);
                anexo.DPTO = false;
                anexo.DGAF = false;
                anexo.Organismos = true;
                anexo.NombreArchivo = "IOSFA (Aportes Altas).TXT";
                anexo.Binario = Encoding.UTF8.GetBytes(strAltas.ToString());
                anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                anexo.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Add(anexo);
            }
            else
            {
                existente.Binario = Encoding.UTF8.GetBytes(strAltas.ToString());
                existente.NombreArchivo = "IOSFA (Aportes Altas).TXT";
                existente.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Update(existente);
            }
            existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Orden == 28);
            if (existente == null)
            {
                var anexo = new LiquidacionesAnexosDGAF();
                anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 28);
                anexo.DPTO = false;
                anexo.DGAF = false;
                anexo.Organismos = true;
                anexo.NombreArchivo = "IOSFA (Aportes Bajas).TXT";
                anexo.Binario = Encoding.UTF8.GetBytes(strBajas.ToString());
                anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                anexo.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Add(anexo);
            }
            else
            {
                existente.Binario = Encoding.UTF8.GetBytes(strBajas.ToString());
                existente.NombreArchivo = "IOSFA (Aportes Bajas).TXT";
                existente.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Update(existente);
            }
        }
        public void CalculaIAF(int LiquidacionId)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
            int LiquidacionAnteriorId = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Periodo < liquidacion.Periodo && x.Tipo.Principal == true).Id;
            StringBuilder DatosVoluntarios = new StringBuilder(), DatosArticulo11 = new StringBuilder(), DatosPermanentes = new StringBuilder(), AportesVoluntarios = new StringBuilder(), AportesArticulo11 = new StringBuilder(), AportesPermanentes = new StringBuilder(), ReintegrosArticulo11 = new StringBuilder(), ReintegrosVoluntarios = new StringBuilder(), ReintegrosPermententes = new StringBuilder();
            var altas = Context.LiquidacionesPersonas
                .Where(x => x.Categoria.CodigoIAF > 0 && x.Liquidacion.Id == LiquidacionId && x.Persona.Categoria.Escalafon.Militar == true && Context.LiquidacionesPersonas.Count(z => z.Persona.Id == x.Persona.Id && z.Liquidacion.Id == LiquidacionAnteriorId) == 0);
            ProcesaMovimientosIAF("1", ref DatosVoluntarios, ref DatosPermanentes, ref DatosArticulo11, altas, LiquidacionId);
            if (liquidacion.Tipo.Principal == true)
            {
                var modificaciones = Context.LiquidacionesPersonas
                        .Where(x => x.Categoria.CodigoIAF > 0 && x.Liquidacion.Id == LiquidacionId && Context.LiquidacionesPersonas.Count(z => z.Liquidacion.Id == LiquidacionAnteriorId && (x.Categoria.Id != z.Categoria.Id || x.Unidad.Id != z.Unidad.Id)) > 0);
                ProcesaMovimientosIAF("3", ref DatosVoluntarios, ref DatosPermanentes, ref DatosArticulo11, modificaciones, LiquidacionId);
                var bajas = Context.LiquidacionesPersonas
                    .Where(x => x.Categoria.CodigoIAF > 0 && x.Liquidacion.Id == LiquidacionAnteriorId && x.Persona.Categoria.Escalafon.Militar == true && Context.LiquidacionesPersonas.Count(z => z.Persona.Id == x.Persona.Id && z.Liquidacion.Id == LiquidacionId) == 0);
                ProcesaMovimientosIAF("2", ref DatosVoluntarios, ref DatosPermanentes, ref DatosArticulo11, bajas, LiquidacionId);
            }
            var existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Id == 23);
            if (DatosPermanentes != null)
            {
                if (existente == null && DatosPermanentes != null)
                {
                    var anexo = new LiquidacionesAnexosDGAF();
                    anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Id == 23);
                    anexo.DPTO = false;
                    anexo.DGAF = false;
                    anexo.Organismos = true;
                    anexo.Binario = Encoding.UTF8.GetBytes(DatosPermanentes.ToString());
                    anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                    anexo.FechaHoraGeneracion = DateTime.Now;
                    anexo.NombreArchivo = "PE" + anexo.Liquidacion.Periodo.ToString().Substring(2, 4) + "01.TXT";
                    Context.LiquidacionesAnexosDGAF.Add(anexo);
                }
                else
                {
                    existente.Binario = Encoding.UTF8.GetBytes(DatosPermanentes.ToString());
                    existente.FechaHoraGeneracion = DateTime.Now;
                    Context.LiquidacionesAnexosDGAF.Update(existente);
                }
            }
            existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Id == 26);
            if (DatosArticulo11 != null)
            {
                if (existente == null)
                {
                    var anexo = new LiquidacionesAnexosDGAF();
                    anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Id == 26);
                    anexo.DPTO = false;
                    anexo.DGAF = false;
                    anexo.Organismos = true;
                    anexo.Binario = Encoding.UTF8.GetBytes(DatosArticulo11.ToString());
                    anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                    anexo.FechaHoraGeneracion = DateTime.Now;
                    anexo.NombreArchivo = "DE" + anexo.Liquidacion.Periodo.ToString().Substring(2, 4) + "03.TXT";
                    Context.LiquidacionesAnexosDGAF.Add(anexo);
                }
                else
                {
                    existente.Binario = Encoding.UTF8.GetBytes(DatosArticulo11.ToString());
                    existente.FechaHoraGeneracion = DateTime.Now;
                    Context.LiquidacionesAnexosDGAF.Update(existente);
                }
            }
            if (DatosVoluntarios != null)
            {
                existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Id == 29);
                if (existente == null)
                {
                    var anexo = new LiquidacionesAnexosDGAF();
                    anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Id == 29);
                    anexo.DPTO = false;
                    anexo.DGAF = false;
                    anexo.Organismos = true;
                    anexo.Binario = Encoding.UTF8.GetBytes(DatosVoluntarios.ToString());
                    anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                    anexo.FechaHoraGeneracion = DateTime.Now;
                    anexo.NombreArchivo = "DE" + anexo.Liquidacion.Periodo.ToString().Substring(2, 4) + "01.TXT";
                    Context.LiquidacionesAnexosDGAF.Add(anexo);
                }
                else
                {
                    existente.Binario = Encoding.UTF8.GetBytes(DatosVoluntarios.ToString());
                    existente.FechaHoraGeneracion = DateTime.Now;
                    Context.LiquidacionesAnexosDGAF.Update(existente);
                }
            }
            var aportes = Context.LiquidacionesPersonas
                .Where(x => x.Persona != null && x.Categoria.CodigoIAF > 0 && x.Liquidacion.Id == LiquidacionId && x.Categoria.Escalafon.Militar == true);
            string Tipo;
            string Fill1 = "00";
            foreach (var renglon in aportes)
            {
                string Fecha1 = renglon.Liquidacion.FechaPeriodoInicio.ToString("yyyyMM10");
                string Fecha2 = renglon.Liquidacion.FechaPeriodoInicio.ToString("yyyyMM01");
                string Fecha3 = renglon.Liquidacion.FechaPeriodoInicio.ToString("yyyyMM23");
                string Dni = common.padl0(renglon.Persona.DNI.ToString(), 9);
                string Nou = common.padl0(renglon.Persona.NOU.ToString(), 8);
                var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == renglon.Id && x.NoPresupuestario == false);
                decimal Contribuciones = renglones.Where(x => x.Concepto.Codigo == 10002).Sum(x => x.Importe);
                string ContribucionPatronal = common.padl0d(Contribuciones, 15, 2);
                string ReintegrosContribuciones = common.padl0d(0, 15, 2);
                if (Contribuciones <= 0)
                {
                    ContribucionPatronal = common.padl0d(0, 15, 2);
                    ReintegrosContribuciones = common.padl0d(Math.Abs(Contribuciones), 15, 2);
                }
                decimal ValorAportesPersonales = renglones.Where(x => x.Concepto.Entidad.CodigoSLU == "42.2" && x.Concepto.Signo == 2).Sum(x => x.Importe);
                string AportesPersonales = common.padl0d(ValorAportesPersonales, 15, 2);
                decimal ValorReintegrosPersonales = renglones.Where(x => x.Concepto.Entidad.CodigoSLU == "42.2" && x.Concepto.Signo == 1).Sum(x => x.Importe);
                string ReintegrosPersonales = common.padl0d(ValorReintegrosPersonales, 15, 2);
                var valorremunerativo = renglones.Where(x => x.Concepto.Haber == true && x.Concepto.Remunerativo == true).Sum(x => x.Importe * (x.Concepto.Signo == 1 ? 1 : -1));
                string Remunerativo = common.padl0d(valorremunerativo<0?0:valorremunerativo, 13, 2);
                var valornoremunerativo = renglones.Where(x => x.Concepto.Haber == true && x.Concepto.Remunerativo == false).Sum(x => x.Importe * (x.Concepto.Signo == 1 ? 1 : -1));
                string NoRemunerativo = common.padl0d(valornoremunerativo<0?0:valornoremunerativo, 15, 2);
                decimal valorneto = renglones.Sum(x => x.Importe * (((x.Concepto.Haber == true && x.Concepto.Signo == 1) || (x.Concepto.Debe == true && x.Concepto.Signo == 1)) ? 1 : ((x.Concepto.Debe == true && x.Concepto.Signo == 2) || (x.Concepto.Haber == true && x.Concepto.Signo == 2)) ? -1 : 0));
                string Neto = common.padl0d(renglones.Sum(x => x.Importe * (((x.Concepto.Haber == true && x.Concepto.Signo == 1) || (x.Concepto.Debe == true && x.Concepto.Signo == 1)) ? 1 : ((x.Concepto.Debe == true && x.Concepto.Signo == 2) || (x.Concepto.Haber == true && x.Concepto.Signo == 2)) ? -1 : 0)), 13, 2);
                if (valorneto < 0)
                {
                    Remunerativo = common.padl0d(ValorAportesPersonales * 100 / 11, 13, 2);
                    NoRemunerativo = common.padl0d(0, 15, 2);
                    Neto = common.padl0d((ValorAportesPersonales * 100 / 11) - ValorAportesPersonales, 13, 2);
                }
                if (ValorAportesPersonales <= 0)
                {
                    AportesPersonales = "00000000000000000";
                }
                if (Contribuciones <= 0)
                {
                    ContribucionPatronal = "00000000000000000";
                }
                if (("2209,2210,2211,2212,2213,2401,2402,2403,2405,2406,2410").IndexOf(renglon.Categoria.CodigoCGE.ToString()) >= 0)
                {
                    Tipo = "13";
                    if (ValorAportesPersonales > 0 || Contribuciones > 0)
                    {
                        AportesVoluntarios.AppendLine(Fecha1 + Dni + Nou + Tipo + Remunerativo + NoRemunerativo + AportesPersonales + ContribucionPatronal + Fill1 + Fecha2 + Fecha3 + Neto + Fill1);
                    }
                    if (ValorReintegrosPersonales > 0)
                    {
                        ReintegrosVoluntarios.AppendLine(Fecha1 + Dni + Nou + Tipo + Remunerativo + NoRemunerativo + ReintegrosPersonales + ReintegrosContribuciones + Fill1 + Fecha2 + Fecha3 + Neto + Fill1);
                    }
                }
                else
                {
                    if (renglon.Persona.Planta.Id == 1)
                    {
                        Tipo = "13";
                        if (ValorAportesPersonales > 0 || Contribuciones > 0)
                        {
                            AportesArticulo11.AppendLine(Fecha1 + Dni + Nou + Tipo + Remunerativo + NoRemunerativo + AportesPersonales + ContribucionPatronal + Fill1 + Fecha2 + Fecha3 + Neto + Fill1);
                        }
                        if (ValorReintegrosPersonales > 0)
                        {
                            ReintegrosArticulo11.AppendLine(Fecha1 + Dni + Nou + Tipo + Remunerativo + NoRemunerativo + ReintegrosPersonales + ReintegrosContribuciones + Fill1 + Fecha2 + Fecha3 + Neto + Fill1);
                        }
                    }
                    else
                    {
                        Tipo = "11";
                        if (ValorAportesPersonales > 0 || Contribuciones > 0)
                        {
                            AportesPermanentes.AppendLine(Fecha1 + Dni + Nou + Tipo + Remunerativo + NoRemunerativo + AportesPersonales + ContribucionPatronal + Fill1 + Fecha2 + Fecha3 + Neto + Fill1);
                        }
                        if (ValorReintegrosPersonales > 0)
                        {
                            ReintegrosPermententes.AppendLine(Fecha1 + Dni + Nou + Tipo + Remunerativo + NoRemunerativo + ReintegrosPersonales + ReintegrosContribuciones + Fill1 + Fecha2 + Fecha3 + Neto + Fill1);
                        }
                    }
                }
            }
            existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Id == 24);
            if (AportesPermanentes != null)
            {
                if (existente == null)
                {
                    var anexo = new LiquidacionesAnexosDGAF();
                    anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Id == 24);
                    anexo.DPTO = false;
                    anexo.DGAF = false;
                    anexo.Organismos = true;
                    anexo.Binario = Encoding.UTF8.GetBytes(AportesPermanentes.ToString());
                    anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                    anexo.FechaHoraGeneracion = DateTime.Now;
                    if (anexo.Liquidacion.Tipo.SAC == true)
                    {
                        anexo.NombreArchivo = "LE" + anexo.Liquidacion.Periodo.ToString().Substring(2, 4) + "02.TXT";
                    }
                    else
                    {
                        anexo.NombreArchivo = "LE" + anexo.Liquidacion.Periodo.ToString().Substring(2, 4) + "01.TXT";
                    }
                    Context.LiquidacionesAnexosDGAF.Add(anexo);
                }
                else
                {
                    existente.Binario = Encoding.UTF8.GetBytes(AportesPermanentes.ToString());
                    existente.FechaHoraGeneracion = DateTime.Now;
                    Context.LiquidacionesAnexosDGAF.Update(existente);
                }
            }
            existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Id == 25);
            if (ReintegrosPermententes != null)
            {
                if (existente == null)
                {
                    var anexo = new LiquidacionesAnexosDGAF();
                    anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Id == 25);
                    anexo.DPTO = false;
                    anexo.DGAF = false;
                    anexo.Organismos = true;
                    anexo.Binario = Encoding.UTF8.GetBytes(ReintegrosPermententes.ToString());
                    anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                    anexo.FechaHoraGeneracion = DateTime.Now;
                    if (anexo.Liquidacion.Tipo.SAC == true)
                    {
                        anexo.NombreArchivo = "RE" + anexo.Liquidacion.Periodo.ToString().Substring(2, 4) + "02.TXT";
                    }
                    else
                    {
                        anexo.NombreArchivo = "RE" + anexo.Liquidacion.Periodo.ToString().Substring(2, 4) + "01.TXT";
                    }
                    Context.LiquidacionesAnexosDGAF.Add(anexo);
                }
                else
                {
                    existente.Binario = Encoding.UTF8.GetBytes(ReintegrosPermententes.ToString());
                    existente.FechaHoraGeneracion = DateTime.Now;
                    Context.LiquidacionesAnexosDGAF.Update(existente);
                }
            }
            existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Id == 27);
            if (AportesArticulo11 != null)
            {
                if (existente == null)
                {
                    var anexo = new LiquidacionesAnexosDGAF();
                    anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Id == 27);
                    anexo.DPTO = false;
                    anexo.DGAF = false;
                    anexo.Organismos = true;
                    anexo.Binario = Encoding.UTF8.GetBytes(AportesArticulo11.ToString());
                    anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                    anexo.FechaHoraGeneracion = DateTime.Now;
                    if (anexo.Liquidacion.Tipo.SAC == true)
                    {
                        anexo.NombreArchivo = "AE" + anexo.Liquidacion.Periodo.ToString().Substring(2, 4) + "04.TXT";
                    }
                    else
                    {
                        anexo.NombreArchivo = "AE" + anexo.Liquidacion.Periodo.ToString().Substring(2, 4) + "03.TXT";
                    }
                    Context.LiquidacionesAnexosDGAF.Add(anexo);
                }
                else
                {
                    existente.Binario = Encoding.UTF8.GetBytes(AportesArticulo11.ToString());
                    existente.FechaHoraGeneracion = DateTime.Now;
                    Context.LiquidacionesAnexosDGAF.Update(existente);
                }
            }
            existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Id == 28);
            if (ReintegrosArticulo11 != null)
            {
                if (existente == null)
                {
                    var anexo = new LiquidacionesAnexosDGAF();
                    anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Id == 28);
                    anexo.DPTO = false;
                    anexo.DGAF = false;
                    anexo.Organismos = true;
                    anexo.Binario = Encoding.UTF8.GetBytes(ReintegrosArticulo11.ToString());
                    anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                    anexo.FechaHoraGeneracion = DateTime.Now;
                    if (anexo.Liquidacion.Tipo.SAC == true)
                    {
                        anexo.NombreArchivo = "RE" + anexo.Liquidacion.Periodo.ToString().Substring(2, 4) + "02(Art11).TXT";
                    }
                    else
                    {
                        anexo.NombreArchivo = "RE" + anexo.Liquidacion.Periodo.ToString().Substring(2, 4) + "01(Art11).TXT";
                    }
                    Context.LiquidacionesAnexosDGAF.Add(anexo);
                }
                else
                {
                    existente.Binario = Encoding.UTF8.GetBytes(ReintegrosArticulo11.ToString());
                    existente.FechaHoraGeneracion = DateTime.Now;
                    Context.LiquidacionesAnexosDGAF.Update(existente);
                }
            }
            existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Id == 30);
            if (AportesVoluntarios != null)
            {
                if (existente == null)
                {
                    var anexo = new LiquidacionesAnexosDGAF();
                    anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Id == 30);
                    anexo.DPTO = false;
                    anexo.DGAF = false;
                    anexo.Organismos = true;
                    anexo.Binario = Encoding.UTF8.GetBytes(AportesVoluntarios.ToString());
                    anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                    anexo.FechaHoraGeneracion = DateTime.Now;
                    if (anexo.Liquidacion.Tipo.SAC == true)
                    {
                        anexo.NombreArchivo = "AE" + anexo.Liquidacion.Periodo.ToString().Substring(2, 4) + "02.TXT";
                    }
                    else
                    {
                        anexo.NombreArchivo = "AE" + anexo.Liquidacion.Periodo.ToString().Substring(2, 4) + "01.TXT";
                    }
                    Context.LiquidacionesAnexosDGAF.Add(anexo);
                }
                else
                {
                    existente.Binario = Encoding.UTF8.GetBytes(AportesVoluntarios.ToString());
                    existente.FechaHoraGeneracion = DateTime.Now;
                    Context.LiquidacionesAnexosDGAF.Update(existente);
                }
            }
            existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Id == 31);
            if (ReintegrosVoluntarios != null)
            {
                if (existente == null)
                {
                    var anexo = new LiquidacionesAnexosDGAF();
                    anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Id == 31);
                    anexo.DPTO = false;
                    anexo.DGAF = false;
                    anexo.Organismos = true;
                    anexo.Binario = Encoding.UTF8.GetBytes(ReintegrosVoluntarios.ToString());
                    anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                    anexo.FechaHoraGeneracion = DateTime.Now;
                    if (anexo.Liquidacion.Tipo.SAC == true)
                    {
                        anexo.NombreArchivo = "AR" + anexo.Liquidacion.Periodo.ToString().Substring(2, 4) + "02.TXT";
                    }
                    else
                    {
                        anexo.NombreArchivo = "AR" + anexo.Liquidacion.Periodo.ToString().Substring(2, 4) + "01.TXT";
                    }
                    Context.LiquidacionesAnexosDGAF.Add(anexo);
                }
                else
                {
                    existente.Binario = Encoding.UTF8.GetBytes(ReintegrosVoluntarios.ToString());
                    existente.FechaHoraGeneracion = DateTime.Now;
                    Context.LiquidacionesAnexosDGAF.Update(existente);
                }
            }
            Context.SaveChanges();
        }
        void ProcesaMovimientosIAF(string TipoMovimiento, ref StringBuilder DatosVoluntarios, ref StringBuilder DatosPermanentes, ref StringBuilder DatosArticulo11, IQueryable<LiquidacionesPersonas> datos, Int32 LiquidacionId)
        {
            string Periodo = Context.LiquidacionesMensuales.Find(LiquidacionId).Periodo.ToString();
            string TipoDocumento = "1";
            string Fuerza = "1";
            string TipoPersonal = "999";
            foreach (var persona in datos)
            {
                string Dni = common.padl0(persona.Persona.DNI.ToString(), 10);
                string Nou = common.padl0(persona.Persona.NOU.ToString(), 8);
                string Nombre = common.padr(persona.Persona.Apellido.Trim() + ", " + persona.Persona.Nombres.Trim(), 40);
                string FechaNacimiento = persona.Persona.FechaNacimiento.ToString("yyyyMMdd");
                string Sexo = persona.Persona.Sexo.Id.ToString();
                string FechaIngreso = persona.Persona.FechaIngreso.ToString("yyyyMMdd");
                string Domicilio = common.padr(persona.Unidad.Calle + " " + persona.Unidad.Numero, 40);
                string Domicilio2 = new string(' ', 10);
                string Locallidad = common.padr(persona.Unidad.Localidad, 30);
                string Provincia = persona.Unidad.Provincia.CodigoIAF;
                string CodigoPostal = common.padr(persona.Unidad.CodigoPostal, 6);
                string Telefono = common.padr(persona.Unidad.Telefono, 15);
                string Especialidad = "";
                if (persona.Persona.ArmaEspecialidad == null)
                {
                    Especialidad = common.padr(persona.Persona.Categoria.Escalafon.Abreviatura == "A" ? Context.ArmasEspecialidades.Find(1).CodigoIAFOficiales : Context.ArmasEspecialidades.Find(1).CodigoIAFSuboficiales, 3);
                }
                else
                {
                    Especialidad = common.padr(persona.Persona.Categoria.Escalafon.Abreviatura == "A" ? persona.Persona.ArmaEspecialidad.CodigoIAFOficiales : persona.Persona.ArmaEspecialidad.CodigoIAFSuboficiales, 3);
                }
                string Grado = common.padr(persona.Categoria.CodigoIAF.ToString(), 3);
                string FechaEgreso = persona.Persona.Baja == null ? "        " : Convert.ToDateTime(persona.Persona.Baja).ToString("yyyyMMdd");
                string MotivoBaja = persona.Persona.TipoBaja == null ? "   " : common.padr(persona.Persona.TipoBaja.CodigoIAF, 3);
                string FechaIngresoSistema = persona.Liquidacion.FechaPeriodoInicio.ToString("yyyyMMdd") + "  ";
                string Cuil = "";
                try
                {
                    Cuil = persona.Persona.Cuil.ToString().Replace("-", "").Substring(0, 2) + "-" + persona.Persona.Cuil.ToString().Replace("-", "").Substring(2, 8) + "-" + persona.Persona.Cuil.ToString().Replace("-", "").Substring(10, 1);
                }
                catch
                {
                    AddPageAlerts(PageAlertType.Error, "DNI " + persona.Persona.DNI.ToString() + " con Cuil Erronero !!!");
                    return;
                }
                string FechaCorrespondeInformar = DateTime.Today.ToString("yyyyMMdd");
                string FechaBajaSistema = persona.Persona.Baja == null ? "        " : Convert.ToDateTime(persona.Persona.Baja).ToString("yyyyMMdd");
                string CodigoUnidad = common.padr(persona.Unidad.Codigo, 6);
                string EstadoCivil = "1";
                if (persona.Persona.EstadoCivil != null)
                {
                    EstadoCivil = common.padr(persona.Persona.EstadoCivil.Id.ToString(), 1);
                }
                if (persona.Persona.Planta == null)
                {
                    persona.Persona.Planta = Context.TiposPlantas.Find(1);
                    Context.Personas.Update(persona.Persona);
                }
                if (persona.Persona.Planta.Id == 1)
                {
                    DatosArticulo11.AppendLine(Periodo + TipoDocumento + Dni + Nou + Fuerza + TipoMovimiento + Nombre + FechaNacimiento + Sexo + FechaIngreso + Domicilio + Domicilio2 + Locallidad + Provincia + CodigoPostal + Telefono + Especialidad + Grado + TipoPersonal + FechaEgreso + MotivoBaja + FechaIngresoSistema + Cuil + FechaCorrespondeInformar + FechaBajaSistema + CodigoUnidad + EstadoCivil);
                }
                else
                {
                    if (persona.Categoria.Escalafon.Id == 15)
                    {
                        DatosVoluntarios.AppendLine(Periodo + TipoDocumento + Dni + Nou + Fuerza + TipoMovimiento + Nombre + FechaNacimiento + Sexo + FechaIngreso + Domicilio + Domicilio2 + Locallidad + Provincia + CodigoPostal + Telefono + Especialidad + Grado + TipoPersonal + FechaEgreso + MotivoBaja + FechaIngresoSistema + Cuil + FechaCorrespondeInformar + FechaBajaSistema + CodigoUnidad + EstadoCivil);
                    }
                    else
                    {
                        DatosPermanentes.AppendLine(Periodo + TipoDocumento + Dni + Nou + Fuerza + TipoMovimiento + Nombre + FechaNacimiento + Sexo + FechaIngreso + Domicilio + Domicilio2 + Locallidad + Provincia + CodigoPostal + Telefono + Especialidad + Grado + TipoPersonal + FechaEgreso + MotivoBaja + FechaIngresoSistema + Cuil + FechaCorrespondeInformar + FechaBajaSistema + CodigoUnidad + EstadoCivil);
                    }
                }
            }
            Context.SaveChanges();
        }
        public void CalculaSICORE(int LiquidacionId)
        {
            var renglones = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == LiquidacionId && x.Concepto.Entidad.CodigoSLU == "47" && x.NoPresupuestario == false).OrderBy(x => x.Persona.Persona.Cuil);
            StringBuilder strejercicio = new StringBuilder();
            StringBuilder strejercicioanterior = new StringBuilder();
            StringBuilder strejercicionegativos = new StringBuilder();
            StringBuilder strejercicioanteriornegativos = new StringBuilder();
            string cero, importe_original, compro, tipo_cuil, fecha_emision, fecha_registro, fecha_vacia, numero_c, codigo_impuesto, codigo_registro, codigo_operador, codigo_concepto, bases, retencion_pra, certificado, ordenante, cuils;
            tipo_cuil = "81";
            fecha_emision = renglones.FirstOrDefault().Liquidacion.FechaPeriodoFinal.ToString("dd/MM/yyyy");
            numero_c = "              16";
            codigo_impuesto = "0787";
            codigo_registro = "160";
            codigo_operador = "1";
            bases = "          0,00";
            importe_original = "            0,00";
            fecha_registro = renglones.FirstOrDefault().Liquidacion.FechaPeriodoFinal.ToString("dd/MM/yyyy");
            codigo_concepto = " 1";
            fecha_vacia = "  /  /    ";
            retencion_pra = "0";
            certificado = "             0";
            cero = "  0,00";
            ordenante = "                                                    0";
            string cuil = renglones.FirstOrDefault().Persona.Persona.Cuil;
            decimal acumulado = 0;
            decimal acumuladoejant = 0;
            decimal total = 0;

            foreach (var renglon in renglones)
            {
                decimal importerenglon = renglon.Importe - renglon.ImporteBloqueado;
                if (renglon.Persona.Persona.Cuil == cuil)
                {
                    if (renglon.Concepto.Signo == 2 && renglon.Concepto.SubCodigo.Trim() == "")
                    {
                        acumulado = acumulado + importerenglon;
                        total = total + importerenglon;
                    }
                    else if (renglon.Concepto.Signo == 1 && renglon.Concepto.SubCodigo.Trim() == "")
                    {
                        acumulado = acumulado - importerenglon;
                        total = total - importerenglon;
                    }
                    else if (renglon.Concepto.Signo == 2 && renglon.Concepto.SubCodigo.Trim() == "T")
                    {
                        acumuladoejant = acumuladoejant + importerenglon;
                        total = total + importerenglon;
                    }
                    else if (renglon.Concepto.Signo == 1 && renglon.Concepto.SubCodigo.Trim() == "T")
                    {
                        acumuladoejant = acumuladoejant - importerenglon;
                        total = total - importerenglon;
                    }
                }
                else
                {
                    cuils = common.padl(cuil, 20);
                    if (acumulado > 0)
                    {
                        string importe = common.padlp(Math.Abs(acumulado), 12, 2).Replace(".", ",");
                        bases = importe;
                        compro = "07";
                        strejercicio.AppendLine(compro + fecha_emision + numero_c + importe_original + codigo_impuesto + codigo_registro + codigo_operador + bases + fecha_registro + codigo_concepto + retencion_pra + importe + cero + fecha_vacia + tipo_cuil + cuils + certificado + ordenante);
                    }
                    if (acumulado < 0)
                    {
                        string importe = common.padlp(Math.Abs(acumulado), 12, 2).Replace(".", ",");
                        compro = "08";
                        bases = importe;
                        strejercicionegativos.AppendLine(compro + fecha_emision + numero_c + importe_original + codigo_impuesto + codigo_registro + codigo_operador + bases + fecha_registro + codigo_concepto + retencion_pra + importe + cero + fecha_vacia + tipo_cuil + cuils + certificado + ordenante);
                    }
                    if (acumuladoejant > 0)
                    {
                        string importe = common.padlp(Math.Abs(acumuladoejant), 12, 2).Replace(".", ",");
                        compro = "07";
                        bases = importe;
                        strejercicioanterior.AppendLine(compro + fecha_emision + numero_c + importe_original + codigo_impuesto + codigo_registro + codigo_operador + bases + fecha_registro + codigo_concepto + retencion_pra + importe + cero + fecha_vacia + tipo_cuil + cuils + certificado + ordenante);
                    }
                    if (acumuladoejant < 0)
                    {
                        string importe = common.padlp(Math.Abs(acumuladoejant), 12, 2).Replace(".", ",");
                        bases = importe;
                        compro = "08";
                        strejercicioanteriornegativos.AppendLine(compro + fecha_emision + numero_c + importe_original + codigo_impuesto + codigo_registro + codigo_operador + bases + fecha_registro + codigo_concepto + retencion_pra + importe + cero + fecha_vacia + tipo_cuil + cuils + certificado + ordenante);
                    }
                    cuil = renglon.Persona.Persona.Cuil;
                    acumulado = 0;
                    acumuladoejant = 0;
                    if (renglon.Concepto.Signo == 2 && renglon.Concepto.SubCodigo.Trim() == "")
                    {
                        acumulado = acumulado + importerenglon;
                    }
                    else if (renglon.Concepto.Signo == 1 && renglon.Concepto.SubCodigo.Trim() == "")
                    {
                        acumulado = acumulado - importerenglon;
                    }
                    else if (renglon.Concepto.Signo == 2 && renglon.Concepto.SubCodigo.Trim() == "T")
                    {
                        acumuladoejant = acumuladoejant + importerenglon;
                    }
                    else if (renglon.Concepto.Signo == 1 && renglon.Concepto.SubCodigo.Trim() == "T")
                    {
                        acumuladoejant = acumuladoejant - importerenglon;
                    }
                }
            }
            total = total + acumulado;
            total = total + acumuladoejant;
            cuils = common.padl(cuil, 20);
            if (acumulado > 0)
            {
                string importe = common.padlp(Math.Abs(acumulado), 12, 2).Replace(".", ",");
                bases = importe;
                compro = "07";
                strejercicio.AppendLine(compro + fecha_emision + numero_c + importe_original + codigo_impuesto + codigo_registro + codigo_operador + bases + fecha_registro + codigo_concepto + retencion_pra + importe + cero + fecha_vacia + tipo_cuil + cuils + certificado + ordenante);
            }
            if (acumulado < 0)
            {
                string importe = common.padlp(Math.Abs(acumulado), 12, 2).Replace(".", ",");
                compro = "08";
                bases = importe;
                strejercicionegativos.AppendLine(compro + fecha_emision + numero_c + importe_original + codigo_impuesto + codigo_registro + codigo_operador + bases + fecha_registro + codigo_concepto + retencion_pra + importe + cero + fecha_vacia + tipo_cuil + cuils + certificado + ordenante);
            }
            if (acumuladoejant > 0)
            {
                string importe = common.padlp(Math.Abs(acumuladoejant), 12, 2).Replace(".", ",");
                compro = "07";
                bases = importe;
                strejercicioanterior.AppendLine(compro + fecha_emision + numero_c + importe_original + codigo_impuesto + codigo_registro + codigo_operador + bases + fecha_registro + codigo_concepto + retencion_pra + importe + cero + fecha_vacia + tipo_cuil + cuils + certificado + ordenante);
            }
            if (acumuladoejant < 0)
            {
                string importe = common.padlp(Math.Abs(acumuladoejant), 12, 2).Replace(".", ",");
                bases = importe;
                compro = "08";
                strejercicioanteriornegativos.AppendLine(compro + fecha_emision + numero_c + importe_original + codigo_impuesto + codigo_registro + codigo_operador + bases + fecha_registro + codigo_concepto + retencion_pra + importe + cero + fecha_vacia + tipo_cuil + cuils + certificado + ordenante);
            }
            if (strejercicio.Length > 0)
            {
                var existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Orden == 20);
                if (existente == null)
                {
                    var anexo = new LiquidacionesAnexosDGAF();
                    anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 20);
                    anexo.DPTO = false;
                    anexo.DGAF = false;
                    anexo.NombreArchivo = "SICORE.TXT";
                    anexo.Organismos = true;
                    anexo.Binario = Encoding.UTF8.GetBytes(strejercicio.ToString());
                    anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                    anexo.FechaHoraGeneracion = DateTime.Now;
                    Context.LiquidacionesAnexosDGAF.Add(anexo);
                }
                else
                {
                    existente.Binario = Encoding.UTF8.GetBytes(strejercicio.ToString());
                    existente.NombreArchivo = "SICORE.TXT";
                    existente.FechaHoraGeneracion = DateTime.Now;
                    Context.LiquidacionesAnexosDGAF.Update(existente);
                }
            }
            if (strejercicionegativos.Length > 0)
            {
                var existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Orden == 21);
                if (existente == null)
                {
                    var anexo = new LiquidacionesAnexosDGAF();
                    anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 21);
                    anexo.DPTO = false;
                    anexo.FechaHoraGeneracion = DateTime.Now;
                    anexo.DGAF = false;
                    anexo.Organismos = true;
                    anexo.Binario = Encoding.UTF8.GetBytes(strejercicionegativos.ToString());
                    anexo.NombreArchivo = "SICORENegativos.TXT";
                    anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                    Context.LiquidacionesAnexosDGAF.Add(anexo);
                }
                else
                {
                    existente.NombreArchivo = "SICORENegativos.TXT";
                    existente.FechaHoraGeneracion = DateTime.Now;
                    existente.Binario = Encoding.UTF8.GetBytes(strejercicionegativos.ToString());
                    Context.LiquidacionesAnexosDGAF.Update(existente);
                }
            }
            if (strejercicioanterior.Length > 0)
            {
                var existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Orden == 23);
                if (existente == null)
                {
                    var anexo = new LiquidacionesAnexosDGAF();
                    anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 23);
                    anexo.DPTO = false;
                    anexo.DGAF = false;
                    anexo.Organismos = true;
                    anexo.FechaHoraGeneracion = DateTime.Now;
                    anexo.NombreArchivo = "SICOREEjercicioAnterior.TXT";
                    anexo.Binario = Encoding.UTF8.GetBytes(strejercicioanterior.ToString());
                    anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                    Context.LiquidacionesAnexosDGAF.Add(anexo);
                }
                else
                {
                    existente.NombreArchivo = "SICOREEjercicioAnterior.TXT";
                    existente.FechaHoraGeneracion = DateTime.Now;
                    existente.Binario = Encoding.UTF8.GetBytes(strejercicioanterior.ToString());
                    Context.LiquidacionesAnexosDGAF.Update(existente);
                }
            }
            if (strejercicioanteriornegativos.Length > 0)
            {
                var existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Orden == 24);
                if (existente == null)
                {
                    var anexo = new LiquidacionesAnexosDGAF();
                    anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 24);
                    anexo.DPTO = false;
                    anexo.DGAF = false;
                    anexo.Organismos = true;
                    anexo.NombreArchivo = "SICORENegativosEjercicioAnterior.TXT";
                    anexo.FechaHoraGeneracion = DateTime.Now;
                    anexo.Binario = Encoding.UTF8.GetBytes(strejercicioanteriornegativos.ToString());
                    anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                    Context.LiquidacionesAnexosDGAF.Add(anexo);
                }
                else
                {
                    existente.NombreArchivo = "SICORENegativosEjercicioAnterior.TXT";
                    existente.FechaHoraGeneracion = DateTime.Now;
                    existente.Binario = Encoding.UTF8.GetBytes(strejercicioanteriornegativos.ToString());
                    Context.LiquidacionesAnexosDGAF.Update(existente);
                }
            }
            Context.SaveChanges();
        }
        public void CalculaIOSFAJson(int Anexo, int LiquidacionId)
        {
            var existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Orden == Anexo);
            StringBuilder str = new StringBuilder();
            var liquidacionactual = Context.LiquidacionesMensuales.Find(LiquidacionId);
            int LiquidacionAnteriorId = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Periodo < liquidacionactual.Periodo && x.Tipo.Principal == true).Id;
            var aportes = Context.LiquidacionesRenglones
                .Where(x => x.Liquidacion.Id == LiquidacionId && x.NoPresupuestario == false && x.Persona!=null && (x.Concepto.Haber == true || x.Concepto.Codigo == 940 || x.Concepto.Codigo == 10001))
                .GroupBy(v => v.Persona.Persona.Id)
                .Select(y => new { Id = y.Key, Remunerativo = y.Sum(d => d.Concepto.Remunerativo == true && d.Concepto.Haber == true ? d.Importe : 0), Bruto = y.Sum(d => d.Concepto.Haber == true ? d.Importe : 0), Aporte = y.Sum(d => d.Concepto.Codigo == 940 ? d.Importe : 0), Contribucion = y.Sum(d => d.Concepto.Codigo == 10001 ? d.Importe : 0) });

            var liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
            var liquidacionanterior = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Periodo < liquidacion.Periodo && x.Tipo.Principal == true);
            var bajas = Context.LiquidacionesPersonas.Where(x => liquidacionactual.Tipo.Principal == true && x.Liquidacion.Id == liquidacionanterior.Id && x.Persona!=null && Context.LiquidacionesPersonas.FirstOrDefault(z => z.Persona.Id == x.Persona.Id && z.Liquidacion.Id == liquidacion.Id) == null);
            List<IOSFAAportesDTO> renglones = new List<IOSFAAportesDTO>();
            foreach (var renglon in aportes)
            {
                if (renglon != null)
                {
                    var persona = Context.Personas.Find(renglon.Id);
                    IOSFAAportesDTO nuevo = new IOSFAAportesDTO();
                    nuevo.Apellido = persona.Apellido;
                    nuevo.AporteDescontado = renglon.Aporte;
                    nuevo.ContribucionPatronal = renglon.Contribucion;
                    nuevo.Cuil = persona.Cuil;
                    nuevo.DNI = persona.DNI;
                    nuevo.FechaLiquidacion = liquidacion.FechaPeriodoInicio;
                    nuevo.HaberBruto = renglon.Bruto;
                    nuevo.HaberRemunerativo = renglon.Remunerativo;
                    nuevo.Nombres = persona.Nombres;
                    nuevo.NOU = persona.NOU;
                    nuevo.NumeroIOSFA = persona.NumeroAfiliado;
                    renglones.Add(nuevo);
                }
            }
            existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Orden == 31);
            if (existente == null)
            {
                var anexo = new LiquidacionesAnexosDGAF();
                anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 31);
                anexo.DPTO = false;
                anexo.DGAF = false;
                anexo.Organismos = true;
                anexo.NombreArchivo = "IOSFA (Aportes).json";
                anexo.Binario = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(renglones));
                anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                anexo.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Add(anexo);
            }
            else
            {
                existente.Binario = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(renglones));
                existente.NombreArchivo = "IOSFA (Aportes).json";
                existente.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Update(existente);
            }
            Context.SaveChanges();
            List<IOSFAPadronDTO> padron = new List<IOSFAPadronDTO>();
            foreach (var renglon in aportes)
            {
                if (renglon != null)
                {
                    try
                    {
                        IOSFAPadronDTO nuevo = new IOSFAPadronDTO();
                        var persona = Context.Personas.Find(renglon.Id);
                        var personaanterior = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Persona.NOU == persona.NOU && x.Liquidacion.Id == liquidacionanterior.Id);
                        if (personaanterior == null)
                        {
                            nuevo.Estado = "Alta";
                        }
                        else
                        {
                            nuevo.Estado = "Actualizacion";
                        }
                        nuevo.Apellido = persona.Apellido;
                        nuevo.Concepto = 940;
                        nuevo.FechaBaja = persona.BajaReal;
                        nuevo.FechaIngreso = persona.FechaIngreso;
                        nuevo.FechaNacimiento = persona.FechaNacimiento;
                        nuevo.Grado = persona.Categoria.CodigoCGE;
                        nuevo.Nombres = persona.Nombres;
                        nuevo.NOU = persona.NOU;
                        nuevo.NumeroAfiliado = persona.NumeroAfiliado;
                        nuevo.NumeroDocumento = persona.DNI;
                        nuevo.Porcentaje = 6;
                        nuevo.TipoDocumento = "DNI";
                        nuevo.Unidad = persona.Unidad.Codigo;
                        nuevo.Valor = renglon.Aporte;
                        padron.Add(nuevo);
                    }
                    catch
                    {
                        AddPageAlerts(PageAlertType.Error, "Id " + renglon.Id.ToString()+ " con Valor Erronero !!!");
                    }
                }
            }
            foreach (var renglon in bajas)
            {
                if (renglon != null)
                {
                    try
                    {
                        IOSFAPadronDTO nuevo = new IOSFAPadronDTO();
                    var persona = Context.Personas.Find(renglon.Persona.Id);
                    nuevo.Estado = "Baja";
                    nuevo.Apellido = persona.Apellido;
                    nuevo.FechaBaja = persona.BajaReal;
                    nuevo.FechaIngreso = persona.FechaIngreso;
                    nuevo.FechaNacimiento = persona.FechaNacimiento;
                    nuevo.Grado = renglon.Categoria.CodigoCGE;
                    nuevo.Nombres = persona.Nombres;
                    nuevo.NOU = persona.NOU;
                    nuevo.NumeroAfiliado = persona.NumeroAfiliado;
                    nuevo.NumeroDocumento = persona.DNI;
                    nuevo.Porcentaje = 6;
                    nuevo.TipoDocumento = "DNI";
                    nuevo.Unidad = persona.Unidad.Codigo;
                    if (persona.TipoBaja != null)
                    {
                        nuevo.MotivoDeBaja = persona.TipoBaja.Nombre;
                    }
                    padron.Add(nuevo);
                    }
                    catch
                    {
                        AddPageAlerts(PageAlertType.Error, "Id " + renglon.Id.ToString() + " con Valor Erronero !!!");
                    }
                }
            }
            existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Orden == 32);
            if (existente == null)
            {
                var anexo = new LiquidacionesAnexosDGAF();
                anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 32);
                anexo.DPTO = false;
                anexo.DGAF = false;
                anexo.Organismos = true;
                anexo.NombreArchivo = "IOSFA (Padron).json";
                anexo.Binario = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(padron));
                anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                anexo.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Add(anexo);
            }
            else
            {
                existente.Binario = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(padron));
                existente.NombreArchivo = "IOSFA (Padron).json";
                existente.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Update(existente);
            }
            Context.SaveChanges();
        }
        public void CalculaSIRHU(int Anexo, int LiquidacionId)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
            procesadp1(liquidacion);
            Context.SaveChanges();
            procesadp3(liquidacion);
            Context.SaveChanges();
            procesalh1(liquidacion);
            Context.SaveChanges();
            procesalh2(liquidacion);
            Context.SaveChanges();
            procesach1(liquidacion);
            Context.SaveChanges();
        }
        public void procesadp1(LiquidacionesMensuales liquidacion)
        {
            StringBuilder strdp1 = new StringBuilder();
            string tipo_documento = "DNI ";
            string nro_documento = "";
            string ape_nom = "";
            string fec_nac = "";
            string sexo = "";
            string estado_civil = "";
            string organismo = "CE  ";
            string fec_ing = "";
            string nivel_estudio = "";
            string carrera = common.padr("", 30);
            string cuil = "";
            string codigo = "";
            string oso_codigo = "0000009991";
            string codigo_2 = "";
            string leg_codigo_sir = "08";
            var renglonesdp1 = Context.LiquidacionesPersonas
                .Where(x => x.Liquidacion.Id == liquidacion.Id && x.RemuneracionTotal > 0 && x.Persona!=null);
            foreach (var renglon in renglonesdp1)
            {
                nro_documento = common.padl0(renglon.Persona.DNI.ToString(), 8) + "        ";
                ape_nom = common.padr(common.sin_simbolos(renglon.Persona.Apellido.Trim() + " " + renglon.Persona.Nombres.Trim()), 40);
                fec_nac = renglon.Persona.FechaNacimiento.ToString("yyyyMMdd");
                sexo = renglon.Persona.Sexo.CodigoSIRHU;
                if (renglon.Persona.EstadoCivil == null)
                {
                    estado_civil = "SOL  ";
                }
                else
                {
                    estado_civil = renglon.Persona.EstadoCivil.CodigoSIRHU;
                }
                fec_ing = renglon.Persona.FechaIngreso.ToString("yyyyMMdd");
                var titulo = Context.LiquidacionesRenglones.FirstOrDefault(x => x.Persona.Id == renglon.Id && (x.Concepto.Codigo == 26 || x.Concepto.Codigo == 14 || x.Concepto.Codigo == 51 || x.Concepto.Codigo == 52 || x.Concepto.Codigo == 15));
                if (titulo != null)
                {
                    nivel_estudio = renglon.Categoria.Escalafon.NivelEstudiosSIRHUConTitulo;
                }
                else
                {
                    nivel_estudio = renglon.Categoria.Escalafon.NivelEstudiosSIRHUSinTitulo;
                }
                cuil = renglon.Persona.Cuil;
                codigo = renglon.Categoria.Escalafon.Militar == true ? " 0007" : " 0004";
                codigo_2 = common.padl0(renglon.Persona.NumeroObraSocial, 15);
                string Renglon = "";
                Renglon += tipo_documento;
                Renglon += nro_documento;
                Renglon += ape_nom;
                Renglon += fec_nac;
                Renglon += sexo;
                Renglon += estado_civil;
                Renglon += organismo;
                Renglon += fec_ing;
                Renglon += nivel_estudio;
                Renglon += carrera;
                Renglon += cuil;
                Renglon += codigo;
                Renglon += oso_codigo;
                Renglon += codigo_2;
                Renglon += leg_codigo_sir;
                strdp1.AppendLine(Renglon);
            }
            var existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == liquidacion.Id && x.Anexo.Organismos == true && x.Anexo.Orden == 11);
            if (existente == null)
            {
                var anexo = new LiquidacionesAnexosDGAF();
                anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 11);
                anexo.DPTO = false;
                anexo.DGAF = false;
                anexo.Organismos = true;
                anexo.Binario = Encoding.ASCII.GetBytes(strdp1.ToString());
                anexo.FechaHoraGeneracion = DateTime.Now;
                anexo.Liquidacion = Context.LiquidacionesMensuales.Find(liquidacion.Id);
                anexo.NombreArchivo = "CEDP1" + anexo.Liquidacion.NumeroLoteSIRHU.ToString() + ".SIR";
                Context.LiquidacionesAnexosDGAF.Add(anexo);
            }
            else
            {
                existente.Binario = Encoding.ASCII.GetBytes(strdp1.ToString());
                existente.NombreArchivo = "CEDP1" + existente.Liquidacion.NumeroLoteSIRHU.ToString() + ".SIR";
                existente.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Update(existente);
            }
        }
        public void procesadp3(LiquidacionesMensuales liquidacion)
        {
            var renglonesdp3 = Context.PersonasTitulos
                 .Where(x => x.FechaBaja == null && Context.LiquidacionesPersonas.FirstOrDefault(z => z.Persona.Id == x.Persona.Id && z.Bruto > 0) != null).OrderBy(x => x.Persona.DNI);
            string tipo_documento = "DNI ";
            string nro_documento = "";
            string fec_hasta = "        ";
            string organismo = "CE  ";
            Int64 dnianterior = 0;
            int carreranro = 0;
            string instituto = "";
            string nro_carrera = "     ";
            string completo = "S";
            string codigo = "        ";
            string codigo_2 = "";
            string carrera = common.padr("", 30);
            instituto = common.padr("No Informa", 60);
            StringBuilder strdp3 = new StringBuilder();
            foreach (var renglon in renglonesdp3)
            {
                if (dnianterior != renglon.Persona.DNI)
                {
                    carreranro = 1;
                    dnianterior = renglon.Persona.DNI;
                }
                nro_documento = common.padl0(renglon.Persona.DNI.ToString(), 8) + "        ";
                fec_hasta = "        ";
                if (renglon.Fecha != null)
                {
                    instituto = common.padr(common.sin_simbolos(renglon.Instituto), 60);
                    fec_hasta = Convert.ToDateTime(renglon.Fecha).ToString("yyyyMMdd");
                }
                nro_carrera = common.padr(carreranro.ToString(), 5);
                carrera = common.padr(common.sin_simbolos(renglon.TituloObtenido), 47);
                codigo_2 = common.padr(renglon.TipoTitulo.CodigoSIRHU, 8);
                string Renglon = "";
                Renglon = Renglon + organismo;
                Renglon = Renglon + tipo_documento;
                Renglon = Renglon + nro_documento;
                Renglon = Renglon + nro_carrera;
                Renglon = Renglon + carrera;
                Renglon = Renglon + completo;
                Renglon = Renglon + fec_hasta;
                Renglon = Renglon + codigo;
                Renglon = Renglon + instituto;
                Renglon = Renglon + codigo_2;
                strdp3.AppendLine(Renglon);
            }
            var existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == liquidacion.Id && x.Anexo.Organismos == true && x.Anexo.Orden == 12);
            if (existente == null)
            {
                var anexo = new LiquidacionesAnexosDGAF();
                anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 12);
                anexo.DPTO = false;
                anexo.DGAF = false;
                anexo.Organismos = true;
                anexo.Binario = Encoding.ASCII.GetBytes(strdp3.ToString());
                anexo.FechaHoraGeneracion = DateTime.Now;
                anexo.Liquidacion = Context.LiquidacionesMensuales.Find(liquidacion.Id);
                anexo.NombreArchivo = "CEDP3" + anexo.Liquidacion.NumeroLoteSIRHU.ToString() + ".SIR";
                Context.LiquidacionesAnexosDGAF.Add(anexo);
            }
            else
            {
                existente.Binario = Encoding.ASCII.GetBytes(strdp3.ToString());
                existente.NombreArchivo = "CEDP3" + existente.Liquidacion.NumeroLoteSIRHU.ToString() + ".SIR";
                existente.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Update(existente);
            }
        }
        public void procesalh1(LiquidacionesMensuales liquidacion)
        {
            string organismo = "CE  ";
            string codigo_saf = "0   ";
            string codigo_saf_2 = "412100000000034521000";
            string codigo_saf_3 = "000001";
            string codigo_saf_4 = "      ";
            string ug = "00";
            string programa = "00";
            string periodo = liquidacion.Periodo.ToString();
            string ano = liquidacion.Periodo.ToString().Substring(2, 2);
            string cantidad_meses = "12   ";
            string cat_codigo_sir = "0000";
            string letra_sir = "";
            string codigo_sir_numero = "0000";
            string agrupamientos = "";
            string nro_documento = "";
            string fec_ing = "";
            string tipo_documento = "DNI ";
            var exterior = Context.PersonasExterior.Where(x => x.Desde <= liquidacion.FechaPeriodoInicio && x.Hasta >= liquidacion.FechaPeriodoFinal && x.FechaBaja == null).ToList();
            var rengloneslh1 = Context.LiquidacionesPersonas
            .Where(x => x.Liquidacion.Id == liquidacion.Id && x.RemuneracionTotal > 0 && x.Persona!=null).OrderBy(x=>x.Persona.DNI);
            StringBuilder strlh1 = new StringBuilder();
            Int64 dnianterior = 0;
            int numerolegajo = 0;
            foreach (var renglon in rengloneslh1.OrderBy(x=>x.Persona.DNI))
            {
                if (renglon.Persona.DNI!=dnianterior)
                {
                    dnianterior = renglon.Persona.DNI;
                    numerolegajo = 0;
                }
                nro_documento = common.padl0(renglon.Persona.DNI.ToString(), 8) + "        ";
                codigo_saf = common.padr(renglon.Persona.Categoria.GradoCivil.ToString(), 4);
                if (renglon.Persona.Categoria.GradoCivil==0)
                {
                    codigo_saf = "O   ";
                }
                ug = common.padl0(renglon.Unidad.Provincia.UbicacionGeografica.ToString(), 2);
                programa = common.padl0(renglon.Unidad.Programa.ToString(), 2);
                fec_ing = renglon.Persona.FechaIngreso.ToString("yyyyMMdd");
                cat_codigo_sir = common.padr(renglon.Categoria.CodigoSIRHU, 4);
                if(renglon.Persona.Planta==null)
                {
                    renglon.Persona.Planta = Context.TiposPlantas.Find(7);
                    Context.Personas.Update(renglon.Persona);
                }
                letra_sir = renglon.Persona.Planta.CodigoSIRHU;
                codigo_sir_numero = common.padl0(renglon.Persona.Categoria.NumeroSIRHU.ToString(), 4);
                if (exterior.Count(x=>x.Persona.Id==renglon.Persona.Id)>0)
                {
                    codigo_sir_numero = "9400";
                }
                if (renglon.Persona.Categoria.Escalafon.Civil==true)
                {
                    if (renglon.Persona.Planta.Id==11)
                    {
                        codigo_sir_numero = "1231";
                    }
                }
                if (renglon.Persona.Categoria.Escalafon.Docente==true)
                {
                    codigo_sir_numero = numerolegajo.ToString()+"701";
                    numerolegajo = numerolegajo + 1;
                }
                if (renglon.Persona.TipoTarea==null)
                {
                    renglon.Persona.TipoTarea = Context.TiposTareas.Find(7);
                    Context.Personas.Update(renglon.Persona);
                }
                if (codigo_sir_numero=="0231" && renglon.Persona.TipoTarea.CodigoSIRHU=="G")
                {
                    renglon.Persona.TipoTarea = Context.TiposTareas.Find(3);
                    Context.Personas.Update(renglon.Persona);
                }
                if (codigo_sir_numero == "0231" && renglon.Persona.TipoTarea.CodigoSIRHU == "C")
                {
                    renglon.Persona.TipoTarea = Context.TiposTareas.Find(3);
                    Context.Personas.Update(renglon.Persona);
                }
                if (codigo_sir_numero == "1231" && renglon.Persona.TipoTarea.CodigoSIRHU == "C")
                {
                    renglon.Persona.TipoTarea = Context.TiposTareas.Find(6);
                    Context.Personas.Update(renglon.Persona);
                }
                agrupamientos = common.padr(renglon.Persona.TipoTarea.CodigoSIRHU, 4);
                if (codigo_sir_numero.Substring(1, 3) == "701" || codigo_sir_numero.Substring(1, 3) == "400")
                {
                    agrupamientos = common.padr("G", 4);
                }
                string Renglon = "";
                Renglon += organismo;
                Renglon += tipo_documento;
                Renglon += nro_documento;
                Renglon += codigo_sir_numero; //escalafon
                Renglon += agrupamientos; //grado o categoria
                Renglon += codigo_saf; //unidad
                Renglon += cat_codigo_sir; //jurisdiccion
                Renglon += codigo_saf_2; //sub-jurisdiccion
                Renglon += programa; //programa
                Renglon += codigo_saf_3; //subprograma
                Renglon += ug;
                Renglon += codigo_saf_4;
                Renglon += periodo;
                Renglon += letra_sir;
                Renglon += fec_ing;
                Renglon += cantidad_meses;
                strlh1.AppendLine(Renglon);
            }
            Context.SaveChanges();
            var existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == liquidacion.Id && x.Anexo.Organismos == true && x.Anexo.Orden == 13);
            if (existente == null)
            {
                var anexo = new LiquidacionesAnexosDGAF();
                anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 13);
                anexo.DPTO = false;
                anexo.DGAF = false;
                anexo.Organismos = true;
                anexo.Binario = Encoding.ASCII.GetBytes(strlh1.ToString());
                anexo.FechaHoraGeneracion = DateTime.Now;
                anexo.Liquidacion = Context.LiquidacionesMensuales.Find(liquidacion.Id);
                anexo.NombreArchivo = "CELH1" + anexo.Liquidacion.NumeroLoteSIRHU.ToString() + ".SIR";
                Context.LiquidacionesAnexosDGAF.Add(anexo);
            }
            else
            {
                existente.Binario = Encoding.ASCII.GetBytes(strlh1.ToString());
                existente.NombreArchivo = "CELH1" + existente.Liquidacion.NumeroLoteSIRHU.ToString() + ".SIR";
                existente.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Update(existente);
            }
        }
        public void procesalh2(LiquidacionesMensuales liquidacion)
        {
            string periodo = liquidacion.Periodo.ToString();
            string codigo_sir_numero = "";
            string nro_documento = "";
            string tipo_documento = "DNI ";
            string codigo_con = "";
            string signo = "";
            string organismo = "CE  ";
            string importe = "";
            string codigo = "";
            var exterior = Context.PersonasExterior.Where(x => x.Desde <= liquidacion.FechaPeriodoInicio && x.Hasta >= liquidacion.FechaPeriodoFinal && x.FechaBaja == null).ToList();
            var rengloneslh3 = Context.LiquidacionesPersonas
                .Where(x => x.Liquidacion.Id == liquidacion.Id && x.RemuneracionTotal > 0 && x.Persona != null).OrderBy(x=>x.Persona.DNI);
            StringBuilder strlh2 = new StringBuilder();
            Int64 dnianterior = 0;
            int numerolegajo = 0;
            foreach (var renglon in rengloneslh3.OrderBy(x=>x.Persona.DNI))
            {
                if (renglon.Persona.DNI != dnianterior)
                {
                    dnianterior = renglon.Persona.DNI;
                    numerolegajo = 0;
                }
                nro_documento = common.padl0(renglon.Persona.DNI.ToString(), 8) + "        ";
                codigo_sir_numero = common.padl0(renglon.Persona.Categoria.NumeroSIRHU.ToString(), 4);
                if (exterior.Count(x => x.Persona.Id == renglon.Persona.Id) > 0)
                {
                    codigo_sir_numero = "9400";
                }
                if (renglon.Persona.Categoria.Escalafon.Civil == true)
                {
                    if (renglon.Persona.Planta.Id == 11)
                    {
                        codigo_sir_numero = "1231";
                    }
                }
                if (renglon.Persona.Categoria.Escalafon.Docente == true)
                {
                    codigo_sir_numero = numerolegajo.ToString() + "701";
                    numerolegajo = numerolegajo + 1;
                }
                var conceptos = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == renglon.Id && (x.Concepto.Signo < 3 || x.Concepto.ContribucionPatronal==true));
                foreach (var concepto in conceptos)
                {
                    if (renglon.Persona.CantidadHorasDocente>0 && concepto.Concepto.Codigo==1)
                    {
                        codigo_con = common.padl0((concepto.Concepto.Codigo + 20000).ToString(), 6);
                    }
                    else
                    {
                        codigo_con = common.padl0(concepto.Concepto.Codigo.ToString(), 6);
                    }
                    signo = "-";
                    if (concepto.Concepto.ContribucionPatronal==true || concepto.Concepto.Signo == 1 || (concepto.Concepto.Signo == 2 && concepto.Importe < 0))
                    {
                        signo = "0";
                    }
                    codigo = "99000001";
                    if (codigo_sir_numero == "1701" || codigo_sir_numero == "2701")
                    {
                        codigo = "01000001";
                    }
                    importe = common.padl0p(Math.Abs(concepto.Importe), 12, 2);
                    string Renglon = "";
                    Renglon += organismo;
                    Renglon += tipo_documento;
                    Renglon += nro_documento;
                    Renglon += codigo_sir_numero;
                    Renglon += codigo_con;
                    Renglon += signo;
                    Renglon += importe;
                    Renglon += codigo;
                    Renglon += periodo;
                    strlh2.AppendLine(Renglon);
                }
            }
            var existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == liquidacion.Id && x.Anexo.Organismos == true && x.Anexo.Orden == 14);
            if (existente == null)
            {
                var anexo = new LiquidacionesAnexosDGAF();
                anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 14);
                anexo.DPTO = false;
                anexo.DGAF = false;
                anexo.Organismos = true;
                anexo.Binario = Encoding.ASCII.GetBytes(strlh2.ToString());
                anexo.FechaHoraGeneracion = DateTime.Now;
                anexo.Liquidacion = Context.LiquidacionesMensuales.Find(liquidacion.Id);
                anexo.NombreArchivo = "CELH2" + anexo.Liquidacion.NumeroLoteSIRHU.ToString() + ".SIR";
                Context.LiquidacionesAnexosDGAF.Add(anexo);
            }
            else
            {
                existente.Binario = Encoding.ASCII.GetBytes(strlh2.ToString());
                existente.NombreArchivo = "CELH2" + existente.Liquidacion.NumeroLoteSIRHU.ToString() + ".SIR";
                existente.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Update(existente);
            }
        }
        public void procesach1(LiquidacionesMensuales liquidacion)
        {
            string codigo_sir_numero = "";
            string con_codigo_sir = "";
            string codigo_con = "";
            string organismo = "CE";
            string con_nombre = "";
            var rengloneslh3 = Context.LiquidacionesPersonas
                .Where(x => x.Liquidacion.Id == liquidacion.Id && x.RemuneracionTotal > 0 && x.Persona != null);
            StringBuilder strch1 = new StringBuilder();
            var exterior = Context.PersonasExterior.Where(x => x.Desde <= liquidacion.FechaPeriodoInicio && x.Hasta >= liquidacion.FechaPeriodoFinal && x.FechaBaja == null).ToList();
            foreach (var renglon in rengloneslh3)
            {
                codigo_sir_numero = common.padl0(renglon.Persona.Categoria.NumeroSIRHU.ToString(), 4);
                var conceptos = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == renglon.Id && (x.Concepto.Signo < 3 || x.Concepto.ContribucionPatronal == true));
                int numerolegajo = 0;
                foreach (var concepto in conceptos)
                {
                    if (renglon.Persona.CantidadHorasDocente > 0 && concepto.Concepto.Codigo == 1)
                    {
                        codigo_con = common.padl0((concepto.Concepto.Codigo + 20000).ToString(), 6);
                        con_nombre = common.padr("Docente Horas Catedra", 40); 
                    }
                    else
                    {
                        codigo_con = common.padl0(concepto.Concepto.Codigo.ToString(), 6);
                        con_nombre = common.padr(concepto.Concepto.Nombre, 40);
                    }
                    con_codigo_sir = common.padl0(concepto.Concepto.TipoSIRHU, 2);
                    codigo_sir_numero = common.padl0(renglon.Persona.Categoria.NumeroSIRHU.ToString(), 4);
                    if (exterior.Count(x => x.Persona.Id == renglon.Persona.Id) > 0)
                    {
                        codigo_sir_numero = "9400";
                    }
                    if (renglon.Persona.Categoria.Escalafon.Civil == true)
                    {
                        if (renglon.Persona.Planta.Id == 11)
                        {
                            codigo_sir_numero = "1231";
                        }
                    }
                    if (renglon.Persona.Categoria.Escalafon.Docente == true)
                    {
                        codigo_sir_numero = numerolegajo.ToString() + "701";
                        numerolegajo = numerolegajo + 1;
                    }
                    string Renglon = "";
                    Renglon += organismo;
                    Renglon += codigo_sir_numero;
                    Renglon += codigo_con;
                    Renglon += con_nombre;
                    Renglon += con_codigo_sir;
                    if (strch1.ToString().Contains(Renglon) == false)
                    {
                        strch1.AppendLine(Renglon);
                    }
                    if (codigo_sir_numero == "7701")
                    {
                        Renglon = "";
                        Renglon += organismo;
                        Renglon += "8701";
                        Renglon += codigo_con;
                        Renglon += con_nombre;
                        Renglon += con_codigo_sir;
                        if (strch1.ToString().Contains(Renglon) == false)
                        {
                            strch1.AppendLine(Renglon);
                        }
                    }
                    if (codigo_sir_numero=="0400")
                    {
                        Renglon = "";
                        Renglon += organismo;
                        Renglon += "9400";
                        Renglon += codigo_con;
                        Renglon += con_nombre;
                        Renglon += con_codigo_sir;
                        if (strch1.ToString().Contains(Renglon) == false)
                        {
                            strch1.AppendLine(Renglon);
                        }
                    }
                    if (codigo_sir_numero == "0231")
                    {
                        Renglon = "";
                        Renglon += organismo;
                        Renglon += "1231";
                        Renglon += codigo_con;
                        Renglon += con_nombre;
                        Renglon += con_codigo_sir;
                        if (strch1.ToString().Contains(Renglon) == false)
                        {
                            strch1.AppendLine(Renglon);
                        }
                    }
                }
            }
            var existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == liquidacion.Id && x.Anexo.Organismos == true && x.Anexo.Orden == 15);
            if (existente == null)
            {
                var anexo = new LiquidacionesAnexosDGAF();
                anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == 15);
                anexo.DPTO = false;
                anexo.DGAF = false;
                anexo.Organismos = true;
                anexo.Binario = Encoding.ASCII.GetBytes(strch1.ToString());
                anexo.FechaHoraGeneracion = DateTime.Now;
                anexo.Liquidacion = Context.LiquidacionesMensuales.Find(liquidacion.Id);
                anexo.NombreArchivo = "CECH1" + anexo.Liquidacion.NumeroLoteSIRHU.ToString() + ".SIR";
                Context.LiquidacionesAnexosDGAF.Add(anexo);
            }
            else
            {
                existente.Binario = Encoding.ASCII.GetBytes(strch1.ToString());
                existente.NombreArchivo = "CECH1" + existente.Liquidacion.NumeroLoteSIRHU.ToString() + ".SIR";
                existente.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Update(existente);
            }
        }
        public void CalculaF931Formato4243(int Anexo, int LiquidacionId)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
            var existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.Organismos == true && x.Anexo.Orden == Anexo);
            StringBuilder str = new StringBuilder();
            var renglones = Context.LiquidacionesPersonas
                .Where(x => x.Liquidacion.Periodo == liquidacion.Periodo && (x.Liquidacion.Tipo.Principal == true || x.Liquidacion.Tipo.Id == 2 || x.Liquidacion.Tipo.SAC == true) && ((x.Unidad.CUIT == "30-54669051-9"  && Anexo == 16) || x.Persona.Unidad.CUIT == "30-54669273-2" && Anexo == 17) && x.RemuneracionTotal > 0 && x.ConceptosJubilacion==0 && x.Bloqueado==false)
                .GroupBy(v => v.Persona.Cuil)
                .Select(y => new { Cuil = y.Key, Remunerativo = y.Sum(d => d.Remunerativo), RemunerativoCivil = y.Sum(d => d.RemunerativoCivil), RemunerativoClero = y.Sum(d => d.RemunerativoClero), RemunerativoDocente = y.Sum(d => d.RemunerativoDocente), NoRmunerativo = y.Sum(d => d.NoRemunerativo), RemuneracionTotal = y.Sum(d => d.RemuneracionTotal), ZonaDesfavorable = y.Sum(d => d.ZonaDesfavorable), SAC = y.Sum(d => d.SAC), IncrementoSalarial = y.Sum(d => d.IncrementoSalarial), HorasExtras = y.Sum(d => d.HorasExtras), DescuentosLey = y.Sum(d => d.DescuentosLey), Actividad = "920" }).ToList();
            string Cuil, ApellidoNombres, Condicion, Zona, RemuneracionTotal, RemuneracionImponible, Localidad, RemuneracionImponible2, RemuneracionImponible8, RemuneracionImponible9, BrutoSHO, SACImponible, HorasExtras, ZonaDesfavorable, ContribucionTareaDiferencial, RemuneracionAdicional, NoRemunerativos, CantidadHorasExtras, IncrementoSalarial;
            string Conyuge = "0";
            string Hijos = "00";
            string Situacion = "01";
            string Actividad = "017";
            string PorcentajeAporteAdicional = "00000";
            string PorcentajeReduccion = "000";
            string ModalidadContratacion = "008";
            string ObraSocial = "000000";
            string NumeroAfiliado = "        ";
            string SituacionAFIP2 = "1010101000100";
            string CorrespondeReduccion = "0";
            string CodigoSiniestrado = "00";
            string Adherentes = "00";
            string TipoEmpresa = "0";
            string DiasTrabajados = "";
            DiasTrabajados = "0000000" + liquidacion.FechaPeriodoFinal.Day.ToString();
            string TipoOperacion = "0";
            string Adicionales = "        0,00";
            string Premios = "        0,00";
            string HorasTrabajadas = "000";
            string SeguroColectivo = "T";
            string AsignacionesFamiliaresPagadas = "000000000";
            string ImporteAporteVoluntario = "000000000";
            string ImporteAdicionalOS = "000000000";
            string ImporteExcedentesSS = "000000000";
            string ImporteExcedentesOS = "000000000";
            string CapitalLRT = "000000000";
            string AporteAdicionalOS = "000000000";
            string Regimen = "1";
            string SituacionRevista1 = "01";
            string DiaInicioSituacionRevista1 = "01";
            string SituacionRevista2 = "01";
            string DiaInicioSituacionRevista2 = "00";
            string SituacionRevista3 = "01";
            string DiaInicioSituacionRevista3 = "00";
            string TrabajadorConvencionado = "0";
            string RectificacionRemuneracion = "000000000";
            string Importe0 = "     0,00";
            string Vacaciones = "        0,00";
            string ImporteMaternidad = "        0,00";
            string ImporteaDetraerLey27430 = "        0,00";
            string RemuneracionImponible11 = "        0,00";
            foreach (var renglon in renglones)
            {
                string RemuneracionImponible3 = "        0,00";
                string RemuneracionImponible4 = "        0,00";
                string RemuneracionImponible5 = "        0,00";
                string RemuneracionImponible6 = "        0,00";
                string RemuneracionImponible7 = "        0,00";
                RemuneracionImponible8 = "        0,00";
                if (renglon != null)
                {
                    var renglonlista = renglon;
                    decimal Remunerativo = Convert.ToDecimal(renglon.Remunerativo) == Convert.ToDecimal(0) ? Convert.ToDecimal(0.01) : Convert.ToDecimal(renglon.Remunerativo);
                    var Personas = Context.LiquidacionesPersonas.Where(x => x.RemuneracionTotal>0 && x.Liquidacion.Periodo == liquidacion.Periodo && (x.Liquidacion.Tipo.Principal == true || x.Liquidacion.Tipo.Id == 2 || x.Liquidacion.Tipo.SAC == true) && x.Persona.Cuil == renglonlista.Cuil);
                    var Persona = Personas.FirstOrDefault();
                    Cuil = renglonlista.Cuil;
                    ApellidoNombres = common.padr(common.sin_simbolos(Persona.Persona.Apellido.Trim() + " " + Persona.Persona.Nombres.Trim()).ToUpper(), 30);
                    if (Persona.Persona.CondicionAFIP == null)
                    {
                        var personamodifica = Persona.Persona;
                        personamodifica.CondicionAFIP = Context.CondicionesAFIP.Find(1);
                        Context.Personas.Update(personamodifica);
                        Condicion = personamodifica.CondicionAFIP.Nombre;
                    }
                    else
                    {
                        Condicion = Persona.Persona.CondicionAFIP.Nombre;
                    }
                    if (Persona.Persona.DocenteJubilado==true)
                    {
                        Condicion = "14";
                    }
                    if (Persona.Unidad.ZonaAFIP==null)
                    {
                        var unidad = Context.Unidades.Find(Persona.Unidad.Id);
                        unidad.ZonaAFIP = Context.ZonasAFIP.FirstOrDefault();
                        Context.Unidades.Update(unidad);
                        Zona = unidad.ZonaAFIP.CodigoAFIP;
                    }
                    else
                    {
                        Zona = Persona.Unidad.ZonaAFIP.CodigoAFIP;
                    }
                    Actividad = renglon.Actividad;
                    if (Persona.Categoria.Escalafon.Id == 5)
                    {
                        Actividad = "017";
                        SituacionRevista2 = "00";
                        SituacionRevista3 = "00";
                    }
                    else if (Persona.Categoria.Escalafon.Militar == true)
                    {
                        SituacionRevista2 = "00";
                        SituacionRevista3 = "00";
                    }
                    else
                    {
                        SituacionRevista2 = "01";
                        SituacionRevista3 = "01";
                    }
                    if (Persona.Categoria.Escalafon.Militar == false)
                    {
                        if (Personas.Count(x => x.Categoria.Escalafon.Docente == true) > 0)
                        {
                            if (Persona.Persona.DocenteJubilado==true)
                            {
                                Actividad = "088";
                            }
                            else
                            {
                                Actividad = "035";
                            }
                        }
                        else if (Persona.Categoria.Escalafon.Civil == true)
                        {
                            Actividad = "017";
                        }
                    }
                    int parametro1 = 10;
                    int parametro2 = 2;
                    decimal ValorRemunerativo = Math.Abs(renglon.Remunerativo);
                    decimal ValorRemuneracionTotal = Math.Abs(renglon.RemuneracionTotal);
                    decimal ValorRemunerativoCivil = Math.Abs(renglon.RemunerativoCivil);
                    decimal ValorRemunerativoDocente = Math.Abs(renglon.RemunerativoDocente);
                    decimal ValorRemunerativoClero = Math.Abs(renglon.RemunerativoClero);
                    if (ValorRemunerativo == 0)
                    {
                        ValorRemunerativo = Convert.ToDecimal(0.01);
                        ValorRemuneracionTotal = Math.Abs(ValorRemuneracionTotal) + Convert.ToDecimal(0.01);
                    }
                    decimal SAC = Math.Abs(renglon.SAC);
                    decimal Zonadesfavorable = Math.Abs(renglon.ZonaDesfavorable);
                    decimal Horasextras = Math.Abs(renglon.HorasExtras);
                    decimal NoRemunerativo = Math.Abs(renglon.NoRmunerativo);
                    decimal ValorIncrementoSalarial = renglon.IncrementoSalarial / 2;
                    decimal ValorRemuneracionImponible1 = 0;
                    if (ValorRemuneracionTotal > 1000000 || ValorRemunerativo + NoRemunerativo > 1000000 || ValorRemuneracionTotal + NoRemunerativo > 1000000)
                    {
                        parametro1 = 10;
                        parametro2 = 2;
                        NoRemunerativo = ValorRemuneracionTotal - (ValorRemunerativo);
                        SAC = Math.Round(SAC, 1);
                    }
                    if (Persona.Categoria.Escalafon.Militar == true && Persona.Categoria.Clero == false)
                    {
                        NoRemunerativo = ValorRemuneracionTotal - (ValorRemunerativo + Zonadesfavorable);
                    }
                    else
                    {
                        NoRemunerativo = ValorRemuneracionTotal - (ValorRemunerativo);
                    }
                    if (NoRemunerativo < 0)
                    {
                        ValorRemuneracionTotal = ValorRemuneracionTotal + NoRemunerativo + Zonadesfavorable;
                        NoRemunerativo = 0;
                    }
                    if (ValorRemunerativo == 0)
                    {
                        ValorRemunerativo = Convert.ToDecimal(0.01);
                        if (parametro2 == 1)
                        {
                            ValorRemunerativo = Convert.ToDecimal(0.1);
                        }
                    }
                    decimal valorimponible5 = 0;
                    if (Persona.Categoria.Escalafon.Militar == true && Persona.Categoria.Escalafon.Id != 5)
                    {
                        RemuneracionImponible = common.padl0dc(ValorRemunerativo + Zonadesfavorable, parametro1, parametro2);
                        ValorRemuneracionImponible1 = ValorRemunerativo + Zonadesfavorable;
                        RemuneracionImponible5 = common.padl0dc(ValorRemunerativo + NoRemunerativo + Zonadesfavorable, parametro1, parametro2);
                       valorimponible5 = ValorRemunerativo + NoRemunerativo + Zonadesfavorable;
                        ValorIncrementoSalarial = 0;
                        RemuneracionImponible2 = common.padl0dc(ValorRemunerativo + Zonadesfavorable, parametro1, parametro2);
                    }
                    else
                    {
                        RemuneracionImponible2 = common.padl0dc(ValorRemunerativo, parametro1, parametro2);
                        RemuneracionImponible5 = common.padl0dc(ValorRemunerativo+Zonadesfavorable, parametro1, parametro2);
                        valorimponible5 = ValorRemunerativo ;
                        ValorIncrementoSalarial = 0;
                        if (Persona.Categoria.Escalafon.Id == 5)
                        {
                            RemuneracionImponible = common.padl0dc(ValorRemunerativoClero, parametro1, parametro2);
                            ValorRemuneracionImponible1 = ValorRemunerativoClero;
                            RemuneracionImponible2 = common.padl0dc(ValorRemunerativoClero , parametro1, parametro2);
                            RemuneracionImponible5 = common.padl0dc(ValorRemunerativoClero, parametro1, parametro2);
                        }
                        else if (Personas.Count(x => x.Categoria.Escalafon.Docente == true) > 0)
                        {
                            if(Personas.Count(x => x.Categoria.Escalafon.Civil == true)>0)
                            {
                                RemuneracionImponible = common.padl0dc(ValorRemunerativoCivil+Zonadesfavorable , parametro1, parametro2);
                                ValorRemuneracionImponible1 = ValorRemunerativoDocente + ValorRemunerativoCivil + Zonadesfavorable;
                                RemuneracionImponible5 = common.padl0dc(ValorRemunerativoCivil + ValorRemunerativoDocente+Zonadesfavorable, parametro1, parametro2);
                                RemuneracionImponible2 = common.padl0dc(ValorRemunerativoCivil+ ValorRemunerativoDocente + Zonadesfavorable, parametro1, parametro2);
                            }
                            else
                            {
                                RemuneracionImponible2 = common.padl0dc(0, parametro1, parametro2);
                                ValorRemuneracionImponible1 = 0;
                                RemuneracionImponible = common.padl0dc(Convert.ToDecimal( 0.00), parametro1, parametro2);
                                if (ValorRemunerativoDocente + Zonadesfavorable==0)
                                {
                                    RemuneracionImponible5 = common.padl0dc(Convert.ToDecimal(0.01), parametro1, parametro2);
                                    RemuneracionImponible2 = common.padl0dc(Convert.ToDecimal(0.01), parametro1, parametro2);
                                }
                                else
                                {
                                    RemuneracionImponible5 = common.padl0dc(ValorRemunerativoDocente + Zonadesfavorable, parametro1, parametro2);
                                    RemuneracionImponible2 = common.padl0dc(ValorRemunerativoDocente + Zonadesfavorable, parametro1, parametro2);
                                }
                            }
                            if (ValorRemunerativoCivil + ValorRemunerativoDocente==0)
                            {
                                RemuneracionImponible5 = common.padl0dc(Convert.ToDecimal( 0.01), parametro1, parametro2);
                            }
                            RemuneracionImponible6 = common.padl0dc(ValorRemunerativoDocente+Zonadesfavorable, parametro1, parametro2);
                            RemuneracionImponible7 = common.padl0dc(ValorRemunerativoDocente+Zonadesfavorable, parametro1, parametro2);
                        }
                        else
                        {
                            ValorRemuneracionImponible1 = ValorRemunerativoCivil+Zonadesfavorable;
                            if (ValorRemunerativoCivil + Zonadesfavorable==0)
                            {
                                RemuneracionImponible5 = common.padl0dc(Convert.ToDecimal(0.01), parametro1, parametro2);
                            }
                            else
                            {
                                RemuneracionImponible5 = common.padl0dc(ValorRemunerativoCivil + Zonadesfavorable, parametro1, parametro2);
                            }
                            RemuneracionImponible2 = common.padl0dc(ValorRemunerativoCivil + Zonadesfavorable, parametro1, parametro2);
                            RemuneracionImponible = common.padl0dc(ValorRemunerativoCivil + Zonadesfavorable, parametro1, parametro2);
                        }
                    }
                    if (ValorRemuneracionTotal < ValorRemuneracionImponible1)
                    {
                        ValorRemuneracionTotal = ValorRemuneracionImponible1;
                    }
                    Localidad = common.padr(common.sin_simbolos(Persona.Unidad.ZonaAFIP.Nomnre.ToUpper()), 50);
                    decimal ValorBrutoSHO = ValorRemuneracionTotal - (SAC + Zonadesfavorable + Horasextras + NoRemunerativo);
                    if (Persona.Categoria.Escalafon.Militar == true && Persona.Categoria.Clero == false)
                    {
                        ValorBrutoSHO = ValorRemunerativo - (SAC + Horasextras);
                    }
                    else if (Persona.Categoria.Escalafon.Docente==true)
                    {
                        ValorBrutoSHO = ValorRemunerativo - (SAC + Horasextras+Zonadesfavorable);
                    }
                    if (ValorBrutoSHO < 0 && Zonadesfavorable > Math.Abs(ValorBrutoSHO))
                    {
                        Zonadesfavorable = Zonadesfavorable + ValorBrutoSHO;
                        ValorBrutoSHO = 0;
                    }
                    if (ValorBrutoSHO < 1 && ValorRemunerativo < 1)
                    {
                        ValorBrutoSHO = ValorRemunerativo;
                    }
                    if (Personas.Count(x => x.Categoria.Escalafon.Docente == true) == 0 || Personas.Count(x => x.Categoria.Escalafon.Civil == true) > 0)
                    {
                        RemuneracionImponible2 = common.padl0dc(ValorBrutoSHO + Horasextras + Zonadesfavorable + renglon.IncrementoSalarial + SAC, parametro1, parametro2);
                    }
                    if(ValorBrutoSHO<0 && SAC>Math.Abs(ValorBrutoSHO))
                    {
                        SAC = SAC + ValorBrutoSHO;
                        ValorBrutoSHO = 0;
                    }
                    BrutoSHO = common.padl0dc(ValorBrutoSHO, parametro1, parametro2);
                    SACImponible = common.padl0dc(SAC, parametro1, parametro2);
                    HorasExtras = common.padl0dc(Horasextras, parametro1, parametro2);
                    ZonaDesfavorable = common.padl0dc(Zonadesfavorable, parametro1, parametro2);
                    RemuneracionAdicional = common.padl0dc(ValorRemunerativo - (SAC + Zonadesfavorable + renglon.IncrementoSalarial), parametro1, parametro2);
                    NoRemunerativos = common.padl0dc(NoRemunerativo, parametro1, parametro2);
                    ContribucionTareaDiferencial = common.padl0dc((Persona.Persona.CondicionAFIP.Id == 5 || Persona.Persona.CondicionAFIP.Id == 6) ? 2 : 0, 7, 2);
                    decimal imponible9 = (ValorRemunerativo - (renglon.IncrementoSalarial / 2)) + ValorIncrementoSalarial + NoRemunerativo;
                    if (Persona.Categoria.Escalafon.Militar == true && Persona.Categoria.Escalafon.Id != 5)
                    {
                        imponible9 = (ValorRemunerativo - (renglon.IncrementoSalarial / 2)) + NoRemunerativo + ValorIncrementoSalarial + Zonadesfavorable;
                    }
                    if (imponible9 < 0)
                    {
                        imponible9 = Convert.ToDecimal(0.01);
                    }
                    IncrementoSalarial = common.padl0dc(renglon.IncrementoSalarial, parametro1, parametro2);
                    if (imponible9 > 1000000)
                    {
                        parametro1 = 10;
                        parametro2 = 2;
                    }
                    RemuneracionImponible9 = common.padl0dc(imponible9, parametro1, parametro2);
                    decimal remimp4 = Persona.OSocial * Convert.ToDecimal(100) / Convert.ToDecimal(6);
                    if (remimp4<=Convert.ToDecimal(0))
                    {
                        remimp4 = Convert.ToDecimal(0.01);
                    }
                    //RemuneracionImponible4 = common.padl0dc(remimp4, parametro1, parametro2);
                    //RemuneracionImponible8 = common.padl0dc((Persona.ContribucionOSocial*Convert.ToDecimal(100))/Convert.ToDecimal(8), parametro1, parametro2);
                    RemuneracionTotal = common.padl0dc(ValorRemuneracionTotal, parametro1, parametro2);
                    RemuneracionTotal = common.padl0dc(ValorRemuneracionTotal, parametro1, parametro2);
                    CantidadHorasExtras = renglon.HorasExtras == 0 ? "000" : "001";
                    string Renglon = "";
                    Renglon += Cuil;
                    Renglon += ApellidoNombres;
                    Renglon += Conyuge;
                    Renglon += Hijos;
                    Renglon += Situacion;
                    Renglon += Condicion;
                    Renglon += Actividad;
                    Renglon += Zona;
                    Renglon += PorcentajeAporteAdicional;
                    Renglon += ModalidadContratacion;
                    Renglon += ObraSocial;
                    Renglon += Adherentes;
                    Renglon += RemuneracionTotal;
                    Renglon += RemuneracionImponible;
                    Renglon += AsignacionesFamiliaresPagadas;
                    Renglon += ImporteAporteVoluntario;
                    Renglon += ImporteAdicionalOS;
                    Renglon += ImporteExcedentesSS;
                    Renglon += ImporteExcedentesOS;
                    Renglon += Localidad;
                    Renglon += RemuneracionImponible2;
                    Renglon += RemuneracionImponible3;
                    Renglon += RemuneracionImponible4;
                    Renglon += CodigoSiniestrado;
                    Renglon += CorrespondeReduccion;
                    Renglon += CapitalLRT;
                    Renglon += TipoEmpresa;
                    Renglon += AporteAdicionalOS;
                    Renglon += Regimen;
                    Renglon += SituacionRevista1;
                    Renglon += DiaInicioSituacionRevista1;
                    Renglon += SituacionRevista2;
                    Renglon += DiaInicioSituacionRevista2;
                    Renglon += SituacionRevista3;
                    Renglon += DiaInicioSituacionRevista3;
                    Renglon += BrutoSHO;
                    Renglon += SACImponible;
                    Renglon += HorasExtras;
                    Renglon += ZonaDesfavorable;
                    Renglon += Vacaciones;
                    Renglon += DiasTrabajados;
                    Renglon += RemuneracionImponible5;
                    Renglon += TrabajadorConvencionado;
                    Renglon += RemuneracionImponible6;
                    Renglon += TipoOperacion;
                    Renglon += Adicionales;
                    Renglon += Premios;
                    Renglon += RemuneracionImponible8;
                    Renglon += RemuneracionImponible7;
                    Renglon += CantidadHorasExtras;
                    Renglon += NoRemunerativos;
                    Renglon += ImporteMaternidad;
                    Renglon += RectificacionRemuneracion;
                    Renglon += RemuneracionImponible9;
                    Renglon += ContribucionTareaDiferencial;
                    Renglon += HorasTrabajadas;
                    Renglon += SeguroColectivo;
                    Renglon += ImporteaDetraerLey27430;
                    Renglon += IncrementoSalarial;
                    Renglon += RemuneracionImponible11;
                    str.AppendLine(Renglon);
                }
            }
            if (existente == null)
            {
                var anexo = new LiquidacionesAnexosDGAF();
                anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.Organismos == true && x.Orden == Anexo);
                anexo.DPTO = false;
                anexo.DGAF = false;
                anexo.Organismos = true;
                anexo.Binario = Encoding.UTF8.GetBytes(str.ToString());
                anexo.FechaHoraGeneracion = DateTime.Now;
                anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                anexo.NombreArchivo = "F931_" + anexo.Liquidacion.Nombre + "_" + (Anexo == 16 ? "CGE" : "REMONTA Y VETERINARIA") + ".TXT";
                Context.LiquidacionesAnexosDGAF.Add(anexo);
            }
            else
            {
                existente.Binario = Encoding.UTF8.GetBytes(str.ToString());
                existente.NombreArchivo = "F931_" + existente.Liquidacion.Nombre + "_" + (Anexo == 16 ? "CGE" : "REMONTA Y VETERINARIA") + ".TXT";
                existente.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Update(existente);
            }
        }
    }
}