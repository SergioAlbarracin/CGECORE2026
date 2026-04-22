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
using OfficeOpenXml;
using System.Collections.Generic;

namespace MicPersonas20.Controllers
{
    public class LiquidacionIndividualController : BaseController
    {
        public LiquidacionIndividualController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
//            liquidaparcial();
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            if (Request.Cookies["LiqudacionIndividualId"]==null)
            {
                var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault();
                Response.Cookies.Append("LiqudacionIndividualId", liquidacion.Id.ToString());
                ViewBag.LiquidacionId = liquidacion.Id;
                ViewBag.LiquidacionNombre = liquidacion.Nombre;
            }
            else
            {
                if (Request.Cookies["LiqudacionIndividualId"] == "0")
                {
                    var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault();
                    Response.Cookies.Append("LiqudacionIndividualId", liquidacion.Id.ToString());
                    ViewBag.LiquidacionId = liquidacion.Id;
                    ViewBag.LiquidacionNombre = liquidacion.Nombre;
                }
                else
                {
                    ViewBag.LiquidacionId = Request.Cookies["LiqudacionIndividualId"];
                    ViewBag.LiquidacionNombre = Context.LiquidacionesMensuales.Find(Convert.ToInt32(Request.Cookies["LiqudacionIndividualId"])).Nombre;
                }
            }
            return View();
        }

        [ValidarPermisos]
        public IActionResult LiquidacionIndividualDataTable(int LiquidacionId,Int64 Personaid)
        {
            Response.Cookies.Append("LiqudacionIndividualId",LiquidacionId.ToString());
            var persona = _common.TraePersona();
            var personas = Context.LiquidacionesPersonas.Where(x => (x.Persona.Id==Personaid || Personaid==0) && x.Liquidacion.Id==LiquidacionId && (persona.Perfil.Local == false || x.Unidad.ULH.Id ==  persona.Unidad.ULH.Id)).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new UsuariosDTO {PersonaId=x.Id, Apellido = x.Persona.Apellido, GradoAbreviatura = x.Categoria.CodigoCGE.ToString() + "-" + x.Categoria.Abreviatura, CodigoUnidad = x.Unidad.Codigo.ToString()+" - "+x.Unidad.Abreviatura, DNI = x.Persona.DNI.ToString(), eMail = x.Persona.Email, Id = x.Persona.Id, Nombres = x.Persona.Nombres,NOU=x.Persona.NOU.ToString(),PermiteLiquidar=(x.Liquidacion.FechaPublicacionDGAF==null || persona.EsAdministrador==true)?true:false });
            return DataTable(personas);
        }
        [ValidarPermisos]
        public ActionResult _Renglones(int PersonaId,int LiquidacionId)
        {
            ViewBag.PersonalId = PersonaId;
            ViewBag.LiquidacionId = LiquidacionId;
            ViewBag.Administrador = _common.TraePersona().EsAdministrador;
            var liquidacion = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Persona.Id == PersonaId && x.Liquidacion.Id == LiquidacionId);
            ViewBag.PersonaId = liquidacion.Id;
            ViewBag.DatosPersona = liquidacion.Persona.Categoria.CodigoCGE.ToString() + " - " + liquidacion.Persona.Categoria.Abreviatura + " - " + liquidacion.Persona.Apellido + ", " + liquidacion.Persona.Nombres + " - DNI: " + liquidacion.Persona.DNI.ToString() + " - NOU: " + liquidacion.Persona.NOU.ToString();
            return PartialView();
        }
        [ValidarPermisos]
        public ActionResult RenglonesIndividualDataTable(int PersonaId,int LiquidacionId)
        {
            var persona = _common.TraePersona();
            var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Persona.Id == PersonaId && x.Liquidacion.Id == LiquidacionId && x.Concepto.Signo <= 2 && (persona.Perfil.DiferenciaConceptosReciboAparte == false || x.Concepto.ReciboAparte == false)).OrderBy(x => x.Concepto.Codigo).ThenBy(x => x.Concepto.SubCodigo).Select(x => new LiquidacionesRenglonesDTO { Concepto = x.Concepto.Codigo.ToString().PadLeft(4, '0'), SubConcepto = x.Concepto.SubCodigo, Descripcion = x.Concepto.Nombre, Id = x.Id, Observaciones = x.Observaciones, Ingresos = ((x.Concepto.Haber == true) ? x.Importe : 0) * (x.Concepto.Signo == 1 ? 1 : -1), Egresos = ((x.Concepto.Debe == true) ? x.Importe : 0) * (x.Concepto.Signo == 2 ? 1 : -1), Orden = 0, Administrador = persona.EsAdministrador, Bloqueado = x.ImporteBloqueado }).ToList();
            var liquidacionpersona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Persona.Id == PersonaId && x.Liquidacion.Id == LiquidacionId);
            var conceptosreciboaparte = Context.LiquidacionesRenglones.Where(x => x.Persona.Persona.Id == PersonaId && x.Liquidacion.Id == LiquidacionId && x.Concepto.Signo==4);
            if (conceptosreciboaparte.Count() > 0)
            {
                if ((persona.Perfil.VerConId == true || Request.Cookies["IngresaComo"] == "SI") && liquidacionpersona.Liquidacion.FechaPublicacionDGAF != null)
                {
                    var renglon61 = renglones.FirstOrDefault(x => x.Concepto == "0061" && x.SubConcepto.Trim() == "");
                    if (renglon61!=null)
                    {
                        renglon61.Ingresos = renglon61.Ingresos + conceptosreciboaparte.Sum(x => x.Importe);
                    }
                    else
                    {
                        renglones.Add(new LiquidacionesRenglonesDTO { Concepto = "0061", SubConcepto = "", Descripcion = "SUPLEMENTO DE ZONA.", Ingresos = conceptosreciboaparte.Sum(x => x.Importe), Egresos = 0, Orden = 0, Administrador = persona.EsAdministrador });
                    }
                        renglones.Add(new LiquidacionesRenglonesDTO { Concepto = conceptosreciboaparte.FirstOrDefault().Concepto.DependeDe.Codigo.ToString().PadLeft(4, '0'), SubConcepto = conceptosreciboaparte.FirstOrDefault().Concepto.DependeDe.SubCodigo, Descripcion = conceptosreciboaparte.FirstOrDefault().Concepto.DependeDe.Abreviatura, Id = conceptosreciboaparte.FirstOrDefault().Id, Observaciones = conceptosreciboaparte.FirstOrDefault().Observaciones, Ingresos = 0, Egresos = conceptosreciboaparte.Sum(x=>x.Importe), Orden = 0, Administrador = persona.EsAdministrador, Bloqueado = 0 });
                }
            }
            renglones.Add(new LiquidacionesRenglonesDTO {Orden=2,SubConcepto="", Descripcion = "Subtotales", Ingresos = renglones.Sum(x => x.Ingresos), Egresos = renglones.Sum(x => x.Egresos),Administrador=false });
            renglones.Add(new LiquidacionesRenglonesDTO { Orden = 3, SubConcepto = "", Descripcion = "Neto a Cobrar", Egresos = renglones.Where(x=>x.Orden==0).Sum(x => x.Ingresos)-renglones.Where(x => x.Orden == 0).Sum(x => x.Egresos),Administrador=false });
            return DataTable(renglones.OrderBy(x=>x.Orden).ThenBy(x=>x.Concepto).ThenBy(x=>x.SubConcepto).ToList().AsQueryable());
        }
        [ValidarPermisos]
        public ActionResult _Acumulados(int PersonaId, int LiquidacionId)
        {
            ViewBag.PersonalId = PersonaId;
            ViewBag.LiquidacionId = LiquidacionId;
            var liquidacion = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Persona.Id == PersonaId && x.Liquidacion.Id == LiquidacionId);
            ViewBag.DatosPersona = liquidacion.Persona.Categoria.CodigoCGE.ToString() + " - " + liquidacion.Persona.Categoria.Abreviatura + " - " + liquidacion.Persona.Apellido + ", " + liquidacion.Persona.Nombres + " - DNI: " + liquidacion.Persona.DNI.ToString() + " - NOU: " + liquidacion.Persona.NOU.ToString();
            return PartialView();
        }
        [ValidarPermisos]
        public ActionResult AcumuladosDataTable(int PersonaId, int LiquidacionId)
        {
            var persona = _common.TraePersona().EsAdministrador;
            var personas = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == LiquidacionId && x.Persona.Id == PersonaId);
            int PeriodoInicial = Convert.ToInt32(personas.Liquidacion.Periodo.ToString().Substring(0, 4) + "01");
            int mes = personas.Liquidacion.FechaPeriodoInicio.Month;
            var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Persona.Id == 0).OrderBy(x => x.Concepto.Codigo).ThenBy(x => x.Concepto.SubCodigo).Select(x => new LiquidacionesRenglonesDTO { Concepto = x.Concepto.Codigo.ToString().PadLeft(4, '0'), SubConcepto = x.Concepto.SubCodigo, Descripcion = x.Concepto.Nombre, Id = x.Id, Observaciones = x.Observaciones, Ingresos = ((x.Concepto.Haber == true) ? x.Importe : 0) * (x.Concepto.Signo == 1 ? 1 : -1), Egresos = ((x.Concepto.Debe == true) ? x.Importe : 0) * (x.Concepto.Signo == 2 ? 1 : -1), Orden = 0, Administrador = persona }).ToList();
            var periodos = Context.LiquidacionesPersonas.Where(x => x.Persona.Cuil == personas.Persona.Cuil && x.Liquidacion.Periodo >= PeriodoInicial && x.Liquidacion.Periodo <= personas.Liquidacion.Periodo && x.Liquidacion.Periodo <= personas.Liquidacion.Periodo && x.Liquidacion.Tipo.Id <= 3).GroupBy(x => 1).Select(z => new { Bruto = z.Sum(x => x.Unidad.ExcentoGanancias == true ? 0 : x.Remunerativo), BrutoMes = z.Sum(x => x.Unidad.ExcentoGanancias == false && x.Liquidacion.Id == personas.Liquidacion.Id ? x.Remunerativo : 0), SacMes = z.Sum(x => x.Liquidacion.Id == personas.Liquidacion.Id ? x.SAC : 0), TopeDescuento = z.Sum(x => x.Liquidacion.Id == personas.Liquidacion.Id ? x.Bruto : 0), Transitorios = z.Sum(x => x.Transitorios), Descontado = z.Sum(x => x.Liquidacion.Periodo < personas.Liquidacion.Periodo ? x.DescontadoGanancias : 0) }).ToList();
            decimal bruto = periodos.FirstOrDefault().Bruto;
            decimal sac = bruto / 12;
            decimal transitoriospro = 0;
            decimal domestico = 0;
            decimal otrosempleostotal = 0;
            if (mes==6 || mes==12)
            {
                renglones.Add(new LiquidacionesRenglonesDTO { Orden = 1, SubConcepto = "", Descripcion = "Remunerativo Acumulado", Ingresos = bruto, Egresos = 0, Administrador = false });
                decimal brutomes = periodos.FirstOrDefault().BrutoMes;
                renglones.Add(new LiquidacionesRenglonesDTO { Orden = 2, SubConcepto = "", Descripcion = "Remunerativo Mes", Ingresos = brutomes, Egresos = 0, Administrador = false });
                decimal sacmes = periodos.FirstOrDefault().SacMes;
                var renglonessac = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Periodo==personas.Liquidacion.Periodo && x.Liquidacion.Tipo.SAC==true && x.Persona.Id == 0).Sum(x=>x.SAC);
                renglones.Add(new LiquidacionesRenglonesDTO { Orden = 3, SubConcepto = "", Descripcion = "SAC", Ingresos = renglonessac, Egresos = 0, Administrador = false });
                decimal descontado = periodos.FirstOrDefault().Descontado;
                renglones.Add(new LiquidacionesRenglonesDTO { Orden = 4, SubConcepto = "", Descripcion = "Retenido Acumulado", Ingresos = descontado, Egresos = 0, Administrador = false });
                decimal transitorios = periodos.FirstOrDefault().Transitorios;
                renglones.Add(new LiquidacionesRenglonesDTO { Orden = 5, SubConcepto = "", Descripcion = "Transitorios Total", Ingresos = transitorios, Egresos = 0, Administrador = false });
                decimal topedescuento = periodos.FirstOrDefault().TopeDescuento;
                if (transitorios > 0)
                {
                    var transitorio = Context.LiquidacionesPersonas.Where(x => x.Persona.Cuil == personas.Persona.Cuil && x.Liquidacion.Periodo >= PeriodoInicial && x.Liquidacion.Periodo <= personas.Liquidacion.Periodo && x.Liquidacion.Periodo <= personas.Liquidacion.Periodo && x.Liquidacion.Tipo.Id <= 3).Select(z => new { Mes = Convert.ToInt32(z.Liquidacion.Periodo.ToString().Substring(4, 2)), Transitorio = z.Transitorios }).ToList();
                    foreach (var registro in transitorio)
                    {
                        transitoriospro = transitoriospro + ((registro.Transitorio / (13 - mes) * (1 + mes - registro.Mes)));
                    }
                }
            }
            else
            {
                renglones.Add(new LiquidacionesRenglonesDTO { Orden = 1, SubConcepto = "", Descripcion = "Remunerativo Acumulado", Ingresos = bruto, Egresos = 0, Administrador = false });
                decimal brutomes = periodos.FirstOrDefault().BrutoMes;
                renglones.Add(new LiquidacionesRenglonesDTO { Orden = 2, SubConcepto = "", Descripcion = "Remunerativo Mes", Ingresos = brutomes, Egresos = 0, Administrador = false });
                decimal sacmes = periodos.FirstOrDefault().SacMes;
                renglones.Add(new LiquidacionesRenglonesDTO { Orden = 3, SubConcepto = "", Descripcion = "SAC Mes", Ingresos = sacmes, Egresos = 0, Administrador = false });
                decimal descontado = periodos.FirstOrDefault().Descontado;
                renglones.Add(new LiquidacionesRenglonesDTO { Orden = 4, SubConcepto = "", Descripcion = "Retenido Acumulado", Ingresos = descontado, Egresos = 0, Administrador = false });
                decimal transitorios = periodos.FirstOrDefault().Transitorios;
                renglones.Add(new LiquidacionesRenglonesDTO { Orden = 5, SubConcepto = "", Descripcion = "Transitorios Total", Ingresos = transitorios, Egresos = 0, Administrador = false });
                decimal topedescuento = periodos.FirstOrDefault().TopeDescuento;
                renglones.Add(new LiquidacionesRenglonesDTO { Orden = 6, SubConcepto = "", Descripcion = "Prorrateo SAC", Ingresos = sac, Egresos = 0, Administrador = false });
                if (transitorios > 0)
                {
                    var transitorio = Context.LiquidacionesPersonas.Where(x => x.Persona.Cuil == personas.Persona.Cuil && x.Liquidacion.Periodo >= PeriodoInicial && x.Liquidacion.Periodo <= personas.Liquidacion.Periodo && x.Liquidacion.Periodo <= personas.Liquidacion.Periodo && x.Liquidacion.Tipo.Id <= 3).Select(z => new { Mes = Convert.ToInt32(z.Liquidacion.Periodo.ToString().Substring(4, 2)), Transitorio = z.Transitorios }).ToList();
                    foreach (var registro in transitorio)
                    {
                        transitoriospro = transitoriospro + ((registro.Transitorio / (13 - mes) * (1 + mes - registro.Mes)));
                    }
                }
            }
            renglones.Add(new LiquidacionesRenglonesDTO { Orden = 7, SubConcepto = "", Descripcion = "Transitorios Prorrateado", Ingresos = transitoriospro, Egresos = 0, Administrador = false });
            int ejercicio = Convert.ToInt32(personas.Liquidacion.Periodo.ToString().Substring(0, 4));
            var cabecera = Context.PresentacionesGanancias.OrderByDescending(x => x.NumeroPresentacion).FirstOrDefault(x => x.Ejercicio == ejercicio && x.Persona.Cuil == personas.Persona.Cuil);
            if (cabecera != null)
            {
                var TopeDomestico = Context.TopesGanancias.Where(x => x.Periodo <= personas.Liquidacion.Periodo && x.Periodo >= Convert.ToInt32(personas.Liquidacion.Periodo.ToString().Substring(0, 4) + "01")).Sum(x => x.PersonalDomestico);
                var deducciones = Context.PresentacionesGananciasDeducciones.Where(x => x.Cabecera.Id == cabecera.Id && x.Concepto.Habilitado == true);
                foreach (var deduccion in deducciones)
                {
                    if (deduccion.Concepto.Id == 7 && deduccion.Importe > TopeDomestico)
                    {
                        domestico=domestico + TopeDomestico;
                    }
                    else
                    {
                        domestico = domestico+ deduccion.Importe;
                    }
                }
                var otrosempleos = Context.PresentacionesGananciasEmpleadores.Where(x => x.Cabecera.Id == cabecera.Id && x.Mes <= Convert.ToInt32(personas.Liquidacion.Periodo.ToString().Substring(4, 2)));
                foreach (var empleo in otrosempleos)
                {
                    otrosempleostotal = otrosempleostotal + empleo.GananciaBruta;
                }
            }
            renglones.Add(new LiquidacionesRenglonesDTO { Orden = 8, SubConcepto = "", Descripcion = "Personal Domestico", Ingresos = domestico, Egresos = 0, Administrador = false });
            renglones.Add(new LiquidacionesRenglonesDTO { Orden = 9, SubConcepto = "", Descripcion = "Otros Empleos", Ingresos = otrosempleostotal, Egresos = 0, Administrador = false });
            return DataTable(renglones.AsQueryable());
        }
        [ValidarPermisos]
        public IActionResult _Recibo(int Id)
        {
            var persona = _common.TraePersona();
            var liquidacionpersona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == Convert.ToInt32(Request.Cookies["LiqudacionIndividualId"]) && x.Persona.Id == Id);
            string parametros = "";
            parametros = "&personaid=" + liquidacionpersona.Persona.Id;
            parametros += "&id=" + liquidacionpersona.Id.ToString();
            parametros += "&periodoinicial=0";
            parametros += "&periodofinal=0";
            parametros += "&completo=1";
            parametros += "&Provisorio=0";
            if ((persona.Unidad.ULH.Id != liquidacionpersona.Unidad.ULH.Id || Request.Cookies["IngresaComo"] == "SI") && liquidacionpersona.Liquidacion.FechaPublicacionDGAF != null && persona.Perfil.VerConId == true)
            {
                parametros += "&conid=1";
            }
            var recibo = new Recibo();
            recibo.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("RecibosHaberesPersonaULh", parametros, "PDF", Context));
            return PartialView(recibo);
        }
        [ValidarPermisos]
        public IActionResult _EnviaReciboMateo(Int64 Id)
        {
            var persona = Context.LiquidacionesPersonas.Find(Id);
            string parametros = "";
            parametros = "&personaid=" + persona.Persona.Id;
            parametros += "&id=" + persona.Id.ToString();
            parametros += "&periodoinicial=0";
            parametros += "&periodofinal=0";
            parametros += "&completo=1";
            parametros += "&Provisorio=0";
            var recibo = new Recibo();
            var datos = Context.DatosBNA.FirstOrDefault();
            FileStream pdf = System.IO.File.Create("c:/inetpub/wwwroot/images/mateo/recibo" + persona.Id.ToString() + ".pdf");
            pdf.Write(common.Reporting("RecibosHaberesPersonaULh", parametros, "PDF", Context));
            pdf.Close();
            string saludo = "Buen dia";
            if (DateTime.Now.Hour>13 && DateTime.Now.Hour<20)
            {
                saludo = "Buenas tardes";
            }
                if (DateTime.Now.Hour>19)
            {
                saludo = "Buenas noches";
            }
            common.EnviaWhatsApp(persona.Persona.Celular, datos.LineaWateo, datos.TokenMateo, saludo+" mi " + persona.Categoria.Nombre + ", aqui puede consultar su recibo correspondiente a " + persona.Liquidacion.Nombre + ", ante cualquier inconveniente de visualizacion del mismo puede Consultar la mesa de ayuda del Dpto Gs Pers CGE en la opcion 7 del menu principal, Sin otro particular lo saludo muy atentamente!", null,"https://www.cge.mil.ar/images/mateo/recibo" + persona.Id.ToString() + ".pdf",null,"recibo_de_haberes.pdf");
            AddPageAlerts(PageAlertType.Success, "Recibo Enviado Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult _Formulario1357(int Id)
        {
            var persona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == Convert.ToInt32(Request.Cookies["LiqudacionIndividualId"]) && x.Persona.Id == Id);
            var certificado = Context.CertificacionesGanancias.FirstOrDefault(x => x.LiquidacionMensual.Id == persona.Liquidacion.Id && x.Persona.Id == persona.Persona.Id);
            var recibo = new Recibo();
            if (certificado!=null)
            {
                string parametros = "&id=" + certificado.Id.ToString();
                recibo.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("Formulario13572024", parametros, "PDF", Context));
            }
            return PartialView(recibo);
        }
        [ValidarPermisos]
        public ActionResult _LiquidaIndividual(int PersonaId, int LiquidacionId)
        {
            var liquidacion = Context.LiquidacionesPersonas.FirstOrDefault(x=>x.Persona.Id==PersonaId && x.Liquidacion.Id==LiquidacionId);
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            var persona = liquidacion.Persona.Id;
            if (liquidacion.Persona.Baja<liquidacion.Liquidacion.FechaPeriodoInicio && liquidacion.Persona.Baja!=null)
            {
                Context.CertificacionesGanancias.Remove(Context.CertificacionesGanancias.FirstOrDefault(x => x.LiquidacionPersona.Id == liquidacion.Id));
                var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == liquidacion.Id);
                Context.LiquidacionesRenglones.RemoveRange(renglones);
                Context.LiquidacionesPersonas.Remove(liquidacion);
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Error, "Persona No Liquidable Dada de Baja en Liquidaciones Previa!!!");
                return RedirectToAction("index");
            }
            else
            {
                if (liquidacion.Liquidacion.LiquidandoGlobal == null)
                {
                    if (liquidacion.Liquidacion.FechaPublicacionDGAF == null || _common.TraePersona().EsAdministrador==true)
                    {
                        if (liquidacion.Liquidacion.Tipo.Id != 7)
                        {
                            servicio.LiquidaHaberes(liquidacion.Liquidacion.Id, liquidacion.Persona.Id, 0, 0);
                        }
                        Context.SaveChanges();
                        servicio.ProcesaFinal(liquidacion.Persona.Id, liquidacion.Liquidacion.Id);
                        Context.Entry(liquidacion).Reload();
                        var excencion = Context.PersonasConceptos.FirstOrDefault(x => (x.Conceptos.Codigo == 300 || x.Conceptos.Codigo == 5300) && x.Desde <= liquidacion.Liquidacion.FechaPeriodoInicio && x.Hasta >= liquidacion.Liquidacion.FechaPeriodoFinal && x.FechaBaja == null && x.Persona.Cuil == liquidacion.Persona.Cuil);
                        if (excencion==null && (liquidacion.Liquidacion.Tipo.Principal == true || liquidacion.LiquidaHaberesComplementaria == true || liquidacion.Liquidacion.Tipo.Id==7) && liquidacion.Persona.Id == Context.LiquidacionesPersonas.OrderBy(x => x.Persona.NOU).FirstOrDefault(x => x.Persona.Id == PersonaId).Persona.Id)
                        {
                            Context.LiquidacionesRenglones.RemoveRange(Context.LiquidacionesRenglones.Where(x => x.Persona.Id == liquidacion.Id && x.Concepto.SubCodigo.Trim()=="" && (x.Concepto.Codigo == 300 || x.Concepto.Codigo==5300)));
                            List<string> Lista = new List<string>();
                            Lista.Add(liquidacion.Persona.Cuil);
                            servicio.LiquidaGanancias(LiquidacionId, Lista);
                            servicio.ProcesaEmbargosConGanancias(liquidacion.Id, LiquidacionId);
                        }
                    }
                    ViewBag.PersonalId = PersonaId;
                    ViewBag.LiquidacionId = LiquidacionId;
                }
                else
                {
                    AddPageAlerts(PageAlertType.Error, "Lioquidando Haberes Global Espere Unos Minutos!!!");
                    return RedirectToAction("index");
                }
            }
            ViewBag.DatosPersona = liquidacion.Persona.Categoria.CodigoCGE.ToString() + " - " + liquidacion.Persona.Categoria.Abreviatura + " - " + liquidacion.Persona.Apellido + ", " + liquidacion.Persona.Nombres + " - DNI: " + liquidacion.Persona.DNI.ToString() + " - NOU: " + liquidacion.Persona.NOU.ToString();
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult Create(int LiquidacionId)
        {

            var nuevaliquidacion = new LiquidacionesPersonas();
            nuevaliquidacion.Liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
            ViewBag.LiquidacionId = LiquidacionId.ToString();
            return PartialView(nuevaliquidacion);
        }

        [ValidarPermisos]
        [HttpPost]
        public IActionResult Create(LiquidacionesPersonas renglon, Int64 PersonaId)
        {
            var persona = _common.TraePersona();
            var liquidacionpersona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == renglon.Liquidacion.Id && x.Persona.Id == PersonaId);
            if (liquidacionpersona == null)
            {
                var nuevaliquidacion = new LiquidacionesPersonas();
                nuevaliquidacion.Liquidacion = Context.LiquidacionesMensuales.Find(renglon.Liquidacion.Id);
                nuevaliquidacion.Persona = Context.Personas.Find(PersonaId);
                nuevaliquidacion.Categoria = nuevaliquidacion.Persona.Categoria;
                nuevaliquidacion.Unidad = nuevaliquidacion.Persona.Unidad;
                nuevaliquidacion.Bruto = renglon.Bruto;
                nuevaliquidacion.Observaciones = renglon.Observaciones;
                nuevaliquidacion.Usuario = _common.TraePersona();
                Context.LiquidacionesPersonas.Add(nuevaliquidacion);
                Context.SaveChanges();
            }
            AddPageAlerts(PageAlertType.Success, "Persona Agregada Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult _AnulaPersona(Int64 id)
        {
            var ganancias = Context.CertificacionesGanancias.FirstOrDefault(x => x.LiquidacionPersona.Id == id);
            if (ganancias!=null)
            {
                Context.CertificacionesGanancias.Remove(Context.CertificacionesGanancias.FirstOrDefault(x => x.LiquidacionPersona.Id == id));
            }
            var liquidacionesrenglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == id);
            Context.LiquidacionesRenglones.RemoveRange(liquidacionesrenglones);
            var liquidacionespersonas = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Id == id);
            Context.LiquidacionesPersonas.Remove(liquidacionespersonas);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Persona Anulada Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult _AnulaRenglon(Int64 id)
        {
            var liquidacionesrenglones = Context.LiquidacionesRenglones.Find(id);
            Context.LiquidacionesRenglones.Remove(liquidacionesrenglones);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Renglon Anulado Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult _OcultaRenglon(Int64 id)
        {
            var liquidacionesrenglones = Context.LiquidacionesRenglones.Find(id);
            if (liquidacionesrenglones.OcultaRecibo==true)
            {
                liquidacionesrenglones.OcultaRecibo = false;
                AddPageAlerts(PageAlertType.Success, "Renglon Recuperado Correctamente!!!");
            }
            else
            {
                liquidacionesrenglones.OcultaRecibo = true;
                AddPageAlerts(PageAlertType.Success, "Renglon Ocultado Correctamente!!!");
            }
            Context.LiquidacionesRenglones.Update(liquidacionesrenglones);
            Context.SaveChanges();
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult _BloqueaRenglon(Int64 id)
        {
            var liquidacionesrenglones = Context.LiquidacionesRenglones.Find(id);
            if (liquidacionesrenglones.ImporteBloqueado==0)
            {
                liquidacionesrenglones.ImporteBloqueado = liquidacionesrenglones.Importe;
                AddPageAlerts(PageAlertType.Success, "Renglon Bloqueado Correctamente!!!");
                var bloqueo = new Bloqueos();
                bloqueo.Aprobador = _common.TraePersona();
                bloqueo.Aprobado = DateTime.Now;
                bloqueo.Concepto = liquidacionesrenglones.Concepto;
                bloqueo.Solicitado = DateTime.Now;
                bloqueo.Haberes = true;
                bloqueo.Importe = liquidacionesrenglones.Importe;
                bloqueo.Liquidacion = liquidacionesrenglones.Liquidacion;
                bloqueo.Motivo = "Seleccion desde Liquidacion Individual";
                bloqueo.Persona = liquidacionesrenglones.Persona.Persona;
                bloqueo.Renglon = liquidacionesrenglones;
                Context.Bloqueos.Add(bloqueo);
            }
            else
            {
                liquidacionesrenglones.ImporteBloqueado = 0;
                AddPageAlerts(PageAlertType.Success, "Renglon Debloqueado Correctamente!!!");
                var bloqueo = Context.Bloqueos.FirstOrDefault(x => x.Renglon.Id == liquidacionesrenglones.Id);
                bloqueo.FechaBaja = DateTime.Now;
                Context.Bloqueos.Update(bloqueo);
            }
            Context.LiquidacionesRenglones.Update(liquidacionesrenglones);
            Context.SaveChanges();
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult _AnulaDescuentos(Int64 PersonaId)
        {
            var liquidacionesrenglones = Context.LiquidacionesRenglones.Where(x=>x.Persona.Id==PersonaId && x.Concepto.Debe==true);
            Context.LiquidacionesRenglones.RemoveRange(liquidacionesrenglones);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Descuentos Anulados Correctamente!!!");
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        [HttpPost]
        public JsonResult BuscarPersonas(string Persona)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(Convert.ToInt32(Request.Cookies["LiqudacionIndividualId"]));
            var persona = _common.TraePersona();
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
                var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id==liquidacion.Id && x.Persona.Apellido.Contains(apellido) && x.Persona.Nombres.Contains(nombres)  && x.Persona.FechaAltaProvisoria == null).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Persona.Apellido.Trim()}, {x.Persona.Nombres.Trim()} - NOU: " + x.Persona.NOU.ToString(),
                    Value = x.Persona.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
            else
            {
                var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id==liquidacion.Id && x.Persona.DNI == DNI && x.Persona.FechaAltaProvisoria == null).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Persona.Apellido.Trim()}, {x.Persona.Nombres.Trim()} - NOU: " + x.Persona.NOU.ToString(),
                    Value = x.Persona.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }
        [ValidarPermisos]
        [HttpPost]
        public JsonResult BuscarPersonasNueva(string Persona)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(Convert.ToInt32(Request.Cookies["LiqudacionIndividualId"]));
            var persona = _common.TraePersona();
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
                var personas = Context.Personas.Where(x => x.Apellido.Contains(apellido) && x.Nombres.Contains(nombres) && (x.Baja == null || x.Baja >= liquidacion.FechaPeriodoInicio) && x.FechaAltaProvisoria == null).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()} - NOU: " + x.NOU.ToString(),
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
            else
            {
                var personas = Context.Personas.Where(x => x.DNI == DNI && (x.Baja == null || x.Baja >= liquidacion.FechaPeriodoInicio) && x.FechaAltaProvisoria == null).Select(x => new
                {
                    Text = $"{x.Categoria.Abreviatura.Trim()} {x.Apellido.Trim()}, {x.Nombres.Trim()} - NOU: " + x.NOU.ToString(),
                    Value = x.Id,
                    Subtext = $"{x.Unidad.Nombre}",
                    Icon = "fa fa-user"
                }).Take(10).ToArray();
                return Json(personas);
            }
        }
        public IActionResult _DescargaPlantilla()
        {
            return File("/Plantillas/PlantillaPersonas.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaPersonas.xlsx");
        }
        [ValidarPermisos]
        public IActionResult _DescargaPlantillaConceptos()
        {
            return File("/Plantillas/PlantillaMasivas.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaMasivas.xlsx");
        }
        [ValidarPermisos]
        public IActionResult _DescargaPlantillaLiquidacion()
        {
            return File("/Plantillas/PlantillaLiquidacion.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PlantillaLiquidacion.xlsx");
        }
        [ValidarPermisos]
        public ActionResult _ImportaDesdeExcel()
        {
            ImportaExcelDTO importa = new ImportaExcelDTO();
            return PartialView(importa);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _ImportaDesdeExcel(ImportaExcelDTO importa,IFormFile excel)
        {
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            var liquidacion = Context.LiquidacionesMensuales.Find(Convert.ToInt32(Request.Cookies["LiqudacionIndividualId"]));
            if (importa.BorraRenglonesExistentes==true)
            {
                var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Liquidacion.Id == liquidacion.Id );
                Context.LiquidacionesRenglones.RemoveRange(renglones);
                var liquidacionpersonas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id);
                Context.LiquidacionesPersonas.RemoveRange(liquidacionpersonas);
            }
            var memoryStream = new MemoryStream();
            DateTime novedadmasiva = DateTime.Now;
            excel.CopyTo(memoryStream);
            var usuario = _common.TraePersona();
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                int ano = liquidacion.FechaPeriodoInicio.Year;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    var persona = Context.Personas.FirstOrDefault();
                        try
                        {
                            persona = Context.Personas.FirstOrDefault(x =>  x.NOU == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                            if (persona == null)
                            {
                                persona = Context.Personas.OrderByDescending(x=>x.Id).FirstOrDefault(x => x.Categoria.LiquidaHaberes==true && x.NOU!=0 && (x.Baja==null || x.Baja>=liquidacion.FechaPeriodoInicio) && x.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                                if (persona == null)
                                {
                                    persona = Context.Personas.OrderByDescending(x => x.Id).FirstOrDefault(x => x.Categoria.LiquidaHaberes == true && x.NOU != 0 && x.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                                    if (persona == null)
                                    {
                                      AddPageAlerts(PageAlertType.Error, "NOU y DNI Inexistente:" + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                                     return RedirectToAction("Index");
                                    }
                                }
                            }
                        }
                    catch
                        {
                            AddPageAlerts(PageAlertType.Error, "Error en Columna DNI - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                    var existente = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Persona.Id == persona.Id && x.Liquidacion.Id == liquidacion.Id);
                    if (existente!=null)
                    {
                        AddPageAlerts(PageAlertType.Error, "NOU Ya Existente:" + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                    LiquidacionesPersonas liquidacionpersona = new LiquidacionesPersonas();
                    liquidacionpersona.LiquidaHaberesComplementaria = false;
                    if (workSheet.Cells[renglon, 2].Value!=null)
                    {
                        if (workSheet.Cells[renglon, 2].Value.ToString().ToUpper() == "SI")
                        {
                            liquidacionpersona.LiquidaHaberesComplementaria = true;
                        }
                    }
                    if (workSheet.Cells[renglon, 3].Value != null)
                    {
                        if (workSheet.Cells[renglon, 3].Value.ToString().ToUpper() == "SI")
                        {
                            liquidacionpersona.LiquidaDescuentosDeLey = true;
                        }
                    }
                    if (workSheet.Cells[renglon, 4].Value != null)
                    {
                        if (workSheet.Cells[renglon, 4].Value.ToString().ToUpper() == "SI")
                        {
                            liquidacionpersona.LiquidaDescuentosEntidades = true;
                        }
                    }
                    if (workSheet.Cells[renglon, 5].Value != null)
                    {
                        if (workSheet.Cells[renglon, 5].Value.ToString().ToUpper() == "SI")
                        {
                            liquidacionpersona.LiquidaEmbargos = true;
                        }
                    }
                    if (workSheet.Cells[renglon, 6].Value != null)
                    {
                        if (workSheet.Cells[renglon, 6].Value.ToString().ToUpper() == "SI")
                        {
                            liquidacionpersona.LiquidacionContribucionesPatronales = true;
                        }
                    }
                    if (workSheet.Cells[renglon, 7].Value != null)
                    {
                        if (Convert.ToInt32(workSheet.Cells[renglon, 7].Value.ToString())>0 )
                        {
                            liquidacionpersona.DiasProporcionales= Convert.ToInt32(workSheet.Cells[renglon, 7].Value.ToString());
                        }
                    }
                    if (persona.Categoria.Oficial == true || persona.Categoria.Suboficial == true)
                    {
                        var familiaresccd = Context.Familiares.Where(x => x.Persona.Id == persona.Id && x.FechaBaja == null);
                        liquidacionpersona.CantidadPersonasCCD = 1;
                        foreach (var familiarccd in familiaresccd)
                        {
                            if (familiarccd.ConEmbargo == false)
                            {
                                if (familiarccd.Discapacidad == true)
                                {
                                    liquidacionpersona.CantidadPersonasCCD = liquidacionpersona.CantidadPersonasCCD + 1;
                                }
                                else if (familiarccd.Parentesco.Hijo == true && common.Edad(Convert.ToDateTime(familiarccd.FechaNacimiento)) < 21)
                                {
                                    liquidacionpersona.CantidadPersonasCCD = liquidacionpersona.CantidadPersonasCCD + 1;
                                }
                                else if (familiarccd.Parentesco.Hijo == true && common.Edad(Convert.ToDateTime(familiarccd.FechaNacimiento)) < 26 && (familiarccd.NielEscolaridad.Id == 4 || familiarccd.NielEscolaridad.Id == 5))
                                {
                                    liquidacionpersona.CantidadPersonasCCD = liquidacionpersona.CantidadPersonasCCD + 1;
                                }
                                else if (familiarccd.Parentesco.Esposa == true)
                                {
                                    liquidacionpersona.CantidadPersonasCCD = liquidacionpersona.CantidadPersonasCCD + 1;
                                }
                            }
                        }
                    }
                    liquidacionpersona.Persona = Context.Personas.Find(persona.Id);
                    liquidacionpersona.NumeroCuentaBNA = persona.CuentaBNA;
                    liquidacionpersona.Liquidacion = liquidacion;
                    liquidacionpersona.Categoria = persona.Categoria;
                    liquidacionpersona.Dependencia = persona.Dependencia;
                    liquidacionpersona.Unidad = persona.Unidad;
                    liquidacionpersona.CantidadHorasDocente = persona.CantidadHorasDocente;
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
                    if (liquidacionpersona.Antiguedad > 40)
                    {
                        liquidacionpersona.Antiguedad = 40;
                    }
                    liquidacionpersona.PorcentajeALiquidar = 100;
                    if (persona.Baja != null)
                    {
                        if (persona.Baja < liquidacion.FechaPeriodoFinal)
                        {
                            if (persona.Baja <= liquidacion.FechaPeriodoInicio)
                            {
                                liquidacionpersona.PorcentajeALiquidar = 0;
                            }
                            else
                            {
                                liquidacionpersona.PorcentajeALiquidar = Convert.ToDateTime(persona.Baja).Day / Convert.ToDecimal(0.3);
                            }
                        }
                    }
                    if (liquidacionpersona.DiasProporcionales > 0)
                    {
                        liquidacionpersona.PorcentajeALiquidar = (liquidacionpersona.DiasProporcionales / 30) * 100;
                    }
                    Context.LiquidacionesPersonas.Add(liquidacionpersona);
                    if (importa.LiquidaHaberes==true)
                    {
                        Context.SaveChanges();
                        servicio.LiquidaHaberes(liquidacion.Id, liquidacionpersona.Persona.Id, 0, 0);
                    }
                }
                Context.SaveChanges();
                if (importa.LiquidaHaberes == true)
                {
                    servicio.ProcesaFinal(0, liquidacion.Id);
                }
                AddPageAlerts(PageAlertType.Success, (iRowCnt - 2).ToString() + " Personas Importadas Con Exito!!!!");
                return RedirectToAction("Index");
            }
        }
        public ActionResult _ImportaDesdeExcelConceptos()
        {
            ImportaExcelDTO importa = new ImportaExcelDTO();
            return PartialView(importa);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _ImportaDesdeExcelConceptos(ImportaExcelDTO importa, IFormFile excel)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(Convert.ToInt32(Request.Cookies["LiqudacionIndividualId"]));
            var actualizador= _common.TraePersona();
            int ano = liquidacion.FechaPeriodoInicio.Year;
            var memoryStream = new MemoryStream();
            DateTime novedadmasiva = DateTime.Now;
            excel.CopyTo(memoryStream);
            var usuario = _common.TraePersona();
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                string error = "DNI ";
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    var persona = Context.Personas.FirstOrDefault();
                    if (workSheet.Cells[renglon, 10].Value != null)
                    {
                        try
                        {
                            var personas = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.NOU == Convert.ToInt32(workSheet.Cells[renglon, 10].Value));
                            if (personas == null)
                            {
                                var personaagrega = Context.Personas.FirstOrDefault(x => x.NOU == Convert.ToInt32(workSheet.Cells[renglon, 10].Value));
                                if (personaagrega == null)
                                {
                                    AddPageAlerts(PageAlertType.Error, "NOU Inexistente:" + workSheet.Cells[renglon, 10].Value.ToString() + " - Renglon: " + renglon.ToString());
                                    return RedirectToAction("Index");
                                }
                                else
                                {
                                    LiquidacionesPersonas liquidacionpersona = new LiquidacionesPersonas();
                                    liquidacionpersona.LiquidaHaberesComplementaria = false;
                                    liquidacionpersona.Persona = Context.Personas.Find(personaagrega.Id);
                                    liquidacionpersona.Liquidacion = liquidacion;
                                    liquidacionpersona.Categoria = personaagrega.Categoria;
                                    liquidacionpersona.Dependencia = personaagrega.Dependencia;
                                    liquidacionpersona.Unidad = personaagrega.Unidad;
                                    liquidacionpersona.Antiguedad = ((personaagrega.FechaIngreso.Month <= 6 ? (ano - personaagrega.FechaIngreso.Year) : (ano - (personaagrega.FechaIngreso.Year + 1))) < 0 ? 0 : personaagrega.FechaIngreso.Month <= 6 ? (ano - personaagrega.FechaIngreso.Year) : (ano - (personaagrega.FechaIngreso.Year + 1)));
                                    liquidacionpersona.Antiguedad = liquidacionpersona.Antiguedad + personaagrega.AnosExtras + (personaagrega.MesesExtras >= 6 ? 1 : 0);
                                    if (personaagrega.Baja != null)
                                    {
                                        if (personaagrega.Baja < liquidacion.FechaPeriodoFinal)
                                        {
                                            if (personaagrega.Baja <= liquidacion.FechaPeriodoInicio)
                                            {
                                                liquidacionpersona.PorcentajeALiquidar = 0;
                                            }
                                            else
                                            {
                                                liquidacionpersona.PorcentajeALiquidar = Convert.ToDateTime(personaagrega.Baja).Day / Convert.ToDecimal(0.3);
                                            }
                                        }
                                    }
                                    Context.LiquidacionesPersonas.Add(liquidacionpersona);
                      //              Context.SaveChanges();
                                }
                            }
                            var listapersona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.NOU == Convert.ToInt32(workSheet.Cells[renglon, 10].Value));
                            if (listapersona == null)
                            {
                                AddPageAlerts(PageAlertType.Error, "NOU Inexistente en esta Liquidacion:" + workSheet.Cells[renglon, 10].Value.ToString() + " - Renglon: " + renglon.ToString());
                                if (importa.SalteaValidacionConcepto == false)
                                {
                                    return RedirectToAction("Index");
                                }
                                continue;
                            }
                            persona = listapersona.Persona;
                        }
                        catch
                        {
                            AddPageAlerts(PageAlertType.Error, "Error en Columna NOU - Renglon: " + renglon.ToString());
                            if (importa.SalteaValidacionConcepto==false)
                            {
                                return RedirectToAction("Index");
                            }
                            continue;
                        }
                    }
                    else
                    {
                        try
                        {
                            var listapersona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                            if (listapersona==null)
                            {
                                //AddPageAlerts(PageAlertType.Error, "DNI Inexistente En Esta Liquidacion:" + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                                //return RedirectToAction("Index");
                                error = error + Convert.ToInt32(workSheet.Cells[renglon, 1].Value).ToString() + " - ";
                                continue;
                            }
                            persona = listapersona.Persona;
                        }
                        catch
                        {
                            AddPageAlerts(PageAlertType.Error, "Error en Columna DNI - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                    }
                    var concepto = Context.ConceptosHaberes.FirstOrDefault();
                    try
                    {
                        if (workSheet.Cells[renglon, 3].Value == null)
                        {
                            workSheet.Cells[renglon, 3].Value = "";
                        }
                        concepto = Context.ConceptosHaberes.FirstOrDefault(x => x.Codigo == Convert.ToInt32(workSheet.Cells[renglon, 2].Value) && x.SubCodigo.Trim() == workSheet.Cells[renglon, 3].Value.ToString().Trim());
                        if (concepto == null)
                        {
                            AddPageAlerts(PageAlertType.Error, "Concepto Inexistente:" + workSheet.Cells[renglon, 2].Value.ToString() + workSheet.Cells[renglon, 3].Value.ToString() + " - Renglon: " + renglon.ToString());
                            return RedirectToAction("Index");
                        }
                    }
                    catch
                    {
                        AddPageAlerts(PageAlertType.Error, "Error en Columna Concepto - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                    //    try
                    //    {
                    PersonasConceptos conceptonuevo = new PersonasConceptos();
                    conceptonuevo.Liquidacion = liquidacion;
                    conceptonuevo.Persona = persona;
                    conceptonuevo.UsuarioActualizador = actualizador;
                    conceptonuevo.Conceptos = concepto;
                    conceptonuevo.FechaHoraActualizacion = novedadmasiva;
                    conceptonuevo.Desde = Convert.ToDateTime(workSheet.Cells[renglon, 4].Value);
                    conceptonuevo.Hasta = Convert.ToDateTime(workSheet.Cells[renglon, 5].Value);
                    conceptonuevo.DesdeOrigen = Convert.ToDateTime(workSheet.Cells[renglon, 6].Value);
                    conceptonuevo.HastaOrigen = Convert.ToDateTime(workSheet.Cells[renglon, 7].Value);
                    if (importa.SalteaValidacionConcepto==false)
                    {
                        var existente = Context.PersonasConceptos.Where(x => x.Rechazado == null && x.FechaBaja == null && x.Persona.Id == persona.Id && x.Conceptos.Id == concepto.Id && x.Desde == conceptonuevo.Desde && x.Hasta == conceptonuevo.Hasta && x.DesdeOrigen == conceptonuevo.DesdeOrigen && x.HastaOrigen == conceptonuevo.HastaOrigen && x.Liquidacion.Id == liquidacion.Id);
                        if (existente.Count() > 0)
                        {
                            AddPageAlerts(PageAlertType.Error, "Persona: " + persona.DNI.ToString() + " - " + persona.Apellido + ", " + persona.Nombres + " - Concepto: " + concepto.Codigo.ToString() + concepto.SubCodigo + " - Renglon: " + renglon.ToString() + " Ya Existente!!!");
                            return RedirectToAction("Index");
                        }
                    }
                    conceptonuevo.CargaMasiva = novedadmasiva;
                    if (workSheet.Cells[renglon, 8].Value != null)
                    {
                        conceptonuevo.Observaciones = workSheet.Cells[renglon, 8].Value.ToString();
                    }
                    conceptonuevo.Valor = Convert.ToDecimal(workSheet.Cells[renglon, 9].Value);
                    Context.PersonasConceptos.Add(conceptonuevo);
                    //Context.SaveChanges();
                    var evento = new PersonasEventos();
                    evento.Persona = conceptonuevo.Persona;
                    evento.FechaHora = DateTime.Now;
                    evento.Tipo = Context.TiposEventos.Find(1);
                    evento.Liquidacion = conceptonuevo.Liquidacion;
                    evento.Usuario = conceptonuevo.UsuarioActualizador;
                    evento.IP = common.TraeIP(Request);
                    evento.Descripcion = "Agrega Concepto: " + conceptonuevo.Conceptos.Codigo.ToString() + "" + conceptonuevo.Conceptos.SubCodigo + " - " + conceptonuevo.Conceptos.Nombre + " - " + conceptonuevo.Observaciones + " Valor: " + conceptonuevo.Valor.ToString();
                    evento.Usuario = usuario;
                    evento.ConceptoNuevo = conceptonuevo;
                    evento.Autorizable = true;
                    Context.PersonasEventos.Add(evento);
//                    Context.SaveChanges();
                }
                Context.SaveChanges();
                if (error.Length>10)
                {
                    AddPageAlerts(PageAlertType.Error, error);
                }
                AddPageAlerts(PageAlertType.Success, (iRowCnt - 2).ToString() + " Novedades Masivas Importadas Con Exito!!!!");
                return RedirectToAction("Index");
            }
        }
        public ActionResult _ImportaDesdeExcelConceptosNuevos()
        {
            ImportaExcelDTO importa = new ImportaExcelDTO();
            return PartialView(importa);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _ImportaDesdeExcelConceptosNuevos(ImportaExcelDTO importa, IFormFile excel)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(Convert.ToInt32(Request.Cookies["LiqudacionIndividualId"]));
            int ano = liquidacion.FechaPeriodoInicio.Year;
            var memoryStream = new MemoryStream();
            DateTime novedadmasiva = DateTime.Now;
            excel.CopyTo(memoryStream);
            var usuario = _common.TraePersona();
            int errores = 0;
            int aciertos = 0;
            string textoerrores = "";
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    var persona = Context.Personas.FirstOrDefault();
                    if (workSheet.Cells[renglon, 10].Value != null)
                    {
                        try
                        {
                            var personas = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.NOU == Convert.ToInt32(workSheet.Cells[renglon, 10].Value));
                            if (personas == null)
                            {
                                var personaagrega = Context.Personas.FirstOrDefault(x => x.NOU == Convert.ToInt32(workSheet.Cells[renglon, 10].Value));
                                if (personaagrega == null)
                                {
                                    textoerrores=textoerrores+ "NOU Inexistente:" + workSheet.Cells[renglon, 10].Value.ToString() + " - Renglon: " + renglon.ToString();
                                    errores = errores + 1;
                                }
                                else
                                {
                                    LiquidacionesPersonas liquidacionpersona = new LiquidacionesPersonas();
                                    liquidacionpersona.LiquidaHaberesComplementaria = false;
                                    liquidacionpersona.Persona = Context.Personas.Find(personaagrega.Id);
                                    liquidacionpersona.Liquidacion = liquidacion;
                                    liquidacionpersona.Categoria = personaagrega.Categoria;
                                    liquidacionpersona.Dependencia = personaagrega.Dependencia;
                                    liquidacionpersona.Unidad = personaagrega.Unidad;
                                    liquidacionpersona.Antiguedad = ((personaagrega.FechaIngreso.Month <= 6 ? (ano - personaagrega.FechaIngreso.Year) : (ano - (personaagrega.FechaIngreso.Year + 1))) < 0 ? 0 : personaagrega.FechaIngreso.Month <= 6 ? (ano - personaagrega.FechaIngreso.Year) : (ano - (personaagrega.FechaIngreso.Year + 1)));
                                    liquidacionpersona.Antiguedad = liquidacionpersona.Antiguedad + personaagrega.AnosExtras + (personaagrega.MesesExtras >= 6 ? 1 : 0);
                                    if (personaagrega.Baja != null)
                                    {
                                        if (personaagrega.Baja < liquidacion.FechaPeriodoFinal)
                                        {
                                            if (personaagrega.Baja <= liquidacion.FechaPeriodoInicio)
                                            {
                                                liquidacionpersona.PorcentajeALiquidar = 0;
                                            }
                                            else
                                            {
                                                liquidacionpersona.PorcentajeALiquidar = Convert.ToDateTime(personaagrega.Baja).Day / Convert.ToDecimal(0.3);
                                            }
                                        }
                                    }
                                    Context.LiquidacionesPersonas.Add(liquidacionpersona);
                                    Context.SaveChanges();
                                }
                            }
                            persona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.NOU == Convert.ToInt32(workSheet.Cells[renglon, 10].Value)).Persona;
                            if (persona == null)
                            {
                                textoerrores = textoerrores + "NOU Inexistente:" + workSheet.Cells[renglon, 10].Value.ToString() + " - Renglon: " + renglon.ToString();
                                errores = errores + 1;
                            }
                        }
                        catch
                        {
                            textoerrores = textoerrores +  "Error en Columna NOU - Renglon: " + renglon.ToString();
                            errores = errores + 1;
                        }
                    }
                    else
                    {
                        try
                        {
                            persona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value)).Persona;
                            if (persona == null)
                            {
                                textoerrores = textoerrores + "DNI Inexistente:" + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString();
                                errores = errores + 1;
                            }
                        }
                        catch
                        {
                            textoerrores = textoerrores + "Error en Columna DNI - Renglon: " + renglon.ToString();
                            errores = errores + 1;
                        }
                    }
                    var concepto = Context.ConceptosHaberes.FirstOrDefault();
                    try
                    {
                        if (workSheet.Cells[renglon, 3].Value == null)
                        {
                            workSheet.Cells[renglon, 3].Value = "";
                        }
                        concepto = Context.ConceptosHaberes.FirstOrDefault(x => (x.NovedadesPersonas == true || usuario.Perfil.NivelEjercito==true || usuario.EsAdministrador==true) && x.Codigo == Convert.ToInt32(workSheet.Cells[renglon, 2].Value) && x.SubCodigo.Trim() == workSheet.Cells[renglon, 3].Value.ToString().Trim());
                        if (concepto == null)
                        {
                            textoerrores = textoerrores + "Concepto Inexistente:" + workSheet.Cells[renglon, 2].Value.ToString() + workSheet.Cells[renglon, 3].Value.ToString() + " - Renglon: " + renglon.ToString();
                            errores = errores + 1;
                        }
                    }
                    catch
                    {
                        textoerrores = textoerrores + "Error en Columna Concepto - Renglon: " + renglon.ToString();
                    }
                        if (concepto!=null && persona!=null)
                    {
                        try
                        {
                            var DesdeOrigen = Convert.ToDateTime(workSheet.Cells[renglon, 6].Value);
                            var HastaOrigen = Convert.ToDateTime(workSheet.Cells[renglon, 7].Value);
                            var Desde = Convert.ToDateTime(workSheet.Cells[renglon, 4].Value);
                            if (Desde < liquidacion.FechaPeriodoInicio)
                            {
                                AddPageAlerts(PageAlertType.Error, "Error en Fecha Desde Menor Al Periodo Actual - Renglon: " + renglon.ToString());
                                return RedirectToAction("Index");
                            }
                            var Hasta = Convert.ToDateTime(workSheet.Cells[renglon, 5].Value);
                            if (Hasta < liquidacion.FechaPeriodoInicio)
                            {
                                AddPageAlerts(PageAlertType.Error, "Error en Fecha Desde Menor Al Periodo Actual - Renglon: " + renglon.ToString());
                                return RedirectToAction("Index");
                            }
                            var existente = Context.PersonasConceptos.Where(x => x.Rechazado == null && x.FechaBaja == null && x.Persona.Id == persona.Id && x.Conceptos.Id == concepto.Id && x.Desde == Desde && x.Hasta == Hasta && x.DesdeOrigen == DesdeOrigen && x.HastaOrigen == HastaOrigen && x.Liquidacion.Id == liquidacion.Id);
                            if (existente.Count() > 0)
                            {
                                textoerrores = textoerrores + "Persona: " + persona.DNI.ToString() + " - " + persona.Apellido + ", " + persona.Nombres + " - Concepto: " + concepto.Codigo.ToString() + concepto.SubCodigo + " - Renglon: " + renglon.ToString() + " Ya Existente!!!";
                                errores = errores + 1;
                            }
                            else
                            {
                                PersonasConceptos conceptonuevo = new PersonasConceptos();
                                conceptonuevo.Liquidacion = liquidacion;
                                conceptonuevo.Persona = persona;
                                conceptonuevo.UsuarioActualizador = _common.TraePersona();
                                conceptonuevo.Conceptos = concepto;
                                conceptonuevo.FechaHoraActualizacion = novedadmasiva;
                                conceptonuevo.Desde = Convert.ToDateTime(workSheet.Cells[renglon, 4].Value);
                                conceptonuevo.Hasta = Convert.ToDateTime(workSheet.Cells[renglon, 5].Value);
                                conceptonuevo.DesdeOrigen = Convert.ToDateTime(workSheet.Cells[renglon, 6].Value);
                                conceptonuevo.HastaOrigen = Convert.ToDateTime(workSheet.Cells[renglon, 7].Value);
                                conceptonuevo.CargaMasiva = novedadmasiva;
                                if (workSheet.Cells[renglon, 8].Value != null)
                                {
                                    conceptonuevo.Observaciones = workSheet.Cells[renglon, 8].Value.ToString();
                                }
                                conceptonuevo.Valor = Convert.ToDecimal(workSheet.Cells[renglon, 9].Value);
                                Context.PersonasConceptos.Add(conceptonuevo);
                                Context.SaveChanges();
                                var evento = new PersonasEventos();
                                evento.Persona = conceptonuevo.Persona;
                                evento.FechaHora = DateTime.Now;
                                evento.Tipo = Context.TiposEventos.Find(1);
                                evento.Liquidacion = conceptonuevo.Liquidacion;
                                evento.Usuario = conceptonuevo.UsuarioActualizador;
                                evento.IP = common.TraeIP(Request);
                                evento.Descripcion = "Agrega Concepto: " + conceptonuevo.Conceptos.Codigo.ToString() + "" + conceptonuevo.Conceptos.SubCodigo + " - " + conceptonuevo.Conceptos.Nombre + " - " + conceptonuevo.Observaciones + " Valor: " + conceptonuevo.Valor.ToString();
                                evento.Usuario = usuario;
                                evento.ConceptoNuevo = conceptonuevo;
                                evento.Autorizable = true;
                                Context.PersonasEventos.Add(evento);
                                Context.SaveChanges();
                                aciertos = aciertos + 1;
                            }
                        }
                        catch
                        {
                            textoerrores = textoerrores + "Error en Columna Fechas - Renglon: " + renglon.ToString();
                        }
                    }
                }
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Success, (iRowCnt - 2).ToString() + " Novedades Masivas Importadas Con Exito!!!! - "+aciertos.ToString()+" Aciertos - "+errores.ToString()+" Errores");
                return RedirectToAction("Index");
            }
        }
        [ValidarPermisos]
        public IActionResult _EditaImporte(Int64 Id)
        {

            var renglon = Context.LiquidacionesRenglones.Find(Id);
            return PartialView(renglon);
        }

        [ValidarPermisos]
        [HttpPost]
        public IActionResult _EditaImporte(LiquidacionesRenglones renglon)
        {
            var d = Context.LiquidacionesRenglones.Find(renglon.Id);
            d.Importe = renglon.Importe;
            Context.LiquidacionesRenglones.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Importe Actualizado Correctamente!!!");
            return RedirectToAction("index");
        }
        public ActionResult _LiquidaPlantilla()
        {
            ImportaExcelDTO importa = new ImportaExcelDTO();
            return PartialView(importa);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _LiquidaPlantilla(ImportaExcelDTO importa, IFormFile excel)
        {
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            var liquidacion = Context.LiquidacionesMensuales.Find(Convert.ToInt32(Request.Cookies["LiqudacionIndividualId"]));
            var memoryStream = new MemoryStream();
            DateTime novedadmasiva = DateTime.Now;
            excel.CopyTo(memoryStream);
            var usuario = _common.TraePersona();
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                int ano = liquidacion.FechaPeriodoInicio.Year;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {

                    var persona = Context.Personas.FirstOrDefault();
                    try
                    {
                        persona = Context.Personas.FirstOrDefault(x => x.NOU == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                        if (persona == null)
                        {
                            persona = Context.Personas.OrderByDescending(x => x.Id).FirstOrDefault(x => x.Categoria.LiquidaHaberes == true && x.NOU != 0 && (x.Baja == null || x.Baja >= liquidacion.FechaPeriodoInicio) && x.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                            if (persona == null)
                            {
                                persona = Context.Personas.OrderByDescending(x => x.Id).FirstOrDefault(x => x.Categoria.LiquidaHaberes == true && x.NOU != 0 && x.DNI == Convert.ToInt32(workSheet.Cells[renglon, 1].Value));
                                if (persona == null)
                                {
                                    AddPageAlerts(PageAlertType.Error, "NOU y DNI Inexistente:" + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                                    return RedirectToAction("Index");
                                }
                            }
                        }
                    }
                    catch
                    {
                        AddPageAlerts(PageAlertType.Error, "Error en Columna DNI - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                    var existente = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Persona.Id == persona.Id && x.Liquidacion.Id == liquidacion.Id);
                    if (existente == null)
                    {
                        AddPageAlerts(PageAlertType.Error, "NOU Inexistente:" + workSheet.Cells[renglon, 1].Value.ToString() + " - Renglon: " + renglon.ToString());
                        return RedirectToAction("Index");
                    }
                    _LiquidaIndividual(Convert.ToInt32(existente.Persona.Id), liquidacion.Id);
                }
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Success, (iRowCnt - 2).ToString() + " Personas Liquidadas Con Exito!!!!");
                return RedirectToAction("Index");
            }
        }
    }
}