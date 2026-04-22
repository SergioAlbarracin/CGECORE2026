using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using MicPersonas20.Services;
using System.Linq;
using System;
using Microsoft.AspNetCore.Http;
using System.Drawing;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using System.IO;
using System.Collections.Generic;
using OfficeOpenXml;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class Ley22674Controller : BaseController
    {
        ApiIntranetEA api = new ApiIntranetEA();
        public Ley22674Controller(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            ViewBag.Tipos = Context.TiposLiquidacionesVarias.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return View();
        }
        [ValidarPermisos]
        public IActionResult Ley22674DataTable(int tipoId)
        {
            var liquidaciones = Context.LiquidacionesVarias.Where(x=>x.Baja==null && x.Tipo.Id==tipoId).Select(x => new LiquidacionesVariasDTO {Numero= (x.NumeroLiquidacionAnterior == 0 ? x.Id.ToString() : (x.NumeroLiquidacionAnterior.ToString() + "/" + x.AnoLiquidacionAnterior.ToString())), Id = x.Id,BeneficiarioApellido=x.BeneficiarioApellido,BeneficiarioNombres=x.BeneficiarioNombres,FechaLiquidacion=x.FechaLiquidacion,CausanteApellido=x.CausanteApellido,CausanteDNI=x.CausanteDNI.ToString(),CausanteNombres=x.CausanteNombres,Expediente=x.Expediente,Fecha=x.Fecha,ImporteLiquidado=x.ImporteLiquidado,Estado=x.Token==null?"Ingresado":Context.DocumentosFirmas.Count(z=>z.Documento.Token==x.Token && z.Firmada==null)>0?"Esperando Firma":"Firmado", EstadoId = x.Token == null ? 1 : Context.DocumentosFirmas.Count(z => z.Documento.Token == x.Token && z.Firmada == null) > 0 ? 2 : 3,TipoLiquidacion=x.Tipo.Nombre }).OrderByDescending(x => x.Fecha).AsQueryable();
            return DataTable(liquidaciones);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            ViewBag.Provincias = Context.Provincias.OrderBy(x => x.Nomnre).Select(g => new SelectListItem() { Text = g.Nomnre, Value = g.Id.ToString() });
            ViewBag.Unidades = Context.Unidades.Where(x=>x.Nombre!="").OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo+" - "+g.Nombre, Value = g.Id.ToString() });
            ViewBag.Categorias = Context.Categorias.Where(x => x.CodigoCGE==2399 || x.Id== 1316 || ( x.CodigoCGE >= 2100 && x.CodigoCGE <= 2214)).OrderBy(x => x.CodigoCGE).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Tipos = Context.TiposLiquidacionesVarias.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Liquidaciones = Context.LiquidacionesVarias.Where(x => x.Baja == null && x.CausanteDNI == 0).OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = (g.NumeroLiquidacionAnterior == 0 ? g.Id.ToString() : (g.NumeroLiquidacionAnterior.ToString() + "/" + g.AnoLiquidacionAnterior.ToString())) + " - " + g.CausanteApellido + ", " + g.CausanteNombres + " - " + g.Tipo.Nombre, Value = g.Id.ToString() });
            return PartialView();
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Create(LiquidacionesVarias liquidacion,IFormFile binario)
        {
            var existente = Context.LiquidacionesVarias.FirstOrDefault(x => x.Tipo.Id==liquidacion.Tipo.Id && x.CausanteDNI == liquidacion.CausanteDNI && x.Baja==null && liquidacion.Reliquida.Id==0);
            if (existente!=null)
            {
                AddPageAlerts(PageAlertType.Error, "DNI de Causante Ya Existente!!!!");
                return RedirectToAction("Index", "Ley22674");
            }
            liquidacion.Tipo = Context.TiposLiquidacionesVarias.Find(liquidacion.Tipo.Id);
            liquidacion.UsuarioCarga = _common.TraePersona();
            liquidacion.EscalaIncapacidad = Context.EscalasIncapacidades.FirstOrDefault(x => x.Desde <= liquidacion.PorcentajeIncapacidad && x.Hasta >= liquidacion.PorcentajeIncapacidad);
            liquidacion.Provincia = Context.Provincias.Find(liquidacion.Provincia.Id);
            if (liquidacion.Reliquida.Id>0)
            {
                liquidacion.Reliquida = Context.LiquidacionesVarias.Find(liquidacion.Reliquida.Id);
            }
            else
            {
                liquidacion.Reliquida = null;
            }
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == liquidacion.CausanteDNI);
            if (persona!=null)
            {
                liquidacion.Persona = persona;
            }
            if (liquidacion.Tipo.Id == 1 || liquidacion.Tipo.Id==4)
            {
                liquidacion.ValorTenienteGeneral = Convert.ToDecimal(Context.EscalasCabecera.FirstOrDefault(x => x.FechaBaja==null && x.Desde <= liquidacion.FechaCarga && x.Hasta >= liquidacion.FechaCarga).ValorReferenciaViatico);
            }
            else
            {
                liquidacion.ValorTenienteGeneral = Convert.ToDecimal(Context.EscalasCabecera.FirstOrDefault(x => x.FechaBaja==null && x.Desde <= liquidacion.Fecha && x.Hasta >= liquidacion.Fecha).ValorReferenciaViatico);
            }
            liquidacion.CausanteCategoria = Context.Categorias.Find(liquidacion.CausanteCategoria.Id);
            liquidacion.Unidad = Context.Unidades.Find(liquidacion.Unidad.Id);
            if (liquidacion.Tipo.Id == 1 || liquidacion.Tipo.Id==4)
            {
                liquidacion.CoeficienteAplicado = 10;
            }
            if (liquidacion.Tipo.Id == 2)
            {
                if (liquidacion.PorcentajeIncapacidad>=60)
                {
                    liquidacion.CoeficienteAplicado = liquidacion.CausanteCategoria.SituacionInutilizacion;
                }
                else
                {
                    var porcentaje = liquidacion.EscalaIncapacidad.Porcentaje/100;
                    liquidacion.CoeficienteAplicado = liquidacion.CausanteCategoria.SituacionInutilizacion*porcentaje;

                }
            }
            if (liquidacion.Tipo.Id == 3)
            {
                liquidacion.CoeficienteAplicado = liquidacion.CausanteCategoria.SituacionFallecimiento;
            }
            liquidacion.ImporteLiquidado = (liquidacion.ValorTenienteGeneral * liquidacion.CoeficienteAplicado) * (liquidacion.EscalaIncapacidad.Porcentaje / 100);
            if (liquidacion.Tipo.Id == 4 && liquidacion.Reliquida.Id > 0)
            {
                liquidacion.ImporteLiquidado = liquidacion.ImporteLiquidado- liquidacion.Reliquida.ImporteLiquidado;
            }
            liquidacion.ImporteLetras = common.NumeroALetras(Convert.ToDouble(liquidacion.ImporteLiquidado));
            if (binario != null)
            {
                if (!binario.FileName.ToUpper().Contains(".PDF"))
                {
                    AddPageAlerts(PageAlertType.Error, "Debe Seleccionar un Archivo PDF!!!!");
                    return RedirectToAction("Index", "Ley22674");
                }
                var memoryStream = new MemoryStream();
                binario.CopyTo(memoryStream);
                liquidacion.Binario = memoryStream.ToArray();
            }
            Context.LiquidacionesVarias.Add(liquidacion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se cargo correctamente la Liquidacion Ley 22.674");
            return RedirectToAction("Index", "Ley22674");
        }
        [ValidarPermisos]
        public IActionResult _Delete(int id)
        {
            try
            {
                var liquidacion = Context.LiquidacionesVarias.Find(id);
                liquidacion.Baja = DateTime.Now;
                liquidacion.UsuarioBaja = _common.TraePersona();
                Context.LiquidacionesVarias.Update(liquidacion);
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception)
            {
                return RedirectToAction("Index", "Ley22674");
            }
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            var liquidacion = Context.LiquidacionesVarias.Find(id);
            ViewBag.Provincias = Context.Provincias.OrderBy(x => x.Nomnre).Select(g => new SelectListItem() { Text = g.Nomnre, Value = g.Id.ToString() });
            ViewBag.Unidades = Context.Unidades.Where(x => x.Nombre != "").OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo + " - " + g.Nombre, Value = g.Id.ToString() });
            ViewBag.Categorias = Context.Categorias.Where(x => x.CodigoCGE == 2399 || x.Id == 1316 || (x.CodigoCGE >= 2100 && x.CodigoCGE <= 2214)).OrderBy(x => x.CodigoCGE).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Tipos = Context.TiposLiquidacionesVarias.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Liquidaciones = Context.LiquidacionesVarias.Where(x=>x.Baja==null && x.CausanteDNI==liquidacion.CausanteDNI).OrderBy(x => x.Id).Select(g => new SelectListItem() { Text = (g.NumeroLiquidacionAnterior == 0 ? g.Id.ToString() : (g.NumeroLiquidacionAnterior.ToString() + "/" + g.AnoLiquidacionAnterior.ToString())) + " - " + g.CausanteApellido + ", " + g.CausanteNombres + " - " + g.Tipo.Nombre, Value = g.Id.ToString() });
            return PartialView(liquidacion);
        }
        [HttpPost]
        [ValidarPermisos]
        public async Task<ActionResult> _Edit(LiquidacionesVarias liquidacion,IFormFile binario)
        {
            var d = Context.LiquidacionesVarias.Find(liquidacion.Id);
            if (binario != null)
            {
                if (!binario.FileName.ToUpper().Contains(".PDF"))
                {
                    AddPageAlerts(PageAlertType.Error, "Debe Seleccionar un Archivo PDF!!!!");
                    return RedirectToAction("Index", "Ley22674");
                }
                var memoryStream = new MemoryStream();
                binario.CopyTo(memoryStream);
                d.Binario = memoryStream.ToArray();
            }
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == liquidacion.CausanteDNI);
            if (persona != null)
            {
                d.Persona = persona;
            }
            if (liquidacion.Reliquida.Id > 0)
            {
                d.Reliquida = Context.LiquidacionesVarias.Find(liquidacion.Reliquida.Id);
            }
            else
            {
                d.Reliquida = Context.LiquidacionesVarias.Find(0); 
            }
            d.Tipo = Context.TiposLiquidacionesVarias.Find(liquidacion.Tipo.Id);
            d.Antiguedad = liquidacion.Antiguedad;
            d.BeneficiarioApellido = liquidacion.BeneficiarioApellido;
            d.FechaCarga = liquidacion.FechaCarga;
            d.BeneficiarioNombres = liquidacion.BeneficiarioNombres;
            d.CausanteApellido = liquidacion.CausanteApellido;
            d.CausanteDNI = liquidacion.CausanteDNI;
            d.CausanteNombres = liquidacion.CausanteNombres;
            d.CodigoUnidadSLU = liquidacion.CodigoUnidadSLU;
            d.Domicilio = liquidacion.Domicilio;
            d.CausanteCategoria = Context.Categorias.Find(liquidacion.CausanteCategoria.Id);
            d.Unidad = Context.Unidades.Find(liquidacion.Unidad.Id);
            d.PorcentajeIncapacidad = liquidacion.PorcentajeIncapacidad;
            if (d.Tipo.Id==2)
            {
                d.EscalaIncapacidad = Context.EscalasIncapacidades.FirstOrDefault(x => x.Desde <= d.PorcentajeIncapacidad && x.Hasta >= d.PorcentajeIncapacidad && x.Tipo.Id==2);
            }
            else if (d.Tipo.Id == 5 || d.Tipo.Id==6)
            {
                d.EscalaIncapacidad = Context.EscalasIncapacidades.FirstOrDefault(x => x.Desde <= d.PorcentajeIncapacidad && x.Hasta >= d.PorcentajeIncapacidad && x.Tipo.Id == 5);
            }
            else
            {
                d.EscalaIncapacidad = Context.EscalasIncapacidades.FirstOrDefault(x => x.Desde <= d.PorcentajeIncapacidad && x.Hasta >= d.PorcentajeIncapacidad && x.Tipo.Id==1);
            }
            if (d.EscalaIncapacidad==null)
            {
                d.EscalaIncapacidad = Context.EscalasIncapacidades.FirstOrDefault();
            }
            d.Provincia = Context.Provincias.Find(liquidacion.Provincia.Id);
            if (d.Tipo.Id==1 || d.Tipo.Id==4)
            {
                d.ValorTenienteGeneral = Convert.ToDecimal(Context.EscalasCabecera.FirstOrDefault(x => x.FechaBaja==null && x.Desde <= d.FechaCarga && x.Hasta >= d.FechaCarga).ValorReferenciaViatico);
            }
            else if (d.Tipo.Id==5 || d.Tipo.Id==6)
            {
                int categoriaid = d.CausanteCategoria.Id;
                if (d.CausanteCategoria.Soldado==true)
                {
                    categoriaid = Context.Categorias.FirstOrDefault(x => x.CodigoCGE == 2207).Id;
                }
                d.ValorTenienteGeneral = Convert.ToDecimal(Context.EscalasRenglones.FirstOrDefault(x => x.Cabecera.FechaBaja == null && x.Cabecera.Desde <= d.FechaCarga && x.Cabecera.Hasta >= d.FechaCarga && x.Categoria.Id==categoriaid).Haber);
            }
            else
            {
                d.ValorTenienteGeneral = Convert.ToDecimal(Context.EscalasCabecera.FirstOrDefault(x => x.FechaBaja==null && x.Desde <= d.Fecha && x.Hasta >= d.Fecha).ValorReferenciaViatico);
            }
            d.SituacionRevista = d.SituacionRevista;
            if (d.Tipo.Id == 1 || d.Tipo.Id==4)
            {
                d.CoeficienteAplicado = 10;
            }
            if (liquidacion.Tipo.Id == 2)
            {
                if (liquidacion.PorcentajeIncapacidad >= 60)
                {
                    d.CoeficienteAplicado = d.CausanteCategoria.SituacionInutilizacion;
                }
                else
                {
                    d.CoeficienteAplicado = d.CausanteCategoria.SituacionInutilizacion;

                }
            }
            if (d.Tipo.Id == 3)
            {
                d.CoeficienteAplicado = d.CausanteCategoria.SituacionFallecimiento;
            }
            if (d.Tipo.Id==5 || d.Tipo.Id==6)
            {
                d.CoeficienteAplicado = 1;
            }
            d.ImporteLiquidado = (d.ValorTenienteGeneral * d.CoeficienteAplicado) * (d.EscalaIncapacidad.Porcentaje / 100);
            if (d.CantidadHaberes > 0)
            {
                d.ImporteLiquidado = d.ValorTenienteGeneral * d.CantidadHaberes;
            }
            if ((d.Tipo.Id == 4 || d.Tipo.Id==6) && d.Reliquida.Id > 0)
            {
                d.LiquidacionAnterior = d.Reliquida.ImporteLiquidado;
                d.ImporteLiquidado = d.ImporteLiquidado - d.Reliquida.ImporteLiquidado;
            }
            d.Expediente = liquidacion.Expediente;
            d.Fecha = liquidacion.Fecha;
            d.ImporteLetras = common.NumeroALetras(Convert.ToDouble(d.ImporteLiquidado));
            d.Representado = liquidacion.Representado;
            d.Observaciones = liquidacion.Observaciones;
            d.TelefonoContacto = liquidacion.TelefonoContacto;
            d.Localidad = liquidacion.Localidad;
            d.BeneficiarioDNI = liquidacion.BeneficiarioDNI;
            Context.LiquidacionesVarias.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se modifico corretamente el Documento Global");
            return RedirectToAction("Index", "Ley22674");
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
            var d = Context.LiquidacionesVarias.Find(Id);
            return new FileContentResult(d.Binario, "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _Liquidacion(int Id)
        {
            ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult VerLiquidacion(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            return new FileContentResult(common.Reporting("LiquidacionLey22674", parametros, "PDF", Context), "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _Rendicion(int Id)
        {
            ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult VerRendicion(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            return new FileContentResult(common.Reporting("RendicionLey22674", parametros, "PDF", Context), "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _Descarga(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            var liquidacion = Context.LiquidacionesVarias.Find(Id);
            return File(common.Reporting("RendicionLey22674", parametros, "EXCELOPENXML", Context), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", liquidacion.CausanteApellido+"_"+liquidacion.CausanteNombres + ".XLSX", true);
        }
        [ValidarPermisos]
        public IActionResult _Firma(int Id)
        {
            var persona = _common.TraePersona();
            var liquidacion = Context.LiquidacionesVarias.Find(Id);
            if (liquidacion.Token == null)
            {
                ViewBag.Firmado = false;
            }
            else
            {
                ViewBag.Firmado = true;
            }
            ViewBag.FirmantesFrecuentes = Context.FirmantesFrecuentes.Where(x => x.Baja == null && x.Usuario.DNI == Convert.ToInt64(User.Identity.Name)).OrderBy(x => x.Firmante.Apellido).ThenBy(x => x.Firmante.Nombres).Select(g => new SelectListItem() { Text = g.Firmante.Apellido + ", " + g.Firmante.Nombres + " - " + g.Cargo, Value = g.Firmante.DNI.ToString() });
            var documento = new GeneraDocumentoDTO();
            documento.Id = liquidacion.Id;
            return PartialView(documento);
        }
        [ValidarPermisos]
        public IActionResult SolicitaFirma(int Id, int FirmanteDNI)
        {
            var persona = _common.TraePersona();
            var liquidacion = Context.LiquidacionesVarias.Find(Id);
            string parametros = "&id=" + Id.ToString();
            liquidacion.FechaLiquidacion = DateTime.Now;
            Context.LiquidacionesVarias.Update(liquidacion);
            Context.SaveChanges();
            List<String> documentos = new List<String>();
            DocumentosSubidaDTO docuinterno = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, liquidacion.Binario, "Documento de "+liquidacion.Tipo.Nombre+" Nro: " +liquidacion.Id.ToString()+".pdf",16, 0);
            documentos.Add(docuinterno.Token);
            var documentonuevo = api.GeneraDocumentoEA(common.TraeUsuario(User.Identity.Name, Context).UAT, common.Reporting("RendicionLey22674", parametros, "PDF", Context), "Liquidacion "+liquidacion.Tipo.Nombre+" " + liquidacion.CausanteApellido+", "+liquidacion.CausanteNombres, 16, FirmanteDNI,documentos);
            liquidacion.Token = documentonuevo.Token;
            Context.LiquidacionesVarias.Update(liquidacion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Liquidacion Generada Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult AnulaFirma(int Id)
        {
            var persona = _common.TraePersona();
            var liquidacion = Context.LiquidacionesVarias.Find(Id);
            var documento = Context.Documentos.FirstOrDefault(x => x.Token == liquidacion.Token);
            documento.Baja = DateTime.Now;
            liquidacion.Token = null;
            Context.Documentos.Update(documento);
            Context.LiquidacionesVarias.Update(liquidacion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Firma Anulada Correctamente!!!");
            return RedirectToAction("index");
        }
    }
}