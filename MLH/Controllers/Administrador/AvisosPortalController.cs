using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Net;
using DAL.Security;
using System.Drawing;
using System;
using System.Net.Http;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using OfficeOpenXml;
using static QRCoder.PayloadGenerator;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;

namespace MicPersonas20.Controllers
{
    public class AvisosPortalController : BaseController
    {
        public AvisosPortalController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public ActionResult Create()
        {
            ViewBag.Colores = Context.Colores.Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Perfiles = Context.Perfiles.Select(g => new SelectListItem() { Text = g.Sistema.Nombre+" - "+ g.Nombre, Value = g.Id.ToString() });
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.OrderByDescending(x=>x.Periodo).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Conceptos = Context.ConceptosHaberes.Select(g => new SelectListItem() { Text = g.Codigo.ToString()+g.SubCodigo+" "+g.Nombre, Value = g.Id.ToString() });

            return PartialView();
        }
        [ValidarPermisos]
        public ActionResult AvisosPortalDataTable(int PersonalId)
        {
            var avisos = Context.Avisos.Where(x=>x.Baja==null).OrderByDescending(x => x.Vencimiento).Select(x => new NovedadesDTO { Id=x.Id,Fecha=x.Vencimiento,Titulo=x.Titulo }).AsQueryable();
            return DataTable(avisos);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult Create(Avisos aviso, IFormFile Archivo1, IFormFile Archivo2)
        {
            aviso.Fondo = Context.Colores.Find(aviso.Fondo.Id);
            aviso.Perfil = Context.Perfiles.Find(aviso.Perfil.Id);
            aviso.Liquidacion = Context.LiquidacionesMensuales.Find(aviso.Liquidacion.Id);
            aviso.Concepto = Context.ConceptosHaberes.Find(aviso.Concepto.Id);
            if (Archivo1 != null)
            {
                if (!(Archivo1.FileName.ToUpper().Contains(".PDF")))
                {
                    AddPageAlerts(PageAlertType.Error, "El Archivo debe Ser Un Archivo PDF!!!");
                    return RedirectToAction(nameof(Index));
                }
                var memoryStream = new MemoryStream();
                Archivo1.CopyTo(memoryStream);
                aviso.Archivo1 = memoryStream.ToArray();
                aviso.NombreArchivo1 = Archivo1.FileName;
            }
            if (Archivo2 != null)
            {
                if (!(Archivo2.FileName.ToUpper().Contains(".PDF")))
                {
                    AddPageAlerts(PageAlertType.Error, "El Archivo debe Ser Un Archivo PDF!!!");
                    return RedirectToAction(nameof(Index));
                }
                var memoryStream = new MemoryStream();
                Archivo2.CopyTo(memoryStream);
                aviso.Archivo2 = memoryStream.ToArray();
                aviso.NombreArchivo2 = Archivo2.FileName;
            }
            Context.Avisos.Add(aviso);
            Context.SaveChanges();
            return RedirectToAction("Index", "AvisosPortal");
        }
        [ValidarPermisos]
        public IActionResult Delete(int id)
        {
            try
            {
                var aviso = Context.Avisos.Find(id);
                aviso.Baja = DateTime.Now;
                Context.Avisos.Update(aviso);
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception)
            {
                return RedirectToAction("Index", id);
            }
        }
        [ValidarPermisos]
        public ActionResult Update(int id)
        {
            ViewBag.Colores = Context.Colores.Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Perfiles = Context.Perfiles.Select(g => new SelectListItem() { Text = g.Sistema.Nombre + " - " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Conceptos = Context.ConceptosHaberes.Select(g => new SelectListItem() { Text = g.Codigo.ToString() + g.SubCodigo + " " + g.Nombre, Value = g.Id.ToString() });
            return PartialView(Context.Avisos.Where(s => s.Id == id).First());
        }
        [ValidarPermisos]
        [HttpPost]
        public async System.Threading.Tasks.Task<ActionResult> Update(Avisos aviso, IFormFile Archivo1, IFormFile Archivo2)
        {
            Avisos d = Context.Avisos.Where(s => s.Id == aviso.Id).First();
            d.Titulo = aviso.Titulo;
            d.Texto = aviso.Texto;
            d.Vencimiento = aviso.Vencimiento;
            d.OmiteHeaderFooter = aviso.OmiteHeaderFooter;
            d.Fondo = Context.Colores.Find(aviso.Fondo.Id);
            d.Persiste = aviso.Persiste;
            d.Perfil = Context.Perfiles.Find(aviso.Perfil.Id);
            d.Liquidacion = Context.LiquidacionesMensuales.Find(aviso.Liquidacion.Id);
            d.Concepto = Context.ConceptosHaberes.Find(aviso.Concepto.Id);
            d.ImporteDesde = aviso.ImporteDesde;
            d.ImporteHasta = aviso.ImporteHasta;
            d.Todos = aviso.Todos;
            d.TodosConceptos = aviso.TodosConceptos;
            d.SoloMensaje = aviso.SoloMensaje;
            if (Archivo1 != null)
            {
                if (!(Archivo1.FileName.ToUpper().Contains(".PDF")))
                {
                    AddPageAlerts(PageAlertType.Error, "El Archivo debe Ser Un Archivo PDF!!!");
                    return RedirectToAction(nameof(Index));
                }
                var memoryStream = new MemoryStream();
                Archivo1.CopyTo(memoryStream);
                d.Archivo1 = memoryStream.ToArray();
                d.NombreArchivo1 = Archivo1.FileName;
            }
            if (Archivo2 != null)
            {
                if (!(Archivo2.FileName.ToUpper().Contains(".PDF")))
                {
                    AddPageAlerts(PageAlertType.Error, "El Archivo debe Ser Un Archivo PDF!!!");
                    return RedirectToAction(nameof(Index));
                }
                var memoryStream = new MemoryStream();
                Archivo2.CopyTo(memoryStream);
                d.Archivo2 = memoryStream.ToArray();
                d.NombreArchivo2 = Archivo2.FileName;
            }
            Context.SaveChanges();
            return RedirectToAction("Index", "AvisosPortal");
        }
        [ValidarPermisos]
        public ActionResult EnviaPUSH(int id)
        {
            ViewBag.Id = id;
            var aviso = Context.Avisos.Find(id);
            ViewBag.Perfiles = Context.Perfiles.Where(x => aviso.SoloMensaje == false).OrderBy(x => x.Sistema.Nombre).ThenBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Sistema.Nombre + " - " + g.Nombre, Value = g.Id.ToString() });
            return PartialView(aviso);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult EnviaPUSH(Avisos avisos)
        {
            var aviso = Context.Avisos.Find(avisos.Id);
            var datos = Context.DatosBNA.FirstOrDefault();
            if (aviso.SoloMensaje==true)
            {
                var listawhatsapp = Context.AvisosRenglones.Where(x => x.Aviso.Id == avisos.Id && x.Persona.Whatsapp != null);
                foreach(var whatsapp in listawhatsapp)
                {
                    common.EnviaWhatsAppTexto(whatsapp.Persona.Whatsapp, whatsapp.Aviso.Texto, datos.LineaWateo, datos.TokenMateo);
                }
                AddPageAlerts(PageAlertType.Success, listawhatsapp.Count().ToString() + " Whatsapp Enviado!");
            }
            else
            {
                var ListaPush = Context.Personas
                    .Where(x => x.Device != null
                        && (aviso.Todos == true || Context.PerfilesPersonas.Any(z => z.Perfil.Id == aviso.Perfil.Id && z.Persona.Id == x.Id))
                        && (aviso.TodosConceptos == true || Context.LiquidacionesRenglones.Count(z => z.Liquidacion.Id == aviso.Liquidacion.Id && z.Concepto.Id == aviso.Concepto.Id && z.Persona.Persona.Id == x.Id && z.Importe >= aviso.ImporteDesde && z.Importe <= aviso.ImporteHasta) > 0));

                foreach (var push in ListaPush)
                {
                    common.EnviaWhatsAppTexto(push.Whatsapp, aviso.Texto, datos.LineaWateo, datos.TokenMateo);
                }
                AddPageAlerts(PageAlertType.Success, ListaPush.Count().ToString() + " Notificaciones Enviadas!");
            }
            return RedirectToAction("Index", "AvisosPortal");
        }
        [ValidarPermisos]
        public ActionResult AplicaRecibos(int id)
        {
            ViewBag.Id = id;
            var aviso = Context.Avisos.Find(id);
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.Where(x => x.Tipo.Id==1).OrderByDescending(x => x.Periodo).Select(g => new SelectListItem() { Text = g.Nombre + " - " + g.Nombre, Value = g.Id.ToString() });
            return PartialView(aviso);
        }
        [ValidarPermisos]
        public ActionResult EnviaMail(int id)
        {
            ViewBag.Id = id;
            var aviso = Context.Avisos.Find(id);
            ViewBag.Perfiles = Context.Perfiles.Where(x=>aviso.SoloMensaje==false).OrderBy(x => x.Sistema.Nombre).ThenBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Sistema.Nombre + " - " + g.Nombre, Value = g.Id.ToString() });
            return PartialView(aviso);
        }
        public IActionResult _DescargaPlantilla()
        {
            return File("/Plantillas/PlantillaDNI.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaDNI.xlsx");
        }

        [ValidarPermisos]
        public ActionResult _Importar(int Id)
        {
           
            ImportaExcelDTO importa = new ImportaExcelDTO();
            importa.Id=Id;
            return PartialView(importa);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Importar(ImportaExcelDTO importa, IFormFile excel)
        {
            var memoryStream = new MemoryStream();
            DateTime novedadmasiva = DateTime.Now;
            excel.CopyTo(memoryStream);
            var usuario = _common.TraePersona();
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {

                    var persona = Context.Personas.FirstOrDefault();
                    try
                    {
                        persona = Context.Personas.FirstOrDefault(x => x.NOU == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                        if (persona == null)
                        {
                            persona = Context.Personas.OrderByDescending(x => x.Id).FirstOrDefault(x => x.Categoria.LiquidaHaberes == true && x.NOU != 0 && (x.Baja == null || x.Baja >= DateTime.Now) && x.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                            if (persona == null)
                            {
                                persona = Context.Personas.OrderByDescending(x => x.Id).FirstOrDefault(x => x.Categoria.LiquidaHaberes == true && x.NOU != 0 && x.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                                if (persona == null)
                                {
                                    AddPageAlerts(PageAlertType.Error, "NOU y DNI Inexistente:" + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                                }
                            }
                        }
                    }
                    catch
                    {
                        AddPageAlerts(PageAlertType.Error, "Error en Columna DNI - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                    var cabecera = Context.Avisos.Find(importa.Id);
                    var renglonaviso = new AvisosRenglones();
                    renglonaviso.Aviso = cabecera;
                    renglonaviso.Persona = persona;
                    Context.AvisosRenglones.Add(renglonaviso);
                }
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Success, (iRowCnt - 2).ToString() + " Personas Liquidadas Con Exito!!!!");
                return RedirectToAction("Index");
            }
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult EnviaMail(Avisos avisos)
        {
            var aviso = Context.Avisos.Find(avisos.Id);

            if (aviso.SoloMensaje == true)
            {
                var datos = Context.DatosBNA.FirstOrDefault();
                var ListaMail = Context.AvisosRenglones.Where(x => x.Aviso.Id == avisos.Id && x.Persona.Email != null);
                foreach (var mail in ListaMail)
                {
                    common.EnviarMail(mail.Persona.Email, aviso.Titulo, aviso.Texto, null, null,null,aviso.OmiteHeaderFooter);
                }
                AddPageAlerts(PageAlertType.Success, ListaMail.Count().ToString() + " Mail Enviados!");
            }
            else
            {
                //var ListaMail = Context.Personas
                //.Where(x => x.Email != null
                //    && (aviso.Todos == true || Context.PerfilesPersonas.Any(z => z.Perfil.Id == aviso.Perfil.Id && z.Persona.Id == x.Id))
                //    && (aviso.TodosConceptos == true || Context.LiquidacionesRenglones.Count(z => z.Liquidacion.Id == aviso.Liquidacion.Id && z.Concepto.Id == aviso.Concepto.Id && z.Persona.Persona.Id == x.Id && z.Importe >= aviso.ImporteDesde && z.Importe <= aviso.ImporteHasta) > 0));

                List<Int64> exluidos=new List<Int64> { 17969124, 17627829, 21357926, 20275704, 17640645, 17899007, 20420831, 27905278, 30001037, 28481952, 17718514, 20173089, 20103041, 18414591, 29074472 }; 
                var ListaMail = Context.LiquidacionesPersonas
                .Where(x => x.Persona.Email != null
                    && x.Liquidacion.Id == 4999 
                    && !exluidos.Contains(x.Persona.DNI));

                byte[] archivo1 = null;
                string nombre = null;
                if (aviso.NombreArchivo1 != null && aviso.Archivo1 != null)
                {
                    archivo1 = aviso.Archivo1;
                    nombre = aviso.NombreArchivo1;
                }
                int renglon = 0;
                foreach (var mail in ListaMail)
                {
                    common.EnviarMail(mail.Persona.Email, aviso.Titulo, aviso.Texto, null, archivo1,nombre,aviso.OmiteHeaderFooter);
                    renglon++;
                }
                AddPageAlerts(PageAlertType.Success, ListaMail.Count().ToString() + " Mail Enviados!");
            }
            return RedirectToAction("Index", "AvisosPortal");
        }
        public string Envia_Push(List<string> id, string subtitulo, string texto)
        {
            try
            {
                var httpClient = new HttpClient();
                DAL.Models.Push push = new DAL.Models.Push();
                push.app_id = "9c14eb1e-7d5a-4020-adce-c5f50f747897";
                push.include_player_ids = id;
                DAL.Models.Idiomas idiomaheading = new DAL.Models.Idiomas();
                idiomaheading.en = subtitulo;
                idiomaheading.es = subtitulo;
                push.headings = idiomaheading;
                DAL.Models.Idiomas idiomacontent = new DAL.Models.Idiomas();
                idiomacontent.en = texto;
                idiomacontent.es = texto;
                push.contents = idiomacontent;
                push.android_group = id[0];
                HttpResponseMessage result = httpClient.PostAsync("https://onesignal.com/api/v1/notifications", push.AsJson()).Result;
                string test = result.Headers.ToString();
                return test;
            }
            catch
            {
                return "";
            }
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult AplicaRecibos(Avisos avisos)
        {
            var aviso = Context.Avisos.Find(avisos.Id);
            aviso.Liquidacion = Context.LiquidacionesMensuales.Find(avisos.Liquidacion.Id);
            Context.Avisos.Update(aviso);
            Context.SaveChanges();

            if (aviso.SoloMensaje == true)
            {
                var datos = Context.DatosBNA.FirstOrDefault();
                var ListaMail = Context.AvisosRenglones.Where(x => x.Aviso.Id == avisos.Id);
                foreach (var mail in ListaMail)
                {
                    var liquidacion=Context.LiquidacionesPersonas.FirstOrDefault(x=>x.Persona.Id==mail.Persona.Id && x.Liquidacion.Id==avisos.Liquidacion.Id);
                    if (liquidacion!=null)
                    {
                        liquidacion.Observaciones = aviso.Titulo+" - "+aviso.Texto;
                        Context.LiquidacionesPersonas.Update(liquidacion);
                    }
                }
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Success, ListaMail.Count().ToString() + " Recibos Aplicados!!!");
            }
            else
            {
            }
            return RedirectToAction("Index", "AvisosPortal");
        }
    }
}