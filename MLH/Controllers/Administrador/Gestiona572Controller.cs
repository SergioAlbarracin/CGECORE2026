using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System;
using DAL.Security;
using System.IO;
using System.Collections.Generic;
using static MicPersonas20.common;
using System.Data;
using Microsoft.AspNetCore.Identity;
using OfficeOpenXml;
using System.Net.Http.Headers;

namespace MicPersonas20.Controllers
{
    public class Gestiona572Controller : BaseController
    {
        public Gestiona572Controller(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            if (_common.TraePersona().EsAdministrador==true)
            {
                ViewBag.PermiteGenerar = "True";
            }
            else
            {
                ViewBag.PermiteGenerar = "False";
            }
            ViewBag.Ejercicios = Context.LiquidacionesMensuales.Where(x=>x.FechaBaja==null && x.Tipo.Principal==true).Select(g => new SelectListItem() { Text = g.FechaPeriodoInicio.Year.ToString(), Value = g.FechaPeriodoInicio.Year.ToString() }).Distinct().OrderByDescending(x => x.Value);
            return View();
        }
        [ValidarPermisos]
        public IActionResult PresentacionesDataTable(int Ejercicio)
        {
            var personas = Context.PresentacionesGanancias
                    .Where(x => x.Ejercicio==Ejercicio)
                    .OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres)
                    .Select(x => new PresentacionesDTO { Apellido = x.Persona.Apellido, Grado = x.Persona.Categoria.Abreviatura, Id = x.Id, Nombres = x.Persona.Nombres,Cuil=x.Persona.Cuil.ToString(),Fecha=x.FechaPresentacion,NumeroPresentacion=x.NumeroPresentacion,Tipo="Presentacion 572" })
                .Union(Context.CertificacionesGanancias
                    .Where(x => x.Ejercicio == Ejercicio)
                    .OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres)
                    .Select(x => new PresentacionesDTO { Apellido = x.Persona.Apellido, Grado = x.Persona.Categoria.Abreviatura, Id = x.Id, Nombres = x.Persona.Nombres, Cuil = x.Persona.Cuil.ToString(), Fecha = x.Hasta, NumeroPresentacion = x.Ejercicio, Tipo = "Formulario 1359" }));

            return DataTable(personas);
        }
        [ValidarPermisos]
        public IActionResult _Ver572(int Id)
        {
            var presentacion = Context.PresentacionesGanancias.Find(Id);
            Recibo reporte = new Recibo();
            reporte.ReciboPDF = "data:application/pdf;base64," + Convert.ToBase64String(presentacion.PDF);
            return PartialView(reporte);
        }
        [ValidarPermisos]
        public ActionResult _Importa1359(int Id)
        {
            var certificado = Context.CertificacionesGanancias.Find(Id);
            return PartialView(certificado);
        }
        [HttpPost]
        [ValidarPermisos]
        public ActionResult _Importa1359(CertificacionesGanancias certificado,IFormFile ArchivoF1359)
        {
            var certnuevo = Context.CertificacionesGanancias.Find(certificado.Id);
            certnuevo.Binario = common.CargaDocumento(ArchivoF1359);
            Context.CertificacionesGanancias.Update(certnuevo);
            Context.SaveChanges();
            return RedirectToAction("Index");
        }

        [ValidarPermisos]
        public ActionResult _Importa572()
        {
            return PartialView();
        }
        
        [HttpPost]
        [ValidarPermisos]
        public ActionResult _Importa572(IFormFile ArchivoPDF, IFormFile ArchivoXML)
        {
            var arranca = DateTime.Now;
            int cantidadpdf = 0;
            int cantidadxml = 0;
            if (ArchivoXML != null)
            {
                var memoryStream = new MemoryStream();
                ArchivoXML.CopyTo(memoryStream);
                List<InMemoryFile> listaxml = ReadZipArchive(memoryStream.ToArray());
                foreach(var archivo in listaxml)
                {
                    string[] nombre = archivo.FileName.Split("_");
                    int numeropresentacion = Convert.ToInt32(nombre[3].Split(".")[0]);
                    var presentacion = Context.PresentacionesGanancias.FirstOrDefault(x => x.Ejercicio == Convert.ToInt32(nombre[1]) && x.Persona.Cuil == nombre[0] && x.NumeroPresentacion == numeropresentacion);
                    if (presentacion==null)
                    {
                        var persona = Context.Personas.FirstOrDefault(x => x.Cuil == nombre[0]);
                        if (persona!=null)
                        {
                            StringReader documentoxml = new StringReader(System.Text.Encoding.UTF8.GetString(archivo.Content));
                            System.Data.DataSet dsxml = new System.Data.DataSet();
                            dsxml.ReadXml(documentoxml,System.Data.XmlReadMode.Auto);
                            PresentacionesGanancias cabecera = new PresentacionesGanancias();
                            cabecera.Ejercicio = Convert.ToInt32(nombre[1]);
                            cabecera.FechaSubida = DateTime.Now;
                            cabecera.NumeroPresentacion =  Convert.ToInt32(dsxml.Tables["presentacion"].Rows[0]["nroPresentacion"]);
                            cabecera.Persona = persona;
                            cabecera.FechaPresentacion = Convert.ToDateTime(dsxml.Tables["presentacion"].Rows[0]["fechaPresentacion"]);
                            if (dsxml.Tables.Contains("datoAdicional"))
                            {
                                cabecera.MesesPatagonica = CargaDatosAdicionales(dsxml, cabecera);
                            }
                            Context.PresentacionesGanancias.Add(cabecera);
                            cantidadxml = cantidadxml + 1;
                            if (dsxml.Tables.Contains("empEnt")) 
                            {
                                Context.PresentacionesGananciasEmpleadores.AddRange(CargaEmpleadores(dsxml,cabecera));   
                            }
                            if (dsxml.Tables.Contains("agenteRetencion"))
                            {
                                Context.PresentacionesGananciasEmpleadores.AddRange(CargaAgenteRetencion(dsxml, cabecera));
                            }
                            if (dsxml.Tables.Contains("cargaFamilia"))
                            {
                                Context.PresentacionesGananciasFamiliares.AddRange(CargaFamilia(dsxml, cabecera));
                            }
                            if (dsxml.Tables.Contains("deduccion"))
                            {
                                Context.PresentacionesGananciasDeducciones.AddRange(CargaDeducciones(dsxml, cabecera));
                            }
                            if (dsxml.Tables.Contains("retPerPagos"))
                            {
                                Context.PresentacionesGananciasDeducciones.AddRange(CargaRetenciones(dsxml, cabecera));
                            }
                        }
                    }
                }
                Context.SaveChanges();
            }
            if (ArchivoPDF != null)
            {
                var memoryStream = new MemoryStream();
                ArchivoPDF.CopyTo(memoryStream);
                List<InMemoryFile> listapdf = ReadZipArchiveBinary(memoryStream.ToArray());
                foreach (var archivo in listapdf)
                {
                    string[] nombre = archivo.FileName.Split("_");
                    int numeropresentacion = Convert.ToInt32(nombre[3].Split(".")[0]);
                    var presentacion = Context.PresentacionesGanancias.FirstOrDefault(x => x.Ejercicio == Convert.ToInt32(nombre[1]) && x.Persona.Cuil == nombre[0] && x.NumeroPresentacion == numeropresentacion);
                    if (presentacion != null && presentacion.PDF==null)
                    {
                        presentacion.PDF = archivo.Content.ToArray();
                        Context.PresentacionesGanancias.Update(presentacion);
                        cantidadpdf = cantidadpdf + 1;
                    }
                }
                Context.SaveChanges();
            }
            var TiempoLiquidacion = Convert.ToInt32((DateTime.Now - arranca).TotalMinutes);
            AddPageAlerts(PageAlertType.Success, cantidadxml.ToString()+" XML y "+cantidadpdf.ToString()+ " Subidos Correctamente en "+TiempoLiquidacion.ToString()+" Minutos!!!");
            return RedirectToAction("Index");
        }
        private List<PresentacionesGananciasEmpleadores> CargaEmpleadores(DataSet dsxml, PresentacionesGanancias cabecera)
        {
            List<PresentacionesGananciasEmpleadores> lista = new List<PresentacionesGananciasEmpleadores>();
            if (dsxml.Tables.Contains("ingresosAportes") && dsxml.Tables.Contains("ingAp"))
            {
                DataTable dting = dsxml.Tables["ingresosAportes"];
                DataTable dtapo = dsxml.Tables["ingAp"];
                DataTable dtemp = dsxml.Tables["empEnt"];
                foreach (DataRow dremp in dtemp.Rows)
                {
                    int emp_ent_id = 0;
                    if (dtemp.Columns.Contains("empent_id"))
                    {
                        emp_ent_id = Convert.ToInt32(dremp["empent_id"]);
                    }
                    int ingresos_aportes_id = 0;
                    foreach (DataRow dring in dting.Rows)
                    {
                        if (Convert.ToInt32(dring["empent_id"]) == emp_ent_id)
                        {
                            ingresos_aportes_id = Convert.ToInt32(dring["ingresosaportes_id"]);
                        }
                    }
                    foreach (DataRow drapo in dtapo.Rows)
                    {
                        if (Convert.ToInt32(drapo["ingresosaportes_id"]) == ingresos_aportes_id)
                        {
                            var renglon = new PresentacionesGananciasEmpleadores();
                            renglon.Cabecera = cabecera;
                            renglon.CUIT = Convert.ToInt64(dremp["cuit"]);
                            renglon.Denominacion = dremp["denominacion"].ToString();
                            renglon.AgenteRetencion = false;
                            renglon.Mes = Convert.ToInt32(drapo["mes"]);
                            renglon.ObraSocial = Convert.ToDecimal(drapo["obrasoc"]);
                            try
                            {
                                renglon.SeguridadSocial = Convert.ToDecimal(drapo["segsocCajas"]) + Convert.ToDecimal(drapo["segSocANSES"]);
                            }
                            catch
                            {
                            }
                            try
                            {
                                renglon.SeguridadSocial = Convert.ToDecimal(drapo["segSoc"]);
                            }
                            catch
                            {
                            }
                            try
                            {
                                renglon.Ajuste = Convert.ToDecimal(drapo["ajusteRemGravadas"]);
                            }
                            catch
                            {
                            }
                            
                            renglon.Sindicato = Convert.ToDecimal(drapo["sind"]);
                            renglon.GananciaBruta = Convert.ToDecimal(drapo["ganbrut"]);
                            renglon.RetencionesGanancias = Convert.ToDecimal(drapo["retgan"]);
                            renglon.SAC = Convert.ToDecimal(drapo["sac"]);
                            renglon.RetribucionesNoHabituales = Convert.ToDecimal(drapo["retribNoHab"]);
                            lista.Add(renglon);
                        }
                    }
                }
            }
            else
            {
                DataTable dtemp = dsxml.Tables["empEnt"];
                foreach (DataRow dremp in dtemp.Rows)
                {
                    var renglon = new PresentacionesGananciasEmpleadores();
                    renglon.Cabecera = cabecera;
                    renglon.CUIT = Convert.ToInt64(dremp["cuit"]);
                    renglon.Denominacion = dremp["denominacion"].ToString();
                    renglon.AgenteRetencion = false;
                    renglon.Mes = 0;
                    lista.Add(renglon);
                }
            }
            return lista;
        }
        private List<PresentacionesGananciasEmpleadores> CargaAgenteRetencion(DataSet dsxml, PresentacionesGanancias cabecera)
        {
            DataTable dtagr = dsxml.Tables["agenteRetencion"];
            List<PresentacionesGananciasEmpleadores> lista = new List<PresentacionesGananciasEmpleadores>();
            foreach (DataRow dragr in dtagr.Rows)
            {
                var renglon = new PresentacionesGananciasEmpleadores();
                renglon.Cabecera = cabecera;
                renglon.CUIT = Convert.ToInt64(dragr["cuit"]);
                renglon.Denominacion = dragr["denominacion"].ToString();
                renglon.AgenteRetencion = true;
                lista.Add(renglon);
            }
            return lista;
        }
        private List<PresentacionesGananciasFamiliares> CargaFamilia(DataSet dsxml, PresentacionesGanancias cabecera)
        {
            DataTable dtfam = dsxml.Tables["cargaFamilia"];
            List<PresentacionesGananciasFamiliares> lista = new List<PresentacionesGananciasFamiliares>();
            foreach (DataRow drfam in dtfam.Rows)
            {
                var renglon = new PresentacionesGananciasFamiliares();
                renglon.Cabecera = cabecera;
                renglon.Apellido = drfam["apellido"].ToString();
                renglon.FechaNacimiento = Convert.ToDateTime(drfam["fechanac"]);
                renglon.MesFinal= Convert.ToInt32(drfam["meshasta"]);
                renglon.MesInicio = Convert.ToInt32(drfam["mesdesde"]);
                renglon.Nombres = drfam["nombre"].ToString();
                renglon.NumeroDocumento = Convert.ToInt64(drfam["nrodoc"]);
                renglon.Parentescos = Context.ParentescosAFIP.FirstOrDefault(x=>x.CodigoAFIP==Convert.ToInt32(drfam["parentesco"]));
                renglon.Porcentaje= Convert.ToInt32(drfam["porcentajeDeduccion"]);
                renglon.TipoDocumento = Context.TiposDocumentoAFIP.FirstOrDefault(x => x.CodigoAFIP == Convert.ToInt32(drfam["tipodoc"]));
                lista.Add(renglon);
            }
            return lista;
        }



        private List<PresentacionesGananciasDeducciones> CargaDeducciones(DataSet dsxml, PresentacionesGanancias cabecera)
        {
            DataTable dtded = dsxml.Tables["deduccion"];
            List<PresentacionesGananciasDeducciones> lista = new List<PresentacionesGananciasDeducciones>();
            foreach (DataRow drded in dtded.Rows)
            {
                bool conrenglones = false;
                int mesnovedad = 0;
                if (dsxml.Tables.Contains("periodo") && dsxml.Tables.Contains("periodos"))
                {
                    DataTable dtper = dsxml.Tables["periodo"];
                    DataTable dtprs = dsxml.Tables["periodos"];
                    int deduccioniddeduccion = Convert.ToInt32(drded["deduccion_id"]);
                    if (dsxml.Tables.Contains("detalles") && dsxml.Tables.Contains("detalle"))
                    {
                        DataTable dtdet = dsxml.Tables["detalles"];
                        if (dtdet.Columns.Contains("deduccion_id"))
                        {
                            foreach(DataRow drdet in dtdet.Rows)
                            {
                                if (drdet["deduccion_id"] != DBNull.Value)
                                {
                                    int deducciondetalle = Convert.ToInt32(drdet["deduccion_id"]);
                                    if (deducciondetalle == deduccioniddeduccion)
                                    {
                                        DataTable dtder = dsxml.Tables["detalle"];
                                        foreach(DataRow drder in dtder.Rows)
                                        {
                                            int drderid = Convert.ToInt32( drder["detalles_id"]);
                                            int drdetid = Convert.ToInt32(drdet["detalles_id"]);
                                            string nombre = drder["nombre"].ToString().Trim();
                                            if (drderid == drdetid && nombre=="mes")
                                            {
                                                mesnovedad = Convert.ToInt32(drder["valor"]);         
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    //try
                    //{
                        int deduccion_id = -1;
                        int periodo_id = -1;
                        foreach (DataRow drprs in dtprs.Rows)
                        {
                            if (dtprs.Columns.Contains("deduccion_id"))
                            {
                            int deduccionidperiodo = 0;
                                if (drprs["deduccion_id"] != DBNull.Value)
                                {
                                    deduccionidperiodo = Convert.ToInt32(drprs["deduccion_id"]);
                                    deduccion_id = Convert.ToInt32(drprs["deduccion_id"]);
                                    deduccion_id = Convert.ToInt32(drprs["periodos_id"]);
                                    periodo_id = Convert.ToInt32(drprs["periodos_id"]);
                                    foreach (DataRow drper in dtper.Rows)
                                    {
                                        if (Convert.ToInt32(drper["periodos_id"]) == periodo_id && deduccion_id == Convert.ToInt32(drded["deduccion_id"]) )
                                        {
                                            conrenglones = true;
                                            var renglon = new PresentacionesGananciasDeducciones();
                                            renglon.Cabecera = cabecera;
                                            renglon.Concepto = Context.ConceptosDeducciones.FirstOrDefault(x => x.CodigoAFIP == Convert.ToInt32(drded["tipo"]));
                                            renglon.NumeroDocumento = drded["nrodoc"].ToString();
                                            if (dtded.Columns.Contains("denominacion") == true)
                                            {
                                                renglon.Denominacion = drded["denominacion"].ToString();
                                            }
                                            renglon.Descripcion = drded["descbasica"].ToString();
                                            renglon.MesInicio = Convert.ToInt32(drper["mesdesde"]);
                                            renglon.MesFinal = Convert.ToInt32(drper["meshasta"]);
                                            if (renglon.MesInicio == 0 && mesnovedad > 0)
                                            {
                                                renglon.MesInicio = mesnovedad;
                                                renglon.MesFinal = mesnovedad;
                                            }
                                            if (renglon.Concepto.Id==13)
                                            {
                                                renglon.Importe = Convert.ToDecimal(drded["montoTotal"]);
                                            }
                                            else
                                            {
                                                renglon.Importe = Convert.ToDecimal(drper["montoMensual"]);
                                            }
                                            lista.Add(renglon);
                                        }
                                    }
                                }
                            }
                        }
                //    }
                //    catch {
                //    mesnovedad = 0;
                //}
            }
                if (conrenglones == false)
                {
                    int deduccioniddeduccion = Convert.ToInt32(drded["deduccion_id"]);
                    if (dsxml.Tables.Contains("detalles") && dsxml.Tables.Contains("detalle"))
                    {
                        DataTable dtdet = dsxml.Tables["detalles"];
                        if (dtdet.Columns.Contains("deduccion_id"))
                        {
                            foreach (DataRow drdet in dtdet.Rows)
                            {
                                if (drdet["deduccion_id"] != DBNull.Value)
                                {
                                    int deducciondetalle = Convert.ToInt32(drdet["deduccion_id"]);
                                    if (deducciondetalle == deduccioniddeduccion)
                                    {
                                        DataTable dtder = dsxml.Tables["detalle"];
                                        foreach (DataRow drder in dtder.Rows)
                                        {
                                            if (drdet["detalles_id"] == drder["detalles_id"] && drder["nombre"] == "mes")
                                            {
                                                mesnovedad = Convert.ToInt32(drder["valor"]);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    var renglon = new PresentacionesGananciasDeducciones();
                    renglon.Cabecera = cabecera;
                    renglon.Concepto = Context.ConceptosDeducciones.FirstOrDefault(x => x.CodigoAFIP == Convert.ToInt32(drded["tipo"]));
                    if (dtded.Columns.Contains("nrodoc")==true)
                    {
                        renglon.NumeroDocumento = drded["nrodoc"].ToString();
                    }
                    if (dtded.Columns.Contains("denominacion") == true)
                    {
                        renglon.Denominacion = drded["denominacion"].ToString();
                    }
                    if (dtded.Columns.Contains("descbasica") == true)
                    {
                        renglon.Descripcion = drded["descbasica"].ToString();
                    }
                    renglon.MesInicio =mesnovedad;
                    renglon.MesFinal = mesnovedad;
                    renglon.Importe = Convert.ToDecimal(drded["montototal"]);
                    lista.Add(renglon);
                }
            }
            return lista;
        }
        private List<PresentacionesGananciasDeducciones> CargaRetenciones(DataSet dsxml, PresentacionesGanancias cabecera)
        {
            DataTable dtded = dsxml.Tables["retPerPago"];
            List<PresentacionesGananciasDeducciones> lista = new List<PresentacionesGananciasDeducciones>();
            foreach (DataRow drded in dtded.Rows)
            {
                bool conrenglones = false;
                if (dsxml.Tables.Contains("periodo") && dsxml.Tables.Contains("periodos"))
                {
                    DataTable dtper = dsxml.Tables["periodo"];
                    DataTable dtprs = dsxml.Tables["periodos"];
                    int deduccion_id = -1;
                    foreach (DataRow drprs in dtprs.Rows)
                    {
                        if (dtprs.Columns.Contains("retperpago_id"))
                        {
                            if (drprs["retperpago_id"] == drded["retperpagos_id"])
                            {
                                deduccion_id = Convert.ToInt32(drprs["retperpago_id"]);
                            }
                        }
                    }
                    if (deduccion_id >= 0)
                    {
                        foreach (DataRow drper in dtper.Rows)
                        {
                            if (Convert.ToInt32(drper["retperpago_id"]) == deduccion_id)
                            {
                                conrenglones = true;
                                var renglon = new PresentacionesGananciasDeducciones();
                                renglon.Cabecera = cabecera;
                                renglon.Concepto = Context.ConceptosDeducciones.FirstOrDefault(x => x.CodigoAFIP == Convert.ToInt32(drded["tipo"]));
                                renglon.NumeroDocumento = drded["nrodoc"].ToString();
                                renglon.Denominacion = drded["denominacion"].ToString();
                                renglon.Descripcion = drded["descbasica"].ToString();
                                renglon.MesInicio = Convert.ToInt32(drper["mesdesde"]);
                                renglon.MesFinal = Convert.ToInt32(drper["meshasta"]);
                                renglon.Importe = Convert.ToDecimal(drper["montomensual"]);
                                lista.Add(renglon);
                            }
                        }
                    }
                }
                if (conrenglones == false)
                {
                    var renglon = new PresentacionesGananciasDeducciones();
                    renglon.Cabecera = cabecera;
                    renglon.Concepto = Context.ConceptosDeducciones.FirstOrDefault(x => x.CodigoAFIP == Convert.ToInt32(drded["tipo"]));
                    if (dsxml.Tables["retPerPago"].Columns.Contains("nrodoc"))
                    {
                        renglon.NumeroDocumento = drded["nrodoc"].ToString();
                    }
                    if (dsxml.Tables["retPerPago"].Columns.Contains("denominacion"))
                    {
                        renglon.Denominacion = drded["denominacion"].ToString();
                    }
                    renglon.Descripcion = drded["descbasica"].ToString();
                    renglon.MesInicio = 0;
                    renglon.MesFinal = 0;
                    renglon.Importe = Convert.ToDecimal(drded["montototal"]);
                    lista.Add(renglon);
                }
            }
            return lista;
        }
        private int CargaDatosAdicionales(DataSet dsxml, PresentacionesGanancias cabecera)
        {
            DataTable dtadi = dsxml.Tables["datoAdicional"];
            int mesespatagonica = 0;
            foreach (DataRow dradi in dtadi.Rows)
            {
                if (dradi["nombre"].ToString()== "jubPensRegPatagonica" || dradi["nombre"].ToString() == "trabRegPatagonica")
                {
                    if (dradi["valor"].ToString()=="S")
                    {
                        mesespatagonica = mesespatagonica + (1 + (Convert.ToInt32(dradi["mesHasta"]) - Convert.ToInt32(dradi["mesDesde"])));
                    }
                }
            }
            return mesespatagonica;
        }
        [ValidarPermisos]
        public IActionResult _Ver1357(int Id)
        {
            var certificado = Context.CertificacionesGanancias.Find(Id);
            var formulario = new Formulario();
            if (certificado.Fechabaja!=null)
            {
                return PartialView(formulario);
            }
            var certificadoid = certificado.Id;
            string parametros = "&id=" + certificado.Id.ToString();
            if (certificado.Ejercicio<2023)
            {
                formulario.FormularioPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("hab_formulario_ganancias_2020", parametros, "PDF", Context));
            }
            else if (certificado.Ejercicio<2024)
            {
                formulario.FormularioPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("formulario13572023", parametros, "PDF", Context));
            }
            else 
            {
                if (certificado.Binario==null)
                {
                    formulario.FormularioPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("Formulario13592024", parametros, "PDF", Context));
                }
                else
                {
                    formulario.FormularioPDF = "data:application/pdf;base64," + Convert.ToBase64String(certificado.Binario);
                }
            }
            return PartialView(formulario);
        }
        [ValidarPermisos]
        public IActionResult _Excel1357(int Id)
        {
            var presentacion = Context.PresentacionesGanancias.Find(Id);
            var certificadoid = Context.CertificacionesGanancias.FirstOrDefault(x => x.Ejercicio == presentacion.Ejercicio && x.Persona.Id == presentacion.Persona.Id);
            string parametros = "&id=" + certificadoid.Id.ToString();
            var formulario = new Formulario();
            return File(common.Reporting("hab_formulario_ganancias_2020", parametros, "PDF", Context), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", presentacion.Persona.Apellido+"1357_"+presentacion.Ejercicio.ToString()+".xlsx");
        }
        [ValidarPermisos]
        public IActionResult _Genera1357(int Ejercicio)
        {
            AFIPService servicio = new AFIPService(Context);
            Formulario1357DTO formulario = new Formulario1357DTO();
            formulario.Ejercicio=Ejercicio;
            formulario.DNI = 17432795;
            formulario.anual = true;
            formulario= servicio.GenerarF137Anual(formulario);
            return PartialView(formulario);
        }
        [ValidarPermisos]
        public ActionResult _ImportaDesdeExcel()
        {
            ImportaExcelDTO importa = new ImportaExcelDTO();
            return PartialView(importa);
        }
        [ValidarPermisos]
        [HttpPost]
        public ActionResult _ImportaDesdeExcel(IFormFile excel,int Ejercicio)
        {
            var memoryStream = new MemoryStream();
            DateTime novedadmasiva = DateTime.Now;
            excel.CopyTo(memoryStream);
            var usuario = _common.TraePersona();
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                int iRowCnt = workSheet.Dimension.End.Row;
                for (int renglon = 2; renglon <= iRowCnt; renglon++)
                {
                    var persona = Context.Personas.FirstOrDefault(x => x.Cuil == workSheet.Cells[renglon, 3].Value.ToString());
                    if (persona!=null)
                    {
                        var nuevo = new CertificacionesGanancias();
                        nuevo.Adescontar = 0;
                        nuevo.Alicuota = Convert.ToDecimal(workSheet.Cells[renglon, 48].Value.ToString().Replace("%",""));
                        nuevo.Alquileres = Convert.ToDecimal(workSheet.Cells[renglon, 33].Value);
                        nuevo.APagar = 0;
                        nuevo.Aportes = Convert.ToDecimal(workSheet.Cells[renglon, 14].Value);
                        nuevo.AportesOtrosEmpleos= Convert.ToDecimal(workSheet.Cells[renglon, 17].Value);
                        nuevo.AReintegrar = 0;
                        nuevo.DeduccionAnexo4 = Convert.ToDecimal(workSheet.Cells[renglon, 42].Value);
                        nuevo.DeduccionEspecial= Convert.ToDecimal(workSheet.Cells[renglon, 40].Value);
                        nuevo.DeduccionEspecifica = 0;
                        nuevo.DeduccionIncrementada= Convert.ToDecimal(workSheet.Cells[renglon, 41].Value);
                        nuevo.Descripcion = "Ejercicio "+(DateTime.Now.Year-1).ToString();
                        nuevo.Desde = Convert.ToDateTime((DateTime.Now.Year - 1).ToString() + "-01-01");
                        nuevo.Donaciones= Convert.ToDecimal(workSheet.Cells[renglon, 26].Value);
                        nuevo.Ejercicio = DateTime.Now.Year - 1;
                        nuevo.Esposa= Convert.ToDecimal(workSheet.Cells[renglon, 44].Value);
                        nuevo.GananciaNeta= Convert.ToDecimal(workSheet.Cells[renglon, 39].Value);
                        nuevo.GananciaNetaSobreExcedente= Convert.ToDecimal(workSheet.Cells[renglon, 47].Value);
                        nuevo.GananciaNetaSujetaImpuesto= Convert.ToDecimal(workSheet.Cells[renglon, 47].Value);
                        nuevo.GananciaNoImponible= Convert.ToDecimal(workSheet.Cells[renglon, 39].Value);
                        nuevo.GastosEducacion = Convert.ToDecimal(workSheet.Cells[renglon, 36].Value);
                        nuevo.GastosSepelio= Convert.ToDecimal(workSheet.Cells[renglon, 24].Value);
                        nuevo.Haberes= Convert.ToDecimal(workSheet.Cells[renglon, 4].Value);
                        nuevo.Hasta= Convert.ToDateTime((DateTime.Now.Year - 1).ToString() + "-12-31");
                        nuevo.Hijos= Convert.ToDecimal(workSheet.Cells[renglon, 45].Value);
                        nuevo.HonorariosMedicos= Convert.ToDecimal(workSheet.Cells[renglon, 28].Value);
                        nuevo.ImpuestoDeterminado= Convert.ToDecimal(workSheet.Cells[renglon, 50].Value);
                        nuevo.ImpuestoRetenido= Convert.ToDecimal(workSheet.Cells[renglon, 51].Value);
                        nuevo.Indumentaria= Convert.ToDecimal(workSheet.Cells[renglon, 34].Value);
                        nuevo.Intereses= Convert.ToDecimal(workSheet.Cells[renglon, 29].Value);
                        nuevo.LegajoId = Convert.ToInt32( persona.LegajoId);
                        nuevo.LiquidacionId = 0;
                        nuevo.MedicinaPrepaga= Convert.ToDecimal(workSheet.Cells[renglon, 20].Value);
                        nuevo.ObraSocial= Convert.ToDecimal(workSheet.Cells[renglon, 15].Value);
                        nuevo.ObraSocialOtrosEmpleos= Convert.ToDecimal(workSheet.Cells[renglon, 18].Value);
                        nuevo.OtrasDeducciones= Convert.ToDecimal(workSheet.Cells[renglon, 37].Value);
                        nuevo.OtroEmpleadorCUIT = "";
                        nuevo.OtroEmpleadorRazonSocial = "";
                        nuevo.Pagado= Convert.ToDecimal(workSheet.Cells[renglon, 51].Value);
                        nuevo.PagoACuenta= Convert.ToDecimal(workSheet.Cells[renglon, 52].Value);
                        nuevo.Persona = persona;
                        nuevo.ProrrateoSAC= Convert.ToDecimal(workSheet.Cells[renglon, 6].Value);
                        nuevo.Reintegrado= 0;
                        nuevo.RemuneracionComputable= Convert.ToDecimal(workSheet.Cells[renglon, 13].Value);
                        nuevo.RemuneracionesOtrosEmpleos= Convert.ToDecimal(workSheet.Cells[renglon, 12].Value);
                        nuevo.RetencionesOtrosEmpleos= Convert.ToDecimal(workSheet.Cells[renglon, 27].Value);
                        nuevo.RetribucionesNoHabituales= Convert.ToDecimal(workSheet.Cells[renglon, 5].Value);
                        nuevo.SAC1= Convert.ToDecimal(workSheet.Cells[renglon, 7].Value);
                        nuevo.SAC2= Convert.ToDecimal(workSheet.Cells[renglon, 8].Value);
                        nuevo.Seguros= Convert.ToDecimal(workSheet.Cells[renglon, 21].Value);
                        nuevo.SegurosMixtos= Convert.ToDecimal(workSheet.Cells[renglon, 22].Value);
                        nuevo.SegurosRetiroPrivado= Convert.ToDecimal(workSheet.Cells[renglon, 23].Value); 
                        nuevo.ServicioDomestico= Convert.ToDecimal(workSheet.Cells[renglon, 31].Value);
                        nuevo.Sindicato= Convert.ToDecimal(workSheet.Cells[renglon, 16].Value);
                        nuevo.SindicatoOtrosEmpleos= Convert.ToDecimal(workSheet.Cells[renglon, 19].Value);
                        nuevo.Subtotal= Convert.ToDecimal(workSheet.Cells[renglon, 38].Value);
                        nuevo.TotalDeducciones= Convert.ToDecimal(workSheet.Cells[renglon, 38].Value);
                        nuevo.TotalDeduccionesEspeciales= Convert.ToDecimal(workSheet.Cells[renglon, 46].Value);
                        nuevo.ValorEscala= Convert.ToDecimal(workSheet.Cells[renglon, 48].Value.ToString().Replace("%", ""));
                        nuevo.Viaticos= Convert.ToDecimal(workSheet.Cells[renglon, 35].Value);
                        nuevo.Id = 0;
                        var anterior = Context.CertificacionesGanancias.FirstOrDefault(x => x.Ejercicio == nuevo.Ejercicio && x.Persona.Cuil == persona.Cuil);
                        if (anterior!=null)
                        {
                            Context.CertificacionesGanancias.Remove(anterior);
                        }
                        Context.CertificacionesGanancias.Add(nuevo);
                    }
                }
                Context.SaveChanges();
                AddPageAlerts(PageAlertType.Success, (iRowCnt - 2).ToString() + " Certificados Importados Con Exito!!!!");
                return RedirectToAction("Index");
            }
        }
    }
}