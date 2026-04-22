using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class EnviaSHCController : BaseController
    {
        public EnviaSHCController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult EnviaSHCDataTable()
        {
            var entidades = Context.LiquidacionesMensuales.OrderByDescending(x => x.FechaAperturaSubida).Select(x => new LiquidacionesDTO { FechaAperturaSubida = x.FechaAperturaSubida, FechaCierreSubida = x.FechaCierreSubida, Id = x.Id, LiquidacionId = x.LiquidacionId, Nombre = x.Nombre });
            return DataTable(entidades);
        }
        [ValidarPermisos]
        public IActionResult _ReporteResumen(int Id)
        {
            @ViewBag.Id = Id;
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _Documento(int Id)
        {
            string parametros = "&id=" + Id.ToString();
            return new FileContentResult(common.Reporting("SolicitudDescuentosResumen", parametros, "PDF", Context), "application/pdf");
        }
        [ValidarPermisos]
        public IActionResult _SubeDescuentos(int Id)
        {

            string carpeta = "c:/disco_d/transcge/Haberes/DESCWEB/";
            var entidades = Context.DescuentosMensuales.Where(x => x.Liquidacion.Id == Id && x.FechaHoraAprobacion != null);
            var liquidacion = Context.LiquidacionesMensuales.Find(Id);
            string periodo = liquidacion.FechaCierreSubida.ToString("MMyy");
            string fecha = liquidacion.FechaAperturaSubida.AddMonths(1).ToString("yyyy-MM-dd");
            int cantidadentidades = 0;
            int cantidadregistros = 0;
            decimal importetotal = 0;
            var estado = Context.EstadosPrestamos.Find(8);
            foreach (var entidad in entidades.OrderBy(x => x.Entidad.CodigoCGE))
            {
                string separador = "_";
                var registro = entidad.Renglones.FirstOrDefault(x => x.Error == null);
                if (registro != null)
                {
                    int concepto = registro.ConceptoDescuento.Codigo;
                    if (concepto > 999)
                    {
                        separador = "";
                    }
                    string archivo = carpeta + "d" + concepto.ToString() + ".dbf";
                    string archivoorigen = "d" + concepto.ToString() + ".dbf";
                    string archivodestino = carpeta + periodo + separador + concepto.ToString() + ".dbf";
                    if (!System.IO.File.Exists(archivodestino))
                    {
                        if (System.IO.File.Exists(archivo))
                        {
                            System.IO.File.Delete(archivo);
                        }
                        System.IO.File.Copy("c:/planillas_excel/origen_gescon.dbf", archivo);
                        var coneccion = common.abreodbc(carpeta);
                        foreach (var renglon in entidad.Renglones.Where(x => x.Error == null && x.Prestamo != null && x.Prestamo.Persona!= null))
                        {
                            System.Int32 nou = renglon.Prestamo.Persona.NOU;
                            if (renglon.Prestamo.Persona.Baja != null || renglon.Prestamo.Persona.FechaAltaProvisoria != null || renglon.Prestamo.Persona.NOU == 0)
                            {
                                var personanobaja = Context.Personas.Where(x => x.DNI == renglon.Prestamo.Persona.DNI && x.Baja == null && x.NOU > 0 && x.FechaAltaProvisoria == null).OrderByDescending(x => x.NOU).FirstOrDefault();
                                if (personanobaja != null)
                                {
                                    nou = personanobaja.NOU;
                                }
                            }
                            bool resultado = common.ejecutaodbc("INSERT INTO " + archivoorigen + " (NOU,SUBCOD,CUOTA,CONVENIO,FEC_FIN,IMP_TOTAL,SALDO,id) VALUES (0" + nou.ToString() + ",'" + renglon.ConceptoDescuento.SubCodigo + "'," + renglon.ImporteCuota.ToString() + ",0" + (renglon.Prestamo.NumeroConvenioEntidad == null ? "" : renglon.Prestamo.NumeroConvenioEntidad.ToString()) + ",'" + fecha + "',0" + renglon.Prestamo.MontoAprobado.ToString() + ",0" + renglon.Prestamo.Saldo.ToString() + "," + renglon.Id.ToString() + ")", coneccion, null, null);
                            if (renglon.Prestamo.EstadoActual.Id != 8)
                            {
                                var prestamo = renglon.Prestamo;
                                prestamo.EstadoActual = estado;
                                Context.Prestamos.Update(prestamo);
                            }
                        }
                        common.cierraodbc(coneccion);
                        System.IO.File.Copy(archivo, archivodestino);
                        System.IO.File.Delete(archivo);
                    }
                    cantidadentidades += 1;
                    cantidadregistros += entidad.Renglones.Count(x => x.Error == null);
                    importetotal += entidad.Renglones.Sum(x => x.ImporteCuota);
                }
            }
            ViewBag.CantidadEntidades = cantidadentidades.ToString();
            ViewBag.CantidadRegistros = cantidadregistros.ToString();
            ViewBag.ImporteTotal = importetotal.ToString();
            Context.SaveChanges();
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _SubeAltas(int Id)
        {

            string carpeta = "c:/disco_d/transcge/Haberes/ALTAS/";
            var altas = Context.Personas.Where(x =>  (x.FechaAltaProvisoria != null || x.FechaProvisoriaIntermedia != null) && (x.LiquidacionAlta == null || x.LiquidacionAlta.Id==Id) && x.Baja == null && x.Categoria != null);
            var liquidacion = Context.LiquidacionesMensuales.Find(Id);
            string periodo = liquidacion.FechaCierreSubida.ToString("MMyy");
            string fecha = liquidacion.FechaAperturaSubida.AddMonths(1).ToString("yyyy-MM-dd");
            int cantidadentidades = 0;
            int cantidadregistros = 0;
            decimal importetotal = 0;
            var estado = Context.EstadosPrestamos.Find(8);
            string archivo = carpeta + "altas.dbf";
            if (System.IO.File.Exists(archivo))
            {
                System.IO.File.Delete(archivo);
            }
            System.IO.File.Copy("c:/planillas_excel/altas.dbf", archivo);
            var coneccion = common.abreodbc(carpeta);
            foreach (var alta in altas)
            {
                if (alta.Cuil == null)
                {
                    alta.Cuil = "0";
                }
                if (alta.Cuil == null)
                {
                    AddPageAlerts(PageAlertType.Error, alta.Apellido + ", " + alta.Nombres + " DNI: " + alta.DNI.ToString() + " Sin Cuil");
                    return RedirectToAction("index");
                }
                if (alta.Sexo == null)
                {
                    AddPageAlerts(PageAlertType.Error, alta.Apellido + ", " + alta.Nombres + " DNI: " + alta.DNI.ToString() + " Sin Sexo");
                    return RedirectToAction("index");
                }
                if (alta.Unidad == null)
                {
                    AddPageAlerts(PageAlertType.Error, alta.Apellido + ", " + alta.Nombres + " DNI: " + alta.DNI.ToString() + " Sin Unidad");
                    return RedirectToAction("index");
                }
                if (alta.Categoria == null)
                {
                    AddPageAlerts(PageAlertType.Error, alta.Apellido + ", " + alta.Nombres + " DNI: " + alta.DNI.ToString() + " Sin Categoria");
                    return RedirectToAction("index");
                }
                if (alta.NOU == 0)
                {
                    alta.NOU = Context.Personas.Max(x => x.NOU) + 1;
                }
                DateTime fechacarga = Convert.ToDateTime(alta.FechaAltaProvisoria);
                if (alta.FechaProvisoriaIntermedia!=null)
                {
                    fechacarga = Convert.ToDateTime(alta.FechaProvisoriaIntermedia);
                }
               bool resultado = common.ejecutaodbc("INSERT INTO altas (cuil,tipdoc,nrodoc,coduni,codcat,apelli,nombre,estciv,masfem,iosenr,fecing,fecnac,id,nou) VALUES (" + alta.Cuil.ToString() + ",1," + alta.DNI.ToString() + ",'" + alta.Unidad.Codigo + "'," + alta.Categoria.CodigoCGE.ToString() + ",'" + alta.Apellido.ToUpper().Replace("'", "") + "','" + alta.Nombres.ToUpper().Replace("'", "") + "',1," + alta.Sexo.Id.ToString() + ",1,?,?,0,?)", coneccion, Convert.ToDateTime(fechacarga).Date, alta.FechaNacimiento.Date, alta.NOU);
                cantidadregistros += 1;
            }
            ViewBag.CantidadRegistros = cantidadregistros.ToString();
            Context.SaveChanges();
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _ActualizaAltas(int Id)
        {

            string carpeta = "c:/disco_d/transcge/Haberes/ALTAS/";
            var altas = Context.Personas.Where(x =>  x.LiquidacionAlta.Id == Id && x.Baja == null);
            var liquidacion = Context.LiquidacionesMensuales.Find(Id);
            string periodo = liquidacion.FechaCierreSubida.ToString("MMyy");
            string fecha = liquidacion.FechaAperturaSubida.AddMonths(1).ToString("yyyy-MM-dd");
            int cantidadentidades = 0;
            int cantidadregistros = 0;
            decimal importetotal = 0;
            var estado = Context.EstadosPrestamos.Find(8);
            string archivo = carpeta + "altas.dbf";
            if (System.IO.File.Exists(archivo))
            {
                System.IO.File.Delete(archivo);
            }
            System.IO.File.Copy("c:/planillas_excel/altas.dbf", archivo);
            var coneccion = common.abreodbc(carpeta);
            foreach (var alta in altas)
            {
                if (alta.Cuil == null)
                {
                    alta.Cuil = "0";
                }
                if (alta.FechaIngreso==null)
                {
                    alta.FechaIngreso = DateTime.Now;
                }
                Context.Personas.Update(alta);
                bool resultado = common.ejecutaodbc("INSERT INTO altas (cuil,tipdoc,nrodoc,coduni,codcat,apelli,nombre,estciv,masfem,iosenr,fecing,fecnac,id,nou) VALUES (" + alta.Cuil.ToString() + ",1," + alta.DNI.ToString() + ",'" + alta.Unidad.Codigo + "'," + alta.Categoria.CodigoCGE.ToString() + ",'" + alta.Apellido.ToUpper().Replace("'", "") + "','" + alta.Nombres.ToUpper().Replace("'", "") + "',1," + alta.Sexo.Id.ToString() + ",1,?,?,0,?)", coneccion, Convert.ToDateTime(alta.FechaAltaProvisoria).Date, alta.FechaNacimiento.Date, alta.NOU);
                cantidadregistros += 1;
            }
            ViewBag.CantidadRegistros = cantidadregistros.ToString();
            Context.SaveChanges();
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _SubeParte(int Id)
        {

            string carpeta = "c:/disco_d/transcge/Haberes/Parte/";
            var partes = Context.DocumentosGlobales.Where(x => x.Liquidacion.Id == Id && x.Baja == null && x.EnviadoCGE != null);
            var liquidacion = Context.LiquidacionesMensuales.Find(Id);
            string periodo = liquidacion.FechaCierreSubida.ToString("MMyy");
            string fecha = liquidacion.FechaAperturaSubida.AddMonths(1).ToString("yyyy-MM-dd");
            int cantidadregistrosconceptos = 0;
            int cantidadregistrospersonas = 0;
            int cantidadregistrosfamilia = 0;
            decimal importetotal = 0;
            var estado = Context.EstadosPrestamos.Find(8);
            string archivo = carpeta + "legcon.dbf";
            string archivo2 = carpeta + "altaspar.dbf";
            string archivo3 = carpeta + "legfam.dbf";
            if (System.IO.File.Exists(archivo))
            {
                System.IO.File.Delete(archivo);
            }
            if (System.IO.File.Exists(archivo2))
            {
                System.IO.File.Delete(archivo2);
            }
            if (System.IO.File.Exists(archivo3))
            {
                System.IO.File.Delete(archivo3);
            }
            System.IO.File.Copy("c:/planillas_excel/origen_parte.dbf", archivo);
            System.IO.File.Copy("c:/planillas_excel/altas_parte.dbf", archivo2);
            System.IO.File.Copy("c:/planillas_excel/fam_parte.dbf", archivo3);
            var coneccion = common.abreodbc(carpeta);
            foreach (var parte in partes)
            {
                var renglones = Context.PersonasEventos.Where(x => x.Persona.Categoria.Escalafon.Civil==false && x.Persona.Unidad.ULH.Id == parte.ULH.Id && x.FechaBaja == null && x.Aprobado != null && x.Liquidacion.Id == Id && (x.ConceptoNuevo != null || x.Tipo.Id==8)).OrderBy(x=>x.FechaBaja);
                foreach (var renglon in renglones)
                {
                    string m1 = "0";
                    string m2 = "0";
                    string a1 = "0";
                    string a2 = "0";
                    string tipo = "A";
                    bool resultado = false;
                    if (renglon.Tipo.Id == 8)
                    {
                        var renglonbaja = renglon.ConceptoAnterior;
                        if (renglonbaja.DesdeOrigen != null && renglonbaja.Conceptos.SubCodigo == "T")
                        {
                            m1 = Convert.ToDateTime(renglonbaja.DesdeOrigen).Date.Month.ToString();
                            m2 = Convert.ToDateTime(renglonbaja.HastaOrigen).Date.Month.ToString();
                            a1 = Convert.ToDateTime(renglonbaja.DesdeOrigen).Date.Year.ToString();
                            a2 = Convert.ToDateTime(renglonbaja.HastaOrigen).Date.Year.ToString();
                        }                                  
                        resultado = common.ejecutaodbc("INSERT INTO legcon (NOU,CODCON,SUBCOD,FEC_INI,FEC_FIN,VALOR,id,m1,a1,m2,a2,dni,tipo) VALUES (0" + renglon.Persona.NOU.ToString() + ",0" + renglonbaja.Conceptos.Codigo.ToString() + ",'" + renglonbaja.Conceptos.SubCodigo + "',?,?," + renglonbaja.Valor.ToString() + "," + renglon.Id.ToString() + "," + m1 + "," + a1 + "," + m2 + "," + a2 + "," + renglon.Persona.DNI.ToString() + ",'B')", coneccion, Convert.ToDateTime(renglonbaja.Desde).Date, Convert.ToDateTime(renglonbaja.Hasta).Date);
                        importetotal = importetotal + renglonbaja.Valor;
                    }
                    else
                    {
                        if (renglon.ConceptoNuevo.DesdeOrigen != null && renglon.ConceptoNuevo.Conceptos.SubCodigo == "T")
                        {
                            m1 = Convert.ToDateTime(renglon.ConceptoNuevo.DesdeOrigen).Date.Month.ToString();
                            m2 = Convert.ToDateTime(renglon.ConceptoNuevo.HastaOrigen).Date.Month.ToString();
                            a1 = Convert.ToDateTime(renglon.ConceptoNuevo.DesdeOrigen).Date.Year.ToString();
                            a2 = Convert.ToDateTime(renglon.ConceptoNuevo.HastaOrigen).Date.Year.ToString();
                        }
                        if (renglon.Tipo.Id == 2)
                        {
                            tipo = "M";
                        }
                        resultado = common.ejecutaodbc("INSERT INTO legcon (NOU,CODCON,SUBCOD,FEC_INI,FEC_FIN,VALOR,id,m1,a1,m2,a2,dni,tipo) VALUES (0" + renglon.Persona.NOU.ToString() + ",0" + renglon.ConceptoNuevo.Conceptos.Codigo.ToString() + ",'" + renglon.ConceptoNuevo.Conceptos.SubCodigo + "',?,?," + renglon.ConceptoNuevo.Valor.ToString() + "," + renglon.Id.ToString() + "," + m1 + "," + a1 + "," + m2 + "," + a2 + "," + renglon.Persona.DNI.ToString() + ",'" + tipo + "')", coneccion, Convert.ToDateTime(renglon.ConceptoNuevo.Desde).Date, Convert.ToDateTime(renglon.ConceptoNuevo.Hasta).Date);
                        importetotal = importetotal + renglon.ConceptoNuevo.Valor;
                    }
                    cantidadregistrosconceptos = cantidadregistrosconceptos + 1;
                }
                var altas = Context.PersonasEventos.Where(x => x.Persona.Categoria.Escalafon.Civil==false && x.Persona.Unidad.ULH.Id == parte.ULH.Id && (x.Tipo.Id == 3 || x.Tipo.Id == 4 || x.Tipo.Id==10) && x.FechaBaja == null && x.Aprobado != null && x.Liquidacion.Id == Id).OrderBy(x => x.Persona.DNI).ThenBy(x => x.FechaHora);
                foreach (var alta in altas)
                {
                    if (alta.Persona.Cuil == null)
                    {
                        alta.Persona.Cuil = "0";
                    }
                    string organi = "3";
                    if (alta.Persona.Categoria.Escalafon.Militar == true)
                    {
                        organi = "1";
                    }
                    if (alta.Persona.Categoria.Escalafon.Docente == true)
                    {
                        organi = "2";
                    }
                    string mov = "A";
                    if (alta.Tipo.Id == 4)
                    {
                        mov = "M";
                    }
                    string motivobaja = "0";
                    if (alta.Persona.TipoBaja != null)
                    {
                        motivobaja = alta.Persona.TipoBaja.Id.ToString();
                    }
                    string tipodocente = "0";
                    if (alta.Persona.TipoDocente != null)
                    {
                        tipodocente = alta.Persona.TipoDocente.Id.ToString();
                    }
                    if (alta.Persona.NOU == 0)
                    {
                        var persona = Context.Personas.Find(alta.Persona.Id);
                        if (persona.NOU == 0)
                        {
                            alta.Persona.NOU = Context.Personas.Max(x => x.NOU) + 1;
                            persona.NOU = alta.Persona.NOU;
                            Context.Personas.Update(persona);
                        }
                        else
                        {
                            alta.Persona.NOU = persona.NOU;
                        }
                    }
                    bool resultado = common.ejecutaodbc("INSERT INTO altaspar (cuil,tipdoc,nrodoc,coduni,codcat,apelli,nombre,estciv,masfem,iosenr,fecing,fecnac,organi,horasdoc,tipodoc,movim,ficseguro,baja,bajareal,motbaj,nou,zonaesp,fecasc,cantccd,mesext,anoext) VALUES (" + alta.Persona.Cuil.ToString() + ",1," + alta.Persona.DNI.ToString() + ",'" + alta.Persona.Unidad.Codigo + "'," + alta.Persona.Categoria.CodigoCGE.ToString() + ",'" + alta.Persona.Apellido.Replace("'", "").ToUpper() + "','" + alta.Persona.Nombres.Replace("'","").ToUpper() + "',1," + alta.Persona.Sexo.Id.ToString() + ",1,?,?," + organi + ",0" + alta.Persona.CantidadHorasDocente.ToString() + ",0" + tipodocente + ",'" + mov + "','" + alta.Persona.NumerosFichaSeguros + "',?,?," + motivobaja + "," + alta.Persona.NOU.ToString() + "," + alta.Persona.PorcentajeZonaEspecifico.ToString() + ",?,"+alta.Persona.CantidadPersonasCCD.ToString()+",0"+alta.Persona.MesesExtras.ToString()+",0"+alta.Persona.AnosExtras.ToString()+")", coneccion, Convert.ToDateTime(alta.Persona.FechaIngreso).Date, Convert.ToDateTime(alta.Persona.FechaNacimiento).Date, Convert.ToDateTime(alta.Persona.Baja).Date, Convert.ToDateTime(alta.Persona.BajaReal).Date, Convert.ToDateTime(alta.Persona.FechaUltimoAscenso).Date);
                    cantidadregistrospersonas += 1;
                }
                var familia = Context.PersonasEventos.Where(x => x.Persona.Categoria.Escalafon.Civil==false && x.Persona.Unidad.ULH.Id == parte.ULH.Id && x.Liquidacion.Id == liquidacion.Id && x.Aprobado != null && x.FechaBaja == null && x.FamiliarNuevo != null);
                foreach (var renglon in familia)
                {
                    bool resultado = common.ejecutaodbc("INSERT INTO legfam (nou,apelli,nombre,parent,fecnac,tipdoc,nrodoc,dicapa,escola,movim,liquida,liq34_33,liq_gcia,cuil,rein_alq) VALUES (" + renglon.Persona.NOU.ToString() + ",'" + renglon.FamiliarNuevo.Apellido + "','" + renglon.FamiliarNuevo.Nombres + "','" + renglon.FamiliarNuevo.Parentesco.Nombre + "',?,'DNI',0" + renglon.FamiliarNuevo.NumeroDocumento.ToString().Trim() + ",'" + (renglon.FamiliarNuevo.Discapacidad == true ? "S" : "N") + "','" + renglon.FamiliarNuevo.NielEscolaridad.Nombre + "','" + (renglon.Tipo.Id == 5 ? "A" : "M") + "','S','S','S',0" + (renglon.FamiliarNuevo.Cuil == null ? "" : renglon.FamiliarNuevo.Cuil.Trim()) + ",'S')", coneccion, Convert.ToDateTime(renglon.FamiliarNuevo.FechaNacimiento).Date, null);
                    cantidadregistrosfamilia += 1;
                }
            }
            common.cierraodbc(coneccion);
            Context.SaveChanges();
            ViewBag.CantidadPersonas = cantidadregistrospersonas.ToString();
            ViewBag.CantidadConceptos = cantidadregistrosconceptos.ToString();
            ViewBag.CantidadFamiliares = cantidadregistrosfamilia.ToString();
            ViewBag.ImporteTotal = importetotal.ToString();
            return PartialView();
        }
        [ValidarPermisos]
        public IActionResult _SubeParteProvisorio(int Id)
        {
            string carpeta = "c:/disco_d/transcge/Haberes/Parte/";
            var liquidacion = Context.LiquidacionesMensuales.Find(Id);
            string periodo = liquidacion.FechaCierreSubida.ToString("MMyy");
            string fecha = liquidacion.FechaAperturaSubida.AddMonths(1).ToString("yyyy-MM-dd");
            int cantidadregistrosconceptos = 0;
            int cantidadregistrospersonas = 0;
            int cantidadregistrosfamilia = 0;
            decimal importetotal = 0;
            var estado = Context.EstadosPrestamos.Find(8);
            string archivo = carpeta + "legcon.dbf";
            string archivo2 = carpeta + "altaspar.dbf";
            string archivo3 = carpeta + "legfam.dbf";
            if (System.IO.File.Exists(archivo))
            {
                System.IO.File.Delete(archivo);
            }
            if (System.IO.File.Exists(archivo2))
            {
                System.IO.File.Delete(archivo2);
            }
            if (System.IO.File.Exists(archivo3))
            {
                System.IO.File.Delete(archivo3);
            }
            System.IO.File.Copy("c:/planillas_excel/origen_parte.dbf", archivo);
            System.IO.File.Copy("c:/planillas_excel/altas_parte.dbf", archivo2);
            System.IO.File.Copy("c:/planillas_excel/fam_parte.dbf", archivo3);
            var coneccion = common.abreodbc(carpeta);
            var renglones = Context.PersonasEventos.Where(x => x.FechaBaja == null && x.Aprobado != null && x.Liquidacion.Id == Id && (x.ConceptoNuevo != null));
            foreach (var renglon in renglones)
            {
                string m1 = "0";
                string m2 = "0";
                string a1 = "0";
                string a2 = "0";
                if (renglon.ConceptoNuevo.DesdeOrigen != null && renglon.ConceptoNuevo.Conceptos.SubCodigo == "T")
                {
                    m1 = Convert.ToDateTime(renglon.ConceptoNuevo.DesdeOrigen).Date.Month.ToString();
                    m2 = Convert.ToDateTime(renglon.ConceptoNuevo.HastaOrigen).Date.Month.ToString();
                    a1 = Convert.ToDateTime(renglon.ConceptoNuevo.DesdeOrigen).Date.Year.ToString();
                    a2 = Convert.ToDateTime(renglon.ConceptoNuevo.HastaOrigen).Date.Year.ToString();
                }
                string tipo = "A";
                bool resultado = false;
                if (renglon.Tipo.Id == 2)
                {
                    tipo = "M";
                }
                resultado = common.ejecutaodbc("INSERT INTO legcon (NOU,CODCON,SUBCOD,FEC_INI,FEC_FIN,VALOR,id,m1,a1,m2,a2,dni,tipo) VALUES (0" + renglon.Persona.NOU.ToString() + ",0" + renglon.ConceptoNuevo.Conceptos.Codigo.ToString() + ",'" + renglon.ConceptoNuevo.Conceptos.SubCodigo + "',?,?," + renglon.ConceptoNuevo.Valor.ToString() + "," + renglon.Id.ToString() + "," + m1 + "," + a1 + "," + m2 + "," + a2 + "," + renglon.Persona.DNI.ToString() + ",'" + tipo + "')", coneccion, Convert.ToDateTime(renglon.ConceptoNuevo.Desde).Date, Convert.ToDateTime(renglon.ConceptoNuevo.Hasta).Date);
                cantidadregistrosconceptos = cantidadregistrosconceptos + 1;
                importetotal = importetotal + renglon.ConceptoNuevo.Valor;
            }
            var bajas = Context.PersonasEventos.Where(x => x.Tipo.Id == 8 && x.FechaBaja == null && x.Aprobado != null && x.Liquidacion.Id == Id);
            foreach (var renglonlista in bajas)
            {
                var renglon = renglonlista.ConceptoAnterior;
                string m1 = "0";
                string m2 = "0";
                string a1 = "0";
                string a2 = "0";
                if (renglon.DesdeOrigen != null && renglon.Conceptos.SubCodigo == "T")
                {
                    m1 = Convert.ToDateTime(renglon.DesdeOrigen).Date.Month.ToString();
                    m2 = Convert.ToDateTime(renglon.HastaOrigen).Date.Month.ToString();
                    a1 = Convert.ToDateTime(renglon.DesdeOrigen).Date.Year.ToString();
                    a2 = Convert.ToDateTime(renglon.HastaOrigen).Date.Year.ToString();
                }
                bool resultado = common.ejecutaodbc("INSERT INTO legcon (NOU,CODCON,SUBCOD,FEC_INI,FEC_FIN,VALOR,id,m1,a1,m2,a2,dni,tipo) VALUES (0" + renglon.Persona.NOU.ToString() + ",0" + renglon.Conceptos.Codigo.ToString() + ",'" + renglon.Conceptos.SubCodigo + "',?,?," + renglon.Valor.ToString() + "," + renglon.Id.ToString() + "," + m1 + "," + a1 + "," + m2 + "," + a2 + "," + renglon.Persona.DNI.ToString() + ",'B')", coneccion, Convert.ToDateTime(renglon.Desde).Date, Convert.ToDateTime(renglon.Hasta).Date);
                cantidadregistrosconceptos = cantidadregistrosconceptos + 1;
                importetotal = importetotal + renglon.Valor;
            }
            var altas = Context.PersonasEventos.Where(x => (x.Tipo.Id == 3 || x.Tipo.Id == 4) && x.FechaBaja == null && x.Aprobado != null && x.Liquidacion.Id == Id).OrderBy(x => x.Persona.DNI).ThenBy(x => x.FechaHora);
            foreach (var alta in altas)
            {
                if (alta.Persona.Cuil == null)
                {
                    alta.Persona.Cuil = "0";
                }
                string organi = "3";
                if (alta.Persona.Categoria.Escalafon.Militar == true)
                {
                    organi = "1";
                }
                if (alta.Persona.Categoria.Escalafon.Docente == true)
                {
                    organi = "2";
                }
                string mov = "A";
                if (alta.Tipo.Id == 4)
                {
                    mov = "M";
                }
                string motivobaja = "0";
                if (alta.Persona.TipoBaja != null)
                {
                    motivobaja = alta.Persona.TipoBaja.Id.ToString();
                }
                string tipodocente = "0";
                if (alta.Persona.TipoDocente != null)
                {
                    tipodocente = alta.Persona.TipoDocente.Id.ToString();
                }
                if (alta.Persona.NOU == 0)
                {
                    var persona = Context.Personas.Find(alta.Persona.Id);
                    if (persona.NOU == 0)
                    {
                        alta.Persona.NOU = Context.Personas.Max(x => x.NOU) + 1;
                        persona.NOU = alta.Persona.NOU;
                        Context.Personas.Update(persona);
                    }
                    else
                    {
                        alta.Persona.NOU = persona.NOU;
                    }
                }
                bool resultado = common.ejecutaodbc("INSERT INTO altaspar (cuil,tipdoc,nrodoc,coduni,codcat,apelli,nombre,estciv,masfem,iosenr,fecing,fecnac,organi,horasdoc,tipodoc,movim,ficseguro,baja,bajareal,motbaj,nou,zonaesp,fecasc,cantccd) VALUES (" + alta.Persona.Cuil.ToString() + ",1," + alta.Persona.DNI.ToString() + ",'" + alta.Persona.Unidad.Codigo + "'," + alta.Persona.Categoria.CodigoCGE.ToString() + ",'" + alta.Persona.Apellido.ToUpper() + "','" + alta.Persona.Nombres.ToUpper() + "',1," + alta.Persona.Sexo.Id.ToString() + ",1,?,?," + organi + ",0" + alta.Persona.CantidadHorasDocente.ToString() + ",0" + tipodocente + ",'" + mov + "','" + alta.Persona.NumerosFichaSeguros + "',?,?," + motivobaja + "," + alta.Persona.NOU.ToString() + "," + alta.Persona.PorcentajeZonaEspecifico.ToString() + ",?,"+alta.Persona.CantidadPersonasCCD.ToString()+")", coneccion, Convert.ToDateTime(alta.Persona.FechaIngreso).Date, Convert.ToDateTime(alta.Persona.FechaNacimiento).Date, Convert.ToDateTime(alta.Persona.Baja).Date, Convert.ToDateTime(alta.Persona.BajaReal).Date, Convert.ToDateTime(alta.Persona.FechaUltimoAscenso).Date);
                cantidadregistrospersonas += 1;
            }
            var familia = Context.PersonasEventos.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Aprobado != null && x.FechaBaja == null && x.FamiliarNuevo != null);
            foreach (var renglon in familia)
            {
                bool resultado = common.ejecutaodbc("INSERT INTO legfam (nou,apelli,nombre,parent,fecnac,tipdoc,nrodoc,dicapa,escola,movim,liquida,liq34_33,liq_gcia,cuil,rein_alq) VALUES (" + renglon.Persona.NOU.ToString() + ",'" + renglon.FamiliarNuevo.Apellido + "','" + renglon.FamiliarNuevo.Nombres + "','" + renglon.FamiliarNuevo.Parentesco.Nombre + "',?,'DNI',0" + renglon.FamiliarNuevo.NumeroDocumento.ToString().Trim() + ",'" + (renglon.FamiliarNuevo.Discapacidad == true ? "S" : "N") + "','" + renglon.FamiliarNuevo.NielEscolaridad.Nombre + "','" + (renglon.Tipo.Id == 5 ? "A" : "M") + "','S','S','S',0" + (renglon.FamiliarNuevo.Cuil == null ? "" : renglon.FamiliarNuevo.Cuil.Trim()) + ",'S')", coneccion, Convert.ToDateTime(renglon.FamiliarNuevo.FechaNacimiento).Date, null);
                cantidadregistrosfamilia += 1;
            }
            common.cierraodbc(coneccion);
            Context.SaveChanges();
            ViewBag.CantidadPersonas = cantidadregistrospersonas.ToString();
            ViewBag.CantidadConceptos = cantidadregistrosconceptos.ToString();
            ViewBag.CantidadFamiliares = cantidadregistrosfamilia.ToString();
            ViewBag.ImporteTotal = importetotal.ToString();
            return PartialView();
        }
    }
}