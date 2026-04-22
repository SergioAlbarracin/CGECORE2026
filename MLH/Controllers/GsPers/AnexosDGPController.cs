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

namespace MicPersonas20.Controllers
{
    public class AnexosDGPController : BaseController
    {
        ApiIntranetEA api = new ApiIntranetEA();
        public AnexosDGPController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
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
            ViewBag.EsAdministrador = _common.TraePersona().EsAdministrador;
            return View();
        }

        [ValidarPermisos]
        public IActionResult AnexosDataTable(int liquidacionId)
        {
            var anexos = Context.LiquidacionesAnexosDGAF.Where(x => x.Liquidacion.Id == liquidacionId && x.DGP == true).OrderBy(x => x.Anexo.Id).Select(x => new AnexosDGAFDTO { Id = x.Id, Nombre = x.Anexo.Nombre, Administrador = _common.TraePersona().EsAdministrador.ToString(), Orden = x.Anexo.Orden, FechaHora = x.FechaHoraGeneracion.ToString("dd/MM/yyyy HH:mm"), Binario = x.Anexo.Binario, PDF = x.Anexo.PDF, Excel = x.Anexo.Excel, VistaPrevia = x.Anexo.VistaPrevia });
            return DataTable(anexos);
        }

        [ValidarPermisos]
        public ActionResult _Calculo(int liquidacionId)
        {
            var anexos = new CalculoAnexosDPTO();
            var nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DGP == true && x.Orden == 1);
            anexos.NombreAnexo1 = nombre.Nombre;
            anexos.Anexo1 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DGP == true && x.Orden == 2);
            anexos.NombreAnexo2 = nombre.Nombre;
            anexos.Anexo2 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DGP == true && x.Orden == 3);
            anexos.NombreAnexo3 = nombre.Nombre;
            anexos.Anexo3 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DGP == true && x.Orden == 4);
            anexos.NombreAnexo4 = nombre.Nombre;
            anexos.Anexo4 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DGP == true && x.Orden == 5);
            anexos.NombreAnexo5 = nombre.Nombre;
            anexos.Anexo5 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DGP == true && x.Orden == 6);
            anexos.NombreAnexo6 = nombre.Nombre;
            anexos.Anexo6 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DGP == true && x.Orden == 7);
            anexos.NombreAnexo7 = nombre.Nombre;
            anexos.Anexo7 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DGP == true && x.Orden == 8);
            anexos.NombreAnexo8 = nombre.Nombre;
            anexos.Anexo8 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DGP == true && x.Orden == 9);
            anexos.NombreAnexo9 = nombre.Nombre;
            anexos.Anexo9 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DGP == true && x.Orden == 10);
            anexos.NombreAnexo10 = nombre.Nombre;
            anexos.Anexo10 = true;
            anexos.LiquidacionId = liquidacionId;
            return PartialView(anexos);
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Calculo(CalculoAnexosDPTO anexos)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(anexos.LiquidacionId);
            liquidacion.TokenDGP = null;
            liquidacion.QRDGP= null;
            Context.LiquidacionesMensuales.Update(liquidacion);
            Context.SaveChanges();
            if (anexos.Anexo1 == true)
            {
                CalculaAnexoExcel(1, anexos.LiquidacionId, true);
                Context.SaveChanges();
            }
            if (anexos.Anexo2 == true)
            {
                CalculaAnexoExcel(2, anexos.LiquidacionId, true);
                Context.SaveChanges();
            }
            if (anexos.Anexo3 == true)
            {
                CalculaAnexoExcel(3, anexos.LiquidacionId, true);
                Context.SaveChanges();
            }
            if (anexos.Anexo4 == true)
            {
                CalculaAnexoExcel(4, anexos.LiquidacionId, true);
                Context.SaveChanges();
            }
            if (anexos.Anexo5 == true)
            {
                CalculaAnexoExcel(5, anexos.LiquidacionId, true);
                Context.SaveChanges();
            }
            if (anexos.Anexo6 == true)
            {
                CalculaAnexoExcel(6, anexos.LiquidacionId, true);
                Context.SaveChanges();
            }
            if (anexos.Anexo7 == true)
            {
                CalculaAnexoExcel(7, anexos.LiquidacionId, true);
                Context.SaveChanges();
            }
            if (anexos.Anexo8 == true)
            {
                CalculaAnexoExcel(8, anexos.LiquidacionId, true);
                Context.SaveChanges();
            }
            if (anexos.Anexo9 == true)
            {
                CalculaAnexoCCD(9, anexos.LiquidacionId, true);
                Context.SaveChanges();
            }
            if (anexos.Anexo10 == true)
            {
                CalculaAnexoCP(10, anexos.LiquidacionId, true);
                Context.SaveChanges();
            }
            AddPageAlerts(PageAlertType.Success, "Se Calcularon correctamente Los Anexos");

            return RedirectToAction("Index", "AnexosDGP");
        }
        public void CalculaAnexoExcel(int Anexo, int LiquidacionId, bool SoloExcel)
        {
            var existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.DGP == true && x.Anexo.Orden == Anexo);
            if (existente == null)
            {
                var anexo = new LiquidacionesAnexosDGAF();
                anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.DGP == true && x.Orden == Anexo);
                anexo.DPTO = false;
                anexo.DGAF = false;
                anexo.DGP = true;
                anexo.Excel = CompletaAnexo(Anexo, LiquidacionId);
                anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                anexo.UsuarioGenerador = _common.TraePersona();
                anexo.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Add(anexo);
            }
            else
            {
                existente.Excel = CompletaAnexo(Anexo, LiquidacionId);
                existente.UsuarioGenerador = _common.TraePersona();
                existente.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Update(existente);
            }
        }

        public byte[] CompletaAnexo(int Anexo, int LiquidacionId)
        {
            var version = Context.ConceptosDGP.Max(x => x.Version);
            string archivo = "c:/inetpub/wwwroot/Plantillas/PlantillaDGPV"+version.ToString().Trim()+".xlsx";
            var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes(archivo));
            if (Anexo == 7 || Anexo==8)
            {
                memoryStream = new MemoryStream(System.IO.File.ReadAllBytes(archivo));
            }
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                List<LiquidacionesPersonas> Personas = new List<LiquidacionesPersonas>();
                switch (Anexo)
                {
                    case 1:
                        Personas = Context.LiquidacionesPersonas.Where(x => x.Bloqueado==false && x.Liquidacion.Id == LiquidacionId && (x.Categoria.CodigoCGE >= 2101 && x.Categoria.CodigoCGE <= 2111) && Context.LiquidacionesRenglones.Count(z => z.Persona.Id == x.Id && z.Importe!=0) > 0).ToList();
                        break;
                    case 2:
                        Personas = Context.LiquidacionesPersonas.Where(x => x.Bloqueado == false && x.Liquidacion.Id == LiquidacionId && (x.Categoria.CodigoCGE >= 2201 && x.Categoria.CodigoCGE <= 2208) && Context.LiquidacionesRenglones.Count(z => z.Persona.Id == x.Id && z.Importe != 0) > 0).ToList();
                        break;
                    case 3:
                        Personas = Context.LiquidacionesPersonas.Where(x => x.Bloqueado == false && x.Liquidacion.Id == LiquidacionId && (x.Categoria.CodigoCGE >= 2209 && x.Categoria.CodigoCGE <= 2213) && Context.LiquidacionesRenglones.Count(z => z.Persona.Id == x.Id && z.Importe != 0) > 0).ToList();
                        break;
                    case 4:
                        Personas = Context.LiquidacionesPersonas.Where(x => x.Bloqueado == false && x.Liquidacion.Id == LiquidacionId && ((x.Categoria.CodigoCGE >= 2300 && x.Categoria.CodigoCGE <= 2311) ||(x.Categoria.CodigoCGE >= 2501 && x.Categoria.CodigoCGE <= 2503)) && Context.LiquidacionesRenglones.Count(z => z.Persona.Id == x.Id && z.Importe != 0) > 0).ToList();
                        break;
                    case 5:
                        Personas = Context.LiquidacionesPersonas.Where(x => x.Bloqueado == false && x.Liquidacion.Id == LiquidacionId && ((x.Categoria.CodigoCGE >= 2350 && x.Categoria.CodigoCGE <= 2357) || (x.Categoria.CodigoCGE >= 2601 && x.Categoria.CodigoCGE <= 2603)) && Context.LiquidacionesRenglones.Count(z => z.Persona.Id == x.Id && z.Importe != 0) > 0).ToList();
                        break;
                    case 6:
                        Personas = Context.LiquidacionesPersonas.Where(x => x.Bloqueado == false && x.Liquidacion.Id == LiquidacionId && x.Categoria.Escalafon.Docente== true && Context.LiquidacionesRenglones.Count(z => z.Persona.Id == x.Id && z.Importe != 0) > 0).ToList();
                        break;
                    case 7:
                        Personas = Context.LiquidacionesPersonas.Where(x => x.Bloqueado == false && x.Liquidacion.Id == LiquidacionId && x.Categoria.Escalafon.Civil == true && Context.LiquidacionesRenglones.Count(z => z.Persona.Id == x.Id && z.Importe != 0) > 0).ToList();
                        break;
                    case 8:
                        Personas = Context.LiquidacionesPersonas.Where(x => x.Bloqueado == false && x.Liquidacion.Id == LiquidacionId && (x.Categoria.Escalafon.Id==5) && Context.LiquidacionesRenglones.Count(z => z.Persona.Id == x.Id && z.Importe != 0) > 0).ToList();
                        break;
                }
                int renglon = 2;
                var columnastotales = Context.ConceptosDGP.Where(x=>x.Version==version).OrderBy(x => x.Codigo).ThenBy(x => x.Subcodigo).ToArray();
                foreach (var persona in Personas)
                {
                    var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == persona.Id && (x.Concepto.Haber == true || x.Concepto.Debe == true));
                    workSheet.Cells[renglon, 1].Value = persona.Persona.DNI;
                    workSheet.Cells[renglon, 2].Value = persona.Persona.Apellido;
                    workSheet.Cells[renglon, 3].Value = persona.Persona.Nombres;
                    workSheet.Cells[renglon, 4].Value = persona.Categoria.Abreviatura;
                    int columnascero = Context.ConceptosDGP.Where(x=>x.Version==version).OrderByDescending(x => x.Columna).FirstOrDefault().Columna;
                    for (int x = 5; x <= columnascero; x++)
                    {
                        workSheet.Cells[renglon, x].Value = 0;
                    }
                    workSheet.Cells[renglon, columnascero+1].Value = "Permanente";
                    if (persona.Categoria.Escalafon.Civil == true)
                    {
                        if (persona.Persona.Escalafon == 8 || persona.Persona.Escalafon == 19)
                        {
                            workSheet.Cells[renglon, columnascero + 1].Value = "Contratado";
                        }
                        if (persona.Persona.Escalafon == 20 || persona.Persona.Escalafon == 7)
                        {
                            workSheet.Cells[renglon, columnascero + 1].Value = "Temporario";
                        }
                    }
                    if (persona.Categoria.Escalafon.Docente == true)
                    {
                        if (persona.Persona.ArmaEspecialidad != null)
                        {
                            if (persona.Persona.ArmaEspecialidad.Id == 28)
                            {
                                workSheet.Cells[renglon, columnascero + 1].Value = "Temporario";
                            }
                        }
                    }
                    foreach (var renglonliquidacion in renglones)
                    {
                        decimal bloqueos = Context.Bloqueos.Where(z => z.Liquidacion.Id == renglonliquidacion.Liquidacion.Id && z.Persona.Id == renglonliquidacion.Persona.Persona.Id && z.FechaBaja == null && renglonliquidacion.Concepto.Id == z.Concepto.Id).Sum(y => Math.Abs(y.Importe));
                        if (renglonliquidacion.Importe > bloqueos)
                        {
                            var columnas = columnastotales.Where(x => x.Codigo == renglonliquidacion.Concepto.Codigo && x.Subcodigo.Trim() == renglonliquidacion.Concepto.SubCodigo.Trim());
                            foreach (var columna in columnas)
                            {
                                workSheet.Cells[renglon, columna.Columna].Value = Convert.ToDecimal(workSheet.Cells[renglon, columna.Columna].Value) + Math.Abs(renglonliquidacion.Importe);
                            }
                        }
                    }
                    renglon = renglon + 1;
                }
                return package.GetAsByteArray();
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
        public IActionResult _DescargaExcel(int id)
        {
            var anexo = Context.LiquidacionesAnexosDGAF.Find(id);
            return File(anexo.Excel, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",anexo.Anexo.Nombre+".XLSX");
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
            var planillas = Context.LiquidacionesAnexosDGAF.Where(x => x.Liquidacion.Id == docu.Id && x.DGP == true).OrderBy(x=>x.Anexo.Orden);
            foreach (var planilla in planillas)
            {
                DocumentosSubidaDTO docuinterno = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, (planilla.Binario == null && planilla.Excel != null) ? planilla.Excel : planilla.Binario, planilla.Anexo.Nombre, 17, 0,null,(planilla.Binario == null && planilla.Excel != null)? planilla.Anexo.Nombre + ".xlsx" : planilla.Anexo.Nombre + ".pdf");
                documentos.Add(docuinterno.Token);
            }
            DocumentosSubidaDTO docunuevo = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, null , "Anexos DGP Correspondientes a "+planillas.FirstOrDefault().Liquidacion.Nombre, 17, docu.FirmanteDNI, documentos);
            var liquidacion = Context.LiquidacionesMensuales.Find(docu.Id);
            liquidacion.TokenDGP = docunuevo.Token;
            liquidacion.QRDGP = docunuevo.QR;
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
            return RedirectToAction("Index", "AnexosDGP");
        }

        [ValidarPermisos]
        public ActionResult _GeneraDocumentos(int liquidacionId)
        {
            var anexos = new CalculoAnexosDPTO();
            var nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DGP == true && x.Orden == 1);
            anexos.NombreAnexo1 = nombre.Nombre;
            anexos.Anexo1 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DGP == true && x.Orden == 2);
            anexos.NombreAnexo2 = nombre.Nombre;
            anexos.Anexo2 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DGP == true && x.Orden == 3);
            anexos.NombreAnexo3 = nombre.Nombre;
            anexos.Anexo3 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DGP == true && x.Orden == 4);
            anexos.NombreAnexo4 = nombre.Nombre;
            anexos.Anexo4 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DGP == true && x.Orden == 5);
            anexos.NombreAnexo5 = nombre.Nombre;
            anexos.Anexo5 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DGP == true && x.Orden == 6);
            anexos.NombreAnexo6 = nombre.Nombre;
            anexos.Anexo6 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DGP == true && x.Orden == 7);
            anexos.NombreAnexo7 = nombre.Nombre;
            anexos.Anexo7 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DGP == true && x.Orden == 8);
            anexos.NombreAnexo8 = nombre.Nombre;
            anexos.Anexo8 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DGP == true && x.Orden == 9);
            anexos.NombreAnexo9 = nombre.Nombre;
            anexos.Anexo9 = true;
            nombre = Context.AnexosDGAF.FirstOrDefault(x => x.DGP == true && x.Orden == 10);
            anexos.NombreAnexo10 = nombre.Nombre;
            anexos.Anexo10 = true;
            anexos.LiquidacionId = liquidacionId;
            return PartialView(anexos);
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _GeneraDocumentos(CalculoAnexosDPTO anexos)
        {
            if (anexos.Anexo1 == true)
            {
                CalculaAnexoExcel(1, anexos.LiquidacionId, true);
                Context.SaveChanges();
            }
            if (anexos.Anexo2 == true)
            {
                CalculaAnexoExcel(2, anexos.LiquidacionId, true);
                Context.SaveChanges();
            }
            if (anexos.Anexo3 == true)
            {
                CalculaAnexoExcel(3, anexos.LiquidacionId, true);
                Context.SaveChanges();
            }
            if (anexos.Anexo4 == true)
            {
                CalculaAnexoExcel(4, anexos.LiquidacionId, true);
                Context.SaveChanges();
            }
            if (anexos.Anexo5 == true)
            {
                CalculaAnexoExcel(5, anexos.LiquidacionId, true);
                Context.SaveChanges();
            }
            if (anexos.Anexo6 == true)
            {
                CalculaAnexoExcel(6, anexos.LiquidacionId, true);
                Context.SaveChanges();
            }
            if (anexos.Anexo7 == true)
            {
                CalculaAnexoExcel(7, anexos.LiquidacionId, true);
                Context.SaveChanges();
            }
            if (anexos.Anexo8 == true)
            {
                CalculaAnexoExcel(8, anexos.LiquidacionId, true);
                Context.SaveChanges();
            }
            if (anexos.Anexo9 == true)
            {
                CalculaAnexoCCD(9, anexos.LiquidacionId, true);
                Context.SaveChanges();
            }
            if (anexos.Anexo10 == true)
            {
                CalculaAnexoCP(10, anexos.LiquidacionId, true);
                Context.SaveChanges();
            }
            AddPageAlerts(PageAlertType.Success, "Se Genero Correctamente el Documento");

            return RedirectToAction("Index", "AnexosDGP");
        }
        public void CalculaAnexoCCD(int Anexo, int LiquidacionId, bool SoloExcel)
        {
            var existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.DGP == true && x.Anexo.Orden == Anexo);
            if (existente == null)
            {
                var anexo = new LiquidacionesAnexosDGAF();
                anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.DGP == true && x.Orden == Anexo);
                anexo.DPTO = false;
                anexo.DGAF = false;
                anexo.DGP = true;
                anexo.Excel = CompletaAnexoCCD(Anexo, LiquidacionId);
                anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                anexo.UsuarioGenerador = _common.TraePersona();
                anexo.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Add(anexo);
            }
            else
            {
                existente.Excel = CompletaAnexoCCD(Anexo, LiquidacionId);
                existente.UsuarioGenerador = _common.TraePersona();
                existente.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Update(existente);
            }
        }
        public byte[] CompletaAnexoCCD(int Anexo, int LiquidacionId)
        {
            var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/Plantillas/PlantillaCambioDestino.xlsx"));
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                List<LiquidacionesPersonas> Personas = new List<LiquidacionesPersonas>();
                var liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                Personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Tipo.Id == 5 && x.Liquidacion.Periodo==liquidacion.Periodo).OrderBy(x=>x.Liquidacion.NumeroCCD).ToList();
                int renglon = 2;
                foreach (var persona in Personas)
                {
                    var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == persona.Id);
                    workSheet.Cells[renglon, 1].Value = persona.Liquidacion.NumeroCCD;
                    workSheet.Cells[renglon, 2].Value = persona.Persona.DNI;
                    workSheet.Cells[renglon, 3].Value = persona.Persona.Apellido;
                    workSheet.Cells[renglon, 4].Value = persona.Persona.Nombres;
                    workSheet.Cells[renglon, 5].Value = persona.Categoria.Abreviatura;
                    for (int x = 6; x <= 13; x++)
                    {
                        workSheet.Cells[renglon, x].Value = 0;
                    }
                    foreach (var renglonliquidacion in renglones)
                    {
                        string concepto = renglonliquidacion.Concepto.Codigo.ToString() + renglonliquidacion.Concepto.SubCodigo;
                        switch (concepto.Trim())
                        {
                            case "600":
                                workSheet.Cells[renglon, 6].Value = Convert.ToDecimal(workSheet.Cells[renglon, 6].Value) + Math.Abs(renglonliquidacion.Importe);
                                break;
                            case "601":
                                workSheet.Cells[renglon, 7].Value = Convert.ToDecimal(workSheet.Cells[renglon, 7].Value) + Math.Abs(renglonliquidacion.Importe);
                                break;
                            case "602":
                                workSheet.Cells[renglon, 8].Value = Convert.ToDecimal(workSheet.Cells[renglon, 8].Value) + Math.Abs(renglonliquidacion.Importe);
                                break;
                            case "603":
                                workSheet.Cells[renglon, 9].Value = Convert.ToDecimal(workSheet.Cells[renglon, 9].Value) + Math.Abs(renglonliquidacion.Importe);
                                break;
                            case "604":
                                workSheet.Cells[renglon, 10].Value = Convert.ToDecimal(workSheet.Cells[renglon, 10].Value) + Math.Abs(renglonliquidacion.Importe);
                                break;
                            case "607":
                                workSheet.Cells[renglon, 11].Value = Convert.ToDecimal(workSheet.Cells[renglon, 11].Value) + Math.Abs(renglonliquidacion.Importe);
                                break;
                            case "610T":
                                workSheet.Cells[renglon, 12].Value = Convert.ToDecimal(workSheet.Cells[renglon, 12].Value) + Math.Abs(renglonliquidacion.Importe);
                                break;
                            case "5610T":
                                workSheet.Cells[renglon, 13].Value = Convert.ToDecimal(workSheet.Cells[renglon, 13].Value) + Math.Abs(renglonliquidacion.Importe);
                                break;
                        }
                    }
                    renglon = renglon + 1;
                }
                return package.GetAsByteArray();
            }
        }
        public void CalculaAnexoCP(int Anexo, int LiquidacionId, bool SoloExcel)
        {
            var existente = Context.LiquidacionesAnexosDGAF.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Anexo.DGP == true && x.Anexo.Orden == Anexo);
            if (existente == null)
            {
                var anexo = new LiquidacionesAnexosDGAF();
                anexo.Anexo = Context.AnexosDGAF.FirstOrDefault(x => x.DGP == true && x.Orden == Anexo);
                anexo.DPTO = false;
                anexo.DGAF = false;
                anexo.DGP = true;
                anexo.Excel = CompletaAnexoCP(Anexo, LiquidacionId);
                anexo.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                anexo.UsuarioGenerador = _common.TraePersona();
                anexo.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Add(anexo);
            }
            else
            {
                existente.Excel = CompletaAnexoCP(Anexo, LiquidacionId);
                existente.UsuarioGenerador = _common.TraePersona();
                existente.FechaHoraGeneracion = DateTime.Now;
                Context.LiquidacionesAnexosDGAF.Update(existente);
            }
        }
        public byte[] CompletaAnexoCP(int Anexo, int LiquidacionId)
        {
            var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/Plantillas/PlantillaCP.xlsx"));
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                List<LiquidacionesPersonas> Personas = new List<LiquidacionesPersonas>();
                var liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                decimal militares = Context.LiquidacionesRenglones.Where(x => x.Persona.Categoria.Escalafon.Militar == true && x.Liquidacion.Id == LiquidacionId && (x.Concepto.ContribucionPatronal == true || x.Concepto.Signo == 4)).Sum(x=>x.Importe);
                decimal civiles = Context.LiquidacionesRenglones.Where(x => x.Persona.Categoria.Escalafon.Civil == true && x.Liquidacion.Id == LiquidacionId && (x.Concepto.ContribucionPatronal == true || x.Concepto.Signo == 4)).Sum(x => x.Importe);
                decimal docentes = Context.LiquidacionesRenglones.Where(x => x.Persona.Categoria.Escalafon.Docente == true && x.Liquidacion.Id == LiquidacionId && (x.Concepto.ContribucionPatronal == true || x.Concepto.Signo == 4)).Sum(x => x.Importe);
                workSheet.Cells[2, 2].Value = militares;
                workSheet.Cells[3, 2].Value = civiles;
                workSheet.Cells[4, 2].Value = docentes;
                return package.GetAsByteArray();
            }
        }

    }
}