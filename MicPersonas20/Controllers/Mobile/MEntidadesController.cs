using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Authorization;
using DAL.Models;
using DAL.Data;
using Commons.Identity.Services;
using System.Collections.Generic;
using System.Drawing;
using QRCoder;
using System.IO;

namespace MicPersonas20.Controllers
{
    [Route("api/[controller]")]

    public class MEntidades : Controller
    {
        private readonly UserService<User> _userManager;
        public MicPersonas20Context Context;

        public MEntidades(MicPersonas20Context context, UserService<User> userManager)
        {
            Context = context;
            _userManager = userManager;
        }

        [HttpPost]
        [Route("Login")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<MLoginEntidadesDTO> Login([FromBody] MLoginEntidadesDTO Login)
        {
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == Login.CUIT);
            if (persona == null)
            {
                Login.Status = 500;
                Login.Mensaje = "CUIT Incorrecto";
                return Login;
            }
            Login.Status = 200;
            if (persona.Password == Login.Password && persona.Entidad.Token == Login.Token)
            {
                Login.UAT = common.Encrypt(DateTime.Now.ToString("ffffssmmHHddMMyyyy") + persona.Id.ToString(), "MicPersonas20");
            }
            else
            {
                Login.Status = 500;
                Login.Mensaje = "Credenciales Incorrectas";
                return Login;
            }
            UAT uat = new UAT();
            uat.Persona = persona;
            uat.Token = Login.UAT;
            uat.FechaHora = DateTime.Now;
            Context.UAT.Add(uat);
            Context.SaveChanges();
            return Login;
        }

        [HttpPost]
        [Route("ActualizaPassword")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MActualizaPasswordDTO ActualizaPassword([FromBody] MActualizaPasswordDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            if (uat.PasswordActual != Uat.Persona.Password)
            {
                uat.Status = 500;
                uat.Mensaje = "Password Incorrecta!!!";
                return uat;
            }
            uat.Status = 200;
            uat.Mensaje = "Password Actualizada Correctamente!!!";
            var persona = Uat.Persona;
            if (uat.PasswordNueva != null)
            {
                persona.Password = uat.PasswordNueva;
            }
            Context.Personas.Update(persona);
            Context.SaveChanges();
            return uat;
        }

        [HttpPost]
        [Route("TraePrestamosSolicitados")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraePrestamosSolicitadosDTO TraePrestamosSolicitados([FromBody] MTraePrestamosSolicitadosDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var prestamos = Context.Prestamos.Where(x => x.Anulado==null && x.ConvenioOriginal == null && x.EstadoActual.Id == 4 && x.Entidad.Id == Uat.Persona.Entidad.Id && (x.Persona.DNI == uat.DNI || uat.DNI == 0)).Select(x => new MPrestamosSolicitadosDTO { AprobadoPor = x.AprobadorULH.Categoria.Abreviatura.Trim() + " " + x.AprobadorULH.Apellido.Trim() + ", " + x.AprobadorULH.Nombres.Trim(), DNI = x.Persona.DNI, FechaHoraAprobado = Convert.ToDateTime(x.FechaAprobado), FechaHoraSolicitado = x.FechaHora, Id = x.Id, ImporteDisponible = x.MontoDisponible, ImporteSolicitado = x.MontoDeseado, CodigoUnidad = x.Persona.Unidad.Codigo }).ToList();
            if (prestamos.Count > 0)
            {
                uat.Prestamos = prestamos;
            }
            else
            {
                uat.Mensaje = "Sin Prestamos En Estado Autorizado Por ULH";
            }
            return uat;
        }

        [HttpPost]
        [Route("EnviaOpcionesCrediticias")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MEnviaOpcionesCrediticiasDTO EnviaOpcionesCrediticias([FromBody] MEnviaOpcionesCrediticiasDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            int PrestamoId = uat.PrestamoId;
            var persona = Uat.Persona;
            var aprobador = Uat.Persona;
            var prestamo = Context.Prestamos.Find(PrestamoId);
            if (prestamo == null || prestamo.Entidad.Id != Uat.Persona.Entidad.Id)
            {
                uat.Status = 500;
                uat.Mensaje = "Prestamo Invalido o Inexistente";
                return uat;
            }
            var estado = Context.EstadosPrestamos.Find(5);
            var opcionesanteriores = Context.OpcionesPrestamos.Where(x => x.Prestamo.Id == PrestamoId);
            var opciones = new List<OpcionesPrestamos>();
            Context.OpcionesPrestamos.RemoveRange(opcionesanteriores);
            Context.SaveChanges();
            int renglon = 0;
            foreach (var opcion in uat.OpcionesCrediticias)
            {
                if (opcion.ImportePrestado > 0 && opcion.ImporteCuota > 0 && opcion.CantidadCuotas > 0)
                {
                    if (prestamo.MontoDisponible < opcion.ImporteCuota)
                    {
                        uat.Status = 500;
                        uat.Mensaje = renglon.ToString() + "La Cuota Supera Al Maximo Mensual Autorizado por ULH";
                        return uat;
                    }
                    OpcionesPrestamos nuevaopcion = new OpcionesPrestamos();
                    nuevaopcion.Prestamo = prestamo;
                    nuevaopcion.CantidadCuotas = opcion.CantidadCuotas;
                    nuevaopcion.ImporteCuota = opcion.ImporteCuota;
                    nuevaopcion.ImporteCuotaSocial = 0;
                    nuevaopcion.ImportePrestado = opcion.ImportePrestado;
                    Context.OpcionesPrestamos.Add(nuevaopcion);
                }
                renglon++;
            }
            Context.SaveChanges();
            prestamo.EstadoActual = estado;
            prestamo.AprobadorEntidad = aprobador;
            prestamo.FechaAprobadoEntidad = DateTime.Now;
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            string html = "";
            html += "<br/>Estimado: <b>" + prestamo.Persona.Grado + " " + prestamo.Persona.Apellido + ", " + prestamo.Persona.Nombres + "</b><br/><br/>";
            html += "Nos da agrado Comunicarle Que La Solicitud de Prestamo Ha Sido Aprobada por la Entidad: <b>" + prestamo.Entidad.Nombre + "</b><br/><br/>";
            html += "Debera Seleccionar la opcion crediticia que se ajuste a sus necesidades o comunicarse telefonicamente con el telefono de dicha Entidad: <b>" + prestamo.Entidad.Telefono + "</b><br/><br/>";
            html += "Sin Otro Particular Saludo a Ud. Muy Atentamente<br/>";
            common.EnviarMail(prestamo.Persona.Email, "Solicitud De Prestamo Aprobada Por Entidad", html, "");
            return uat;
        }
        [HttpPost]
        [Route("TraePrestamosAprobados")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraePrestamosAprobadosDTO TraePrestamosAprobados([FromBody] MTraePrestamosAprobadosDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var prestamos = Context.Prestamos.Where(x => x.Anulado==null && x.ConvenioOriginal == null && x.EstadoActual.Id == 11 && x.Entidad.Id == Uat.Persona.Entidad.Id && (x.Persona.DNI == uat.DNI || uat.DNI == 0)).Select(x => new MPrestamosAprobadosDTO { CantidadCuotas = x.CuotasAprobadas, CBU = x.Persona.CBU, FechaHoraAprobado = Convert.ToDateTime(x.FechaAprobadoEntidad), Id = x.Id, ImporteCuota = x.MontoCuota, ImportePrestamo = x.MontoAprobado, CodigoUnidad = x.Persona.Unidad.Codigo,DNI=x.Persona.DNI }).ToList();
            if (prestamos.Count > 0)
            {
                uat.Prestamos = prestamos;
            }
            return uat;
        }
        [HttpPost]
        [Route("TraePrestamosAConfirmar")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraePrestamosAprobadosDTO TraePrestamosAConfirmar([FromBody] MTraePrestamosAprobadosDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
//            var prestamos = Context.Prestamos.Where(x => x.ConvenioOriginal == null && x.EstadoActual.Id == 5 && x.Entidad.Id == Uat.Persona.Entidad.Id && (x.Persona.DNI == uat.DNI || uat.DNI == 0)).Select(x => new MPrestamosAprobadosDTO { CantidadCuotas = Context.OpcionesPrestamos.FirstOrDefault(z => z.Prestamo.Id == x.Id).CantidadCuotas, CBU = x.Persona.CBU, FechaHoraAprobado = Convert.ToDateTime(x.FechaAprobadoEntidad), Id = x.Id, ImporteCuota = Context.OpcionesPrestamos.FirstOrDefault(z => z.Prestamo.Id == x.Id).ImporteCuota, ImportePrestamo = Context.OpcionesPrestamos.FirstOrDefault(z => z.Prestamo.Id == x.Id).ImportePrestado, CodigoUnidad = x.Persona.Unidad.Codigo, DNI = x.Persona.DNI }).ToList();
            var prestamos = Context.Prestamos.Where(x => x.Anulado==null && x.ConvenioOriginal == null && x.EstadoActual.Id == 5 && x.Entidad.Id == Uat.Persona.Entidad.Id && (x.Persona.DNI == uat.DNI || uat.DNI == 0)).Select(x => new MPrestamosAprobadosDTO { CantidadCuotas = x.CuotasAprobadas>0? x.CuotasAprobadas:x.CuotasDeseadas, CBU = x.Persona.CBU, FechaHoraAprobado = Convert.ToDateTime(x.FechaAprobadoEntidad), Id = x.Id, ImporteCuota = x.MontoCuota, ImportePrestamo =x.MontoAprobado, CodigoUnidad = x.Persona.Unidad.Codigo, DNI = x.Persona.DNI }).ToList();
            if (prestamos.Count > 0)
            {
                foreach (var prestamo in prestamos)
                {
                    if (prestamo.ImportePrestamo==0)
                    {
                        var opcion = Context.OpcionesPrestamos.FirstOrDefault(x => x.Prestamo.Id == prestamo.Id);
                        if (opcion!=null)
                        {
                            prestamo.ImportePrestamo = opcion.ImportePrestado;
                            prestamo.ImporteCuota = opcion.ImporteCuota;
                            prestamo.CantidadCuotas = opcion.CantidadCuotas;
                        }
                    }
                }
                uat.Prestamos = prestamos;
            }
            return uat;
        }
        [HttpPost]
        [Route("EnviaComprobanteFondosTransferidos")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MEnviaComprobanteFondosTransferidosDTO EnviaComprobanteFondosTransferidos([FromBody] MEnviaComprobanteFondosTransferidosDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var prestamo = Context.Prestamos.Find(uat.PrestamoId);
            if (prestamo == null || prestamo.Entidad.Id != Uat.Persona.Entidad.Id)
            {
                uat.Status = 500;
                uat.Mensaje = "Prestamo Invalido o Inexistente";
                return uat;
            }
            var d = Context.Prestamos.Find(prestamo.Id);
            var Comprobante = uat.Comprobante;
            if (Comprobante != null)
            {
                d.ComprobanteTransferencia = Convert.FromBase64String(Comprobante.Replace("data:image/jpeg;base64,", ""));
                try
                {
                    d.ComprobanteTransferencia = common.imageaByte(common.resizeImage(common.ByteaImage(d.ComprobanteTransferencia), new Size(300, 300)));
                }
                catch
                {
                    uat.Status = 500;
                    uat.Mensaje = "Debe Enviar Un Comprobante Valido";
                    return uat;
                }
            }
            else
            {
                uat.Status = 500;
                uat.Mensaje = "Debe Enviar Un Comprobante Valido";
                return uat;
            }
            var estado = Context.EstadosPrestamos.Find(6);
            d.EstadoActual = estado;
            d.ObservacionesTransferencia = uat.Observaciones;
            d.Saldo = d.MontoCuota * d.CuotasAprobadas;
            d.NumeroConvenioEntidad = uat.NumeroConvenioEntidad;
            d.NumeroConvenioEntidadCuotaSocial = uat.NumeroConvenioEntidadCuotaSocial;
            d.Tipo = Context.TiposDescuentos.Find(prestamo.Tipo.Id);
            Context.Prestamos.Update(d);
            Context.SaveChanges();
            var e = Context.Prestamos.FirstOrDefault(x => x.ConvenioOriginal.Id == d.Id);
            if (e != null)
            {
                e.EstadoActual = estado;
                e.NumeroConvenioEntidad = prestamo.NumeroConvenioEntidadCuotaSocial;
                Context.Prestamos.Update(e);
                Context.SaveChanges();
            }
            string html = "";
            html += "<br/>Estimado: <b>" + d.Persona.Grado + " " + d.Persona.Apellido + ", " + d.Persona.Nombres + "</b><br/><br/>";
            html += "Nos Agrada Comunicarle que los fondos han sido transferidos con exito a su Cuenta Bancaria por la Entidad: <b>" + d.Entidad.Nombre + "</b><br/>";
            html += "Por Favor ante cualquier Consulta Comunicarse con dicha Entidad al telefono: <b>" + d.Entidad.Telefono + "</b><br/><br/>";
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
            html = "<br/>Estimado Encargado de ULH: <b>" + d.Persona.Unidad.ULH.Nombre + "</b><br/><br/>";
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
            html += "<img src=https://haberes20.cge.mil.ar/Prestamos/_DescargaLegajo?Token=" + d.Token + ">";
            common.EnviarMail(d.ULH.eMail, "Prestamo Conformado: " + d.Persona.Apellido.Trim() + ", " + d.Persona.Nombres.Trim() + " - Entidad: " + d.Entidad.Nombre, html, "");
            return uat;
        }
        [HttpPost]
        [Route("TraeLegajoElectronico")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraeLegajoElectronicoDTO TraeLegajoElectronico([FromBody] MTraeLegajoElectronicoDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var prestamo = Context.Prestamos.Find(uat.PrestamoId);
            if (prestamo == null || prestamo.Entidad.Id != Uat.Persona.Entidad.Id)
            {
                uat.Status = 500;
                uat.Mensaje = "Prestamo Invalido o Inexistente";
                return uat;
            }
            string parametros = "&prestamoid=" + prestamo.Token;
            uat.LegajoElectronico = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("cre_legajo", parametros, "PDF", Context));
            return uat;
        }
        [HttpPost]
        [Route("EnviaTokenPrestamoPersona")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MEnviaTokenPrestamoDTO EnviaTokenPrestamoPersona([FromBody] MEnviaTokenPrestamoDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var prestamo = Context.Prestamos.Find(uat.PrestamoId);
            if (prestamo == null || prestamo.Entidad.Id != Uat.Persona.Entidad.Id)
            {
                uat.Status = 500;
                uat.Mensaje = "Prestamo Invalido o Inexistente";
                return uat;
            }
            prestamo.TokenPersona = common.NiumeroRandom(100000, 999999);
            uat.Token = prestamo.TokenPersona;
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            common.EnviaPush(prestamo.Persona.Device, "Token CGE", "Su Nuevo Token Generado es: " + prestamo.TokenPersona.ToString());
            string html = "";
            html = "<br/>Estimado: " + prestamo.Persona.Grado + " " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + "<br/><br/>";
            html += "Por este medio le remitimos el Token que debe utilizar para Aprobar la Opcion Crediticia seleccionada<br/><br/>";
            html += "<b>Token:</b> " + prestamo.TokenPersona + "<br/><br/>";
            html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
            uat.Mensaje = "Token Enviado Correctamente";
            common.EnviarMail(prestamo.Persona.Email, "Token CGE", html, "");
            return uat;
        }

        [HttpPost]
        [Route("ConfirmaOpcionCrediticia")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MConfirmaOpcionCrediticiaDTO ConfirmaOpcionCrediticia([FromBody] MConfirmaOpcionCrediticiaDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var prestamo = Context.Prestamos.Find(uat.PrestamoId);
            if (prestamo == null || prestamo.Entidad.Id != Uat.Persona.Entidad.Id)
            {
                uat.Status = 500;
                uat.Mensaje = "Prestamo Invalido o Inexistente";
                return uat;
            }
            if (prestamo.TokenPersona != uat.Token)
            {
                uat.Status = 500;
                uat.Mensaje = "Token Invalido";
                return uat;
            }
            var opcion = Context.OpcionesPrestamos.FirstOrDefault(x => x.Prestamo.Id == uat.PrestamoId && x.CantidadCuotas == uat.CantidadCuotas && x.ImporteCuota == uat.MontoCuota && x.ImportePrestado == uat.MontoPrestado);
            if (opcion == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Opcion Invalida";
                return uat;
            }
            prestamo.MontoAprobado = uat.MontoPrestado;
            prestamo.Opcion = opcion.Id;
            prestamo.CuotasAprobadas = uat.CantidadCuotas;
            prestamo.MontoCuota = uat.MontoCuota;
            prestamo.CBU = prestamo.Persona.CBU;
            var estado = Context.EstadosPrestamos.Find(11);
            prestamo.EstadoActual = estado;
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            if (opcion.ImporteCuotaSocial > 0)
            {
                Prestamos prestamocuotasocial = new Prestamos();
                prestamocuotasocial.AprobadorEntidad = prestamo.AprobadorEntidad;
                prestamocuotasocial.AprobadorULH = prestamo.AprobadorULH;
                prestamocuotasocial.ConvenioOriginal = prestamo;
                prestamocuotasocial.CuotasAprobadas = 0;
                prestamocuotasocial.cuotasDescontadas = 0;
                prestamocuotasocial.DescuentosdeLey = prestamo.DescuentosdeLey;
                prestamocuotasocial.Disponible = prestamo.Disponible;
                prestamocuotasocial.DNIConFoto = prestamo.DNIConFoto;
                prestamocuotasocial.DNIFrente = prestamo.DNIFrente;
                prestamocuotasocial.DNIReverso = prestamo.DNIReverso;
                prestamocuotasocial.Entidad = prestamo.Entidad;
                prestamocuotasocial.EstadoActual = prestamo.EstadoActual;
                prestamocuotasocial.FechaAprobado = prestamo.FechaAprobado;
                prestamocuotasocial.FechaAprobadoEntidad = prestamo.FechaAprobadoEntidad;
                prestamocuotasocial.FechaHora = prestamo.FechaHora;
                prestamocuotasocial.MontoAprobado = 0;
                prestamocuotasocial.MontoCuota = opcion.ImporteCuotaSocial;
                prestamocuotasocial.MontoDisponible = prestamo.MontoDisponible;
                prestamocuotasocial.Persona = prestamo.Persona;
                prestamocuotasocial.ReciboHaberes = prestamo.ReciboHaberes;
                prestamocuotasocial.RetribucionBrutaMensual = prestamo.RetribucionBrutaMensual;
                prestamocuotasocial.RetribucionMensual = prestamo.RetribucionMensual;
                prestamocuotasocial.Tipo = Context.TiposDescuentos.Find(2);
                prestamocuotasocial.ULH = prestamo.ULH;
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
            html = "<br/>Estimado: <b>" + prestamo.Entidad.Nombre + "</b><br/><br/>";
            html += "Nos da agrado Comunicarle Que La Siguiente Opcion Crediticia Ha Sido Seleccionada por el Solicitante de acuerdo a lo siguiente:<br/><br/>";
            html += "<b>Persona:</b> " + prestamo.Persona.Grado + " " + prestamo.Persona.Apellido + ", " + prestamo.Persona.Nombres + " - DNI: " + prestamo.Persona.DNI.ToString() + "<br/>";
            html += "<b>Importe Seleccionado:</b> " + prestamo.MontoAprobado.ToString() + "<br/>";
            html += "<b>Cuotas Seleccionadas:</b> " + prestamo.CuotasAprobadas.ToString() + "<br/>";
            html += "<b>Valor Cuota Seleccionado:</b> " + prestamo.MontoCuota.ToString() + "<br/>";
            if (opcion.ImporteCuotaSocial > 0)
            {
                html += "<b>Valor Cuota Social:</b> " + opcion.ImporteCuotaSocial.ToString() + "<br/>";
            }
            html += "<br/><br/>Sin Otro Particular Saludo a Ud. Muy Atentamente<br/>";
            common.EnviarMail(prestamo.Entidad.Email, "Opcion Crediticia Seleccionada - " + prestamo.Persona.Apellido + ", " + prestamo.Persona.Nombres + " - DNI: " + prestamo.Persona.DNI.ToString(), html, "");
            uat.Status = 200;
            uat.Mensaje = "Prestamo Confirmado Correctamente!!!";
            return uat;
        }
        [HttpPost]
        [Route("TraeListaProvincias")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraeListaProvinciasDTO TraeListaProvincias([FromBody] MTraeListaProvinciasDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var provincias = Context.Provincias.Select(x => new MListaProvinciasDTO { Id = x.Id, Nombre = x.Nomnre }).ToList();
            if (provincias.Count > 0)
            {
                uat.Provincias = provincias;
            }
            else
            {
                uat.Mensaje = "Sin Provincias";
            }
            return uat;
        }

        [HttpPost]
        [Route("TraeListaUnidades")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraeListaUnidadesDTO TraeListaUnidades([FromBody] MTraeListaUnidadesDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var unidades = Context.Unidades.Where(x => x.Provincia.Id == uat.ProvinciaId || uat.ProvinciaId == 0).Select(x => new MListaUnidadesDTO { Codigo = x.Codigo, Id = x.Id, Nombre = x.Nombre }).ToList();
            if (unidades.Count > 0)
            {
                uat.Unidades = unidades;
            }
            else
            {
                uat.Mensaje = "Sin Unidades";
            }
            return uat;
        }
        [HttpPost]
        [Route("TraeListaGrados")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraeListaGradosDTO TraeListaGrados([FromBody] MTraeListaGradosDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var grados = Context.Categorias.Where(x => x.Escalafon.Militar==true).Select(x => new MListaGradosDTO { Id = x.Id, Nombre = x.Nombre }).ToList();
            if (grados.Count > 0)
            {
                uat.Grados = grados;
            }
            else
            {
                uat.Mensaje = "Sin Grados";
            }
            return uat;
        }
        [HttpPost]
        [Route("EnviaOpcionesConfirmadas")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MEnviaOpcionesConfirmadasDTO EnviaOpcionesConfirmadas([FromBody] MEnviaOpcionesConfirmadasDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            int PrestamoId = uat.PrestamoId;
            var persona = Uat.Persona;
            var aprobador = Uat.Persona;
            var prestamo = Context.Prestamos.Find(PrestamoId);
            if (prestamo == null || prestamo.Entidad.Id != Uat.Persona.Entidad.Id)
            {
                uat.Status = 500;
                uat.Mensaje = "Prestamo Invalido o Inexistente";
                return uat;
            }
            if (prestamo.TokenPersona != uat.Token)
            {
                uat.Status = 500;
                uat.Mensaje = "Token Invalido";
                return uat;
            }
            var opcionesanteriores = Context.OpcionesPrestamos.Where(x => x.Prestamo.Id == PrestamoId);
            var opciones = new List<OpcionesPrestamos>();
            Context.OpcionesPrestamos.RemoveRange(opcionesanteriores);
            Context.SaveChanges();
            int nuevaopcionid = 0;
            int renglon = 0;
            if (uat.ImportePrestado > 0 && uat.ImporteCuota > 0 && uat.CantidadCuotas > 0)
            {
                decimal disponible = prestamo.MontoDisponible < 0 ? 0 : prestamo.MontoDisponible;
                if (disponible + uat.ImporteAmpliacion < uat.ImporteCuota)
                {
                    uat.Status = 500;
                    uat.Mensaje = renglon.ToString() + "La Cuota Supera Al Maximo Mensual Autorizado por ULH";
                    return uat;
                }
                OpcionesPrestamos nuevaopcion = new OpcionesPrestamos();
                nuevaopcion.Prestamo = prestamo;
                nuevaopcion.CantidadCuotas = uat.CantidadCuotas;
                nuevaopcion.ImporteCuota = uat.ImporteCuota;
                nuevaopcion.ImporteCuotaSocial = 0;
                nuevaopcion.ImportePrestado = uat.ImportePrestado;
                Context.OpcionesPrestamos.Add(nuevaopcion);
                Context.SaveChanges();
                nuevaopcionid = nuevaopcion.Id;
            }
            else
            {
                uat.Status = 500;
                uat.Mensaje = renglon.ToString() + " Debe Especificar Importe Prestado, Importe Cuota y Cantidad Cuotas";
                return uat;
            }
            Context.SaveChanges();
            prestamo.AprobadorEntidad = aprobador;
            prestamo.FechaAprobadoEntidad = DateTime.Now;
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            string html = "";
            html += "<br/>Estimado: <b>" + prestamo.Persona.Grado + " " + prestamo.Persona.Apellido + ", " + prestamo.Persona.Nombres + "</b><br/><br/>";
            html += "Nos da agrado Comunicarle Que La Solicitud de Prestamo Ha Sido Aprobada por la Entidad: <b>" + prestamo.Entidad.Nombre + "</b><br/><br/>";
            html += "Debera Seleccionar la opcion crediticia que se ajuste a sus necesidades o comunicarse telefonicamente con el telefono de dicha Entidad: <b>" + prestamo.Entidad.Telefono + "</b><br/><br/>";
            html += "Sin Otro Particular Saludo a Ud. Muy Atentamente<br/>";
            common.EnviarMail(prestamo.Persona.Email, "Solicitud De Prestamo Aprobada Por Entidad", html, "");
            prestamo.MontoAprobado = uat.ImportePrestado;
            prestamo.Opcion = nuevaopcionid; ;
            prestamo.CuotasAprobadas = uat.CantidadCuotas;
            prestamo.MontoCuota = uat.ImporteCuota;
            prestamo.CBU = prestamo.Persona.CBU;
            if (uat.FirmaOlografica != null)
            {
                prestamo.FirmaOlograficaConfirmacion = uat.FirmaOlografica;
                if (prestamo.FirmaOlografica==null && prestamo.FirmaOlograficaConfirmacion!=null)
                {
                    prestamo.FirmaOlografica = prestamo.FirmaOlograficaConfirmacion;
                    prestamo.LegajoIntegrado = true;
                }
            }
            if (uat.LegajoEntidad != null)
            {
                prestamo.LegajoEntidad = uat.LegajoEntidad;
            }
            var estado = Context.EstadosPrestamos.Find(11);
            prestamo.EstadoActual = estado;
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            if (uat.ImporteCuotaSocial > 0)
            {
                Prestamos prestamocuotasocial = new Prestamos();
                prestamocuotasocial.AprobadorEntidad = prestamo.AprobadorEntidad;
                prestamocuotasocial.AprobadorULH = prestamo.AprobadorULH;
                prestamocuotasocial.ConvenioOriginal = prestamo;
                prestamocuotasocial.CuotasAprobadas = 0;
                prestamocuotasocial.cuotasDescontadas = 0;
                prestamocuotasocial.DescuentosdeLey = prestamo.DescuentosdeLey;
                prestamocuotasocial.Disponible = prestamo.Disponible;
                prestamocuotasocial.DNIConFoto = prestamo.DNIConFoto;
                prestamocuotasocial.DNIFrente = prestamo.DNIFrente;
                prestamocuotasocial.DNIReverso = prestamo.DNIReverso;
                prestamocuotasocial.Entidad = prestamo.Entidad;
                prestamocuotasocial.EstadoActual = prestamo.EstadoActual;
                prestamocuotasocial.FechaAprobado = prestamo.FechaAprobado;
                prestamocuotasocial.FechaAprobadoEntidad = prestamo.FechaAprobadoEntidad;
                prestamocuotasocial.FechaHora = prestamo.FechaHora;
                prestamocuotasocial.MontoAprobado = 0;
                prestamocuotasocial.MontoCuota = uat.ImporteCuotaSocial;
                prestamocuotasocial.MontoDisponible = prestamo.MontoDisponible;
                prestamocuotasocial.Persona = prestamo.Persona;
                prestamocuotasocial.ReciboHaberes = prestamo.ReciboHaberes;
                prestamocuotasocial.RetribucionBrutaMensual = prestamo.RetribucionBrutaMensual;
                prestamocuotasocial.RetribucionMensual = prestamo.RetribucionMensual;
                prestamocuotasocial.Tipo = Context.TiposDescuentos.Find(2);
                prestamocuotasocial.ULH = prestamo.ULH;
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
            html = "<br/>Estimado: <b>" + prestamo.Entidad.Nombre + "</b><br/><br/>";
            html += "Nos da agrado Comunicarle Que La Siguiente Opcion Crediticia Ha Sido Seleccionada por el Solicitante de acuerdo a lo siguiente:<br/><br/>";
            html += "<b>Persona:</b> " + prestamo.Persona.Grado + " " + prestamo.Persona.Apellido + ", " + prestamo.Persona.Nombres + " - DNI: " + prestamo.Persona.DNI.ToString() + "<br/>";
            html += "<b>Importe Seleccionado:</b> " + prestamo.MontoAprobado.ToString() + "<br/>";
            html += "<b>Cuotas Seleccionadas:</b> " + prestamo.CuotasAprobadas.ToString() + "<br/>";
            html += "<b>Valor Cuota Seleccionado:</b> " + prestamo.MontoCuota.ToString() + "<br/>";
            if (uat.ImporteCuotaSocial > 0)
            {
                html += "<b>Valor Cuota Social:</b> " + uat.ImporteCuotaSocial.ToString() + "<br/>";
            }
            html += "<br/><br/>Sin Otro Particular Saludo a Ud. Muy Atentamente<br/>";
            common.EnviarMail(prestamo.Entidad.Email, "Opcion Crediticia Seleccionada - " + prestamo.Persona.Apellido + ", " + prestamo.Persona.Nombres + " - DNI: " + prestamo.Persona.DNI.ToString(), html, "");
            uat.Status = 200;
            uat.Mensaje = "Prestamo Confirmado Correctamente";
            return uat;
        }
        [HttpPost]
        [Route("SolicitaPrestamo")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MSolicitaPrestamoDTO SolicitaPrestamo([FromBody] MSolicitaPrestamoDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == uat.DNI && x.FechaAltaProvisoria == null && x.Baja == null && x.NOU!=0);
            if (persona == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona Inexistente";
                return uat;
            }
            if (persona.QuiebraHasta>DateTime.Now)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona con Quiebra";
                return uat;
            }
            if (persona.SituacionEspecial ==true)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona con Situacion Especial";
                return uat;
            }
            var entidad = Context.Entidades.Find(uat.EntidadId);
            if (entidad == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Entidad Inexistente";
                return uat;
            }
            else if (entidad.ActivaDisponible==false)
            {
                uat.Status = 500;
                uat.Mensaje = "Entidad No Habilitada";
                return uat;
            }
            var tipo = Context.TiposDescuentos.Find(uat.TipoPrestamoId);
            if (entidad == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Tipo Prestamo Inexistente";
                return uat;
            }
            if (uat.ImporteSolicitado <= 0)
            {
                uat.Status = 500;
                uat.Mensaje = "Debe Especificar Importe";
                return uat;
            }
            if (Context.Prestamos.FirstOrDefault(x=>x.Persona.Id==persona.Id && x.Anulado==null && x.Entidad.Id==entidad.Id && x.EstadoActual.Completado==false && x.Tipo.Id==1)!=null)
            {
                uat.Status = 500;
                uat.Mensaje = "Tiene Un Prestamo En Curso con esta Entidad!!!";
                return uat;
            }
            //if (uat.FotoDNIAnverso == null)
            //{
            //    uat.Status = 500;
            //    uat.Mensaje = "Debe Enviar DNI Anverso";
            //    return uat;
            //}
            //if (uat.FotoDNIReverso == null)
            //{
            //    uat.Status = 500;
            //    uat.Mensaje = "Debe Enviar DNI Reverso";
            //    return uat;
            //}
            //if (uat.FotoSosteniendoDNI == null)
            //{
            //    uat.Status = 500;
            //    uat.Mensaje = "Debe Enviar Foto Sosteniendo DNI";
            //    return uat;
            //}
            //if (uat.FotoSosteniendoDNI == null)
            //{
            //    uat.Status = 500;
            //    uat.Mensaje = "Debe Enviar Foto Sosteniendo DNI";
            //    return uat;
            //}
            Negocio negocio = new Negocio();
            var tabla = negocio.Disponible(persona.LegajoId, persona.DNI, Context,uat.EntidadId);
            if (uat.Precancelaciones != null)
            {
                foreach (var precancelacion in uat.Precancelaciones)
                {
                    var prestamocancela = Context.Prestamos.Find(precancelacion.PrestamoId);
                    if (precancelacion.Precancelar == true)
                    {
                        if (prestamocancela.Entidad.PorcentajeDisponible == 40)
                        {
                            tabla.CuotaMaximoa40 = tabla.CuotaMaximoa40 + precancelacion.ImporteCuota;
                        }
                        else
                        {
                            tabla.CuotaMaximoa30 = tabla.CuotaMaximoa30 + precancelacion.ImporteCuota;
                        }
                    }
                }
            }
            Prestamos prestamo = new Prestamos();
            if (uat.FotoDNIAnverso != null)
            {
                prestamo.DNIFrente = common.imageaByte(common.resizeImage(common.ByteaImage(uat.FotoDNIAnverso), new Size(300, 300)));
            }
            if (uat.FotoDNIReverso != null)
            {
                prestamo.DNIReverso = common.imageaByte(common.resizeImage(common.ByteaImage(uat.FotoDNIReverso), new Size(300, 300)));
            }
            if (uat.FotoSosteniendoDNI != null)
            {
                prestamo.DNIConFoto = common.imageaByte(common.resizeImage(common.ByteaImage(uat.FotoSosteniendoDNI), new Size(300, 300)));
            }

            prestamo.Tipo = tipo;
            prestamo.MontoDisponible30 = tabla.CuotaMaximoa30;
            uat.MontoDisponible = tabla.CuotaMaximoa30;
            uat.RetribucionMensual = tabla.RetribucionMensual;
            prestamo.MontoDisponible40 = tabla.CuotaMaximoa40;
            prestamo.RetribucionBrutaMensual = tabla.RetribucionBruta;
            prestamo.RetribucionMensual = tabla.RetribucionMensual;
            prestamo.DescuentosdeLey = tabla.DescuentosLey;
            prestamo.MontoDeseado = uat.ImporteSolicitado;
            prestamo.CuotasDeseadas = uat.CantidadCuotas;
            prestamo.MontoCuota = uat.MontoCuota;
            if (uat.FirmaOlografica != null)
            {
                prestamo.FirmaOlografica = uat.FirmaOlografica;
            }
            if (entidad.PorcentajeDisponible == 30)
            {
                prestamo.MontoDisponible = prestamo.MontoDisponible30;
            }
            else
            {
                prestamo.MontoDisponible = prestamo.MontoDisponible40;
            }
            if (prestamo.MontoDisponible<0)
            {
                prestamo.MontoDisponible = 0;
            }
            if (prestamo.MontoDisponible+uat.MontoCuotaAmpliado <= 0 && uat.ImporteSolicitado>Convert.ToDecimal( 0.01) && uat.AyudaEconomica==false)
            {
                uat.Status = 500;
                uat.Mensaje = "No Posee Monto Disponible para el Tipo de Prestamo Solicitado!!! " + persona.DNI.ToString();
                return uat;
            }
            prestamo.Entidad = entidad;
            prestamo.LegajoId = persona.LegajoId;
            prestamo.FechaHora = DateTime.Now;
            var personas = Context.Personas.FirstOrDefault(x => x.DNI == persona.DNI && x.FechaAltaProvisoria == null);
            prestamo.Persona = personas;
            prestamo.ULH = personas.Unidad.ULH;
            string parametros = "";
            var recibo = Context.LiquidacionesPersonas.OrderByDescending(x => x.Liquidacion.Periodo).FirstOrDefault(x => x.Persona.Id == persona.Id && x.Liquidacion.Tipo.Principal == true && x.Liquidacion.FechaEmisionRecibo != null);
            parametros = "&personaid=" + persona.Id;
            parametros += "&id=" + recibo.Id.ToString();
            parametros += "&periodoinicial=0";
            parametros += "&periodofinal=0";
            parametros += "&completo=0";
            parametros += "&Provisorio=0";
            prestamo.ReciboHaberes = common.Reporting("RecibosHaberesPersonaULH", parametros, "IMAGE", Context);
            var estado = Context.EstadosPrestamos.Find(3);
            prestamo.EstadoActual = estado;
            Context.Prestamos.Add(prestamo);
            Context.SaveChanges();
            var QRHash = common.Encrypt(prestamo.Id.ToString() + DateTime.Now.ToString(), "MIC");
            var stream = new MemoryStream();
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(QRHash, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);
            qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
            prestamo.QR = stream.ToArray();
            prestamo.Token = QRHash;
            prestamo.FechaHoraSolicitaAutorizacionULH = DateTime.Now;
            if (uat.AyudaEconomica==true)
            {
                prestamo.EstadoActual = Context.EstadosPrestamos.Find(17);
            }
            QRHash = common.Encrypt(prestamo.Id.ToString() + DateTime.Now.ToString(), "JSA");
            prestamo.TokenAutorizacionJSAF = QRHash;
            Context.Prestamos.Update(prestamo);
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
                            Context.PrestamosCertificados.Add(rengloncertificado);
                        }
                    }
                }
            }
            if (uat.Precancelaciones != null)
            {
                foreach (var precancelacion in uat.Precancelaciones)
                {
                    PrestamosPrecancelados precancelado = new PrestamosPrecancelados();
                    var prestamocancela = Context.Prestamos.Find(precancelacion.PrestamoId);
                    precancelado.NumeroConvenio = precancelacion.NumeroConvenio;
                    precancelado.Precancelar = precancelacion.Precancelar;
                    precancelado.Prestamo = prestamo;
                    precancelado.PrestamoCancela = prestamocancela;
                    precancelado.ValorCuota = precancelacion.ImporteCuota;
                    Context.PrestamosPrecancelados.Add(precancelado);
                }
            }
            Context.SaveChanges();
            parametros = "&prestamoid=" + prestamo.Token;
            parametros = parametros + "&ActualizaGrado=0";
            prestamo.LegajoElectronico = common.Reporting("cre_legajo", parametros, "PDF", Context);
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            uat.LegajoElectronico = prestamo.LegajoElectronico;
            uat.PrestamoCGEId = prestamo.Id;
            uat.Unidad = prestamo.Persona.Unidad.Nombre;
            uat.Categoria = prestamo.Persona.Categoria.Nombre;
            uat.Domicilio = prestamo.Persona.Unidad.Calle + " " + prestamo.Persona.Unidad.Numero + " " + prestamo.Persona.Unidad.Localidad + " " + prestamo.Persona.Unidad.Provincia.Nomnre;
            string html = "";
            if (prestamo.Persona.Unidad.ULH.eMail != null)
            {
                html = "<br/>Estimado Encargado de ULH: " + prestamo.Persona.Unidad.ULH.Nombre + "<br/><br/>";
                html += "Nos Agrada Comunicarle que ha recibido en su bandeja de Haberes 2.0 la siguiente solicitud de descuento por Decreto 14/12 segun detalle:<br/><br/>";
                html += "<b>Persona:</b> " + prestamo.Persona.Categoria.Nombre + " " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + " DNI: " + prestamo.Persona.DNI.ToString() + "<br/>";
                html += "<b>Entidad Crediticia:</b> " + prestamo.Entidad.Nombre + "<br/>";
                html += "<b>Importe Solicitado:</b> " + prestamo.MontoDeseado.ToString() + "<br/>";
                html += "<b>Cuota Maxima Mensual Disponible:</b> " + prestamo.MontoDisponible.ToString() + "<br/><br/>";
                html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
                common.EnviarMail(prestamo.Persona.Unidad.ULH.eMail, "Solicitud de Descuento - Causante: " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + " - Entidad: " + prestamo.Entidad.Nombre, html, "");
            }
            if (prestamo.Persona.Email != null)
            {
                html = "<br/>Estimado: " + prestamo.Persona.Categoria.Nombre + " " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + "<br/><br/>";
                html += "Nos Agrada Comunicarle que ha enviado a la ULH que Ud.Pertenece la solicitud de descuento por Decreto 14/12 segun detalle:<br/><br/>";
                html += "<b>Persona:</b> " + prestamo.Persona.Categoria.Nombre + " " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + " DNI: " + prestamo.Persona.DNI.ToString() + "<br/>";
                html += "<b>ULH:</b> " + prestamo.Persona.Unidad.ULH.Nombre + "<br/>";
                html += "<b>Entidad Crediticia:</b> " + prestamo.Entidad.Nombre + "<br/>";
                html += "<b>Importe Solicitado:</b> " + prestamo.MontoDeseado.ToString() + "<br/>";
                html += "<b>Cuota Maxima Mensual Disponible:</b> " + prestamo.MontoDisponible.ToString() + "<br/><br/>";
                html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
                common.EnviarMail(prestamo.Persona.Email, "Solicitud de Descuento - Causante: " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + " - Entidad: " + prestamo.Entidad.Nombre, html, "");
            }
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
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp2, datos.LineaWP, datos.TokenWP, "Click Aqui Para Autorizar: https://haberes20.cge.mil.ar/api/mentidades/aprueba?token=" + prestamo.TokenAutorizacionJSAF, null, null, "", null);
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp2, datos.LineaWP, datos.TokenWP, "Click Aqui Para Rechazar por Fotos y/o Monto Solicitado Incorrectos: https://haberes20.cge.mil.ar/api/mentidades/rechaza?token=" + prestamo.TokenAutorizacionJSAF, null, null, "", null);
            }
            return uat;
        }
        [HttpPost]
        [Route("SolicitaPrestamoAMFAYS")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MSolicitaPrestamoAMFAYSDTO SolicitaPrestamoAMFAYS([FromBody] MSolicitaPrestamoAMFAYSDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == uat.DNI && x.FechaAltaProvisoria == null && x.Baja == null && x.NOU!=0);
            if (persona == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona Inexistente";
                return uat;
            }
            var entidad = Context.Entidades.Find(uat.EntidadId);
            if (entidad == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Entidad Inexistente";
                return uat;
            }
            else if (entidad.ActivaDisponible == false)
            {
                uat.Status = 500;
                uat.Mensaje = "Entidad No Habilitada";
                return uat;
            }
            var tipo = Context.TiposDescuentos.Find(uat.TipoPrestamoId);
            if (entidad == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Tipo Prestamo Inexistente";
                return uat;
            }
            if (uat.ImporteSolicitado <= 0)
            {
                uat.Status = 500;
                uat.Mensaje = "Debe Especificar Importe";
                return uat;
            }
            if (Context.Prestamos.FirstOrDefault(x => x.Persona.Id == persona.Id && x.Anulado == null && x.Entidad.Id == entidad.Id && x.EstadoActual.Completado == false && x.Tipo.Id == 1) != null)
            {
                uat.Status = 500;
                uat.Mensaje = "Tiene Un Prestamo En Curso con esta Entidad!!!";
                return uat;
            }
            Negocio negocio = new Negocio();
            var tabla = negocio.Disponible(persona.LegajoId, persona.DNI, Context);
            if (uat.Precancelaciones != null)
            {
                foreach (var precancelacion in uat.Precancelaciones)
                {
                    var prestamocancela = Context.Prestamos.Find(precancelacion.PrestamoId);
                    if (precancelacion.Precancelar == true)
                    {
                        if (prestamocancela.Entidad.PorcentajeDisponible == 40)
                        {
                            tabla.CuotaMaximoa40 = tabla.CuotaMaximoa40 + precancelacion.ImporteCuota;
                        }
                        else
                        {
                            tabla.CuotaMaximoa30 = tabla.CuotaMaximoa30 + precancelacion.ImporteCuota;
                        }
                    }
                }
            }
            Prestamos prestamo = new Prestamos();
            if (uat.FotoDNIAnverso != null)
            {
                prestamo.DNIFrente = common.imageaByte(common.resizeImage(common.ByteaImage(uat.FotoDNIAnverso), new Size(300, 300)));
            }
            if (uat.FotoDNIReverso != null)
            {
                prestamo.DNIReverso = common.imageaByte(common.resizeImage(common.ByteaImage(uat.FotoDNIReverso), new Size(300, 300)));
            }
            if (uat.FotoSosteniendoDNI != null)
            {
                prestamo.DNIConFoto = common.imageaByte(common.resizeImage(common.ByteaImage(uat.FotoSosteniendoDNI), new Size(300, 300)));
            }

            prestamo.Tipo = tipo;
            prestamo.MontoDisponible30 = tabla.CuotaMaximoa30;
            uat.MontoDisponible = tabla.CuotaMaximoa30;
            uat.RetribucionMensual = tabla.RetribucionMensual;
            prestamo.MontoDisponible40 = tabla.CuotaMaximoa40;
            prestamo.RetribucionBrutaMensual = tabla.RetribucionBruta;
            prestamo.RetribucionMensual = tabla.RetribucionMensual;
            prestamo.DescuentosdeLey = tabla.DescuentosLey;
            prestamo.MontoDeseado = uat.ImporteSolicitado;
            prestamo.CuotasDeseadas = uat.CantidadCuotas;
            prestamo.MontoCuota = uat.MontoCuota;
            if (uat.FirmaOlografica != null)
            {
                prestamo.FirmaOlografica = uat.FirmaOlografica;
            }
            if (entidad.PorcentajeDisponible == 30)
            {
                prestamo.MontoDisponible = prestamo.MontoDisponible30;
            }
            else
            {
                prestamo.MontoDisponible = prestamo.MontoDisponible40;
            }
            if (prestamo.MontoDisponible < 0)
            {
                prestamo.MontoDisponible = 0;
            }
            if (prestamo.MontoDisponible + uat.MontoCuotaAmpliado <= 0 && uat.ImporteSolicitado > Convert.ToDecimal(0.01))
            {
                uat.Status = 500;
                uat.Mensaje = "No Posee Monto Disponible para el Tipo de Prestamo Solicitado!!! " + persona.DNI.ToString();
                return uat;
            }
            prestamo.Entidad = entidad;
            prestamo.LegajoId = persona.LegajoId;
            prestamo.FechaHora = DateTime.Now;
            var personas = Context.Personas.FirstOrDefault(x => x.DNI == persona.DNI && x.FechaAltaProvisoria == null);
            prestamo.Persona = personas;
            prestamo.ULH = personas.Unidad.ULH;
            string parametros = "";
            var recibo = Context.LiquidacionesPersonas.OrderByDescending(x => x.Liquidacion.Periodo).FirstOrDefault(x => x.Persona.Id == persona.Id && x.Liquidacion.Tipo.Principal == true && x.Liquidacion.FechaEmisionRecibo != null);
            parametros = "&personaid=" + persona.Id;
            parametros += "&id=" + recibo.Id.ToString();
            parametros += "&periodoinicial=0";
            parametros += "&periodofinal=0";
            parametros += "&completo=0";
            parametros += "&Provisorio=0";
            prestamo.ReciboHaberes = common.Reporting("RecibosHaberesPersonaULH", parametros, "IMAGE", Context);
            var estado = Context.EstadosPrestamos.Find(3);
            prestamo.EstadoActual = estado;
            Context.Prestamos.Add(prestamo);
            Context.SaveChanges();
            var QRHash = common.Encrypt(prestamo.Id.ToString() + DateTime.Now.ToString(), "MIC");
            var stream = new MemoryStream();
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(QRHash, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);
            qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
            prestamo.QR = stream.ToArray();
            prestamo.Token = QRHash;
            QRHash = common.Encrypt(prestamo.Id.ToString() + DateTime.Now.ToString(), "JSA");
            prestamo.TokenAutorizacionJSAF = QRHash;
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            parametros = "&prestamoid=" + prestamo.Token;
            parametros = parametros + "&ActualizaGrado=0";
            prestamo.LegajoElectronico = common.Reporting("cre_legajo", parametros, "PDF", Context);
            prestamo.FechaHoraSolicitaAutorizacionULH = DateTime.Now;
            Context.Prestamos.Update(prestamo);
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
                            Context.PrestamosCertificados.Add(rengloncertificado);
                        }
                    }
                }
            }
            if (uat.Precancelaciones != null)
            {
                foreach (var precancelacion in uat.Precancelaciones)
                {
                    PrestamosPrecancelados precancelado = new PrestamosPrecancelados();
                    var prestamocancela = Context.Prestamos.Find(precancelacion.PrestamoId);
                    precancelado.NumeroConvenio = precancelacion.NumeroConvenio;
                    precancelado.Precancelar = precancelacion.Precancelar;
                    precancelado.Prestamo = prestamo;
                    precancelado.PrestamoCancela = prestamocancela;
                    precancelado.ValorCuota = precancelacion.ImporteCuota;
                    Context.PrestamosPrecancelados.Add(precancelado);
                }
            }
            Context.SaveChanges();
            uat.LegajoElectronico = prestamo.LegajoElectronico;
            uat.PrestamoCGEId = prestamo.Id;
            uat.CBU = prestamo.Persona.CBU;
            string html = "";
            if (prestamo.Persona.Unidad.ULH.eMail != null)
            {
                html = "<br/>Estimado Encargado de ULH: " + prestamo.Persona.Unidad.ULH.Nombre + "<br/><br/>";
                html += "Nos Agrada Comunicarle que ha recibido en su bandeja de Haberes 2.0 la siguiente solicitud de descuento por Decreto 14/12 segun detalle:<br/><br/>";
                html += "<b>Persona:</b> " + prestamo.Persona.Categoria.Nombre + " " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + " DNI: " + prestamo.Persona.DNI.ToString() + "<br/>";
                html += "<b>Entidad Crediticia:</b> " + prestamo.Entidad.Nombre + "<br/>";
                html += "<b>Importe Solicitado:</b> " + prestamo.MontoDeseado.ToString() + "<br/>";
                html += "<b>Cuota Maxima Mensual Disponible:</b> " + prestamo.MontoDisponible.ToString() + "<br/><br/>";
                html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
                common.EnviarMail(prestamo.Persona.Unidad.ULH.eMail, "Solicitud de Descuento - Causante: " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + " - Entidad: " + prestamo.Entidad.Nombre, html, "");
            }
            if (prestamo.Persona.Email != null)
            {
                html = "<br/>Estimado: " + prestamo.Persona.Categoria.Nombre + " " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + "<br/><br/>";
                html += "Nos Agrada Comunicarle que ha enviado a la ULH que Ud.Pertenece la solicitud de descuento por Decreto 14/12 segun detalle:<br/><br/>";
                html += "<b>Persona:</b> " + prestamo.Persona.Categoria.Nombre + " " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + " DNI: " + prestamo.Persona.DNI.ToString() + "<br/>";
                html += "<b>ULH:</b> " + prestamo.Persona.Unidad.ULH.Nombre + "<br/>";
                html += "<b>Entidad Crediticia:</b> " + prestamo.Entidad.Nombre + "<br/>";
                html += "<b>Importe Solicitado:</b> " + prestamo.MontoDeseado.ToString() + "<br/>";
                html += "<b>Cuota Maxima Mensual Disponible:</b> " + prestamo.MontoDisponible.ToString() + "<br/><br/>";
                html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
                common.EnviarMail(prestamo.Persona.Email, "Solicitud de Descuento - Causante: " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + " - Entidad: " + prestamo.Entidad.Nombre, html, "");
            }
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
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp2, datos.LineaWP, datos.TokenWP, "Click Aqui Para Autorizar: https://haberes20.cge.mil.ar/api/mentidades/aprueba?token=" + prestamo.TokenAutorizacionJSAF, null, null, "", null);
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp2, datos.LineaWP, datos.TokenWP, "Click Aqui Para Rechazar por Fotos y/o Monto Solicitado Incorrectos: https://haberes20.cge.mil.ar/api/mentidades/rechaza?token=" + prestamo.TokenAutorizacionJSAF, null, null, "", null);
            }
            return uat;
        }
        //[HttpPost]
        //[Route("ResetTesting")]
        //[EnableCors("CorsPolicy")]
        //[AllowAnonymous]
        //public MResetTestingDTO ResetTesting([FromBody] MResetTestingDTO uat)
        //{
        //    var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
        //    if (Uat == null)
        //    {
        //        uat.Status = 500;
        //        uat.Mensaje = "UAT Invalida";
        //        return uat;
        //    }
        //    uat.Status = 200;
        //    var prestamo = Context.Prestamos.Find(1756028);
        //    var estado = Context.EstadosPrestamos.Find(4);
        //    prestamo.EstadoActual = estado;
        //    Context.Prestamos.Update(prestamo);
        //    Context.SaveChanges();
        //    return uat;
        //}

        [HttpPost]
        [Route("AnulaPrestamo")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MAnulaPrestamoDTO AnulaPrestamo([FromBody] MAnulaPrestamoDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var prestamo = Context.Prestamos.Find(uat.PrestamoId);
            if (prestamo == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Prestamo Inexistente";
                return uat;
            }
            if (prestamo.Anulado != null)
            {
                uat.Status = 500;
                uat.Mensaje = "Prestamo Anulado Con Anterioridad";
                return uat;
            }
            prestamo.Anulado = DateTime.Now;
            prestamo.EstadoActual = Context.EstadosPrestamos.Find(12);
            prestamo.MotivoRechazo = "Anulado Por El Causante";
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            uat.Status = 200;
            uat.Mensaje = "Prestamo Anulado Correctamente";
            return uat;
        }
        [HttpPost]
        [Route("TraeDisponible")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraeDisponibleDTO TraeDisponible([FromBody] MTraeDisponibleDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            Negocio negocio = new Negocio();
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == uat.DNI && x.FechaAltaProvisoria == null);
            if (persona == null)
            {
                uat.Status = 500;
                uat.Mensaje = "DNI Invalido";
                return uat;
            }
            uat.FechaIngreso = persona.FechaIngreso;
            uat.FechaNacimiento = persona.FechaNacimiento;
            uat.TipoPersona = persona.Categoria.Escalafon.Tipo.Nombre;
            var tabla = negocio.Disponible(persona.LegajoId, persona.DNI, Context);
            if (uat.Precancelaciones != null)
            {
                foreach (var precancelacion in uat.Precancelaciones)
                {
                    var prestamocancela = Context.Prestamos.Find(precancelacion.PrestamoId);
                    if (precancelacion.Precancelar == true)
                    {
                        if (prestamocancela.Entidad.PorcentajeDisponible == 40)
                        {
                            tabla.CuotaMaximoa40 = tabla.CuotaMaximoa40 + precancelacion.ImporteCuota;
                        }
                        else
                        {
                            tabla.CuotaMaximoa30 = tabla.CuotaMaximoa30 + precancelacion.ImporteCuota;
                        }
                    }
                }
            }
            uat.DisponibleAyudaEconomica = tabla.MontoAutorizado30 * Convert.ToDecimal(.3);
            if (Context.Prestamos.Count(x=>x.Persona.Id==persona.Id && x.Entidad.Id==Uat.Persona.Entidad.Id && x.Anulado==null)==0)
            {
                uat.TienePrestamos = false;
            }
            else
            {
                uat.TienePrestamos = true;
            }
            uat.Status = 200;
            uat.Disponible = tabla.CuotaMaximoa30;
            if (uat.Disponible <= 0)
            {
                uat.Mensaje = "Sin Monto Disponible ";
                uat.Disponible = 0;
                uat.Status = 500;
                return uat;
            }
            return uat;
        }
        [HttpPost]
        [Route("TraeDatosPersona")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MDatosPersonaDTO TraeDatosPersona([FromBody] MDatosPersonaDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var persona = Context.Personas.OrderBy(x=>x.Baja).FirstOrDefault(x => x.DNI == uat.DNI && x.FechaAltaProvisoria==null);
            if (persona == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona Inexistente";
                return uat;
            }
            uat.Apellido = persona.Apellido;
            uat.Categoria = persona.Categoria.Nombre;
            uat.Celular = persona.Celular;
            uat.CUIL = Convert.ToInt64(persona.Cuil);
            uat.eMail = persona.Email;
            uat.FechaNacimiento = persona.FechaNacimiento;
            uat.FechaIngreso = persona.FechaIngreso;
            uat.Mensaje = "Persona Ok";
            uat.Nombres = persona.Nombres;
            uat.NOU = persona.NOU;
            uat.Unidad = persona.Unidad.Nombre;
            uat.Status = 200;
            return uat;
        }
        [HttpPost]
        [Route("TraeDatosPersona20")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MDatosPersonaDTO TraeDatosPersona20([FromBody] MDatosPersonaDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var persona = Context.Personas.FirstOrDefault(x => x.Email == uat.eMail);
            if (persona == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona Inexistente";
                return uat;
            }
            uat.Apellido = persona.Apellido;
            uat.Categoria = persona.Categoria.Nombre;
            uat.Celular = persona.Celular;
            uat.CUIL = Convert.ToInt64(persona.Cuil);
            uat.eMail = persona.Email;
            uat.FechaNacimiento = persona.FechaNacimiento;
            uat.FechaIngreso = persona.FechaIngreso;
            uat.Mensaje = "Persona Ok";
            uat.Nombres = persona.Nombres;
            uat.DNI = Convert.ToInt32(persona.DNI);
            uat.NOU = persona.NOU;
            uat.Unidad = persona.Unidad.Nombre;
            uat.Status = 200;
            return uat;
        }
        [HttpPost]
        [Route("ConsultaEstadoPrestamo")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MEstadoPrestamoDTO ConsultaEstadoPrestamo([FromBody] MEstadoPrestamoDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var prestamo = Context.Prestamos.Find(uat.PrestamoCGEId);
            if (prestamo == null || prestamo.Entidad.Id != Uat.Persona.Entidad.Id)
            {
                uat.Status = 500;
                uat.Mensaje = "Prestamo Invalido o Inexistente";
                return uat;
            }
            uat.EstadoId = prestamo.EstadoActual.Id;
            uat.FechaAnulado = prestamo.Anulado;
            if (prestamo.MontoAprobado > 0)
            {
                uat.Capital = prestamo.MontoAprobado;
                uat.MontoCuota = prestamo.MontoCuota;
                uat.CantidadCuotas = prestamo.CuotasAprobadas;
            }
            else
            {
                uat.Capital = prestamo.MontoDeseado;
                uat.MontoCuota = prestamo.MontoCuota;
                uat.CantidadCuotas = prestamo.CuotasDeseadas;
            }
            return uat;
        }
        [HttpPost]
        [Route("ActualizaLegajoEntidad")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MActualizaLegajoEntidadDTO ActualizaLegajoEntidad([FromBody] MActualizaLegajoEntidadDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var prestamo = Context.Prestamos.Find(uat.PrestamoCGEId);
            if (prestamo == null || prestamo.Entidad.Id != Uat.Persona.Entidad.Id)
            {
                uat.Status = 500;
                uat.Mensaje = "Prestamo Invalido o Inexistente";
                return uat;
            }
            prestamo.LegajoEntidad = uat.LegajoEntidad;
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            return uat;
        }
        [HttpPost]
        [Route("TraeDatosPersonaToken")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MDatosPersonaDTO TraeDatosPersonaToken([FromBody] MDatosPersonaDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == uat.DNI);
            if (persona == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona Inexistente";
                return uat;
            }
            uat.Apellido = persona.Apellido;
            uat.Categoria = persona.Categoria.Nombre;
            uat.Celular = persona.Celular;
            uat.CUIL = Convert.ToInt64(persona.Cuil);
            uat.eMail = persona.Email;
            uat.FechaNacimiento = persona.FechaNacimiento;
            uat.FechaIngreso = persona.FechaIngreso;
            uat.Mensaje = "Persona Ok";
            uat.Nombres = persona.Nombres;
            uat.NOU = persona.NOU;
            uat.Unidad = persona.Unidad.Nombre;
            uat.Status = 200;
            persona.Token = uat.Token;
            Context.Personas.Update(persona);
            Context.SaveChanges();
            return uat;
        }
        [HttpPost]
        [Route("TraeDatosPersonaToken20")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MDatosPersonaDTO TraeDatosPersonaToken20([FromBody] MDatosPersonaDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var persona = Context.Personas.FirstOrDefault(x => x.Email == uat.eMail);
            if (persona == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona Inexistente";
                return uat;
            }
            uat.Apellido = persona.Apellido;
            uat.Categoria = persona.Categoria.Nombre;
            uat.Celular = persona.Celular;
            uat.CUIL = Convert.ToInt64(persona.Cuil);
            uat.eMail = persona.Email;
            uat.FechaNacimiento = persona.FechaNacimiento;
            uat.FechaIngreso = persona.FechaIngreso;
            uat.Mensaje = "Persona Ok";
            uat.Nombres = persona.Nombres;
            uat.NOU = persona.NOU;
            uat.DNI = Convert.ToInt32(persona.DNI);
            uat.Unidad = persona.Unidad.Nombre;
            uat.Sexo = persona.Sexo.Nombre;
            uat.Genero = persona.Sexo.Nombre;
            uat.Nacionalidad = "ARGENTINO";
            uat.TipoDocumento = persona.TipoDocumento.Nombre;
            uat.EstadoCivil = persona.EstadoCivil.Nombre;
            uat.Status = 200;
            if ((DateTime.Now > persona.TokenExpira || persona.TokenExpira == null) || persona.EntidadToken.Id != Uat.Persona.Entidad.Id)
            {
                persona.Token = uat.Token;
                persona.TokenExpira = DateTime.Now.AddDays(1);
                persona.EntidadToken = Uat.Persona.Entidad;
                Context.Personas.Update(persona);
                Context.SaveChanges();
            }
            uat.Token = persona.Token;
            uat.TipoPersona = persona.Categoria.Escalafon.Tipo.Nombre;
            return uat;
        }
        [HttpPost]
        [Route("VerificaTokenPersona")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MDatosPersonaDTO VerificaTokenPersona([FromBody] MDatosPersonaDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == uat.DNI);
            if (persona == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona Inexistente";
                return uat;
            }
            if (persona.Token != uat.Token)
            {
                uat.Status = 500;
                uat.Mensaje = "Token Invalido";
                return uat;
            }
            uat.Status = 200;
            return uat;
        }
        [HttpPost]
        [Route("VerificaTokenPersona20")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MDatosPersonaDTO VerificaTokenPersona20([FromBody] MDatosPersonaDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var persona = Context.Personas.FirstOrDefault(x => x.Email == uat.eMail);
            if (persona == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona Inexistente";
                return uat;
            }
            if (persona.Token != uat.Token)
            {
                uat.Status = 500;
                uat.Mensaje = "Token Invalido";
                return uat;
            }
            uat.Status = 200;
            return uat;
        }
        [HttpPost]
        [Route("TraeDatosCampana")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraeDatosCampanaDTO TraeDatosCampana([FromBody] MTraeDatosCampanaDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            List<MCampanaRenglonesDTO> renglones = new List<MCampanaRenglonesDTO>();
            var personas = Context.Personas.Where(x => (x.Categoria.Id==uat.GradoId || uat.GradoId==0) && (x.Unidad.Id == uat.UnidadId || uat.UnidadId == 0) && (x.Unidad.Provincia.Id == uat.ProvinciaId || uat.ProvinciaId == 0) && x.Baja == null && x.FechaAltaProvisoria == null && (x.QuiebraHasta == null || x.QuiebraHasta < DateTime.Now) && x.SituacionEspecial == false && x.Email != null && Context.Prestamos.Count(z => z.Persona.Id == x.Id && z.Entidad.Id == Uat.Persona.Entidad.Id) > 0).OrderBy(x=>x.DNI).ToList();
            Negocio negocio = new Negocio();
            renglones = negocio.MultiplesDisponibles(personas,Context,uat.MinimoDisponible,uat.MaximoDisponible);
            uat.CantidadProvincias = renglones.GroupBy(x => x.ProvinciaId).Count();
            uat.CantidadUnidades = renglones.GroupBy(x => x.UnidadId).Count();
            uat.Renglones = renglones;
            uat.Status = 200;
            return uat;
        }

        [HttpPost]
        [Route("TraeDatosCampanaAproximados")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraeDatosCampanaDTO TraeDatosCampanaAproximados([FromBody] MTraeDatosCampanaDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            List<MCampanaRenglonesDTO> renglones = new List<MCampanaRenglonesDTO>();
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Id == 1 && x.FechaEmisionRecibo != null);
            var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id==liquidacion.Id && (x.Unidad.Id == uat.UnidadId || uat.UnidadId == 0) && (x.Unidad.Provincia.Id == uat.ProvinciaId || uat.ProvinciaId == 0) && x.Persona.Baja == null && x.Persona.FechaAltaProvisoria == null && (x.Persona.QuiebraHasta == null || x.Persona.QuiebraHasta < DateTime.Now)  && x.Persona.SituacionEspecial == false && x.Persona.Email != null).OrderBy(x => x.Persona.DNI).Select(x=> new PersonaDTO { Id=x.Id }).ToList();
            Negocio negocio = new Negocio();
            renglones = negocio.MultiplesDisponiblesAproximados(personas, Context, uat.MinimoDisponible, uat.MaximoDisponible);
            uat.CantidadProvincias = renglones.GroupBy(x => x.ProvinciaId).Count();
            uat.CantidadUnidades = renglones.GroupBy(x => x.UnidadId).Count();
            uat.Renglones = renglones;
            uat.Status = 200;
            return uat;
        }
        [HttpPost]
        [Route("TraeListaPersonas")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraeListarPersonasDTO TraeListaPersonas([FromBody] MTraeListarPersonasDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            List<MPersonasRenglonesDTO> renglones = new List<MPersonasRenglonesDTO>();
            var personas = Context.Personas.Where(x => ((x.Apellido.Contains(uat.Apellido) && x.Nombres.Contains(uat.Nombres) && uat.DNI == 0) || (x.DNI==uat.DNI && uat.DNI>0))  && x.FechaAltaProvisoria == null).Take(10);
            foreach (var persona in personas)
            {
                MPersonasRenglonesDTO renglon = new MPersonasRenglonesDTO();
                renglon.Apellido = persona.Apellido;
                renglon.DNI = persona.DNI;
                renglon.Nombres = persona.Nombres;
                switch (persona.Categoria.Escalafon.Tipo.Nombre)
                {
                    case "Militares":
                        renglon.TipoPersona = "Militar Ejercito";
                        break;
                    case "Docentes":
                        renglon.TipoPersona = "Civil Ejercito";
                        break;
                    case "Civiles":
                        renglon.TipoPersona = "Civil Ejercito";
                        break;
                    case "Soldados":
                        renglon.TipoPersona = "Soldado Ejercito";
                        break;
                }
                renglones.Add(renglon);
            }
            uat.Renglones = renglones;
            uat.Status = 200;
            return uat;
        }
        [HttpPost]
        [Route("TraeDatosScoring")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MDatosScoringDTO TraeDatosScoring([FromBody] MDatosScoringDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var persona = Context.Personas.OrderBy(x=>x.Baja).FirstOrDefault(x => x.DNI==uat.DNI && x.FechaAltaProvisoria==null);
            if (persona==null)
            {
                uat.Status = 500;
                uat.Mensaje = "DNI No Perteneciente a Socio Activo";
                return uat;
            }
            if (persona==null)
            {
                uat.Status = 200;
                uat.Mensaje = "Persona no habilitada para Scoring";
                return uat;
            }
            MDatosScoringDTO renglon = new MDatosScoringDTO();
            if (persona.Baja==null)
            {
                Negocio negocio = new Negocio();
                var tabla = negocio.Disponible(persona.LegajoId, uat.DNI, Context);
                renglon.OtrosPrestamos = tabla.ConceptosAfectaddos30;
                renglon.Embargos = tabla.OtrosConceptosAfectaddos;
                renglon.Disponible = tabla.CuotaMaximoa30;
            }
            renglon.Apellido = persona.Apellido;
            renglon.DNI = uat.DNI;
            renglon.Nombres = persona.Nombres;
            renglon.FechaBajaActualizada = persona.FechaBajaActualizada;
            renglon.Baja = persona.Baja;
            renglon.Categoria = persona.Categoria.Nombre;
            renglon.Quiebra = (persona.QuiebraHasta == null || persona.QuiebraHasta < DateTime.Now) ? false : true;
            renglon.FechaNacimiento = persona.FechaNacimiento;
            renglon.FechaIngreso = persona.FechaIngreso;
            renglon.SituacionEspecial = persona.SituacionEspecial;
            renglon.CBU=persona.CBU;
            renglon.Foto = persona.Foto;
            var ultimaliquidacion = Context.LiquidacionesPersonas.OrderByDescending(x => x.Liquidacion.Periodo).FirstOrDefault(x => x.Persona.DNI == renglon.DNI && x.Liquidacion.FechaBaja == null && x.Liquidacion.Tipo.Id == 1 && x.Liquidacion.FechaPublicacionDGAF!=null);
            if (ultimaliquidacion != null)
            {
                renglon.UltimaLiquidacion = ultimaliquidacion.Liquidacion.Nombre;
            }
            renglon.FechaUltimoRecibo = ultimaliquidacion.Liquidacion.FechaEmisionRecibo;
            switch (persona.Categoria.Escalafon.Tipo.Nombre)
            {
                case "Militares":
                    renglon.TipoPersona = "Militar Ejercito";
                    break;
                case "Docentes":
                    renglon.TipoPersona = "Civil Ejercito";
                    break;
                case "Civiles":
                    renglon.TipoPersona = "Civil Ejercito";
                    break;
                case "Soldados":
                    renglon.TipoPersona = "Soldado Ejercito";
                    break;
            }
            renglon.Status = 200;
            return renglon;
        }
        [HttpPost]
        [Route("TraeDatosDisponibles")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MDatosScoringDTO TraeDatosDisponibles([FromBody] MDatosScoringDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == uat.DNI && x.FechaAltaProvisoria == null);
            MDatosScoringDTO renglon = new MDatosScoringDTO();
            if (persona == null)
            {
                renglon.Apellido = "Persona Inexistente";
                renglon.Baja = DateTime.Now;
                renglon.TipoPersona = "No Pertenece a Ejercito";
            }
            else
            { 
                Negocio negocio = new Negocio();
                var tabla = negocio.Disponible(persona.LegajoId, uat.DNI, Context);
                renglon.Apellido = persona.Apellido;
                renglon.DNI = uat.DNI;
                renglon.Nombres = persona.Nombres;
                renglon.Disponible = tabla.CuotaMaximoa30;
                if (renglon.Disponible<0)
                {
                    renglon.Disponible = 0;
                }
                renglon.Baja = persona.Baja;
                renglon.Categoria = persona.Categoria.Nombre;
                //renglon.Telefono = persona.Telefono;
                //renglon.Mail = persona.Email;
                renglon.OtrosPrestamos = tabla.ConceptosAfectaddos30;
                renglon.Quiebra = (persona.QuiebraHasta == null || persona.QuiebraHasta < DateTime.Now) ? false : true;
                renglon.SituacionEspecial = persona.SituacionEspecial;
                renglon.Embargos = tabla.OtrosConceptosAfectaddos;
                renglon.Foto = persona.Foto;
                switch (persona.Categoria.Escalafon.Tipo.Nombre)
                {
                    case "Militares":
                        renglon.TipoPersona = "Militar Ejercito";
                        break;
                    case "Docentes":
                        renglon.TipoPersona = "Civil Ejercito";
                        break;
                    case "Civiles":
                        renglon.TipoPersona = "Civil Ejercito";
                        break;
                    case "Soldados":
                        renglon.TipoPersona = "Soldado Ejercito";
                        break;
                }
            }
            renglon.Status = 200;
            return renglon;
        }
        [HttpPost]
        [Route("TraeDatosDisponiblesMultiples")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MDatosDisponiblesDTO TraeDatosDisponiblesMultiples([FromBody] MDatosDisponiblesDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            Negocio negocio = new Negocio();
            uat.Lista = negocio.MultiplesDisponiblesExcel(uat.Lista, Context);
            uat.Status = 200;
            return uat;
        }
        [HttpPost]
        [Route("ActualizaValoresPrestamo")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MActualizaValoresPrestamoDTO ActualizaValoresPrestamo([FromBody] MActualizaValoresPrestamoDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var prestamo = Context.Prestamos.Find(uat.PrestamoId);
            if (prestamo==null)
            {
                uat.Status= 500;
                uat.Mensaje = "UAT Invalida";
            }
            if (prestamo.EstadoActual.Id>=3 && prestamo.EstadoActual.Id<=5 && prestamo.Anulado==null || prestamo.Entidad.Id==3)
            {
                prestamo.MontoAprobado = uat.ImportePrestado;
                prestamo.MontoDeseado = uat.ImportePrestado;
                prestamo.MontoCuota = uat.ImporteCuota;
                prestamo.CuotasAprobadas = uat.CantidadCuota;
                prestamo.CuotasDeseadas = uat.CantidadCuota;
                Context.Prestamos.Update(prestamo);
                Context.SaveChanges();
                uat.Status = 200;
                uat.Mensaje = "Ok";
                if (prestamo.Persona.Email != null)
                {
                    string html = "";
                    html = "<br/>Estimado: " + prestamo.Persona.Categoria.Nombre + " " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + "<br/><br/>";
                    html += "Nos Agrada Comunicarle que la entidad "+prestamo.Entidad.Nombre+" ha actualizado los parametros de su solicitud segun detalle:<br/><br/>";
                    html += "<b>Persona:</b> " + prestamo.Persona.Categoria.Nombre + " " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + " DNI: " + prestamo.Persona.DNI.ToString() + "<br/>";
                    html += "<b>Entidad Crediticia:</b> " + prestamo.Entidad.Nombre + "<br/>";
                    html += "<b>Importe Solicitado:</b> " + prestamo.MontoDeseado.ToString() + "<br/>";
                    html += "<b>Cantidad de Cuotas:</b> " + prestamo.CuotasAprobadas.ToString() + "<br/><br/>";
                    html += "<b>Monto de Cuota:</b> " + prestamo.MontoCuota.ToString() + "<br/><br/>";
                    html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
                    common.EnviarMail(prestamo.Persona.Email, "Actualizacion de Parametros de Descuento - Causante: " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + " - Entidad: " + prestamo.Entidad.Nombre, html, "");
                }
            }
            else
            {
                uat.Status = 500;
                uat.Mensaje = "Prestamo Con Estado No Cancelable";
            }
            return uat;
        }
        [HttpPost]
        [Route("RetrocedePrestamo")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MRetrocedePrestamoDTO RetrocedePrestamo([FromBody] MRetrocedePrestamoDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var prestamo = Context.Prestamos.Find(uat.PrestamoId);
            if (prestamo == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
            }
            prestamo.EstadoActual = Context.EstadosPrestamos.Find(5);
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            uat.Status = 200;
            uat.Mensaje = "Ok";
            if (prestamo.Persona.Email != null)
            {
                string html = "";
                html = "<br/>Estimado: " + prestamo.Persona.Categoria.Nombre + " " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + "<br/><br/>";
                html += "Nos Agrada Comunicarle que la entidad " + prestamo.Entidad.Nombre + " ha actualizado el estado de su solicitud con el objeto de actualizar los parametros del mismo segun detalle:<br/><br/>";
                html += "<b>Persona:</b> " + prestamo.Persona.Categoria.Nombre + " " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + " DNI: " + prestamo.Persona.DNI.ToString() + "<br/>";
                html += "<b>Entidad Crediticia:</b> " + prestamo.Entidad.Nombre + "<br/>";
                html += "Recibira otro correo cuando estos parametros hayan sido actualizados.<br/><br/>";
                html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
                common.EnviarMail(prestamo.Persona.Email, "Actualizacion de Estado de Descuento - Causante: " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + " - Entidad: " + prestamo.Entidad.Nombre, html, "");
            }
            return uat;
        }
        [HttpPost]
        [Route("TraeDatosCumpleanos")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraeDatosCumpleanosDTO TraeDatosCumpleanos([FromBody] MTraeDatosCumpleanosDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            List<MCumpleanosRenglonesDTO> renglones = new List<MCumpleanosRenglonesDTO>();
            var personas = Context.Personas.Where(x => x.FechaNacimiento.Day==DateTime.Today.Day && x.FechaNacimiento.Month==DateTime.Today.Month && x.Baja == null && x.FechaAltaProvisoria == null && (x.QuiebraHasta == null || x.QuiebraHasta<DateTime.Now) && x.SituacionEspecial == false && x.Email != null && Context.Prestamos.Count(z => z.Persona.Id == x.Id && z.Entidad.Id == Uat.Persona.Entidad.Id) > 0);
            Negocio negocio = new Negocio();
            foreach (var persona in personas)
            {
                var tabla = negocio.Disponible(persona.LegajoId, persona.DNI, Context);
                    MCumpleanosRenglonesDTO renglon = new MCumpleanosRenglonesDTO();
                    renglon.Apellido = persona.Apellido;
                    renglon.DNI = persona.DNI;
                    renglon.eMail = persona.Email;
                    renglon.Nombres = persona.Nombres;
                 //   renglon.Celular = persona.Celular;
                    if (persona.Unidad.Provincia!=null)
                    {
                        renglon.Provincia = persona.Unidad.Provincia.Nomnre;

                    }
                renglon.Unidad = persona.Unidad.Nombre;
                    switch (persona.Categoria.Escalafon.Tipo.Nombre)
                    {
                        case "Militares":
                            renglon.TipoPersona = "Militar Ejercito";
                            break;
                        case "Docentes":
                            renglon.TipoPersona = "Civil Ejercito";
                            break;
                        case "Civiles":
                            renglon.TipoPersona = "Civil Ejercito";
                            break;
                        case "Soldados":
                            renglon.TipoPersona = "Soldado Ejercito";
                            break;
                    }
                    renglones.Add(renglon);
            }
            uat.CantidadProvincias = renglones.GroupBy(x => x.Provincia).Count();
            uat.CantidadUnidades = renglones.GroupBy(x => x.Unidad).Count();
            uat.Renglones = renglones;
            uat.Status = 200;
            return uat;
        }
        [HttpPost]
        [Route("TraePrecancelaciones")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MTraePrecancelacionesDTO TraePrecancelaciones([FromBody] MTraePrecancelacionesDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == uat.DNI && x.Baja==null && x.FechaAltaProvisoria==null);
            if (persona == null)
            {
                uat.Status = 500;
                uat.Mensaje = "DNI Invalido";
                return uat;
            }
            int cabeceraid = Context.DescuentosMensuales.OrderByDescending(x=>x.FechaHoraAprobacion).FirstOrDefault(x => x.Entidad.Id == Uat.Persona.Entidad.Id && x.FechaHoraAprobacion != null).Id;
            uat.Precancelaciones = Context.Prestamos.Where(x => 
                                            x.Entidad.Id==Uat.Persona.Entidad.Id && 
                                            x.Tipo.Id!=2 && x.Persona.Id == persona.Id && 
                                            x.Entidad.PorcentajeDisponible == 30 
                                            && x.Anulado == null 
                                            && (x.EstadoActual.Id == 6 || (x.EstadoActual.Id == 8 && Context.DescuentosMensualesRenglones.Count(z => z.Prestamo.Id == x.Id && z.ConceptoDescuento.SubCodigo != "A" && z.Cabecera.Id == cabeceraid) > 0) || x.EstadoActual.Id == 16 || x.EstadoActual.Id == 11))
                .Select(x=> new MPrecancelacionesDTO { Entidad = x.Entidad.Nombre, ImporteCuota = x.MontoCuota, NumeroConvenio = x.NumeroConvenioEntidad, PrestamoId = x.Id }).ToList();
            uat.Status = 200;
            return uat;
        }
        [HttpPost]
        [Route("TraeTransferidos")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MPrestamosTransferidosDTO TraeTransferidos([FromBody] MPrestamosTransferidosDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var transferidos = Context.Prestamos.Where(x => x.Entidad.Id == Uat.Persona.Entidad.Id && x.FirmaOlografica != null && Convert.ToDateTime(x.FechaTransferido).Date >= uat.Desde && Convert.ToDateTime(x.FechaTransferido).Date <= uat.Hasta && x.EstadoActual.Completado == true);
            uat.CantidadTransferido = transferidos.Count();
            uat.ImporteTransferido = transferidos.Sum(x => x.MontoAprobado);
            uat.Status = 200;
            return uat;
        }
        [HttpPost]
        [Route("CompruebaBajas")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MDatosBajasDTO CompruebaBajas([FromBody] MDatosBajasDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == uat.DNI && x.FechaAltaProvisoria == null);
            Negocio negocio = new Negocio();
            MDatosBajasDTO renglon = new MDatosBajasDTO();
            renglon.Apellido = persona.Apellido;
            renglon.DNI = uat.DNI;
            renglon.Nombres = persona.Nombres;
            renglon.Baja = persona.Baja;
            renglon.Categoria = persona.Categoria.Nombre;
            //renglon.Telefono = persona.Telefono;
         //   renglon.Mail = persona.Email;
            renglon.Categoria = persona.Categoria.Nombre;
            renglon.FechaNacimiento = persona.FechaNacimiento;
            var ultimo = Context.LiquidacionesRenglones.OrderByDescending(x => x.Liquidacion.Periodo).FirstOrDefault(x => x.Persona.Persona.Id == persona.Id && x.Liquidacion.Tipo.Id == 1 && x.Concepto.Signo==1 && x.Liquidacion.FechaPublicacionDGAF!=null);
            if (ultimo!=null)
            {
                renglon.UltimoHaber = ultimo.Liquidacion.Nombre;
            }
            if (persona.TipoBaja!=null)
            {
                renglon.TipoBaja = persona.TipoBaja.Nombre;
            }
            switch (persona.Categoria.Escalafon.Tipo.Nombre)
            {
                case "Militares":
                    renglon.TipoPersona = "Militar Ejercito";
                    break;
                case "Docentes":
                    renglon.TipoPersona = "Civil Ejercito";
                    break;
                case "Civiles":
                    renglon.TipoPersona = "Civil Ejercito";
                    break;
                case "Soldados":
                    renglon.TipoPersona = "Soldado Ejercito";
                    break;
            }
            renglon.Status = 200;
            return renglon;
        }
        [AllowAnonymous]
        [Route("TraeImagen")]
        public IActionResult TraeImagen(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            var stream = System.IO.File.OpenRead("/images/imagen"+Id.ToString()+".jpeg");
            return File(stream, "image/jpeg");
        }

        [AllowAnonymous]
        [Route("Aprueba")]
        public IActionResult Aprueba(string token)
        {
            var prestamo = Context.Prestamos.FirstOrDefault(x => x.Token == token || x.TokenAutorizacionJSAF == token);
            var stream = System.IO.File.OpenRead("c:/inetpub/wwwroot/images/error.png");
            if (prestamo!=null)
            {
                if (prestamo.EstadoActual==Context.EstadosPrestamos.Find(3))
                {
                    prestamo.EstadoActual = Context.EstadosPrestamos.Find(4);
                    prestamo.FechaAprobado = DateTime.Now;
                    if (prestamo.Token == token)
                    {
                        prestamo.AprobadorULH = prestamo.Persona.Unidad.ULH.EncULH;
                    }
                    else
                    {
                        prestamo.AprobadorULH = prestamo.Persona.Unidad.ULH.JefeSAF;
                    }
                    Context.Prestamos.Update(prestamo);
                    Context.SaveChanges();
                    stream = System.IO.File.OpenRead("c:/inetpub/wwwroot/images/autorizado.png");
                }
                else
                {
                    stream = System.IO.File.OpenRead("c:/inetpub/wwwroot/images/autorizadoanteriormente.png");
                    return File(stream, "image/jpeg");
                }
                string html = "";
                html += "<br/>Estimado: <b>" + prestamo.Persona.Grado + " " + prestamo.Persona.Apellido + ", " + prestamo.Persona.Nombres + "</b><br/><br/>";
                html += "Nos da agrado Comunicarle que se ha emitido el certificado correspondiente a la Solicitud de Prestamo formulada por la ULH a la que Ud Pertenece: <b>" + prestamo.Persona.Unidad.ULH.Nombre + "</b><br/><br/>";
                html += "<b>Monto Solicitado:</b> " + prestamo.MontoDeseado.ToString() + "<br/>";
                html += "<b>Monto Maximo Cuota Mensual:</b> " + prestamo.MontoDisponible.ToString() + "<br/><br/>";
                html += "En breve Recibira un Mail de la Entidad: <b>" + prestamo.Entidad.Nombre + "</b> con las opciones crediticias disponibles <br/>";
                html += "Por Favor ante cualquier duda Comunicarse con su ULH a la brevedad.<br/><br/>";
                html += "Sin Otro Particular Saludo a Ud. Muy Atentamente<br/>";
                common.EnviarMail(prestamo.Persona.Email, "Emision de Certificado Completada ", html, "");
                html = "<br/>Estimado: <b>" + prestamo.Entidad.Nombre + "</b><br/><br/>";
                html += "Nos da agrado Comunicarle que se ha emitido el certificado correspondiente a la Solicitud de Prestamo formulada por el causante pertenciente a la ULH: <b>" + prestamo.Persona.Unidad.ULH.Nombre + "</b><br/><br/>";
                html += "<b>Persona: " + prestamo.Persona.Grado + " " + prestamo.Persona.Apellido + ", " + prestamo.Persona.Nombres + " - DNI: " + prestamo.Persona.DNI.ToString() + "</b><br/>";
                html += "<b>Monto Solicitado: " + prestamo.MontoDeseado.ToString() + "</b><br/>";
                html += "<b>Monto Maximo Cuota Mensual: " + prestamo.MontoDisponible.ToString() + "</b><br/><br/>";
                html += "Por Favor ante cualquier duda Comunicarse con dicha ULH a la brevedad.<br/><br/>";
                html += "Sin Otro Particular Saludo a Ud. Muy Atentamente<br/>";
                common.EnviarMail(prestamo.Entidad.Email, "Emision de Certificado Completada - " + prestamo.Persona.Apellido + ", " + prestamo.Persona.Nombres + " - DNI: " + prestamo.Persona.DNI.ToString(), html, "");
                var datos = Context.DatosBNA.FirstOrDefault();
                string texto = "Solicitud de Descuento Autorizada Correctamente!!! Causante: " + prestamo.Persona.Apellido + ", " + prestamo.Persona.Nombres;
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp1, datos.LineaWP, datos.TokenWP,texto, "https:///www.cge.mil.ar/images/autorizado.png", null, null, null);
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp2, datos.LineaWP, datos.TokenWP, texto, "https:///www.cge.mil.ar/images/autorizado.png", null, null, null);
            }
            return File(stream, "image/jpeg");
        }
        [AllowAnonymous]
        [Route("Rechaza")]
        public IActionResult Rechaza(string token)
        {
            var prestamo = Context.Prestamos.FirstOrDefault(x => x.Token == token || x.TokenAutorizacionJSAF==token);
            var stream = System.IO.File.OpenRead("c:/inetpub/wwwroot/images/error.png");
            if (prestamo != null)
            {
                if (prestamo.EstadoActual == Context.EstadosPrestamos.Find(3))
                {
                    prestamo.EstadoActual = Context.EstadosPrestamos.Find(2);
                    if (prestamo.Token==token)
                    {
                        prestamo.AprobadorULH = prestamo.Persona.Unidad.ULH.EncULH;
                    }
                    else
                    {
                        prestamo.AprobadorULH = prestamo.Persona.Unidad.ULH.JefeSAF;
                    }
                    Context.Prestamos.Update(prestamo);
                    Context.SaveChanges();
                    stream = System.IO.File.OpenRead("c:/inetpub/wwwroot/images/rechazado.png");
                }
                else
                {
                    stream = System.IO.File.OpenRead("c:/inetpub/wwwroot/images/rechazadoanteriormente.png");
                    return File(stream, "image/jpeg");
                }
                string html = "";
                html += "<br/>Estimado: <b>" + prestamo.Persona.Grado + " " + prestamo.Persona.Apellido + ", " + prestamo.Persona.Nombres + "</b><br/><br/>";
                html += "Por la presente le comunicamos que se ha rechazada la Solicitud de Prestamo formulada por la ULH a la que Ud Pertenece: <b>" + prestamo.Persona.Unidad.ULH.Nombre + "</b><br/><br/>";
                html += "<b>Monto Solicitado:</b> " + prestamo.MontoDeseado.ToString() + "<br/>";
                html += "<b>Monto Maximo Cuota Mensual:</b> " + prestamo.MontoDisponible.ToString() + "<br/><br/>";
                html += "Debe Actualizar y subir fotografias en formato legible<br/>";
                html += "Por Favor ante cualquier duda Comunicarse con su ULH a la brevedad.<br/><br/>";
                html += "Sin Otro Particular Saludo a Ud. Muy Atentamente<br/>";
                common.EnviarMail(prestamo.Persona.Email, "Solicitud Rechazada por ULH ", html, "");
                var datos = Context.DatosBNA.FirstOrDefault();
                string texto = "Solicitud de Descuento Rechazada Correctamente!!! Causante: " + prestamo.Persona.Apellido + ", " + prestamo.Persona.Nombres;
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp1, datos.LineaWP, datos.TokenWP, texto, "https:///www.cge.mil.ar/images/rechazado.png", null, null, null);
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp2, datos.LineaWP, datos.TokenWP, texto, "https:///www.cge.mil.ar/images/rechazado.png", null, null, null);
            }
            return File(stream, "image/jpeg");
        }
        [HttpPost]
        [Route("ActualizaPrestamo")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public MSolicitaPrestamoDTO ActualizaPrestamo([FromBody] MSolicitaPrestamoDTO uat)
        {
            var Uat = Context.UAT.FirstOrDefault(x => x.Token == uat.UAT);
            if (Uat == null)
            {
                uat.Status = 500;
                uat.Mensaje = "UAT Invalida";
                return uat;
            }
            uat.Status = 200;
            var prestamo=Context.Prestamos.Find(uat.PrestamoCGEId);
            if (prestamo==null)
            {
                uat.Status = 500;
                uat.Mensaje = "Prestamo Inexistente";
                return uat;
            }
            var persona = prestamo.Persona;
            if (persona == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona Inexistente";
                return uat;
            }
            if (persona.QuiebraHasta > DateTime.Now)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona con Quiebra";
                return uat;
            }
            if (persona.SituacionEspecial == true)
            {
                uat.Status = 500;
                uat.Mensaje = "Persona con Situacion Especial";
                return uat;
            }
            if (uat.ImporteSolicitado <= 0)
            {
                uat.Status = 500;
                uat.Mensaje = "Debe Especificar Importe";
                return uat;
            }
            if (uat.FotoDNIAnverso == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Debe Enviar DNI Anverso";
                return uat;
            }
            if (uat.FotoDNIReverso == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Debe Enviar DNI Reverso";
                return uat;
            }
            if (uat.FotoSosteniendoDNI == null)
            {
                uat.Status = 500;
                uat.Mensaje = "Debe Enviar Foto Sosteniendo DNI";
                return uat;
            }
            if (uat.FotoDNIAnverso != null)
            {
                prestamo.DNIFrente = common.imageaByte(common.resizeImage(common.ByteaImage(uat.FotoDNIAnverso), new Size(300, 300)));
            }
            if (uat.FotoDNIReverso != null)
            {
                prestamo.DNIReverso = common.imageaByte(common.resizeImage(common.ByteaImage(uat.FotoDNIReverso), new Size(300, 300)));
            }
            if (uat.FotoSosteniendoDNI != null)
            {
                prestamo.DNIConFoto = common.imageaByte(common.resizeImage(common.ByteaImage(uat.FotoSosteniendoDNI), new Size(300, 300)));
            }

            prestamo.MontoDeseado = uat.ImporteSolicitado;
            prestamo.CuotasDeseadas = uat.CantidadCuotas;
            prestamo.MontoCuota = uat.MontoCuota;
            var estado = Context.EstadosPrestamos.Find(3);
            prestamo.EstadoActual = estado;
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            string parametros = "";
            parametros = "&prestamoid=" + prestamo.Token;
            parametros = parametros + "&ActualizaGrado=0";
            prestamo.LegajoElectronico = common.Reporting("cre_legajo", parametros, "PDF", Context);
            Context.Prestamos.Update(prestamo);
            Context.SaveChanges();
            uat.LegajoElectronico = prestamo.LegajoElectronico;
            uat.PrestamoCGEId = prestamo.Id;
            uat.Unidad = prestamo.Persona.Unidad.Nombre;
            uat.Categoria = prestamo.Persona.Categoria.Nombre;
            uat.Domicilio = prestamo.Persona.Unidad.Calle + " " + prestamo.Persona.Unidad.Numero + " " + prestamo.Persona.Unidad.Localidad + " " + prestamo.Persona.Unidad.Provincia.Nomnre;
            string html = "";
            if (prestamo.Persona.Unidad.ULH.eMail != null)
            {
                html = "<br/>Estimado Encargado de ULH: " + prestamo.Persona.Unidad.ULH.Nombre + "<br/><br/>";
                html += "Nos Agrada Comunicarle que ha recibido en su bandeja de Haberes 2.0 la siguiente solicitud de descuento por Decreto 14/12 segun detalle:<br/><br/>";
                html += "<b>Persona:</b> " + prestamo.Persona.Categoria.Nombre + " " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + " DNI: " + prestamo.Persona.DNI.ToString() + "<br/>";
                html += "<b>Entidad Crediticia:</b> " + prestamo.Entidad.Nombre + "<br/>";
                html += "<b>Importe Solicitado:</b> " + prestamo.MontoDeseado.ToString() + "<br/>";
                html += "<b>Cuota Maxima Mensual Disponible:</b> " + prestamo.MontoDisponible.ToString() + "<br/><br/>";
                html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
                common.EnviarMail(prestamo.Persona.Unidad.ULH.eMail, "Solicitud de Descuento - Causante: " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + " - Entidad: " + prestamo.Entidad.Nombre, html, "");
            }
            if (prestamo.Persona.Email != null)
            {
                html = "<br/>Estimado: " + prestamo.Persona.Categoria.Nombre + " " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + "<br/><br/>";
                html += "Nos Agrada Comunicarle que ha enviado a la ULH que Ud.Pertenece la solicitud de descuento por Decreto 14/12 segun detalle:<br/><br/>";
                html += "<b>Persona:</b> " + prestamo.Persona.Categoria.Nombre + " " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + " DNI: " + prestamo.Persona.DNI.ToString() + "<br/>";
                html += "<b>ULH:</b> " + prestamo.Persona.Unidad.ULH.Nombre + "<br/>";
                html += "<b>Entidad Crediticia:</b> " + prestamo.Entidad.Nombre + "<br/>";
                html += "<b>Importe Solicitado:</b> " + prestamo.MontoDeseado.ToString() + "<br/>";
                html += "<b>Cuota Maxima Mensual Disponible:</b> " + prestamo.MontoDisponible.ToString() + "<br/><br/>";
                html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
                common.EnviarMail(prestamo.Persona.Email, "Solicitud de Descuento - Causante: " + prestamo.Persona.Apellido.Trim() + ", " + prestamo.Persona.Nombres.Trim() + " - Entidad: " + prestamo.Entidad.Nombre, html, "");
            }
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
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp2, datos.LineaWP, datos.TokenWP, "Click Aqui Para Autorizar: https://haberes20.cge.mil.ar/api/mentidades/aprueba?token=" + prestamo.TokenAutorizacionJSAF, null, null, "", null);
                common.EnviaWhatsApp(prestamo.Persona.Unidad.ULH.Whatsapp2, datos.LineaWP, datos.TokenWP, "Click Aqui Para Rechazar por Fotos y/o Monto Solicitado Incorrectos: https://haberes20.cge.mil.ar/api/mentidades/rechaza?token=" + prestamo.TokenAutorizacionJSAF, null, null, "", null);
            }
            return uat;
        }
    }
}