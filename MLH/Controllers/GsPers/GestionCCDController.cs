using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System;
using System.Drawing;
using Microsoft.AspNetCore.Identity;
using DAL.Security;
using System.IO;
using System.Collections.Generic;
using OfficeOpenXml;
using QRCoder;
using Microsoft.SqlServer.Management.Smo;
using System.Runtime.ConstrainedExecution;

namespace MicPersonas20.Controllers
{
    public class GestionCCDController : BaseController
    {
        public GestionCCDController(MicPersonas20Context context, SignInManager<DAL.Data.User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            int liquidacionid = 0;
            if (Request.Cookies["LiquidacionCCDId"] == null)
            {
                liquidacionid = Context.LiquidacionesMensuales.OrderByDescending(x => x.Id).FirstOrDefault(x => x.Tipo.GestionCCD == true).Id;
                Response.Cookies.Append("LiquidacionCCDId", liquidacionid.ToString());
            }
            else
            {
                if (Convert.ToInt32(Request.Cookies["LiquidacionCCDId"]) == 0)
                {
                    liquidacionid = Context.LiquidacionesMensuales.OrderByDescending(x => x.Id).FirstOrDefault(x => x.Tipo.GestionCCD == true).Id;
                    Response.Cookies.Append("LiquidacionCCDId", liquidacionid.ToString());
                }
                else
                {
                    liquidacionid = Convert.ToInt32(Request.Cookies["LiquidacionCCDId"]);
                }
            }
            ViewBag.LiquidacionCCDId = liquidacionid.ToString();
            var liquidacion = Context.LiquidacionesMensuales.Find(liquidacionid);
            ViewBag.PermiteEditar = true;
            if (liquidacion!=null)
            {
                ViewBag.LiquidacionCCDNombre = liquidacion.Nombre;
                if (liquidacion.FechaPublicacionDGAF != null)
                {
                    ViewBag.PermiteEditar = false;
                }
            }
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.Where(x=>x.Tipo.GestionCCD==true).OrderByDescending(x => x.NumeroCCD).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Estados = Context.EstadosCET.OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return View();
        }
        [ValidarPermisos]
        public IActionResult GestionCCDDataTable(int LiquidacionId,int PersonaId,int EstadoId)
        {
            var persona = _common.TraePersona();
            var liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
            var personas = Context.CertificadoEfectivizacionTraslado
                    .Where(x => x.Liquidacion != null && x.FechaBaja == null && (x.Liquidacion.Liquidacion.Id == LiquidacionId || LiquidacionId == 0) && (x.Persona.Id == PersonaId || PersonaId == 0) && (x.EstadoCET.Id==EstadoId || EstadoId==0))
                    .OrderByDescending(x => x.FechaHora)
                    .Select(x => new GestionCCDDTO
                    {
                        Apellido = x.Persona.Apellido,
                        GradoAbreviatura = x.Persona.Categoria.Abreviatura,
                        Origen = x.Liquidacion.UnidadOrigen.Codigo.ToString() + " - " + x.Liquidacion.UnidadOrigen.Abreviatura,
                        Destino = x.Liquidacion.UnidadDestino.Codigo.ToString() + " - " + x.Liquidacion.UnidadDestino.Abreviatura,
                        DNI = x.Persona.DNI.ToString(),
                        LiquidacionId = x.Liquidacion.Id,
                        CETId = x.Id,
                        Id = Convert.ToInt32(x.Id),
                        Nombres = x.Persona.Nombres,
                        NOU = x.Persona.NOU.ToString(),
                        ConPDF = (x.NombreArchivoDocumentacionRespaldatoria ?? "").ToUpper().Contains(".PDF") ? true : false,
                        NumeroProceso = x.Liquidacion.Liquidacion.NumeroCCD,
                        Km = x.Liquidacion.DistanciaKm + x.Liquidacion.KilometrosExtras,
                        Estado = x.EstadoCET.Nombre,
                        EstadoId = x.EstadoCET.Id,
                        PermiteEditar = x.Liquidacion.Liquidacion.FechaPublicacionDGAF == null ? true : false,
                        NumeroCertificado = x.Id,
                        Bloqueado = x.Liquidacion.Bloqueado,
                        PersonasCCD = x.Liquidacion.CantidadPersonasCCDExcepcion>0?x.Liquidacion.CantidadPersonasCCDExcepcion:x.Liquidacion.CantidadPersonasCCD,
                        PersonasCET = (Context.CertificadEfectivizacionTrasladoPersonas.Count(z => z.Cabecera.Id == x.Id)+1).ToString()
                    }).Union(
                Context.LiquidacionesPersonas
                .Where(x => x.Liquidacion.Tipo.GestionCCD == true && (x.Liquidacion.Id == LiquidacionId || LiquidacionId == 0) && (x.Persona.Id == PersonaId || PersonaId == 0) && (x.EstadoCET.Id == 1 || x.EstadoCET.Id==7) && x.Token != null && (x.EstadoCET.Id==EstadoId || EstadoId==0))
                .Select(x => new GestionCCDDTO
                {
                    Apellido = x.Persona.Apellido,
                    GradoAbreviatura = x.Persona.Categoria.Abreviatura,
                    Origen = x.UnidadOrigen.Codigo.ToString() + " - " + x.UnidadOrigen.Abreviatura,
                    Destino = x.UnidadDestino.Codigo.ToString() + " - " + x.UnidadDestino.Abreviatura,
                    DNI = x.Persona.DNI.ToString(),
                    NumeroProceso = x.Liquidacion.NumeroCCD,
                    LiquidacionId = x.Id,
                    CETId = 0,
                    Id = Convert.ToInt32(x.Id),
                    Km = x.DistanciaKm + x.KilometrosExtras,
                    Nombres = x.Persona.Nombres,
                    NOU = x.Persona.NOU.ToString(),
                    ConPDF = false,
                    Estado = x.EstadoCET.Nombre,
                    EstadoId = x.EstadoCET.Id,
                    PermiteEditar = x.Liquidacion.FechaPublicacionDGAF == null ? true : false,
                    NumeroCertificado = 0,
                    PersonasCCD = x.CantidadPersonasCCDExcepcion > 0 ? x.CantidadPersonasCCDExcepcion : x.CantidadPersonasCCD,
                    PersonasCET = ""
                }
                    ));
            Response.Cookies.Append("LiquidacionCCDId", LiquidacionId.ToString());
            return DataTable(personas);
        }
        [ValidarPermisos]
        public ActionResult _Renglones(int Id)
        {
            ViewBag.PersonalId = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public ActionResult _RenglonesCET(int Id)
        {
            ViewBag.PersonalId = Context.CertificadoEfectivizacionTraslado.Find(Id).Liquidacion.Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _Recibo(int Id)
        {
            var liquidacionpersona =Context.LiquidacionesPersonas.Find(Convert.ToInt64(Id));
            string parametros = "&personaid=" + liquidacionpersona.Persona.Id;
            parametros += "&id=" + Id.ToString();
            parametros += "&periodoinicial=0";
            parametros += "&periodofinal=0";
            parametros += "&completo=1";
            parametros += "&Provisorio=0";
            var recibo = new Recibo();
            recibo.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("RecibosHaberesPersonaULh", parametros, "PDF", Context));
            return PartialView(recibo);
        }
        [ValidarPermisos]
        public IActionResult _ReciboCET(int Id)
        {
            var liquidacionpersona = Context.CertificadoEfectivizacionTraslado.Find(Id).Liquidacion;
            string parametros = "&personaid=" + liquidacionpersona.Persona.Id;
            parametros += "&id=" + liquidacionpersona.Id.ToString();
            parametros += "&periodoinicial=0";
            parametros += "&periodofinal=0";
            parametros += "&completo=1";
            parametros += "&Provisorio=0";
            var recibo = new Recibo();
            recibo.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("RecibosHaberesPersonaULh", parametros, "PDF", Context));
            return PartialView(recibo);
        }
        [ValidarPermisos]
        public IActionResult _VerCertificado(int Id)
        {
            var cet = Context.CertificadoEfectivizacionTraslado.Find(Id);
            var liquidacionpersona = cet.Liquidacion;
            string parametros = "&id=" + cet.Id.ToString();
            var recibo = new Recibo();
            recibo.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("CertificadoEfectivizacionTraslado", parametros, "PDF", Context));
            return PartialView(recibo);
        }
        [ValidarPermisos]
        public IActionResult _DescargaDocumento(int Id)
        {
            var cet = Context.CertificadoEfectivizacionTraslado.Find(Id);
            var liquidacionpersona = cet.Liquidacion;
            return File(cet.DocumentacionRespaldatoria, "application/pdf", cet.NombreArchivoDocumentacionRespaldatoria);
        }
        [ValidarPermisos]
        public ActionResult _LiquidaIndividual(int Id)
        {
            var liquidacion = Context.LiquidacionesPersonas.Find(Convert.ToInt64(Id));
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            servicio.LiquidaCCD(liquidacion.Liquidacion.Id,Id);
            ViewBag.PersonalId = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public ActionResult _ImportaDesdeExcel(int id)
        {
            ImportaExcelDTO importa = new ImportaExcelDTO();
            importa.Id = id;
            return PartialView(importa);
        }
        [ValidarPermisos]
        public ActionResult RenglonesDataTable(int PersonalId)
        {
            var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == PersonalId).OrderBy(x => x.Concepto.Codigo).ThenBy(x => x.Concepto.SubCodigo).Select(x => new LiquidacionesRenglonesDTO { Concepto = x.Concepto.Codigo.ToString().PadLeft(4, '0'), SubConcepto = x.Concepto.SubCodigo, Descripcion = x.Concepto.Nombre+(x.Concepto.Codigo==600?" - ("+((x.Persona.CantidadPersonasCCDExcepcion>0?x.Persona.CantidadPersonasCCDExcepcion.ToString():x.Persona.CantidadPersonasCCD.ToString()))+")":""), Id = x.Id, Observaciones = x.Observaciones, Ingresos = (x.Concepto.Signo == 1) ? x.Importe : 0, Egresos = (x.Concepto.Signo == 2) ? x.Importe : 0, Orden = 0 }).ToList();
            renglones.Add(new LiquidacionesRenglonesDTO { Orden = 2, SubConcepto = "", Descripcion = "Subtotales", Ingresos = renglones.Sum(x => x.Ingresos), Egresos = renglones.Sum(x => x.Egresos) });
            renglones.Add(new LiquidacionesRenglonesDTO { Orden = 3, SubConcepto = "", Descripcion = "Neto a Cobrar", Egresos = renglones.Where(x => x.Orden == 0).Sum(x => x.Ingresos) - renglones.Where(x => x.Orden == 0).Sum(x => x.Egresos) });
            return DataTable(renglones.AsQueryable());
        }
        public ActionResult IndividualDataTable(int PersonalId)
        {
            var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == PersonalId).OrderBy(x => x.Concepto.Codigo).ThenBy(x => x.Concepto.SubCodigo).Select(x => new LiquidacionesRenglonesDTO { Concepto = x.Concepto.Codigo.ToString().PadLeft(4, '0'), SubConcepto = x.Concepto.SubCodigo, Descripcion = x.Concepto.Nombre + (x.Concepto.Codigo == 600 ? " - (" + ((x.Persona.CantidadPersonasCCDExcepcion > 0 ? x.Persona.CantidadPersonasCCDExcepcion.ToString() : x.Persona.CantidadPersonasCCD.ToString())) + ")" : ""), Id = x.Id, Observaciones = x.Observaciones, Ingresos = (x.Concepto.Signo == 1) ? x.Importe : 0, Egresos = (x.Concepto.Signo == 2) ? x.Importe : 0, Orden = 0 }).ToList();
            renglones.Add(new LiquidacionesRenglonesDTO { Orden = 2, SubConcepto = "", Descripcion = "Subtotales", Ingresos = renglones.Sum(x => x.Ingresos), Egresos = renglones.Sum(x => x.Egresos) });
            renglones.Add(new LiquidacionesRenglonesDTO { Orden = 3, SubConcepto = "", Descripcion = "Neto a Cobrar", Egresos = renglones.Where(x => x.Orden == 0).Sum(x => x.Ingresos) - renglones.Where(x => x.Orden == 0).Sum(x => x.Egresos) });
            return DataTable(renglones.AsQueryable());
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _ImportaDesdeExcel(ImportaExcelDTO importa, IFormFile excel)
        {
            var liquidacion= Context.LiquidacionesMensuales.Find(importa.Id);
            if (importa.BorraRenglonesExistentes == true)
            {
                var familiares = Context.LiquidacionesFamiliaresCCD.Where(x => x.Persona.Liquidacion.Id == importa.Id);
                Context.LiquidacionesFamiliaresCCD.RemoveRange(familiares);
                var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Liquidacion.Id == importa.Id);
                Context.LiquidacionesRenglones.RemoveRange(renglones);
                var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == importa.Id);
                Context.LiquidacionesPersonas.RemoveRange(personas);
                Context.SaveChanges();
            }
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            bool actualizadamiliares = true;
            if (servicio.CompruebaConexionDGP()==false)
            {
                actualizadamiliares = false;
            }
            var memoryStream = new MemoryStream();
            excel.CopyTo(memoryStream);
            List<LiquidacionesPersonas> lista = new List<LiquidacionesPersonas>();
            using (var package = new ExcelPackage(memoryStream))
            {
                int cantidad = 0;
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    var persona = Context.Personas.OrderByDescending(x=>x.Id).FirstOrDefault(x => x.Baja==null && x.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                    if (persona==null)
                    {
                        AddPageAlerts(PageAlertType.Error, "Esta Persona No Existe DNI: " + Convert.ToInt32(workSheet.Cells[renglon, 1].Value).ToString()+" Renglon: "+renglon.ToString() + "!!!!");
                        return RedirectToAction("Index");
                    }
                    var existente = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.DNI == persona.DNI);
                    if (existente != null)
                    {
                        AddPageAlerts(PageAlertType.Error, "Esta Persona Ya Existe en Esta Liquidacion CCD DNI: "+persona.DNI.ToString()+"!!!!");
                        return RedirectToAction("Index");
                    }
                    LiquidacionesPersonas Persona = new LiquidacionesPersonas();
                    Persona.Persona = persona;
                    Persona.Liquidacion = liquidacion;
                    int ano = Convert.ToInt32(liquidacion.Periodo.ToString().Substring(0, 4));
                    Persona.Antiguedad = ((persona.FechaIngreso.Month <= 6 ? (ano - persona.FechaIngreso.Year) : (ano - (persona.FechaIngreso.Year + 1))) < 0 ? 0 : persona.FechaIngreso.Month <= 6 ? (ano - persona.FechaIngreso.Year) : (ano - (persona.FechaIngreso.Year + 1)));
                    Persona.Antiguedad = Persona.Antiguedad + persona.AnosExtras + (persona.MesesExtras >= 6 ? 1 : 0);
                    Persona.Antiguedad = Persona.Antiguedad - (persona.AnosDescuento + (persona.MesesDescuento >= 6 ? 1 : 0));
                    if (Persona.Antiguedad > 40)
                    {
                        Persona.Antiguedad = 40;
                    }
                    Persona.Categoria = persona.Categoria;
                    var Personaactualiza = Persona.Persona;
                    if (actualizadamiliares==true)
                    {
                        servicio.ActualizaFamiliares(Personaactualiza);
                        var familiaresccd = Context.Familiares.Where(x => x.Persona.Id == Personaactualiza.Id && x.FechaBaja == null && x.Convive == true);
                        Personaactualiza.CantidadPersonasCCD = 1;
                        foreach (var familiarccd in familiaresccd)
                        {
                            if (familiarccd.ConEmbargo == false)
                            {
                                if (familiarccd.Discapacidad == true)
                                {
                                    Personaactualiza.CantidadPersonasCCD = Personaactualiza.CantidadPersonasCCD + 1;
                                }
                                else if (familiarccd.Parentesco.Hijo == true && common.Edad(Convert.ToDateTime(familiarccd.FechaNacimiento)) < 21)
                                {
                                    Personaactualiza.CantidadPersonasCCD = Personaactualiza.CantidadPersonasCCD + 1;
                                }
                                else if (familiarccd.Parentesco.Hijo == true && common.Edad(Convert.ToDateTime(familiarccd.FechaNacimiento)) < 26 && (familiarccd.NielEscolaridad.Id == 4 || familiarccd.NielEscolaridad.Id == 5))
                                {
                                    Personaactualiza.CantidadPersonasCCD = Personaactualiza.CantidadPersonasCCD + 1;
                                }
                                else if (familiarccd.Parentesco.Esposa == true)
                                {
                                    Personaactualiza.CantidadPersonasCCD = Personaactualiza.CantidadPersonasCCD + 1;
                                }
                            }
                        }
                    }
                    Context.Personas.Update(Personaactualiza);
                    Context.SaveChanges();
                    Persona.CantidadPersonasCCD = Personaactualiza.CantidadPersonasCCD;
                    var QRHash = common.Encrypt(persona.Id.ToString() + DateTime.Now.ToString(), "CCD");
                    var stream = new MemoryStream();
                    QRCodeGenerator qrGenerator = new QRCodeGenerator();
                    QRCodeData qrCodeData = qrGenerator.CreateQrCode(QRHash, QRCodeGenerator.ECCLevel.Q);
                    QRCode qrCode = new QRCode(qrCodeData);
                    Bitmap qrCodeImage = qrCode.GetGraphic(20);
                    qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                    Persona.QR = stream.ToArray();
                    Persona.Token = QRHash;
                    Persona.Unidad = persona.Unidad;
                    var destino = Context.Unidades.FirstOrDefault(x => x.Codigo.Trim() == workSheet.Cells[renglon, 2].Value.ToString().Trim());
                    if (destino==null)
                    {
                        AddPageAlerts(PageAlertType.Error, "Unidad Destino Inexistente:" + workSheet.Cells[renglon, 2].Value.ToString()+" DNI: " + persona.DNI.ToString() + "!!!!");
                        return RedirectToAction("Index");
                    }
                    Persona.UnidadOrigen = persona.Unidad;
                    Persona.UnidadDestino = destino;
                    Persona.UnidadFinal = destino;
                    var distancia = Context.Distancias.FirstOrDefault(x => x.LocalidadOrigen.Id == Persona.UnidadOrigen.LocalidadCCD.Id && x.LocalidadDestino.Id == Persona.UnidadDestino.LocalidadCCD.Id);
                    if (distancia!=null)
                    {
                        Persona.DistanciaKm = Convert.ToInt32(distancia.DistanciaKm);
                        Persona.DiasDeViaje = Convert.ToInt32(distancia.Dias);
                    }
                    if (workSheet.Cells[renglon,3].Value.GetType()==Type.GetType("System.DateTime"))
                    {
                        Persona.ExpedienteFecha = Convert.ToDateTime(workSheet.Cells[renglon, 3].Value);
                    }
                    else
                    {
                        Persona.ExpedienteFecha = DateTime.FromOADate(Convert.ToDouble(workSheet.Cells[renglon, 3].Value));
                    }
                    Persona.ExpedienteNro = workSheet.Cells[renglon, 4].Value.ToString();
                    if (workSheet.Cells[renglon, 5].Value.GetType() == Type.GetType("System.DateTime"))
                    {
                        Persona.DocumentoFecha = Convert.ToDateTime(workSheet.Cells[renglon, 5].Value);
                    }
                    else
                    {
                        Persona.DocumentoFecha = DateTime.FromOADate(Convert.ToDouble(workSheet.Cells[renglon, 5].Value));
                    }
                    if (workSheet.Cells[renglon, 10].Value.GetType() == Type.GetType("System.DateTime"))
                    {
                        Persona.FechaEscalaHaberes= Convert.ToDateTime(workSheet.Cells[renglon, 10].Value);
                    }
                    else
                    {
                        Persona.FechaEscalaHaberes = DateTime.FromOADate(Convert.ToDouble(workSheet.Cells[renglon, 10].Value));
                    }
                    if (workSheet.Cells[renglon, 11].Value!=null)
                    {
                        if (workSheet.Cells[renglon, 11].Value.GetType() == Type.GetType("System.DateTime"))
                        {
                            Persona.FechaEfectivizacionCCD = Convert.ToDateTime(workSheet.Cells[renglon, 11].Value);
                        }
                        else
                        {
                            Persona.FechaEfectivizacionCCD = DateTime.FromOADate(Convert.ToDouble(workSheet.Cells[renglon, 11].Value));
                        }
                    }
                    if (workSheet.Cells[renglon, 6].Value != null)
                    {
                        Persona.DocumentoNro = workSheet.Cells[renglon, 6].Value.ToString();
                    }
                    if (workSheet.Cells[renglon, 7].Value != null)
                    {
                        Persona.KilometrosExtras = Convert.ToInt16(workSheet.Cells[renglon, 7].Value);
                    }
                    Persona.CantidadPersonasCCDExcepcion = Convert.ToInt16(workSheet.Cells[renglon, 8].Value);
                    if (workSheet.Cells[renglon, 9].Value!=null)
                    {
                        Persona.Observaciones = workSheet.Cells[renglon, 9].Value.ToString();
                    }
                    Persona.EstadoCET = Context.EstadosCET.Find(1);
                    if (workSheet.Cells[renglon, 12].Value!=null)
                    {
                        Persona.NumeroOrden = Convert.ToInt32(workSheet.Cells[renglon, 12].Value);
                    }
                    lista.Add(Persona);
                    cantidad = cantidad + 1;
                    var familiares = Context.Familiares.Where(x => x.Persona.Id == Persona.Persona.Id && x.FechaBaja == null && x.Convive == true);
                    foreach (var familiar in familiares)
                    {
                        var existe = Context.Personas.FirstOrDefault(x => x.DNI == familiar.NumeroDocumento && (x.Categoria.Oficial == true || x.Categoria.Suboficial == true || x.Categoria.Soldado == true) && x.Baja == null);
                        if (existe != null)
                        {
                            AddPageAlerts(PageAlertType.Error, "El Familiar DNI: " + existe.DNI.ToString() + " - " + existe.Categoria.Nombre + " - " + existe.Apellido + ", " + existe.Nombres + " - Unidad:" + existe.Unidad.Nombre + " - Percibe Haberes por esta CGE!!!!");
                        }
                    }
                }
                Context.LiquidacionesPersonas.AddRange(lista);
                Context.SaveChanges();
                if (cantidad > 0)
                {
                    AddPageAlerts(PageAlertType.Success, cantidad.ToString() + " Importacion de Personas Realizada Correctamente!!!");
                }
                else
                {
                    AddPageAlerts(PageAlertType.Error, "Ninguna Persona Agregada!!!");
                }
                if (actualizadamiliares==false)
                {
                    AddPageAlerts(PageAlertType.Error, "No Se Actualizaron los Familiares Debido a que la API DGP No esta en linea!!!");
                }
            }
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _DescargaPlantilla()
        {
            return File("/Plantillas/PlantillaCCD.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaCCD.xlsx");
        }
        [ValidarPermisos]
        public ActionResult _Create(int Id)
        {
            LiquidacionesPersonas persona = new LiquidacionesPersonas();
            var liquidacion = Context.LiquidacionesMensuales.Find(Id);
            persona.Liquidacion = liquidacion;
            ViewBag.Unidades = Context.Unidades.Where(x=>x.LocalidadCCD!=null).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo+" - "+ g.Nombre+" - "+g.LocalidadCCD.Nombre, Value = g.Id.ToString()});
            ViewBag.LiquidacionesCCD = Context.LiquidacionesMensuales.Where(x => x.Tipo.GestionCCD == true).OrderByDescending(x => x.NumeroCCD).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(persona);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Create(LiquidacionesPersonas personas)
        {
            var liquidacion = Context.LiquidacionesMensuales.FirstOrDefault(x => x.Id == personas.Liquidacion.Id);
            if (liquidacion.FechaPublicacionDGAF!=null)
            {
                AddPageAlerts(PageAlertType.Error, "Liquidacion CCD Cerrada!!!!");
                return RedirectToAction("Index");
            }
            var existente = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == personas.Liquidacion.Id && x.Persona.DNI == personas.Persona.DNI);
            if (existente!=null)
            {
                AddPageAlerts(PageAlertType.Error, "Esta Persona Ya Existe en Esta Liquidacion CCD!!!!");
                return RedirectToAction("Index");
            }
            var anteriores=Context.LiquidacionesPersonas.Count(x=>x.Persona.DNI==personas.Persona.DNI &&  x.Liquidacion.Tipo.GestionCCD==true && x.Liquidacion.FechaPeriodoInicio>DateTime.Today.AddMonths(-6));
            if (anteriores > 0)
            {
                AddPageAlerts(PageAlertType.Error, "Esta Persona Ya Existe en Liqiudacion Reciente CCD!!!!");
            }
            if (personas.ModificaCCD!=null)
            {
                var anteriorodifica = Context.LiquidacionesPersonas.Count(x => x.Persona.DNI == personas.Persona.DNI && x.Liquidacion.Tipo.GestionCCD == true && x.ModificaCCD.Id == personas.ModificaCCD.Id && x.Id != personas.Id);
                if (anteriorodifica > 0)
                {
                    AddPageAlerts(PageAlertType.Error, "Esta Modificacion CCD ya se ha Realizado!!!!");
                }
            }

            var Personaactualiza = Context.Personas.OrderBy(x => x.Baja).FirstOrDefault(x => x.DNI == personas.Persona.DNI && x.NOU > 0);
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            servicio.ActualizaFamiliares(Personaactualiza);
            var familiaresccd = Context.Familiares.Where(x => x.Persona.Id == Personaactualiza.Id && x.FechaBaja == null && x.Convive==true);
            Personaactualiza.CantidadPersonasCCD = 1;
            foreach (var familiarccd in familiaresccd)
            {
                if (familiarccd.ConEmbargo == false)
                {
                    if (familiarccd.Discapacidad == true)
                    {
                        Personaactualiza.CantidadPersonasCCD = Personaactualiza.CantidadPersonasCCD + 1;
                    }
                    else if (familiarccd.Parentesco.Hijo == true && common.Edad(Convert.ToDateTime(familiarccd.FechaNacimiento)) < 21)
                    {
                        Personaactualiza.CantidadPersonasCCD = Personaactualiza.CantidadPersonasCCD + 1;
                    }
                    else if (familiarccd.Parentesco.Hijo == true && common.Edad(Convert.ToDateTime(familiarccd.FechaNacimiento)) < 26 && (familiarccd.NielEscolaridad.Id == 4 || familiarccd.NielEscolaridad.Id == 5))
                    {
                        Personaactualiza.CantidadPersonasCCD = Personaactualiza.CantidadPersonasCCD + 1;
                    }
                    else if (familiarccd.Parentesco.Esposa == true)
                    {
                        Personaactualiza.CantidadPersonasCCD = Personaactualiza.CantidadPersonasCCD + 1;
                    }
                }
            }
            Context.Personas.Update(Personaactualiza);
            Context.SaveChanges();
            LiquidacionesPersonas nueva = new LiquidacionesPersonas();
            nueva.Liquidacion = Context.LiquidacionesMensuales.Find(personas.Liquidacion.Id);
            nueva.Persona = Personaactualiza;
            nueva.UnidadOrigen = Context.Unidades.Find(personas.UnidadOrigen.Id);
            if (nueva.UnidadOrigen==null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Completar Unidad Origen!!!!");
                return RedirectToAction("Index");
            }
            nueva.UnidadDestino= Context.Unidades.Find(personas.UnidadDestino.Id);
            if (nueva.UnidadDestino == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Completar Unidad Destino!!!!");
                return RedirectToAction("Index");
            }
            nueva.UnidadFinal = nueva.UnidadDestino;
            if (nueva.UnidadFinal == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Completar Unidad Final!!!!");
                return RedirectToAction("Index");
            }
            nueva.DocumentoFecha = personas.DocumentoFecha;
            nueva.Categoria = nueva.Persona.Categoria;
            nueva.CantidadPersonasCCD = nueva.Persona.CantidadPersonasCCD;
            nueva.CantidadPersonasCCDExcepcion = personas.CantidadPersonasCCDExcepcion;
            nueva.PaseAntartico = personas.PaseAntartico;
            nueva.Retirado = personas.Retirado;
            nueva.Matrimonio = personas.Matrimonio;
            nueva.ImporteTraslado = personas.ImporteTraslado;
            nueva.EstadoCET = Context.EstadosCET.Find(1);
            if (nueva.CantidadPersonasCCD==0)
            {
                nueva.CantidadPersonasCCD = 1;
            }
            nueva.Casado = Context.Familiares.Count(x => x.Parentesco.Esposa == true && x.Persona.Id == nueva.Persona.Id)>0?true:false;
            nueva.Unidad = nueva.Persona.Unidad;
            nueva.KilometrosExtras = personas.KilometrosExtras;
            int ano = Convert.ToInt32(nueva.Liquidacion.Periodo.ToString().Substring(0, 4));
            nueva.Antiguedad = ((nueva.Persona.FechaIngreso.Month <= 6 ? (ano - nueva.Persona.FechaIngreso.Year) : (ano - (nueva.Persona.FechaIngreso.Year + 1))) < 0 ? 0 : nueva.Persona.FechaIngreso.Month <= 6 ? (ano - nueva.Persona.FechaIngreso.Year) : (ano - (nueva.Persona.FechaIngreso.Year + 1)));
            nueva.Antiguedad = nueva.Antiguedad + nueva.Persona.AnosExtras + (nueva.Persona.MesesExtras >= 6 ? 1 : 0);
            nueva.Antiguedad = nueva.Antiguedad - (nueva.Persona.AnosDescuento + (nueva.Persona.MesesDescuento >= 6 ? 1 : 0));
            if (nueva.Antiguedad > 40)
            {
                nueva.Antiguedad = 40;
            }
            nueva.FechaEscalaHaberes = personas.FechaEscalaHaberes;
            var escala = Context.EscalasRenglones.FirstOrDefault(x => x.Categoria.Id == 120 && x.Cabecera.Desde <= nueva.FechaEscalaHaberes && x.Cabecera.Hasta >= nueva.FechaEscalaHaberes && x.Cabecera.FechaBaja == null);
            if (escala==null)
            {
                AddPageAlerts(PageAlertType.Error, "Fecha de Escala Invalida!!!!");
                return RedirectToAction("Index");
            }
            nueva.DiasExtra=personas.DiasExtra;
            nueva.NoCorrespondeCCD = personas.NoCorrespondeCCD;
            nueva.Observaciones = personas.Observaciones;
            nueva.FechaEfectivizacionCCD = personas.FechaEfectivizacionCCD;
            if (personas.ModificaCCD.Id!=0)
            {
                var modifica = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Persona.Id == nueva.Persona.Id && x.Liquidacion.Id == personas.ModificaCCD.Id);
                if (modifica == null)
                {
                    AddPageAlerts(PageAlertType.Error, "Esta Persona No Pertenece a la CCD a modificar Especificada!!!!");
                    return RedirectToAction("Index");
                }
                else
                {
                    nueva.ModificaCCD = modifica;
                }
            }
            var QRHash = common.Encrypt(nueva.Persona.Id.ToString() + DateTime.Now.ToString(), "CCD");
            var stream = new MemoryStream();
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(QRHash, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);
            qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
            nueva.QR = stream.ToArray();
            nueva.Token = QRHash;
            nueva.DocumentoNro = personas.DocumentoNro;
            nueva.ExpedienteFecha = personas.ExpedienteFecha;
            nueva.ExpedienteNro = personas.ExpedienteNro;
            nueva.MotivoCargo = personas.MotivoCargo;
            nueva.ImporteCargo = personas.ImporteCargo;
            var distancia = Context.Distancias.FirstOrDefault(x => x.LocalidadOrigen.Id == nueva.UnidadOrigen.LocalidadCCD.Id && x.LocalidadDestino.Id == nueva.UnidadDestino.LocalidadCCD.Id);
            if (distancia != null)
            {
                nueva.DistanciaKm = Convert.ToInt32(distancia.DistanciaKm);
                nueva.DiasDeViaje = Convert.ToInt32(distancia.Dias);
            }
            //if (distancia.DistanciaKm==3096)
            //{
            //    nueva.PaseAntartico = true;
            //}
            Context.LiquidacionesPersonas.Add(nueva);
            Context.SaveChanges();
            foreach (var familiarccd in familiaresccd)
            {
                var familiaccd = new LiquidacionesFamiliaresCCD();
                familiaccd.Persona = nueva;
                familiaccd.Apellido = familiarccd.Apellido;
                familiaccd.DNI =  familiarccd.NumeroDocumento.ToString();
                familiaccd.Familiar = familiarccd;
                familiaccd.Nombres = familiarccd.Nombres;
                familiaccd.TipoPariente = familiarccd.Parentesco;
                if (familiarccd.ConEmbargo == false)
                {
                    if (familiarccd.Discapacidad == true)
                    {
                        Context.LiquidacionesFamiliaresCCD.Add(familiaccd);
                    }
                    else if (familiarccd.Parentesco.Hijo == true && common.Edad(Convert.ToDateTime(familiarccd.FechaNacimiento)) < 21)
                    {
                        Context.LiquidacionesFamiliaresCCD.Add(familiaccd);
                    }
                    else if (familiarccd.Parentesco.Hijo == true && common.Edad(Convert.ToDateTime(familiarccd.FechaNacimiento)) < 26 && (familiarccd.NielEscolaridad.Id == 4 || familiarccd.NielEscolaridad.Id == 5))
                    {
                        Context.LiquidacionesFamiliaresCCD.Add(familiaccd);
                    }
                    else if (familiarccd.Parentesco.Esposa == true)
                    {
                        Context.LiquidacionesFamiliaresCCD.Add(familiaccd);
                    }
                }
            }
            Context.SaveChanges();
            var familiares = Context.Familiares.Where(x => x.Persona.Id == nueva.Persona.Id && x.FechaBaja == null && x.Convive == true);
            foreach (var familiar in familiares)
            {
                var existe = Context.Personas.FirstOrDefault(x => x.DNI == familiar.NumeroDocumento && (x.Categoria.Oficial == true || x.Categoria.Suboficial == true || x.Categoria.Soldado == true) && x.Baja == null);
                if (existe != null)
                {
                    AddPageAlerts(PageAlertType.Error, "El Familiar DNI: " + existe.DNI.ToString() + " - " + existe.Categoria.Nombre + " - " + existe.Apellido + ", " + existe.Nombres + " - Unidad:" + existe.Unidad.Nombre + " - Percibe Haberes por esta CGE!!!!");
                }
            }
            AddPageAlerts(PageAlertType.Success, "Se cargo correctamente La Persona");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public ActionResult _Edit(Int64 Id)
        {
            var liquidacion =Context.LiquidacionesPersonas.Find(Id);
            if (liquidacion==null)
            {
                liquidacion = Context.CertificadoEfectivizacionTraslado.Find(Id).Liquidacion;
            }
            ViewBag.Unidades = Context.Unidades.Where(x => x.LocalidadCCD != null).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre + " - " + g.LocalidadCCD.Nombre, Value = g.Id.ToString() });
            ViewBag.LiquidacionesCCD = Context.LiquidacionesPersonas.Where(x => x.Persona.Id==liquidacion.Persona.Id && x.Liquidacion.Tipo.GestionCCD == true).OrderByDescending(x => x.Liquidacion.NumeroCCD).Select(g => new SelectListItem() { Text = g.Liquidacion.Nombre, Value = g.Id.ToString() });
            ViewBag.Categorias = Context.Categorias.Where(x => x.Oficial==true || x.Suboficial==true).OrderBy(x => x.CodigoCGE).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            var familiares = Context.Familiares.Where(x => x.Persona.Id == liquidacion.Persona.Id && x.FechaBaja == null && x.Convive == true);
            foreach (var familiar in familiares)
            {
                var existe = Context.Personas.FirstOrDefault(x => x.DNI == familiar.NumeroDocumento && (x.Categoria.Oficial == true || x.Categoria.Suboficial == true || x.Categoria.Soldado == true) && x.Baja == null);
                if (existe != null)
                {
                   ViewBag.Observaciones=ViewBag.Observaciones+" - El Familiar DNI: " + existe.DNI.ToString() + " - " + existe.Categoria.Nombre + " - " + existe.Apellido + ", " + existe.Nombres + " - Unidad:" + existe.Unidad.Nombre + " - Percibe Haberes por esta CGE!!!!";
                }
            }
            return PartialView(liquidacion);
        }
        [ValidarPermisos]
        public ActionResult _Ver(Int64 Id)
        {
            var liquidacion = Context.LiquidacionesPersonas.Find(Id);
            ViewBag.Unidades = Context.Unidades.Where(x => x.LocalidadCCD != null).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre + " - " + g.LocalidadCCD.Nombre, Value = g.Id.ToString() });
            ViewBag.LiquidacionesCCD = Context.LiquidacionesPersonas.Where(x => x.Persona.Id == liquidacion.Persona.Id && x.Liquidacion.Tipo.GestionCCD == true).OrderByDescending(x => x.Liquidacion.NumeroCCD).Select(g => new SelectListItem() { Text = g.Liquidacion.Nombre, Value = g.Id.ToString() });
            ViewBag.Categorias = Context.Categorias.Where(x => x.Oficial == true || x.Suboficial == true).OrderBy(x => x.CodigoCGE).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(liquidacion);
        }
        [ValidarPermisos]
        public ActionResult _VerCET(int Id)
        {
            var cet = Context.CertificadoEfectivizacionTraslado.Find(Id);
            var liquidacion = cet.Liquidacion;
            ViewBag.Unidades = Context.Unidades.Where(x => x.LocalidadCCD != null).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre + " - " + g.LocalidadCCD.Nombre, Value = g.Id.ToString() });
            ViewBag.LiquidacionesCCD = Context.LiquidacionesPersonas.Where(x => x.Persona.Id == liquidacion.Persona.Id && x.Liquidacion.Tipo.GestionCCD == true).OrderByDescending(x => x.Liquidacion.NumeroCCD).Select(g => new SelectListItem() { Text = g.Liquidacion.Nombre, Value = g.Id.ToString() });
            ViewBag.Categorias = Context.Categorias.Where(x => x.Oficial == true || x.Suboficial == true).OrderBy(x => x.CodigoCGE).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(liquidacion);
        }
        [ValidarPermisos]
        public ActionResult _UnidadFinal(Int64 Id)
        {
            var liquidacion = Context.LiquidacionesPersonas.Find(Id);
            ViewBag.Unidades = Context.Unidades.Where(x => x.LocalidadCCD != null).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre + " - " + g.LocalidadCCD.Nombre, Value = g.Id.ToString() });
            return PartialView(liquidacion);
        }
        [ValidarPermisos]
        public ActionResult _UnidadFinalCET(Int64 Id)
        {
            var    liquidacion = Context.CertificadoEfectivizacionTraslado.Find(Convert.ToInt32( Id)).Liquidacion;
            ViewBag.Unidades = Context.Unidades.Where(x => x.LocalidadCCD != null).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre + " - " + g.LocalidadCCD.Nombre, Value = g.Id.ToString() });
            return PartialView(liquidacion);
        }
        [ValidarPermisos]
        public ActionResult _Delete(Int64 Id)
        {
            var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == Id);
            Context.LiquidacionesRenglones.RemoveRange(renglones);
            var liquidacion = Context.LiquidacionesPersonas.Find(Id);
            Context.LiquidacionesFamiliaresCCD.RemoveRange(Context.LiquidacionesFamiliaresCCD.Where(x => x.Persona.Id == Id));
            Context.LiquidacionesPersonas.Remove(liquidacion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se Elimino correctamente La Persona");
            return RedirectToAction("Index");
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Edit(LiquidacionesPersonas personas)
        {
            var edita =Context.LiquidacionesPersonas.Find(personas.Id);
            var liquidacion = Context.LiquidacionesMensuales.FirstOrDefault(x => x.Id == edita.Liquidacion.Id);
            if (liquidacion.FechaPublicacionDGAF != null)
            {
                AddPageAlerts(PageAlertType.Error, "Liquidacion CCD Cerrada!!!!");
                return RedirectToAction("Index");
            }
            var familiares=Context.Familiares.Where(x=>x.Persona.Id==edita.Persona.Id && x.FechaBaja == null && x.Convive == true);
            foreach (var familiar in familiares)
            {
                var existente = Context.Personas.FirstOrDefault(x => x.DNI == familiar.NumeroDocumento && (x.Categoria.Oficial==true || x.Categoria.Suboficial==true || x.Categoria.Soldado==true) && x.Baja==null);
                if (existente!=null)
                {
                    AddPageAlerts(PageAlertType.Error, "El Familiar DNI: " + existente.DNI.ToString() +" - "+existente.Categoria.Nombre+" - "+existente.Apellido+", "+existente.Nombres+" - Unidad:" +existente.Unidad.Nombre+" - Percibe Haberes por esta CGE!!!!");
                }
            }
            edita.Persona = Context.Personas.OrderBy(x=>x.Baja).FirstOrDefault(x => x.DNI == personas.Persona.DNI && x.NOU>0);
            edita.UnidadOrigen = Context.Unidades.FirstOrDefault(x=>x.Id==personas.UnidadOrigen.Id);
            edita.UnidadDestino = Context.Unidades.Find(personas.UnidadDestino.Id);
            if (edita.UnidadFinal!=personas.UnidadFinal)
            {
                personas.Persona.Unidad = Context.Unidades.Find(personas.UnidadFinal.Id);
                var evento = new PersonasEventos();
                evento.Liquidacion = liquidacion;
                evento.Persona = edita.Persona;
                evento.FechaHora = DateTime.Now;
                evento.Tipo = Context.TiposEventos.Find(4);
                evento.Usuario = _common.TraePersona();
                evento.IP = common.TraeIP(Request);
                evento.Descripcion = "Edita Unidad Final Nueva: " +personas.Persona.Unidad.Codigo+" - "+personas.Persona.Unidad.Nombre ;
                Context.Personas.Update(personas.Persona);
                Context.PersonasEventos.Add(evento);
                Context.SaveChanges();
            }
            edita.UnidadFinal = Context.Unidades.Find(personas.UnidadFinal.Id);
            edita.DocumentoFecha = personas.DocumentoFecha;
            edita.Categoria = edita.Persona.Categoria;
            edita.Unidad = edita.Persona.Unidad;
            edita.CantidadPersonasCCD = personas.CantidadPersonasCCD;
            edita.CantidadPersonasCCDExcepcion = personas.CantidadPersonasCCDExcepcion;
            edita.Casado = personas.Casado;
            edita.FechaEscalaHaberes = personas.FechaEscalaHaberes;
            var escala = Context.EscalasRenglones.FirstOrDefault(x => x.Categoria.Id == 120 && x.Cabecera.Desde <= edita.FechaEscalaHaberes && x.Cabecera.Hasta >= edita.FechaEscalaHaberes && x.Cabecera.FechaBaja == null);
            if (escala == null)
            {
                AddPageAlerts(PageAlertType.Error, "Fecha de Escala Invalida!!!!");
                return RedirectToAction("Index");
            }
            edita.FechaEfectivizacionCCD = personas.FechaEfectivizacionCCD;
            edita.DiasExtra = personas.DiasExtra;
            edita.NoCorrespondeCCD = personas.NoCorrespondeCCD;
            edita.Observaciones = personas.Observaciones;
            edita.PaseAntartico = personas.PaseAntartico;
            edita.Categoria = Context.Categorias.Find(personas.Categoria.Id);
            edita.Viuda = personas.Viuda;
            edita.UnidadOrigen = Context.Unidades.FirstOrDefault(x => x.Id == personas.UnidadOrigen.Id);
            edita.Retirado = personas.Retirado;
            edita.Matrimonio = personas.Matrimonio;
            edita.ImporteTraslado = personas.ImporteTraslado;
            edita.ImporteCargo = personas.ImporteCargo;
            edita.MotivoCargo = personas.MotivoCargo;
            if (edita.UnidadOrigen == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Completar Unidad Origen!!!!");
                return RedirectToAction("Index");
            }
            if (edita.UnidadDestino == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Completar Unidad Destino!!!!");
                return RedirectToAction("Index");
            }
            if (edita.UnidadFinal == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Completar Unidad Final!!!!");
                return RedirectToAction("Index");
            }
            if (edita.CantidadPersonasCCD == 0)
            {
                edita.CantidadPersonasCCD = 1;
            }
            if (personas.ModificaCCD.Id != 0)
            {
                var modifica = Context.LiquidacionesPersonas.Find(personas.ModificaCCD.Id);
                if (modifica==null)
                {
                    AddPageAlerts(PageAlertType.Error, "Esta Persona No Pertenece a la CCD a modificar Especificada!!!!");
                    return RedirectToAction("Index");
                }
                else
                {
                    edita.ModificaCCD = modifica;
                }
                var anteriorodifica = Context.LiquidacionesPersonas.Count(x => x.Persona.DNI == personas.Persona.DNI && x.Liquidacion.Tipo.GestionCCD == true && x.ModificaCCD.Id == personas.ModificaCCD.Id && x.Id != personas.Id);
                if (anteriorodifica > 0)
                {
                    AddPageAlerts(PageAlertType.Error, "Esta Modificacion CCD ya se ha Realizado!!!!");
                }
            }
            else
            {
                edita.ModificaCCD = null;
            }
            var QRHash = common.Encrypt(edita.Persona.Id.ToString() + DateTime.Now.ToString(), "CCD");
            var stream = new MemoryStream();
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(QRHash, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);
            qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
            edita.QR = stream.ToArray();
            edita.Token = QRHash;
            edita.DocumentoNro = personas.DocumentoNro;
            edita.ExpedienteFecha = personas.ExpedienteFecha;
            edita.ExpedienteNro = personas.ExpedienteNro;
            edita.KilometrosExtras = personas.KilometrosExtras;
            var distancia = Context.Distancias.FirstOrDefault(x => x.LocalidadOrigen.Id == edita.UnidadOrigen.LocalidadCCD.Id && x.LocalidadDestino.Id == edita.UnidadDestino.LocalidadCCD.Id);
            if (distancia != null)
            {
                edita.DistanciaKm = Convert.ToInt32(distancia.DistanciaKm);
                edita.DiasDeViaje = Convert.ToInt32(distancia.Dias);
            }
            int ano = Convert.ToInt32(edita.Liquidacion.Periodo.ToString().Substring(0, 4));
            edita.Antiguedad = ((edita.Persona.FechaIngreso.Month <= 6 ? (ano - edita.Persona.FechaIngreso.Year) : (ano - (edita.Persona.FechaIngreso.Year + 1))) < 0 ? 0 : edita.Persona.FechaIngreso.Month <= 6 ? (ano - edita.Persona.FechaIngreso.Year) : (ano - (edita.Persona.FechaIngreso.Year + 1)));
            edita.Antiguedad = edita.Antiguedad + edita.Persona.AnosExtras + (edita.Persona.MesesExtras >= 6 ? 1 : 0);
            edita.Antiguedad = edita.Antiguedad - (edita.Persona.AnosDescuento + (edita.Persona.MesesDescuento >= 6 ? 1 : 0));
            if (edita.Antiguedad > 40)
            {
                edita.Antiguedad = 40;
            }
            edita.PaseAntartico = false;
            //if (distancia.DistanciaKm == 3096)
            //{
            //    edita.PaseAntartico = true;
            //}
            Context.LiquidacionesPersonas.Update(edita);
            Context.SaveChanges();
            Context.LiquidacionesFamiliaresCCD.RemoveRange(Context.LiquidacionesFamiliaresCCD.Where(x => x.Persona.Id == edita.Id));
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            servicio.ActualizaFamiliares(edita.Persona);
            var familiaresccd = Context.Familiares.Where(x => x.Persona.Id == edita.Persona.Id && x.FechaBaja == null);
            foreach (var familiarccd in familiaresccd)
            {
                var familiaccd = new LiquidacionesFamiliaresCCD();
                familiaccd.Persona = edita;
                familiaccd.Apellido = familiarccd.Apellido;
                familiaccd.DNI = familiarccd.NumeroDocumento.ToString();
                familiaccd.Familiar = familiarccd;
                familiaccd.Nombres = familiarccd.Nombres;
                familiaccd.TipoPariente = familiarccd.Parentesco;
                if (familiarccd.ConEmbargo == false)
                {
                    if (familiarccd.Discapacidad == true)
                    {
                        Context.LiquidacionesFamiliaresCCD.Add(familiaccd);
                    }
                    else if (familiarccd.Parentesco.Hijo == true && common.Edad(Convert.ToDateTime(familiarccd.FechaNacimiento)) < 21)
                    {
                        Context.LiquidacionesFamiliaresCCD.Add(familiaccd);
                    }
                    else if (familiarccd.Parentesco.Hijo == true && common.Edad(Convert.ToDateTime(familiarccd.FechaNacimiento)) < 26 && (familiarccd.NielEscolaridad.Id == 4 || familiarccd.NielEscolaridad.Id == 5))
                    {
                        Context.LiquidacionesFamiliaresCCD.Add(familiaccd);
                    }
                    else if (familiarccd.Parentesco.Esposa == true)
                    {
                        Context.LiquidacionesFamiliaresCCD.Add(familiaccd);
                    }
                }
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se Actualizo correctamente La Liquidacion CCD");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _UnidadFinal(LiquidacionesPersonas personas)
        {
            var edita = Context.LiquidacionesPersonas.Find(personas.Id);
            var liquidacion = Context.LiquidacionesMensuales.FirstOrDefault(x => x.Id == edita.Liquidacion.Id);
            if (edita.UnidadFinal != personas.UnidadFinal)
            {
                edita.Persona.Unidad = Context.Unidades.Find(personas.UnidadFinal.Id);
                var evento = new PersonasEventos();
                evento.Liquidacion = liquidacion;
                evento.Persona = edita.Persona;
                evento.FechaHora = DateTime.Now;
                evento.Tipo = Context.TiposEventos.Find(4);
                evento.Usuario = _common.TraePersona();
                evento.Aprobado = evento.FechaHora;
                evento.UsuarioAprobador = evento.Usuario;
                evento.IP = common.TraeIP(Request);
                evento.Descripcion = "Edita Unidad Final Nueva: " + edita.Persona.Unidad.Codigo + " - " + edita.Persona.Unidad.Nombre;
                Context.Personas.Update(edita.Persona);
                Context.PersonasEventos.Add(evento);
                Context.SaveChanges();
            }
            edita.UnidadFinal = Context.Unidades.Find(personas.UnidadFinal.Id);
            edita.Observaciones = personas.Observaciones;
            Context.LiquidacionesPersonas.Update(edita);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se Actualizo correctamente La Unidad Final");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _UnidadFinalCET(LiquidacionesPersonas personas)
        {
            var edita = Context.CertificadoEfectivizacionTraslado.Find(Convert.ToInt32(personas.Id)).Liquidacion;
            var liquidacion = Context.LiquidacionesMensuales.FirstOrDefault(x => x.Id == edita.Liquidacion.Id);
            if (edita.UnidadFinal != personas.UnidadFinal)
            {
                edita.Persona.Unidad = Context.Unidades.Find(personas.UnidadFinal.Id);
                var evento = new PersonasEventos();
                evento.Liquidacion = liquidacion;
                evento.Persona = edita.Persona;
                evento.FechaHora = DateTime.Now;
                evento.Tipo = Context.TiposEventos.Find(4);
                evento.Usuario = _common.TraePersona();
                evento.Aprobado = evento.FechaHora;
                evento.UsuarioAprobador = evento.Usuario;
                evento.IP = common.TraeIP(Request);
                evento.Descripcion = "Edita Unidad Final Nueva: " + edita.Persona.Unidad.Codigo + " - " + edita.Persona.Unidad.Nombre;
                Context.Personas.Update(edita.Persona);
                Context.PersonasEventos.Add(evento);
                Context.SaveChanges();
            }
            edita.UnidadFinal = Context.Unidades.Find(personas.UnidadFinal.Id);
            edita.Observaciones = personas.Observaciones;
            Context.LiquidacionesPersonas.Update(edita);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se Actualizo correctamente La Unidad Final");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public ActionResult _BuscarPersona(int id)
        {
            var persona = Context.Personas.OrderBy(x=>x.Baja).FirstOrDefault(x => x.DNI == id && x.NOU>0);
            LiquidacionesPersonas buscar = new LiquidacionesPersonas();
            if (persona!=null)
            {
                buscar.Persona = persona;
                buscar.UnidadOrigen = persona.Unidad;
            }
            ViewBag.Unidades = Context.Unidades.Where(x => x.LocalidadCCD != null).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre + " - " + g.LocalidadCCD.Nombre, Value = g.Id.ToString() });
            var familiares = Context.Familiares.Where(x => x.Persona.Id == persona.Id && x.FechaBaja == null && x.Convive == true);
            ViewBag.Observaciones = "";
            foreach (var familiar in familiares)
            {
                var existe = Context.Personas.FirstOrDefault(x => x.DNI == familiar.NumeroDocumento && (x.Categoria.Oficial == true || x.Categoria.Suboficial == true || x.Categoria.Soldado == true) && x.Baja == null);
                if (existe != null)
                {
                    ViewBag.Observaciones=ViewBag.Observaciones+ " - El Familiar DNI: " + existe.DNI.ToString() + " - " + existe.Categoria.Nombre + " - " + existe.Apellido + ", " + existe.Nombres + " - Unidad:" + existe.Unidad.Nombre + " - Percibe Haberes por esta CGE!!!!";
                }
            }
            return PartialView(buscar);
        }
        [ValidarPermisos]
        public ActionResult _EjecutaCambioCCD()
        {
            SeleccionaCCDDTO cabecera = new SeleccionaCCDDTO();
            List<SeleccionaCCDRenglonesDTO> lista = new List<SeleccionaCCDRenglonesDTO>();
            var renglones = Context.LiquidacionesMensuales.Where(x => x.Tipo.GestionCCD == true && x.EjecucionCambioDestinos == null).OrderBy(x => x.NumeroCCD);
            foreach (var renglon in renglones)
            {
                SeleccionaCCDRenglonesDTO agrega = new SeleccionaCCDRenglonesDTO();
                agrega.Id = renglon.Id;
                agrega.Nombre = renglon.Nombre;
                lista.Add(agrega);
            }
            cabecera.Renglones = lista;
            return PartialView(cabecera);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _EjecutaCambioCCD(SeleccionaCCDDTO cabecera)
        {
            DateTime masivo = DateTime.Now;
            foreach (var renglon in cabecera.Renglones)
            {
                if (renglon.Seleccionar==true)
                {
                    var cambios = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == renglon.Id && x.UnidadDestino!=null);
                    foreach (var persona in cambios)
                    {
                        var evento = new PersonasEventos();
                        evento.Aprobado = masivo;
                        evento.Autorizable = true;
                        evento.Descripcion = "Ejecucion de Cambio de Destino Desde: " + persona.UnidadOrigen.Codigo + " a: " + persona.UnidadDestino.Codigo;
                        evento.FechaHora = DateTime.Now;
                        evento.IP = common.TraeIP(Request);
                        evento.Liquidacion = persona.Liquidacion;
                        evento.Persona = persona.Persona;
                        evento.Tipo = Context.TiposEventos.Find(4);
                        evento.Usuario = _common.TraePersona();
                        evento.UsuarioAprobador = evento.Usuario;
                        Context.PersonasEventos.Add(evento);
                        persona.Persona.Unidad = persona.UnidadFinal;
                        Context.Personas.Update(persona.Persona);
                    }
                    var liquidacion = Context.LiquidacionesMensuales.Find(renglon.Id);
                    liquidacion.EjecucionCambioDestinos = masivo;
                    Context.LiquidacionesMensuales.Update(liquidacion);
                }
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Cambios Efectuados Correctamente!!!");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        [HttpPost]
        public JsonResult BuscarPersonas(string Persona)
        {
            var persona = _common.TraePersona();
            string apellido = "";
            string nombres = "";
            int DNI = 0;
            Int32.TryParse(Persona.Trim(), out DNI);
            if (DNI == 0)
            {
                if (Persona.Contains(","))
                {
                    apellido = Persona.Split(',')[0].Trim();
                    nombres = Persona.Split(',')[1].Trim();
                }
                else
                {
                    apellido = Persona;
                    nombres = "";
                }
                var personas = Context.Personas.Where(x => x.Apellido.Contains(apellido) && x.Nombres.Contains(nombres) && Context.LiquidacionesPersonas.Count(z=> z.Liquidacion.Tipo.GestionCCD==true && z.Persona.Id==x.Id)>0).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()} - NOU: " + x.NOU.ToString(),
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
            else
            {
                var personas = Context.Personas.Where(x => x.DNI == DNI && Context.LiquidacionesPersonas.Count (z=> z.Liquidacion.Tipo.GestionCCD==true && z.Persona.Id==x.Id)>0).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()} - NOU: " + x.NOU.ToString(),
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Distinct().Take(10).ToArray();
                return Json(personas);
            }
        }
        [ValidarPermisos]
        public ActionResult _RechazaCertificado(int Id)
        {
            var cet = Context.CertificadoEfectivizacionTraslado.Find(Id);
            var liquidacionpersona = cet.Liquidacion;
            Response.Cookies.Append("CertificadoId", cet.Id.ToString());
            Response.Cookies.Append("LiquidacionPersonaId", cet.Liquidacion.Id.ToString());
            return PartialView(cet);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _RechazaCertificado(CertificadoEfectivizacionTraslado parte)
        {
            var d = Context.CertificadoEfectivizacionTraslado.Find(Convert.ToInt32(Request.Cookies["CertificadoId"]));
            d.Rechazado = DateTime.Now;
            d.UsuarioRechazaAprueba = _common.TraePersona();
            d.MotivoRechazo = parte.MotivoRechazo;
            d.EstadoCET = Context.EstadosCET.Find(5);
            Context.CertificadoEfectivizacionTraslado.Update(d);
            var liquidacion = Context.LiquidacionesPersonas.Find(Convert.ToInt64(Request.Cookies["LiquidacionPersonaId"]));
            liquidacion.EstadoCET = Context.EstadosCET.Find(5);
            Context.LiquidacionesPersonas.Update(liquidacion);
            Context.SaveChanges();
            string html = "";
            html = "<br/>Estimado: " + d.Persona.Apellido + ", " + d.Persona.Nombres + "<br/><br/>";
            html += "Se informa/ comunica a usted que su CET " + d.Id.ToString() + " del Proceso CCD " + d.Liquidacion.Liquidacion.NumeroCCD.ToString() + " pasó a estado RECHAZADO por la CGE. Para mayores consultas tenga a bien verificar en Haberes 2.0 o diríjase a su ULH.<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
        //    common.EnviarMail(d.Persona.Email, "Notificacion CET Certificado", html, "");
            if (d.Persona.Whatsapp != null)
            {
                var datos = Context.DatosBNA.FirstOrDefault();
          //      common.EnviaWhatsApp(d.Persona.Whatsapp, datos.LineaWateo, datos.TokenMateo, "Se informa / comunica a usted que su CET " + d.Id.ToString() + " del Proceso CCD " + d.Liquidacion.Liquidacion.NumeroCCD.ToString() + " pasó a estado RECHAZADO por la CGE. Para mayores consultas tenga a bien verificar en Haberes 2.0 o diríjase a su ULH.", null, null, "", null);
            }
            AddPageAlerts(PageAlertType.Success, "Se Rechazo Correctamente el CET");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _ApruebaCertificado(int Id)
        {
            var cet = Context.CertificadoEfectivizacionTraslado.Find(Id);
            var liquidacionpersona = cet.Liquidacion;
            liquidacionpersona.EstadoCET = Context.EstadosCET.Find(3);
            cet.EstadoCET = Context.EstadosCET.Find(3);
            Context.CertificadoEfectivizacionTraslado.Update(cet);
            Context.LiquidacionesPersonas.Update(liquidacionpersona);
            Context.SaveChanges();
            string html = "";
            html = "<br/>Estimado: " + cet.Persona.Apellido + ", " + cet.Persona.Nombres + "<br/><br/>";
            html += "Se informa/ comunica a usted que su CET " + cet.Id.ToString() + " del Proceso CCD " + cet.Liquidacion.Liquidacion.NumeroCCD.ToString() + " pasó a estado APROBADO por la CGE<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
    //        common.EnviarMail(cet.Persona.Email, "Notificacion CET Certificado", html, "");
            if (cet.Persona.Whatsapp != null)
            {
                var datos = Context.DatosBNA.FirstOrDefault();
      //          common.EnviaWhatsApp(cet.Persona.Whatsapp, datos.LineaWateo, datos.TokenMateo, "Se informa / comunica a usted que su CET " + cet.Id.ToString() + " del Proceso CCD " + cet.Liquidacion.Liquidacion.NumeroCCD.ToString() + " pasó a estado APROBADO por la CGE", null, null, "", null);
            }
            AddPageAlerts(PageAlertType.Success, "Se Aprobo Correctamente el CET");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _ApruebaConCargo(int Id)
        {
            var cet = Context.CertificadoEfectivizacionTraslado.Find(Id);
            var liquidacionpersona = Context.LiquidacionesPersonas.Find(Convert.ToInt64(cet.Liquidacion.Id));
            List<LiquidacionesRenglones> Renglones = new List<LiquidacionesRenglones>();
            int cantidadpersonas = Context.CertificadEfectivizacionTrasladoPersonas.Count(z => z.Cabecera.Id == cet.Id)+1;
            LiquidaHaberesService haberes = new LiquidaHaberesService(Context);
            if (liquidacionpersona.PaseAntartico == false && liquidacionpersona.UnidadDestino.LocalidadCCD.Id != 131)
            {
                LiquidacionesRenglones concepto600 = haberes.Calcula600(Renglones, liquidacionpersona, liquidacionpersona.Liquidacion, cantidadpersonas);
                if (concepto600.Importe > 0)
                {
                    Renglones.Add(concepto600);
                }
                LiquidacionesRenglones concepto603 = haberes.Calcula603(Renglones, liquidacionpersona, liquidacionpersona.Liquidacion, cantidadpersonas);
                if (concepto603.Importe > 0)
                {
                    Renglones.Add(concepto603);
                }
            }
            LiquidacionesRenglones concepto601 = haberes.Calcula601(Renglones, liquidacionpersona, liquidacionpersona.Liquidacion, cantidadpersonas);
            if (concepto601.Importe > 0)
            {
                Renglones.Add(concepto601);
            }
            LiquidacionesRenglones concepto602 = haberes.Calcula602(Renglones, liquidacionpersona, liquidacionpersona.Liquidacion, cantidadpersonas);
            if (concepto602.Importe > 0)
            {
                Renglones.Add(concepto602);
            }
            //LiquidacionesRenglones concepto610 = haberes.Calcula610(Renglones, liquidacionpersona, liquidacionpersona.Liquidacion, cantidadpersonas);
            //if (concepto610.Importe > 0)
            //{
            //    Renglones.Add(concepto610);
            //}
            decimal importenuevo = 0;
            foreach (var renglon in Renglones)
            {
                importenuevo += renglon.Importe*(renglon.Concepto.Signo==1?1:-1);
            }
            var importeviejo = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == liquidacionpersona.Id && x.Concepto.Signo==1).Sum(x => x.Importe*(x.Concepto.Signo==1?1:-1));
            if (importenuevo<importeviejo)
            {
                cet.ImporteCargo = importeviejo - importenuevo;
            }
            ViewBag.ImporteCCD = importeviejo;
            ViewBag.ImporteCET = importenuevo;
            ViewBag.CantidadCET = cantidadpersonas;
            ViewBag.CantidadCCD = liquidacionpersona.CantidadPersonasCCD;
            if (liquidacionpersona.CantidadPersonasCCDExcepcion > 0)
            {
                ViewBag.CantidadCCD = liquidacionpersona.CantidadPersonasCCDExcepcion;
            }
            cet.PorcentajeDescuento = 20;
            Response.Cookies.Append("CertificadoId", cet.Id.ToString());
            Response.Cookies.Append("LiquidacionPersonaId", Id.ToString());
            return PartialView(cet);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _ApruebaConCargo(CertificadoEfectivizacionTraslado certificado)
        {
            var cet = Context.CertificadoEfectivizacionTraslado.Find(certificado.Id);
            var liquidacionpersona = Context.LiquidacionesPersonas.Find(cet.Liquidacion.Id);
            liquidacionpersona.EstadoCET = Context.EstadosCET.Find(4);
            cet.EstadoCET = Context.EstadosCET.Find(4);
            cet.ImporteCargo = certificado.ImporteCargo;
            cet.PorcentajeDescuento = certificado.PorcentajeDescuento;
            cet.MotivoRechazo = certificado.MotivoRechazo;
            cet.MotivoCargo = certificado.MotivoCargo;
            Context.CertificadoEfectivizacionTraslado.Update(cet);
            Context.LiquidacionesPersonas.Update(liquidacionpersona);
            var concepto = new PersonasConceptos();
            concepto.Conceptos = Context.ConceptosHaberes.Find(326);
            concepto.Persona = cet.Persona;
            concepto.Desde = DateTime.Now;
            concepto.Hasta = Convert.ToDateTime("2099-12-31");
            concepto.PorcentajeSaldo = cet.PorcentajeDescuento;
            concepto.Valor = cet.ImporteCargo;
            concepto.FechaHoraActualizacion = DateTime.Now;
            concepto.Observaciones = certificado.MotivoCargo;
            concepto.UsuarioActualizador = _common.TraePersona();
            concepto.Liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && (x.FechaCierreCargaNovedades >= DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0));
            if (concepto.Liquidacion==null)
            {
                concepto.Liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            }
            Context.PersonasConceptos.Add(concepto);
            Context.SaveChanges();
            var evento = new PersonasEventos();
            evento.Autorizable = true;
            evento.Persona = cet.Persona;
            evento.Tipo = Context.TiposEventos.Find(16);
            evento.Liquidacion = concepto.Liquidacion;
            evento.ConceptoNuevo = concepto;
            evento.Persona = cet.Persona;
            evento.Descripcion = "Cargo por CCD Importe: " + cet.ImporteCargo.ToString() + " - Motivo: " + cet.MotivoCargo;
            evento.FechaHora = DateTime.Now;
            evento.Usuario = concepto.Persona;
            evento.IP = common.TraeIP(Request);
            Context.PersonasEventos.Add(evento);
            Context.SaveChanges();
            string html = "";
            html = "<br/>Estimado: " + cet.Persona.Apellido + ", " + cet.Persona.Nombres + "<br/><br/>";
            html += "Se informa/ comunica a usted que su CET " + cet.Id.ToString() + " del Proceso CCD " + cet.Liquidacion.Liquidacion.NumeroCCD.ToString() + " pasó a estado APROBADO CON CARGO por la CGE. Para mayores consultas tenga a bien verificar en Haberes 2.0 o diríjase a su ULH.<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
//            common.EnviarMail(cet.Persona.Email, "Notificacion CET Certificado", html, "");
            if (cet.Persona.Whatsapp != null)
            {
                var datos = Context.DatosBNA.FirstOrDefault();
  //              common.EnviaWhatsApp(cet.Persona.Whatsapp, datos.LineaWateo, datos.TokenMateo, "Se informa / comunica a usted que su CET " + cet.Id.ToString() + " del Proceso CCD " + cet.Liquidacion.Liquidacion.NumeroCCD.ToString() + " pasó a estado APROBADO CON CARGO por la CGE. Para mayores consultas tenga a bien verificar en Haberes 2.0 o diríjase a su ULH.", null, null, "", null);
            }
            AddPageAlerts(PageAlertType.Success, "Se Aprobo Correctamente el CET Con Cargo");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _VerDocumentacion(int Id)
        {
            var cet = Context.CertificadoEfectivizacionTraslado.Find(Id);
            var liquidacionpersona = Context.LiquidacionesPersonas.Find(cet.Liquidacion.Id);
            var reporte = new ReciboHaberes();
            reporte.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(cet.DocumentacionRespaldatoria);
            return PartialView(reporte);
        }
        [ValidarPermisos]
        public IActionResult _CargoTotal(Int64 Id)
        {
            var liquidacionpersona = Context.LiquidacionesPersonas.Find(Id);
            decimal importeviejo = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == liquidacionpersona.Id).Sum(x => x.Importe*(x.Concepto.Signo==1?1:-1));
            List<LiquidacionesRenglones> Renglones = new List<LiquidacionesRenglones>();
            int cantidadpersonas = 1;
            LiquidaHaberesService haberes = new LiquidaHaberesService(Context);
            if (liquidacionpersona.PaseAntartico == false && liquidacionpersona.UnidadDestino.LocalidadCCD.Id != 131)
            {
                LiquidacionesRenglones concepto600 = haberes.Calcula600(Renglones, liquidacionpersona, liquidacionpersona.Liquidacion, cantidadpersonas);
                if (concepto600.Importe > 0)
                {
                    Renglones.Add(concepto600);
                }
                LiquidacionesRenglones concepto603 = haberes.Calcula603(Renglones, liquidacionpersona, liquidacionpersona.Liquidacion, cantidadpersonas);
                if (concepto603.Importe > 0)
                {
                    Renglones.Add(concepto603);
                }
            }
            LiquidacionesRenglones concepto601 = haberes.Calcula601(Renglones, liquidacionpersona, liquidacionpersona.Liquidacion, cantidadpersonas);
            if (concepto601.Importe > 0)
            {
                Renglones.Add(concepto601);
            }
            LiquidacionesRenglones concepto602 = haberes.Calcula602(Renglones, liquidacionpersona, liquidacionpersona.Liquidacion, cantidadpersonas);
            if (concepto602.Importe > 0)
            {
                Renglones.Add(concepto602);
            }
            decimal importenuevo = 0;
            foreach (var renglon in Renglones)
            {
                importenuevo += renglon.Importe * (renglon.Concepto.Signo == 1 ? 1 : -1);
            }
            ViewBag.ImporteCCD = importeviejo;
            ViewBag.ImporteCET = importenuevo;
            ViewBag.CantidadCET = 1;
            ViewBag.CantidadCCD = liquidacionpersona.CantidadPersonasCCD;
            if (liquidacionpersona.CantidadPersonasCCDExcepcion > 0)
            {
                ViewBag.CantidadCCD = liquidacionpersona.CantidadPersonasCCDExcepcion;
            }
            CertificadoEfectivizacionTraslado cet = new CertificadoEfectivizacionTraslado();
            cet.ImporteCargo = importeviejo - importenuevo;
            cet.PorcentajeDescuento = 20;
            Response.Cookies.Append("LiquidacionPersonaId", liquidacionpersona.Id.ToString());
            return PartialView(cet);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _CargoTotal(CertificadoEfectivizacionTraslado certificado)
        {
            var liquidacionpersona = Context.LiquidacionesPersonas.Find(Convert.ToInt64(Request.Cookies["LiquidacionPersonaId"]));
            var concepto = new PersonasConceptos();
            concepto.Conceptos = Context.ConceptosHaberes.Find(326);
            concepto.Persona = liquidacionpersona.Persona;
            concepto.Desde = liquidacionpersona.Liquidacion.FechaPeriodoInicio;
            concepto.Hasta = Convert.ToDateTime("2099-12-31");
            concepto.PorcentajeSaldo = certificado.PorcentajeDescuento;
            concepto.Valor = certificado.ImporteCargo;
            concepto.FechaHoraActualizacion = DateTime.Now;
            concepto.Observaciones = certificado.MotivoCargo;
            concepto.UsuarioActualizador = _common.TraePersona();
            concepto.Liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && (x.FechaCierreCargaNovedades >= DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0));
            if (concepto.Liquidacion == null)
            {
                concepto.Liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            }
            Context.PersonasConceptos.Add(concepto);
            Context.SaveChanges();
            var evento = new PersonasEventos();
            evento.Autorizable = true;
            evento.Persona = liquidacionpersona.Persona;
            evento.Tipo = Context.TiposEventos.Find(16);
            evento.Liquidacion = concepto.Liquidacion;
            evento.ConceptoNuevo = concepto;
            evento.Descripcion = "Cargo Total por CCD Importe: " + certificado.ImporteCargo.ToString() + " - Motivo: " + certificado.MotivoCargo;
            evento.FechaHora = DateTime.Now;
            evento.Usuario = concepto.UsuarioActualizador;
            evento.IP = common.TraeIP(Request);
            Context.PersonasEventos.Add(evento);
            liquidacionpersona.EstadoCET = Context.EstadosCET.Find(7);
            liquidacionpersona.FechaHoraCargo = DateTime.Now;
            Context.LiquidacionesPersonas.Update(liquidacionpersona);
            var cets = Context.CertificadoEfectivizacionTraslado.Where(x => x.Liquidacion.Id == liquidacionpersona.Id && x.FechaBaja==null && x.EnviadoCGE==null);
            foreach(var cet in cets)
            {
                cet.FechaBaja= DateTime.Now;
                cet.UsuarioBaja = concepto.UsuarioActualizador;
                Context.CertificadoEfectivizacionTraslado.Update(cet);
                var firmas = Context.DocumentosFirmas.Where(x => x.Documento.Token == cet.Token);
                foreach (var firma in firmas)
                {
                    firma.Baja = DateTime.Now;
                    Context.DocumentosFirmas.Update(firma);
                }
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se Genero Correctamente el Cargo");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _RevierteCargoTotal(Int64 Id)
        {
            var liquidacionpersona = Context.LiquidacionesPersonas.Find(Id);
            CertificadoEfectivizacionTraslado cet = new CertificadoEfectivizacionTraslado();
            Response.Cookies.Append("LiquidacionPersonaId", liquidacionpersona.Id.ToString());
            return PartialView(cet);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _RevierteCargoTotal(CertificadoEfectivizacionTraslado certificado)
        {
            var liquidacionpersona = Context.LiquidacionesPersonas.Find(Convert.ToInt64(Request.Cookies["LiquidacionPersonaId"]));
            var evento = new PersonasEventos();
            evento.Autorizable = true;
            evento.Persona = liquidacionpersona.Persona;
            evento.Tipo = Context.TiposEventos.Find(16);
            evento.Liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && (x.FechaCierreCargaNovedades >= DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0));
            if (evento.Liquidacion == null)
            {
                evento.Liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            }
            evento.Descripcion = "Revierte Cargo Total por CCD - Motivo: " + certificado.MotivoReversionCargo;
            evento.FechaHora = DateTime.Now;
            evento.Usuario = _common.TraePersona();
            evento.IP = common.TraeIP(Request);
            Context.PersonasEventos.Add(evento);
            liquidacionpersona.EstadoCET = Context.EstadosCET.Find(1);
            liquidacionpersona.FechaHoraCargo = null;
            Context.LiquidacionesPersonas.Update(liquidacionpersona);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se Genero Correctamente la Reversion Del Cargo");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _RevierteTotalCET(Int64 Id)
        {
            var liquidacionpersona = Context.LiquidacionesPersonas.Find(Context.CertificadoEfectivizacionTraslado.Find(Id).Liquidacion.Id);
            CertificadoEfectivizacionTraslado cet = new CertificadoEfectivizacionTraslado();
            Response.Cookies.Append("LiquidacionPersonaId", liquidacionpersona.Id.ToString());
            return PartialView(cet);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _RevierteCargoTotalCET(CertificadoEfectivizacionTraslado certificado)
        {
            var liquidacionpersona = Context.LiquidacionesPersonas.Find(Convert.ToInt64(Request.Cookies["LiquidacionPersonaId"]));
            var evento = new PersonasEventos();
            evento.Autorizable = true;
            evento.Persona = liquidacionpersona.Persona;
            evento.Tipo = Context.TiposEventos.Find(16);
            evento.Liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && (x.FechaCierreCargaNovedades >= DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0));
            if (evento.Liquidacion == null)
            {
                evento.Liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            }
            evento.Descripcion = "Revierte Cargo Total por CCD - Motivo: " + certificado.MotivoReversionCargo;
            evento.FechaHora = DateTime.Now;
            evento.Usuario = _common.TraePersona();
            evento.IP = common.TraeIP(Request);
            Context.PersonasEventos.Add(evento);
            liquidacionpersona.EstadoCET = Context.EstadosCET.Find(1);
            liquidacionpersona.FechaHoraCargo = null;
            Context.LiquidacionesPersonas.Update(liquidacionpersona);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se Genero Correctamente la Reversion Del Cargo");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _CargoTotalCET(int Id)
        {
            var liquidacionpersona = Context.LiquidacionesPersonas.Find(Context.CertificadoEfectivizacionTraslado.Find(Id).Liquidacion.Id);
            decimal importeviejo = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == liquidacionpersona.Id).Sum(x => x.Importe * (x.Concepto.Signo == 1 ? 1 : -1));
            List<LiquidacionesRenglones> Renglones = new List<LiquidacionesRenglones>();
            int cantidadpersonas = 1;
            LiquidaHaberesService haberes = new LiquidaHaberesService(Context);
            if (liquidacionpersona.PaseAntartico == false && liquidacionpersona.UnidadDestino.LocalidadCCD.Id != 131)
            {
                LiquidacionesRenglones concepto600 = haberes.Calcula600(Renglones, liquidacionpersona, liquidacionpersona.Liquidacion, cantidadpersonas);
                if (concepto600.Importe > 0)
                {
                    Renglones.Add(concepto600);
                }
                LiquidacionesRenglones concepto603 = haberes.Calcula603(Renglones, liquidacionpersona, liquidacionpersona.Liquidacion, cantidadpersonas);
                if (concepto603.Importe > 0)
                {
                    Renglones.Add(concepto603);
                }
            }
            LiquidacionesRenglones concepto601 = haberes.Calcula601(Renglones, liquidacionpersona, liquidacionpersona.Liquidacion, cantidadpersonas);
            if (concepto601.Importe > 0)
            {
                Renglones.Add(concepto601);
            }
            LiquidacionesRenglones concepto602 = haberes.Calcula602(Renglones, liquidacionpersona, liquidacionpersona.Liquidacion, cantidadpersonas);
            if (concepto602.Importe > 0)
            {
                Renglones.Add(concepto602);
            }
            decimal importenuevo = 0;
            foreach (var renglon in Renglones)
            {
                importenuevo += renglon.Importe * (renglon.Concepto.Signo == 1 ? 1 : -1);
            }
            ViewBag.ImporteCCD = importeviejo;
            ViewBag.ImporteCET = importenuevo;
            ViewBag.CantidadCET = 1;
            ViewBag.CantidadCCD = liquidacionpersona.CantidadPersonasCCD;
            if (liquidacionpersona.CantidadPersonasCCDExcepcion > 0)
            {
                ViewBag.CantidadCCD = liquidacionpersona.CantidadPersonasCCDExcepcion;
            }
            CertificadoEfectivizacionTraslado cet = new CertificadoEfectivizacionTraslado();
            cet.ImporteCargo = importeviejo-importenuevo;
            cet.PorcentajeDescuento = 20;
            Response.Cookies.Append("LiquidacionPersonaId", liquidacionpersona.Id.ToString());
            return PartialView(cet);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _CargoTotalCET(CertificadoEfectivizacionTraslado certificado)
        {
            var liquidacionpersona = Context.LiquidacionesPersonas.Find(Convert.ToInt64(Request.Cookies["LiquidacionPersonaId"]));
            var concepto = new PersonasConceptos();
            concepto.Conceptos = Context.ConceptosHaberes.Find(326);
            concepto.Persona = liquidacionpersona.Persona;
            concepto.Desde = liquidacionpersona.Liquidacion.FechaPeriodoInicio;
            concepto.Hasta = Convert.ToDateTime("2099-12-31");
            concepto.PorcentajeSaldo = certificado.PorcentajeDescuento;
            concepto.Valor = certificado.ImporteCargo;
            concepto.FechaHoraActualizacion = DateTime.Now;
            concepto.Observaciones = certificado.MotivoCargo;
            concepto.UsuarioActualizador = _common.TraePersona();
            Context.LiquidacionesPersonas.Update(liquidacionpersona);
            concepto.Liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && (x.FechaCierreCargaNovedades >= DateTime.Now || Context.DocumentosGlobales.Count(z => z.Liquidacion.Id == x.Id && z.ULH.Id == _common.TraePersona().Unidad.ULH.Id && z.CierreExtendido > DateTime.Now) > 0));
            if (concepto.Liquidacion == null)
            {
                concepto.Liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true);
            }
            Context.PersonasConceptos.Add(concepto);
            Context.SaveChanges();
            var evento = new PersonasEventos();
            evento.Autorizable = true;
            evento.Persona = liquidacionpersona.Persona;
            evento.Tipo = Context.TiposEventos.Find(16);
            evento.Liquidacion = concepto.Liquidacion;
            evento.ConceptoNuevo = concepto;
            evento.Descripcion = "Cargo Total por CCD Importe: " + certificado.ImporteCargo.ToString() + " - Motivo: " + certificado.MotivoCargo;
            evento.FechaHora = DateTime.Now;
            evento.Usuario = concepto.UsuarioActualizador;
            evento.IP = common.TraeIP(Request);
            Context.PersonasEventos.Add(evento);
            liquidacionpersona.EstadoCET = Context.EstadosCET.Find(7);
            liquidacionpersona.FechaHoraCargo = DateTime.Now;
            Context.LiquidacionesPersonas.Update(liquidacionpersona);
            var cets = Context.CertificadoEfectivizacionTraslado.Where(x => x.Liquidacion.Id == liquidacionpersona.Id && x.FechaBaja == null && x.EnviadoCGE == null);
            foreach (var cet in cets)
            {
                cet.FechaBaja = DateTime.Now;
                cet.UsuarioBaja = concepto.UsuarioActualizador;
                Context.CertificadoEfectivizacionTraslado.Update(cet);
                var firmas = Context.DocumentosFirmas.Where(x => x.Documento.Token == cet.Token);
                foreach (var firma in firmas)
                {
                    firma.Baja=DateTime.Now;
                    Context.DocumentosFirmas.Update(firma);
                }
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se Genero Correctamente el Cargo");
            return RedirectToAction("Index");
        }
    }
}