using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System;
using System.Drawing;
using Microsoft.AspNetCore.Identity;
using System.Text.Encodings.Web;
using DAL.Security;
using System.IO;
using System.Collections.Generic;

namespace MicPersonas20.Controllers
{
    public class UtilidadesUsuariosController : BaseController
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        public UtilidadesUsuariosController(MicPersonas20Context context, SignInManager<User> signInManager, UserManager<User> userManager, IHttpContextAccessor httpContextAccessor) : base(context, signInManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var persona = _common.TraePersona();
            ViewBag.Reducido = 0;
            if (persona.Perfil.Id == 57)
            {
                ViewBag.Reducido = 1;
            }
            ViewBag.Crear = 0;
            if (persona.Entidad.Id== 169 || persona.Entidad.Id==15 || persona.Entidad.Id == 626 || persona.Entidad.Id== 51)
            {
                ViewBag.Crear = 1;
            }
            return View();
        }
        [ValidarPermisos]
        public IActionResult UtilidadesUsuariosDataTable(string DNI)
        {
            if (DNI == null)
            {
                DNI = "999999999";
            }
            int tokenprestamo = 0;
            var ultimoprestamo = Context.Prestamos.OrderByDescending(z => z.Id).FirstOrDefault(z => z.Persona.DNI == Convert.ToInt32(DNI) && (z.Entidad.Id == 15 || z.Entidad.Id == 626 || z.Entidad.Id == 37 || z.Entidad.Id == 169) && z.Anulado == null);
            if (ultimoprestamo != null)
            {
                tokenprestamo = ultimoprestamo.TokenPersona;
            }
            var personas = Context.Personas.Where(x => x.DNI == Convert.ToInt64(DNI) && x.Baja == null && x.FechaAltaProvisoria == null).OrderByDescending(x => x.FechaHoraActualizacion).Select(x => new UsuariosDTO { Apellido = x.Apellido, GradoAbreviatura = x.Categoria.Abreviatura, CodigoUnidad = x.Unidad.Codigo, DNI = x.DNI.ToString(), eMail = x.Email, Id = x.Id, Nombres = x.Nombres, TokenPersona = x.Token, TokenUltimoPrestamo = tokenprestamo });
            return DataTable(personas);
        }
        [ValidarPermisos]
        public ActionResult _ConsultaDisponible(Int64 Id)
        {
            var persona = Context.Personas.Find(Id);
            Negocio negocio = new Negocio();
            var tabla = negocio.Disponible(persona.LegajoId, persona.DNI, Context);
            ViewBag.MontoAutorizado30 = tabla.CuotaMaximoa30;
            ViewBag.MontoAutorizado40 = tabla.CuotaMaximoa40;
            ViewBag.RetribucionBruta = tabla.RetribucionBruta;
            ViewBag.RetribucionMensual = tabla.RetribucionMensual;
            ViewBag.DescuentosLey = tabla.DescuentosLey;
            ViewBag.Descuentos = tabla.ConceptosAfectaddos30;
            ViewBag.PermiteAgregar = true;
            PrestamosCargaDTO prestamo = new PrestamosCargaDTO();

            ViewBag.Entidades = Context.Entidades.Where(x => x.Id == 15 || x.Id == 37 || x.Id == 626 || x.Id == 169 || x.Id==51 || (x.Id == 180 && _common.TraePersona().DNI == 26841876)).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            List<PrestamosPrecanceladosDTO> precancelaciones = new List<PrestamosPrecanceladosDTO>();
            foreach (var renglon in tabla.Descuentos)
            {
                PrestamosPrecanceladosDTO prestamoprecancelado = new PrestamosPrecanceladosDTO();
                if (renglon.PrestamodId > 0)
                {
                    if (_common.TraePersona().DNI != 26841876 || renglon.Observaciones != "En Tramite")
                    {
                        var Prestamo = Context.Prestamos.Find(renglon.PrestamodId);
                        var entidad = Context.Entidades.Find(Prestamo.Entidad.Id);
                        prestamoprecancelado.Entidad = entidad.Nombre;
                        prestamoprecancelado.PrestamoId = Prestamo.Id;
                        prestamoprecancelado.ValorCuota = renglon.ValorCuota;
                        prestamoprecancelado.NumeroConvenio = renglon.NumeroConvenio;
                        if ((entidad.Id == 15 || entidad.Id == 37 || entidad.Id == 626 || entidad.Id == 169) && _common.TraePersona().DNI == 26841876)
                        {
                            prestamoprecancelado.Precancelar = true;
                        }
                        else
                        {
                            prestamoprecancelado.Precancelar = false;
                        }
                        precancelaciones.Add(prestamoprecancelado);
                    }
                }
            }
            prestamo.Precancelaciones = precancelaciones;
            prestamo.PersonaId = Id;
            ViewBag.Precancelacion = false;
            ViewBag.Precancelacion = true;
            ViewBag.Cantidad = prestamo.Precancelaciones.Count();
            return PartialView(prestamo);
        }

        [HttpPost]
        [ValidarPermisos]
        public ActionResult _ConsultaDisponible(PrestamosCargaDTO prestamodto, IFormFile DNIFrente, IFormFile DNIReverso, IFormFile DNIConFoto)
        {
            return RedirectToAction(nameof(Index));
            if (prestamodto.Entidad == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar Una Entidad!!!");
                return RedirectToAction(nameof(Index));
            }

            if (prestamodto.Tipo == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar Un Tipo!!!");
                return RedirectToAction(nameof(Index));
            }

            if (prestamodto.MontoDeseado <= 0)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Ingresar Un Monto Deseado!!!");
                return RedirectToAction(nameof(Index));
            }
            Negocio negocio = new Negocio();
            var persona = Context.Personas.Find(prestamodto.PersonaId);
            var tabla = negocio.Disponible(persona.LegajoId, persona.DNI, Context, prestamodto.Entidad.Id);
            if (prestamodto.Precancelaciones != null)
            {
                foreach (var precancelacion in prestamodto.Precancelaciones)
                {
                    var prestamocancela = Context.Prestamos.Find(precancelacion.PrestamoId);
                    if (precancelacion.Precancelar == true)
                    {
                        if (prestamocancela.Entidad.PorcentajeDisponible == 40)
                        {
                            tabla.CuotaMaximoa40 = tabla.CuotaMaximoa40 + precancelacion.ValorCuota;
                        }
                        else
                        {
                            tabla.CuotaMaximoa30 = tabla.CuotaMaximoa30 + precancelacion.ValorCuota;
                        }
                    }
                }
            }
            Prestamos prestamo = new Prestamos();
            if (DNIFrente != null)
            {
                if (!(DNIFrente.FileName.ToUpper().Contains(".JP") || DNIFrente.FileName.ToUpper().Contains(".PNG") || DNIFrente.FileName.ToUpper().Contains(".TI")))
                {
                    AddPageAlerts(PageAlertType.Error, "El DNI de Frente debe Ser Un Archivo de Imagen JPEG, PNG o TIFF!!!");
                    return RedirectToAction(nameof(Index));
                }
                var memoryStream = new MemoryStream();
                DNIFrente.CopyTo(memoryStream);
                prestamo.DNIFrente = memoryStream.ToArray();
                prestamo.DNIFrente = common.imageaByte(common.resizeImage(common.ByteaImage(prestamo.DNIFrente), new Size(300, 300)));
            }
            if (DNIReverso != null)
            {
                if (!(DNIReverso.FileName.ToUpper().Contains(".JP") || DNIReverso.FileName.ToUpper().Contains(".PNG") || DNIReverso.FileName.ToUpper().Contains(".TI")))
                {
                    AddPageAlerts(PageAlertType.Error, "El DNI de Reverso debe Ser Un Archivo de Imagen JPEG, PNG o TIFF!!!");
                    return RedirectToAction(nameof(Index));
                }
                var memoryStream = new MemoryStream();
                DNIReverso.CopyTo(memoryStream);
                prestamo.DNIReverso = memoryStream.ToArray();
                prestamo.DNIReverso = common.imageaByte(common.resizeImage(common.ByteaImage(prestamo.DNIReverso), new Size(300, 300)));
            }
            if (DNIConFoto != null)
            {
                if (!(DNIConFoto.FileName.ToUpper().Contains(".JP") || DNIConFoto.FileName.ToUpper().Contains(".PNG") || DNIConFoto.FileName.ToUpper().Contains(".TI")))
                {
                    AddPageAlerts(PageAlertType.Error, "La Foto Con DNI debe Ser Un Archivo de Imagen JPEG, PNG o TIFF!!!");
                    return RedirectToAction(nameof(Index));
                }
                var memoryStream = new MemoryStream();
                DNIConFoto.CopyTo(memoryStream);
                prestamo.DNIConFoto = memoryStream.ToArray();
                prestamo.DNIConFoto = common.imageaByte(common.resizeImage(common.ByteaImage(prestamo.DNIConFoto), new Size(300, 300)));
            }
            var tipo = Context.TiposDescuentos.Find(prestamodto.Tipo.Id);
            prestamo.Tipo = tipo;
            var entidad = Context.Entidades.Find(prestamodto.Entidad.Id);
            prestamo.MontoDisponible30 = tabla.CuotaMaximoa30;
            prestamo.MontoDisponible40 = tabla.CuotaMaximoa40;
            prestamo.RetribucionBrutaMensual = tabla.RetribucionBruta;
            prestamo.RetribucionMensual = tabla.RetribucionMensual;
            prestamo.DescuentosdeLey = tabla.DescuentosLey;
            prestamo.MontoDeseado = prestamodto.MontoDeseado;
            if (entidad.PorcentajeDisponible == 30)
            {
                prestamo.MontoDisponible = prestamo.MontoDisponible30;
            }
            else
            {
                prestamo.MontoDisponible = prestamo.MontoDisponible40;
            }
            if (persona.Categoria.Escalafon.Id == 15)
            {
                prestamo.FechaBajaEstimada = persona.FechaNacimiento.AddYears(28);
            }
            prestamo.Entidad = entidad;
            prestamo.LegajoId = persona.LegajoId;
            prestamo.FechaHora = DateTime.Now;
            var personas = Context.Personas.OrderBy(x => x.Baja).FirstOrDefault(x => x.DNI == persona.DNI && x.FechaAltaProvisoria == null);
            prestamo.Persona = personas;
            prestamo.ULH = personas.Unidad.ULH;
            var recibo = Context.LiquidacionesPersonas.OrderByDescending(x => x.Liquidacion.Periodo).ThenByDescending(x => x.Liquidacion.Id).FirstOrDefault(x => x.Persona.Id == personas.Id && x.Liquidacion.Tipo.Principal == true && x.Liquidacion.FechaEmisionRecibo != null);
            var liquidacion = Context.LiquidacionesPersonas.OrderByDescending(x => x.Id).FirstOrDefault(x => x.Persona.Id == personas.Id && x.Liquidacion.FechaEmisionRecibo != null && x.Liquidacion.Tipo.Id == 1);
            string parametros = "&personaid=" + liquidacion.Persona.Id;
            parametros += "&id=" + liquidacion.Id.ToString();
            parametros += "&periodoinicial=0";
            parametros += "&periodofinal=0";
            parametros += "&completo=0";
            parametros += "&Provisorio=0";
            prestamo.ReciboHaberes = common.Reporting("RecibosHaberesPersonaULh", parametros, "IMAGE", Context);
            var estado = Context.EstadosPrestamos.Find(3);
            if (prestamo.DNIConFoto == null || prestamo.MontoDeseado == 0 || prestamo.DNIFrente == null || prestamo.DNIReverso == null)
            {
                estado = Context.EstadosPrestamos.Find(1);
                AddPageAlerts(PageAlertType.Warning, "Solicitud De Prestamo Actualizada Correctamente! - Aun Faltan datos para Completar Antes de Poder Enviarla a la ULH!!!");
            }
            else
            {
                AddPageAlerts(PageAlertType.Success, "Solicitud De Prestamo Actualizada Correctamente! - Recuerde Enviarla a la ULH Con el Boton Verde de Envio");
            }
            prestamo.EstadoActual = estado;
            Context.Prestamos.Add(prestamo);
            Context.SaveChanges();
            var QRHash = common.Encrypt(prestamo.Id.ToString() + DateTime.Now.ToString(), "MIC");
            prestamo.QR = common.TraeQR(QRHash);
            prestamo.Token = QRHash;
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            foreach (var renglon in tabla.Descuentos)
            {
                PrestamosCertificado rengloncertificado = new PrestamosCertificado();
                if (renglon.PrestamodId > 0)
                {
                    rengloncertificado.Prestamo = Context.Prestamos.Find(renglon.PrestamodId);
                }
                rengloncertificado.Cabecera = prestamo;
                rengloncertificado.NumeroConvenio = renglon.NumeroConvenio;
                rengloncertificado.Observaciones = renglon.Observaciones;
                rengloncertificado.ValorCuota = renglon.ValorCuota;
                if (rengloncertificado.Prestamo == null)
                {
                    Context.PrestamosCertificados.Add(rengloncertificado);
                }
                else
                {
                    if (prestamo.Entidad.PorcentajeDisponible == rengloncertificado.Prestamo.Entidad.PorcentajeDisponible)
                    {
                        if (renglon.Observaciones != "Tramite")
                        {
                            Context.PrestamosCertificados.Add(rengloncertificado);
                        }
                    }
                }
            }
            Context.SaveChanges();
            if (prestamodto.Precancelaciones != null)
            {
                foreach (var precancelacion in prestamodto.Precancelaciones)
                {
                    PrestamosPrecancelados precancelado = new PrestamosPrecancelados();
                    var prestamocancela = Context.Prestamos.Find(precancelacion.PrestamoId);
                    precancelado.NumeroConvenio = precancelacion.NumeroConvenio;
                    precancelado.Precancelar = precancelacion.Precancelar;
                    precancelado.Prestamo = prestamo;
                    precancelado.PrestamoCancela = prestamocancela;
                    precancelado.ValorCuota = precancelacion.ValorCuota;
                    Context.PrestamosPrecancelados.Add(precancelado);
                }
                Context.SaveChanges();
            }
            return RedirectToAction("Index", "UtilidadesUsuarios");
        }
        [ValidarPermisos]
        public ActionResult _Edit(long id)
        {
            var usuario = Context.Personas.Find(id);
            return PartialView(usuario);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Edit(Personas usuario)
        {
            var persona = _common.TraePersona();
            var d = Context.Personas.Find(usuario.Id);
            d.Email = usuario.Email;
            d.Celular = usuario.Celular;
            d.Telefono = usuario.Telefono;
            d.UsuarioActualizador = persona;
            if (d.Celular != persona.Celular)
            {
                d.InicioMateo = null;
            }
            d.Whatsapp = common.Right(common.sin_simbolos(d.Celular), 7);
            Context.Personas.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Actualizacion Correcta!!!");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _TraeUltimoRecibo(int id)
        {
            var liquidacion = Context.LiquidacionesPersonas.OrderByDescending(x => x.Id).FirstOrDefault(x => x.Persona.Id == id && x.Liquidacion.FechaEmisionRecibo != null && x.Liquidacion.Tipo.Id == 1);
            var recibo = new ReciboHaberes();
            string parametros = "&personaid=" + liquidacion.Persona.Id;
            parametros += "&id=" + liquidacion.Id.ToString();
            parametros += "&periodoinicial=0";
            parametros += "&periodofinal=0";
            parametros += "&completo=0";
            parametros += "&Provisorio=0";
            recibo.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("RecibosHaberesPersonaULh", parametros, "PDF", Context));
            return PartialView(recibo);
        }
        [ValidarPermisos]
        public IActionResult _DescargaReciboCelular(int Id)
        {
            var liquidacion = Context.LiquidacionesPersonas.OrderByDescending(x => x.Id).FirstOrDefault(x => x.Persona.Id == Id && x.Liquidacion.FechaEmisionRecibo != null && x.Liquidacion.Tipo.Id == 1);
            var recibo = new ReciboHaberes();
            string parametros = "&personaid=" + liquidacion.Persona.Id;
            parametros += "&id=" + liquidacion.Id.ToString();
            parametros += "&periodoinicial=0";
            parametros += "&periodofinal=0";
            parametros += "&completo=0";
            parametros += "&Provisorio=0";
            return File(common.Reporting("RecibosHaberesPersonaULh", parametros, "PDF", Context), "application/pdf", liquidacion.Persona.Apellido.Trim() + ", " + liquidacion.Persona.Nombres + ".pdf");
        }
        [ValidarPermisos]
        public async Task<ActionResult> _BlanqueaClave(long id)
        {
            var persona = Context.Personas.Find(id);
            var user = await _userManager.FindByEmailAsync(persona.DNI.ToString());
            if (user == null)
            {
                UsuariosService serviciousuario = new UsuariosService();
                Usuarios usuario = serviciousuario.TraeUsuario(Convert.ToInt32(persona.DNI));
                var newuser = new User() { UserName = persona.DNI.ToString(), Email = persona.DNI.ToString() };
                var result1 = await _userManager.CreateAsync(newuser, "sinclave2020");
                usuario.EnMicPersonas20 = true;
                serviciousuario.UpdateEstado(usuario);
                user = await _userManager.FindByEmailAsync(persona.DNI.ToString());
            }
            var code = await _userManager.GeneratePasswordResetTokenAsync(user);

            var request = _httpContextAccessor.HttpContext.Request;

            var callbackUrl = string.Concat(
                request.Scheme,
                "://",
                request.Host.ToUriComponent(),
                "/Identity/Account/ResetPassword?",
                "&code=",
                Uri.EscapeDataString(code));

            string sHTML = $"Para Poder Recuperar Su Contraseña <a href = '{HtmlEncoder.Default.Encode(callbackUrl)}'> Haga Click Aqui</a>.";
            sHTML = sHTML + "</br></br><b> Recuerde Ingresar una Password de al menos 8 caracteres, al menos una mayuscula, al menos una minuscula y al menos un numero</b> ";
            common.EnviarMail(persona.Email, "Ejercito Argentino - Contaduria General - Haberes 2.0 - Recuperacion de Contraseña", sHTML, "");
            AddPageAlerts(PageAlertType.Success, "Se Ha enviado un Mail de Recuperacion de Contrasena a la casilla: " + persona.Email);
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _TraeUltimoLegajo(int id)
        {
            var recibo = new ReciboHaberes();
            var prestamo = Context.Prestamos.OrderByDescending(x => x.Id).FirstOrDefault(x => x.Persona.Id == id);
            string parametros = "&prestamoid=" + prestamo.Token;
            if (prestamo.Entidad.Id == 15 && prestamo.Persona.Categoria.Soldado == true)
            {
                parametros += "&ActualizaGrado=1";
            }
            recibo.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("cre_legajo", parametros, "PDF", Context));
            return PartialView(recibo);
        }
        [ValidarPermisos]
        public IActionResult _ReclamaAutorizacion(int id)
        {
            var recibo = new ReciboHaberes();
            var prestamo = Context.Prestamos.OrderByDescending(x => x.Id).FirstOrDefault(x => x.Persona.Id == id && x.EstadoActual.Id==3 && x.Token!=null);
            if (prestamo==null)
            {
                AddPageAlerts(PageAlertType.Error, "Persona Sin Prestamos a Autorizar!!!");
                return RedirectToAction("Index");
            }
            var datos = Context.DatosBNA.FirstOrDefault();
            var ulh = prestamo.Persona.Unidad.ULH;
            string parametros = "&prestamoid=" + prestamo.Token;
            parametros = parametros + "&ActualizaGrado=0";
            prestamo.LegajoElectronico = common.Reporting("cre_legajo", parametros, "PDF", Context);
            prestamo.FechaHoraSolicitaAutorizacionULH = DateTime.Now;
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
            if (prestamo.Persona.Unidad.ULH.Whatsapp1 != null)
            {
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp1, datos.LineaWP, datos.TokenWP, texto, null, pdfurl, "", "legajo.pdf");
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp1, datos.LineaWP, datos.TokenWP, "Click Aqui Para Autorizar: https://haberes20.cge.mil.ar/api/mentidades/aprueba?token=" + prestamo.Token, null, null, "", null);
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp1, datos.LineaWP, datos.TokenWP, "Click Aqui Para Rechazar por Fotos y/o Monto Solicitado Incorrectos: https://haberes20.cge.mil.ar/api/mentidades/rechaza?token=" + prestamo.Token, null, null, "", null);
            }
            if (prestamo.Persona.Unidad.ULH.Whatsapp2 != null)
            {
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp2, datos.LineaWP, datos.TokenWP, texto, null, pdfurl, "", "legajo.pdf");
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp2, datos.LineaWP, datos.TokenWP, "Click Aqui Para Autorizar: https://haberes20.cge.mil.ar/api/mentidades/aprueba?token=" + prestamo.TokenAutorizacionJSAF, null, null, "", null);
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp2, datos.LineaWP, datos.TokenWP, "Click Aqui Para Rechazar por Fotos y/o Monto Solicitado Incorrectos: https://haberes20.cge.mil.ar/api/mentidades/rechaza?token=" + prestamo.TokenAutorizacionJSAF, null, null, "", null);
            }
            AddPageAlerts(PageAlertType.Success, "Reclamo Enviado Correctamente!!!");
            return RedirectToAction("Index");
        }

        [ValidarPermisos]
        public IActionResult _AutorizaPrestamo(int id)
        {
            var prestamo = Context.Prestamos.FirstOrDefault(x => (x.Entidad.Id == 15 || x.Entidad.Id == 626 || x.Entidad.Id == 169 || x.Entidad.Id == 3 || x.Entidad.Id == 1 || x.Entidad.Id == 180 || x.Entidad.Id == 37) && x.Persona.Id == id && x.EstadoActual.Id == 3 && x.ULH.Codigo != "U2317");
            if (prestamo != null)
            {
                if (prestamo.Persona.Unidad.ULH.Excluida == true)
                {
                    AddPageAlerts(PageAlertType.Error, "ULH Excluida!!!");
                    return RedirectToAction("Index");
                }
                prestamo.EstadoActual = Context.EstadosPrestamos.Find(4);
                prestamo.LegajoId = Convert.ToInt32(_common.TraePersona().Id);
                var aprobador = Context.Prestamos.OrderByDescending(x => x.FechaAprobado).FirstOrDefault(x => x.Persona.Unidad.ULH.Id == prestamo.Persona.Unidad.ULH.Id && x.AprobadorULH != null);
                if (aprobador != null)
                {
                    prestamo.AprobadorULH = aprobador.AprobadorULH;
                    prestamo.FechaAprobado = DateTime.Now;
                    prestamo.ObservacionesTransferencia = ".";
                }
                Context.Prestamos.Update(prestamo);
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Success, "Prestamo Autorizado Correctamente!!!");
            }
            else
            {
                AddPageAlerts(PageAlertType.Error, "No Hay Prestamos en Condiciones de Ser Aprobados!!!");
            }
            return RedirectToAction("Index");
        }

        [ValidarPermisos]
        public IActionResult _AnulaUltimoPrestamo(int id)
        {
            var prestamo = Context.Prestamos.FirstOrDefault(x => (x.Entidad.Id == 15 || x.Entidad.Id == 626 || x.Entidad.Id == 169 || x.Entidad.Id == 3 || x.Entidad.Id == 1 || x.Entidad.Id == 180 || x.Entidad.Id == 37) && x.Tipo.Id != 2 && x.Persona.Id == id && x.EstadoActual.Id == 3 && x.ULH.Codigo != "U2317");
            if (prestamo != null)
            {
                prestamo.EstadoActual = Context.EstadosPrestamos.Find(4);
                prestamo.Anulado = DateTime.Now;
                Context.Prestamos.Update(prestamo);
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Success, "Prestamo Anulado Correctamente!!!");
            }
            else
            {
                AddPageAlerts(PageAlertType.Error, "No Hay Prestamos en Condiciones de Ser Anulado!!!");
            }
            return RedirectToAction("Index");
        }

        [ValidarPermisos]
        public IActionResult _AnulaCuotasSociales(int id)
        {
            var persona = Context.Personas.Find(id);
            var prestamo = Context.Prestamos.FirstOrDefault(x => (x.Entidad.Id == 15 || x.Entidad.Id == 169 || x.Entidad.Id == 626 || x.Entidad.Id == 37) && x.Persona.DNI == persona.DNI && x.Tipo.Id == 2 && x.Anulado == null);
            if (prestamo != null)
            {
                prestamo.EstadoActual = Context.EstadosPrestamos.Find(12);
                prestamo.Anulado = DateTime.Now;
                Context.Prestamos.Update(prestamo);
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Success, "Cuota Social Anulada Correctamente!!!");
            }
            else
            {
                AddPageAlerts(PageAlertType.Error, "No Hay Cuotas Sociales en Condiciones de Ser Anuladas!!!");
            }
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _ConsultaScoring(Int64 id)
        {
            var persona = Context.Personas.Find(id);
            Negocio negocio = new Negocio();
            var tabla = negocio.Disponible(persona.LegajoId, persona.DNI, Context);
            MDatosScoringDTOConsulta renglon = new MDatosScoringDTOConsulta();
            if (persona.Foto == null)
            {
                renglon.Foto = "data:image/gif;base64," + Convert.ToBase64String(new MemoryStream(System.IO.File.ReadAllBytes("wwwroot/images/sinfoto.jpg")).ToArray());
            }
            else
            {
                renglon.Foto = "data:image/gif;base64," + Convert.ToBase64String(persona.Foto);
            }
            renglon.Apellido = persona.Apellido;
            renglon.DNI = Convert.ToInt32(persona.DNI);
            renglon.Nombres = persona.Nombres;
            renglon.Disponible = tabla.CuotaMaximoa30;
            renglon.Baja = persona.Baja == null ? "Persona Activa" : "Persona de Baja";
            renglon.OtrosPrestamos = tabla.ConceptosAfectaddos30;
            renglon.Quiebra = (persona.QuiebraHasta==null||persona.QuiebraHasta<DateTime.Now)?false:true;
            renglon.SituacionEspecial = persona.SituacionEspecial;
            renglon.Embargos = tabla.OtrosConceptosAfectaddos;
            renglon.Telefono = persona.Telefono;
            renglon.Mail = persona.Email;
            renglon.Puntaje = 10;
            if (renglon.SituacionEspecial == true)
            {
                renglon.Puntaje = 0;
            }
            if (renglon.OtrosPrestamos > 0)
            {
                renglon.Puntaje = renglon.Puntaje - 1;
            }
            if (renglon.Embargos > 0)
            {
                renglon.Puntaje = renglon.Puntaje - 2;
            }
            if (renglon.Quiebra == true)
            {
                renglon.Puntaje = 0;
            }
            if (renglon.Disponible < 0)
            {
                renglon.Puntaje = 3;
            }
            if (renglon.Baja == "Persona de Baja")
            {
                renglon.Puntaje = 0;
            }
            return PartialView(renglon);
        }
        [ValidarPermisos]
        public IActionResult _AutorizaOpcionCrediticia(int id)
        {
            var prestamo = Context.Prestamos.FirstOrDefault(x => (x.Entidad.Id == 15 || x.Entidad.Id == 626 || x.Entidad.Id == 169 || x.Entidad.Id == 3 || x.Entidad.Id == 1 || x.Entidad.Id == 180 || x.Entidad.Id == 37) && x.Persona.Id == id && x.EstadoActual.Id == 5);
            if (prestamo != null)
            {
                var opcion = Context.OpcionesPrestamos.FirstOrDefault(x => x.Prestamo.Id == prestamo.Id);
                if (opcion == null)
                {
                    if (prestamo.MontoCuota == 0)
                    {
                        AddPageAlerts(PageAlertType.Error, "No Hay Prestamos en Condiciones de Ser Aprobados!!!");
                        return RedirectToAction("Index");
                    }
                    prestamo.CuotasAprobadas = prestamo.CuotasDeseadas;
                    prestamo.MontoAprobado = prestamo.MontoDeseado;
                }
                else
                {
                    prestamo.CuotasAprobadas = opcion.CantidadCuotas;
                    prestamo.MontoAprobado = opcion.ImportePrestado;
                    prestamo.MontoCuota = opcion.ImporteCuota;
                }
                prestamo.EstadoActual = Context.EstadosPrestamos.Find(11);
                prestamo.LegajoId = Convert.ToInt32(_common.TraePersona().Id);
                Context.Prestamos.Update(prestamo);
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Success, "Opcion Crediticia Autorizada Correctamente!!!");
            }
            else
            {
                AddPageAlerts(PageAlertType.Error, "No Hay Prestamos en Condiciones de Ser Aprobados!!!");
            }
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _SacaPrecancelacion(int id)
        {
            var prestamo = Context.Prestamos.OrderByDescending(x => x.Id).FirstOrDefault(x => (x.Entidad.Id == 15 || x.Entidad.Id == 626 || x.Entidad.Id == 169 || x.Entidad.Id == 37) && x.Persona.Id == id);
            if (prestamo != null)
            {
                var precancelacion = Context.PrestamosPrecancelados.Where(x => x.Prestamo.Id == prestamo.Id);
                if (precancelacion.Count() == 0)
                {
                    AddPageAlerts(PageAlertType.Error, "No Hay Prestamos en Condiciones de Limpiar Precancelaciones!!!");
                    return RedirectToAction("Index");
                }
                else
                {
                    foreach (var precan in precancelacion)
                    {
                        precan.Precancelar = false;
                        Context.PrestamosPrecancelados.Update(precan);
                    }
                    Context.SaveChanges();
                }
                AddPageAlerts(PageAlertType.Success, "Precancelaciones Limpiadas Correctamente!!!");
            }
            else
            {
                AddPageAlerts(PageAlertType.Error, "No Hay Prestamos en Condiciones de Ser Precancelados!!!");
            }
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _CambiaSeguridad(Int64 id)
        {
            var persona = Context.Personas.Find(id);
            if (persona != null)
            {
                if (persona.TipoLogin.Id == 1)
                {
                    persona.TipoLogin = Context.TiposLogin.Find(2);
                    AddPageAlerts(PageAlertType.Success, "Autenticacion CGE Habilitada!!!");
                }
                else
                {
                    persona.TipoLogin = Context.TiposLogin.Find(1);
                    AddPageAlerts(PageAlertType.Success, "Autenticacion EMGE Habilitada!!!");
                }
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            else
            {
                AddPageAlerts(PageAlertType.Error, "Persona Inexistente!!!");
            }
            return RedirectToAction("Index");
        }

        [ValidarPermisos]
        public IActionResult _TraeTipos(int EntidadId)
        {
            var tipos = Context.EntidadesTiposDescuentos.Where(x => x.Entidad.Id == EntidadId).OrderBy(x => x.Tipo.Nombre).ToList();
            ViewBag.Tipos = tipos.Select(g => new SelectListItem() { Text = g.Tipo.Nombre, Value = g.Tipo.Id.ToString() });
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _Recalcula(int id)
        {
            var d = Context.Prestamos.OrderByDescending(x => x.Id).FirstOrDefault(x => (x.Entidad.Id == 15 || x.Entidad.Id == 626 || x.Entidad.Id == 169 || x.Entidad.Id == 3 || x.Entidad.Id == 1 || x.Entidad.Id == 37) && x.Persona.Id == id && x.Tipo.Id != 2);
            if (d != null)
            {
                var entidad = Context.Entidades.Find(d.Entidad.Id);
                if (entidad.PorcentajeDisponible == 30)
                {
                    d.MontoDisponible = d.MontoDisponible30;
                }
                else
                {
                    d.MontoDisponible = d.MontoDisponible40;
                }
                string parametros = "";
                var recibo = Context.LiquidacionesPersonas.OrderByDescending(x => x.Liquidacion.Periodo).ThenByDescending(x => x.Liquidacion.Id).FirstOrDefault(x => x.Persona.DNI == d.Persona.DNI && x.Liquidacion.Tipo.Principal == true && x.Liquidacion.FechaEmisionRecibo != null);
                parametros = "&personaid=" + recibo.Persona.Id;
                parametros += "&id=" + recibo.Id.ToString();
                parametros += "&periodoinicial=0";
                parametros += "&periodofinal=0";
                parametros += "&completo=0";
                d.ReciboHaberes = common.Reporting("RecibosHaberesPersonaULH", parametros, "IMAGE", Context);
                Negocio negocio = new Negocio();
                var tabla = negocio.Disponible(d.Persona.LegajoId, d.Persona.DNI, Context, d.Entidad.Id, d.Id);
                d.MontoDisponible30 = tabla.CuotaMaximoa30;
                d.MontoDisponible40 = tabla.CuotaMaximoa40;
                d.RetribucionBrutaMensual = tabla.RetribucionBruta;
                d.RetribucionMensual = tabla.RetribucionMensual;
                d.DescuentosdeLey = tabla.DescuentosLey;
                if (entidad.PorcentajeDisponible == 30)
                {
                    d.MontoDisponible = d.MontoDisponible30;
                }
                else
                {
                    d.MontoDisponible = d.MontoDisponible40;
                }
                Context.Prestamos.Update(d);
                AddPageAlerts(PageAlertType.Success, "Prestamo Actualizada Correctamente!");
                Context.SaveChanges();
                var descuentos = Context.PrestamosCertificados.Where(x => x.Cabecera.Id == d.Id);
                Context.PrestamosCertificados.RemoveRange(descuentos);
                Context.SaveChanges();
                if (tabla.Descuentos != null)
                {
                    foreach (var renglon in tabla.Descuentos)
                    {
                        PrestamosCertificado rengloncertificado = new PrestamosCertificado();
                        if (renglon.PrestamodId > 0)
                        {
                            rengloncertificado.Prestamo = Context.Prestamos.Find(renglon.PrestamodId);
                        }
                        rengloncertificado.Cabecera = d;
                        rengloncertificado.NumeroConvenio = renglon.NumeroConvenio;
                        rengloncertificado.Observaciones = renglon.Observaciones;
                        rengloncertificado.ValorCuota = renglon.ValorCuota;
                        if (rengloncertificado.Prestamo == null)
                        {
                            Context.PrestamosCertificados.Add(rengloncertificado);
                        }
                        else
                        {
                            if (d.Entidad.PorcentajeDisponible == rengloncertificado.Prestamo.Entidad.PorcentajeDisponible)
                            {
                                Context.PrestamosCertificados.Add(rengloncertificado);
                            }
                        }
                    }
                }
                Context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _TraeLegajoActualizado(int id)
        {
            var d = Context.Prestamos.OrderByDescending(x => x.Id).FirstOrDefault(x => x.Entidad.Id == 15 & x.Persona.Id == id);
            string parametros = "";
            var recibo = Context.LiquidacionesPersonas.OrderByDescending(x => x.Liquidacion.Periodo).ThenByDescending(x => x.Liquidacion.Id).FirstOrDefault(x => x.Persona.DNI == d.Persona.DNI && x.Liquidacion.Tipo.Principal == true && x.Liquidacion.FechaEmisionRecibo != null);
            parametros = "&personaid=" + recibo.Persona.Id;
            parametros += "&id=" + recibo.Id.ToString();
            parametros += "&periodoinicial=0";
            parametros += "&periodofinal=0";
            parametros += "&completo=0";
            if (d.Entidad.Id == 15 && d.Persona.Categoria.Soldado == true)
            {
                parametros += "&ActualizaGrado=1";
            }
            parametros += "&Provisorio=0";
            d.ReciboHaberes = common.Reporting("RecibosHaberesPersonaULH", parametros, "IMAGE", Context);
            Context.Prestamos.Update(d);
            Context.SaveChanges();
            var reciboreporte = new ReciboHaberes();
            parametros = "&prestamoid=" + d.Token;
            if (d.Entidad.Id == 15 && d.Persona.Categoria.Soldado == true)
            {
                parametros += "&ActualizaGrado=1";
            }
            reciboreporte.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("cre_legajo", parametros, "PDF", Context));
            return PartialView(reciboreporte);
        }
        [ValidarPermisos]
        public ActionResult _Create(Int64 Id)
        {
            var persona = Context.Personas.Find(Id);
            Negocio negocio = new Negocio();
            var tabla = negocio.Disponible(persona.LegajoId, persona.DNI, Context);
            ViewBag.MontoAutorizado30 = tabla.CuotaMaximoa30;
            ViewBag.MontoAutorizado40 = tabla.CuotaMaximoa40;
            ViewBag.RetribucionBruta = tabla.RetribucionBruta;
            ViewBag.RetribucionMensual = tabla.RetribucionMensual;
            ViewBag.DescuentosLey = tabla.DescuentosLey;
            ViewBag.Descuentos = tabla.ConceptosAfectaddos30;
            ViewBag.PermiteAgregar = true;
            PrestamosCargaDTO prestamo = new PrestamosCargaDTO();

            ViewBag.Entidades = Context.Entidades.Where(x => x.Id == 15 || x.Id == 626 || x.Id == 37 || x.Id==51 || x.Id == 169 || (x.Id == 180 && _common.TraePersona().DNI == 26841876)).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            List<PrestamosPrecanceladosDTO> precancelaciones = new List<PrestamosPrecanceladosDTO>();
            foreach (var renglon in tabla.Descuentos)
            {
                PrestamosPrecanceladosDTO prestamoprecancelado = new PrestamosPrecanceladosDTO();
                if (renglon.PrestamodId > 0)
                {
                    if (_common.TraePersona().DNI != 26841876 || renglon.Observaciones != "En Tramite")
                    {
                        var Prestamo = Context.Prestamos.Find(renglon.PrestamodId);
                        var entidad = Context.Entidades.Find(Prestamo.Entidad.Id);
                        prestamoprecancelado.Entidad = entidad.Nombre;
                        prestamoprecancelado.PrestamoId = Prestamo.Id;
                        prestamoprecancelado.ValorCuota = renglon.ValorCuota;
                        prestamoprecancelado.NumeroConvenio = renglon.NumeroConvenio;
                        if ((entidad.Id == 15 || entidad.Id == 626 || entidad.Id == 37 || entidad.Id == 169) && _common.TraePersona().DNI == 26841876)
                        {
                            prestamoprecancelado.Precancelar = true;
                        }
                        else
                        {
                            prestamoprecancelado.Precancelar = false;
                        }
                        precancelaciones.Add(prestamoprecancelado);
                    }
                }
            }
            prestamo.Precancelaciones = precancelaciones;
            prestamo.PersonaId = Id;
            ViewBag.Precancelacion = false;
            ViewBag.Precancelacion = true;
            ViewBag.Cantidad = prestamo.Precancelaciones.Count();
            return PartialView(prestamo);
        }

        [HttpPost]
        [ValidarPermisos]
        public ActionResult _Create(PrestamosCargaDTO prestamodto, IFormFile DNIFrente, IFormFile DNIReverso, IFormFile DNIConFoto)
        {
            if (prestamodto.Entidad == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar Una Entidad!!!");
                return RedirectToAction(nameof(Index));
            }

            if (prestamodto.Tipo == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar Un Tipo!!!");
                return RedirectToAction(nameof(Index));
            }

            if (prestamodto.MontoDeseado <= 0)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Ingresar Un Monto Deseado!!!");
                return RedirectToAction(nameof(Index));
            }
            Negocio negocio = new Negocio();
            var persona = Context.Personas.Find(prestamodto.PersonaId);
            var tabla = negocio.Disponible(persona.LegajoId, persona.DNI, Context, prestamodto.Entidad.Id);
            if (prestamodto.Precancelaciones != null)
            {
                foreach (var precancelacion in prestamodto.Precancelaciones)
                {
                    var prestamocancela = Context.Prestamos.Find(precancelacion.PrestamoId);
                    if (precancelacion.Precancelar == true)
                    {
                        if (prestamocancela.Entidad.PorcentajeDisponible == 40)
                        {
                            tabla.CuotaMaximoa40 = tabla.CuotaMaximoa40 + precancelacion.ValorCuota;
                        }
                        else
                        {
                            tabla.CuotaMaximoa30 = tabla.CuotaMaximoa30 + precancelacion.ValorCuota;
                        }
                    }
                }
            }
            Prestamos prestamo = new Prestamos();
            if (DNIFrente != null)
            {
                if (!(DNIFrente.FileName.ToUpper().Contains(".JP") || DNIFrente.FileName.ToUpper().Contains(".PNG") || DNIFrente.FileName.ToUpper().Contains(".TI")))
                {
                    AddPageAlerts(PageAlertType.Error, "El DNI de Frente debe Ser Un Archivo de Imagen JPEG, PNG o TIFF!!!");
                    return RedirectToAction(nameof(Index));
                }
                var memoryStream = new MemoryStream();
                DNIFrente.CopyTo(memoryStream);
                prestamo.DNIFrente = memoryStream.ToArray();
                prestamo.DNIFrente = common.imageaByte(common.resizeImage(common.ByteaImage(prestamo.DNIFrente), new Size(300, 300)));
            }
            if (DNIReverso != null)
            {
                if (!(DNIReverso.FileName.ToUpper().Contains(".JP") || DNIReverso.FileName.ToUpper().Contains(".PNG") || DNIReverso.FileName.ToUpper().Contains(".TI")))
                {
                    AddPageAlerts(PageAlertType.Error, "El DNI de Reverso debe Ser Un Archivo de Imagen JPEG, PNG o TIFF!!!");
                    return RedirectToAction(nameof(Index));
                }
                var memoryStream = new MemoryStream();
                DNIReverso.CopyTo(memoryStream);
                prestamo.DNIReverso = memoryStream.ToArray();
                prestamo.DNIReverso = common.imageaByte(common.resizeImage(common.ByteaImage(prestamo.DNIReverso), new Size(300, 300)));
            }
            if (DNIConFoto != null)
            {
                if (!(DNIConFoto.FileName.ToUpper().Contains(".JP") || DNIConFoto.FileName.ToUpper().Contains(".PNG") || DNIConFoto.FileName.ToUpper().Contains(".TI")))
                {
                    AddPageAlerts(PageAlertType.Error, "La Foto Con DNI debe Ser Un Archivo de Imagen JPEG, PNG o TIFF!!!");
                    return RedirectToAction(nameof(Index));
                }
                var memoryStream = new MemoryStream();
                DNIConFoto.CopyTo(memoryStream);
                prestamo.DNIConFoto = memoryStream.ToArray();
                prestamo.DNIConFoto = common.imageaByte(common.resizeImage(common.ByteaImage(prestamo.DNIConFoto), new Size(300, 300)));
            }
            var tipo = Context.TiposDescuentos.Find(prestamodto.Tipo.Id);
            prestamo.Tipo = tipo;
            var entidad = Context.Entidades.Find(prestamodto.Entidad.Id);
            prestamo.MontoDisponible30 = tabla.CuotaMaximoa30;
            prestamo.MontoDisponible40 = tabla.CuotaMaximoa40;
            prestamo.RetribucionBrutaMensual = tabla.RetribucionBruta;
            prestamo.RetribucionMensual = tabla.RetribucionMensual;
            prestamo.DescuentosdeLey = tabla.DescuentosLey;
            prestamo.MontoDeseado = prestamodto.MontoDeseado;
            if (entidad.PorcentajeDisponible == 30)
            {
                prestamo.MontoDisponible = prestamo.MontoDisponible30;
            }
            else
            {
                prestamo.MontoDisponible = prestamo.MontoDisponible40;
            }
            if (persona.Categoria.Escalafon.Id == 15)
            {
                prestamo.FechaBajaEstimada = persona.FechaNacimiento.AddYears(28);
            }
            prestamo.Entidad = entidad;
            prestamo.LegajoId = persona.LegajoId;
            prestamo.FechaHora = DateTime.Now;
            var personas = Context.Personas.OrderBy(x => x.Baja).FirstOrDefault(x => x.DNI == persona.DNI && x.FechaAltaProvisoria == null);
            prestamo.Persona = personas;
            prestamo.ULH = personas.Unidad.ULH;
            var recibo = Context.LiquidacionesPersonas.OrderByDescending(x => x.Liquidacion.Periodo).ThenByDescending(x => x.Liquidacion.Id).FirstOrDefault(x => x.Persona.Id == personas.Id && x.Liquidacion.Tipo.Principal == true && x.Liquidacion.FechaEmisionRecibo != null);
            var liquidacion = Context.LiquidacionesPersonas.OrderByDescending(x => x.Id).FirstOrDefault(x => x.Persona.Id == personas.Id && x.Liquidacion.FechaEmisionRecibo != null && x.Liquidacion.Tipo.Id == 1);
            string parametros = "&personaid=" + liquidacion.Persona.Id;
            parametros += "&id=" + liquidacion.Id.ToString();
            parametros += "&periodoinicial=0";
            parametros += "&periodofinal=0";
            parametros += "&completo=0";
            parametros += "&Provisorio=0";
            prestamo.ReciboHaberes = common.Reporting("RecibosHaberesPersonaULh", parametros, "IMAGE", Context);
            var estado = Context.EstadosPrestamos.Find(3);
            if (prestamo.DNIConFoto == null || prestamo.MontoDeseado == 0 || prestamo.DNIFrente == null || prestamo.DNIReverso == null)
            {
                estado = Context.EstadosPrestamos.Find(1);
                AddPageAlerts(PageAlertType.Warning, "Solicitud De Prestamo Actualizada Correctamente! - Aun Faltan datos para Completar Antes de Poder Enviarla a la ULH!!!");
            }
            else
            {
                AddPageAlerts(PageAlertType.Success, "Solicitud De Prestamo Actualizada Correctamente! - Recuerde Enviarla a la ULH Con el Boton Verde de Envio");
            }
            prestamo.EstadoActual = estado;
            Context.Prestamos.Add(prestamo);
            Context.SaveChanges();
            var QRHash = common.Encrypt(prestamo.Id.ToString() + DateTime.Now.ToString(), "MIC");
            prestamo.QR = common.TraeQR(QRHash);
            prestamo.Token = QRHash;
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            foreach (var renglon in tabla.Descuentos)
            {
                PrestamosCertificado rengloncertificado = new PrestamosCertificado();
                if (renglon.PrestamodId > 0)
                {
                    rengloncertificado.Prestamo = Context.Prestamos.Find(renglon.PrestamodId);
                }
                rengloncertificado.Cabecera = prestamo;
                rengloncertificado.NumeroConvenio = renglon.NumeroConvenio;
                rengloncertificado.Observaciones = renglon.Observaciones;
                rengloncertificado.ValorCuota = renglon.ValorCuota;
                if (rengloncertificado.Prestamo == null)
                {
                    Context.PrestamosCertificados.Add(rengloncertificado);
                }
                else
                {
                    if (prestamo.Entidad.PorcentajeDisponible == rengloncertificado.Prestamo.Entidad.PorcentajeDisponible)
                    {
                        if (renglon.Observaciones != "Tramite")
                        {
                            Context.PrestamosCertificados.Add(rengloncertificado);
                        }
                    }
                }
            }
            Context.SaveChanges();
            if (prestamodto.Precancelaciones != null)
            {
                foreach (var precancelacion in prestamodto.Precancelaciones)
                {
                    PrestamosPrecancelados precancelado = new PrestamosPrecancelados();
                    var prestamocancela = Context.Prestamos.Find(precancelacion.PrestamoId);
                    precancelado.NumeroConvenio = precancelacion.NumeroConvenio;
                    precancelado.Precancelar = precancelacion.Precancelar;
                    precancelado.Prestamo = prestamo;
                    precancelado.PrestamoCancela = prestamocancela;
                    precancelado.ValorCuota = precancelacion.ValorCuota;
                    Context.PrestamosPrecancelados.Add(precancelado);
                }
                Context.SaveChanges();
            }
            return RedirectToAction("Index", "UtilidadesUsuarios");
        }
    }
}