using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System.IO;
using System;
using QRCoder;
using System.Drawing;
using Microsoft.AspNetCore.Authorization;
using Commons.Identity.Services;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using System.Security.Policy;
using Microsoft.AspNetCore.Hosting;

namespace MicPersonas20.Controllers
{
    public class PrestamosController : BaseController
    {
        private IHostingEnvironment _envirom;
        CreditosService servicio = new CreditosService();
        public PrestamosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public async System.Threading.Tasks.Task<ActionResult> Index()
        {
            var persona = Context.Personas.FirstOrDefault(x=>x.DNI== _common.TraePersona().DNI && ( x.Baja==null || x.Baja>DateTime.Now) && x.NOU>0);
            ViewBag.Estados = Context.EstadosPrestamos.Select(g => new SelectListItem() { Text = "Ver Solo " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.Habilitado = true;
            if (persona== null)
            {
                AddPageAlerts(PageAlertType.Error, "Ud. Figura en el Sistema Con Situacion De Baja por lo tanto no puede solicitar un Prestamo!!!");
                ViewBag.Habilitado = false;
            }
            if (persona.Celular == null || persona.Telefono == null || persona.Email == null || persona.Foto == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Completar Tanto Sus Datos Personales como su Foto en la primer y tercer opcion del Menu de Esta Plataforma antes de solicitar un Prestamo!!!");
                ViewBag.Habilitado = false;
            }
            if (persona.SituacionEspecial==true)
            {
                AddPageAlerts(PageAlertType.Error, "Ud. Figura en el Sistema Con Condicion de Situacion Especial consulte su ULH ante cualquier duda. Debe Regularizar esta situacion antes de solicitar un Prestamo!!!");
                ViewBag.Habilitado = false;
            }
            if (persona.QuiebraHasta>DateTime.Now)
            {
                AddPageAlerts(PageAlertType.Error, "Ud. Figura en el Sistema Con Condicion de Quiebra consulte su ULH ante cualquier duda. Debe Regularizar esta situacion antes de solicitar un Prestamo!!!");
                ViewBag.Habilitado = false;
            }
            return View();
        }
        [ValidarPermisos]
        public IActionResult PrestamosDataTable(int EstadoId)
        {
            var persona = Context.Personas.Find(_common.TraePersona().Id);
            var prestamos = Context.Prestamos.Where(x =>x.Tipo!=null && x.Entidad.PorcentajeDisponible>0 && x.Persona.DNI==persona.DNI && x.Anulado==null && (x.EstadoActual.Id == EstadoId || EstadoId == 0)).OrderByDescending(x => x.FechaHora).Select(x => new PrestamosDTO { CodigoEntidad = x.Entidad.CodigoCGE, CuotasDescontadas = 0, CuotasRestantes = 0, CuotasTotales = x.CuotasAprobadas, MontoCuota = x.MontoCuota, EstadoId = x.EstadoActual.Id, Estado = x.EstadoActual.Nombre + " " + (x.MotivoRechazo ?? ""), FechaHora = x.FechaHora, NombreEntidad = x.Entidad.Nombre, Id = x.Id, MontoTotal = x.MontoAprobado, Saldo = x.Saldo, TipoPrestamo = x.Tipo.Nombre,App=(x.FirmaOlografica==null || x.ValidadoIA==true)?false:true });
            return DataTable(prestamos);
        }
        [ValidarPermisos]
        public IActionResult Resumen(int Id)
        {
            var datos = servicio.TraeCredito(Id);
            string parametros = "&leg_id=" + datos.LegajoId.ToString();
            parametros += "&ent_id=" + datos.EntidadId.ToString();
            parametros += "&convenio=" + datos.Numero.ToString();
            @ViewBag.Resumen = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("cre_detalle_prestamo", parametros, "PDF", Context));
            return PartialView();
        }

        [ValidarPermisos]
        public IActionResult _Instructivo(int Id)
        {
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _InstructivoPrecancelacion(int Id)
        {
            return PartialView();
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == _common.TraePersona().DNI && x.Baja == null && x.FechaAltaProvisoria == null);
            if (persona==null)
            {
                persona = Context.Personas.Find(common.TraeUsuario(User.Identity.Name, Context).Id);
            }
            Negocio negocio = new Negocio();
            var tabla = negocio.Disponible(persona.LegajoId,persona.DNI,Context);
            ViewBag.MontoAutorizado30 = tabla.CuotaMaximoa30;
            ViewBag.MontoAutorizado40 = tabla.CuotaMaximoa40;
            ViewBag.RetribucionBruta = tabla.RetribucionBruta;
            ViewBag.RetribucionMensual = tabla.RetribucionMensual;
            ViewBag.DescuentosLey = tabla.DescuentosLey;
            ViewBag.Descuentos = tabla.ConceptosAfectaddos30;
            ViewBag.PermiteAgregar = true;
            PrestamosCargaDTO prestamo = new PrestamosCargaDTO();

            if (tabla.CuotaMaximoa30 <= 0 && tabla.CuotaMaximoa40 <= 0)
            {
                ViewBag.PermiteAgregar = false;
                return PartialView(prestamo);
            }
            if (persona.Baja!=null)
            {
                ViewBag.Entidades = Context.Entidades.Where(x => x.Activa == true && x.PorcentajeDisponible == 40 && x.ActivaDisponible==true).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            }
            else
            {
                ViewBag.Entidades = Context.Entidades.Where(x => x.Activa == true && x.ActivaDisponible==true).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            }
            List<PrestamosPrecanceladosDTO> precancelaciones = new List<PrestamosPrecanceladosDTO>();
            foreach (var renglon in tabla.Descuentos)
            {
                PrestamosPrecanceladosDTO prestamoprecancelado = new PrestamosPrecanceladosDTO();
                if (renglon.PrestamodId>0)
                {
                    var Prestamo = Context.Prestamos.Find(renglon.PrestamodId);
                    var entidad = Context.Entidades.Find(Prestamo.Entidad.Id);
                    prestamoprecancelado.Entidad = entidad.Nombre;
                    prestamoprecancelado.PrestamoId = Prestamo.Id;
                    prestamoprecancelado.ValorCuota = renglon.ValorCuota;
                    prestamoprecancelado.NumeroConvenio = renglon.NumeroConvenio;
                    prestamoprecancelado.Precancelar = false;
                    precancelaciones.Add(prestamoprecancelado);
                }
            }
            prestamo.Precancelaciones = precancelaciones;
            ViewBag.Precancelacion = false;
            ViewBag.Precancelacion = true;
            ViewBag.Cantidad=prestamo.Precancelaciones.Count();
            return PartialView(prestamo);
        }

        [HttpPost]
        [ValidarPermisos]
        public ActionResult _Create(PrestamosCargaDTO prestamodto, IFormFile DNIFrente, IFormFile DNIReverso, IFormFile DNIConFoto)
        {
            if (prestamodto.Entidad==null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar Una Entidad!!!");
                return RedirectToAction(nameof(Index));
            }

            if (prestamodto.Tipo == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar Un Tipo!!!");
                return RedirectToAction(nameof(Index));
            }

            if (prestamodto.MontoDeseado<=0)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Ingresar Un Monto Deseado!!!");
                return RedirectToAction(nameof(Index));
            }
            Negocio negocio = new Negocio();
            var persona =  Context.Personas.FirstOrDefault(x=>x.DNI==Convert.ToInt32(User.Identity.Name) && x.FechaAltaProvisoria==null && x.Baja==null);
            if (persona==null)
            {
                persona = Context.Personas.FirstOrDefault(x => x.DNI == Convert.ToInt32(User.Identity.Name) && x.FechaAltaProvisoria == null);
            }
            var tabla = negocio.Disponible(persona.LegajoId,persona.DNI,Context,prestamodto.Entidad.Id);
            if (prestamodto.Precancelaciones!=null)
            {
                foreach (var precancelacion in prestamodto.Precancelaciones)
                {
                    var prestamocancela = Context.Prestamos.Find(precancelacion.PrestamoId);
                    if (precancelacion.Precancelar == true)
                    {
                        if (prestamocancela.Entidad.PorcentajeDisponible == 40)
                        {
//                            tabla.CuotaMaximoa40 = tabla.CuotaMaximoa40 + precancelacion.ValorCuota;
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
            if (prestamo.MontoDisponible <= 0)
            {
                AddPageAlerts(PageAlertType.Error, "No Posee Monto Disponible para el Tipo de Prestamo Solicitado!!!");
                return RedirectToAction(nameof(Index));
            }
            if (persona.Categoria.Escalafon.Id==15)
            {
                prestamo.FechaBajaEstimada = persona.FechaNacimiento.AddYears(28);
            }
            prestamo.Entidad = entidad;
            prestamo.LegajoId = persona.LegajoId;
            prestamo.FechaHora = DateTime.Now;
            var personas = Context.Personas.OrderBy(x=>x.Baja).FirstOrDefault(x => x.DNI == persona.DNI && x.FechaAltaProvisoria == null);
            prestamo.Persona = personas;
            prestamo.ULH = personas.Unidad.ULH;
            string parametros = "";
            var recibo = Context.LiquidacionesPersonas.OrderByDescending(x => x.Liquidacion.Periodo).ThenByDescending(x=>x.Liquidacion.Id).FirstOrDefault(x => x.Persona.DNI == personas.DNI && x.Liquidacion.Tipo.Principal == true && x.Liquidacion.FechaEmisionRecibo != null);
            parametros = "&token=" + common.TraeUsuario(User.Identity.Name,Context).Token;
            parametros += "&id=" + recibo.Id.ToString();
            if (entidad.Id == 3)
            {
                parametros += "&convenio=true";
            }
            else
            {
                parametros += "&convenio=false";
            }
            parametros += "&Provisorio=0";
            prestamo.ReciboHaberes = common.Reporting("RecibosHaberesPersona", parametros, "IMAGE", Context);
            var estado = Context.EstadosPrestamos.Find(2);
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
            QRHash = common.Encrypt(prestamo.Id.ToString() + DateTime.Now.ToString(), "JSA");
            prestamo.TokenAutorizacionJSAF = QRHash;
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            foreach (var renglon in tabla.Descuentos)
            {
                PrestamosCertificado rengloncertificado = new PrestamosCertificado();
                if (renglon.PrestamodId>0)
                {
                    rengloncertificado.Prestamo = Context.Prestamos.Find(renglon.PrestamodId);
                }
                rengloncertificado.Cabecera = prestamo;
                rengloncertificado.NumeroConvenio = renglon.NumeroConvenio;
                rengloncertificado.Observaciones = renglon.Observaciones;
                rengloncertificado.ValorCuota = renglon.ValorCuota;
                if(rengloncertificado.Prestamo==null)
                {
                    Context.PrestamosCertificados.Add(rengloncertificado);
                }
                else
                {
                    if (prestamo.Entidad.PorcentajeDisponible == rengloncertificado.Prestamo.Entidad.PorcentajeDisponible)
                    {
                        Context.PrestamosCertificados.Add(rengloncertificado);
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
            return RedirectToAction("Index", "Prestamos");
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            var prestamo = Context.Prestamos.Find(id);
            var persona = Context.Personas.FirstOrDefault(x=>x.DNI==Convert.ToInt32(User.Identity.Name) && x.FechaAltaProvisoria == null);
            if (prestamo.Persona.Id!=persona.Id)
            {
                return Redirect("/Identity/Account/Logout");
            }
            Negocio negocio = new Negocio();
            var tabla = negocio.Disponible(persona.LegajoId,persona.DNI,Context,0,id);
            ViewBag.MontoAutorizado30 = tabla.CuotaMaximoa30;
            ViewBag.MontoAutorizado40 = tabla.CuotaMaximoa40;
            ViewBag.RetribucionBruta = tabla.RetribucionBruta;
            ViewBag.RetribucionMensual = tabla.RetribucionMensual;
            ViewBag.DescuentosLey = tabla.DescuentosLey;
            ViewBag.Descuentos = tabla.ConceptosAfectaddos30;
            ViewBag.Entidades = Context.Entidades.Where(x=>x.ActivaDisponible==true).OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            var tipos = Context.EntidadesTiposDescuentos.Where(x => x.Entidad.Id == prestamo.Entidad.Id).OrderBy(x => x.Tipo.Nombre).ToList();
            ViewBag.Tipos = tipos.Select(g => new SelectListItem() { Text = g.Tipo.Nombre, Value = g.Tipo.Id.ToString() });
            return PartialView(prestamo);
        }
        [ValidarPermisos]
        [HttpPost]
        [DisableRequestSizeLimit]
        public ActionResult _Edit(Prestamos prestamo, IFormFile DNIFrente, IFormFile DNIReverso, IFormFile DNIConFoto)
        {
            var d = Context.Prestamos.Find(prestamo.Id);
            if (DNIFrente != null)
            {
                if (!(DNIFrente.FileName.ToUpper().Contains(".JP") || DNIFrente.FileName.ToUpper().Contains(".PNG") || DNIFrente.FileName.ToUpper().Contains(".TI")))
                {
                    AddPageAlerts(PageAlertType.Error, "El DNI de Frente debe Ser Un Archivo de Imagen JPEG, PNG o TIFF!!!");
                    return RedirectToAction(nameof(Index));
                }
                var memoryStream = new MemoryStream();
                DNIFrente.CopyTo(memoryStream);
                d.DNIFrente = memoryStream.ToArray();
                d.DNIFrente = common.imageaByte(common.resizeImage(common.ByteaImage(d.DNIFrente), new Size(300, 300)));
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
                d.DNIReverso = memoryStream.ToArray();
                d.DNIReverso = common.imageaByte(common.resizeImage(common.ByteaImage(d.DNIReverso), new Size(300, 300)));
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
                d.DNIConFoto = memoryStream.ToArray();
                d.DNIConFoto = common.imageaByte(common.resizeImage(common.ByteaImage(d.DNIConFoto), new Size(300, 300)));
            }
            d.MontoDeseado = prestamo.MontoDeseado;
            var estado = Context.EstadosPrestamos.Find(2);
            var tipo = Context.TiposDescuentos.Find(prestamo.Tipo.Id);
            d.Tipo = tipo;
            d.EstadoActual = estado;
            var entidad = Context.Entidades.Find(prestamo.Entidad.Id);
            d.Entidad = entidad;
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
            parametros = "&token=" + common.TraeUsuario(User.Identity.Name, Context).Token;
            parametros += "&id=" + recibo.Id.ToString();
            if (entidad.Id==3)
            {
                parametros += "&convenio=true";
            }
            else
            {
                parametros += "&convenio=false";
            }
            parametros += "&Provisorio=0";
            d.ReciboHaberes = common.Reporting("RecibosHaberesPersona", parametros, "IMAGE", Context);
            Negocio negocio = new Negocio();
            var tabla = negocio.Disponible(d.Persona.LegajoId, d.Persona.DNI, Context, d.Entidad.Id,d.Id);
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
            if (d.DNIConFoto == null || d.MontoDeseado == 0 || d.DNIFrente == null || d.DNIReverso == null)
            {
                estado = Context.EstadosPrestamos.Find(1);
                AddPageAlerts(PageAlertType.Warning, "Solicitud De Prestamo Actualizada Correctamente! - Aun Faltan datos para Completar Antes de Poder Enviarla a la ULH!!!");
            }
            else
            {
                AddPageAlerts(PageAlertType.Success, "Solicitud De Prestamo Actualizada Correctamente! - Recuerde Enviarla a la ULH Con el Boton Rojo de Envio");
            }
            Context.SaveChanges();
            var descuentos = Context.PrestamosCertificados.Where(x => x.Cabecera.Id == d.Id);
            Context.PrestamosCertificados.RemoveRange(descuentos);
            Context.SaveChanges();
            if (tabla.Descuentos!=null)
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
            return RedirectToAction("Index", "Prestamos");
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            var prestamo = Context.Prestamos.Find(id);
            prestamo.Anulado = DateTime.Now;
            prestamo.EstadoActual=Context.EstadosPrestamos.Find(12);
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud De Prestamo Eliminada Correctamente!");
            return RedirectToAction(nameof(Index));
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
            var prestamo = Context.Prestamos.Find(Prestamo.Id);
            prestamo.Anulado = DateTime.Now;
            var estado = Context.EstadosPrestamos.Find(12);
            prestamo.EstadoActual = estado;
            prestamo.MotivoRechazo = Prestamo.MotivoRechazo;
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Prestamo Anulado Correctamente");
            return RedirectToAction(nameof(Index));
        }
        [ValidarPermisos]
        public IActionResult _LegajoOnline(int Id)
        {
            var prestamo = Context.Prestamos.Find(Id);
            var persona = _common.TraePersona();
            if (prestamo.Persona.DNI != persona.DNI)
            {
                return Redirect("/Identity/Account/Logout");
            }
            string parametros = "&prestamoid=" + prestamo.Token;
            parametros = parametros + "&ActualizaGrado=0";
            @ViewBag.Resumen = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("cre_legajo", parametros, "PDF", Context));
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _VerLegajo(int Id)
        {
            var prestamo = Context.Prestamos.Find(Id);
            var persona = _common.TraePersona();
            if (prestamo.Persona.DNI != persona.DNI)
            {
                return Redirect("/Identity/Account/Logout");
            }
            string parametros = "&prestamoid=" + prestamo.Token;
            parametros = parametros + "&ActualizaGrado=0";
            @ViewBag.Resumen = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("cre_legajo", parametros, "PDF", Context));
            return PartialView();
        }

        [ValidarPermisos]
        public ActionResult _SeleccionaOpcionCrediticia(int id)
        {
            var prestamo = Context.Prestamos.Find(id);
            var persona = Context.Personas.FirstOrDefault(x=>x.DNI==Convert.ToInt32(User.Identity.Name) && x.FechaAltaProvisoria == null);
            Negocio negocio = new Negocio();
            ViewBag.Opciones = Context.OpcionesPrestamos.Where(x => x.Prestamo.Id == id).OrderBy(x => x.ImportePrestado).ThenBy(x => x.CantidadCuotas).Select(g => new SelectListItem() { Text = "Importe: " + g.ImportePrestado.ToString() + " - Cuotas: " + g.CantidadCuotas.ToString() + " - Valor Cuota: " + g.ImporteCuota.ToString() + ((g.ImporteCuotaSocial == 0) ? "" : " - Cuota Social: " + g.ImporteCuotaSocial.ToString()), Value = g.Id.ToString() });
            return PartialView(prestamo);
        }
        [HttpPost]
        [ValidarPermisos]
        public ActionResult _SeleccionaOpcionCrediticia(Prestamos prestamo)
        {
            var d = Context.Prestamos.Find(prestamo.Id);
            var opcion = Context.OpcionesPrestamos.Find(prestamo.Opcion);
            d.MontoAprobado = opcion.ImportePrestado;
            d.Opcion = prestamo.Opcion;
            d.CuotasAprobadas = opcion.CantidadCuotas;
            d.MontoCuota = opcion.ImporteCuota;
            d.CBU = d.Persona.CBU;
            var estado = Context.EstadosPrestamos.Find(11);
            AddPageAlerts(PageAlertType.Success, "Opcion Crediticia Seleccionada Correctamente! - Recibira Un Mail de La Entidad Para La Confirmacion de La Acreditacion en Cuenta Corresponmdiente");
            d.EstadoActual = estado;
            Context.Prestamos.Update(d);
            Context.SaveChanges();
            if (opcion.ImporteCuotaSocial>0)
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
                Context.SaveChanges();
            }
            string html = "";
            html = "<br/>Estimado: <b>" + d.Entidad.Nombre + "</b><br/><br/>";
            html += "Nos da agrado Comunicarle Que La Siguiente Opcion Crediticia Ha Sido Seleccionada por el Solicitante de acuerdo a lo siguiente:<br/><br/>";
            html += "<b>Persona:</b> " + d.Persona.Grado + " " + d.Persona.Apellido + ", " + d.Persona.Nombres + " - DNI: " + d.Persona.DNI.ToString() + "<br/>";
            html += "<b>Importe Seleccionado:</b> " + d.MontoAprobado.ToString() + "<br/>";
            html += "<b>Cuotas Seleccionadas:</b> " + d.CuotasAprobadas.ToString() + "<br/>";
            html += "<b>Valor Cuota Seleccionado:</b> " + d.MontoCuota.ToString() + "<br/>";
            if (opcion.ImporteCuotaSocial > 0)
            {
                html += "<b>Valor Cuota Social:</b> " + opcion.ImporteCuotaSocial.ToString() + "<br/>";
            }
            html += "<br/><br/>Sin Otro Particular Saludo a Ud. Muy Atentamente<br/>";
            common.EnviarMail(d.Entidad.Email, "Opcion Crediticia Seleccionada - " + d.Persona.Apellido + ", " + d.Persona.Nombres + " - DNI: " + d.Persona.DNI.ToString(), html, "");
            return RedirectToAction("Index", "Prestamos");
        }
        [ValidarPermisos]
        public ActionResult _ConfirmaAcreditacion(Prestamos prestamo)
        {
            var d = Context.Prestamos.Find(prestamo.Id);
            var estado = Context.EstadosPrestamos.Find(7);
            AddPageAlerts(PageAlertType.Success, "Confirmacion de Transferencia de Oficio Realizada Correctamente! - A partir de la Proxima Liquidacion de Haberes comenzara el Descuento de Su Recibo de Haberes");
            d.EstadoActual = estado;
            Context.Prestamos.Update(d);
            Context.SaveChanges();
            string html = "";
            html += "<br/>Estimado: <b>" + d.Persona.Grado + " " + d.Persona.Apellido + ", " + d.Persona.Nombres + "<br/><br/>";
            html += "Nos complace comunicarle que la gestion de Descuentos Fue Realizada Correctamente de acuerdo a los siguientes terminos:<br/><br/>";
            html += "<b>Entidad Crediticia:</b> " + d.Entidad.Nombre + "<br/>";
            html += "<b>Importe Acordado:</b> " + d.MontoAprobado.ToString() + "<br/>";
            html += "<b>Cuotas Acordadas:</b> " + d.CuotasAprobadas.ToString() + "<br/>";
            html += "<b>Valor Cuota Acordado:</b> " + d.MontoCuota.ToString() + "<br/><br/>";
            html += "Ante Cualquier duda Por Favor Comunicarse con esta ULH a la brevedad.<br/><br/>";
            html += "Sin Otro Particular Saludo a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(d.Persona.Email, "Gestion de Descuento Completada Exitosamente", html, "");
            return RedirectToAction("Index", "Prestamos");
        }

        [ValidarPermisos]
        public IActionResult _TraeTipos(int EntidadId)
        {
            var tipos = Context.EntidadesTiposDescuentos.Where(x => x.Entidad.Id == EntidadId).OrderBy(x => x.Tipo.Nombre).ToList();
            ViewBag.Tipos = tipos.Select(g => new SelectListItem() { Text = g.Tipo.Nombre, Value = g.Tipo.Id.ToString() });
            return PartialView();
        }

        [ValidarPermisos]
        [AllowAnonymous]
        public IActionResult _DescargaLegajo(string Token)
        {
            var prestamo = Context.Prestamos.FirstOrDefault(x => x.Token == Token);
            if (prestamo == null)
            {
                return null;
            }
            return new FileContentResult(prestamo.ComprobanteTransferencia, "image/jpeg");
        }
        [ValidarPermisos]
        public ActionResult _Envia(int id)
        {
            var prestamo = Context.Prestamos.Find(id);
            var persona = prestamo.Persona;
            Negocio negocio = new Negocio();
            var tabla = negocio.Disponible(persona.LegajoId, persona.DNI, Context, 0, id);
            ViewBag.MontoAutorizado30 = tabla.CuotaMaximoa30;
            ViewBag.MontoAutorizado40 = tabla.CuotaMaximoa40;
            ViewBag.RetribucionBruta = tabla.RetribucionBruta;
            ViewBag.RetribucionMensual = tabla.RetribucionMensual;
            ViewBag.DescuentosLey = tabla.DescuentosLey;
            ViewBag.Descuentos = tabla.ConceptosAfectaddos30;
            return PartialView(prestamo);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Envia(Prestamos d)
        {
            var prestamo = Context.Prestamos.Find(d.Id);
            if (prestamo.EstadoActual.Id == 4)
            {
                AddPageAlerts(PageAlertType.Warning, "Prestamo ya Enviado a ULH");
                return RedirectToAction(nameof(Index));
            }
            if (prestamo.DNIConFoto == null || prestamo.DNIFrente == null || prestamo.DNIReverso == null)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Subir Las Tres Fotografias del DNI antes de Enviar La Solicitud");
                return RedirectToAction(nameof(Index));
            }
            if (prestamo.MontoDeseado == 0)
            {
                AddPageAlerts(PageAlertType.Error, "Debe Ingresar un Valor de Prestamo Solicitado");
                return RedirectToAction(nameof(Index));
            }
            if (prestamo.MontoDisponible <= 0)
            {
                AddPageAlerts(PageAlertType.Error, "No Dispone de Saldo Disponible Para Enviar Esta Solicitud");
                return RedirectToAction(nameof(Index));
            }
            var estado = Context.EstadosPrestamos.Find(3);
            prestamo.EstadoActual = estado;
            prestamo.TokenAutorizacionULH = common.NiumeroRandom(0, 999999).ToString();
            string parametros = "&prestamoid=" + prestamo.Token;
            parametros = parametros + "&ActualizaGrado=0";
            prestamo.LegajoElectronico = common.Reporting("cre_legajo", parametros, "PDF", Context);
            prestamo.FechaHoraSolicitaAutorizacionULH = DateTime.Now;
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Solicitud De Prestamo Enviada a su ULH Correctamente!!! - Recibira un Correo cuando se haya emitido el Certificado Correspondiente");
            string html = "";
            html = "<br/>Estimado Encargado de ULH: " + prestamo.Persona.Unidad.ULH.Nombre + "<br/><br/>";
            html += "Nos Agrada Comunicarle que ha recibido en su bandeja de Haberes 2.0 la siguiente solicitud de descuento por Decreto 14/12 segun detalle:<br/><br/>";
            html += "<b>Persona:</b> " + prestamo.Persona.Grado + " " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + " DNI: " + prestamo.Persona.DNI.ToString() + "<br/>";
            html += "<b>Entidad Crediticia:</b> " + prestamo.Entidad.Nombre + "<br/>";
            html += "<b>Importe Solicitado:</b> " + prestamo.MontoDeseado.ToString() + "<br/>";
            html += "<b>Cuota Maxima Mensual Disponible:</b> " + prestamo.MontoDisponible.ToString() + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(prestamo.ULH.eMail, "Solicitud de Descuento - Causante: " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + " - Entidad: " + prestamo.Entidad.Nombre, html, "");
            html = "<br/>Estimado: " + prestamo.Persona.Grado + " " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + "<br/><br/>";
            html += "Nos Agrada Comunicarle que ha enviado a la ULH que Ud.Pertenece la solicitud de descuento por Decreto 14/12 segun detalle:<br/><br/>";
            html += "<b>Persona:</b> " + prestamo.Persona.Grado + " " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + " DNI: " + prestamo.Persona.DNI.ToString() + "<br/>";
            html += "<b>ULH:</b> " + prestamo.ULH.Nombre + "<br/>";
            html += "<b>Entidad Crediticia:</b> " + prestamo.Entidad.Nombre + "<br/>";
            html += "<b>Importe Solicitado:</b> " + prestamo.MontoDeseado.ToString() + "<br/>";
            html += "<b>Cuota Maxima Mensual Disponible:</b> " + prestamo.MontoDisponible.ToString() + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            common.EnviarMail(prestamo.Persona.Email, "Solicitud de Descuento - Causante: " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + " - Entidad: " + prestamo.Entidad.Nombre, html, "");
            string archivopdf = common.GenerarToken(20);
            string pdfurl = "https://www.cge.mil.ar/images/descuentoPDF" + archivopdf + ".pdf";
            string texto = "Solicitud de Descuento Realizada Causante: " + prestamo.Persona.Apellido + ", " + prestamo.Persona.Nombres + " - Token Autorizacion: " + prestamo.TokenAutorizacionULH + " - Recuerde Que Luego de 24hs este token expira y solo su J Unidad puede Firmar su Rehabilitacion";
            try
            {
                System.IO.File.Delete(Path.Combine("c:/inetpub/wwwroot/images/descuentoPDF" + archivopdf + ".pdf"));
            }
            catch
            {

            }
            FileStream pdf = System.IO.File.Create("c:/inetpub/wwwroot/images/descuentoPDF" + archivopdf + ".pdf");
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
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp2, datos.LineaWP, datos.TokenWP, "Click Aqui Para Autorizar: https://haberes20.cge.mil.ar/api/mentidades/aprueba?token=" + prestamo.TokenAutorizacionJSAF, null, null, "", null);
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp2, datos.LineaWP, datos.TokenWP, "Click Aqui Para Rechazar por Fotos y/o Monto Solicitado Incorrectos: https://haberes20.cge.mil.ar/api/mentidades/rechaza?token=" + prestamo.TokenAutorizacionJSAF, null, null, "", null);
            }
            System.IO.File.Delete(Path.Combine("c:/inetpub/wwwroot/images/descuentoPDF" +archivopdf + ".pdf"));
            return RedirectToAction(nameof(Index));
        }
    }
}