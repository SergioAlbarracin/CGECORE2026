using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System.IO;

namespace MicPersonas20.Controllers
{
    public class PrestamosULHController : BaseController
    {
        CreditosService servicio = new CreditosService();
        public PrestamosULHController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var persona = _common.TraePersona();
                ViewBag.Estados = Context.EstadosPrestamos.Where(x => x.Id > 3 && x.Id != 17).Select(g => new SelectListItem() { Text = "Ver Solo " + g.Nombre, Value = g.Id.ToString() });
                ViewBag.Unidades = Context.Unidades.Where(x => x.ULH.Id == persona.Unidad.ULH.Id || persona.EsAdministrador == true).Select(g => new SelectListItem() { Text = "Ver Solo " + g.Codigo + " - " + g.Nombre, Value = g.Id.ToString() });
                ViewBag.Entidad = "False";
            return View();
        }
        [ValidarPermisos]
        public IActionResult PrestamosULHDataTable(int estadoId, int unidadId)
        {
            var persona = Context.Personas.FirstOrDefault(x=>x.DNI==Convert.ToInt32(User.Identity.Name));
            var prestamos = Context.Prestamos.Where(x => x.ObservacionesTransferencia!="." && x.Anulado==null && x.EstadoActual.Id != 14 && (x.Persona.Unidad.ULH.Id == persona.Unidad.ULH.Id || persona.EsAdministrador == true) && (x.EstadoActual.Id == estadoId || estadoId == 0) && (x.Persona.Unidad.Id == unidadId || unidadId == 0)).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new PrestamosULHDTO { CodigoEntidad = x.Entidad.CodigoCGE, MontoCuota = x.MontoCuota, EstadoId = x.EstadoActual.Id, Estado = x.EstadoActual.Nombre + " " + (x.MotivoRechazo ?? ""), FechaHora = x.FechaHora, NombreEntidad = x.Entidad.Nombre, Id = x.Id, MontoTotal = x.MontoAprobado, Saldo = x.Saldo, TipoPrestamo = x.Tipo.Nombre, Apellido = x.Persona.Apellido, DNI = x.Persona.DNI, MontoSolicitado = x.MontoDeseado, Grado = x.Persona.GradoAbreviatura, Nombres = x.Persona.Nombres, Entidad = "False" });
            return DataTable(prestamos);
        }
        [ValidarPermisos]
        public IActionResult _LegajoOnline(int Id)
        {
            var prestamo = Context.Prestamos.Find(Id);
            string parametros = "&prestamoid=" + prestamo.Token;
            @ViewBag.Resumen = "data:application/pdf;base64,"+ Convert.ToBase64String(common.Reporting("cre_legajo",parametros,"PDF", Context));
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _ApruebaULH(int id)
        {
            var persona = Context.Personas.FirstOrDefault(x=>x.DNI==Convert.ToInt32(User.Identity.Name));
            var aprobador = Context.Personas.FirstOrDefault(x => x.DNI == persona.DNI);
            var prestamo = Context.Prestamos.Find(id);
            var estado = Context.EstadosPrestamos.Find(4);
            prestamo.EstadoActual = estado;
            prestamo.AprobadorULH = aprobador;
            prestamo.FechaAprobado = DateTime.Now;
            if (persona.Unidad.ULH.FirmaJefeULH!=null)
            {
                prestamo.FirmaJefeSAF = persona.Unidad.ULH.FirmaJefeULH;
            }
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud De Prestamo Aprobada! - Legajo Generado");
            string html = "";
            html += "<br/>Estimado: <b>" + prestamo.Persona.Grado + " " + prestamo.Persona.Apellido + ", " + prestamo.Persona.Nombres + "</b><br/><br/>";
            html += "Nos da agrado Comunicarle que se ha emitido el certificado correspondiente a la Solicitud de Prestamo formulada por la ULH a la que Ud Pertenece: <b>" + prestamo.Persona.Unidad.ULH.Nombre + "</b><br/><br/>";
            html += "<b>Monto Solicitado:</b> " + prestamo.MontoDeseado.ToString() + "<br/>";
            html += "<b>Monto Maximo Cuota Mensual:</b> " + prestamo.MontoDisponible.ToString() + "<br/><br/>";
            html += "En breve Recibira un Mail de la Entidad: <b>"+prestamo.Entidad.Nombre+"</b> con las opciones crediticias disponibles <br/>";
            html += "Por Favor ante cualquier duda Comunicarse con su ULH a la brevedad.<br/><br/>";
            html += "Sin Otro Particular Saludo a Ud. Muy Atentamente<br/>";
            common.EnviarMail(prestamo.Persona.Email, "Emision de Certificado Completada ", html, "");
            html = "<br/>Estimado: <b>" + prestamo.Entidad.Nombre + "</b><br/><br/>";
            html += "Nos da agrado Comunicarle que se ha emitido el certificado correspondiente a la Solicitud de Prestamo formulada por el causante pertenciente a la ULH: <b>" + prestamo.Persona.Unidad.ULH.Nombre + "</b><br/><br/>";
            html += "<b>Persona: "+ prestamo.Persona.Grado + " " + prestamo.Persona.Apellido + ", " + prestamo.Persona.Nombres+" - DNI: "+prestamo.Persona.DNI.ToString() + "</b><br/>";
            html += "<b>Monto Solicitado: " + prestamo.MontoDeseado.ToString() + "</b><br/>";
            html += "<b>Monto Maximo Cuota Mensual: " + prestamo.MontoDisponible.ToString() + "</b><br/><br/>";
            html += "Por Favor ante cualquier duda Comunicarse con dicha ULH a la brevedad.<br/><br/>";
            html += "Sin Otro Particular Saludo a Ud. Muy Atentamente<br/>";
            common.EnviarMail(prestamo.Entidad.Email, "Emision de Certificado Completada - "+ prestamo.Persona.Apellido + ", " + prestamo.Persona.Nombres + " - DNI: " + prestamo.Persona.DNI.ToString(), html, "");
            return RedirectToAction(nameof(Index));
        }
        [ValidarPermisos]
        public IActionResult _EnviaWP(int id)
        {
            var prestamo = Context.Prestamos.Find(id);
            string parametros = "&prestamoid=" + prestamo.Token;
            parametros = parametros + "&ActualizaGrado=0";
            prestamo.LegajoElectronico = common.Reporting("cre_legajo", parametros, "PDF", Context);
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            string pdfurl = "https://www.cge.mil.ar/images/descuentoPDF" + prestamo.Id.ToString() + ".pdf";
            string texto = "Solicitud de Descuento Realizada Causante: " + prestamo.Persona.Apellido + ", " + prestamo.Persona.Nombres + " - Token Autorizacion: " + prestamo.TokenAutorizacionULH + " - Recuerde Que Luego de 24hs este token expira y solo su J Unidad puede Firmar su Rehabilitacion";
            try
            {
                System.IO.File.Delete(Path.Combine("c:/inetpub/wwwroot/images/descuentoPDF" + prestamo.Id.ToString() + ".pdf"));
            }
            catch
            {

            }
            FileStream pdf = System.IO.File.Create("c:/inetpub/wwwroot/images/descuentoPDF" + prestamo.Id.ToString() + ".pdf");
            pdf.Write(prestamo.LegajoElectronico);
            pdf.Close();
            var datos = Context.DatosBNA.FirstOrDefault();
            if (prestamo.Persona.Unidad.ULH.Whatsapp1 != null)
            {
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp1, datos.LineaWP, datos.TokenWP, texto, null, pdfurl, "", "legajo.pdf");
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp1, datos.LineaWP, datos.TokenWP, "Click Aqui Para Autorizar: https://haberes20.cge.mil.ar/api/mentidades/aprueba?token=" + prestamo.Token, null, null, "", null);
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp1, datos.LineaWP, datos.TokenWP, "Click Aqui Para Rechazar por Fotos y/o Monto Solicitado Incorrectos: https://haberes20.cge.mil.ar/api/mentidades/rechaza?token=" + prestamo.Token, null, null, "", null);
            }
            if (prestamo.Persona.Unidad.ULH.Whatsapp2 != null)
            {
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp2, datos.LineaWP, datos.TokenWP, texto, null, pdfurl, "", "legajo.pdf");
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp2, datos.LineaWP, datos.TokenWP, "Click Aqui Para Autorizar: https://haberes20.cge.mil.ar/api/mentidades/aprueba?token=" + prestamo.Token, null, null, "", null);
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp2, datos.LineaWP, datos.TokenWP, "Click Aqui Para Rechazar por Fotos y/o Monto Solicitado Incorrectos: https://haberes20.cge.mil.ar/api/mentidades/rechaza?token=" + prestamo.Token, null, null, "", null);
            }
            System.IO.File.Delete(Path.Combine("c:/inetpub/wwwroot/images/descuentoPDF" + prestamo.Id.ToString() + ".pdf"));
            AddPageAlerts(PageAlertType.Success, "Solicitud De Prestamo Enviada Correctamente por Whatsapp");
            return RedirectToAction(nameof(Index));
        }

        [ValidarPermisos]
        public IActionResult _Rechaza(int id)
        {
            var prestamo = Context.Prestamos.Find(id);
            return PartialView(prestamo);
        }

        [ValidarPermisos]
        [HttpPost]
        public IActionResult _Rechaza(Prestamos Prestamo)
        {
            var persona = _common.TraePersona();
            var prestamo = Context.Prestamos.Find(Prestamo.Id);
            var estado = Context.EstadosPrestamos.Find(9);
            prestamo.EstadoActual = estado;
            prestamo.Anulado = DateTime.Now;
            prestamo.AprobadorULH = persona;
            prestamo.FechaAprobado = null;
            prestamo.Anulado = DateTime.Today;
            prestamo.MotivoRechazo = Prestamo.MotivoRechazo;
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud De Prestamo Denegada! - Solicitud Anulada");
            string html = "";
            html += "Estimado: <b>" + prestamo.Persona.Grado + " " + prestamo.Persona.Apellido + ", " + prestamo.Persona.Nombres + "</b><br/><br/>";
            html += "Lamentamos Comunicarle Que La Solicitud de Prestamo Ha Sido Denegada por la ULH a la que el Solicitante Pertenece: <b>" + prestamo.Persona.Unidad.ULH.Nombre + "</b><br/><br/>";
            html += "<b>Motivo Del Rechazo:</b> "+prestamo.MotivoRechazo+".<br/><br/>";
            html += "Por Favor Comunicarse con dicha ULH a la brevedad.<br/><br/>";
            html += "Sin Otro Particular Saludo a Ud. Muy Atentamente<br/>";
            common.EnviarMail(prestamo.Persona.Email, "Solicitud De Prestamo Denegada", html, "");
            return RedirectToAction(nameof(Index));
        }
        [ValidarPermisos]
        public ActionResult _ConfirmaAcreditacion(Prestamos prestamo)
        {
            var d = Context.Prestamos.Find(prestamo.Id);
            var estado = Context.EstadosPrestamos.Find(7);
            AddPageAlerts(PageAlertType.Success, "Confirmacion de Transferencia Realizada Correctamente!");
            d.EstadoActual = estado;
            d.Saldo = d.MontoAprobado;
            Context.Prestamos.Update(d);
            Context.SaveChanges();
            string html = "";
            html += "<br/>Estimado: <b>" + d.Persona.Grado + " " + d.Persona.Apellido + ", " + d.Persona.Nombres + "</b><br/><br/>";
            html += "Nos complace comunicarle que la gestion de Descuentos Fue Realizada Correctamente de acuerdo a los siguientes terminos:<br/><br/>";
            html += "<b>Entidad Crediticia:</b> " + d.Entidad.Nombre + "<br/>";
            html += "<b>Importe Acordado:</b> " + d.MontoAprobado.ToString() + "<br/>";
            html += "<b>Cuotas Acordadas:</b> " + d.CuotasAprobadas.ToString() + "<br/>";
            html += "<b>Valor Cuota Acordado:</b> " + d.MontoCuota.ToString() + "<br/><br/>";
            html += "Ante Cualquier duda Por Favor Comunicarse con su ULH a la brevedad.<br/><br/>";
            html += "Sin Otro Particular Saludo a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(d.Persona.Email, "Gestion de Descuento Completada Exitosamente", html, "");
            return RedirectToAction("Index", "Prestamos");
        }
        [ValidarPermisos]
        public ActionResult _VerDatosPersona(int id)
        {
            Personas persona = Context.Prestamos.FirstOrDefault(x => x.Id == id).Persona;
            return PartialView(persona);
        }
        [ValidarPermisos]
        public IActionResult _Anula(int id)
        {
            var prestamo = Context.Prestamos.Find(id);
            return PartialView(prestamo);
        }

        [ValidarPermisos]
        [HttpPost]
        public IActionResult _Anula(Prestamos Prestamo)
        {
            var persona = _common.TraePersona();
            var prestamo = Context.Prestamos.Find(Prestamo.Id);
            var estado = Context.EstadosPrestamos.Find(13);
            prestamo.EstadoActual = estado;
            prestamo.Anulado = DateTime.Now;
            prestamo.AprobadorULH = persona;
            prestamo.FechaAprobado = null;
            prestamo.Anulado = DateTime.Today;
            prestamo.MotivoRechazo = Prestamo.MotivoRechazo;
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud De Prestamo Anulada");
            string html = "";
            html += "Estimado: <b>" + prestamo.Persona.Grado + " " + prestamo.Persona.Apellido + ", " + prestamo.Persona.Nombres + "</b><br/><br/>";
            html += "Lamentamos Comunicarle Que La Solicitud de Prestamo Ha Sido Denegada por la Entidad</b><br/><br/>";
            html += "<b>Motivo Del Rechazo:</b> " + prestamo.MotivoRechazo + ".<br/><br/>";
            html += "Por Favor Comunicarse ante cualquier consulta con dicha Entidad.<br/><br/>";
            html += "Sin Otro Particular Saludo a Ud. Muy Atentamente<br/>";
            common.EnviarMail(prestamo.Persona.Email, "Solicitud De Prestamo Anulada", html, "");
            return RedirectToAction(nameof(Index));
        }
    }
}