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
using Microsoft.AspNetCore.Connections.Features;

namespace MicPersonas20.Controllers
{
    public class AnexosDPTOController : BaseController
    {
        ApiIntranetEA api = new ApiIntranetEA();
        public AnexosDPTOController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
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

        [ValidarPermisos]
        public IActionResult AnexosDataTable(int liquidacionId)
        {
            var anexos = Context.LiquidacionesAnexosDGAF.Where(x => x.Liquidacion.Id == liquidacionId && x.DPTO == true).OrderBy(x => x.Anexo.Id).Select(x => new AnexosDGAFDTO { Id = x.Id, Nombre = x.Anexo.Nombre, Administrador = _common.TraePersona().EsAdministrador.ToString(), Orden = x.Anexo.Orden, FechaHora = x.FechaHoraGeneracion.ToString("dd/MM/yyyy HH:mm"), Binario = x.Anexo.Binario, PDF = x.Anexo.PDF, Excel = x.Anexo.Excel, VistaPrevia = x.Anexo.VistaPrevia });
            return DataTable(anexos);
        }

        [ValidarPermisos]
        public ActionResult _Calculo(int liquidacionId)
        {
            var anexos = new CalculoAnexosDPTO();
            var nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 1);
            anexos.NombreAnexo1 = nombre.Nombre;
            anexos.Anexo1 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 2);
            anexos.NombreAnexo2 = nombre.Nombre;
            anexos.Anexo2 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 3);
            anexos.NombreAnexo3 = nombre.Nombre;
            anexos.Anexo3 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 4);
            anexos.NombreAnexo4 = nombre.Nombre;
            anexos.Anexo4 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 5);
            anexos.NombreAnexo5 = nombre.Nombre;
            anexos.Anexo5 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 6);
            anexos.NombreAnexo6 = nombre.Nombre;
            anexos.Anexo6 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 7);
            anexos.NombreAnexo7 = nombre.Nombre;
            anexos.Anexo7 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 8);
            anexos.NombreAnexo8 = nombre.Nombre;
            anexos.Anexo8 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 9);
            anexos.NombreAnexo9 = nombre.Nombre;
            anexos.Anexo9 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 10);
            anexos.NombreAnexo10 = nombre.Nombre;
            anexos.Anexo10 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 11);
            anexos.NombreAnexo11 = nombre.Nombre;
            anexos.Anexo11 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 12);
            anexos.NombreAnexo12 = nombre.Nombre;
            anexos.Anexo12 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 13);
            anexos.NombreAnexo13 = nombre.Nombre;
            anexos.Anexo13 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 14);
            anexos.NombreAnexo14 = nombre.Nombre;
            anexos.Anexo14 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 15);
            anexos.NombreAnexo15 = nombre.Nombre;
            anexos.Anexo15 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 16);
            anexos.NombreAnexo16 = nombre.Nombre;
            anexos.Anexo16 = true;
            anexos.LiquidacionId = liquidacionId;
            return PartialView(anexos);
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Calculo(CalculoAnexosDPTO anexos)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(anexos.LiquidacionId);
            liquidacion.TokenDPTO = null;
            liquidacion.QRDPTO = null;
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
            if (anexos.Anexo16 == true)
            {
                GeneraExcelCCD(16, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            AddPageAlerts(PageAlertType.Success, "Se Calcularon correctamente Los Anexos");

            return RedirectToAction("Index", "AnexosDPTO");
        }
        public void CalculaAnexo(int Anexo, int LiquidacionId, bool SoloExcel)
        {
            var existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.DPTO == true && x.Anexo.Orden == Anexo);
            if (existente == null)
            {
                var anexo = new LiquidacionesAnexosDGAF();
                anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == Anexo);
                anexo.DPTO = true;
                anexo.DGAF = false;
                if (SoloExcel == false)
                {
                    if (anexo.Anexo.Orden==10)
                    {
                        anexo.Binario = common.Reporting("DptoAnexo2bis", "&id=" + LiquidacionId.ToString(), "PDF", Context);
                    }
                    else if (anexo.Anexo.Orden==14)
                    {
                        anexo.Binario = common.Reporting("DptoAnexo1bis", "&id=" + LiquidacionId.ToString(), "PDF", Context);
                    }
                    else
                    {
                        anexo.Binario = common.Reporting("DptoAnexo" + Anexo.ToString(), "&id=" + LiquidacionId.ToString(), "PDF", Context);
                    }
                }
                if (anexo.Anexo.Orden == 10)
                {
                    anexo.Excel = common.Reporting("DptoAnexo2bis", "&id=" + LiquidacionId.ToString(), "EXCELOPENXML", Context);
                }
                else if (anexo.Anexo.Orden == 14)
                {
                    anexo.Excel = common.Reporting("DptoAnexo1bis", "&id=" + LiquidacionId.ToString(), "EXCELOPENXML", Context);
                }
                else
                {
                    anexo.Excel = common.Reporting("DptoAnexo" + Anexo.ToString(), "&id=" + LiquidacionId.ToString(), "EXCELOPENXML", Context);
                }
                anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                anexo.UsuarioGenerador = _common.TraePersona();
                anexo.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Add(anexo);
            }
            else
            {
                if (existente.Anexo.Orden == 10)
                {
                    existente.Binario = common.Reporting("DptoAnexo2bis", "&id=" + LiquidacionId.ToString(), "PDF", Context);
                }
                else if (existente.Anexo.Orden == 14)
                {
                    existente.Binario = common.Reporting("DptoAnexo1bis", "&id=" + LiquidacionId.ToString(), "PDF", Context);
                }
                else
                {
                    existente.Binario = common.Reporting("DptoAnexo" + Anexo.ToString(), "&id=" + LiquidacionId.ToString(), "PDF", Context);
                }
                if (existente.Anexo.Orden == 10)
                {
                    existente.Excel = common.Reporting("DptoAnexo2bis", "&id=" + LiquidacionId.ToString(), "EXCELOPENXML", Context);
                }
                else if (existente.Anexo.Orden == 14)
                {
                    existente.Excel = common.Reporting("DptoAnexo1bis", "&id=" + LiquidacionId.ToString(), "EXCELOPENXML", Context);
                }
                else
                {
                    existente.Excel = common.Reporting("DptoAnexo" + Anexo.ToString(), "&id=" + LiquidacionId.ToString(), "EXCELOPENXML", Context);
                }
                existente.UsuarioGenerador = _common.TraePersona();
                existente.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Update(existente);
            }
        }
        public void GeneraExcelCCD(int Anexo, int LiquidacionId, bool SoloExcel)
        {
            var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/Plantillas/PlantillaControlCCD.xlsx"));
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                var liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                var Personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == LiquidacionId && x.UnidadOrigen!=null).OrderBy(x => x.Persona.Cuil);
                int renglon = 2;
                foreach (var persona in Personas)
                {
                    workSheet.Cells[renglon, 1].Value = persona.Persona.DNI;
                    workSheet.Cells[renglon, 2].Value = persona.Persona.Apellido;
                    workSheet.Cells[renglon, 3].Value = persona.Persona.Nombres;
                    workSheet.Cells[renglon, 4].Value = persona.Categoria.Nombre;
                    workSheet.Cells[renglon, 5].Value = persona.UnidadOrigen.Nombre;
                    workSheet.Cells[renglon, 6].Value = persona.UnidadDestino.Nombre;
                    workSheet.Cells[renglon, 7].Value = persona.UnidadDestino.Codigo;
                    workSheet.Cells[renglon, 8].Value = Convert.ToDateTime(persona.ExpedienteFecha).ToString("dd/MM/yyyy");
                    workSheet.Cells[renglon, 9].Value = persona.ExpedienteNro;
                    workSheet.Cells[renglon, 10].Value = Convert.ToDateTime(persona.FechaEscalaHaberes).ToString("dd/MM/yyyy");
                    workSheet.Cells[renglon, 11].Value = Convert.ToDateTime(persona.FechaEfectivizacionCCD).ToString("dd/MM/yyyy");
                    workSheet.Cells[renglon, 12].Value = Context.LiquidacionesRenglones.Where(x=>x.Persona.Id==persona.Id).Sum(x=>x.Importe*(x.Concepto.Signo==1?1:-1));
                    workSheet.Cells[renglon, 13].Value = persona.DocumentoNro;
                    workSheet.Cells[renglon, 14].Value = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == persona.Id && x.Embargo!=null).Sum(x => x.Importe);
                    workSheet.Cells[renglon, 15].Value = persona.DistanciaKm;
                    workSheet.Cells[renglon, 16].Value = persona.CantidadPersonasCCD;
                    workSheet.Cells[renglon, 17].Value = persona.CantidadPersonasCCDExcepcion;
                    workSheet.Cells[renglon, 18].Value = persona.Observaciones;
                    renglon = renglon + 1;
                }
                var existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.DPTO == true && x.Anexo.Orden == Anexo);
                if (existente == null)
                {
                    var anexo = new LiquidacionesAnexosDGAF();
                    anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == Anexo);
                    anexo.DPTO = true;
                    anexo.DGAF = false;
                    anexo.Organismos = false;
                    anexo.NombreArchivo = "Planilla Control CCD.xlsx";
                    anexo.Excel = package.GetAsByteArray();
                    anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                    anexo.FechaHoraGeneracion = DateTime.Now;
                    Context.LiquidacionesAnexosDGAF.Add(anexo);
                }
                else
                {
                    existente.Excel = package.GetAsByteArray();
                    existente.NombreArchivo = "Planilla Control CCD.xlsx";
                    existente.FechaHoraGeneracion = DateTime.Now;
                    Context.LiquidacionesAnexosDGAF.Update(existente);
                }
                return;
            }
        }

        public decimal TraeValor(IQueryable<LiquidacionesRenglones> renglones,int Codigo,string Subcodigo)
        {
            var renglon= renglones.FirstOrDefault(x => x.Concepto.Codigo == Codigo && x.Concepto.SubCodigo == Subcodigo);
            if (renglon!=null)
            {
                return renglon.Importe;
            }
            else
            {
                return 0;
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
            var planillas = Context.LiquidacionesAnexosDGAF.Where(x => x.Liquidacion.Id == docu.Id && x.DPTO == true).OrderBy(x=>x.Anexo.Orden);
            foreach (var planilla in planillas)
            {
                DocumentosSubidaDTO docuinterno = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, (planilla.Binario == null && planilla.Excel != null) ? planilla.Excel : planilla.Binario, planilla.Anexo.Nombre, 13, 0,null,(planilla.Binario == null && planilla.Excel != null)? planilla.Anexo.Nombre + ".xlsx" : planilla.Anexo.Nombre + ".pdf");
                documentos.Add(docuinterno.Token);
            }
            DocumentosSubidaDTO docunuevo = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, null , "Anexos DPTO Correspondientes a "+planillas.FirstOrDefault().Liquidacion.Nombre, 13, docu.FirmanteDNI, documentos);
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
            return RedirectToAction("Index", "AnexosDPTO");
        }

        [ValidarPermisos]
        public ActionResult _GeneraDocumentos(int liquidacionId)
        {
            var anexos = new CalculoAnexosDPTO();
            var nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 1);
            anexos.NombreAnexo1 = nombre.Nombre;
            anexos.Anexo1 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 2);
            anexos.NombreAnexo2 = nombre.Nombre;
            anexos.Anexo2 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 3);
            anexos.NombreAnexo3 = nombre.Nombre;
            anexos.Anexo3 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 4);
            anexos.NombreAnexo4 = nombre.Nombre;
            anexos.Anexo4 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 5);
            anexos.NombreAnexo5 = nombre.Nombre;
            anexos.Anexo5 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 6);
            anexos.NombreAnexo6 = nombre.Nombre;
            anexos.Anexo6 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 7);
            anexos.NombreAnexo7 = nombre.Nombre;
            anexos.Anexo7 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 8);
            anexos.NombreAnexo8 = nombre.Nombre;
            anexos.Anexo8 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 9);
            anexos.NombreAnexo9 = nombre.Nombre;
            anexos.Anexo9 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 10);
            anexos.NombreAnexo10 = nombre.Nombre;
            anexos.Anexo10 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 11);
            anexos.NombreAnexo11 = nombre.Nombre;
            anexos.Anexo11 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 12);
            anexos.NombreAnexo12 = nombre.Nombre;
            anexos.Anexo12 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 13);
            anexos.NombreAnexo13 = nombre.Nombre;
            anexos.Anexo13 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 14);
            anexos.NombreAnexo14 = nombre.Nombre;
            anexos.Anexo14 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 15);
            anexos.NombreAnexo15 = nombre.Nombre;
            anexos.Anexo15 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DPTO == true && x.Orden == 16);
            anexos.NombreAnexo16 = nombre.Nombre;
            anexos.Anexo16 = true;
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
            if (anexos.Anexo16 == true)
            {
                GeneraExcelCCD(16, anexos.LiquidacionId, false);
                Context.SaveChanges();
            }
            AddPageAlerts(PageAlertType.Success, "Se Genero Correctamente el Documento");
            return RedirectToAction("Index", "AnexosDPTO");
        }
    }
}