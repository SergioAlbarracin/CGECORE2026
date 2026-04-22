using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Cors;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authorization;
using System.Text.RegularExpressions;
using QRCoder;
using System.IO;
using System.Drawing;
using Microsoft.AspNetCore.Identity;
using Microsoft.CodeAnalysis;
using Microsoft.AspNetCore.Http;

namespace EspacioSAF20.Controllers
{
    [Route("api/[controller]")]
    public class MDocumentosController : BaseController
    {
        private readonly UserManager<User> _userManager;
        public MDocumentosController(UserManager<User> userManager, MicPersonas20Context context, SignInManager<User> signInManager) : base(context,signInManager)
        {
            _userManager = userManager;
        }

        [HttpPost]

        [Route("TraeListaDocumentos")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public List<DocumentosDTO> TraeListaDocumentos([FromBody] FirmasDTO docu)
        {
            List<DocumentosDTO> Lista = new List<DocumentosDTO>();
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == docu.UAT);
            if (uat == null)
            {
                return Lista;
            }
            var documentos = Context.Documentos.Where(x => x.Baja==null && x.Origen.DNI == uat.Persona.DNI && x.TokenDocumentoBase==null).Select(x => new DocumentosDTO { Descripcion = x.Descripcion, FechaHoraFirmado =  x.Firmas.Max(z=> z.Firmada), FechaHoraOrigen = x.FechaHoraOrigen, Id = x.Id, Solicitante = x.Origen.Categoria.Abreviatura + " " + x.Origen.Apellido + ", " + x.Origen.Nombres, TipoDocumento = x.TipoDocumento.Nombre,TokenDocumento=x.Token }).OrderByDescending(x => x.FechaHoraOrigen).ToList();
            return documentos;
        }
        [HttpPost]

        [Route("TraeDocumentosDependientes")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public List<DocumentosDTO> TraeDocumentosDependientes([FromBody] FirmasDTO docu)
        {
            List<DocumentosDTO> Lista = new List<DocumentosDTO>();
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == docu.UAT);
            if (uat == null)
            {
                return Lista;
            }
            var documentos = Context.DocumentosDependientes.Where(x => x.Cabecera.Token==docu.Token).Select(x => new DocumentosDTO { Descripcion = x.DocumentoDependiente.Descripcion, FechaHoraOrigen = x.DocumentoDependiente.FechaHoraOrigen, Id = x.DocumentoDependiente.Id, Solicitante = x.DocumentoDependiente.Origen.Categoria.Abreviatura + " " + x.DocumentoDependiente.Origen.Apellido + ", " + x.DocumentoDependiente.Origen.Nombres, TipoDocumento = x.DocumentoDependiente.TipoDocumento.Nombre, TokenDocumento = x.DocumentoDependiente.Token}).OrderByDescending(x => x.FechaHoraOrigen).ToList();
            return documentos;
        }

        [HttpPost]

        [Route("TraeFirmantesFrecuentes")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public FirmantesFrecuentesDTO TraeFirmantesFrecuentes([FromBody] FirmantesFrecuentesDTO docu)
        {
            List<DocumentosDTO> Lista = new List<DocumentosDTO>();
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == docu.UAT);
            if (uat == null)
            {
                return docu;
            }
            var documentos = Context.FirmantesFrecuentes.Where(x => x.Usuario.DNI == uat.Persona.DNI && x.Baja==null).Select(x => new FirmanteFrecuenteDTO { Apellido = x.Firmante.Apellido, DNI = x.Firmante.DNI, Cargo = x.Cargo, Id = x.Id, Nombres = x.Firmante.Nombres }).ToList();
            docu.Firmantes = documentos;
            return docu;
        }

        [HttpPost]

        [Route("TraeListaFirmas")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public List<DocumentosDTO> TraeListaFirmas([FromBody] FirmasDTO docu)
        {
            List<DocumentosDTO> Lista = new List<DocumentosDTO>();
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == docu.UAT);
            if (uat == null)
            {
                return Lista;
            }
            var documentos = Context.DocumentosFirmas.Where(x => x.Firmante.DNI == uat.Persona.DNI && x.Baja==null && x.Documento.Baja==null && x.Rechazada==null);
            if (documentos.Count()==0)
            {
                return Lista;
            }
            return documentos.Select(x => new DocumentosDTO { Descripcion = x.Documento.Descripcion, FechaHoraFirmado = x.Firmada, FechaHoraOrigen = x.Solicitada, Id = x.Id, Solicitante = x.SolicitaFirma.Categoria.Abreviatura + " " + x.SolicitaFirma.Apellido + ", " + x.SolicitaFirma.Nombres, TipoDocumento = x.Documento.TipoDocumento.Nombre, TokenDocumento = x.Documento.Token, ConBinario = x.Documento.Documento == null ? false : true, ConVistaPrevia = x.Documento.NombreArchivo.ToUpper().Contains("XLSX") == true ? false : true,FechaHoraRechazado=x.Rechazada }).OrderByDescending(x => x.FechaHoraOrigen).ToList();
        }

        [HttpPost]

        [Route("TraeDocumento")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public DocumentoBinarioDTO TraeDocumento([FromBody] DocumentoBinarioDTO docu)
        {
            DocumentoBinarioDTO documento = new DocumentoBinarioDTO();
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == docu.UAT);
            if (uat == null)
            {
                documento.Status = 500;
                documento.Mensaje = "UAT Invalida";
                return documento;
            }
            var docuoriginal = Context.Documentos.FirstOrDefault(x => x.Id == docu.Id || x.Token==docu.Token);
            documento.QRFirmado = docuoriginal.QR;
            documento.NombreArchivo = docuoriginal.NombreArchivo;
            documento.Binario = docuoriginal.Documento;
            documento.Status = 200;
            documento.Token = docuoriginal.Token;
            documento.Mensaje = "Consulta Correcta";
            return documento;
        }

        [HttpPost]

        [Route("TraeDatosDocumento")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public DocumentosSubidaDTO TraeDatosDocumento([FromBody] DocumentosSubidaDTO docu)
        {
            DocumentosSubidaDTO documento = new DocumentosSubidaDTO();
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == docu.UAT);
            if (uat == null)
            {
                documento.Status = 500;
                documento.Mensaje = "UAT Invalida";
                return documento;
            }
            var docuoriginal = Context.Documentos.FirstOrDefault(x => x.Id == docu.Id || x.Token == docu.Token);
            documento.Descripcion=docuoriginal.Descripcion;
            documento.DNIFirmante = docuoriginal.Firmas.FirstOrDefault().Firmante.DNI;
            documento.Status = 200;
            documento.Token = docuoriginal.Token;
            documento.Documento = docuoriginal.Documento;
            documento.Id = docuoriginal.Id;
            documento.Token = docuoriginal.Token;
            documento.TipoDocumentoId = docuoriginal.TipoDocumento.Id;
            documento.Mensaje = "Consulta Correcta";
            return documento;
        }

        [HttpPost]

        [Route("TraeDocumentoDesdeFirma")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public DocumentoBinarioDTO TraeDocumentoDesdeFirma([FromBody] DocumentoBinarioDTO docu)
        {
            DocumentoBinarioDTO documento = new DocumentoBinarioDTO();
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == docu.UAT);
            if (uat == null)
            {
                documento.Status = 500;
                documento.Mensaje = "UAT Invalida";
                return documento;
            }
            var docuoriginal = Context.DocumentosFirmas.FirstOrDefault(x => x.Id == docu.Id || x.Documento.Token == docu.Token);
            documento.QRFirmado = docuoriginal.Documento.QR;
            documento.Binario = docuoriginal.Documento.Documento;
            documento.Status = 200;
            documento.Token = docuoriginal.Documento.Token;
            documento.Mensaje = "Consulta Correcta";
            return documento;
        }

        [HttpPost]

        [Route("FirmaDocumentoDesdeId")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public FirmasDTO FirmaDocumentoDesdeId([FromBody] FirmasDTO docu)
        {
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == docu.UAT);
            if (uat == null)
            {
                docu.Status = 500;
                docu.Mensaje = "UAT Invalida";
                return docu;
            }
            var firma = Context.DocumentosFirmas.FirstOrDefault(x => x.Id == docu.Id && x.Firmante.Id == uat.Persona.Id && x.Firmada == null);
            if (firma == null)
            {
                docu.Status = 500;
                docu.Mensaje = "Documento Ya Firmado o Inexistente";
                return docu;
            }
            firma.Firmada = DateTime.Now;
            DateTime oFec = DateTime.Now;
            firma.TokenFirma = Encrypt(uat.Token + oFec.Hour.ToString() + oFec.Minute.ToString() + (oFec.Second * oFec.Millisecond).ToString(), "DocumentoIntranetFirmado");
            var stream = new MemoryStream();
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(firma.TokenFirma, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);
            qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
            firma.QRFirma = stream.ToArray();
            firma.UATFirma = uat;
            Context.DocumentosFirmas.Update(firma);
            Context.SaveChanges();
            docu.Token = firma.Documento.Token;
            docu.SolicitanteDNI = firma.SolicitaFirma.DNI;
            docu.Descripcion=firma.Documento.Descripcion;
            docu.Status = 200;
            docu.Mensaje = "Documento Firmado Correctamente!!!";
            return docu;
        }


        [HttpPost]

        [Route("FirmaDocumentoDesdeQR")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public bool FirmaDocumentoDesdeQR(string mut_uat, string Token)
        {
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == mut_uat);
            if (uat == null)
            {
                return false;
            }
            var firma = Context.DocumentosFirmas.FirstOrDefault(x => x.Documento.Token == Token && x.Firmante.Id == uat.Persona.Id && x.Firmada == null);
            if (firma == null)
            {
                return false;
            }
            firma.Firmada = DateTime.Now;
            DateTime oFec = DateTime.Now;
            firma.TokenFirma = Encrypt(uat.Token + oFec.Hour.ToString() + oFec.Minute.ToString() + (oFec.Second * oFec.Millisecond).ToString(), "DocumentoIntranetFirmado");
            var stream = new MemoryStream();
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(firma.TokenFirma, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);
            qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
            firma.QRFirma = stream.ToArray();
            firma.UATFirma = uat;
            Context.DocumentosFirmas.Update(firma);
            Context.SaveChanges();
            var documento = firma.Documento;
            return true;
        }
        [HttpPost]

        [Route("AnulaFirmaDesdeQR")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public bool AnulaFirmaDesdeQR(string mut_uat, string Token)
        {
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == mut_uat);
            if (uat == null)
            {
                return false;
            }
            var documento = Context.Documentos.FirstOrDefault(x => x.Token == Token);
            if (documento == null)
            {
                return false;
            }
            Context.Documentos.Update(documento);
            Context.SaveChanges();
            return true;
        }

        [HttpPost]

        [Route("SubeDocumento")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public DocumentosSubidaDTO SubeDocumento([FromBody] DocumentosSubidaDTO docu)
        {
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == docu.UAT);
            if (uat == null)
            {
                docu.Status = 500;
                docu.Mensaje = "UAT Invalida";
                return docu;
            }
            var documento = new Documentos();
            var tipo = Context.TiposDocumentos.Find(docu.TipoDocumentoId);
            documento.Descripcion = docu.Descripcion;
            documento.Documento = docu.Documento;
            documento.TipoDocumento = tipo;
            documento.TokenDocumentoBase = docu.TokenDocumentoBase;
            documento.FechaHoraOrigen = DateTime.Now;
            documento.Origen = uat.Persona;
            documento.NombreArchivo = docu.NombreArchivo;
            DateTime oFec = DateTime.Now;
            documento.Token = Encrypt(uat.Token + oFec.Hour.ToString() + oFec.Minute.ToString() + (oFec.Second * oFec.Millisecond).ToString(), "DocumentoIntranet");
            var stream = new MemoryStream();
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(documento.Token, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);
            qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
            documento.QR = stream.ToArray();
            Context.Documentos.Add(documento);
            Context.SaveChanges();
            if (docu.Dependientes!=null)
            {
                foreach(var dependiente in docu.Dependientes)
                {
                    DocumentosDependientes dependientenuevo = new DocumentosDependientes();
                    dependientenuevo.Cabecera = documento;
                    dependientenuevo.DocumentoDependiente = Context.Documentos.FirstOrDefault(x => x.Token == dependiente);
                    Context.DocumentosDependientes.Add(dependientenuevo);
                }
            }
            docu.QR = documento.QR;
            docu.Token = documento.Token;
            docu.Status = 200;
            docu.Mensaje = "Documento Generado Correctamente!!!";
            if (docu.DNIFirmante == 0)
            {
                docu.DNIFirmante = uat.Persona.DNI;
            }
            if (docu.DNIFirmante>0)
            {
                var firmante = Context.Personas.FirstOrDefault(x => x.DNI == docu.DNIFirmante);
                DocumentosFirmas firma = new DocumentosFirmas();
                firma.SolicitaFirma = uat.Persona;
                firma.Firmante = firmante;
                firma.Documento = documento;
                firma.Solicitada = DateTime.Now;
                Context.DocumentosFirmas.Add(firma);
                Context.SaveChanges();
            }
            return docu;
        }

        [HttpPost]

        [Route("FirmasDocumento")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public List<FirmaDocumentoDTO> FirmasDocumento([FromBody] FirmasDTO docu)
        {
            List<FirmaDocumentoDTO> lista = new List<FirmaDocumentoDTO>();
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == docu.UAT);
            if (uat == null)
            {
                var Firma = new FirmaDocumentoDTO();
                Firma.Id = 0;
                Firma.Nombres = "Error de UAT";
                lista.Add(Firma);
                return lista;
            }
            var firmas = Context.DocumentosFirmas.Where(x => x.Firmante!=null && ((x.Documento.Token == docu.Token && docu.Token != null) || (x.Documento.Id == docu.Id && docu.Id>0))).OrderBy(x => x.Solicitada);
            foreach (var firma in firmas)
            {
                var Firma = new FirmaDocumentoDTO();
                Firma.Apellido = firma.Firmante.Apellido;
                Firma.DocumentoId = firma.Documento.Id;
                Firma.ApellidoSolicitante=firma.SolicitaFirma.Apellido; 
                Firma.NombresSolicitante = firma.SolicitaFirma.Nombres;
                Firma.FotoSolicitante=firma.SolicitaFirma.Foto; 
                Firma.Firmado = firma.Firmada;
                if (firma.Firmante.Foto!=null)
                {
                    Firma.Foto = imageaByte(resizeImage(ByteaImage(firma.Firmante.Foto), new Size(70, 70)));
                }
                Firma.Id = firma.Id;
                Firma.Nombres = firma.Firmante.Nombres;
                Firma.QR = firma.QRFirma;
                Firma.Solicitado = firma.Solicitada;
                Firma.Rechazado=firma.Rechazada;
                Firma.Token = firma.TokenFirma;
                lista.Add(Firma);
            }
            return lista;
        }
        [HttpPost]

        [Route("FirmarDocumento")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public FirmarDTO FirmarDocumento([FromBody] FirmarDTO firmar)
        {
            List<FirmasDocumentoDTO> lista = new List<FirmasDocumentoDTO>();
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == firmar.UAT);
            if (uat == null)
            {
                firmar.Status = 500;
                return firmar;
            }
            var firma = Context.DocumentosFirmas.FirstOrDefault(x => x.Documento.Token == firmar.Token && x.Firmante.DNI==uat.Persona.DNI);
            firma.Firmada = DateTime.Now;
            DateTime oFec = DateTime.Now;
            firma.TokenFirma = Encrypt(uat.Token + oFec.Hour.ToString() + oFec.Minute.ToString() + (oFec.Second * oFec.Millisecond).ToString(), "DocumentoIntranetFirmado");
            var stream = new MemoryStream();
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(firma.TokenFirma, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);
            qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
            firma.QRFirma = stream.ToArray();
            firma.UATFirma = uat;
            firmar.Status = 200;
            firmar.SolicitanteDNI = firma.SolicitaFirma.DNI;
            Context.DocumentosFirmas.Update(firma);
            Context.SaveChanges();
            return firmar;
        }
        [HttpPost]

        [Route("RechazarDocumento")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public FirmarDTO RechazarDocumento([FromBody] FirmarDTO firmar)
        {
            List<FirmasDocumentoDTO> lista = new List<FirmasDocumentoDTO>();
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == firmar.UAT);
            if (uat == null)
            {
                firmar.Status = 500;
                return firmar;
            }
            var firma = Context.DocumentosFirmas.FirstOrDefault(x => x.Documento.Token == firmar.Token && x.Firmante.Id == uat.Persona.Id);
            firma.Rechazada = DateTime.Now;
            DateTime oFec = DateTime.Now;
            firmar.Status = 200;
            firmar.SolicitanteDNI = firma.SolicitaFirma.DNI;
            Context.DocumentosFirmas.Update(firma);
            Context.SaveChanges();
            return firmar;
        }
        [HttpPost]

        [Route("SolicitarFirma")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public SolicitarFirmaDTO SolicitarFirma([FromBody] SolicitarFirmaDTO firmar)
        {
            List<FirmasDocumentoDTO> lista = new List<FirmasDocumentoDTO>();
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == firmar.UAT);
            if (uat == null)
            {
                firmar.Status = 500;
                firmar.Mensaje = "UAT Invalida";
                return firmar;
            }
            var documento = Context.Documentos.FirstOrDefault(x => x.Token == firmar.Token);
            if (documento==null)
            {
                firmar.Status = 500;
                firmar.Mensaje = "Documento Inexistente";
                return firmar;
            }
            var firma = Context.DocumentosFirmas.Count(x => x.Documento.Token == firmar.Token && x.Firmante.DNI == firmar.FirmanteDNI && x.Baja==null);
            if (firma>0)
            {
                firmar.Status = 500;
                firmar.Mensaje = "Documento Ya Firmado Por Esta Persona";
                return firmar;
            }
            var firmante = Context.Personas.FirstOrDefault(x => x.DNI == firmar.FirmanteDNI);
            DocumentosFirmas Firma = new DocumentosFirmas();
            Firma.Documento = documento;
            Firma.Firmante = firmante;
            Firma.Solicitada = DateTime.Now;
            Firma.SolicitaFirma = uat.Persona;
            Context.DocumentosFirmas.Add(Firma);
            Context.SaveChanges();
            firmar.Descripcion = documento.Descripcion;
            firmar.Status = 200;
            firmar.Mensaje = "Firma Solicitada Correctamente!!!!";
            return firmar;
        }

        [HttpPost]

        [Route("AgregaFirmanteFrecuente")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public AgregaFirmanteFrecuenteDTO AgregaFirmanteFrecuente([FromBody] AgregaFirmanteFrecuenteDTO firmar)
        {
            List<FirmasDocumentoDTO> lista = new List<FirmasDocumentoDTO>();
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == firmar.UAT);
            if (uat == null)
            {
                firmar.Status = 500;
                firmar.Mensaje = "UAT Invalida";
                return firmar;
            }
            var firmante = Context.Personas.FirstOrDefault(x => x.DNI == firmar.FirmanteDNI);
            if (firmante==null)
            {
                firmar.Status = 500;
                firmar.Mensaje = "Persona No Existente";
                return firmar;
            }
            var firmantefrecuente=Context.Personas.FirstOrDefault(x=>x.Baja== null && x.DNI == firmar.FirmanteDNI);
            FirmantesFrecuentes nuevo=new FirmantesFrecuentes();
            nuevo.Firmante = firmantefrecuente;
            nuevo.Cargo=firmar.Cargo;
            nuevo.Usuario = uat.Persona;
            Context.FirmantesFrecuentes.Add(nuevo);
            Context.SaveChanges();
            firmar.Mensaje = "Firmante Agregado Correctamente!!!!";
            return firmar;
        }
        [HttpPost]

        [Route("EditaFirmanteFrecuente")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public AgregaFirmanteFrecuenteDTO EditaFirmanteFrecuente([FromBody] AgregaFirmanteFrecuenteDTO firmar)
        {
            List<FirmasDocumentoDTO> lista = new List<FirmasDocumentoDTO>();
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == firmar.UAT);
            if (uat == null)
            {
                firmar.Status = 500;
                firmar.Mensaje = "UAT Invalida";
                return firmar;
            }
            var firmante = Context.FirmantesFrecuentes.Find(firmar.Id);
            if (firmante == null)
            {
                firmar.Status = 500;
                firmar.Mensaje = "Firmante No Existente";
                return firmar;
            }
            var firmantefrecuente = Context.Personas.FirstOrDefault(x => x.Baja == null && x.DNI == firmar.FirmanteDNI);
            firmante.Firmante = firmantefrecuente;
            firmante.Cargo = firmar.Cargo;
            Context.FirmantesFrecuentes.Update(firmante);
            Context.SaveChanges();
            firmar.Mensaje = "Firmante Atualizada Correctamente!!!!";
            return firmar;
        }
        [HttpPost]

        [Route("AnulaFirmanteFrecuente")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public AgregaFirmanteFrecuenteDTO AnulaFirmanteFrecuente([FromBody] AgregaFirmanteFrecuenteDTO firmar)
        {
            List<FirmasDocumentoDTO> lista = new List<FirmasDocumentoDTO>();
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == firmar.UAT);
            if (uat == null)
            {
                firmar.Status = 500;
                firmar.Mensaje = "UAT Invalida";
                return firmar;
            }
            var firmante = Context.FirmantesFrecuentes.Find(firmar.Id);
            if (firmante == null)
            {
                firmar.Status = 500;
                firmar.Mensaje = "Firmante No Existente";
                return firmar;
            }
            firmante.Baja = DateTime.Now;
            Context.FirmantesFrecuentes.Update(firmante);
            Context.SaveChanges();
            firmar.Mensaje = "Firmante Anulado Correctamente!!!!";
            return firmar;
        }

        [HttpPost]

        [Route("AnularFirma")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public FirmasDTO AnularFirma([FromBody] FirmasDTO anular)
        {
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == anular.UAT);
            if (uat == null)
            {
                anular.Status = 500;
                anular.Mensaje = "UAT Invalida";
                return anular;
            }
            var firma = Context.DocumentosFirmas.Find(anular.Id);
            firma.Baja = DateTime.Now;
            Context.DocumentosFirmas.Update(firma);
            Context.SaveChanges();
            anular.Status = 200;
            anular.Mensaje = "Firma Anulada Correctamente!!!!";
            return anular;
        }
        [HttpPost]

        [Route("AnularDocumento")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public FirmasDTO AnularDocumento([FromBody] FirmasDTO anular)
        {
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == anular.UAT);
            if (uat == null)
            {
                anular.Status = 500;
                anular.Mensaje = "UAT Invalida";
                return anular;
            }
            var documento = Context.Documentos.Find(anular.Id);
            documento.Baja = DateTime.Now;
            Context.Documentos.Update(documento);
            Context.SaveChanges();
            anular.Status = 200;
            anular.Mensaje = "Documento Anulado Correctamente!!!!";
            return anular;
        }
        public string Encrypt(string toEncrypt, string secretKey)
        {
            byte[] keyArray;
            byte[] toEncryptArray = UTF8Encoding.UTF8.GetBytes(toEncrypt);
            var md5Serv = System.Security.Cryptography.MD5.Create();
            keyArray = md5Serv.ComputeHash(UTF8Encoding.UTF8.GetBytes(secretKey));
            md5Serv.Dispose();
            var tdes = System.Security.Cryptography.TripleDES.Create();
            tdes.Key = keyArray;
            tdes.Mode = CipherMode.ECB;
            tdes.Padding = PaddingMode.PKCS7;
            ICryptoTransform cTransform = tdes.CreateEncryptor();
            byte[] resultArray =
              cTransform.TransformFinalBlock(toEncryptArray, 0,
              toEncryptArray.Length);
            tdes.Dispose();
            return sin_simbolos(Convert.ToBase64String(resultArray, 0, resultArray.Length));
        }
        string sin_simbolos(String cadena)
        {
            try
            {
                return Regex.Replace(cadena, @"[^a-zA-Z0-9 ñÑ]", "",
                                     RegexOptions.None, TimeSpan.FromSeconds(1.5));
            }
            catch (RegexMatchTimeoutException)
            {
                return String.Empty;
            }
        }
        public static Image resizeImage(Image imgToResize, Size size)
        {
            return (Image)(new Bitmap(imgToResize, size));
        }

        public static Image ByteaImage(byte[] byteArrayIn)
        {
            using (var ms = new MemoryStream(byteArrayIn))
            {
                return Image.FromStream(ms);
            }
        }

        public byte[] imageaByte(System.Drawing.Image imageIn)
        {
            MemoryStream ms = new MemoryStream();
            imageIn.Save(ms, System.Drawing.Imaging.ImageFormat.Gif);
            return ms.ToArray();
        }
        [HttpPost]

        [Route("ActualizaDocumento")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public DocumentosSubidaDTO ActualizaDocumento([FromBody] DocumentosSubidaDTO docu)
        {
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == docu.UAT);
            if (uat == null)
            {
                docu.Status = 500;
                docu.Mensaje = "UAT Invalida";
                return docu;
            }
            var documento = Context.Documentos.Find(docu.Id);
            var tipo = Context.TiposDocumentos.Find(docu.TipoDocumentoId);
            documento.Descripcion = docu.Descripcion;
            documento.Documento = docu.Documento;
            documento.TipoDocumento = tipo;
            Context.Documentos.Update(documento);
            Context.SaveChanges();
            docu.Status = 200;
            docu.Mensaje = "Documento Actualizado Correctamente!!!";
            if (docu.DNIFirmante > 0)
            {
                var firmante = Context.Personas.FirstOrDefault(x => x.DNI == docu.DNIFirmante);
                var firma = Context.DocumentosFirmas.OrderBy(x=>x.Solicitada).FirstOrDefault(x=>x.Documento.Id==docu.Id);
                if (firma==null)
                {
                    firma = new DocumentosFirmas();
                    firma.SolicitaFirma = uat.Persona;
                    firma.Firmante = firmante;
                    firma.Documento = documento;
                    firma.Solicitada = DateTime.Now;
                    Context.DocumentosFirmas.Add(firma);
                }
                else
                {
                    firma = new DocumentosFirmas();
                    firma.SolicitaFirma = uat.Persona;
                    firma.Firmante = firmante;
                    firma.Documento = documento;
                    Context.DocumentosFirmas.Update(firma);
                }
                Context.SaveChanges();
            }
            return docu;
        }
        [HttpPost]
        [Route("TraeNotificaciones")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public TraeNotificacionesDTO TraeNotificaciones([FromBody] TraeNotificacionesDTO notificaciones)
        {
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == notificaciones.UAT);
            if (uat == null)
            {
                notificaciones.Status = 500;
                notificaciones.Mensaje = "UAT Invalida";
                return notificaciones;
            }
            notificaciones.Status = 200;
            notificaciones.Mensaje = "Notificaciones Ok";
            var mensajes = Context.Avisos
                .Where(x => x.Baja == null && x.Vencimiento >= DateTime.Today
                    && x.SoloMensaje == false
                    && (x.Todos == true || Context.PerfilesPersonas.Any(y => y.Perfil.Id == x.Perfil.Id && y.Persona.Id == uat.Persona.Id))
                    && (!Context.AvisosVisto.Any(z => z.Aviso.Id == x.Id && z.Persona.Id == uat.Persona.Id) || x.Persiste == true || notificaciones.Pendientes==false)
                    && (x.TodosConceptos == true || Context.LiquidacionesRenglones.Count(z => z.Liquidacion.Id == x.Liquidacion.Id && z.Concepto.Id == x.Concepto.Id && z.Persona.Persona.Id == uat.Persona.Id && z.Importe >= x.ImporteDesde && z.Importe <= x.ImporteHasta) > 0));
            List<NotificacionesDTO> notis = new List<NotificacionesDTO>();
            foreach (var mensaje in mensajes)
            {
                NotificacionesDTO noti = new NotificacionesDTO();
                noti.Texto=mensaje.Texto;
                noti.Id = mensaje.Id;
                noti.Titulo = mensaje.Titulo;
                noti.Archivo1=mensaje.Archivo1;
                noti.Archivo2 = mensaje.Archivo2;
                noti.Color = mensaje.Fondo.Nombre;
                noti.Persiste= mensaje.Persiste;
                notis.Add(noti);
            }
            notificaciones.Notificaciones = notis;
            return notificaciones;
        }

        [HttpPost]
        [Route("VeNotificaciones")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public TraeNotificacionesDTO VeNotificaciones([FromBody] TraeNotificacionesDTO notificaciones)
        {
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == notificaciones.UAT);
            if (uat == null)
            {
                notificaciones.Status = 500;
                notificaciones.Mensaje = "UAT Invalida";
                return notificaciones;
            }
            notificaciones.Status = 200;
            notificaciones.Mensaje = "Notificaciones Ok";
            var notificacion= Context.Avisos.Find(notificaciones.Id);
            if ( notificacion==null)
            {
                notificaciones.Status = 500;
                notificaciones.Mensaje = "Notificacion Invalida";
                return notificaciones;
            }
            var conocimiento=Context.AvisosVisto.FirstOrDefault(x => x.Aviso.Id == notificaciones.Id && x.Persona.Id == uat.Persona.Id);
            if (conocimiento==null)
            {
                AvisosVisto nuevo = new AvisosVisto();
                nuevo.Aviso = notificacion;
                nuevo.Persona = uat.Persona;
                nuevo.TomaConocimiento = DateTime.Now;
                Context.AvisosVisto.Add(nuevo);
            }
            Context.Avisos.Update(notificacion);
            Context.SaveChanges();
            return notificaciones;
        }

        [Route("TraeTiposDocumentos")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public List<TiposDocumentosDTO> TraeTiposDocumentos([FromBody] FirmasDTO docu)
        {
            List<TiposDocumentosDTO> Lista = new List<TiposDocumentosDTO>();
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == docu.UAT);
            if (uat == null)
            {
                return Lista;
            }
            Lista = Context.TiposDocumentos.Select(x => new TiposDocumentosDTO { Id = x.Id, Nombre=x.Nombre }).ToList();
            return Lista;
        }
    }
}
