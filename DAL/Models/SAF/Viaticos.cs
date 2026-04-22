using DAL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    public class TiposLiquidacionesViaticos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public bool Viatico { get; set; }
        public bool DGS { get; set; }
    }
    public class ViaticosCabecera
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Destino { get; set; }
        public string OrdenadaPor { get; set; }
        public string OrdenadaEn { get; set; }
        public string OrdenadaNumero { get; set; }
        public string Motivo { get; set; }
        public string Alojamiento { get; set; }
        public DateTime? Anulada { get; set; }
        public virtual Personas AnuladaPor { get; set; }
        public virtual TiposViaticos TipoViatico { get; set; }
        public virtual TiposLiquidacionesViaticos TipoLiquidacionViatico { get; set; }
        public virtual TiposPagos TipoPago { get; set; }
        public virtual FuentesFinanciamiento FuenteFinanciamiento { get; set; }
        public virtual Destinos Region { get; set; }
        public virtual NivelesJerarquicosExterior NivelJerarquicoExterior { get; set; }
        public virtual CircuitosControlViaticos Circuito { get; set; }
        public virtual Unidades Unidad { get; set; }
        public virtual List<ViaticosRenglones> Renglones { get; set; }
        public virtual RendicionViaticos Rendicion { get; set; }
        public virtual List<ViaticosDocumentos> DocumentosAnexos { get; set; }
        public string NumeroRendicion { get; set; }
    }

        public class RendicionViaticos
    {
        public int Id { get; set; }
        public byte[] Binario { get; set; }
        public byte[] QR { get; set; }
        public string Token { get; set; }
        public string Descripcion { get; set; }
        public virtual TiposLiquidacionesViaticos TipoLiquidacion { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime? Rendicion { get; set; }
        public DateTime? Evaluacion { get; set; }
        public DateTime? Aprobacion { get; set; }
        public DateTime? ElevacionSAF { get; set; }
        public DateTime? ElevacionCGE { get; set; }
        public DateTime? ProcesadoCGE { get; set; }
        public DateTime? Rechazo { get; set; }
        public virtual Personas RechazadoPor { get; set; }
        public string ObservacionesRechazo { get; set; }
        public DateTime? Anulacion { get; set; }
        public virtual Personas UsuarioAnulador { get; set; }
        public virtual List<ViaticosCabecera> PlanillasViaticos { get; set; }
        public virtual Unidades Unidad { get; set; }
        public virtual CircuitosControlViaticos Circuito { get; set; }
        public virtual ElevacionCGEViaticos Elevacion { get; set; }
        public byte[] BinarioAprobado { get; set; }
        public byte[] QRAprobado { get; set; }
        public string TokenAprobado { get; set; }
        public string Estado()
        {
            if (Rechazo != null)
            {
                return "Rechazada: " + ObservacionesRechazo;
            }
            else if (Token == null)
            {
                return "Sin Generar";
            }
            else if (Token != null && Rendicion == null)
            {
                return "Firmado";
            }
            else if (Rendicion != null && Evaluacion == null)
            {
                return "Aprobacion Solicitada";
            }
            else if (Evaluacion != null && TokenAprobado == null)
            {
                return "En Evaluacion";
            }
            else if (Aprobacion == null && TokenAprobado != null)
            {
                return "Generada";
            }
            else if (Aprobacion != null && ElevacionSAF == null)
            {
                return "Aprobada";
            }
            else if (ElevacionSAF != null && ElevacionCGE == null)
            {
                return "Elevada a SAF";
            }
            else if (ElevacionCGE != null && ProcesadoCGE == null)
            {
                return "Elevada a CGE";
            }
            else if (ProcesadoCGE!=null)
            {
                return "PAgado x CGE";
            }
            else
            {
                return "Sin Estado";
            }
        }
        public int EstadoId()
        {

            if (Rechazo != null)
            {
                return 20;
            }
            if (Token == null)
            {
                return 1;
            }
            else if (Token != null && Rendicion == null)
            {
                return 2;
            }
            else if (Rendicion != null && Evaluacion == null)
            {
                return 3;
            }
            else if (Evaluacion != null && TokenAprobado == null)
            {
                return 4;
            }
            else if (Aprobacion == null && TokenAprobado != null)
            {
                return 5;
            }
            else if (Aprobacion != null && ElevacionSAF == null)
            {
                return 6;
            }
            else if (ElevacionSAF != null && ElevacionCGE == null)
            {
                return 7;
            }
            else if (ElevacionCGE != null && ProcesadoCGE == null)
            {
                return 8;
            }
            else if (ProcesadoCGE != null)
            {
                return 9;
            }
            else
            {
                return 9;
            }
        }
    }
    public class ElevacionViaticosDocumentos
    {
        public int Id { get; set; }
        public virtual ElevacionCGEViaticos ElevacionCGECabecera { get; set; }
        public string TokenDocumento { get; set; }
        public string Descripcion { get; set; }
        public string Planilla { get; set; }
        public string NombreArchivo { get; set; }
        public byte[] Binario { get; set; }
        public virtual TipoDocumentoViatico Tipo { get; set; }
    }
    public class ViaticosDocumentos
    {
        public int Id { get; set; }
        public virtual ViaticosCabecera ViaticoCabecera { get; set; }
        public string TokenDocumento { get; set; }
        public string Descripcion { get; set; }
        public string NombreArchivo { get; set; }
        public byte[] Binario { get; set; }
        public virtual TipoDocumentoViatico Tipo { get; set; }
    }
    public class ViaticosDocumentosDTO
    {
        public int Id { get; set; }
        public string Planilla { get; set; }
        public string Descripcion { get; set; }
        public string Tipo { get; set; }
        public bool PermiteEditar { get; set; }
    }
    public class DocumentosDependientesDTO
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public string Token { get; set; }
    }
    public class TipoDocumentoViatico
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public bool DGSPlanilla { get; set; }
        public bool DGSAprobacion { get; set; }
        public bool DGSElevacion { get; set; }
    }
    public class CircuitosControlViaticos
    {
        public int Id { get; set;}
        public int Programa { get; set; }
        public virtual SAF SafOrigen { get; set; }
        public virtual Unidades UnidadContralor { get; set; }
        public virtual SAF SafPagador { get; set; }
        public string Descripcion { get; set; }
    }
    public class ElevacionCGEViaticos
    {
        public int Id { get; set; }
        public byte[] Binario { get; set; }
        public byte[] QR { get; set; }
        public string Token { get; set; }
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime? Anulado { get; set; }
        public DateTime? ElevacionCGE { get; set; }
        public DateTime? ProcesadaCGE { get; set; }
        public virtual List<RendicionViaticos> Rendiciones { get; set; }
        public virtual TiposLiquidacionesViaticos Tipo { get; set; }
        public virtual CircuitosControlViaticos Circuito { get; set; }
        public DateTime? ConfeccionOP { get; set; }
        public int NumeroOP { get; set; }
        public int AnoOP { get; set; }
        public DateTime? EnvioEquipoBanco { get; set; }
        public virtual Personas CompletaOPPersona { get; set; }
        public virtual Personas EnviaEquipoBancoPersona { get; set; }
        public virtual EnviosBNA EnvioBNA { get; set; }
        public DateTime? EnviadoBNA { get; set; }
        public decimal Importe { get; set; }
        public string ObservacionesRechazo { get; set; }
        public DateTime? FechaRechazo { get; set; }
        public virtual Personas PersonaRechazo { get; set; }
        public string Estado()
        {
            if (Token == null)
            {
                return "Sin Confirmar "+Convert.ToDateTime(Fecha).ToString("dd/MM/yyyy");
            }
            else if (Token != null && ElevacionCGE == null)
            {
                return "Sin Elevar "+Convert.ToDateTime(Fecha).ToString("dd/MM/yyyy");
            }
            else if (ElevacionCGE != null && ConfeccionOP == null)
            {
                return "Sin Procesar CGE "+Convert.ToDateTime(ElevacionCGE).ToString("dd/MM/yyyy");
            }
            else if (ConfeccionOP != null && EnvioEquipoBanco==null )
            {
                return "En O/P CGE " + Convert.ToDateTime(ConfeccionOP).ToString("dd/MM/yyyy");
            }
            else if (EnvioEquipoBanco != null && EnviadoBNA==null)
            {
                return "En Equipo Banco " + Convert.ToDateTime(EnvioEquipoBanco).ToString("dd/MM/yyyy");
            }
            else
            {
                if (EnviadoBNA!=null)
                {
                    return "Pagada x CGE " + Convert.ToDateTime(EnviadoBNA).ToString("dd/MM/yyyy");
                }
                else
                {
                    return "Otros";
                }
            }
        }
        public int EstadoId()
        {
            if (Token == null)
            {
                return 1;
            }
            else if (Token != null && ElevacionCGE == null)
            {
                return 2;
            }
            else if (ElevacionCGE != null && ConfeccionOP == null)
            {
                return 3;
            }
            else if (ConfeccionOP != null && EnvioEquipoBanco == null)
            {
                return 4;
            }
            else if (EnvioEquipoBanco != null && EnviadoBNA == null)
            {
                return 5;
            }
            else
            {
                if (EnviadoBNA != null)
                {
                    return 6;
                }
                else
                {
                    return 7;
                }
            }
        }
    }
    public class RendicionViaticosDTO
    {
        public int Id { get; set; }
        public string Token { get; set; }
        public string TokenAprobado { get; set; }
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime? Rendicion { get; set; }
        public DateTime? Evaluacion { get; set; }
        public DateTime? ElevacionCGE { get; set; }
        public DateTime? ProcesadoCGE { get; set; }
        public string Estado { get; set; }
        public int EstadoId { get; set; }
        public int CantidadRecibos { get; set; }
        public virtual List<ViaticosCabeceraDTO> Renglones { get; set; }
        public bool Seleccionar { get; set; }
    }
    public class ElevacionCGEViaticosDTO
    {
        public int Id { get; set; }
        public string Token { get; set; }
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime? Aprobacion { get; set; }
        public DateTime? ElevacionCGE { get; set; }
        public DateTime? ProcesadoCGE { get; set; }
        public string Estado { get; set; }
        public int EstadoId { get; set; }
        public int CantidadRecibos { get; set; }
        public virtual List<RendicionViaticosDTO> Renglones { get; set; }
    }
    public class DGSTildaRenglonesDTO
    {
        public int Id { get; set; }
        public virtual List<RendicioRenglonDGSDTO> Renglones { get; set; }
    }
    public class RendicioRenglonDGSDTO
    {
        public Int64 Id { get; set; }
        public Int64 DNI { get; set; }
        public string Grado { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string Menor40 { get; set; }
        public string Mayor40 { get; set; }
        public bool Selecciona { get; set; }
        public bool FactorRiesgo { get; set; }
    }

    public class AprobacionViaticosDTO
    {
        public int Id { get; set; }
        public string Token { get; set; }
        public string TokenAprobado { get; set; }
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime? Aprobacion { get; set; }
        public DateTime? ElevacionCGE { get; set; }
        public DateTime? ProcesadoCGE { get; set; }
        public string Estado { get; set; }
        public int EstadoId { get; set; }
        public int CantidadRecibos { get; set; }
        public virtual List<RendicionViaticosDTO> Renglones { get; set; }
    }
    public class ViaticosRenglones
    {
        public int Id { get; set; }
        public virtual ViaticosCabecera ViaticoCabecera { get; set; }
        public virtual Personas Persona { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime? IdaDesde { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime? IdaHasta { get; set; }
        public double IdaPorcentaje { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime? VueltaDesde { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime? VueltaHasta { get; set; }
        public double VueltaPorcentaje { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime? PermanenciaDesde { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime? PermanenciaHasta { get; set; }
        public double IdaDias { get; set; }
        public double VueltaDias { get; set; }
        public double PermanenciaDias { get; set; }
        public double CantidadDias { get; set; }
        public double ValorDia { get; set; }
        public double PermanenciaPorcentaje { get; set; }
        public double Comunicacion { get; set; }
        public double Pasajes { get; set; }
        public double Seguros { get; set; }
        public double Importe { get; set; }
        public string Observaciones { get; set; }
        public bool Mayor { get; set; }
        public bool Menor { get; set; }
        public bool Asistencia { get; set; }
        public DateTime? NoApruebaRenglon { get; set; }
        public string MotivoNoApruebaRenglon { get; set; }
    }
    public class ViaticosRenglonesDTO
    {
        public int Id { get; set; }
        public int CabeceraId { get; set; }
        public Int64 DNI { get; set; }
        public string Grado { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public DateTime? IdaDesde { get; set; }
        public DateTime? VueltaHasta { get; set; }
        public double Importe { get; set; }
    }
    public class DGSRenglonesDTO
    {
        public int Id { get; set; }
        public int CabeceraId { get; set; }
        public Int64 DNI { get; set; }
        public string Grado { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public string Observaciones { get; set; }
        public string ConAsistencia { get; set; }
        public string Mayor {  get; set; }
        public string Menor { get; set; }
    }
    public class AprobacionRenglonesDTO
    {
        public int Id { get; set; }
        public int CabeceraId { get; set; }
        public Int64 DNI { get; set; }
        public string Grado { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public DateTime? IdaDesde { get; set; }
        public DateTime? VueltaHasta { get; set; }
        public double Importe { get; set; }
        public string Descripcion { get; set; }
        public string Menor { get; set; }
        public string Mayor { get; set; }
        public string ConAsistencia { get; set; }
    }
    public class ViaticosCabeceraDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Destino { get; set; }
        public string OrdenadaPor { get; set; }
        public string Tipo { get; set; }
        public string Motivo { get; set; }
        public int CantidadRecibos { get; set; }
        public string Token { get; set; }
        public bool Seleccionar { get; set; }
        public string RendicionId { get; set; }
    }

    public class TiposViaticos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }

    public class FuentesFinanciamiento
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Codigo { get; set; }
    }

    public class Destinos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public virtual TiposViaticos Tipo { get; set; }
    }

    public class TiposPagos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    public class SAF
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Abreviatura { get; set; }
        public string Nombre { get; set; }
        public byte[] FirmaJefeSAF { get; set; }
        public virtual Personas JefeSAF { get; set; }
        public virtual Personas EncSAF { get; set; }
        public virtual Personas EncPre { get; set; }
        public string eMail { get; set; }
        public string Telefono { get; set; }
        public string Whatsapp1 { get; set; }
        public string Whatsapp2 { get; set; }
        public string Whatsapp3 { get; set; }
        public string ObtenerImageSrc()
        {
            return ImagesService.ObtenerImgSrc(FirmaJefeSAF);
        }
        public void CambiarImagen(byte[] bytes)
        {
            FirmaJefeSAF = bytes;
        }
        public bool FotoCadenaFirmas { get; set; }
    }
    public class ImportaExcelDTO
    {
        public int Id { get; set; }
        public bool BorraRenglonesExistentes { get; set; }
        public bool LiquidaHaberes { get; set; }
        public bool ActualizaGrados { get; set; }
        public bool ActualizaEspecialidades { get; set; }
        public bool ActualizaDestinos { get; set; }
        public int Ejercicio { get; set; }
        public bool SalteaValidacionConcepto { get; set; }
        public virtual Entidades Entidad { get; set; }
    }
    public class GeneraDocumentoDTO
    {
        public int Id { get; set; }
        public int FirmanteDNI { get; set; }
        public int AuditoriaId { get; set; }
        public virtual List<FirmasDocumentoRenglonesDTO> Renglones { get; set; }
    }
    public class CertificaHaberesDTO
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; }
        public string EstadoPago { get; set; }
        public string EstadoCertificado { get; set; }
    }
    public class FirmasDocumentoRenglonesDTO
    {
        public int Id { get; set; }
        public int DocumentoId { get; set; }
        public DateTime Solicitado { get; set; }
        public DateTime? Firmado { get; set; }
        public DateTime? Rechazado { get; set; }
        public string Apellido { get; set; }
        public string Nombres { get; set; }
        public byte[] Foto { get; set; }
        public byte[] QR { get; set; }
        public string Token { get; set; }
        public string ObtenerImageSrc()
        {
            return ImagesService.ObtenerImgSrc(Foto);
        }
        public string ObtenerQRSrc()
        {
            return ImagesService.ObtenerImgSrc(QR);
        }
    }
    public class FirmarDTO
    {
        public int Id { get; set; }
        public string UAT { get; set; }
        public string Token { get; set; }
        public Int64 SolicitanteDNI { get; set; }
        public string Descripcion { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
     }
    public class SolicitarFirmaDTO
    {
        public int Id { get; set; }
        public string UAT { get; set; }
        public int FirmanteDNI { get; set; }
        public string Descripcion { get; set; }
        public string Token { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
    }
    public class AgregaFirmanteFrecuenteDTO
    {
        public int Id { get; set; }
        public string UAT { get; set; }
        public int FirmanteDNI { get; set; }
        public string Cargo { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
    }
    public class TraeNotificacionesDTO
    {
        public string UAT { get; set; }
        public bool Pendientes { get; set; }
        public int Id { get; set; }
        public int Status { get; set; }
        public string Mensaje { get; set; }
        public List<NotificacionesDTO> Notificaciones { get; set; }
    }
    public class NotificacionesDTO
    {
        public int Id { get; set; }
        public string Texto { get; set; }
        public string Titulo { get; set; }
        public DateTime Fecha { get; set; }
        public byte[] Archivo1 { get; set; }
        public byte[] Archivo2 { get; set; }
        public string Color { get; set; }   
        public bool Leida { get; set; }
        public bool Persiste { get; set; }
    }
    public class ProcesaViaticosDTO
    {
        public int Id { get; set; }
        public string Token { get; set; }
        public string Descripcion { get; set; }
        public string Unidad { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime? Aprobacion { get; set; }
        public DateTime? ElevacionCGE { get; set; }
        public DateTime? ProcesadoCGE { get; set; }
        public int EnvioId { get; set; }
        public string Estado { get; set; }
        public int EstadoId { get; set; }
        public int CantidadRecibos { get; set; }
        public string Importe { get; set; }
        public virtual List<RendicionViaticosDTO> Renglones { get; set; }
    }
    public class EnvioBNAViaticosDTO
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public virtual List<ElevacionViaticosDTO> Renglones { get; set; }
    }
    public class ElevacionViaticosDTO
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public int NumeroOP { get; set; }
        public int AnoOP { get; set; }
        public DateTime? FechaOP { get; set; }
        public bool Seleccionar { get; set; }
        public string Importe { get; set; }
    }
}
