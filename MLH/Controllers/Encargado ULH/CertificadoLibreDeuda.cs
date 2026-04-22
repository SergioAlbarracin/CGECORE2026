using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using MicPersonas20.Services;
using System.Linq;
using System;
using System.Drawing;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using System.IO;
using Microsoft.AspNetCore.Identity;
using QRCoder;

namespace MicPersonas20.Controllers
{
    public class CertificadoLibreDeudaController : BaseController
    {
        ApiMicPersonas20 api = new ApiMicPersonas20();
        public CertificadoLibreDeudaController(MicPersonas20Context context, SignInManager<DAL.Data.User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult CertificadosLibreDeudaDataTable()
        {
            var persona = _common.TraePersona();
            var certificados = Context.CertificadosLibreDeuda.Where(x=> x.Persona.Unidad.ULH.Id==persona.Unidad.ULH.Id || persona.EsAdministrador==true).Select(x => new CertificadosLibreDeudaDTO { Id = x.Id, Apellido = x.Persona.Apellido, Categoria = x.Persona.Categoria.Abreviatura, Fecha = x.Fecha, Nombres = x.Persona.Nombres, Observaciones = x.Observaciones, Unidad = x.Persona.Unidad.Codigo + " - " + x.Persona.Unidad.Nombre }).OrderByDescending(x => x.Fecha).AsQueryable();
            return DataTable(certificados);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            return PartialView();
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Create(CertificadosLibreDeuda certificado)
        {
            certificado.Fecha = DateTime.Now;
            certificado.Persona = Context.Personas.Find(certificado.Persona.Id);
            Context.CertificadosLibreDeuda.Add(certificado);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se cargo correctamente el Certificado de Libre Deuda");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            try
            {
                var certificado = Context.CertificadosLibreDeuda.Find(id);
                certificado.FechaBaja = DateTime.Now;
                Context.CertificadosLibreDeuda.Update(certificado);
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception)
            {
                return RedirectToAction("_Index", id);
            }
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            return PartialView(Context.CertificadosLibreDeuda.FirstOrDefault(s => s.Id == id));
        }
        [HttpPost]
        [ValidarPermisos]
        public async Task<ActionResult> _Edit(CertificadosLibreDeuda certificado)
        {
            var d = Context.CertificadosLibreDeuda.Find(certificado.Id);
            d.Observaciones = certificado.Observaciones;
            Context.CertificadosLibreDeuda.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se modifico corretamente el Certificado");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _Reporte(int Id)
        {
            ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult VerDocumento(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            return new FileContentResult(common.Reporting("CertificadoLibreDeuda", parametros, "PDF", Context), "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _SolicitaFirma(int Id)
        {
            var persona = _common.TraePersona();
            ViewBag.FirmantesFrecuentes = Context.FirmantesFrecuentes.Where(x => x.Baja == null && x.Usuario.DNI == Convert.ToInt64(User.Identity.Name)).OrderBy(x => x.Firmante.Apellido).ThenBy(x => x.Firmante.Nombres).Select(g => new SelectListItem() { Text = g.Firmante.Apellido + ", " + g.Firmante.Nombres + " - " + g.Cargo, Value = g.Firmante.DNI.ToString() });
            var documento = new GeneraDocumentoDTO();
            documento.Id = Id;
            return PartialView(documento);
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _SolicitaFirma(int Id, int FirmanteDNI)
        {
            var certificado = Context.CertificadosLibreDeuda.Find(Id);
            string parametros = "&id=" + Id.ToString();
            var documentonuevo = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, common.Reporting("CertificadoLibreDeuda", parametros, "PDF", Context), "Certificado Libre Deuda Correspondiente a:  " + certificado.Persona.Apellido + ", " + certificado.Persona.Nombres, 26, FirmanteDNI);
            certificado.Token = documentonuevo.Token;
            var stream = new MemoryStream();
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(certificado.Token, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);
            qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
            certificado.QR = stream.ToArray();
            Context.CertificadosLibreDeuda.Update(certificado);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Cadena de Firmas Iniciada Con Exito!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        [HttpPost]
        public JsonResult BuscarPersonas(string Persona)
        {
            var usuario = _common.TraePersona();
            int LiquidacionId = Convert.ToInt32(Request.Cookies["LiquidacionIdMensual"]);
            string apellido = "";
            string nombres = "";
            int DNI = 0;
            Int32.TryParse(Persona.Trim(), out DNI);
            if (DNI == 0)
            {
                if (Persona.Contains(","))
                {
                    apellido = Persona.Split(',')[0].Trim();
                    nombres = Persona.Split(',')[1].Trim();
                }
                else
                {
                    apellido = Persona;
                    nombres = "";
                }
                var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == LiquidacionId && (x.Unidad.ULH.Id == usuario.Unidad.ULH.Id || usuario.NivelEjercito == true || usuario.EsAdministrador == true) && x.Persona.Apellido.Contains(apellido) && x.Persona.Nombres.Contains(nombres)).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Persona.Apellido.Trim()}, {x.Persona.Nombres.Trim()}",
                    Value = x.Persona.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
            else
            {
                var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == LiquidacionId && (x.Unidad.ULH.Id == usuario.Unidad.ULH.Id || usuario.NivelEjercito == true || usuario.EsAdministrador == true) && x.Persona.DNI == DNI).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Persona.Apellido.Trim()}, {x.Persona.Nombres.Trim()}",
                    Value = x.Persona.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }
    }
}