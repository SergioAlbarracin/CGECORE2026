using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System;
using EspacioSAF20.Services;
using DAL.Security;
using OfficeOpenXml.FormulaParsing.Utilities;
using Microsoft.AspNetCore.Identity;

namespace EspacioSAF20.Controllers
{
    public class ProcesaViaticosController : BaseController
    {
        ApiIntranetEA api = new ApiIntranetEA();
        public ProcesaViaticosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            ViewBag.SAF = Context.SAF.OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo+" - "+g.Nombre, Value = g.Id.ToString() });
            return View();
        }
        [ValidarPermisos]
        public IActionResult IndexDocumentos(int Id)
        {
            @ViewBag.CabeceraId = Id;
            return PartialView("IndexDocumentos");
        }
        [ValidarPermisos]
        public IActionResult ProcesaViaticosDataTable(int EstadoId, int SAFId)
        {
            var persona = _common.TraePersona();
            var rendiciones = Context.ElevacionCGEViaticos.Where(x => x.FechaRechazo==null && (x.EstadoId() == EstadoId || (EstadoId == 0 && x.EstadoId()>2)) && (x.Circuito.SafPagador.Id == SAFId || SAFId==0)).OrderByDescending(x => x.Fecha).Select(x=> new ProcesaViaticosDTO { Fecha = x.Fecha, Descripcion=x.Descripcion, Id = x.Id,Token=x.Token,Importe=x.Rendiciones.SelectMany(z => z.PlanillasViaticos).Sum(c=>c.Renglones.Sum(y=>y.Importe)).ToString("c2"), CantidadRecibos=x.Rendiciones.SelectMany(z=>z.PlanillasViaticos).Count() ,Estado=x.Estado(),EstadoId=x.EstadoId(),ElevacionCGE=x.ElevacionCGE,ProcesadoCGE=x.ProcesadaCGE,Unidad=x.Circuito.SafPagador.Codigo+" - "+x.Circuito.SafPagador.Nombre,EnvioId=x.EnvioBNA==null?0:x.EnvioBNA.Id}).ToList();
            return DataTable(rendiciones.AsQueryable());
        }
        [ValidarPermisos]
        public IActionResult ViaticosDocumentosDataTable(int id)
        {
            var documentos = Context.ElevacionViaticosDocumentos.Where(x => x.ElevacionCGECabecera.Id == id).OrderBy(x => x.Tipo.Nombre).ThenBy(x => x.Descripcion).Select(x => new ViaticosDocumentosDTO { Tipo = x.Tipo.Nombre, Descripcion = x.Descripcion, Id = x.Id,Planilla=x.Planilla });
            return DataTable(documentos);
        }
        [ValidarPermisos]
        public ActionResult _CompletaDatos(int Id)
        {
            return PartialView(Context.ElevacionCGEViaticos.Find(Id));
        }
        [HttpPost]
        [ValidarPermisos]
        public ActionResult _CompletaDatos(ElevacionCGEViaticos elevaciondto)
        {
            var elevacion = Context.ElevacionCGEViaticos.Find(elevaciondto.Id);
            elevacion.AnoOP=elevaciondto.AnoOP;
            elevacion.ConfeccionOP = elevaciondto.ConfeccionOP;
            elevacion.NumeroOP = elevaciondto.NumeroOP;
            elevacion.CompletaOPPersona = _common.TraePersona();
            Context.ElevacionCGEViaticos.Update(elevacion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Datos Actualizados Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public ActionResult _EnviaEquipoBanco(int Id)
        {
            var elevacion = Context.ElevacionCGEViaticos.Find(Id);
            elevacion.EnviaEquipoBancoPersona = _common.TraePersona();
            elevacion.EnvioEquipoBanco = DateTime.Now;
            Context.ElevacionCGEViaticos.Update(elevacion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "OP Enviada a Equipo Banco Correctamente!!!");
            return RedirectToAction("index");
        }

        [ValidarPermisos]
        public IActionResult _VerPlanilla(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _Documento(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            return new FileContentResult(common.Reporting("ElevacionCGEViaticos", parametros, "PDF",Context), "application/pdf");
        }
        [ValidarPermisos]
        public ActionResult _CadenaFirmas(int Id)
        {
            var cabecera = Context.ElevacionCGEViaticos.FirstOrDefault(x => x.Id == Id);
            FirmasDocumentoDTO cadena = new FirmasDocumentoDTO() ;
            cadena.Id = Id;
            cadena.Renglones = api.TraeCadenaFirmas(_common.TraeUsuarioUAT(), cabecera.Token,0).OrderByDescending(x => x.Solicitado).ToList();
            if (cadena.Renglones[0].Firmado==null)
            {
                @ViewBag.PermiteSolicitar = false;
            }
            else
            {
                @ViewBag.PermiteSolicitar = true;
            }
            return PartialView(cadena);
        }
        [ValidarPermisos]
        public ActionResult _SolicitaFirma(int Id)
        {
            SolicitarFirmaDTO docu = new SolicitarFirmaDTO();
            docu.Id = Id;
            ViewBag.FirmantesFrecuentes = Context.FirmantesFrecuentes.Where(x => x.Baja == null && x.Usuario.DNI == Convert.ToInt64(User.Identity.Name)).OrderBy(x => x.Firmante.Apellido).ThenBy(x => x.Firmante.Nombres).Select(g => new SelectListItem() { Text = g.Firmante.Apellido + ", " + g.Firmante.Nombres + " - " + g.Cargo, Value = g.Firmante.DNI.ToString() });
            return PartialView(docu);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _SolicitaFirma(SolicitarFirmaDTO docu)
        {
            var documento = Context.ElevacionCGEViaticos.Find(docu.Id);
            var firmante = Context.Personas.FirstOrDefault(x => x.DNI == docu.FirmanteDNI);
            docu = api.SolicitaFirmaEA(_common.TraeUsuarioUAT(), documento.Token, docu.FirmanteDNI);
            var solicitante = Context.Personas.FirstOrDefault(x => x.DNI == Convert.ToInt32(User.Identity.Name));
            string html = "";
            html = "<br/>Estimado : " + firmante.Categoria.Abreviatura + " " + firmante.Apellido + ", " + firmante.Nombres + "<br/><br/>";
            html += "Nos Agrada Comunicarle que ha recibido en su bandeja de Firmas Un Documento segun detalle:<br/><br/>";
            html += "<b>Descripcion:</b> " + docu.Descripcion + "<br/>";
            html += "<b>Solicitante:</b> " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            //common.EnviarMail(firmante.Email, "Solicitud de Firma - Causante: " + solicitante.Categoria.Abreviatura + " " + solicitante.Apellido + ", " + solicitante.Nombres, html, "");
            if (docu.Status==200)
            {
                AddPageAlerts(PageAlertType.Success, "Firma solicitada Correctamente!!!");
            }
            else
            {
                AddPageAlerts(PageAlertType.Error, docu.Mensaje);
            }
            return RedirectToAction("Index", "ProcesaViaticos");
        }
        public IActionResult _DescargaDocumento(int Id)
        {
            var documento = Context.ElevacionViaticosDocumentos.Find(Id);
            return File(documento.Binario, "application/pdf", documento.NombreArchivo);
        }
        [ValidarPermisos]
        public ActionResult _RechazaElevacion(int Id)
        {
            return PartialView(Context.ElevacionCGEViaticos.Find(Id));
        }
        [HttpPost]
        [ValidarPermisos]
        public ActionResult _RechazaElevacion(ElevacionCGEViaticos elevaciondto)
        {
            var elevacion = Context.ElevacionCGEViaticos.Find(elevaciondto.Id);
            elevacion.FechaRechazo = DateTime.Now;
            elevacion.PersonaRechazo = _common.TraePersona();
            elevacion.ObservacionesRechazo = elevaciondto.ObservacionesRechazo;
            Context.ElevacionCGEViaticos.Update(elevacion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Elevacion Rechazada Correctamente!!!");
            return RedirectToAction("index");
        }
    }
}