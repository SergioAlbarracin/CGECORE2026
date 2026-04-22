using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System.IO;
using System;
using System.Collections.Generic;
using OfficeOpenXml;
using System.Drawing;
using Microsoft.AspNetCore.Identity;
using QRCoder;
using MicPersonas20.Services;
using PDFtoImage;

namespace MicPersonas20.Controllers
{
    public class PrestamosEntidadController : BaseController
    {
        CreditosService servicio = new CreditosService();
        public PrestamosEntidadController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var persona = Context.Personas.FirstOrDefault(x=>x.DNI==Convert.ToInt32(User.Identity.Name));
            if (persona.Perfil.Estado!=null)
            {
                ViewBag.Estados = Context.EstadosPrestamos.Where(x => x.Id==persona.Perfil.Estado.Id).Select(g => new SelectListItem() { Text = "Ver Solo " + g.Nombre, Value = g.Id.ToString() });
            }
            else
            {
                ViewBag.Estados = Context.EstadosPrestamos.Where(x => x.Id > 3).Select(g => new SelectListItem() { Text = "Ver Solo " + g.Nombre, Value = g.Id.ToString() }).Union(new List<SelectListItem> { new SelectListItem() { Text = "Ver Toddos", Value = "0" } });
            }
            return View();
        }
        [ValidarPermisos]
        public IActionResult PrestamosEntidadDataTable(int EstadoId)
        {
            var personas = _common.TraePersona();
            var prestamos = Context.Prestamos.Where(x => x.ConvenioOriginal==null && (x.EstadoActual.Id != 14 && (x.Entidad.Id == personas.Entidad.Id)) && (x.EstadoActual.Id==EstadoId || EstadoId==0) && x.EstadoActual.Id>3 && (x.Anulado==null || personas.Entidad.Id==15 || personas.Entidad.Id==169 || x.AprobadorEntidad!=null)).OrderBy(x => x.Persona.Apellido).ThenBy(x=>x.Persona.Nombres).Select(x => new PrestamosEntidadDTO { CodigoEntidad = x.Entidad.CodigoCGE, MontoCuota = x.MontoCuota, EstadoId = x.EstadoActual.Id, Estado = x.EstadoActual.Nombre + " " + (x.MotivoRechazo ?? "")+ " "+(x.Anulado==null?"":"Anulado el "+Convert.ToDateTime(x.Anulado).ToString("dd/MM/yyyy")), FechaHora = x.FechaHora, NombreEntidad = x.Entidad.Nombre, Id = x.Id, MontoTotal = x.MontoAprobado, Saldo = x.Saldo, TipoPrestamo = x.Tipo.Nombre,Apellido=x.Persona.Apellido,DNI=x.Persona.DNI.ToString(),MontoSolicitado=x.MontoDeseado,Grado=x.Persona.GradoAbreviatura,Nombres=x.Persona.Nombres,NumeroConvenioEntidad=x.NumeroConvenioEntidad,SoloConsulta=personas.Perfil.Estado==null?false:true,LegajoEntidad=x.LegajoEntidad==null?false:true,LegajoIntegrado=x.LegajoIntegrado,EntidadId=x.Entidad.Id });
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
        public IActionResult _LegajoEntidad(int Id)
        {
            var prestamo = Context.Prestamos.Find(Id);
            @ViewBag.Resumen = "data:application/pdf;base64," + Convert.ToBase64String(prestamo.LegajoEntidad);
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _DescargaLegajoEntidad(int Id)
        {
            var prestamo = Context.Prestamos.Find(Id);
            return File(prestamo.LegajoEntidad, "application/pdf","LegajoEntidad"+prestamo.Persona.DNI.ToString()+".PDF");
        }
        [ValidarPermisos]
        public IActionResult _DescargaLegajoPersona(int Id)
        {
            var prestamo = Context.Prestamos.Find(Id);
            string parametros = "&prestamoid=" + prestamo.Token;
            return File(common.Reporting("cre_legajo", parametros, "PDF", Context), "application/pdf", "LegajoPersona" + prestamo.Persona.DNI.ToString()+".PDF");
        }

        [ValidarPermisos]
        public IActionResult _ApruebaEntidad(int id)
        {
            var prestamo = Context.Prestamos.Find(id);
            var opciones = Context.OpcionesPrestamos.Where(x => x.Prestamo.Id == id).OrderBy(x => x.ImportePrestado).ThenBy(x => x.CantidadCuotas).ToList();
            OpcionesPrestamos opcion = new OpcionesPrestamos();
            opcion.Prestamo = prestamo;
            for (int x= opciones.Count(); x<10;x++)
            {
                opciones.Add(opcion);
            }
            ViewBag.Baja = 0;
            ViewBag.BajaTexto = "Personal Activo" ;
            if (prestamo.Persona.Baja != null)
            {
                if (Context.Personas.Count(x => x.DNI == prestamo.Persona.DNI && x.Baja == null) == 0)
                {
                    ViewBag.Baja = 1;
                    ViewBag.BajaTexto = "Personal de Baja el: " + Convert.ToDateTime(prestamo.Persona.Baja).ToString("dd/MM/yyyy");
                }
            }
            if (prestamo.Persona.SituacionEspecial == true)
            {
                ViewBag.Baja = 1;
                ViewBag.BajaTexto = "Personal Figura en el Sistema Con Condicion de Situacion Especial - Por Lo Tanto No Podra Realizar Descuentos!!!";
            }
            if (prestamo.Persona.QuiebraHasta>DateTime.Now)
            {
                ViewBag.Baja = 1;
                ViewBag.BajaTexto = "Personal Figura en el Sistema Con Condicion de Quiebra - Por Lo Tanto No Podra Realizar Descuentos!!!";
            }
            ViewBag.PrestamoId = id;
            ViewBag.TipoPrestamoId = prestamo.Tipo.Id;
            ViewBag.TipoPrestamoNombre = prestamo.Tipo.Nombre;
            ViewBag.Tipos = Context.TiposDescuentos.Where(x=>x.Id!=prestamo.Tipo.Id).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return View(opciones);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _ApruebaEntidad(List<OpcionesPrestamos> opciones,int PrestamoId,int TipoPrestamoId)
        {
            var persona = Context.Personas.FirstOrDefault(x=>x.DNI==Convert.ToInt32(User.Identity.Name));
            var aprobador = Context.Personas.FirstOrDefault(x => x.DNI == persona.DNI);
            var prestamo = Context.Prestamos.Find(PrestamoId);
            var estado = Context.EstadosPrestamos.Find(5);
            var opcionesanteriores = Context.OpcionesPrestamos.Where(x => x.Prestamo.Id == PrestamoId);
            if (TipoPrestamoId!=prestamo.Tipo.Id)
            {
                prestamo.Tipo = Context.TiposDescuentos.Find(TipoPrestamoId);
                Context.Prestamos.Update(prestamo);
            }
            Context.OpcionesPrestamos.RemoveRange(opcionesanteriores);
            Context.SaveChanges();
            int renglon = 0;
            foreach (var opcion in opciones)
            {
                if (opcion.ImportePrestado>0 && opcion.ImporteCuota>0 && opcion.CantidadCuotas>0)
                {
                    decimal precancelar = Context.PrestamosPrecancelados.Where(x => x.Prestamo.Id == prestamo.Id && x.Precancelar == true).Sum(z => z.ValorCuota);
                    if (prestamo.MontoDisponible+precancelar<opcion.ImporteCuota)
                    {
                        ModelState.AddModelError("opciones["+renglon.ToString()+"].ImporteCuota", "La Cuota Supera Al Maximo Mensual Autorizado por ULH");
                        return View(opciones);
                    }
                    opcion.Prestamo = prestamo;
                    Context.OpcionesPrestamos.Add(opcion);
                }
                var cuotasocial = Context.Prestamos.FirstOrDefault(x => x.ConvenioOriginal.Id == prestamo.Id);
                var d = prestamo;
                if (opcion.ImporteCuotaSocial>0 && cuotasocial==null)
                {
                    Prestamos prestamocuotasocial = new Prestamos();
                    prestamocuotasocial.AprobadorEntidad = d.AprobadorEntidad;
                    prestamocuotasocial.AprobadorULH = d.AprobadorULH;
                    prestamocuotasocial.ConvenioOriginal = d;
                    prestamocuotasocial.CuotasAprobadas = 0;
                    prestamocuotasocial.cuotasDescontadas = 0;
                    prestamocuotasocial.DescuentosdeLey = d.DescuentosdeLey;
                    prestamocuotasocial.Disponible = d.Disponible;
                    prestamocuotasocial.DNIConFoto = d.DNIConFoto;
                    prestamocuotasocial.DNIFrente = d.DNIFrente;
                    prestamocuotasocial.DNIReverso = d.DNIReverso;
                    prestamocuotasocial.Entidad = d.Entidad;
                    prestamocuotasocial.EstadoActual = d.EstadoActual;
                    prestamocuotasocial.FechaAprobado = d.FechaAprobado;
                    prestamocuotasocial.FechaAprobadoEntidad = d.FechaAprobadoEntidad;
                    prestamocuotasocial.FechaHora = d.FechaHora;
                    prestamocuotasocial.MontoAprobado = 0;
                    prestamocuotasocial.MontoCuota = opcion.ImporteCuotaSocial;
                    prestamocuotasocial.MontoDisponible = d.MontoDisponible;
                    prestamocuotasocial.Persona = d.Persona;
                    prestamocuotasocial.ReciboHaberes = d.ReciboHaberes;
                    prestamocuotasocial.RetribucionBrutaMensual = d.RetribucionBrutaMensual;
                    prestamocuotasocial.RetribucionMensual = d.RetribucionMensual;
                    prestamocuotasocial.Tipo = Context.TiposDescuentos.Find(2);
                    prestamocuotasocial.ULH = d.ULH;
                    Context.Prestamos.Add(prestamocuotasocial);
                    Context.SaveChanges();
                    var QRHash = common.Encrypt(prestamocuotasocial.Id.ToString() + DateTime.Now.ToString(), "MIC");
                    var stream = new MemoryStream();
                    QRCodeGenerator qrGenerator = new QRCodeGenerator();
                    QRCodeData qrCodeData = qrGenerator.CreateQrCode(QRHash, QRCodeGenerator.ECCLevel.Q);
                    QRCode qrCode = new QRCode(qrCodeData);
                    Bitmap qrCodeImage = qrCode.GetGraphic(20);
                    qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                    prestamocuotasocial.QR = stream.ToArray();
                    prestamocuotasocial.Token = QRHash;
                    Context.Prestamos.Update(prestamocuotasocial);
                }
                renglon++;
            }
            Context.SaveChanges();
            prestamo.EstadoActual = estado;
            prestamo.AprobadorEntidad = aprobador;
            prestamo.FechaAprobadoEntidad = DateTime.Now;
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud De Prestamo Aprobada por la Entidad: "+prestamo.Entidad.Nombre+" - Legajo Generado");
            string html = "";
            html += "<br/>Estimado: <b>" + prestamo.Persona.Grado + " " + prestamo.Persona.Apellido + ", " + prestamo.Persona.Nombres + "</b><br/><br/>";
            html += "Nos da agrado Comunicarle Que La Solicitud de Prestamo Ha Sido Aprobada por la Entidad: <b>"+prestamo.Entidad.Nombre+ "</b><br/><br/>";
            html += "Debera Seleccionar la opcion crediticia que se ajuste a sus necesidades o comunicarse telefonicamente con el telefono de dicha Entidad: <b>" + prestamo.Entidad.Telefono+ "</b><br/><br/>";
            html += "Sin Otro Particular Saludo a Ud. Muy Atentamente<br/>";
            common.EnviarMail(prestamo.Persona.Email, "Solicitud De Prestamo Aprobada Por Entidad", html, "");
            return RedirectToAction(nameof(Index));
        }
        [ValidarPermisos]
        public IActionResult _Anula(int id)
        {
            var prestamo = Context.Prestamos.Find(id);
            return PartialView(prestamo);
        }
        [ValidarPermisos]
        public IActionResult _AnulaReserva(int id)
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
            prestamo.Anulado = DateTime.Now;
            prestamo.AprobadorEntidad = persona;
            prestamo.FechaAprobadoEntidad = null;
            prestamo.MotivoRechazo = Prestamo.MotivoRechazo;
            AddPageAlerts(PageAlertType.Success, "Solicitud De Prestamo Denegada Por Entidad: " + prestamo.Entidad.Nombre + " - Solicitud Anulada");
            string html = "";
            html += "<br/>Estimado: <b>" + prestamo.Persona.Grado + " " + prestamo.Persona.Apellido + ", " + prestamo.Persona.Nombres + "<br/>";
            if (prestamo.EstadoActual.Id <= 5)
            {
                var estado = Context.EstadosPrestamos.Find(10);
                prestamo.EstadoActual = estado;
                html += "Lamentamos Comunicarle Que La Solicitud de Prestamo Ha Sido Denegada por la Entidad: <b>" + prestamo.Entidad.Nombre + "</b><br/>";
                html += "<b>Motivo De Anulacion:</b> " + prestamo.MotivoRechazo + ".<br/><br/>";
                html += "Ante Cualquier duda por favor comunicarse con dicha Entidad a la brevedad al telefono: <b>" + prestamo.Entidad.Telefono + "</b><br/><br/>";
                html += "Sin Otro Particular Saludo a Ud. Muy Atentamente<br/>";
                common.EnviarMail(prestamo.Persona.Email, "Solicitud De Prestamo Denegada Por Entidad", html, "");
            }
            else
            {
                var estado = Context.EstadosPrestamos.Find(13);
                prestamo.EstadoActual = estado;
                html += "Le Informamos que el prestamo correspondiente a la Entidad: <b>" + prestamo.Entidad.Nombre + "</b> a sido anulado<br/><br/>";
                html += "<b>Motivo De Anulacion:</b> " + prestamo.MotivoRechazo + ".<br/><br/>";
                html += "Ante Cualquier duda por favor comunicarse con dicha Entidad a la brevedad al telefono: <b>" + prestamo.Entidad.Telefono + "</b><br/><br/>";
                html += "Sin Otro Particular Saludo a Ud. Muy Atentamente<br/>";
                common.EnviarMail(prestamo.Persona.Email, "Prestamo Anulado Por Entidad", html, "");
                if (prestamo.Entidad.Email!=null)
                {
                    common.EnviarMail(prestamo.Entidad.Email, "Prestamo Anulado Por Entidad", html, "");
                }
            }
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _AnulaReserva(Prestamos Prestamo)
        {
            var persona = _common.TraePersona();
            var prestamo = Context.Prestamos.Find(Prestamo.Id);
            prestamo.FechaReserva = DateTime.Now;
            prestamo.AprobadorEntidad = persona;
            prestamo.FechaAprobadoEntidad = null;
            prestamo.MotivoRechazo = Prestamo.MotivoRechazo;
            AddPageAlerts(PageAlertType.Success, "Solicitud De Prestamo Denegada Por Entidad: " + prestamo.Entidad.Nombre + " - Solicitud Anulada");
            string html = "";
            html += "<br/>Estimado: <b>" + prestamo.Persona.Grado + " " + prestamo.Persona.Apellido + ", " + prestamo.Persona.Nombres + "<br/>";
            if (prestamo.EstadoActual.Id <= 5)
            {
                var estado = Context.EstadosPrestamos.Find(17);
                prestamo.EstadoActual = estado;
                html += "Lamentamos Comunicarle Que La Solicitud de Prestamo Ha Sido Denegada por la Entidad: <b>" + prestamo.Entidad.Nombre + "</b><br/>";
                html += "<b>Motivo De Anulacion:</b> " + prestamo.MotivoRechazo + ".<br/><br/>";
                html += "Ante Cualquier duda por favor comunicarse con dicha Entidad a la brevedad al telefono: <b>" + prestamo.Entidad.Telefono + "</b><br/><br/>";
                html += "Sin Otro Particular Saludo a Ud. Muy Atentamente<br/>";
                common.EnviarMail(prestamo.Persona.Email, "Solicitud De Prestamo Denegada Por Entidad", html, "");
            }
            else
            {
                var estado = Context.EstadosPrestamos.Find(17);
                prestamo.EstadoActual = estado;
                html += "Le Informamos que el prestamo correspondiente a la Entidad: <b>" + prestamo.Entidad.Nombre + "</b> a sido anulado<br/><br/>";
                html += "<b>Motivo De Anulacion:</b> " + prestamo.MotivoRechazo + ".<br/><br/>";
                html += "Ante Cualquier duda por favor comunicarse con dicha Entidad a la brevedad al telefono: <b>" + prestamo.Entidad.Telefono + "</b><br/><br/>";
                html += "Sin Otro Particular Saludo a Ud. Muy Atentamente<br/>";
                common.EnviarMail(prestamo.Persona.Email, "Prestamo Anulado Por Entidad", html, "");
            }
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [ValidarPermisos]
        public IActionResult _CambiaCondiciones(int id)
        {
            var prestamo = Context.Prestamos.Find(id);
            prestamo.EstadoActual = Context.EstadosPrestamos.Find(4);
            var opciones = Context.OpcionesPrestamos.Where(x => x.Prestamo.Id == id);
            Context.OpcionesPrestamos.RemoveRange(opciones);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Ya Puede Cambiar las Opciones Crediticias!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult _EnviaFondos(int id)
        {
            var prestamo = Context.Prestamos.Find(id);
            var precancelaciones = Context.PrestamosPrecancelados.Where(x => x.Prestamo.Id == id);
            foreach(var precancelacion in precancelaciones)
            {
                if (precancelacion.Precancelar==true && precancelacion.PrestamoCancela.Anulado==null)
                {
                    AddPageAlerts(PageAlertType.Error, "El Prestamo Seleccionado Aun No Tiene Precancelado el Siguiente Convenio: "+precancelacion.Prestamo.Entidad.Nombre+", Convenio: "+precancelacion.Prestamo.NumeroConvenioEntidad+"!!!");
                    return RedirectToAction("index");
                }
            }
            var cuotasocial = Context.Prestamos.FirstOrDefault(x => x.ConvenioOriginal.Id == id);
            ViewBag.CuotaSocial = true;
            if (cuotasocial==null)
            {
                ViewBag.CuotaSocial = false;
            }
            if (prestamo.Persona.Baja!=null)
            {
                if (Context.Personas.Count(x=>x.DNI==prestamo.Persona.DNI && x.Baja==null)==0)
                {
                    AddPageAlerts(PageAlertType.Error, "La Persona Se Encuentra En El Sistema Con Fecha De Baja Consulte Antes de Transferir los Fondos!!!");
                    return RedirectToAction("index");
                }
            }
            if (prestamo.Persona.SituacionEspecial == true)
            {
                AddPageAlerts(PageAlertType.Error, "Personal Figura en el Sistema Con Condicion de Situacion Especial - Por Lo Tanto No Podra Realizar Descuentos!!!");
                return RedirectToAction("index");
            }
            if (prestamo.Persona.QuiebraHasta>DateTime.Now)
            {
                AddPageAlerts(PageAlertType.Error, "Personal Figura en el Sistema Con Condicion de Quiebra - Por Lo Tanto No Podra Realizar Descuentos!!!");
                return RedirectToAction("index");
            }
            ViewBag.Tipos = Context.TiposDescuentos.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(prestamo);
        }
        [ValidarPermisos]
        public ActionResult _VerDatosPersona(int id)
        {
            Personas persona = Context.Prestamos.FirstOrDefault(x => x.Id == id).Persona;
            ViewBag.PermiteVer = _common.TraePersona().Perfil.Id == 52 ? true : false;
            return PartialView( persona);
        }

        [ValidarPermisos]
        [HttpPost]
        public IActionResult _EnviaFondos(Prestamos prestamo, IFormFile Comprobante)
        {
            var d = Context.Prestamos.Find(prestamo.Id);
            if (Comprobante != null)
            {
                if (!(Comprobante.FileName.ToUpper().Contains(".JP") || Comprobante.FileName.ToUpper().Contains(".PNG") || Comprobante.FileName.ToUpper().Contains(".PDF") || Comprobante.FileName.ToUpper().Contains(".TI")))
                {
                    AddPageAlerts(PageAlertType.Error, "El Comprobante debe Ser Un Archivo de Imagen JPEG, PNG o TIFF!!!");
                    return RedirectToAction(nameof(Index));
                }
                var memoryStream = new MemoryStream();
                Comprobante.CopyTo(memoryStream);
                if (Comprobante.FileName.ToUpper().Contains(".PDF"))
                {
                    var imagen=PDFtoImage.Conversion.ToImage(Convert.ToBase64String(memoryStream.ToArray()));
                    d.ComprobanteTransferencia = imagen.Encode(SkiaSharp.SKEncodedImageFormat.Jpeg,quality:300).ToArray();
                }
                else
                {
                    d.ComprobanteTransferencia = memoryStream.ToArray();
                }
                d.ComprobanteTransferencia = common.imageaByte(common.resizeImage(common.ByteaImage(d.ComprobanteTransferencia), new Size(300, 300)));
            }
            else
            {
                AddPageAlerts(PageAlertType.Error, "Para Confirmar el Envio de Fondos debe Adjuntar el Comprobante Correspondiente!!!");
                return RedirectToAction(nameof(Index));
            }
            if (prestamo.FechaTransferido==null)
            {
                AddPageAlerts(PageAlertType.Error, "Para Confirmar el Envio de Fondos debe Ingresar la Fecha de Pago!!!");
                return RedirectToAction(nameof(Index));
            }
            var estado = Context.EstadosPrestamos.Find(6);
            d.EstadoActual = estado;
            d.ObservacionesTransferencia = prestamo.ObservacionesTransferencia;
            d.Saldo = d.MontoCuota * d.CuotasAprobadas;
            d.NumeroConvenioEntidad = prestamo.NumeroConvenioEntidad;
            d.FechaTransferido = prestamo.FechaTransferido;
            d.NumeroConvenioEntidadCuotaSocial = prestamo.NumeroConvenioEntidadCuotaSocial;
            d.Tipo = Context.TiposDescuentos.Find(prestamo.Tipo.Id);
            Context.Prestamos.Update(d);
            Context.SaveChanges();
            var e = Context.Prestamos.FirstOrDefault(x => x.ConvenioOriginal.Id == d.Id);
            if (e!=null)
            {
                e.EstadoActual = estado;
                e.NumeroConvenioEntidad = prestamo.NumeroConvenioEntidadCuotaSocial;
                Context.Prestamos.Update(e);
                Context.SaveChanges();
            }
            AddPageAlerts(PageAlertType.Success, "Confirmacion de Transferencia de Fondos Generada Exitosamente!");
            string html = "";
            html += "<br/>Estimado: <b>" + d.Persona.Grado + " " + d.Persona.Apellido + ", " + d.Persona.Nombres + "</b><br/><br/>";
            html += "Nos Agrada Comunicarle que los fondos han sido transferidos con exito a su Cuenta Bancaria por la Entidad: <b>" + d.Entidad.Nombre+ "</b><br/>";
            html += "Por Favor ante cualquier Consulta Comunicarse con dicha Entidad al telefono: <b>" + d.Entidad.Telefono+ "</b><br/><br/>";
            html += "<b>Entidad Crediticia:</b> " + d.Entidad.Nombre + "<br/>";
            html += "<b>Importe Acordado:</b> " + d.MontoAprobado.ToString() + "<br/>";
            html += "<b>Cuotas Acordadas:</b> " + d.CuotasAprobadas.ToString() + "<br/>";
            html += "<b>Valor Cuota Acordado:</b> " + d.MontoCuota.ToString() + "<br/>";
            if (e != null)
            {
                html += "<b>Valor Cuota Social:</b> " + e.MontoCuota.ToString() + "<br/>";
            }
            html += "<br/><b>Observaciones:</b><br/>";
            html += d.ObservacionesTransferencia + "<br/><br/>";
            html += "De esta manera el proximo periodo de liquidacion comenzara el descuento en su recibo de haberes del importe de la cuota pactada.<br/><br/>";
            html += "Se adjunta Comprobante Digitalizado de Transferencia de Fondos.<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            html += "<img src=https://haberes20.cge.mil.ar/Prestamos/_DescargaLegajo?Token=" + d.Token + ">";
            common.EnviarMail(d.Persona.Email, "Montos Transferidos a Su Cuenta Exitosamente de Parte de Entidad", html, "");
            html = "<br/>Estimado Encargado de ULH: <b>" + d.Persona.Unidad.ULH.Nombre+ "</b><br/><br/>";
            html += "Nos Agrada Comunicarle que los fondos han sido transferidos con exito de acuerdo al siguiente detalle:<br/><br/>";
            html += "<b>Persona:</b> " + d.Persona.Apellido.Trim() + ", " + d.Persona.Nombres.Trim() + " DNI: " + d.Persona.DNI.ToString() + "<br/>";
            html += "<b>Entidad Crediticia:</b> " + d.Entidad.Nombre + "<br/>";
            html += "<b>Importe Acordado:</b> " + d.MontoAprobado.ToString() + "<br/>";
            html += "<b>Cuotas Acordadas:</b> " + d.CuotasAprobadas.ToString() + "<br/>";
            html += "<b>Valor Cuota Acordado:</b> " + d.MontoCuota.ToString() + "<br/>";
            if (e != null)
            {
                html += "<b>Valor Cuota Social:</b> " + e.MontoCuota.ToString() + "<br/>";
            }
            html += "<br/><b>Observaciones:</b><br/>";
            html += d.ObservacionesTransferencia + "<br/><br/><br/>";
            html += "Se adjunta Comprobante Digitalizado de Transferencia de Fondos.<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            html += "<img src=https://haberes20.cge.mil.ar/Prestamos/_DescargaLegajo?Token="+d.Token+">";
            common.EnviarMail(d.ULH.eMail, "Prestamo Conformado: "+ d.Persona.Apellido.Trim() + ", " + d.Persona.Nombres.Trim()+" - Entidad: "+d.Entidad.Nombre, html, "");
            return RedirectToAction(nameof(Index));
        }
        [ValidarPermisos]
        public ActionResult _ImportaDesdeExcel(int id)
        {
            ImportaExcelDTO importa = new ImportaExcelDTO();
            importa.Id = id;
            return PartialView(importa);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _ImportaDesdeExcel(ImportaExcelDTO importa, IFormFile excel)
        {
            var prestamo = Context.Prestamos.Find(importa.Id);
            if (importa.BorraRenglonesExistentes==true)
            {
                var prestamos = Context.OpcionesPrestamos.Where(x => x.Prestamo.Id == importa.Id);
                Context.RemoveRange(prestamos);
                Context.SaveChanges();
            }
            var memoryStream = new MemoryStream();
            excel.CopyTo(memoryStream);
            List<ViaticosRenglones> lista = new List<ViaticosRenglones>();
            using (var package = new ExcelPackage(memoryStream))
            {
                int cantidad = 0;
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    if (Convert.ToDecimal(workSheet.Cells[renglon, 3].Value) <= prestamo.MontoDisponible)
                    {
                        OpcionesPrestamos opcion = new OpcionesPrestamos();
                        opcion.Prestamo = prestamo;
                        opcion.CantidadCuotas = Convert.ToInt32(workSheet.Cells[renglon, 2].Value);
                        opcion.ImporteCuota = Convert.ToDecimal(workSheet.Cells[renglon, 3].Value);
                        opcion.ImportePrestado = Convert.ToDecimal(workSheet.Cells[renglon, 1].Value);
                        opcion.ImporteCuotaSocial = Convert.ToDecimal(workSheet.Cells[renglon, 4].Value);
                        Context.OpcionesPrestamos.Add(opcion);
                        cantidad = cantidad+1;
                    }
                }
                Context.SaveChanges();
                if (cantidad>0)
                {
                    AddPageAlerts(PageAlertType.Success, cantidad.ToString() + " Opciones Crediticias Importadas Correctamente!!!");
                }
                else
                {
                    AddPageAlerts(PageAlertType.Error, "Ninguna Opcion Resulta Correcta!!!");
                }
                return RedirectToAction("_ApruebaEntidad", "PrestamosEntidad",new { Id = prestamo.Id });
            }
        }
        [ValidarPermisos]
        public IActionResult _DescargaPlantilla()
        {
            return File("/Plantillas/PlantillaOpcionesCrediticias.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaOpcionesCrediticias.xlsx");
        }
        [ValidarPermisos]
        public IActionResult _AnulaFondos(int Id)
        {
            var prestamo = Context.Prestamos.Find(Id);
            prestamo.ComprobanteTransferencia=null;
            var estado = Context.EstadosPrestamos.Find(11);
            prestamo.EstadoActual = estado;
            AddPageAlerts(PageAlertType.Success, "Envio de Fondos Anulado Exitosamente!!!");
            string html = "";
            html += "<br/>Estimado: <b>" + prestamo.Persona.Grado + " " + prestamo.Persona.Apellido + ", " + prestamo.Persona.Nombres + "<br/>";
                html += "Le Informamos que La Transferencia de Fondos por la Entidad: <b>" + prestamo.Entidad.Nombre + "</b><br/>";
                html += "<b>Ha Sido Anulada</b><br/><br/>";
                html += "En Breve Recibira Otra Comunicacion de Esta Entidad. Ante Cualquier duda por favor comunicarse con dicha Entidad a la brevedad al telefono: <b>" + prestamo.Entidad.Telefono + "</b><br/><br/>";
                html += "Sin Otro Particular Saludo a Ud. Muy Atentamente<br/>";
                common.EnviarMail(prestamo.Persona.Email, "Envio de Fondos Anulados Por Entidad", html, "");
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [ValidarPermisos]
        public IActionResult _InstructivoEntidades(int Id)
        {
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _InstructivoEntidadesComplementario(int Id)
        {
            return PartialView();
        }
        public IActionResult _InstructivoEntidadesPrecancelaciones(int Id)
        {
            return PartialView();
        }
        [ValidarPermisos]
        public ActionResult _EnviaSolicitudAprobacion(int id)
        {
            var prestamo = Context.Prestamos.FirstOrDefault(x => x.Id == id);
            return PartialView(prestamo);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _EnviaSolicitudAprobacion(Prestamos prestamo)
        {
            var Prestamo = Context.Prestamos.Find(prestamo.Id);
            EnviaPrestamoDTO envio = new EnviaPrestamoDTO();
            envio.Id = Prestamo.Id;
            envio.Nombres = Prestamo.Persona.Nombres;
            envio.Apellido = Prestamo.Persona.Apellido;
            if (Prestamo.MontoAprobado==0)
            {
                var opcion = Context.OpcionesPrestamos.FirstOrDefault(x => x.Prestamo.Id == Prestamo.Id);
                Prestamo.MontoAprobado = opcion.ImportePrestado;
                Prestamo.MontoCuota = opcion.ImporteCuota;
                Prestamo.CuotasAprobadas = opcion.CantidadCuotas;
                Context.Prestamos.Update(Prestamo);
                Context.SaveChanges();
            }
            envio.Cantidadcuotas = Prestamo.CuotasAprobadas;
            envio.Capital = Prestamo.MontoAprobado;
            envio.DNI = Prestamo.Persona.DNI;
            envio.eMail = Prestamo.Persona.Email;
            envio.FechaNacimiento = Prestamo.Persona.FechaNacimiento;
            envio.FechaSolicitado = Prestamo.FechaHora;
            envio.Password = Prestamo.Persona.Password;
            envio.Telefono = Prestamo.Persona.Telefono;
            envio.ValorCuota = Prestamo.MontoCuota;
            envio.Celular = Prestamo.Persona.Celular;
            envio.CBU = Prestamo.Persona.CBU;
            if (Prestamo.EstadoActual.Id<5)
            {
                envio.EstadoId = 1;

            }
            else if (Prestamo.EstadoActual.Id==5)
            {
                envio.EstadoId = 6;
            }
            else if (Prestamo.EstadoActual.Id==11)
            {
                envio.EstadoId = 2;
            }
            else
            {
                envio.EstadoId = 4;
            }    
            envio.Foto = Prestamo.Persona.Foto;
            envio.FotoDNIAnverso = Prestamo.DNIFrente;
            envio.FotoDNIReverso = Prestamo.DNIReverso;
            envio.FotoSosteniendoDNI = Prestamo.DNIConFoto;
            envio.NOU = prestamo.Persona.NOU;
            if (Prestamo.Persona.Categoria.Escalafon.Id==15)
            {
                envio.TipoPersonaId = 3;
            }
            else if (Prestamo.Persona.Categoria.Escalafon.Militar==true)
            {
                envio.TipoPersonaId = 1;
            }
            else
            {
                envio.TipoPersonaId = 2;
            }
            envio.UAT = "hsTN0rFSCh65vTg2Qm8MscZcxEPqfy3c";
            var ApiIntranetEA = new ApiIntranetEA();
            envio=ApiIntranetEA.EnviaPrestamoeMutual(envio);
            if (envio.Status==200)
            {
                string html = "";
                html += "<br/>Estimado: <b>" + Prestamo.Persona.Grado + " " + Prestamo.Persona.Apellido + ", " + Prestamo.Persona.Nombres + "</b><br/><br/>";
                html += "Nos da agrado Comunicarle Que La Solicitud de Prestamo Ha Sido Aprobada por la Entidad: <b>" + Prestamo.Entidad.Nombre + "</b><br/><br/>";
                html += "Debera Firmar La Conformidad del Mismo Mediante la app AMMA en el siguiente link: https://play.google.com/store/apps/details?id=ar.com.amma&hl=es_AR&gl=US <br/><br/>";
                html += "Sin Otro Particular Saludo a Ud. Muy Atentamente<br/>";
                common.EnviarMail(Prestamo.Persona.Email, "Solicitud De Firma de Conformidad de Prestamo Aprobada Por Entidad", html, "");
                AddPageAlerts(PageAlertType.Success, "Solicitud Enviada Correctamente!!!");
            }
            else
            {
                string html = "";
                html += "<br/>Estimado: <b>" + Prestamo.Persona.Grado + " " + Prestamo.Persona.Apellido + ", " + Prestamo.Persona.Nombres + "</b><br/><br/>";
                html += "Nos da agrado Comunicarle Que La Solicitud de Prestamo Ha Sido Aprobada por la Entidad: <b>" + Prestamo.Entidad.Nombre + "</b><br/><br/>";
                html += "Debera Firmar La Conformidad del Mismo Mediante la app AMMA en el siguiente link: https://play.google.com/store/apps/details?id=ar.com.amma&hl=es_AR&gl=US <br/><br/>";
                html += "Sin Otro Particular Saludo a Ud. Muy Atentamente<br/>";
                common.EnviarMail(Prestamo.Persona.Email, "Solicitud De Firma de Conformidad de Prestamo Aprobada Por Entidad", html, "");
                AddPageAlerts(PageAlertType.Warning, envio.Mensaje+" - Correo Reenviado!!! ");
            }
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult _CompletaComprobante(int id)
        {
            var prestamo = Context.Prestamos.Find(id);
            var precancelaciones = Context.PrestamosPrecancelados.Where(x => x.Prestamo.Id == id);
            ViewBag.Tipos = Context.TiposDescuentos.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(prestamo);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _CompletaComprobante(Prestamos prestamo, IFormFile Comprobante)
        {
            var d = Context.Prestamos.Find(prestamo.Id);
            if (Comprobante != null)
            {
                if (!(Comprobante.FileName.ToUpper().Contains(".JP") || Comprobante.FileName.ToUpper().Contains(".PNG") || Comprobante.FileName.ToUpper().Contains(".TI")))
                {
                    AddPageAlerts(PageAlertType.Error, "El Comprobante debe Ser Un Archivo de Imagen JPEG, PNG o TIFF!!!");
                    return RedirectToAction(nameof(Index));
                }
                var memoryStream = new MemoryStream();
                Comprobante.CopyTo(memoryStream);
                d.ComprobanteTransferencia = memoryStream.ToArray();
                d.ComprobanteTransferencia = common.imageaByte(common.resizeImage(common.ByteaImage(d.ComprobanteTransferencia), new Size(300, 300)));
            }
            d.ObservacionesTransferencia = prestamo.ObservacionesTransferencia;
            d.Saldo = d.MontoCuota * d.CuotasAprobadas;
            d.NumeroConvenioEntidad = prestamo.NumeroConvenioEntidad;
            d.FechaTransferido = prestamo.FechaTransferido;
            d.NumeroConvenioEntidadCuotaSocial = prestamo.NumeroConvenioEntidadCuotaSocial;
            Context.Prestamos.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Datos Actualizados Exitosamente!");
            return RedirectToAction(nameof(Index));
        }
    }
}