using System;
using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using System.Linq;

namespace MicPersonas20.Controllers
{
    public interface IERecaudaClient
    {
        Task<ERecaudaResult<PingResponse>> PingAsync();
        Task<ERecaudaResult<ChangePasswordResponse>> ChangePasswordAsync(ChangePasswordRequest request);
        Task<ERecaudaResult<ConsultarRecaudacionFechasResponse>> ConsultarRecaudacionFechasAsync(ConsultarRecaudacionFechasRequest request);
        Task<ERecaudaResult<ConsultarComprobanteResponse>> ConsultarComprobanteAsync(ConsultarComprobanteRequest request);
        Task<ERecaudaResult<ConsultarComprobantesCabeceraResponse>> ConsultarComprobantesCabeceraAsync(ConsultarComprobantesCabeceraRequest request);
        Task<ERecaudaResult<SolicitudRecaudacionResponse>> SolicitudRecaudacionAsync(SolicitudRecaudacionRequest request);
    }

    [Route("api/[controller]")]
    public class ERecaudaClient : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly ERecaudaConfiguration _configuration;
        private readonly ILogger<ERecaudaClient> _logger;

        public ERecaudaClient(HttpClient httpClient, ERecaudaConfiguration configuration, ILogger<ERecaudaClient> logger)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            ConfigureHttpClient();
        }

        private void ConfigureHttpClient()
        {
            _httpClient.BaseAddress = new Uri(_configuration.BaseUrl);
            _httpClient.Timeout = TimeSpan.FromSeconds(_configuration.TimeoutSeconds);
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "ERecauda .NET Client 1.0");
            _httpClient.DefaultRequestHeaders.Add("SOAPAction", "");
        }

        [HttpPost]
        [Route("PingAsync")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<ERecaudaResult<PingResponse>> PingAsync()
        {
            var stopwatch = Stopwatch.StartNew();
            
            try
            {
                _logger.LogInformation("Ejecutando Ping Service");
                
                var soapEnvelope = CreateSoapEnvelope("Ping", 
                    "<m:Ping xmlns:m=\"http://erecauda.mecon.ar/\"/>");

                var response = await SendSoapRequestAsync("Ping", soapEnvelope);
                stopwatch.Stop();

                if (response.Success)
                {
                    return ERecaudaResult<PingResponse>.SuccessResult(new PingResponse
                    {
                        Success = true,
                        Message = "Ping exitoso",
                        ResponseTime = stopwatch.ElapsedMilliseconds
                    }, stopwatch.ElapsedMilliseconds);
                }

                return ERecaudaResult<PingResponse>.ErrorResult(response.Message);
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Error en Ping Service");
                return ERecaudaResult<PingResponse>.ErrorResult("Error en Ping Service", ex);
            }
        }

        [HttpPost]
        [Route("ChangePasswordAsync")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<ERecaudaResult<ChangePasswordResponse>> ChangePasswordAsync(ChangePasswordRequest request)
        {
            var stopwatch = Stopwatch.StartNew();
            
            try
            {
                _logger.LogInformation("Ejecutando Change Password Service");
                
                var bodyContent = $@"
                    <m:CambiarClave xmlns:m=""http://erecauda.mecon.ar/"">
                        <m:usuario>{request.Usuario}</m:usuario>
                        <m:claveActual>{request.Password}</m:claveActual>
                        <m:claveNueva>{request.NewPassword}</m:claveNueva>
                    </m:CambiarClave>";

                var soapEnvelope = CreateSoapEnvelope("CambiarClave", bodyContent);
                var response = await SendSoapRequestAsync("CambiarClave", soapEnvelope);
                stopwatch.Stop();

                if (response.Success)
                {
                    return ERecaudaResult<ChangePasswordResponse>.SuccessResult(new ChangePasswordResponse
                    {
                        Success = true,
                        Message = "Contraseña cambiada exitosamente"
                    }, stopwatch.ElapsedMilliseconds);
                }

                return ERecaudaResult<ChangePasswordResponse>.ErrorResult(response.Message);
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Error en Change Password Service");
                return ERecaudaResult<ChangePasswordResponse>.ErrorResult("Error al cambiar contraseña", ex);
            }
        }

        [HttpPost]
        [Route("ConsultarRecaudacionFechasAsync")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<ERecaudaResult<ConsultarRecaudacionFechasResponse>> ConsultarRecaudacionFechasAsync(ConsultarRecaudacionFechasRequest request)
        {
            var stopwatch = Stopwatch.StartNew();
            
            try
            {
                _logger.LogInformation("Ejecutando Consultar Recaudación por Fechas");
                
                var bodyContent = $@"
                    <m:ConsultarRecaudacionFechas xmlns:m=""http://erecauda.mecon.ar/"">
                        <m:usuario>{request.Usuario}</m:usuario>
                        <m:clave>{request.Password}</m:clave>
                        <m:fechaDesde>{request.FechaDesde:yyyy-MM-dd}</m:fechaDesde>
                        <m:fechaHasta>{request.FechaHasta:yyyy-MM-dd}</m:fechaHasta>
                    </m:ConsultarRecaudacionFechas>";

                var soapEnvelope = CreateSoapEnvelope("ConsultarRecaudacionFechas", bodyContent);
                var response = await SendSoapRequestAsync("ConsultarRecaudacionFechas", soapEnvelope);
                stopwatch.Stop();

                if (response.Success)
                {
                    var parsedData = ParseRecaudacionFechasResponse(response.Data);
                    return ERecaudaResult<ConsultarRecaudacionFechasResponse>.SuccessResult(parsedData, stopwatch.ElapsedMilliseconds);
                }

                return ERecaudaResult<ConsultarRecaudacionFechasResponse>.ErrorResult(response.Message);
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Error en Consultar Recaudación por Fechas");
                return ERecaudaResult<ConsultarRecaudacionFechasResponse>.ErrorResult("Error al consultar recaudación", ex);
            }
        }

        [HttpPost]
        [Route("ConsultarComprobanteAsync")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<ERecaudaResult<ConsultarComprobanteResponse>> ConsultarComprobanteAsync(ConsultarComprobanteRequest request)
        {
            var stopwatch = Stopwatch.StartNew();
            
            try
            {
                _logger.LogInformation("Ejecutando Consultar Comprobante por ID");
                
                var bodyContent = $@"
                    <m:ConsultarComprobante xmlns:m=""http://erecauda.mecon.ar/"">
                        <m:usuario>{request.Usuario}</m:usuario>
                        <m:clave>{request.Password}</m:clave>
                        <m:comprobanteId>{request.ComprobanteId}</m:comprobanteId>
                    </m:ConsultarComprobante>";

                var soapEnvelope = CreateSoapEnvelope("ConsultarComprobante", bodyContent);
                var response = await SendSoapRequestAsync("ConsultarComprobante", soapEnvelope);
                stopwatch.Stop();

                if (response.Success)
                {
                    var parsedData = ParseComprobanteResponse(response.Data);
                    return ERecaudaResult<ConsultarComprobanteResponse>.SuccessResult(parsedData, stopwatch.ElapsedMilliseconds);
                }

                return ERecaudaResult<ConsultarComprobanteResponse>.ErrorResult(response.Message);
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Error en Consultar Comprobante");
                return ERecaudaResult<ConsultarComprobanteResponse>.ErrorResult("Error al consultar comprobante", ex);
            }
        }

        [HttpPost]
        [Route("ConsultarComprobantesCabeceraAsync")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<ERecaudaResult<ConsultarComprobantesCabeceraResponse>> ConsultarComprobantesCabeceraAsync(ConsultarComprobantesCabeceraRequest request)
        {
            var stopwatch = Stopwatch.StartNew();
            
            try
            {
                _logger.LogInformation("Ejecutando Consultar Comprobantes por Cabecera");
                
                var bodyContent = $@"
                    <m:ConsultarComprobantesCabecera xmlns:m=""http://erecauda.mecon.ar/"">
                        <m:usuario>{request.Usuario}</m:usuario>
                        <m:clave>{request.Password}</m:clave>
                        <m:fechaDesde>{request.FechaDesde:yyyy-MM-dd}</m:fechaDesde>
                        <m:fechaHasta>{request.FechaHasta:yyyy-MM-dd}</m:fechaHasta>";

                if (!string.IsNullOrEmpty(request.ConceptoId))
                    bodyContent += $"<m:conceptoId>{request.ConceptoId}</m:conceptoId>";
                
                if (!string.IsNullOrEmpty(request.CUIT))
                    bodyContent += $"<m:cuit>{request.CUIT}</m:cuit>";

                bodyContent += "</m:ConsultarComprobantesCabecera>";

                var soapEnvelope = CreateSoapEnvelope("ConsultarComprobantesCabecera", bodyContent);
                var response = await SendSoapRequestAsync("ConsultarComprobantesCabecera", soapEnvelope);
                stopwatch.Stop();

                if (response.Success)
                {
                    var parsedData = ParseComprobantesCabeceraResponse(response.Data);
                    return ERecaudaResult<ConsultarComprobantesCabeceraResponse>.SuccessResult(parsedData, stopwatch.ElapsedMilliseconds);
                }

                return ERecaudaResult<ConsultarComprobantesCabeceraResponse>.ErrorResult(response.Message);
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Error en Consultar Comprobantes por Cabecera");
                return ERecaudaResult<ConsultarComprobantesCabeceraResponse>.ErrorResult("Error al consultar comprobantes", ex);
            }
        }

        [HttpPost]
        [Route("SolicitudRecaudacionAsync")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<ERecaudaResult<SolicitudRecaudacionResponse>> SolicitudRecaudacionAsync(SolicitudRecaudacionRequest request)
        {
            var stopwatch = Stopwatch.StartNew();
            
            try
            {
                _logger.LogInformation("Ejecutando Solicitud Recaudación Internet");
                
                var bodyContent = $@"
                    <m:SolicitudRecaudacionInternet xmlns:m=""http://erecauda.mecon.ar/"">
                        <m:usuario>{request.Usuario}</m:usuario>
                        <m:clave>{request.Password}</m:clave>
                        <m:fechaVencimiento>{request.FechaVencimiento:yyyy-MM-dd}</m:fechaVencimiento>
                        <m:importe>{request.Importe:F2}</m:importe>
                        <m:concepto>{request.Concepto}</m:concepto>
                        <m:contribuyenteNombre>{request.ContribuyenteNombre}</m:contribuyenteNombre>
                        <m:contribuyenteCuit>{request.ContribuyenteCUIT}</m:contribuyenteCuit>";

                if (!string.IsNullOrEmpty(request.Observaciones))
                    bodyContent += $"<m:observaciones>{request.Observaciones}</m:observaciones>";

                bodyContent += "</m:SolicitudRecaudacionInternet>";

                var soapEnvelope = CreateSoapEnvelope("SolicitudRecaudacionInternet", bodyContent);
                var response = await SendSoapRequestAsync("SolicitudRecaudacionInternet", soapEnvelope);
                stopwatch.Stop();

                if (response.Success)
                {
                    var parsedData = ParseSolicitudRecaudacionResponse(response.Data);
                    return ERecaudaResult<SolicitudRecaudacionResponse>.SuccessResult(parsedData, stopwatch.ElapsedMilliseconds);
                }

                return ERecaudaResult<SolicitudRecaudacionResponse>.ErrorResult(response.Message);
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Error en Solicitud Recaudación");
                return ERecaudaResult<SolicitudRecaudacionResponse>.ErrorResult("Error al crear solicitud de recaudación", ex);
            }
        }

        private async Task<SoapResponse> SendSoapRequestAsync(string action, string soapEnvelope)
        {
            try
            {
                var content = new StringContent(soapEnvelope, Encoding.UTF8, "application/soap+xml");
                content.Headers.Add("SOAPAction", $"http://erecauda.mecon.ar/{action}");

                _logger.LogDebug("Enviando request SOAP para acción: {Action}", action);

                var response = await _httpClient.PostAsync("", content);
                var responseContent = await response.Content.ReadAsStringAsync();

                _logger.LogDebug("Response status: {StatusCode}", response.StatusCode);
                _logger.LogDebug("Response content: {Content}", responseContent);

                if (response.IsSuccessStatusCode)
                {
                    // Check for SOAP fault
                    if (responseContent.Contains("soap:Fault") || responseContent.Contains("faultstring"))
                    {
                        var faultMessage = ExtractSoapFault(responseContent);
                        return new SoapResponse { Success = false, Message = faultMessage };
                    }

                    return new SoapResponse { Success = true, Data = responseContent };
                }

                return new SoapResponse
                {
                    Success = false,
                    Message = $"HTTP Error {response.StatusCode}: {response.ReasonPhrase}"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error enviando request SOAP");
                return new SoapResponse
                {
                    Success = false,
                    Message = $"Error de comunicación: {ex.Message}"
                };
            }
        }

        private string CreateSoapEnvelope(string action, string bodyContent)
        {
            var messageId = Guid.NewGuid().ToString();
            var timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");

            return $@"<?xml version=""1.0"" encoding=""utf-8""?>
<soap:Envelope 
    xmlns:soap=""http://www.w3.org/2003/05/soap-envelope""
    xmlns:wsa=""http://www.w3.org/2005/08/addressing""
    xmlns:wsse=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd""
    xmlns:wsu=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"">
    <soap:Header>
        <wsa:Action>http://erecauda.mecon.ar/{action}</wsa:Action>
        <wsa:MessageID>urn:uuid:{messageId}</wsa:MessageID>
        <wsa:To>{_configuration.BaseUrl}</wsa:To>
        <wsse:Security soap:mustUnderstand=""true"">
            <wsu:Timestamp wsu:Id=""TS-{messageId}"">
                <wsu:Created>{timestamp}</wsu:Created>
                <wsu:Expires>{DateTime.UtcNow.AddMinutes(5):yyyy-MM-ddTHH:mm:ssZ}</wsu:Expires>
            </wsu:Timestamp>
            <wsse:UsernameToken wsu:Id=""UsernameToken-{messageId}"">
                <wsse:Username>{_configuration.Usuario}</wsse:Username>
                <wsse:Password Type=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordText"">{_configuration.Password}</wsse:Password>
            </wsse:UsernameToken>
        </wsse:Security>
    </soap:Header>
    <soap:Body>
        {bodyContent}
    </soap:Body>
</soap:Envelope>";
        }


        [HttpPost]
        [Route("ConsultarPersonaAsync")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public async Task<PersonaArcaResult> ConsultarPersonaAsync(
       string token,
       string sign,
       long cuitRepresentada,
       long idPersona,
       bool homologacion = false)
        {
            var url = homologacion
                ? "https://awshomo.arca.gov.ar/sr-padron/webservices/personaServiceA5"
                : "https://aws.arca.gov.ar/sr-padron/webservices/personaServiceA5";

            var soapEnvelope = $@"<?xml version=""1.0"" encoding=""utf-8""?>
<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/""
                  xmlns:a5=""http://a5.soap.ws.server.puc.sr/"">
  <soapenv:Header/>
  <soapenv:Body>
    <a5:getPersona>
      <token>{System.Security.SecurityElement.Escape(token)}</token>
      <sign>{System.Security.SecurityElement.Escape(sign)}</sign>
      <cuitRepresentada>{cuitRepresentada}</cuitRepresentada>
      <idPersona>{idPersona}</idPersona>
    </a5:getPersona>
  </soapenv:Body>
</soapenv:Envelope>";

            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Content = new StringContent(soapEnvelope, Encoding.UTF8, "text/xml");

            // Algunos WS SOAP aceptan SOAPAction vacío; este suele funcionar bien:
            request.Headers.Add("SOAPAction", "\"\"");

            var response = await _httpClient.SendAsync(request);
            var responseXml = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Error HTTP ARCA: {(int)response.StatusCode} - {response.ReasonPhrase}\n{responseXml}");
            }

            return ParsearRespuesta(responseXml);
        }
        public class PersonaArcaResult
        {
            public long? IdPersona { get; set; }
            public string TipoClave { get; set; }
            public string TipoPersona { get; set; }
            public string Nombre { get; set; }
            public string Apellido { get; set; }
            public string RazonSocial { get; set; }
            public string EstadoClave { get; set; }
            public string EsSucesion { get; set; }
            public string MesCierre { get; set; }

            public string DireccionFiscal { get; set; }
            public string LocalidadFiscal { get; set; }
            public string ProvinciaFiscal { get; set; }
            public string CodigoPostalFiscal { get; set; }

            public string ErrorConstancia { get; set; }
        }
        private static PersonaArcaResult ParsearRespuesta(string xml)
        {
            var doc = XDocument.Parse(xml);

            XNamespace soap = "http://schemas.xmlsoap.org/soap/envelope/";

            // Namespace real de respuesta puede venir con prefijo ns2, ns3, etc.
            var body = doc.Root?.Element(soap + "Body");
            if (body == null)
                throw new Exception("La respuesta SOAP no contiene Body.");

            // Busca personaReturn sin depender tanto del prefijo
            var personaReturn = BuscarPrimerElementoPorNombreLocal(body, "personaReturn");
            if (personaReturn == null)
                throw new Exception("No se encontró personaReturn en la respuesta.");

            var datosGenerales = BuscarPrimerElementoPorNombreLocal(personaReturn, "datosGenerales");
            var domicilioFiscal = BuscarPrimerElementoPorNombreLocal(datosGenerales, "domicilioFiscal");
            var errorConstancia = BuscarPrimerElementoPorNombreLocal(personaReturn, "errorConstancia");

            return new PersonaArcaResult
            {
                IdPersona = Convert.ToInt64( GetValue(datosGenerales, "idPersona")),
                TipoClave = GetValue(datosGenerales, "tipoClave"),
                TipoPersona = GetValue(datosGenerales, "tipoPersona"),
                Nombre = GetValue(datosGenerales, "nombre"),
                Apellido = GetValue(datosGenerales, "apellido"),
                RazonSocial = GetValue(datosGenerales, "razonSocial"),
                EstadoClave = GetValue(datosGenerales, "estadoClave"),
                EsSucesion = GetValue(datosGenerales, "esSucesion"),
                MesCierre = GetValue(datosGenerales, "mesCierre"),

                DireccionFiscal = GetValue(domicilioFiscal, "direccion"),
                LocalidadFiscal = GetValue(domicilioFiscal, "localidad"),
                ProvinciaFiscal = GetValue(domicilioFiscal, "descripcionProvincia"),
                CodigoPostalFiscal = GetValue(domicilioFiscal, "codPostal"),

                ErrorConstancia = errorConstancia?.Value
            };
        }
        public long? GetValueLong(XElement parent, string localName)
        {
            var value = GetValue(parent, localName);
            long parsed;
            return long.TryParse(value, out parsed) ? (long?)parsed : null;
        }
        private static XElement BuscarPrimerElementoPorNombreLocal(XElement parent, string localName)
        {
            if (parent == null) return null;

            foreach (var el in parent.DescendantsAndSelf())
            {
                if (el.Name.LocalName == localName)
                    return el;
            }

            return null;
        }

        private static string GetValue(XElement parent, string localName)
        {
            if (parent == null) return null;

            foreach (var el in parent.Elements())
            {
                if (el.Name.LocalName == localName)
                    return el.Value;
            }

            return null;
        }


        private string ExtractSoapFault(string soapResponse)
        {
            try
            {
                var doc = XDocument.Parse(soapResponse);
                var faultString = doc.Descendants().FirstOrDefault(x => x.Name.LocalName == "faultstring");
                return faultString?.Value ?? "Error SOAP desconocido";
            }
            catch
            {
                return "Error SOAP - No se pudo parsear la respuesta";
            }
        }

        // Parsing methods for responses
        private ConsultarRecaudacionFechasResponse ParseRecaudacionFechasResponse(string xmlResponse)
        {
            // TODO: Implement XML parsing logic
            return new ConsultarRecaudacionFechasResponse 
            { 
                Success = true, 
                Message = "Datos obtenidos exitosamente",
                Items = new RecaudacionItem[0],
                TotalCount = 0
            };
        }

        private ConsultarComprobanteResponse ParseComprobanteResponse(string xmlResponse)
        {
            // TODO: Implement XML parsing logic
            return new ConsultarComprobanteResponse 
            { 
                Success = true, 
                Message = "Comprobante obtenido exitosamente",
                Comprobante = new ComprobanteDetalle()
            };
        }

        private ConsultarComprobantesCabeceraResponse ParseComprobantesCabeceraResponse(string xmlResponse)
        {
            // TODO: Implement XML parsing logic
            return new ConsultarComprobantesCabeceraResponse 
            { 
                Success = true, 
                Message = "Comprobantes obtenidos exitosamente",
                Comprobantes = new ComprobanteDetalle[0],
                TotalCount = 0
            };
        }

        private SolicitudRecaudacionResponse ParseSolicitudRecaudacionResponse(string xmlResponse)
        {
            // TODO: Implement XML parsing logic
            return new SolicitudRecaudacionResponse 
            { 
                Success = true, 
                Message = "Solicitud creada exitosamente",
                ComprobanteId = "123456",
                CodigoBarra = "123456789012345678901234567890",
                URLPago = "https://erecauda.mecon.ar/pago/123456"
            };
        }

        private class SoapResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; }
            public string Data { get; set; }
        }
    }
}