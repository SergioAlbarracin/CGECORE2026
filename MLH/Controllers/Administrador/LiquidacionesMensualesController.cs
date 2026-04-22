using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System.Threading.Tasks;
using DAL.Security;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using MicPersonas20.Services;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Net.Http;
using Microsoft.AspNetCore.Identity;
using System.Data;
using QRCoder;
using System.Drawing;
using Microsoft.SqlServer.Management.Smo;
using Castle.Core.Internal;
using Microsoft.Win32;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;

namespace MicPersonas20.Controllers
{
    public class LiquidacionesMensualesController : BaseController
    {
        public LiquidacionesMensualesController(MicPersonas20Context context, SignInManager<DAL.Data.User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult LiquidacionesMensualesDataTable()
        {
            var liquidaciones = Context.LiquidacionesMensuales.Where(x=>x.FechaBaja==null).OrderByDescending(x => x.Periodo).Select(x => new LiquidacionesDTO {UltimaLiquidacion=x.UltimaLiquidacion, FechaEmisionRecibo=x.FechaEmisionRecibo, FechaAperturaSubida = x.FechaAperturaSubida, FechaCierreSubida = x.FechaCierreSubida, Id = x.Id, LiquidacionId = x.LiquidacionId, Nombre = x.Nombre,Tipo=x.Tipo.Id,FechaInicio=x.FechaPeriodoInicio,Liquidable=(x.FechaPublicacionDGAF==null && x.FechaEmisionRecibo==null && x.FechaPublicacionULH==null)?true:false});
            return DataTable(liquidaciones);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            ViewBag.TiposLiquidaciones = Context.TiposLiquidaciones.Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.EscalasSalariales = Context.EscalasCabecera.Where(x => x.FechaBaja == null && x.Observaciones != null).OrderByDescending(x => x.Desde).Select(g => new SelectListItem() { Text = g.Observaciones, Value = g.Id.ToString() });
            return PartialView();
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Create(LiquidacionesMensuales liquidacion)
        {
            var tipo = Context.TiposLiquidaciones.Find(liquidacion.Tipo.Id);
            liquidacion.Tipo = tipo;
            liquidacion.FechaPeriodoInicio = Convert.ToDateTime(liquidacion.Periodo.ToString().Substring(4, 2) + "/01/" + liquidacion.Periodo.ToString().Substring(0, 4));
            liquidacion.FechaPeriodoFinal = liquidacion.FechaPeriodoInicio.AddMonths(1).AddDays(-1);
            liquidacion.Escala = Context.EscalasCabecera.Find(liquidacion.Escala.Id);
            var escala = Context.EscalasCabecera.FirstOrDefault(x => x.Desde >= liquidacion.FechaEmisionRecibo && x.Hasta <= liquidacion.FechaEmisionRecibo);
            if (escala!=null)
            {
                liquidacion.Escala = escala;
            }
            Context.LiquidacionesMensuales.Add(liquidacion);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se cargo correctamente la Liquidacion");
            return RedirectToAction("Index", "LiquidacionesMensuales");
        }
        [ValidarPermisos]
        public IActionResult Delete(int id)
        {
            try
            {
                LiquidacionesMensuales liquidacion = Context.LiquidacionesMensuales.Where(s => s.Id == id).First();
                liquidacion.FechaBaja = DateTime.Now;
                Context.LiquidacionesMensuales.Update(liquidacion);
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception)
            {
                return RedirectToAction("_Update", id);
            }
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            ViewBag.TiposLiquidaciones = Context.TiposLiquidaciones.Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.EscalasSalariales = Context.EscalasCabecera.Where(x=>x.FechaBaja==null && x.Observaciones!=null).OrderByDescending(x => x.Desde).Select(g => new SelectListItem() { Text = g.Observaciones, Value = g.Id.ToString() });
            return PartialView(Context.LiquidacionesMensuales.FirstOrDefault(s => s.Id == id));
        }
        [HttpPost]
        [ValidarPermisos]
        public async Task<ActionResult> _Edit(LiquidacionesMensuales liquidacion)
        {
            var d = Context.LiquidacionesMensuales.Find(liquidacion.Id);
            var tipo = Context.TiposLiquidaciones.Find(liquidacion.Tipo.Id);
            d.Tipo = tipo;
            d.Liquidaganancias = liquidacion.Liquidaganancias;
            d.LiquidaEmbargos = liquidacion.LiquidaEmbargos;
            d.LiquidaDescuentos = liquidacion.LiquidaDescuentos;
            d.UnidadRetributivaCivil = liquidacion.UnidadRetributivaCivil;
            d.UnidadRetributivaDocente = liquidacion.UnidadRetributivaDocente;
            d.FechaAperturaSubida = liquidacion.FechaAperturaSubida;
            d.FechaCierreBloqueos = liquidacion.FechaCierreBloqueos;
            d.LiquidaCiviles = liquidacion.LiquidaCiviles;
            d.LiquidaDocentes = liquidacion.LiquidaDocentes;
            d.LiquidaMilitares = liquidacion.LiquidaMilitares;
            d.FechaCierreSubida = liquidacion.FechaCierreSubida;
            d.FechaEmisionRecibo = liquidacion.FechaEmisionRecibo;
            d.Observaciones = liquidacion.Observaciones;
            d.CambioDolar = liquidacion.CambioDolar;
            d.FechaPublicacionDGAF = liquidacion.FechaPublicacionDGAF;
            d.FechaPublicacionULH = liquidacion.FechaPublicacionULH;
            d.LiquidacionId = liquidacion.LiquidacionId;
            d.FechaCierreCargaNovedades = liquidacion.FechaCierreCargaNovedades;
            d.FechaCierreFondosTerceros = liquidacion.FechaCierreFondosTerceros;
            d.Nombre = liquidacion.Nombre;
            d.FechaPago = liquidacion.FechaPago;
            d.Periodo = liquidacion.Periodo;
            d.FechaCotizacionDolarBNA = liquidacion.FechaCotizacionDolarBNA;
            d.FechaGeneraPlanillas = liquidacion.FechaGeneraPlanillas;
            d.FechaAperturaBajada = liquidacion.FechaAperturaBajada;
            d.Escala = Context.EscalasCabecera.Find(liquidacion.Escala.Id);
            d.NumeroLoteSIRHU = liquidacion.NumeroLoteSIRHU;
            d.NumeroCCD = liquidacion.NumeroCCD;
            d.FechaPeriodoInicio = Convert.ToDateTime(liquidacion.Periodo.ToString().Substring(4, 2) + "/01/" + liquidacion.Periodo.ToString().Substring(0, 4));
            d.FechaPeriodoFinal = d.FechaPeriodoInicio.AddMonths(1).AddDays(-1);
            d.NumeroSidifAportesPersonalesIOSFA = liquidacion.NumeroSidifAportesPersonalesIOSFA;
            d.NumeroSidifContribucionesPatronalesIOSFA = liquidacion.NumeroSidifContribucionesPatronalesIOSFA;
            d.NumeroSidifCargosVariosIOSFA = liquidacion.NumeroSidifCargosVariosIOSFA;
            d.VencimientoOPIOSFA = liquidacion.VencimientoOPIOSFA;
            d.FechaVencimientoRendicionCET = liquidacion.FechaVencimientoRendicionCET;
            d.EjecucionCambioDestinos = liquidacion.EjecucionCambioDestinos;
            d.FechaCierreDocumentacionCasinos = liquidacion.FechaCierreDocumentacionCasinos;
            var escala = Context.EscalasCabecera.FirstOrDefault(x => x.Desde >= liquidacion.FechaEmisionRecibo && x.Hasta <= liquidacion.FechaEmisionRecibo);
            if (escala != null)
            {
                d.Escala = escala;
            }
            Context.LiquidacionesMensuales.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se modifico corretamente la Liquidacion.");
            return RedirectToAction("Index", "LiquidacionesMensuales");
        }

        [ValidarPermisos]
        public ActionResult _Baja(int id)
        {
            BaseDataAccess db = new BaseDataAccess();
            //ProcesoBajada20(id,908);
            //        ProcesoBajada20(id, 910);
              //        ProcesoBajada20(id, 1038);
            ProcesoBajada20(id,0);
            ViewBag.CantidadDescontado = Context.DescuentosMensualesRenglones.Count(x=>x.Cabecera.Liquidacion.Id==id && x.ImporteDescontado>0);
            ViewBag.CantidadRechazado = Context.DescuentosMensualesRenglones.Count(x => x.Cabecera.Liquidacion.Id == id && x.ImporteRechazado > 0);
            ViewBag.ImporteDescontado = Context.DescuentosMensualesRenglones.Where(x => x.Cabecera.Liquidacion.Id == id && x.ImporteDescontado > 0).Sum(x=>x.ImporteDescontado);
            ViewBag.ImporteRechazado = Context.DescuentosMensualesRenglones.Where(x => x.Cabecera.Liquidacion.Id == id && x.ImporteRechazado > 0).Sum(x => x.ImporteRechazado);
            return PartialView(Context.LiquidacionesMensuales.Find(id));
        }
        [ValidarPermisos]
        public ActionResult _ActualizaCCD(int LiquidacionId)
        {
            var liquidacionelegida = Context.LiquidacionesMensuales.Find(LiquidacionId);
            BaseDataAccess db = new BaseDataAccess();
            var liquidaciones =db.GetDataTable("select liq_id,liq_numero,liq_nombre,liq_periodo from haberes..liquidaciones where liq_periodo=@periodo and liq_til_id=5", db.GetParameter("periodo", liquidacionelegida.Periodo));
            foreach (System.Data.DataRow liquidacion in liquidaciones.Rows)
            {
                var mensual = Context.LiquidacionesMensuales.FirstOrDefault(x => x.NumeroCCD == Convert.ToInt32(liquidacion["liq_numero"]) && x.Tipo.GestionCCD == true);
                if (mensual!=null)
                {
                    var renglonesborrar = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == mensual.Id);
                    Context.LiquidacionesRenglones.RemoveRange(renglonesborrar);
                    var personasborrar = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == mensual.Id);
                    Context.LiquidacionesPersonas.RemoveRange(personasborrar);
                    Context.SaveChanges();
                }
                else
                {
                    var mensualnueva = new LiquidacionesMensuales();
                    mensualnueva.Nombre = liquidacion["liq_nombre"].ToString();
                    mensualnueva.Tipo = Context.TiposLiquidaciones.FirstOrDefault(x => x.GestionCCD == true);
                    mensualnueva.NumeroCCD = Convert.ToInt32(liquidacion["liq_numero"]);
                    mensualnueva.Periodo= Convert.ToInt32(liquidacion["liq_periodo"]);
                    Context.LiquidacionesMensuales.Add(mensualnueva);
                    Context.SaveChanges();
                    mensual = Context.LiquidacionesMensuales.FirstOrDefault(x => x.NumeroCCD == Convert.ToInt32(liquidacion["liq_numero"]) && x.Tipo.GestionCCD == true);
                }
                var personas=db.GetDataTable("select uni_codigo,cat_codigo,leg_nou,leg_id from haberes..liquidaciones_personal inner join haberes..legajos on lip_leg_id=leg_id inner join haberes..categorias on lip_cat_id=cat_id inner join haberes..unidades on lip_uni_id=uni_id where lip_liq_id=@liq_id  ", db.GetParameter("liq_id", Convert.ToInt32(liquidacion["liq_id"])));
                foreach (System.Data.DataRow persona in personas.Rows)
                {
                    var personanueva = new LiquidacionesPersonas();
                    personanueva.Persona = Context.Personas.FirstOrDefault(x => x.NOU == Convert.ToInt32(persona["leg_nou"]));
                    personanueva.Liquidacion = mensual;
                    personanueva.Categoria = Context.Categorias.FirstOrDefault(x=>x.CodigoCGE==Convert.ToInt32(persona["cat_codigo"]));
                    personanueva.Unidad = Context.Unidades.FirstOrDefault(x=>x.Codigo==persona["uni_codigo"].ToString());
                    Context.LiquidacionesPersonas.Add(personanueva);
                    Context.SaveChanges();
                    var renglones=db.GetDataTable("select con_codigo_anterior,con_estado_anterior,lir_importe from haberes..liquidaciones_renglones inner join haberes..conceptos on lir_con_id=con_id where lir_liq_id=@liq_id and lir_leg_id=@leg_id", db.GetParameter("liq_id", Convert.ToInt32(liquidacion["liq_id"]),"leg_id", Convert.ToInt32(persona["leg_id"])));
                    foreach(System.Data.DataRow renglon in renglones.Rows)
                    {
                        var renglonnuevo = new LiquidacionesRenglones();
                        renglonnuevo.Concepto = Context.ConceptosHaberes.FirstOrDefault(x => x.Codigo == Convert.ToInt32(renglon["con_codigo_anterior"]));
                        if (renglonnuevo.Concepto==null)
                        {
                            AddPageAlerts(PageAlertType.Error, "Error en Codigo: "+ renglon["con_codigo_anterior"].ToString());
                            return RedirectToAction("Index", "LiquidacionesMensuales");
                        }
                        renglonnuevo.Importe = Convert.ToDecimal(renglon["lir_importe"]);
                        renglonnuevo.Liquidacion = mensual;
                        renglonnuevo.Persona = personanueva;
                        Context.LiquidacionesRenglones.Add(renglonnuevo);
                    }
                    Context.SaveChanges();
                }
            }
            AddPageAlerts(PageAlertType.Success, "Se Actualizaron las CCD Correctamente!!!");
            return RedirectToAction("Index", "LiquidacionesMensuales");
        }
        public bool ProcesoBajada20(int id,int CodigoDescuento)
        {
            var actualiza = Context.DescuentosMensualesRenglones.Where(x => x.Cabecera.Liquidacion.Id == id && (x.Cabecera.Entidad.CodigoCGE == CodigoDescuento || CodigoDescuento == 0));
            foreach (var renglon in actualiza)
            {
                renglon.ImporteDescontado = 0;
                renglon.ImporteRechazado = 0;
                renglon.ObservacionesDescuento = "";
                Context.DescuentosMensualesRenglones.Update(renglon);
            }
            Context.SaveChanges();
            var renglones = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == id && x.DescuentoRenglon != null && (x.Concepto.Codigo == CodigoDescuento || CodigoDescuento == 0));
            foreach (var renglon in renglones)
            {
                renglon.DescuentoRenglon.ImporteDescontado = renglon.Importe;

                renglon.DescuentoRenglon.ObservacionesDescuento = "Descontado Correctamente";
                if (renglon.DescuentoRenglon.ImporteDescontado < renglon.DescuentoRenglon.ImporteCuota)
                {
                    renglon.DescuentoRenglon.ObservacionesDescuento = "Haber Insuficiente";
                    renglon.DescuentoRenglon.ImporteRechazado = renglon.DescuentoRenglon.ImporteCuota - renglon.DescuentoRenglon.ImporteDescontado;
                }
                Context.DescuentosMensualesRenglones.Update(renglon.DescuentoRenglon);
            }
            Context.SaveChanges();
            var sindescuento = Context.DescuentosMensualesRenglones.Where(x => x.ImporteDescontado == 0 && x.ImporteRechazado == 0 && x.Cabecera.Liquidacion.Id == id && x.Prestamo != null && (x.Cabecera.Entidad.CodigoCGE == CodigoDescuento || CodigoDescuento == 0));
            foreach (var renglon in sindescuento)
            {
                if (renglon.Prestamo == null)
                {
                    renglon.ObservacionesDescuento = "Solicitud No Procesada";
                }
                else
                {
                    if (renglon.Prestamo.Persona == null)
                    {
                        renglon.ObservacionesDescuento = "Solicitud No Procesada";
                    }
                    else
                    {
                        var cabecera = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Persona.DNI == renglon.Prestamo.Persona.DNI && x.Liquidacion.Id == id);
                        if (cabecera == null)
                        {
                            renglon.ObservacionesDescuento = "Persona Sin Haber";
                        }
                        else
                        {
                            renglon.ObservacionesDescuento = "Haber Insuficiente";
                        }
                    }
                }
                renglon.ImporteRechazado = renglon.ImporteCuota;
                Context.DescuentosMensualesRenglones.Update(renglon);
            }
            var sindescuentofondosterceros = Context.DescuentosMensualesRenglones.Where(x => x.ImporteDescontado == 0 && x.ImporteRechazado == 0 && x.Cabecera.Liquidacion.Id == id && x.Persona != null && x.Prestamo == null && (x.Cabecera.Entidad.BBMM == true || x.Cabecera.Entidad.Casino == true) && (x.Cabecera.Entidad.CodigoCGE == CodigoDescuento || CodigoDescuento == 0));
            foreach (var renglon in sindescuentofondosterceros)
            {
                var cabecera = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Persona.DNI == renglon.Persona.DNI && x.Liquidacion.Id == id);
                if (cabecera == null)
                {
                    renglon.ObservacionesDescuento = "Persona Sin Haber";
                }
                else
                {
                    renglon.ObservacionesDescuento = "Haber Insuficiente";
                }
                renglon.ImporteRechazado = renglon.ImporteCuota;
                Context.DescuentosMensualesRenglones.Update(renglon);
            }
            Context.SaveChanges();
            var descuentosmensuales = Context.DescuentosMensuales.Where(x => x.Liquidacion.Id == id && (x.Entidad.CodigoCGE == CodigoDescuento || CodigoDescuento == 0) && x.Renglones.Sum(z => z.ImporteDescontado) > 0);
            foreach (var renglon in descuentosmensuales)
            {
                var totales = Context.DescuentosMensualesRenglones.Where(x => x.Cabecera.Id == renglon.Id);
                if (CodigoDescuento==0)
                {
                    renglon.FechaHoraLiquidacion = DateTime.Now;
                }
                renglon.MontoDescontado = totales.Sum(x => x.ImporteDescontado);
                renglon.MontoRechazado = totales.Sum(x => x.ImporteRechazado);
                renglon.MontoSubido = totales.Sum(x => x.ImporteCuota);
                renglon.CantidadDescontado = totales.Count(x => x.ImporteDescontado > 0);
                renglon.CantidadRechazado = totales.Count(x => x.ImporteRechazado > 0);
                renglon.CantidadRegistros = totales.Count();
                Context.DescuentosMensuales.Update(renglon);
            }
            Context.SaveChanges();
            if (CodigoDescuento == 0)
            {
                CompletaPagos(id, 24600855);
                CompletaPagos(id, 38212654);
                CompletaPagos(id, 29074472);
                CompletaPagos(id, 26513162);
                CompletaPagos(id, 45023858);
                CompletaPagos(id, 41305987);
                CompletaPagos(id, 43923467);
                CompletaPagos(id, 43930741);
                CompletaPagos(id, 46224712);
                CompletaPagos(id, 43612685);
                CompletaPagos(id, 45260164);
                Context.SaveChanges();
            }
            if (CodigoDescuento == 908)
            {
                CompletaPagos(id, 29074472);
                Context.SaveChanges();
            }
            if (CodigoDescuento == 1038)
            {
                CompletaPagos(id, 29074472);
                CompletaPagos(id, 26513162);
                Context.SaveChanges();
            }
            if (CodigoDescuento==1017)
            {
                CompletaPagosGlobal(id);
            }
            return true;
        }

        public void CompletaPagosGlobal (int id)
        {
            var procesar = Context.ComparaRenglones.Where(x => x.ConceptoDestino != null && x.ConceptoOrigen == null);
            foreach (var renglon in procesar)
            {
                var descuentos = Context.DescuentosMensualesRenglones.Where(x => x.Cabecera.Liquidacion.Id == id && x.Prestamo.Persona.Id == renglon.Persona.Id && x.ConceptoDescuento.ConceptoHaber.Id == renglon.ConceptoDestino.Id);
                foreach (var descuento in descuentos)
                {
                    descuento.ImporteDescontado = renglon.Importe;
                    descuento.ImporteRechazado = descuento.ImporteCuota-descuento.ImporteDescontado;
                    if (descuento.ImporteRechazado>0)
                    {
                        descuento.ObservacionesDescuento = "Haber Insuficiente";
                    }
                    else
                    {
                        descuento.ObservacionesDescuento = "Descontado Correctamente";
                    }
                    Context.DescuentosMensualesRenglones.Update(descuento);
                }
            }
            Context.SaveChanges();
        }

        [ValidarPermisos]
        public ActionResult _HabilitaBajada(int id)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(id);
            var descuentos = Context.DescuentosMensuales.Where(x => x.Liquidacion.Id == id);
            if (liquidacion.FechaAperturaBajada == null)
            {
                liquidacion.FechaAperturaBajada = DateTime.Now;
                foreach (var descuento in descuentos)
                {
                    descuento.FechaHoraLiquidacion = liquidacion.FechaAperturaBajada;
                    descuento.FechaHoraBajada=liquidacion.FechaAperturaBajada;
                    Context.DescuentosMensuales.Update(descuento);
                }
                AddPageAlerts(PageAlertType.Success, "Bajada Habilitada Correctamente.");
            }
            else
            {
                liquidacion.FechaAperturaBajada = null;
                AddPageAlerts(PageAlertType.Info, "Bajada Deshabilitada Correctamente.");
                foreach (var descuento in descuentos)
                {
                    descuento.FechaHoraLiquidacion = null;
                    descuento.FechaHoraBajada = null;
                    Context.DescuentosMensuales.Update(descuento);
                }
            }
            Context.LiquidacionesMensuales.Update(liquidacion);
            Context.SaveChanges();
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public async Task<ActionResult> _LiquidaHaberes(int id)
        {
            var arranca = DateTime.Now;
            var liquidacionmensual = Context.LiquidacionesMensuales.Find(id);
            liquidacionmensual.LiquidandoGlobal = DateTime.Now;
            liquidacionmensual.UltimaLiquidacion = DateTime.Now;
            Context.LiquidacionesMensuales.Update(liquidacionmensual);
            Context.SaveChanges();
            int desde = 0;
            int hasta = 0;
            int puntero = 0;
            Task[] tareasganancia = new Task[50];
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://liquidador.cge.mil.ar/api/intranetea/");
                client.Timeout = TimeSpan.FromHours(10);
                if (liquidacionmensual.Tipo.Id == 7)
                {
                    BorraCertificadosGanancias(id);
                    BorraPersonas(id, liquidacionmensual);
                    var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Periodo == liquidacionmensual.Periodo && x.Liquidacion.Tipo.Principal == true);
                    int registros = Context.Personas.Count(x => ((x.Baja == null || x.Baja >= liquidacionmensual.FechaPeriodoInicio || x.FechaReincorporacion > x.BajaReal) && x.Categoria.LiquidaHaberes == true && x.Unidad != null && x.FechaIngreso != null && x.NOU > 0) && (liquidacionmensual.Tipo.SAC == false || (x.Categoria.Aspirante == false && x.Categoria.Cadete == false)));
                    int dimension = 1300;
                    foreach (var persona in personas)
                    {
                        var personanueva = new LiquidacionesPersonas();
                        personanueva.Antiguedad = persona.Antiguedad;
                        personanueva.Categoria = persona.Categoria;
                        personanueva.Liquidacion = liquidacionmensual;
                        personanueva.Persona = persona.Persona;
                        personanueva.Unidad = persona.Unidad;
                        if (personanueva.Unidad == null)
                        {
                            personanueva.Unidad = persona.Persona.Unidad;
                        }
                        Context.LiquidacionesPersonas.Add(personanueva);
                    }
                    Context.SaveChanges();
                    LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
                    servicio.ProcesaFinal(0, liquidacionmensual.Id);
                    if (liquidacionmensual.Liquidaganancias==true)
                    {
                        var registrosganancias = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == id).Select(x => x.Persona.Cuil).Distinct().ToList();
                        registros = registrosganancias.Count();
                        while (hasta < registrosganancias.Count() - 1)
                        {
                            MLiquidaGanancias liquidaganancias = new MLiquidaGanancias();
                            liquidaganancias.LiquidacionId = id;
                            liquidaganancias.UAT = common.TraeUsuario(User.Identity.Name, Context).UAT;
                            if (hasta + dimension > registros)
                            {
                                hasta = registros - 1;
                            }
                            else
                            {
                                hasta = desde + dimension;
                            }
                            List<string> cuil = new List<string>();
                            for (int x = desde; x <= hasta; x++)
                            {
                                cuil.Add(registrosganancias[x]);
                            }
                            liquidaganancias.Cuil = cuil;
                            tareasganancia[puntero] = new Task(async () =>
                            {
                                HttpResponseMessage response = client.PostAsJsonAsync("liquidaganancias", liquidaganancias).Result;
                                await response.Content.ReadAsAsync<MLiquidaGanancias>();
                            });
                            desde = hasta + 1;
                            puntero = puntero + 1;
                        }
                        for (int x = 0; x < puntero; x++)
                        {
                            tareasganancia[x].Start();
                        }
                        for (int x = 0; x < puntero; x++)
                        {
                            tareasganancia[x].Wait();
                        }
                    }
                }
                else
            {
                    BorraCertificadosGanancias(id);
                    BorraPersonas(id, liquidacionmensual);
                    int registros = Context.Personas.Count(x => ((x.Baja == null || x.Baja >= liquidacionmensual.FechaPeriodoInicio || x.FechaReincorporacion > x.BajaReal) && x.Categoria.LiquidaHaberes == true && x.Unidad != null && x.FechaIngreso != null && x.NOU > 0) && (liquidacionmensual.Tipo.SAC == false || (x.Categoria.Aspirante == false && x.Categoria.Cadete == false)));
                    int dimension = 1300;
                    Task[] tareascarga = new Task[50];
                    Task[] tareasliquida = new Task[50];
                    if (liquidacionmensual.Tipo.Id!=2)
                    {
                        while (hasta < registros - 1)
                        {
                            MLiquidaHaberes liquidacarga = new MLiquidaHaberes();
                            liquidacarga.LiquidacionId = id;
                            liquidacarga.UAT = common.TraeUsuario(User.Identity.Name, Context).UAT;
                            if (hasta + dimension > registros)
                            {
                                hasta = registros - 1;
                            }
                            else
                            {
                                hasta = desde + dimension;
                            }
                            liquidacarga.Desde = desde;
                            liquidacarga.Hasta = hasta;
                            tareascarga[puntero] = new Task(async () =>
                            {
                                HttpResponseMessage response = client.PostAsJsonAsync("cargapersonas", liquidacarga).Result;
                                await response.Content.ReadAsAsync<MLiquidaHaberes>();
                            });
                            desde = hasta + 1;
                            puntero = puntero + 1;
                        }
                        for (int x = 0; x < puntero; x++)
                        {
                            tareascarga[x].Start();
                        }
                        for (int x = 0; x < puntero; x++)
                        {
                            tareascarga[x].Wait();
                        }
                    }
                    desde = 0;
                    hasta = 0;
                    puntero = 0;
                    while (hasta < registros - 1 && puntero < 50)
                    {
                        MLiquidaHaberes liquidahaberes = new MLiquidaHaberes();
                        liquidahaberes.LiquidacionId = id;
                        liquidahaberes.UAT = common.TraeUsuario(User.Identity.Name, Context).UAT;
                        if (hasta + dimension > registros)
                        {
                            hasta = registros - 1;
                        }
                        else
                        {
                            hasta = desde + dimension;
                        }
                        liquidahaberes.Desde = desde;
                        liquidahaberes.Hasta = hasta;
                        tareasliquida[puntero] = new Task(async () =>
                        {
                            HttpResponseMessage response = client.PostAsJsonAsync("liquidahaberes", liquidahaberes).Result;
                            await response.Content.ReadAsAsync<MLiquidaHaberes>();
                        });
                        desde = hasta + 1;
                        puntero = puntero + 1;
                    }
                    for (int x = 0; x < puntero; x++)
                    {
                        tareasliquida[x].Start();
                    }
                    for (int x = 0; x < puntero; x++)
                    {
                        tareasliquida[x].Wait();
                    }
                    puntero = 0;
                    desde = 0;
                    hasta = 0;
                    LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
                    servicio.ProcesaFinal(0, liquidacionmensual.Id);
                    if (liquidacionmensual.Tipo.SAC == false && liquidacionmensual.Liquidaganancias==true)
                    {
                        var registrosganancias = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == id).Select(x => x.Persona.Cuil).Distinct().ToList();
                        registros = registrosganancias.Count();
                        while (hasta < registrosganancias.Count() - 1)
                        {
                            MLiquidaGanancias liquidaganancias = new MLiquidaGanancias();
                            liquidaganancias.LiquidacionId = id;
                            liquidaganancias.UAT = common.TraeUsuario(User.Identity.Name, Context).UAT;
                            if (hasta + dimension > registros)
                            {
                                hasta = registros - 1;
                            }
                            else
                            {
                                hasta = desde + dimension;
                            }
                            List<string> cuil = new List<string>();
                            for (int x = desde; x <= hasta; x++)
                            {
                                cuil.Add(registrosganancias[x]);
                            }
                            liquidaganancias.Cuil = cuil;
                            tareasganancia[puntero] = new Task(async () =>
                            {
                                HttpResponseMessage response = client.PostAsJsonAsync("liquidaganancias", liquidaganancias).Result;
                                await response.Content.ReadAsAsync<MLiquidaGanancias>();
                            });
                            desde = hasta + 1;
                            puntero = puntero + 1;
                        }
                        for (int x = 0; x < puntero; x++)
                        {
                            tareasganancia[x].Start();
                        }
                        for (int x = 0; x < puntero; x++)
                        {
                            tareasganancia[x].Wait();
                        }
                    }
                    servicio.ProcesaEmbargosConGanancias(0, liquidacionmensual.Id);
                }
            }

            ViewBag.CantidadLiquidados = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == id);
            ViewBag.TiempoLiquidacion = Convert.ToInt32((DateTime.Now - arranca).TotalMinutes);
            liquidacionmensual.LiquidandoGlobal = null;
            Context.LiquidacionesMensuales.Update(liquidacionmensual);
            Context.SaveChanges();
            return PartialView(liquidacionmensual);
        }

        public void BorraCertificadosGanancias(int LiquidacionId)
        {
            Context.CertificacionesGanancias.RemoveRange(Context.CertificacionesGanancias.Where(x => x.LiquidacionMensual.Id == LiquidacionId));
            Context.LiquidacionesRenglones.RemoveRange(Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == LiquidacionId && (x.Concepto.Codigo == 300 || x.Concepto.Codigo==5300) && x.Concepto.SubCodigo.Trim() == ""));
            Context.SaveChanges();
            return;
        }
        [ValidarPermisos]
        public async Task<ActionResult> _LiquidaSoloGanancias(int id)
        {
            var liquidacionmensual = Context.LiquidacionesMensuales.Find(id);
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            BorraCertificadosGanancias(id);
            servicio.ProcesaFinal(0, id);
            int desde = 0;
            int hasta = 0;
            int puntero = 0;
            using (var client = new HttpClient())
            {
                int registros = Context.Personas.Count(x => ((x.Baja == null || x.Baja >= liquidacionmensual.FechaPeriodoInicio || x.FechaReincorporacion > x.BajaReal) && x.Categoria.LiquidaHaberes == true && x.Unidad != null && x.FechaIngreso != null && x.NOU > 0) && (liquidacionmensual.Tipo.SAC == false || (x.Categoria.Aspirante == false && x.Categoria.Cadete == false)));
                int dimension = 3000;
                client.BaseAddress = new Uri("https://liquidador.cge.mil.ar/api/intranetea/");
                client.Timeout = TimeSpan.FromHours(10);
                Task[] tareascarga = new Task[30];
                Task[] tareasliquida = new Task[10];
                Task[] tareasliquida2 = new Task[10];
                Task[] tareasliquida3 = new Task[10];
                Task[] tareasliquida4 = new Task[10];
                Task[] tareasganancia = new Task[30];
                if (liquidacionmensual.Tipo.SAC == false)
                {
                    var registrosganancias = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == id).Select(x => x.Persona.Cuil).Distinct().ToList();
                    registros = registrosganancias.Count();
                    while (hasta < registrosganancias.Count() - 1)
                    {
                        MLiquidaGanancias liquidaganancias = new MLiquidaGanancias();
                        liquidaganancias.LiquidacionId = id;
                        liquidaganancias.UAT = common.TraeUsuario(User.Identity.Name, Context).UAT;
                        if (hasta + dimension > registros)
                        {
                            hasta = registros - 1;
                        }
                        else
                        {
                            hasta = desde + dimension;
                        }
                        List<string> cuil = new List<string>();
                        for (int x = desde; x <= hasta; x++)
                        {
                            cuil.Add(registrosganancias[x]);
                        }
                        liquidaganancias.Cuil = cuil;
                        tareasganancia[puntero] = new Task(async () =>
                        {
                            HttpResponseMessage response = client.PostAsJsonAsync("liquidaganancias", liquidaganancias).Result;
                            await response.Content.ReadAsAsync<MLiquidaGanancias>();
                        });
                        desde = hasta + 1;
                        puntero = puntero + 1;
                    }
                    for (int x = 0; x < puntero; x++)
                    {
                        tareasganancia[x].Start();
                    }
                    for (int x = 0; x < puntero; x++)
                    {
                        tareasganancia[x].Wait();
                    }
                }
            }
            return PartialView(liquidacionmensual);
        }
        [ValidarPermisos]
        public async Task<ActionResult> _LiquidaSoloGananciasSoloPais(int id)
        {
            var liquidacionmensual = Context.LiquidacionesMensuales.Find(id);
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            BorraCertificadosGanancias(id);
            servicio.ProcesaFinal(0, id);
            int desde = 0;
            int hasta = 0;
            int puntero = 0;
            using (var client = new HttpClient())
            {
                int registros = Context.Personas.Count(x => ((x.Baja == null || x.Baja >= liquidacionmensual.FechaPeriodoInicio || x.FechaReincorporacion > x.BajaReal) && x.Categoria.LiquidaHaberes == true && x.Unidad != null && x.FechaIngreso != null && x.NOU > 0) && (liquidacionmensual.Tipo.SAC == false || (x.Categoria.Aspirante == false && x.Categoria.Cadete == false)));
                int dimension = 3000;
                client.BaseAddress = new Uri("https://liquidador.cge.mil.ar/api/intranetea/");
                client.Timeout = TimeSpan.FromHours(10);
                Task[] tareascarga = new Task[30];
                Task[] tareasliquida = new Task[10];
                Task[] tareasliquida2 = new Task[10];
                Task[] tareasliquida3 = new Task[10];
                Task[] tareasliquida4 = new Task[10];
                Task[] tareasganancia = new Task[30];
                if (liquidacionmensual.Tipo.SAC == false)
                {
                    var registrosganancias = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == id && Context.PersonasExterior.FirstOrDefault(z=>z.Persona.Id==x.Persona.Id && z.Hasta>liquidacionmensual.FechaPeriodoInicio && z.FechaBaja==null)==null).Select(x => x.Persona.Cuil).Distinct().ToList();
                    registros = registrosganancias.Count();
                    while (hasta < registrosganancias.Count() - 1)
                    {
                        MLiquidaGanancias liquidaganancias = new MLiquidaGanancias();
                        liquidaganancias.LiquidacionId = id;
                        liquidaganancias.UAT = common.TraeUsuario(User.Identity.Name, Context).UAT;
                        if (hasta + dimension > registros)
                        {
                            hasta = registros-1 ;
                        }
                        else
                        {
                            hasta = desde + dimension;
                        }
                        List<string> cuil = new List<string>();
                        for (int x = desde; x <= hasta; x++)
                        {
                            cuil.Add(registrosganancias[x]);
                        }
                        liquidaganancias.Cuil = cuil;
                        tareasganancia[puntero] = new Task(async () =>
                        {
                            HttpResponseMessage response = client.PostAsJsonAsync("liquidaganancias", liquidaganancias).Result;
                            await response.Content.ReadAsAsync<MLiquidaGanancias>();
                        });
                        desde = hasta + 1;
                        puntero = puntero + 1;
                    }
                    for (int x = 0; x < puntero; x++)
                    {
                        tareasganancia[x].Start();
                    }
                    for (int x = 0; x < puntero; x++)
                    {
                        tareasganancia[x].Wait();
                    }
                }
            }
            servicio.ProcesaEmbargosConGanancias(0, liquidacionmensual.Id);
            return PartialView(liquidacionmensual);
        }
        public bool BorraPersonas(int Id,LiquidacionesMensuales liquidacion)
        {
            BaseDataAccess db = new BaseDataAccess();
            db.ExecuteNonQuery("delete from micpersonas20..bloqueos where liquidacionid=@id", db.GetParameter("id", Id));
            db.ExecuteNonQuery("delete from micpersonas20..liquidacionesrenglones where liquidacionid=@id", db.GetParameter("id", Id));
            db.ExecuteNonQuery("delete from micpersonas20..CertificacionesGanancias where liquidacionmensualid=@id", db.GetParameter("id", Id));
            if (liquidacion.Tipo.Principal==true || liquidacion.Tipo.SAC==true || liquidacion.Tipo.Id==7)
            {
                db.ExecuteNonQuery("delete from micpersonas20..liquidacionespersonas where liquidacionid=@id", db.GetParameter("id", Id));
            }
            return true;
        }
        public bool BorraRenglones(int Id, LiquidacionesMensuales liquidacion)
        {
            BaseDataAccess db = new BaseDataAccess();
            db.ExecuteNonQuery("delete from micpersonas20..bloqueos where liquidacionid=@id", db.GetParameter("id", Id));
            db.ExecuteNonQuery("delete from micpersonas20..liquidacionesrenglones where liquidacionid=@id", db.GetParameter("id", Id));
            db.ExecuteNonQuery("delete from micpersonas20..CertificacionesGanancias where liquidacionmensualid=@id", db.GetParameter("id", Id));
            return true;
        }
        [ValidarPermisos]
        public async Task<ActionResult> _GeneraQR(int id)
        {

            var arranca = DateTime.Now;
            var liquidacionmensual = Context.LiquidacionesMensuales.Find(id);
            //CargaQR(id, 0, 30000, 0);
            int desde = 0;
            int hasta = 0;
            using (var client = new HttpClient())
            {
                int registros = Context.LiquidacionesPersonas.Count(x=>x.Liquidacion.Id==id);
                int dimension = 3000;
                client.BaseAddress = new Uri("https://liquidador.cge.mil.ar/api/intranetea/");
                client.Timeout = TimeSpan.FromHours(10);
                Task[] tareasqr = new Task[30];
                int puntero = 0;
                while (hasta < registros - 1)
                {
                    MLiquidaHaberes liquidacarga = new MLiquidaHaberes();
                    liquidacarga.LiquidacionId = id;
                    liquidacarga.UAT = common.TraeUsuario(User.Identity.Name, Context).UAT;
                    if (hasta + dimension > registros)
                    {
                        hasta = registros - 1;
                    }
                    else
                    {
                        hasta = desde + dimension;
                    }
                    liquidacarga.Desde = desde;
                    liquidacarga.Hasta = hasta;
                    tareasqr[puntero] = new Task(async () =>
                    {
                        HttpResponseMessage response = client.PostAsJsonAsync("cargaqr", liquidacarga).Result;
                        await response.Content.ReadAsAsync<MLiquidaHaberes>();
                    });
                    desde = hasta + 1;
                    puntero = puntero + 1;
                }
                for (int x = 0; x < puntero; x++)
                {
                    tareasqr[x].Start();
                }
                for (int x = 0; x < puntero; x++)
                {
                    tareasqr[x].Wait();
                }
            }
            ViewBag.CantidadLiquidados = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == id);
            ViewBag.TiempoLiquidacion = Convert.ToInt32((DateTime.Now - arranca).TotalMinutes);
            Context.SaveChanges();
            return PartialView(liquidacionmensual);
        }
        [ValidarPermisos]
        public async Task<ActionResult> _GeneraCCD(int id)
        {

            var arranca = DateTime.Now;
            var liquidacionmensual = Context.LiquidacionesMensuales.Find(id);
            int desde = 0;
            int hasta = 0;
            int registros = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == id && (x.Persona.Categoria.Oficial == true || x.Persona.Categoria.Suboficial == true));
            using (var client = new HttpClient())
            {
                int dimension = 3000;
                client.BaseAddress = new Uri("https://liquidador.cge.mil.ar/api/intranetea/");
                client.Timeout = TimeSpan.FromHours(10);
                Task[] tareasqr = new Task[30];
                int puntero = 0;
                while (hasta < registros - 1)
                {
                    MLiquidaHaberes liquidacarga = new MLiquidaHaberes();
                    liquidacarga.LiquidacionId = id;
                    liquidacarga.UAT = common.TraeUsuario(User.Identity.Name, Context).UAT;
                    if (hasta + dimension > registros)
                    {
                        hasta = registros - 1;
                    }
                    else
                    {
                        hasta = desde + dimension;
                    }
                    liquidacarga.Desde = desde;
                    liquidacarga.Hasta = hasta;
                    tareasqr[puntero] = new Task(async () =>
                    {
                        HttpResponseMessage response = client.PostAsJsonAsync("cargaccd", liquidacarga).Result;
                        await response.Content.ReadAsAsync<MLiquidaHaberes>();
                    });
                    desde = hasta + 1;
                    puntero = puntero + 1;
                }
                for (int x = 0; x < puntero; x++)
                {
                    tareasqr[x].Start();
                }
                for (int x = 0; x < puntero; x++)
                {
                    tareasqr[x].Wait();
                }
            }
            ViewBag.CantidadLiquidados = registros;
            ViewBag.TiempoLiquidacion = Convert.ToInt32((DateTime.Now - arranca).TotalMinutes);
            Context.SaveChanges();
            return PartialView(liquidacionmensual);
        }
        public void CargaQR(int LiquidacionId, int Desde, int Hasta, Int64 PersonaId)
        {
            int Id = LiquidacionId;
            var liquidacion = Context.LiquidacionesMensuales.Find(Id);
            var personas = Context.Personas.Where(x => (x.Id == PersonaId || PersonaId == 0) && (x.Baja == null || x.Baja >= liquidacion.FechaPeriodoInicio || (x.FechaReincorporacion > x.BajaReal && (x.Baja == null) || x.Baja >= liquidacion.FechaPeriodoFinal)) && x.Categoria.LiquidaHaberes == true && x.Unidad != null && x.FechaIngreso != null && x.NOU > 0 && (liquidacion.Tipo.SAC == false || (x.Categoria.Aspirante == false && x.Categoria.Cadete == false))).Select(x => new { Id = x.Id }).OrderBy(x => x.Id).ToArray();
            if (Hasta > personas.Count() && PersonaId == 0)
            {
                Hasta = personas.Count() - 1;
            }
            if (liquidacion.Tipo.Principal == true || liquidacion.Tipo.SAC == true)
            {
                int ano = Convert.ToInt32(liquidacion.Periodo.ToString().Substring(0, 4));
                for (int puntero = Desde; puntero <= Hasta; puntero++)
                {
                    var liquidacionpersona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Persona.Id == personas[puntero].Id && x.Liquidacion.Id == LiquidacionId);
                    QRCodeGenerator qrGenerator = new QRCodeGenerator();
                    var stream = new MemoryStream();
                    var QRHash = common.Encrypt(liquidacionpersona.Persona.Id.ToString() + DateTime.Now.ToString(), "MIC");
                    QRCodeData qrCodeData = qrGenerator.CreateQrCode("https://liquidador.cge.mil.ar/api/intranetea/_validarecibo?token=" + QRHash, QRCodeGenerator.ECCLevel.Q);
                    QRCode qrCode = new QRCode(qrCodeData);
                    Bitmap qrCodeImage = qrCode.GetGraphic(20);
                    qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);
                    liquidacionpersona.QR = stream.ToArray();
                    liquidacionpersona.Token = QRHash;
                    Context.LiquidacionesPersonas.Update(liquidacionpersona);
                }
            }
            Context.SaveChanges();
        }

        [ValidarPermisos]
        public IActionResult _ReportePersonal(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _Documento(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            return new FileContentResult(common.Reporting("PlanillaPersonal", parametros, "PDF", Context), "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _GeneraRecibosUnidades(int Id)
        {
            var unidades = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == Id).Select(x => x.Unidad.Id).Distinct();
            List<common.InMemoryFile> ziptotal = new List<common.InMemoryFile>();
            foreach(var unidad in unidades)
            {
                var recibos = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == Id && x.Unidad.Id == unidad).OrderBy(x=>x.Persona.NOU);
                List<common.InMemoryFile> zipunidad = new List<common.InMemoryFile>();
                foreach (var recibo in recibos)
                {
                    common.InMemoryFile archivo = new common.InMemoryFile();
                    string parametros = "&id=" + recibo.Id.ToString();
                    archivo.Content = common.Reporting("Reciboliquidador", parametros, "PDF", Context);
                    archivo.FileName = recibo.Persona.NOU + ".pdf";
                    zipunidad.Add(archivo);
                }
                common.InMemoryFile archivounidad = new common.InMemoryFile();
                archivounidad.Content=common.GetZipArchive(zipunidad);
                archivounidad.FileName = Context.Unidades.Find(unidad).Abreviatura + ".zip";
                ziptotal.Add(archivounidad);
            }
            return File(common.GetZipArchive(ziptotal), "APPLICATION/octet-stream", "Recibos_" + Context.LiquidacionesMensuales.Find(Id).Nombre + ".zip");
        }
        [ValidarPermisos]
        public IActionResult _GeneraRecibosDependencias(int Id)
        {
            var sindependencia = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == Id && x.Dependencia == null);
            if (sindependencia.Count()>0)
            {
                AddPageAlerts(PageAlertType.Error, sindependencia.FirstOrDefault().Persona.Apellido +","+sindependencia.FirstOrDefault().Persona.Nombres+" - Sin Dependencia Asignada!!!");
                return RedirectToAction("index");
            }

            var dependencias = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == Id && x.Categoria.Escalafon.Tipo.LiquidaHaberes==true).Select(x => x.Dependencia.Id).Distinct();
            List<common.InMemoryFile> ziptotal = new List<common.InMemoryFile>();
            foreach (var dependencia in dependencias)
            {
                var recibos = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == Id && x.Dependencia.Id == dependencia).OrderBy(x => x.Persona.NOU);
                List<common.InMemoryFile> zipunidad = new List<common.InMemoryFile>();
                foreach (var recibo in recibos)
                {
                    common.InMemoryFile archivo = new common.InMemoryFile();
                    string parametros = "&id=" + recibo.Id.ToString();
                    archivo.Content = common.Reporting("Reciboliquidador", parametros, "PDF", Context);
                    archivo.FileName = recibo.Persona.NOU + ".pdf";
                    zipunidad.Add(archivo);
                }
                common.InMemoryFile archivounidad = new common.InMemoryFile();
                archivounidad.Content = common.GetZipArchive(zipunidad);
                archivounidad.FileName = Context.DependenciasULH.Find(dependencia).Nombre + ".zip";
                ziptotal.Add(archivounidad);
            }
            return File(common.GetZipArchive(ziptotal), "APPLICATION/octet-stream", "Recibos_" + Context.LiquidacionesMensuales.Find(Id).Nombre + ".zip");
        }
        [ValidarPermisos]
        public ActionResult _LiquidaHaberesLocal2(int id)
        {
            var liquidacionmensual = Context.LiquidacionesMensuales.Find(id);
            var arranca = DateTime.Now;
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            int desde = 0;
            int total = 3000;
            int hasta = 3000;
            BorraPersonas(id, liquidacionmensual);
            servicio.CargaPersonas(id, desde, hasta, 0);
            servicio.LiquidaHaberes(id, 0, desde, hasta);
            ViewBag.CantidadLiquidados = total;
            ViewBag.TiempoLiquidacion = Convert.ToInt32((DateTime.Now - arranca).TotalMinutes);
            return PartialView(liquidacionmensual);
        }
        [ValidarPermisos]
        public ActionResult _LiquidaHaberesLocal(int id)
        {
            var liquidacionmensual = Context.LiquidacionesMensuales.Find(id);
            liquidacionmensual.LiquidandoGlobal = DateTime.Now;
            Context.LiquidacionesMensuales.Update(liquidacionmensual);
            Context.SaveChanges();
            int desde = 0;
            int hasta = 0;
            int puntero = 0;
            Task[] tareasganancia = new Task[50];
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://liquidador.cge.mil.ar/api/intranetea/");
                client.Timeout = TimeSpan.FromHours(10);
                BorraCertificadosGanancias(id);
                BorraPersonas(id, liquidacionmensual);
                int registros = Context.Personas.Count(x => ((x.Baja == null || x.Baja >= liquidacionmensual.FechaPeriodoInicio || x.FechaReincorporacion > x.BajaReal) && x.Categoria.LiquidaHaberes == true && x.Unidad != null && x.FechaIngreso != null && x.NOU > 0) && (liquidacionmensual.Tipo.SAC == false || (x.Categoria.Aspirante == false && x.Categoria.Cadete == false)));
                int dimension = 1300;
                Task[] tareascarga = new Task[50];
                Task[] tareasliquida = new Task[50];
                while (hasta < registros - 1)
                {
                    MLiquidaHaberes liquidacarga = new MLiquidaHaberes();
                    liquidacarga.LiquidacionId = id;
                    liquidacarga.UAT = common.TraeUsuario(User.Identity.Name, Context).UAT;
                    if (hasta + dimension > registros)
                    {
                        hasta = registros - 1;
                    }
                    else
                    {
                        hasta = desde + dimension;
                    }
                    liquidacarga.Desde = desde;
                    liquidacarga.Hasta = hasta;
                    tareascarga[puntero] = new Task(async () =>
                    {
                        HttpResponseMessage response = client.PostAsJsonAsync("cargapersonas", liquidacarga).Result;
                        await response.Content.ReadAsAsync<MLiquidaHaberes>();
                    });
                    desde = hasta + 1;
                    puntero = puntero + 1;
                }
                for (int x = 0; x < puntero; x++)
                {
                    tareascarga[x].Start();
                }
                for (int x = 0; x < puntero; x++)
                {
                    tareascarga[x].Wait();
                }
            }
            if (liquidacionmensual.Tipo.Id == 2)
            {
                var agregar = Context.PersonasConceptos.Where(x => x.FechaBaja == null && x.Liquidacion.Id == id && Context.LiquidacionesPersonas.Count(z => z.Persona.Id == x.Persona.Id && z.Liquidacion.Id == id) == 0).ToList();
                for (int x = 0; x < agregar.Count(); x++)
                {
                    LiquidaHaberesService liquida = new LiquidaHaberesService(Context);
                    liquida.CargaPersonas(id, 0, 9999999, agregar[x].Persona.Id);
                }
            }
            var arranca = DateTime.Now;
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            desde = 0;
            int total = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == id);
            hasta = total - 1;
            if (liquidacionmensual.Tipo.Id == 5)
            {
                if (servicio.CompruebaConexionDGP() == false)
                {
                    AddPageAlerts(PageAlertType.Error, "No se puede conectar con la DGP. Los Familiares no hab sido actualizados.");
                }
                servicio.LiquidaCCD(liquidacionmensual.Id, 0);
            }
            else
            {
                servicio.LiquidaHaberes(id, 0, desde, hasta);
                servicio.ProcesaFinal(0, liquidacionmensual.Id);
                var registrosganancias = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == id && (x.Liquidacion.Tipo.Principal == true || x.LiquidaHaberesComplementaria == true)).Select(x => x.Persona.Cuil).Distinct().ToList();
                if (liquidacionmensual.Tipo.Id!=2)
                {
                    servicio.LiquidaGanancias(id, registrosganancias);
                }
            }
            ViewBag.CantidadLiquidados = total;
            ViewBag.TiempoLiquidacion = Convert.ToInt32((DateTime.Now - arranca).TotalMinutes);
            liquidacionmensual.LiquidandoGlobal = null;
            Context.LiquidacionesMensuales.Update(liquidacionmensual);
            Context.SaveChanges();
            return PartialView(liquidacionmensual);
        }

        [ValidarPermisos]
        public ActionResult _LiquidaHaberesLocalRestante(int id)
        {
            var liquidacionmensual = Context.LiquidacionesMensuales.Find(id);
            var arranca = DateTime.Now;
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            int desde = 0;
            int hasta = 999999;
            int contador = 0;
            var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == id && Context.LiquidacionesRenglones.Count(z => z.Persona.Id == x.Id) == 0).Select(x=> new { PerxonaId = x.Persona.Id,Cuil=x.Persona.Cuil }).ToList(); 
            for (var x=0;x<=personas.Count();x++)
            {
                servicio.LiquidaHaberes(id, personas[x].PerxonaId, 0, 0,true);
                //List<string> cuil = new List<string>();

                //cuil.Add(personas[x].Cuil);
                //servicio.LiquidaGanancias(id, cuil);
                contador = contador + 1;
            }
            Context.SaveChanges();
            ViewBag.CantidadLiquidados = personas.Count();
            ViewBag.TiempoLiquidacion = Convert.ToInt32((DateTime.Now - arranca).TotalMinutes);
            servicio.ProcesaFinal(0, liquidacionmensual.Id);
            return PartialView(liquidacionmensual);
        }
        [ValidarPermisos]
        public ActionResult _GeneraF1357Mensual(int id)
        {
            AFIPService servicio = new AFIPService(Context);
            Formulario1357DTO formulario = new Formulario1357DTO();
            formulario.Id = id;
            formulario.anual = false;
            formulario.DNI = 0;
            formulario = servicio.GenerarF137Mensual(formulario);
            return PartialView(formulario);
        }
        private void ActualizaDisponibles(int liquidacionid)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(liquidacionid);
            var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Periodo == liquidacion.Periodo && x.Liquidacion.Tipo.Principal == true);
            if (personas.Sum(x=>x.Disponible)>0)
            {
                return;
            }
            List<ListaDisponiblesDTO> lista = new List<ListaDisponiblesDTO>();
            Negocio negocio = new Negocio();
            foreach (var persona in personas)
            {
                var renglon = new ListaDisponiblesDTO();
                renglon.Id = persona.Id;
                renglon.DNI = Convert.ToInt32(persona.Persona.DNI);
                lista.Add(renglon);
            }
            var resultado = negocio.MultiplesDisponiblesPeriodo(lista, Context,liquidacionid);
            foreach (var renglon in resultado)
            {
                if (renglon.Id > 0)
                {
                    var persona = Context.LiquidacionesPersonas.Find(renglon.Id);
                    persona.Disponible = renglon.Disponible;
                    Context.LiquidacionesPersonas.Update(persona);
                }
            }
            Context.SaveChanges();
            return;
        }
        private void CompletaPagos(int id, int DNI)
        {
            var persona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == id && x.Persona.DNI == DNI);
            var renglones = Context.DescuentosMensualesRenglones.Where(x => x.Cabecera.Liquidacion.Id == id && x.Prestamo.Persona.DNI == DNI);
            foreach (var renglon in renglones)
            {
                renglon.ImporteDescontado = renglon.ImporteCuota;
                renglon.ImporteRechazado = 0;
                renglon.ObservacionesDescuento = "Descontado Correctamente";
                Context.DescuentosMensualesRenglones.Update(renglon);
            }
            Context.SaveChanges();
        }
        [ValidarPermisos]
        public ActionResult _RecibosGenerales(int id)
        {
            List<common.InMemoryFile> ziptotal = new List<common.InMemoryFile>();
            var generales = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == id && ((x.Categoria.CodigoCGE >= 2101 && x.Categoria.CodigoCGE <= 2103) || x.Persona.RecibosGenerales == true));
            foreach (var recibo in generales)
            {
                common.InMemoryFile archivo = new common.InMemoryFile();
                string parametros = "&personaid=" + recibo.Persona.Id;
                parametros += "&id=" + recibo.Id.ToString();
                parametros += "&periodoinicial=0";
                parametros += "&periodofinal=0";
                parametros += "&completo=1";
                parametros += "&Provisorio=0";
                archivo.Content = common.Reporting("RecibosHaberesPersonaULh", parametros, "PDF", Context);
                archivo.FileName = recibo.Persona.Categoria.Abreviatura.Trim() + " " + recibo.Persona.Apellido.Trim() + ", " + recibo.Persona.Nombres.Trim() + " " + recibo.Liquidacion.Nombre + ".pdf";
                ziptotal.Add(archivo);
            }
            return File(common.GetZipArchive(ziptotal), "APPLICATION/octet-stream", "Recibos_Generales_" + Context.LiquidacionesMensuales.Find(id).Nombre + ".zip");
        }
        [ValidarPermisos]
        public async Task<ActionResult> _LiquidaGanancias(int id)
        {
            var arranca = DateTime.Now;
            var liquidacionmensual = Context.LiquidacionesMensuales.Find(id);
            liquidacionmensual.LiquidandoGlobal = DateTime.Now;
            Context.LiquidacionesMensuales.Update(liquidacionmensual);
            Context.SaveChanges();
            var registrosganancias = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == id).Select(x => x.Persona.Cuil).Distinct().ToList();
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            servicio.LiquidaGanancias(id, registrosganancias);
            ViewBag.CantidadLiquidados = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == id);
            ViewBag.TiempoLiquidacion = Convert.ToInt32((DateTime.Now - arranca).TotalMinutes);
            liquidacionmensual.LiquidandoGlobal = null;
            Context.LiquidacionesMensuales.Update(liquidacionmensual);
            Context.SaveChanges();
            return PartialView(liquidacionmensual);
        }
        [ValidarPermisos]
        public ActionResult _BajaFotos(int id)
        {
            List<common.InMemoryFile> ziptotal = new List<common.InMemoryFile>();
            var personas = Context.LiquidacionesRenglones.Where(x => x.Concepto.Codigo == 965 && x.Liquidacion.Id == id);
            foreach (var persona in personas)
            {
                var prestamos = Context.Prestamos.FirstOrDefault(x => x.Persona.Id == persona.Persona.Persona.Id && x.DNIConFoto != null && x.DNIFrente != null && x.DNIReverso != null);
                if (prestamos!=null)
                {
                    common.InMemoryFile archivo = new common.InMemoryFile();
                    archivo.Content = prestamos.DNIFrente;
                    archivo.FileName = prestamos.Persona.DNI.ToString() + " - " + prestamos.Persona.Apellido + ", " + prestamos.Persona.Nombres + " - DNI Frente.jpg";
                    ziptotal.Add(archivo);
                    common.InMemoryFile archivo2 = new common.InMemoryFile();
                    archivo2.Content = prestamos.DNIReverso;
                    archivo2.FileName = prestamos.Persona.DNI.ToString() + " - " + prestamos.Persona.Apellido + ", " + prestamos.Persona.Nombres + " - DNI Reverso.jpg";
                    ziptotal.Add(archivo2);
                    common.InMemoryFile archivo3 = new common.InMemoryFile();
                    archivo3.Content = prestamos.DNIConFoto;
                    archivo3.FileName = prestamos.Persona.DNI.ToString() + " - " + prestamos.Persona.Apellido + ", " + prestamos.Persona.Nombres + " - Selfie.jpg";
                    ziptotal.Add(archivo3);
                }
            }
            return File(common.GetZipArchive(ziptotal), "APPLICATION/octet-stream", "fotos.zip");
        }
        //[ValidarPermisos]
        //public async Task<ActionResult> _LiquidaSoloGanancias(int id)
        //{
        //    var arranca = DateTime.Now;
        //    var liquidacionmensual = Context.LiquidacionesMensuales.Find(id);
        //    liquidacionmensual.LiquidandoGlobal = DateTime.Now;
        //    Context.LiquidacionesMensuales.Update(liquidacionmensual);
        //    Context.SaveChanges();
        //    LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
        //    BorraCertificadosGanancias(id);
        //    var registrosganancias = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == id).Select(x => x.Persona.Cuil).Distinct().ToList();
        //    servicio.LiquidaGanancias(id, registrosganancias);
        //    ViewBag.CantidadLiquidados = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == id);
        //    ViewBag.TiempoLiquidacion = Convert.ToInt32((DateTime.Now - arranca).TotalMinutes);
        //    liquidacionmensual.LiquidandoGlobal = null;
        //    Context.LiquidacionesMensuales.Update(liquidacionmensual);
        //    Context.SaveChanges();
        //    return PartialView(liquidacionmensual);
        //}
        public void ArreglaAntiguedad()
        {
            var liquidaciones = Context.LiquidacionesMensuales.Where(x => x.Tipo.Principal == true && x.Periodo >= 202401);
            int ano = 2024;
            foreach (var liquidacion in liquidaciones)
            {
                var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Categoria.Escalafon.Militar==false);
                foreach(var liquidacionpersona in personas)
                {
                    var persona = liquidacionpersona.Persona;
                    if (persona.Categoria.Escalafon.Docente == true)
                    {
                        liquidacionpersona.Antiguedad = (ano - persona.FechaIngreso.Year) - (liquidacion.FechaPeriodoInicio.Month >= persona.FechaIngreso.Month ? 0 : 1);
                        liquidacionpersona.Antiguedad = liquidacionpersona.Antiguedad + persona.AnosExtras;
                        if (liquidacion.FechaPeriodoInicio.Month + persona.MesesExtras > 12)
                        {
                            liquidacionpersona.Antiguedad = liquidacionpersona.Antiguedad + 1;
                        }
                        liquidacionpersona.Antiguedad = liquidacionpersona.Antiguedad - (persona.AnosDescuento + (persona.MesesDescuento >= 6 ? 1 : 0));
                    }
                    else
                    {
                        liquidacionpersona.Antiguedad = ((persona.FechaIngreso.Month <= 6 ? (ano - persona.FechaIngreso.Year) : (ano - (persona.FechaIngreso.Year + 1))) < 0 ? 0 : persona.FechaIngreso.Month <= 6 ? (ano - persona.FechaIngreso.Year) : (ano - (persona.FechaIngreso.Year + 1)));
                        liquidacionpersona.Antiguedad = liquidacionpersona.Antiguedad + persona.AnosExtras + (persona.MesesExtras >= 6 ? 1 : 0);
                        liquidacionpersona.Antiguedad = liquidacionpersona.Antiguedad - (persona.AnosDescuento + (persona.MesesDescuento >= 6 ? 1 : 0));
                    }
                    if (liquidacionpersona.Antiguedad > 40 && persona.Categoria.Escalafon.Militar == true)
                    {
                        liquidacionpersona.Antiguedad = 40;
                    }
                    Context.LiquidacionesPersonas.Update(liquidacionpersona);
                }
            }
            Context.SaveChanges();
        }
        [ValidarPermisos]
        public async Task<ActionResult> _ReLiquidaHaberes(int id)
        {
            var arranca = DateTime.Now;
            var liquidacionmensual = Context.LiquidacionesMensuales.Find(id);
            liquidacionmensual.LiquidandoGlobal = DateTime.Now;
            Context.LiquidacionesMensuales.Update(liquidacionmensual);
            Context.SaveChanges();
            int desde = 0;
            int hasta = 0;
            BorraRenglones(id, liquidacionmensual);
            using (var client = new HttpClient())
            {
                int registros = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id==id);
                int dimension = 3000;
                client.BaseAddress = new Uri("https://liquidador.cge.mil.ar/api/intranetea/");
                client.Timeout = TimeSpan.FromHours(10);
                Task[] tareasliquida = new Task[10];
                Task[] tareasliquida2 = new Task[10];
                Task[] tareasliquida3 = new Task[10];
                Task[] tareasliquida4 = new Task[10];
                Task[] tareasganancia = new Task[30];
                int puntero = 0;
                desde = 0;
                hasta = 0;
                puntero = 0;
                dimension = 3000;
                while (hasta < registros - 1 && puntero < 6)
                {
                    MLiquidaHaberes liquidahaberes = new MLiquidaHaberes();
                    liquidahaberes.LiquidacionId = id;
                    liquidahaberes.UAT = common.TraeUsuario(User.Identity.Name, Context).UAT;
                    if (hasta + dimension > registros)
                    {
                        hasta = registros - 1;
                    }
                    else
                    {
                        hasta = desde + dimension;
                    }
                    liquidahaberes.Desde = desde;
                    liquidahaberes.Hasta = hasta;
                    tareasliquida[puntero] = new Task(async () =>
                    {
                        HttpResponseMessage response = client.PostAsJsonAsync("liquidahaberes", liquidahaberes).Result;
                        await response.Content.ReadAsAsync<MLiquidaHaberes>();
                    });
                    desde = hasta + 1;
                    puntero = puntero + 1;
                }
                for (int x = 0; x < puntero; x++)
                {
                    tareasliquida[x].Start();
                }
                for (int x = 0; x < puntero; x++)
                {
                    tareasliquida[x].Wait();
                }
                puntero = 0;
                while (hasta < registros - 1 && puntero < 6)
                {
                    MLiquidaHaberes liquidahaberes = new MLiquidaHaberes();
                    liquidahaberes.LiquidacionId = id;
                    liquidahaberes.UAT = common.TraeUsuario(User.Identity.Name, Context).UAT;
                    if (hasta + dimension > registros)
                    {
                        hasta = registros - 1;
                    }
                    else
                    {
                        hasta = desde + dimension;
                    }
                    liquidahaberes.Desde = desde;
                    liquidahaberes.Hasta = hasta;
                    tareasliquida2[puntero] = new Task(async () =>
                    {
                        HttpResponseMessage response = client.PostAsJsonAsync("liquidahaberes", liquidahaberes).Result;
                        await response.Content.ReadAsAsync<MLiquidaHaberes>();
                    });
                    desde = hasta + 1;
                    puntero = puntero + 1;
                }
                for (int x = 0; x < puntero; x++)
                {
                    tareasliquida2[x].Start();
                }
                for (int x = 0; x < puntero; x++)
                {
                    tareasliquida2[x].Wait();
                }
                puntero = 0;
                while (hasta < registros - 1 && puntero < 6)
                {
                    MLiquidaHaberes liquidahaberes = new MLiquidaHaberes();
                    liquidahaberes.LiquidacionId = id;
                    liquidahaberes.UAT = common.TraeUsuario(User.Identity.Name, Context).UAT;
                    if (hasta + dimension > registros)
                    {
                        hasta = registros - 1;
                    }
                    else
                    {
                        hasta = desde + dimension;
                    }
                    liquidahaberes.Desde = desde;
                    liquidahaberes.Hasta = hasta;
                    tareasliquida3[puntero] = new Task(async () =>
                    {
                        HttpResponseMessage response = client.PostAsJsonAsync("liquidahaberes", liquidahaberes).Result;
                        await response.Content.ReadAsAsync<MLiquidaHaberes>();
                    });
                    desde = hasta + 1;
                    puntero = puntero + 1;
                }
                for (int x = 0; x < puntero; x++)
                {
                    tareasliquida3[x].Start();
                }
                for (int x = 0; x < puntero; x++)
                {
                    tareasliquida3[x].Wait();
                }
                puntero = 0;
                while (hasta < registros - 1 && puntero < 6)
                {
                    MLiquidaHaberes liquidahaberes = new MLiquidaHaberes();
                    liquidahaberes.LiquidacionId = id;
                    liquidahaberes.UAT = common.TraeUsuario(User.Identity.Name, Context).UAT;
                    if (hasta + dimension > registros)
                    {
                        hasta = registros - 1;
                    }
                    else
                    {
                        hasta = desde + dimension;
                    }
                    liquidahaberes.Desde = desde;
                    liquidahaberes.Hasta = hasta;
                    tareasliquida4[puntero] = new Task(async () =>
                    {
                        HttpResponseMessage response = client.PostAsJsonAsync("liquidahaberes", liquidahaberes).Result;
                        await response.Content.ReadAsAsync<MLiquidaHaberes>();
                    });
                    desde = hasta + 1;
                    puntero = puntero + 1;
                }
                for (int x = 0; x < puntero; x++)
                {
                    tareasliquida4[x].Start();
                }
                for (int x = 0; x < puntero; x++)
                {
                    tareasliquida4[x].Wait();
                }
                puntero = 0;
                desde = 0;
                hasta = 0;
                LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
                servicio.ProcesaFinal(0, liquidacionmensual.Id);
                if (liquidacionmensual.Tipo.SAC == false)
                {
                    BorraCertificadosGanancias(id);
                    var registrosganancias = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == id).Select(x => x.Persona.Cuil).Distinct().ToList();
                    registros = registrosganancias.Count();
                    while (hasta < registrosganancias.Count() - 1)
                    {
                        MLiquidaGanancias liquidaganancias = new MLiquidaGanancias();
                        liquidaganancias.LiquidacionId = id;
                        liquidaganancias.UAT = common.TraeUsuario(User.Identity.Name, Context).UAT;
                        if (hasta + dimension > registros)
                        {
                            hasta = registros - 1;
                        }
                        else
                        {
                            hasta = desde + dimension;
                        }
                        List<string> cuil = new List<string>();
                        for (int x = desde; x <= hasta; x++)
                        {
                            cuil.Add(registrosganancias[x]);
                        }
                        liquidaganancias.Cuil = cuil;
                        tareasganancia[puntero] = new Task(async () =>
                        {
                            HttpResponseMessage response = client.PostAsJsonAsync("liquidaganancias", liquidaganancias).Result;
                            await response.Content.ReadAsAsync<MLiquidaGanancias>();
                        });
                        desde = hasta + 1;
                        puntero = puntero + 1;
                    }
                    for (int x = 0; x < puntero; x++)
                    {
                        tareasganancia[x].Start();
                    }
                    for (int x = 0; x < puntero; x++)
                    {
                        tareasganancia[x].Wait();
                    }
                }
                servicio.ProcesaEmbargosConGanancias(0, liquidacionmensual.Id);
            }
            ViewBag.CantidadLiquidados = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == id);
            ViewBag.TiempoLiquidacion = Convert.ToInt32((DateTime.Now - arranca).TotalMinutes);
            liquidacionmensual.LiquidandoGlobal = null;
            Context.LiquidacionesMensuales.Update(liquidacionmensual);
            Context.SaveChanges();
            return PartialView(liquidacionmensual);
        }
        [ValidarPermisos]
        public async Task<ActionResult> _EnviaRecibos(int id)
        {

            var arranca = DateTime.Now;
            var liquidacionmensual = Context.LiquidacionesMensuales.Find(id);
            var registros = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == id && x.Persona.InicioMateo!=null);
            foreach (var registro in registros)
            {
                string parametros = "&personaid=" + registro.Persona.Id;
                parametros += "&id=" + registro.Id.ToString();
                parametros += "&periodoinicial=0";
                parametros += "&periodofinal=0";
                parametros += "&completo=1";
                parametros += "&Provisorio=0";
                string texto = "Hola " + registro.Persona.Nombres + "!, te comento que en el dia de hoy se han publicado los recibos de " + registro.Liquidacion.Nombre + ", aca te acercu tu recibo! ";
                string pdfurl = "https://www.cge.mil.ar/images/reciboPDF" + registro.Id.ToString() + ".pdf";
                try
                {
                    System.IO.File.Delete(Path.Combine("c:/inetpub/wwwroot/images/reciboPDF" + registro.Id.ToString() + ".pdf"));
                }
                catch
                {

                }
                FileStream pdf = System.IO.File.Create("c:/inetpub/wwwroot/images/reciboPDF" + registro.Id.ToString() + ".pdf");
                pdf.Write(common.Reporting("RecibosHaberesPersonaULh", parametros, "PDF", Context));
                pdf.Close();
                var datos = Context.DatosBNA.FirstOrDefault();
                common.EnviaWhatsApp(registro.Persona.Whatsapp, datos.LineaWateo, datos.TokenMateo, texto, null, pdfurl, "", "recibo.pdf");
            }
            return PartialView(liquidacionmensual);
        }
    }
}
