using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class DescuentosController : BaseController
    {
        PersonasService servicio = new PersonasService();
        public DescuentosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            Personas persona = _common.TraePersona();
            return View(persona);
        }
        [ValidarPermisos]
        public IActionResult DescuentosDataTable()
        {
            Personas persona = _common.TraePersona();
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && x.FechaEmisionRecibo != null);
            var solicitudes = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id==liquidacion.Id && x.Persona.Persona.Id == persona.Id && x.Concepto.Debe==true).OrderBy(x => x.Concepto.Codigo).Select(x => new PersonasDescuentosDTO { Id=x.Concepto.Id,FechaCancelacion= Context.PersonasConceptosCancelados.Count(z => z.Persona.Id == persona.Id && z.Concepto.Id == x.Concepto.Id && z.AnulaCancelacion == null) == 0 ? "" : Convert.ToDateTime(Context.PersonasConceptosCancelados.FirstOrDefault(z => z.Persona.Id == persona.Id && z.Concepto.Id == x.Concepto.Id && z.AnulaCancelacion == null).FechaCancelacion).ToString("dd/MM/yyyy HH:mm"), Cancelable =x.Concepto.CancelablePersona,Concepto=x.Concepto.Codigo.ToString()+" "+x.Concepto.SubCodigo+" - "+x.Concepto.Nombre,Estado=x.Concepto.CancelablePersona==false?"Vigente":Context.PersonasConceptosCancelados.Count(z=>z.Persona.Id==persona.Id && z.Concepto.Id==x.Concepto.Id && z.AnulaCancelacion==null)==0?"Vigente Cancelable":"Cancelado",Importe=x.Importe,EstadoId= x.Concepto.CancelablePersona == false ? 1 : Context.PersonasConceptosCancelados.Count(z => z.Persona.Id == persona.Id && z.Concepto.Id == x.Concepto.Id && z.AnulaCancelacion == null) == 0 ? 2 : 3 ,CanceladoId= Context.PersonasConceptosCancelados.Count(z => z.Persona.Id == persona.Id && z.Concepto.Id == x.Concepto.Id && z.AnulaCancelacion == null) == 0 ?0: Context.PersonasConceptosCancelados.FirstOrDefault(z => z.Persona.Id == persona.Id && z.Concepto.Id == x.Concepto.Id && z.AnulaCancelacion == null).Id, Observaciones = Context.PersonasConceptosCancelados.Count(z => z.Persona.Id == persona.Id && z.Concepto.Id == x.Concepto.Id && z.AnulaCancelacion == null) == 0 ? "" : Context.PersonasConceptosCancelados.FirstOrDefault(z => z.Persona.Id == persona.Id && z.Concepto.Id == x.Concepto.Id && z.AnulaCancelacion == null).Observaciones });
            return DataTable(solicitudes);
        }
        public ActionResult _Cancela(int Id)
        {
            var cancela = new PersonasConceptosCancelados();
            cancela.Persona= _common.TraePersona();
            cancela.Id=Id;
            return PartialView();
        }

        [HttpPost]
        [ValidarPermisos]
        public IActionResult _Cancela(PersonasConceptosCancelados cancela)
        {
            cancela.Persona= _common.TraePersona();
            cancela.FechaCancelacion = DateTime.Now;
            cancela.Concepto = Context.ConceptosHaberes.Find(cancela.Id);
            cancela.Id = 0;
            Context.PersonasConceptosCancelados.Add(cancela);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud de Cancelacion Correcta!!!");
            string html = "";
            html = "<br/>Estimado " + cancela.Concepto.Nombre + ":<br/><br/>";
            html += "Le Informamos que se ha realizado una solicitud de Cancelacion de Descuento con las siguientes Caracteristicas:<br/><br/>";
            html += "<b>Persona:</b> " + cancela.Persona.Grado + " " + cancela.Persona.Apellido.Trim() + ", " + cancela.Persona.Nombres.Trim() + " DNI: " + cancela.Persona.DNI.ToString() + "<br/>";
            html += "<b>Mail:</b> " + cancela.Persona.Email + "<br/>";
            html += "<b>Celular:</b> " + cancela.Persona.Celular.ToString() + "<br/>";
            html += "<b>Concepto:</b> " + cancela.Concepto.Codigo.ToString()+" "+cancela.Concepto.SubCodigo+" - "+cancela.Concepto.Nombre+ "<br/>";
            html += "<b>Observaciones:</b> " + cancela.Observaciones + "<br/><br/>";
            html += "<b>Fecha:</b> " + Convert.ToDateTime(cancela.FechaCancelacion).ToString("dd/MM/yyyy HH:mm") + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(cancela.Concepto.Mail, "Solicitud de Cancelacion de Descuento - Causante: " + cancela.Persona.Apellido.Trim() + ", " + cancela.Persona.Nombres.Trim(), html, "");
            html = "<br/>Estimado: " + cancela.Persona.Grado + " " + cancela.Persona.Apellido.Trim() + ", " + cancela.Persona.Nombres.Trim() + "<br/><br/>";
            html += "Nos Agrada Comunicarle que ha enviado la solicitud de Cancelacion de Descuentos segun detalle:<br/><br/>";
            html += "<b>Persona:</b> " + cancela.Persona.Grado + " " + cancela.Persona.Apellido.Trim() + ", " + cancela.Persona.Nombres.Trim() + " DNI: " + cancela.Persona.DNI.ToString() + "<br/>";
            html += "<b>Concepto:</b> " + cancela.Concepto.Codigo.ToString() + " " + cancela.Concepto.SubCodigo + " - " + cancela.Concepto.Nombre + "<br/>";
            html += "<b>Observaciones:</b> " + cancela.Observaciones + "<br/><br/>";
            html += "<b>Fecha:</b> " + Convert.ToDateTime(cancela.FechaCancelacion).ToString("dd/MM/yyyy HH:mm") + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(cancela.Persona.Email, "Solicitud de Cancelacion de Descuentos - Causante: " + cancela.Persona.Apellido.Trim() + ", " + cancela.Persona.Nombres.Trim() + " - Concepto: " + cancela.Concepto.Nombre, html, "");
            return RedirectToAction("Index");
        }
        public ActionResult _Anula(int Id)
        {
            Personas persona = _common.TraePersona();
            var cancela = Context.PersonasConceptosCancelados.FirstOrDefault(x=>x.Persona.Id==persona.Id && x.Concepto.Id==Id && x.AnulaCancelacion==null);
            cancela.AnulaCancelacion = DateTime.Now;
            Context.PersonasConceptosCancelados.Update(cancela);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud de Cancelacion Anulada Correctamente!!!");
            string html = "";
            html = "<br/>Estimado " + cancela.Concepto.Nombre + ":<br/><br/>";
            html += "Le Informamos que se ha realizado una Anulacion de solicitud de Cancelacion de Descuento con las siguientes Caracteristicas:<br/><br/>";
            html += "<b>Persona:</b> " + cancela.Persona.Grado + " " + cancela.Persona.Apellido.Trim() + ", " + cancela.Persona.Nombres.Trim() + " DNI: " + cancela.Persona.DNI.ToString() + "<br/>";
            html += "<b>Mail:</b> " + cancela.Persona.Email + "<br/>";
            html += "<b>Celular:</b> " + cancela.Persona.Celular.ToString() + "<br/>";
            html += "<b>Observaciones:</b> " + cancela.Observaciones + "<br/><br/>";
            html += "<b>Fecha:</b> " + Convert.ToDateTime(cancela.AnulaCancelacion).ToString("dd/MM/yyyy HH:mm") + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(cancela.Concepto.Mail, "Anulacion de Cancelacion de Descuento - Causante: " + cancela.Persona.Apellido.Trim() + ", " + cancela.Persona.Nombres.Trim(), html, "");
            html = "<br/>Estimado: " + cancela.Persona.Grado + " " + cancela.Persona.Apellido.Trim() + ", " + cancela.Persona.Nombres.Trim() + "<br/><br/>";
            html += "Nos Agrada Comunicarle que ha enviado la Anulacion de Cancelacion de Descuentos segun detalle:<br/><br/>";
            html += "<b>Persona:</b> " + cancela.Persona.Grado + " " + cancela.Persona.Apellido.Trim() + ", " + cancela.Persona.Nombres.Trim() + " DNI: " + cancela.Persona.DNI.ToString() + "<br/>";
            html += "<b>Observaciones:</b> " + cancela.Observaciones + "<br/><br/>";
            html += "<b>Fecha:</b> " + Convert.ToDateTime(cancela.FechaCancelacion).ToString("dd/MM/yyyy HH:mm") + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(cancela.Persona.Email, "Anulacion de Cancelacion de Descuentos - Causante: " + cancela.Persona.Apellido.Trim() + ", " + cancela.Persona.Nombres.Trim() + " - Concepto: " + cancela.Concepto.Nombre, html, "");
            return RedirectToAction("Index");
        }
    }
}