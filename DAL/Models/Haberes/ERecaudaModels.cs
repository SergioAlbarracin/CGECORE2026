using System;
using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    // Base request model
    public class ERecaudaBaseRequest
    {
        [Required]
        public string Usuario { get; set; }
        
        [Required]
        public string Password { get; set; }
    }

    // Ping Service
    public class PingRequest : ERecaudaBaseRequest
    {
    }

    public class PingResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public long ResponseTime { get; set; }
    }

    // Change Password Service
    public class ChangePasswordRequest : ERecaudaBaseRequest
    {
        [Required]
        public string NewPassword { get; set; }
    }

    public class ChangePasswordResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    // Consultar Recaudación por Fechas
    public class ConsultarRecaudacionFechasRequest : ERecaudaBaseRequest
    {
        [Required]
        public DateTime FechaDesde { get; set; }
        
        [Required]
        public DateTime FechaHasta { get; set; }
    }

    public class RecaudacionItem
    {
        public string ComprobanteId { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Importe { get; set; }
        public string Estado { get; set; }
        public string Concepto { get; set; }
    }

    public class ConsultarRecaudacionFechasResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public RecaudacionItem[] Items { get; set; }
        public int TotalCount { get; set; }
    }

    // Consultar Comprobante
    public class ConsultarComprobanteRequest : ERecaudaBaseRequest
    {
        [Required]
        public string ComprobanteId { get; set; }
    }

    public class ComprobanteDetalle
    {
        public string ComprobanteId { get; set; }
        public DateTime FechaEmision { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public decimal Importe { get; set; }
        public string Estado { get; set; }
        public string Concepto { get; set; }
        public string Contribuyente { get; set; }
        public string CUIT { get; set; }
    }

    public class ConsultarComprobanteResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public ComprobanteDetalle Comprobante { get; set; }
    }

    // Consultar Comprobantes por Datos de Cabecera
    public class ConsultarComprobantesCabeceraRequest : ERecaudaBaseRequest
    {
        [Required]
        public DateTime FechaDesde { get; set; }
        
        [Required]
        public DateTime FechaHasta { get; set; }
        
        public string ConceptoId { get; set; }
        public string CUIT { get; set; }
    }

    public class ConsultarComprobantesCabeceraResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public ComprobanteDetalle[] Comprobantes { get; set; }
        public int TotalCount { get; set; }
    }

    // Solicitud Recaudación Internet
    public class SolicitudRecaudacionRequest : ERecaudaBaseRequest
    {
        [Required]
        public DateTime FechaVencimiento { get; set; }
        
        [Required]
        public decimal Importe { get; set; }
        
        [Required]
        public string Concepto { get; set; }
        
        [Required]
        public string ContribuyenteNombre { get; set; }
        
        [Required]
        public string ContribuyenteCUIT { get; set; }
        
        public string Observaciones { get; set; }
    }

    public class SolicitudRecaudacionResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string ComprobanteId { get; set; }
        public string CodigoBarra { get; set; }
        public string URLPago { get; set; }
    }

    // Configuration
    public class ERecaudaConfiguration
    {
        public string BaseUrl { get; set; }
        public string Usuario { get; set; }
        public string Password { get; set; }
        public int TimeoutSeconds { get; set; } = 30;
        public bool IsProduction { get; set; } = false;
        
        // URLs predefinidas
        public static class Urls
        {
            public const string Homologacion = "https://tws8-si.mecon.ar/eRecauda/Services/";
            public const string Produccion = "https://erecauda.mecon.ar/Services/";
        }
    }

    // Generic response wrapper
    public class ERecaudaResult<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public Exception Exception { get; set; }
        public long ResponseTime { get; set; }
        
        public static ERecaudaResult<T> SuccessResult(T data, long responseTime = 0)
        {
            return new ERecaudaResult<T>
            {
                Success = true,
                Data = data,
                ResponseTime = responseTime
            };
        }
        
        public static ERecaudaResult<T> ErrorResult(string message, Exception exception = null)
        {
            return new ERecaudaResult<T>
            {
                Success = false,
                Message = message,
                Exception = exception
            };
        }
    }
}