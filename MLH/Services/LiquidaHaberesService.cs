using System;
using System.Threading;
using System.Linq;
using DAL.Models;
using DAL.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;
using QRCoder;
using System.Drawing;
using System.Net.Http;
using System.Net.Http.Headers;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using System.Runtime.InteropServices;
using Microsoft.SqlServer.Management.Smo;
using Babel;
using System.Runtime.ConstrainedExecution;
using Microsoft.Extensions.Options;
using System.Xml;
using System.Globalization;
using Microsoft.SqlServer.Management.SqlParser.Metadata;

namespace MicPersonas20
{
    public class LiquidaHaberesService
    {
        public MicPersonas20Context Context;
        public LiquidaHaberesService(MicPersonas20Context context)
        {
            Context = context;
        }
        public class DGPV2
        {
            public ContenidoDGP contenido { get; set; }
            public int codigo { get; set; }
            public string mensaje { get; set; }
        }

        public class ContenidoDGP
        {
            public PersonaDGP persona { get; set; }
            public List<FamiliarDGP> familiares { get; set; }
        }

        public class PersonaDGP
        {
            public string dni { get; set; }
            public string grado { get; set; }
            public string armaServ { get; set; }
            public string apellido { get; set; }
            public string nombre { get; set; }
            public string destino { get; set; }
            public bool soldado { get; set; }
            public string cuentaEfon { get; set; }
            public string fraccion { get; set; }
            public string tipoGrado { get; set; }
            public int presGrado { get; set; }
            public string presFraccion { get; set; }
            public int sitEscal { get; set; }
            public string firma { get; set; }
        }

        public class FamiliarDGP
        {
            public int id { get; set; }
            public string dni { get; set; }
            public int idDJ { get; set; }
            public string parentesco { get; set; }
            public bool conviven { get; set; }
            public string nombre { get; set; }
            public string apellido { get; set; }
            public string genero { get; set; }
            public DateTime fechaNacimiento { get; set; }
            public string cuil { get; set; }
            public string escolaridad { get; set; }
            public string situacionLaboral { get; set; }
            public string fuerzaPerteneciente { get; set; }
            public string grado { get; set; }
            public string destino { get; set; }
            public string antiguedadAnios { get; set; }
            public string provinciaEmpleo { get; set; }
            public string localidadEmpleo { get; set; }
            public bool poseeDiscapacidad { get; set; }
            public string descripcionDiscapacidad { get; set; }
            public string certificadoDiscapacidad { get; set; }
            public bool excendenteACargo { get; set; }
            public string certificadoSentencia { get; set; }
            public string otrasObs { get; set; }
            public string estadoCivil { get; set; }
        }

        public bool ActualizaFamiliares(Personas persona)
        {
            try
            {
                DGPV2 familia = new DGPV2();
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJTaXN0ZW1hX1Bhc2VzIiwiaWF0IjoiMDcvMTcvMjAyNSAxNDowMzo1NyIsIm5iZiI6MTc1Mjc2MTAzNywiZXhwIjoxNzg0Mjk3MDM3LCJpc3MiOiJodHRwczovL2xvY2FsaG9zdDo1MDgwL2FwaSIsImF1ZCI6Imh0dHBzOi8vbG9jYWxob3N0OjUwODAvYXBpIn0.iZkA8Ao_Y9OPQJFfUF-jodWVv87uXqSmgmMKmdFKVA4");
                    client.Timeout = Timeout.InfiniteTimeSpan;
                    HttpResponseMessage response = client.GetAsync("https://api-externos.ejercito.mil.ar/DatosFamiliares/Ultimo?dni=" + persona.DNI.ToString()).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        var readTask = response.Content.ReadAsAsync<DGPV2>();
                        readTask.Wait();
                        familia = readTask.Result;
                    }
                    else
                    {
                        familia.codigo = 500;
                    }
                }
                var farmiliares = Context.Familiares.Where(x => x.Persona.DNI == persona.DNI && x.FechaBaja == null);
                if (familia.codigo == 200)
                {
                    foreach (var renglon in familia.contenido.familiares)
                    {
                        var familiars = Context.Familiares.Where(x => x.FechaBaja == null && x.NumeroDocumento == Convert.ToInt32(renglon.dni) && x.Persona.DNI == persona.DNI);
                        if (familiars.Count() == 0)
                        {
                            Familiares familianuevo = new Familiares();
                            familianuevo.Discapacidad = renglon.poseeDiscapacidad;
                            familianuevo.Persona = persona;
                            familianuevo.Apellido = renglon.apellido;
                            familianuevo.Convive = renglon.conviven;
                            familianuevo.Cuil = renglon.cuil;
                            familianuevo.NumeroDocumento = Convert.ToInt32(renglon.dni);
                            familianuevo.FechaNacimiento = Convert.ToDateTime(renglon.fechaNacimiento);
                            familianuevo.Nombres = renglon.nombre;
                            familianuevo.NielEscolaridad = Context.NivelesEscolaridad.FirstOrDefault(x => x.NombreDGP == renglon.escolaridad);
                            familianuevo.Parentesco = Context.Parentescos.FirstOrDefault(x => x.NombreDGP == renglon.parentesco);
                            Context.Familiares.Add(familianuevo);
                        }
                        else
                        {
                            foreach (var familiar in familiars)
                            {
                                familiar.Discapacidad = renglon.poseeDiscapacidad;
                                familiar.Apellido = renglon.apellido;
                                familiar.Convive = renglon.conviven;
                                familiar.FechaNacimiento = Convert.ToDateTime(renglon.fechaNacimiento);
                                familiar.Nombres = renglon.nombre;
                                familiar.NielEscolaridad = Context.NivelesEscolaridad.FirstOrDefault(x => x.NombreDGP == renglon.escolaridad);
                                familiar.Parentesco = Context.Parentescos.FirstOrDefault(x => x.NombreDGP == renglon.parentesco);
                                Context.Familiares.Update(familiar);
                            }
                        }
                    }
                    Context.SaveChanges();
                    foreach (var renglon in farmiliares)
                    {
                        var renglondgp = familia.contenido.familiares.FirstOrDefault(x => Convert.ToInt32(x.dni) == renglon.NumeroDocumento);
                        if (renglondgp == null)
                        {
                            renglon.FechaBaja = DateTime.Now;
                            Context.Familiares.Update(renglon);
                        }
                    }
                    var repetidos=Context.Familiares.Where(x=>x.Persona.Id==persona.Id && x.FechaBaja == null).GroupBy(x => x.NumeroDocumento).Where(g => g.Count() > 1).SelectMany(g => g.Skip(1));
                    foreach (var renglon in repetidos)
                    {
                        renglon.FechaBaja = DateTime.Now;
                        Context.Familiares.Update(renglon);
                    }
                    persona.UltimaActualizacionDDJJ = DateTime.Now;
                    Context.Personas.Update(persona);
                    Context.SaveChanges();
                }
            }
            catch
            {
                return false;
            }
            return true;
        }
        public bool CompruebaConexionDGP()
        {
            try
            {
                DGPV2 familia = new DGPV2();
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJTaXN0ZW1hX1Bhc2VzIiwiaWF0IjoiMDcvMTcvMjAyNSAxNDowMzo1NyIsIm5iZiI6MTc1Mjc2MTAzNywiZXhwIjoxNzg0Mjk3MDM3LCJpc3MiOiJodHRwczovL2xvY2FsaG9zdDo1MDgwL2FwaSIsImF1ZCI6Imh0dHBzOi8vbG9jYWxob3N0OjUwODAvYXBpIn0.iZkA8Ao_Y9OPQJFfUF-jodWVv87uXqSmgmMKmdFKVA4");
                    client.Timeout = Timeout.InfiniteTimeSpan;
                    HttpResponseMessage response = client.GetAsync("https://api-externos.ejercito.mil.ar/DatosFamiliares/Ultimo?dni=23489569").Result;
                    if (response.IsSuccessStatusCode)
                    {
                        var readTask = response.Content.ReadAsAsync<DGPV2>();
                        readTask.Wait();
                        familia = readTask.Result;
                    }
                    else
                    {
                        familia.codigo = 500;
                    }
                }
                if (familia.codigo == 500)
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
            return true;
        }
        public bool LiquidaLista(int Id, List<Int64> Lista, bool noactualizapersona = false)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(Id);
            var liquidacionanterior = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && x.Periodo < liquidacion.Periodo);
            if (liquidacion.Escala == null)
            {
                liquidacion.Escala = Context.EscalasCabecera.FirstOrDefault(x => x.Desde <= liquidacion.FechaPeriodoInicio && x.Hasta >= liquidacion.FechaPeriodoInicio && x.FechaBaja == null);
                Context.LiquidacionesMensuales.Update(liquidacion);
                Context.SaveChanges();
            }
            DateTime fechaliquidacion = Convert.ToDateTime(liquidacion.Periodo.ToString().Substring(4, 2) + "/01/" + liquidacion.Periodo.ToString().Substring(0, 4));
            var Conceptos = Context.ConceptosHaberes.Where(x => x.PorcentajeFijo > 0 || x.SumaFija > 0);
            var ConceptosTotales = CargaConceptos(liquidacion);
            var EscalasCategorias = Context.EscalasRenglones.Where(x => x.Cabecera.Id == liquidacion.Escala.Id);
            var escalas = Context.EscalasConceptos.Where(x => x.Cabecera.Id == liquidacion.Escala.Id).ToList();
            var EscalasAntiguedad = Context.EscalasAntiguedadDocentes.ToList();
            var tablaganancias = Context.TablaGanancias.Where(x => x.Periodo == liquidacion.Periodo).OrderBy(x => x.Desde).ToList();
            CalculaRangoLista(Lista, liquidacion, Conceptos, escalas, ConceptosTotales, EscalasCategorias, EscalasAntiguedad, liquidacionanterior, tablaganancias);
            return true;
        }
        public bool LiquidaHaberes(int Id, Int64 PersonaID, int Desde, int Hasta, bool noactualizapersona = false)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(Id);
            var liquidacionanterior = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.Tipo.Principal == true && x.Periodo < liquidacion.Periodo);
            if (liquidacion.Escala == null)
            {
                liquidacion.Escala = Context.EscalasCabecera.FirstOrDefault(x => x.Desde <= liquidacion.FechaPeriodoInicio && x.Hasta >= liquidacion.FechaPeriodoInicio && x.FechaBaja == null);
                Context.LiquidacionesMensuales.Update(liquidacion);
                Context.SaveChanges();
            }
            if (PersonaID > 0 && noactualizapersona == false)
            {
                CargaPersonas(Id, 0, 1, PersonaID);
            }
            DateTime fechaliquidacion = Convert.ToDateTime(liquidacion.Periodo.ToString().Substring(4, 2) + "/01/" + liquidacion.Periodo.ToString().Substring(0, 4));
            var Conceptos = Context.ConceptosHaberes.Where(x => x.PorcentajeFijo > 0 || x.SumaFija > 0);
            var ConceptosTotales = CargaConceptos(liquidacion);
            var EscalasCategorias = Context.EscalasRenglones.Where(x => x.Cabecera.Id == liquidacion.Escala.Id);
            var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == Id && (x.Persona.Id == PersonaID || PersonaID == 0)).OrderBy(x => x.Persona.Id);
            var escalas = Context.EscalasConceptos.Where(x => x.Cabecera.Id == liquidacion.Escala.Id).ToList();
            var EscalasAntiguedad = Context.EscalasAntiguedadDocentes.ToList();
            var tablaganancias = Context.TablaGanancias.Where(x => x.Periodo == liquidacion.Periodo).OrderBy(x => x.Desde).ToList();

            if (Hasta >= personas.Count())
            {
                Hasta = personas.Count() - 1;
            }
            CalculaRango(personas, liquidacion, Conceptos, escalas, ConceptosTotales, EscalasCategorias, EscalasAntiguedad, Desde, Hasta, liquidacionanterior, tablaganancias);
            return true;
        }
        public bool LiquidaGanancias(int Id, List<string> Cuil)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(Id);
            var topedomestico = Context.TopesGanancias.Where(x => x.Periodo <= liquidacion.Periodo && x.Periodo >= Convert.ToInt32(liquidacion.Periodo.ToString().Substring(0, 4) + "01")).Sum(x => x.PersonalDomestico);
            int periodoinicial = Convert.ToInt32(liquidacion.Periodo.ToString().Substring(0, 4) + "01");
            int periodofinal = liquidacion.Periodo;
            var tablaganancias = Context.TablaGanancias.Where(x => x.Periodo == liquidacion.Periodo).OrderBy(x => x.Desde).ToList();
            var ConceptosTotales = CargaConceptos(liquidacion);
            int mes = Convert.ToInt32(liquidacion.Periodo.ToString().Substring(4, 2));
            var valorganancias = Context.ValoresGanancias.FirstOrDefault(x => x.Desde <= liquidacion.Periodo && x.Hasta >= liquidacion.Periodo);
            var concepto = Context.PersonasConceptos.Where(x => x.Conceptos.Codigo == 9300 && x.Conceptos.SubCodigo == "B" && liquidacion.FechaPeriodoInicio >= x.Desde && liquidacion.FechaPeriodoFinal <= x.Hasta).Select(x=> new ConceptosGananciasDTO {Cuil=x.Persona.Cuil,Desde=x.Desde,Hasta=x.Hasta }).ToList();
            if (liquidacion.Liquidaganancias==true)
            {
                for (int puntero = 0; puntero <= Cuil.Count() - 1; puntero++)
                {
                    CalculaGanancias(Cuil[puntero], periodoinicial, periodofinal, liquidacion, tablaganancias, ConceptosTotales, topedomestico, tablaganancias.FirstOrDefault().Desde, mes, valorganancias,concepto);
                }
            }
            Context.SaveChanges();
            return true;
        }

        public void ProcesaEmbargosConGanancias(Int64 PersonaID, int LiquidacionId)
        {
            if (PersonaID==0)
            {
                var liquidacion = Context.LiquidacionesMensuales.Find(LiquidacionId);
                var ganancias = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == LiquidacionId && x.Concepto.Codigo == 300 && Context.LiquidacionesRenglones.Count(z => z.Persona.Id == x.Persona.Id && (z.Concepto.Codigo == 921 || z.Concepto.Codigo == 922 || z.Concepto.Codigo == 923)) > 0);
                foreach (var ganancia in ganancias)
                {
                    var exterior = Context.PersonasExterior.Where(x => x.TipoPais != null && x.Hasta >= liquidacion.FechaPeriodoInicio && x.FechaBaja == null && x.Persona.Id==ganancia.Persona.Persona.Id);
                    if (exterior.Count()==0)
                    {
                        var embargos = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == ganancia.Persona.Id && x.Embargo != null && x.Embargo.MontoTotal==0).OrderByDescending(x=>x.Embargo.SubCuenta);
                        foreach (var embargo in embargos)
                        {
                            if (embargo.Embargo.PorcentajeBruto > 0)
                            {
                                embargo.Importe = embargo.Importe - (ganancia.Importe * (embargo.Embargo.PorcentajeBruto / 100));
                                Context.LiquidacionesRenglones.Update(embargo);
                            }
                        }
                        var negativo = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == ganancia.Persona.Id && (x.Concepto.Haber == true || x.Concepto.Debe == true) && x.Concepto.ReciboAparte == false).Sum(x => x.Importe * (x.Concepto.Signo == 1 ? 1 : -1));
                        if (negativo < 0)
                        {
                            var embargo = embargos.LastOrDefault();
                            embargo.Importe = embargo.Importe + negativo;
                            Context.LiquidacionesRenglones.Update(embargo);
                        }
                    }
                }
                Context.SaveChanges();
            }
            else
            {
                var liquidacion = Context.LiquidacionesPersonas.Find(PersonaID);
                var exterior = Context.PersonasExterior.FirstOrDefault(x => x.TipoPais != null && (x.Persona.Id == liquidacion.Persona.Id) && x.Hasta >= liquidacion.Liquidacion.FechaPeriodoInicio && x.FechaBaja == null);
                if (exterior == null)
                {
                    var ganancias = Context.LiquidacionesRenglones.Where(x => (x.Persona.Id == PersonaID || PersonaID == 0) && x.Liquidacion.Id == LiquidacionId && x.Concepto.Codigo == 300 && Context.LiquidacionesRenglones.Count(z => z.Persona.Id == x.Persona.Id && (z.Concepto.Codigo == 921 || z.Concepto.Codigo == 922 || z.Concepto.Codigo == 923)) > 0);
                    foreach (var ganancia in ganancias)
                    {
                        var calculobase=Context.LiquidacionesRenglones.Where(x => x.Persona.Id == ganancia.Persona.Id && (x.Concepto.Haber == true || x.Concepto.Debe == true) && x.Concepto.ReciboAparte == false);
                        var embargos = calculobase.Where(x => x.Persona.Id == ganancia.Persona.Id && x.Embargo != null && x.Embargo.MontoTotal==0).OrderByDescending(x=>x.Embargo.SubCuenta);
                        var bruto = calculobase.Where(x => x.Concepto.Haber == true).Sum(x=>x.Importe * (x.Concepto.Signo == 1 ? 1 : -1));
                        var descuentosley = calculobase.Where(x => x.Concepto.DescuentoLey == true || x.Concepto.Codigo==300).Sum(x => x.Importe);
                        decimal diferencia = 0;
                        foreach (var embargo in embargos.Where(x=>x.Embargo.MontoTotal==0))
                        {
                            if (embargo.Embargo.PorcentajeBruto > 0)
                            {
                                diferencia=diferencia+ embargo.Importe -( (bruto - descuentosley) * (embargo.Embargo.PorcentajeBruto / 100));
                                embargo.Importe = (bruto-descuentosley) * (embargo.Embargo.PorcentajeBruto / 100);
                                Context.LiquidacionesRenglones.Update(embargo);
                            }
                        }
                        if (diferencia!=0)
                        {
                            var embargo = embargos.FirstOrDefault();
                            embargo.Importe = embargo.Importe + diferencia;
                            Context.LiquidacionesRenglones.Update(embargo);
                        }
                        var negativo = calculobase.Sum(x => x.Importe * (x.Concepto.Signo == 1 ? 1 : -1));
                        if (negativo < 0)
                        {
                            var embargo = embargos.FirstOrDefault();
                            embargo.Importe = embargo.Importe + negativo;
                            Context.LiquidacionesRenglones.Update(embargo);
                        }
                    }
                    Context.SaveChanges();
                }
            }
        }

        public void ProcesaFinal(Int64 PersonaID,int LiquidacionId)
        {
            BaseDataAccess db = new BaseDataAccess();
            string sql = "";
            sql = sql + "update micpersonas20..LiquidacionesPersonas set remunerativoclero=remuclero,  ";
            sql = sql + "							brutosac=remuclerosac+remucivsac+remudocsac+remumilsac, ";
            sql = sql + "							bruto=totbruto,  ";
            sql = sql + "							brutoantartico=case when c9300 = 0 then 0 else totbruto end+isnull(0,0)+antartico,  ";
            sql = sql + "							descuentos=totdesc, ";
            sql = sql + "							remunerativocivil=remuciv-zona,  ";
            sql = sql + "					        remunerativodocente=remudoc-zona,  ";
            sql = sql + "							remunerativomilitar=remumil,  ";
            sql = sql + "							Remunerativo=remuclero+remuciv+remudoc+remumil,  ";
            sql = sql + "							NoRemunerativo=noremuclero+noremuciv+noremudoc+noremumil,  ";
            sql = sql + "							RemuneracionTotal=case when c89=0 then remuciv+remudoc+remuclero+remumil+noremuciv+noremuclero+noremudoc+noremumil else 0 end,  ";
            sql = sql + "							RemunerativoGanancias=remugan-descuentoremu,  ";
            sql = sql + "							ZonaDesfavorable=zona,HorasExtras=concepto18,  ";
            sql = sql + "							Descontadoganancias=ganancias,  ";
            sql = sql + "							Reintegradoganancias=abs(reintegrado),  ";
            sql = sql + "							gananciasejercicioanterior=gananciasea,  ";
            sql = sql + "								IncrementoSalarial=0,  ";
            sql = sql + "								sac=sactotal,  ";
            sql = sql + "								transitorios=transitoriostotal,  ";
            sql = sql + "								neto=netomod,  ";
            sql = sql + "								Aportes=totalaportes,  ";
            sql = sql + "								OSocial=totalobrasocial, ";
            sql = sql + "								ContribucionOSocial=contribucionobrasocial, ";
            sql = sql + "								Seguros=totalseguros,  ";
            sql = sql + "								PagoACuentaArt8=pagocuenta,  ";
            sql = sql + "								prorrateables=remuprorrateo,  ";
            sql = sql + "                            conceptosjubilacion=jubilacion, ";
            sql = sql + "                            ExentoGananciasAntartico=case when isnull(antartico,0)>0 and (PorcentajeZonaMilitar=90 or PorcentajeZonaEspecifico=90) then 1 else 0 end, ";
            sql = sql + "								Sindicatos=totalsindicatos  ";
            sql = sql + "	from  ";
            sql = sql + "	(select lp.personaid as modid, un.porcentajezonamilitar,pe.porcentajezonaespecifico, ";
            sql = sql + "			sum(case when co.haber=1 then (lr.importe-lr.ImporteBloqueado) else 0 end*case when co.Codigo=24 then 2 else 1 end*case when co.signo=1 then 1 else -1 end) as total,  ";
            sql = sql + "			sum(case when co.haber=1 and (co.remunerativocivil=1) and (es.Civil=1)  then lr.importe-lr.ImporteBloqueado else 0 end*case when co.signo=1 then 1 else -1 end) as remuciv,  ";
            sql = sql + "			sum(case when co.haber=1 and (co.remunerativocivil=1) and (es.Civil=1) and co.SubCodigo<>'T' and co.id<>1248  and not (co.codigo=88 and co.subcodigo='Z') then lr.importe-lr.ImporteBloqueado else 0 end*case when co.signo=1 then 1 else -1 end) as remucivsac,  ";
            sql = sql + "			sum(case when co.haber=1 and (co.remunerativodocente=1) and es.Docente=1  then lr.importe-lr.ImporteBloqueado else 0 end*case when co.signo=1 then 1 else -1 end) as remudoc,  ";
            sql = sql + "			sum(case when co.haber=1 and (co.remunerativodocente=1) and es.Docente=1 and co.SubCodigo<>'T' and co.id<>1248 and not (co.codigo=88 and co.subcodigo='Z')  then lr.importe-lr.ImporteBloqueado else 0 end*case when co.signo=1 then 1 else -1 end) as remudocsac,  ";
            sql = sql + "			sum(case when co.haber=1 and co.remunerativocivil=0  and es.Civil=1 and co.codigo not in (610,5921) then lr.importe-lr.ImporteBloqueado else 0 end*case when co.signo=1 then 1 else -1 end) as noremuciv,  ";
            sql = sql + "			sum(case when co.haber=1 and co.remunerativodocente=0 and es.Docente=1 and co.codigo not in (610,5921) then lr.importe-lr.ImporteBloqueado else 0 end*case when co.signo=1 then 1 else -1 end) as noremudoc, ";
            sql = sql + "			sum(case when co.haber=1 and co.remunerativoclero=0 and es.id=5 and es.Militar=1 and co.codigo not in (610,5921) then lr.importe-lr.ImporteBloqueado else 0 end*case when co.signo=1 then 1 else -1 end) as noremuclero,  ";
            sql = sql + "			sum(case when co.haber=1 and co.remunerativomilitar=0 and co.exterior=0 and es.id<>5 and es.Militar=1 and co.codigo not in (610,5921) then lr.importe-lr.ImporteBloqueado else 0 end*case when co.signo=1 then 1 else -1 end) as noremumil,  ";
            sql = sql + "			sum(case when co.codigo in(300) and trim(co.subcodigo)='' then (lr.importe-lr.ImporteBloqueado)*case when co.codigo=300 then 1 else -1 end else 0 end) as ganancias,  ";
            sql = sql + "			sum(case when co.codigo in(300) and trim(co.subcodigo)='T' then (lr.importe-lr.ImporteBloqueado)*case when co.codigo=300 then 1 else -1 end else 0 end) as gananciasea, ";
            sql = sql + "			sum(case when co.codigo in(5300) and trim(co.subcodigo)='' then (lr.importe-lr.ImporteBloqueado)*case when co.codigo=5300 then 1 else -1 end else 0 end) as reintegrado,  ";
            sql = sql + "			sum(case when co.codigo in(10,5010) and co.subcodigo<>'A' then (lr.importe-lr.ImporteBloqueado)*case when co.codigo=10 then 1 else -1 end else 0 end) as sactotal,  ";
            sql = sql + "			sum(case when ((co.subcodigo='T' and co.codigo not in (5610,951,73,89,101,102,40,22,34,201,202,203,204,205,206,207,208,209,210,211,212,10,35,71)) or (co.codigo=10 and co.SubCodigo='Z')) and co.exterior=0 and co.haber=1 then (lr.importe-lr.ImporteBloqueado)*case when co.signo=1 then 1 else -1 end else 0 end) as transitoriostotal,  ";
            sql = sql + "			sum(case when co.haber=1 and co.Codigo=61 then lr.importe-lr.ImporteBloqueado else 0 end) as zona,sum(case when ((co.codigo=89 and co.subcodigo='T') or (co.codigo=50)) then lr.importe else 0 end) as concepto89,  ";
            sql = sql + "			sum(case when co.codigo=10 and co.subcodigo='A' then lr.importe-lr.ImporteBloqueado else 0 end) as concepto10,sum(case when co.codigo=18 then lr.importe else 0 end) as concepto18,  ";
            sql = sql + "			sum(case when co.codigo=24 then (lr.importe-lr.ImporteBloqueado)*2 else 0 end) as incremento,  ";
            sql = sql + "           sum(case when co.codigo=933 then lr.importe-lr.ImporteBloqueado else 0 end) as descuentoremu, ";
            sql = sql + "			sum(case when co.codigo in (89,21,12) then lr.importe-lr.ImporteBloqueado else 0 end) as c89,  ";
            sql = sql + "			sum(case when co.haber=1 and (co.remunerativoclero=1) and (es.id=5)   then lr.importe-lr.ImporteBloqueado else 0 end*case when co.signo=1 then 1 else -1 end) as remuclero,  ";
            sql = sql + "			sum(case when co.haber=1 and (co.remunerativoclero=1) and (es.id=5) and co.SubCodigo<>'T' and co.id<>1248 and not (co.codigo=88 and co.subcodigo='Z') then lr.importe-lr.ImporteBloqueado else 0 end*case when co.signo=1 then 1 else -1 end) as remuclerosac,  ";
            sql = sql + "			sum(case when co.haber=1 and (co.remunerativomilitar=1) and co.exterior=0 and co.codigo<>3 and (es.id<>5 and es.militar=1)   then lr.importe-lr.ImporteBloqueado else 0 end*case when co.signo=1 then 1 else -1 end) as remumil,  ";
            sql = sql + "			sum(case when co.haber=1 and (co.remunerativomilitar=1) and (es.id<>5 and es.militar=1) and co.exterior=0 and co.SubCodigo<>'T' and co.id<>1248  and not (co.codigo=88 and co.subcodigo='Z')  then lr.importe-lr.ImporteBloqueado else 0 end*case when co.signo=1 then 1 else -1 end) as remumilsac,  ";
            sql = sql + "			sum(case when co.signo=1 then lr.importe-lr.ImporteBloqueado else case when co.signo=2 then lr.importe*-1 else 0 end end) as netomod,  ";
            sql = sql + "			sum(case when co.haber=1 then (lr.importe-lr.ImporteBloqueado)*case when co.signo=1 then 1 else -1 end else 0 end) as totbruto, ";
            sql = sql + "			sum(case when co.prorrateable=0 and co.haber=1 and lm.tipoid<3 and (co.codigo not in (93,94,103,104,105,106,107,108,5103,71,12,21,5073,10,35,5610,951,73,89,101,102,40,22,34,201,202,203,204,205,206,207,208,209,210,211,212,610) or co.SubCodigo='Z') then lr.importe-lr.ImporteBloqueado else 0 end*case when co.signo=1 then 1 else -1 end) as remugan,  ";
            sql = sql + "			sum(case when co.prorrateable=1 and lm.tipoid<3 then lr.importe-lr.ImporteBloqueado else 0 end*case when co.signo=1 then 1 else -1 end) as remuprorrateo,  ";
            sql = sql + "			sum(case when co.signo=2 then lr.importe-lr.ImporteBloqueado else 0 end) as totdesc,  ";
            sql = sql + "			sum(case when co.codigo in (500,505,83) then lr.importe-lr.ImporteBloqueado else 0 end - case when co.codigo in (5083,5500) then abs(lr.importe) else 0 end) as totalaportes,  ";
            sql = sql + "			sum(case when co.codigo in (941,942,943,930,944,946) then lr.importe-lr.ImporteBloqueado else 0 end) as totalsindicatos,  ";
            sql = sql + "			sum(case when co.codigo in (85) then lr.importe-lr.ImporteBloqueado else 0 end) as totalseguros,  ";
            sql = sql + "			sum(case when co.codigo in (302) then lr.importe-lr.ImporteBloqueado else 0 end) as pagocuenta,  ";
            sql = sql + "			sum(case when co.codigo in (940,5940) then (lr.importe-lr.ImporteBloqueado)*case when co.codigo=940 then 1 else -1 end else 0 end) as totalobrasocial,      ";
            sql = sql + "			sum(case when co.codigo in (10001) then (lr.importe) else 0 end) as contribucionobrasocial,      ";
            sql = sql + "           sum(case when (co.codigo in (70,89) and co.subcodigo<>'B' and co.subcodigo<>'T') or (co.codigo in (10,50) and co.subcodigo in ('A','B')) then lr.importe-lr.ImporteBloqueado else 0 end) as jubilacion, ";
            sql = sql + "			sum(case when co.codigo in (73,5073) then (lr.importe-lr.ImporteBloqueado)*case when co.codigo in (73,5073) then 1 else -1 end else 0 end) as antartico,  ";
            sql = sql + "			max(isnull(pc.id,0)) as c9300, ";
            sql = sql + "			max(isnull(an.brutoantartico,0)) as brutoantarticoorigen ";
            sql = sql + "		from micpersonas20..LiquidacionesRenglones as lr  ";
            sql = sql + "			inner join micpersonas20..LiquidacionesPersonas as lp on lr.PersonaId=lp.id  ";
            sql = sql + "			inner join micpersonas20..ConceptosHaberes as co on lr.ConceptoId=co.id  ";
            sql = sql + "			inner join micpersonas20..Categorias as ca on lp.CategoriaId=ca.id  ";
            sql = sql + "			inner join micpersonas20..Escalafones as es on ca.EscalafonId=es.id  ";
            sql = sql + "			inner join micpersonas20..liquidacionesmensuales as lm on lp.liquidacionid=lm.id  ";
            sql = sql + "			inner join micpersonas20..unidades as un on lp.unidadid=un.id ";
            sql = sql + "			inner join micpersonas20..personas as pe on lp.personaid=pe.id  ";
            sql = sql + "			left outer join (select sum(l2.bruto) as brutoantartico,l2.PersonaId as personaid from MicPersonas20..LiquidacionesPersonas l2 inner join MicPersonas20..LiquidacionesMensuales m2 on l2.LiquidacionId=m2.id inner join MicPersonas20..PersonasConceptos as pc on pc.PersonaId=l2.personaid and pc.ConceptosId=1209 and pc.desde<=m2.FechaPeriodoInicio and pc.hasta>=m2.FechaPeriodoFinal and pc.FechaBaja is null where m2.id<>@liq20 group by l2.PersonaId) as an on pe.id=an.personaid ";
            sql = sql + "           left outer join (select max(pc.id) as id,pc.personaid,min(pc.desde) as desde,max(pc.hasta) as hasta from MicPersonas20..PersonasConceptos as pc where (pc.personaid=@personaid or @personaid=0) and pc.ConceptosId=1209 and pc.FechaBaja is null group by pc.personaid) as pc on pc.PersonaId=lp.personaid  and pc.desde<=lm.FechaPeriodoInicio and pc.hasta>=lm.FechaPeriodoFinal  ";
            sql = sql + "			where lp.LiquidacionId=@liq20 and co.Codigo not in (121) and lr.NoPresupuestario=0 and (lp.personaid=@personaid or @personaid=0)  ";
            sql = sql + "			group by lp.PersonaId ,un.porcentajezonamilitar,pe.porcentajezonaespecifico ";
            sql = sql + "			) as x where liquidacionid=@liq20 AND personaid=modid  ";
            int resultado=db.ExecuteNonQuery(sql, db.GetParameter("liq20", LiquidacionId, "personaid", PersonaID));

        }
        public void BorraGanancias(Int64 PersonaID, int LiquidacionId)
        {
            BaseDataAccess db = new BaseDataAccess();
            string sql = "";
            sql = sql + "delete from micpersonas20..Liquidacionesrenglones where conceptoid=7 and liquidacionid=@liq20 ";
            db.ExecuteNonQuery(sql, db.GetParameter("liq20", LiquidacionId, "personaid", PersonaID));
        }
        public ConceptosHaberesDTO CargaConceptos(LiquidacionesMensuales liquidacion)
        {
            var conceptos = new ConceptosHaberesDTO();
            conceptos.Concepto01 = Context.ConceptosHaberes.Find(51);
            conceptos.Concepto01A = Context.ConceptosHaberes.Find(1203);
            conceptos.Concepto01B = Context.ConceptosHaberes.Find(1204);
            conceptos.Concepto02 = Context.ConceptosHaberes.Find(701);
            conceptos.Concepto05 = Context.ConceptosHaberes.Find(672);
            conceptos.Concepto10 = Context.ConceptosHaberes.Find(670);
            conceptos.Concepto10A = Context.ConceptosHaberes.Find(980);
            conceptos.Concepto10T = Context.ConceptosHaberes.Find(409);
            conceptos.Concepto26 = Context.ConceptosHaberes.Find(54);
            conceptos.Concepto26A = Context.ConceptosHaberes.Find(151);
            conceptos.Concepto31 = Context.ConceptosHaberes.Find(152);
            conceptos.Concepto36 = Context.ConceptosHaberes.Find(1128);
            conceptos.Concepto48 = Context.ConceptosHaberes.Find(1165);
            conceptos.Concepto53 = Context.ConceptosHaberes.Find(1129);
            conceptos.Concepto40 = Context.ConceptosHaberes.Find(56);
            conceptos.Concepto54 = Context.ConceptosHaberes.Find(1130);
            conceptos.Concepto42 = Context.ConceptosHaberes.Find(529);
            conceptos.Concepto43 = Context.ConceptosHaberes.Find(204);
            conceptos.Concepto44 = Context.ConceptosHaberes.Find(60);
            conceptos.Concepto44A = Context.ConceptosHaberes.Find(1205);
            conceptos.Concepto61A = Context.ConceptosHaberes.Find(1206);
            conceptos.Concepto61B = Context.ConceptosHaberes.Find(261);
            conceptos.Concepto61 = Context.ConceptosHaberes.Find(698);
            conceptos.Concepto65 = Context.ConceptosHaberes.Find(261);
            conceptos.Concepto85 = Context.ConceptosHaberes.Find(105);
            conceptos.Concepto74G = Context.ConceptosHaberes.Find(704);
            conceptos.Concepto75 = Context.ConceptosHaberes.Find(155);
            conceptos.Concepto34 = Context.ConceptosHaberes.Find(153);
            conceptos.Concepto88 = Context.ConceptosHaberes.Find(156);
            conceptos.Concepto11 = Context.ConceptosHaberes.Find(1219);
            conceptos.Concepto90 = Context.ConceptosHaberes.Find(588);
            conceptos.Concepto102 = Context.ConceptosHaberes.Find(1252);
            conceptos.Concepto201 = Context.ConceptosHaberes.Find(1131);
            conceptos.Concepto202 = Context.ConceptosHaberes.Find(1132);
            conceptos.Concepto203 = Context.ConceptosHaberes.Find(1133);
            conceptos.Concepto204 = Context.ConceptosHaberes.Find(1134);
            conceptos.Concepto205 = Context.ConceptosHaberes.Find(1135);
            conceptos.Concepto206 = Context.ConceptosHaberes.Find(1136);
            conceptos.Concepto207 = Context.ConceptosHaberes.Find(1137);
            conceptos.Concepto208 = Context.ConceptosHaberes.Find(1138);
            conceptos.Concepto209 = Context.ConceptosHaberes.Find(1139);
            conceptos.Concepto210 = Context.ConceptosHaberes.Find(1140);
            conceptos.Concepto211 = Context.ConceptosHaberes.Find(1141);
            conceptos.Concepto212 = Context.ConceptosHaberes.Find(1142);
            conceptos.Concepto300 = Context.ConceptosHaberes.Find(7);
            conceptos.Concepto500 = Context.ConceptosHaberes.Find(210);
            conceptos.Concepto500T = Context.ConceptosHaberes.Find(8);
            conceptos.Concepto505 = Context.ConceptosHaberes.Find(418);
            conceptos.Concepto505B = Context.ConceptosHaberes.Find(589);
            conceptos.Concepto705 = Context.ConceptosHaberes.Find(533);
            conceptos.Concepto940 = Context.ConceptosHaberes.Find(270);
            conceptos.Concepto944 = Context.ConceptosHaberes.Find(914);
            conceptos.Concepto946 = Context.ConceptosHaberes.Find(915);
            conceptos.Concepto5300 = Context.ConceptosHaberes.Find(22);
            conceptos.Concepto10001 = Context.ConceptosHaberes.Find(848);
            conceptos.Concepto10002 = Context.ConceptosHaberes.Find(849);
            conceptos.Concepto10003 = Context.ConceptosHaberes.Find(850);
            conceptos.Concepto10004 = Context.ConceptosHaberes.Find(851);
            conceptos.Concepto10005 = Context.ConceptosHaberes.Find(852);
            conceptos.Concepto10006 = Context.ConceptosHaberes.Find(973);
            conceptos.Concepto10007 = Context.ConceptosHaberes.Find(854);
            conceptos.Concepto10008 = Context.ConceptosHaberes.Find(855);
            conceptos.Concepto10009 = Context.ConceptosHaberes.Find(856);
            conceptos.Concepto10010 = Context.ConceptosHaberes.Find(857);
            conceptos.Concepto10011 = Context.ConceptosHaberes.Find(858);
            conceptos.Concepto10012 = Context.ConceptosHaberes.Find(1215);
            conceptos.Concepto01Z = Context.ConceptosHaberes.Find(1117);
            string periodo = liquidacion.Periodo.ToString();
            if (Convert.ToInt32(liquidacion.Periodo.ToString().Substring(4, 2)) <= 6)
            {
                conceptos.PeriodoInicial = Convert.ToInt32(periodo.Substring(0, 4) + "01");
                conceptos.PeriodoFinal = Convert.ToInt32(periodo.Substring(0, 4) + "06");
                conceptos.FechaInicial = Convert.ToDateTime(conceptos.PeriodoInicial.ToString().Substring(0, 4) + "-" + conceptos.PeriodoInicial.ToString().Substring(4, 2) + "-01");
                conceptos.FechaFinal = Convert.ToDateTime(conceptos.PeriodoFinal.ToString().Substring(0, 4) + "-" + conceptos.PeriodoFinal.ToString().Substring(4, 2) + "-30");
            }
            else
            {
                conceptos.PeriodoInicial = Convert.ToInt32(liquidacion.Periodo.ToString().Substring(0, 4) + "07");
                conceptos.PeriodoFinal = Convert.ToInt32(liquidacion.Periodo.ToString().Substring(0, 4) + "12");
                conceptos.FechaInicial = Convert.ToDateTime(conceptos.PeriodoInicial.ToString().Substring(0, 4) + "-" + conceptos.PeriodoInicial.ToString().Substring(4, 2) + "-01");
                conceptos.FechaFinal = Convert.ToDateTime(conceptos.PeriodoFinal.ToString().Substring(0, 4) + "-" + conceptos.PeriodoFinal.ToString().Substring(4, 2) + "-31");
            }
            return conceptos;
        }

        public async Task GrabaBase()
        {
            await Context.SaveChangesAsync();
        }


        public bool BorraPersonas(int Id, Int64 PersonaId)
        {
            BaseDataAccess db = new BaseDataAccess();
            var persona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == Id && x.Persona.Id == PersonaId);
            if (persona!=null)
            {
                db.ExecuteNonQuery("delete from micpersonas20..liquidacionesrenglones where personaid=@id", db.GetParameter("id", persona.Id));
                db.ExecuteNonQuery("delete from micpersonas20..CertificacionesGanancias where liquidacionpersonaid=@id", db.GetParameter("id", persona.Id));
                db.ExecuteNonQuery("delete from micpersonas20..liquidacionespersonas where id=@id", db.GetParameter("id", persona.Id));
            }
            return true;
        }

        public string CargaPersonas(int LiquidacionId,int Desde,int Hasta,Int64 PersonaId)
        {
            int Id = LiquidacionId;
            var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Liquidacion.Id == Id);
            var liquidacion = Context.LiquidacionesMensuales.Find(Id);
            var liquidacionsac = Context.LiquidacionesMensuales.FirstOrDefault(x => x.Periodo == liquidacion.Periodo && x.Tipo.SAC == false);
            var personas = Context.Personas.Where(x => ((x.Categoria.Escalafon.Militar==true && liquidacion.LiquidaMilitares==true) || (x.Categoria.Escalafon.Civil==true && liquidacion.LiquidaCiviles==true) || (x.Categoria.Escalafon.Docente == true && liquidacion.LiquidaDocentes == true)) && x.NOU!=0 && x.FechaIngreso.Year>1 && (  x.Id==PersonaId || PersonaId==0) && (PersonaId>0 || x.Baja == null || x.Baja >= liquidacion.FechaPeriodoInicio || (x.FechaReincorporacion > x.BajaReal && (x.Baja==null) || x.Baja>=liquidacion.FechaPeriodoFinal)) && x.Categoria.LiquidaHaberes == true && x.Unidad != null && x.FechaIngreso != null && x.NOU > 0 && (liquidacion.Tipo.SAC==false || (x.Categoria.Aspirante==false && x.Categoria.Cadete==false) || x.Categoria.AspiranteCadeteSAC==true)).Select(x => new { Id = x.Id }).OrderBy(x => x.Id).ToArray();
            if (personas.Count()==0 && PersonaId>0)
            {
                BorraPersonas(Id, PersonaId);
                return "Error En Persona";
            }
            if (Hasta>personas.Count() && PersonaId==0)
            {
                Hasta = personas.Count()-1;
            }
            if (liquidacion.Tipo.Principal == true || liquidacion.Tipo.SAC==true || PersonaId>0)
            {
                int ano = Convert.ToInt32(liquidacion.Periodo.ToString().Substring(0, 4));
                for (int puntero = Desde; puntero <= Hasta; puntero++)
                {
                    LiquidacionesPersonas liquidacionpersona = new LiquidacionesPersonas();
                    if (PersonaId>0)
                    {
                        liquidacionpersona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Persona.Id == PersonaId && x.Liquidacion.Id == LiquidacionId);
                        if (liquidacionpersona==null)
                        {
                            PersonaId = 0;
                            liquidacionpersona = new LiquidacionesPersonas();
                        }
                        Hasta = 0;
                    }
                    var persona = Context.Personas.Find(personas[puntero].Id);
                    if (persona.TipoDocumento==null)
                    {
                        persona.TipoDocumento = Context.TiposDocumento.Find(1);
                        Context.Personas.Update(persona);
                    }
                    if (persona.Sexo==null)
                    {
                        return "Error en DNI: " + persona.DNI.ToString() + " - Sin Sexo Especificado";
                    }
                    if (persona.Categoria.Oficial == true || persona.Categoria.Suboficial == true || persona.Categoria.Escalafon.Civil==true || persona.Categoria.Escalafon.Docente==true)
                    {
                        var familiaresccd = Context.Familiares.Where(x => x.Persona.Id == persona.Id && x.FechaBaja == null && x.FechaNacimiento!=null && x.Parentesco!=null && x.NielEscolaridad!=null);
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
                                else if (familiarccd.Parentesco.Esposa == true || familiarccd.Parentesco.Padre==true)
                                {
                                    liquidacionpersona.CantidadPersonasCCD = liquidacionpersona.CantidadPersonasCCD + 1;
                                }
                            }
                        }
                    }
                    liquidacionpersona.Persona = persona;
                    liquidacionpersona.NumeroCuentaBNA = persona.CuentaBNA;
                    liquidacionpersona.Liquidacion = liquidacion;
                    liquidacionpersona.Categoria = persona.Categoria;
                    liquidacionpersona.Dependencia = persona.Dependencia;
                    liquidacionpersona.Unidad = persona.Unidad;
                    if (persona.Categoria.Escalafon.Docente==true)
                    {
                        DateTime fechaingreso = persona.FechaIngreso;

                        if (persona.AnosExtras>0)
                        {
                            fechaingreso = fechaingreso.AddYears(persona.AnosExtras * -1);
                        }
                        if (persona.MesesExtras>0)
                        {
                            fechaingreso = fechaingreso.AddMonths(persona.MesesExtras * -1);
                        }
                        if (persona.AnosDescuento > 0)
                        {
                            fechaingreso = fechaingreso.AddYears(persona.AnosExtras);
                        }
                        if (persona.MesesDescuento > 0)
                        {
                            fechaingreso = fechaingreso.AddMonths(persona.MesesExtras );
                        }
                        liquidacionpersona.Antiguedad = (ano -fechaingreso.Year) - (liquidacion.FechaPeriodoInicio.Month >= fechaingreso.Month ? 0 : 1);
                    }
                    else
                    {
                        liquidacionpersona.Antiguedad = ((persona.FechaIngreso.Month <= 6 ? (ano - persona.FechaIngreso.Year) : (ano - (persona.FechaIngreso.Year + 1))) < 0 ? 0 : persona.FechaIngreso.Month <= 6 ? (ano - persona.FechaIngreso.Year) : (ano - (persona.FechaIngreso.Year + 1)));
                        liquidacionpersona.Antiguedad = liquidacionpersona.Antiguedad + persona.AnosExtras + (persona.MesesExtras >= 6 ? 1 : 0);
                        liquidacionpersona.Antiguedad = liquidacionpersona.Antiguedad - (persona.AnosDescuento + (persona.MesesDescuento >= 6 ? 1 : 0));
                    }
                    liquidacionpersona.PorcentajeALiquidar = 100;
                    liquidacionpersona.CantidadHorasDocente = persona.CantidadHorasDocente;
                    if (persona.Baja != null && persona.BajaReal!=null)
                    {
                        if (persona.Baja < liquidacion.FechaPeriodoFinal)
                        {
                            if (liquidacion.Tipo.SAC == true)
                            {
                                if (liquidacionsac != null)
                                {
                                    if (Context.LiquidacionesRenglones.Count(x => x.Liquidacion.Id == liquidacionsac.Id && x.Persona.Persona.Id == persona.Id && x.Concepto.Codigo == 10 && (x.Concepto.SubCodigo == "A" || x.Concepto.SubCodigo == "B")) > 0)
                                    {
                                        liquidacionpersona.PorcentajeALiquidar = 0;
                                    }
                                }
                            }
                            else
                            {
                                if (persona.BajaReal <= liquidacion.FechaPeriodoInicio.AddMonths(-1))
                                {
                                    liquidacionpersona.PorcentajeALiquidar = 0;
                                }
                                else
                                {
                                    int mes = Convert.ToDateTime(persona.BajaReal).Month;
                                    int dia = Convert.ToDateTime(persona.BajaReal).Day;
                                    if (((mes == 1 || mes == 3 || mes == 5 || mes == 7 || mes == 8 || mes == 10 || mes == 12) && dia == 31) || ((mes == 4 || mes == 6 || mes == 9 || mes == 11) && dia == 30) || (mes == 2 && dia >= 28))
                                    {
                                        liquidacionpersona.PorcentajeALiquidar = 100;
                                    }
                                    else
                                    {
                                        liquidacionpersona.PorcentajeALiquidar = (Convert.ToDateTime(persona.BajaReal).Day - 1) / Convert.ToDecimal(0.3);
                                    }
                                }
                            }
                        }
                    }
                    if (liquidacionpersona.DiasProporcionales>0)
                    {
                        liquidacionpersona.PorcentajeALiquidar = (liquidacionpersona.PorcentajeALiquidar/30)*100;
                    }
                    if(persona.FechaIngreso>liquidacion.FechaPeriodoInicio && persona.FechaIngreso<liquidacion.FechaPeriodoFinal && liquidacion.Tipo.Principal==true)
                    {
                        decimal porcentajeanterior = liquidacionpersona.PorcentajeALiquidar+Convert.ToDecimal((3.3333));
                        liquidacionpersona.PorcentajeALiquidar = (Convert.ToDecimal((30 - persona.FechaIngreso.Day)) / Convert.ToDecimal( 0.3))-(100-porcentajeanterior);
                    }
                    if (PersonaId>0)
                    {
                        Context.LiquidacionesPersonas.Update(liquidacionpersona);
                        Context.LiquidacionesRenglones.RemoveRange(Context.LiquidacionesRenglones.Where(x => x.Persona.Persona.Id == PersonaId && x.Liquidacion.Id==LiquidacionId));
                    }
                    else
                    {
                        Context.LiquidacionesPersonas.Add(liquidacionpersona);
                    }
                }
            }
            else
            {
                if (PersonaId > 0)
                {
                    Context.LiquidacionesRenglones.RemoveRange(Context.LiquidacionesRenglones.Where(x => x.Persona.Persona.Id == PersonaId && x.Liquidacion.Id == LiquidacionId));
                }
            }
            Context.SaveChanges();
            return "ok";
        }
        public void CargaQR(int LiquidacionId, int Desde, int Hasta, Int64 PersonaId)
        {
            int Id = LiquidacionId;
            var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Liquidacion.Id == Id);
            var liquidacion = Context.LiquidacionesMensuales.Find(Id);
            var personas = Context.LiquidacionesPersonas.Where(x=>x.Liquidacion.Id==LiquidacionId).Select(x => new { Id = x.Id }).OrderBy(x => x.Id).ToArray();
            if (Hasta > personas.Count() && PersonaId == 0)
            {
                Hasta = personas.Count() - 1;
            }
            int ano = Convert.ToInt32(liquidacion.Periodo.ToString().Substring(0, 4));
            for (int puntero = Desde; puntero <= Hasta; puntero++)
            {
                var liquidacionpersona = Context.LiquidacionesPersonas.Find(personas[puntero].Id);
                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                var stream = new MemoryStream();
                var QRHash = common.Encrypt(liquidacionpersona.Persona.Id.ToString() + DateTime.Now.ToString(), "MIC");
                QRCodeData qrCodeData = qrGenerator.CreateQrCode("https://haberes20.cge.mil.ar/api/intranetea/_validarecibo?token=" + QRHash, QRCodeGenerator.ECCLevel.Q);
                QRCode qrCode = new QRCode(qrCodeData);
                Bitmap qrCodeImage = qrCode.GetGraphic(20);
                qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);
                liquidacionpersona.QR = stream.ToArray();
                liquidacionpersona.Token = QRHash;
                liquidacionpersona.NumeroRecibo = puntero;
                Context.LiquidacionesPersonas.Update(liquidacionpersona);
            }
            Context.SaveChanges();
        }
        public bool CalculaRangoLista(List<Int64> lista, LiquidacionesMensuales liquidacion, IQueryable<ConceptosHaberes> Conceptos, List<EscalasConceptos> escalas, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, List<EscalasAntiguedadDocentes> EscalasAntiguedad, LiquidacionesMensuales liquidacionanterior, List<TablaGanancias> tablaganancias)
        {
            DateTime fechaliquidacion = Convert.ToDateTime(liquidacion.Periodo.ToString().Substring(4, 2) + "/01/" + liquidacion.Periodo.ToString().Substring(0, 4));
            var embargosactivar = Context.PersonasEmbargos.Where(x => (x.FechaBaja == null) && x.Tipo.NoDescuenta == false && x.Tipo.Ejecutivo == true && Convert.ToInt16(Convert.ToDateTime(x.Desde).Year) == 2099).OrderBy(x => x.SubCuenta);
            var embargosactivos = Context.PersonasEmbargos.Where(x => (x.FechaBaja == null) && x.Tipo.NoDescuenta == false && x.Tipo.Ejecutivo == true && (x.Desde <= liquidacion.FechaPeriodoInicio || x.Desde == null) && (x.Hasta >= liquidacion.FechaPeriodoFinal || x.Hasta == null));
            var embargos = Context.PersonasEmbargos.Where(x => x.Tipo.NoDescuenta == false && x.FechaBaja == null && (x.Desde <= liquidacion.FechaPeriodoInicio || x.Desde == null) && (x.Hasta >= liquidacion.FechaPeriodoFinal || x.Hasta == null) && (x.Tipo.Bruto == true || x.Tipo.Concepto01 == true) && (x.Persona.QuiebraHasta == null || x.Persona.QuiebraHasta < DateTime.Now || x.Tipo.NoDescuentaQuiebras == false)).OrderBy(x => x.Persona.Id).ThenBy(x => x.SubCuenta).ToList();
            var tablasac = new List<liquidacionesPersonasSacDTO>();
            var bloqueos = Context.Bloqueos.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Concepto != null).ToList();
            var Fondos3ros = Context.DescuentosMensualesRenglones.Where(x => x.Cabecera.FechaHoraAprobacion != null && x.Cabecera.Liquidacion.Periodo == liquidacion.Periodo && (liquidacion.Tipo.SAC == false || x.ConceptoDescuento.ConceptoHaber.SAC == true)).OrderBy(x => x.ConceptoDescuento.ConceptoHaber.Prioridad);
            var Descuentos = Context.DescuentosMensualesRenglones.Where(x => x.Cabecera.FechaHoraAprobacion != null && x.Cabecera.Liquidacion.Periodo == liquidacion.Periodo && (liquidacion.Tipo.SAC == false || x.ConceptoDescuento.ConceptoHaber.SAC == true)).OrderBy(x => x.ConceptoDescuento.ConceptoHaber.Prioridad);
            var escalasAlquileres = Context.EscalasAlquileres.Where(x => x.Desde <= liquidacion.Periodo && x.Hasta >= liquidacion.Periodo).ToList();
            for (int puntero = 0; puntero < lista.Count(); puntero++)
            {
                var persona = Context.LiquidacionesPersonas.Find(lista[puntero]);
                int tipobaja = 0;
                if (persona.Persona.Baja != null && persona.Persona.TipoBaja != null)
                {
                    tipobaja = persona.Persona.TipoBaja.Id;
                }
                if (persona != null && tipobaja != 18)
                {
                    var ConceptosPersona = Context.PersonasConceptos.Where(x => x.FechaBaja == null && x.Persona.Id == persona.Persona.Id && (x.Desde <= liquidacion.FechaPeriodoFinal || x.Desde == null) && (x.Hasta >= liquidacion.FechaPeriodoInicio || x.Hasta == null)).ToList();
                    Context.LiquidacionesRenglones.RemoveRange(Context.LiquidacionesRenglones.Where(x => x.Persona.Id == persona.Id));
                    Context.LiquidacionesRenglones.AddRange(LiquidaIndividual(persona, liquidacion, Conceptos.ToList(), ConceptosPersona, escalas, ConceptosTotales, EscalasCategorias, EscalasAntiguedad, liquidacionanterior, tablaganancias, embargos.Where(x => x.Persona.DNI == persona.Persona.DNI).ToList(), embargosactivar.FirstOrDefault(x => x.Persona.Id == persona.Persona.Id), embargosactivos.FirstOrDefault(x => x.Persona.Id == persona.Persona.Id), tablasac, bloqueos, Fondos3ros, Descuentos));
                }
            }
            Context.SaveChanges();
            return true;
        }

        public bool CalculaRango(IQueryable<LiquidacionesPersonas> personas, LiquidacionesMensuales liquidacion, IQueryable<ConceptosHaberes> Conceptos, List<EscalasConceptos> escalas, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, List<EscalasAntiguedadDocentes> EscalasAntiguedad,int Desde,int Hasta,LiquidacionesMensuales liquidacionanterior,List<TablaGanancias> tablaganancias)
        {
            DateTime fechaliquidacion = Convert.ToDateTime(liquidacion.Periodo.ToString().Substring(4, 2) + "/01/" + liquidacion.Periodo.ToString().Substring(0, 4));
            var listapersonas = personas.Select(x=> new {Id=x.Id }).ToArray();
            long personaid = 0;
            long personadni = 0;
            if (listapersonas.Count() == 1)
            {
                personaid = personas.FirstOrDefault().Persona.Id;
                personadni = personas.FirstOrDefault().Persona.DNI;
            }
            var embargosactivar = Context.PersonasEmbargos.Where(x => (x.FechaBaja==null && x.Persona.DNI == personadni || personadni == 0) && x.Tipo.NoDescuenta == false && x.Tipo.Ejecutivo == true && Convert.ToInt16(Convert.ToDateTime(x.Desde).Year) == 2099).OrderBy(x=>x.SubCuenta);
            var embargosactivos = Context.PersonasEmbargos.Where(x => (x.FechaBaja==null && x.Persona.DNI == personadni || personadni == 0) && x.Tipo.NoDescuenta == false && x.Tipo.Ejecutivo == true && (x.Desde <= liquidacion.FechaPeriodoInicio || x.Desde == null) && (x.Hasta >= liquidacion.FechaPeriodoFinal || x.Hasta == null));
            var embargos = Context.PersonasEmbargos.Where(x => (x.Persona.DNI == personadni || personaid == 0) && x.Tipo.NoDescuenta == false && x.FechaBaja == null && (x.Desde <= liquidacion.FechaPeriodoInicio || x.Desde == null) && (x.Hasta >= liquidacion.FechaPeriodoFinal || x.Hasta == null) && (x.Tipo.Bruto == true || x.Tipo.Concepto01 == true) && (x.Persona.QuiebraHasta == null || x.Persona.QuiebraHasta < DateTime.Now || x.Tipo.NoDescuentaQuiebras==false)).OrderBy(x=>x.Persona.Id).ThenBy(x=>x.SubCuenta).ToList();
            var tablasac = new List<liquidacionesPersonasSacDTO>();
            var bloqueos = Context.Bloqueos.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Concepto != null).ToList();
            var Fondos3ros = Context.DescuentosMensualesRenglones.Where(x => (x.Persona.Id==personaid || personaid==0) && x.Cabecera.FechaHoraAprobacion != null && x.Cabecera.Liquidacion.Periodo == liquidacion.Periodo  && (liquidacion.Tipo.SAC == false || x.ConceptoDescuento.ConceptoHaber.SAC == true)).OrderBy(x => x.ConceptoDescuento.ConceptoHaber.Prioridad);
            var Descuentos = Context.DescuentosMensualesRenglones.Where(x => (x.Prestamo.Persona.Id == personaid || personaid == 0) && x.Cabecera.FechaHoraAprobacion != null && x.Cabecera.Liquidacion.Periodo == liquidacion.Periodo && (liquidacion.Tipo.SAC == false || x.ConceptoDescuento.ConceptoHaber.SAC == true)).OrderBy(x => x.ConceptoDescuento.ConceptoHaber.Prioridad);
            var escalasAlquileres=Context.EscalasAlquileres.Where(x => x.Desde<= liquidacion.Periodo && x.Hasta>=liquidacion.Periodo).ToList();
            if (liquidacion.Tipo.SAC == true)
            {
                tablasac = Context.LiquidacionesPersonas
                    .Where(x => (x.Persona.Id == personaid || personaid == 0) && x.PorcentajeALiquidar>0 && x.Liquidacion.Tipo.Principal == true && x.Liquidacion.Periodo >= ConceptosTotales.PeriodoInicial && x.Liquidacion.Periodo <= ConceptosTotales.PeriodoFinal)
                    .GroupBy(x => x.Persona.Id)
                    .Select(z => new liquidacionesPersonasSacDTO { Bruto = z.Max(x => x.BrutoSAC * 100 / x.PorcentajeALiquidar), BrutoSAC = z.Sum(x => x.Liquidacion.Periodo == liquidacion.Periodo ? x.SAC : 0), PersonaId = z.Key })
                    .ToList();
            }
            for (int puntero=Desde;puntero<=Hasta;puntero++)
            {
                var persona = Context.LiquidacionesPersonas.Find(listapersonas[puntero].Id);
                int tipobaja = 0;
                if (persona.Persona.Baja!=null && persona.Persona.TipoBaja!=null)
                {
                    tipobaja = persona.Persona.TipoBaja.Id;
                }
                if (persona!=null && tipobaja!=18)
                {
                    var ConceptosPersona = Context.PersonasConceptos.Where(x => x.FechaBaja == null && x.Persona.Id == persona.Persona.Id && (x.Desde <= liquidacion.FechaPeriodoFinal || x.Desde == null) && (x.Hasta >= liquidacion.FechaPeriodoInicio || x.Hasta == null)).ToList();
                        Context.LiquidacionesRenglones.AddRange(LiquidaIndividual(persona, liquidacion, Conceptos.ToList(), ConceptosPersona, escalas, ConceptosTotales, EscalasCategorias, EscalasAntiguedad, liquidacionanterior, tablaganancias,embargos.Where(x=>x.Persona.DNI==persona.Persona.DNI).ToList(),embargosactivar.FirstOrDefault(x=>x.Persona.Id==persona.Persona.Id),embargosactivos.FirstOrDefault(x=>x.Persona.Id==persona.Persona.Id),tablasac,bloqueos,Fondos3ros,Descuentos));
                }
            }
            Context.SaveChanges();
            return true;
        }
        public bool LiquidaCCD(int Id, Int64 PersonaID)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(Id);
            int liquidacionpersonas = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == Id);
            var renglones = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == Id && (x.Persona.Id == PersonaID || PersonaID == 0));
            Context.LiquidacionesRenglones.RemoveRange(renglones);
            Context.SaveChanges();
            var personasfamilia = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == Id && (x.Id == PersonaID || PersonaID == 0)).ToList();
            var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == Id && (x.Id == PersonaID || PersonaID == 0));
            bool actualizafamiliares = true;
            if (CompruebaConexionDGP()==false)
            {
                actualizafamiliares=false;
            }
            for (int xx=0;xx<personasfamilia.Count();xx++)
            {
                var Personaactualiza = personasfamilia[xx];
                if (Personaactualiza.NoCorrespondeCCD == false)
                {
                    if(actualizafamiliares==true)
                    {
                        ActualizaFamiliares(Personaactualiza.Persona);
                    }
                    var familiaresccd = Context.Familiares.Where(x => x.Persona.Id == Personaactualiza.Persona.Id && x.FechaBaja == null && x.Convive==true);
                    Personaactualiza.CantidadPersonasCCD = 1;
                    foreach (var familiarccd in familiaresccd)
                    {
                        if (familiarccd.ConEmbargo == false)
                        {
                            if (familiarccd.Discapacidad == true)
                            {
                                Personaactualiza.CantidadPersonasCCD = Personaactualiza.CantidadPersonasCCD + 1;
                            }
                            else if (familiarccd.Parentesco.Hijo == true && common.Edad(Convert.ToDateTime(familiarccd.FechaNacimiento)) < 21)
                            {
                                Personaactualiza.CantidadPersonasCCD = Personaactualiza.CantidadPersonasCCD + 1;
                            }
                            else if (familiarccd.Parentesco.Hijo == true && common.Edad(Convert.ToDateTime(familiarccd.FechaNacimiento)) < 26 && (familiarccd.NielEscolaridad.Id == 4 || familiarccd.NielEscolaridad.Id == 5))
                            {
                                Personaactualiza.CantidadPersonasCCD = Personaactualiza.CantidadPersonasCCD + 1;
                            }
                            else if (familiarccd.Parentesco.Esposa == true || familiarccd.Parentesco.Padre == true)
                            {
                                Personaactualiza.CantidadPersonasCCD = Personaactualiza.CantidadPersonasCCD + 1;
                            }
                        }
                    }
                    Personaactualiza.Persona.CantidadPersonasCCD = Personaactualiza.CantidadPersonasCCD;
                    Context.Personas.Update(Personaactualiza.Persona);
                    Context.LiquidacionesPersonas.Update(Personaactualiza);
                    Context.SaveChanges();
                }
            }
            foreach (var persona in personas)
            {
                if (persona.NoCorrespondeCCD==false)
                {
                    Context.LiquidacionesRenglones.AddRange(LiquidaIndividualCCD(persona, liquidacion));
                }
            }
            Context.SaveChanges();
            return true;
        }

        public bool Liquida1305(int Id)
        {
            var liquidacion = Context.LiquidacionesMensuales.Find(Id);
            int liquidacionpersonas = Context.LiquidacionesPersonas.Count(x => x.Liquidacion.Id == Id);
            var renglones = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == Id);
            Context.LiquidacionesRenglones.RemoveRange(renglones);
            Context.SaveChanges();
            var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == Id);
            foreach (var persona in personas)
            {
                Context.LiquidacionesRenglones.AddRange(LiquidaIndividual1305(persona, liquidacion));
            }
            Context.SaveChanges();
            return true;
        }

          public List<LiquidacionesRenglones> LiquidaIndividual(LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, List<ConceptosHaberes> conceptos, List<PersonasConceptos> conceptospersona, List<EscalasConceptos> escalas, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, List<EscalasAntiguedadDocentes> EscalasAntiguedad,LiquidacionesMensuales liquidacionanterior,List<TablaGanancias> tablaganancias,List<PersonasEmbargos> embargos,PersonasEmbargos embargosadtivar,PersonasEmbargos embargosactivos,List<liquidacionesPersonasSacDTO> tablasac,List<Bloqueos> bloqueos,IOrderedQueryable<DescuentosMensualesRenglones> Fondos3ros, IOrderedQueryable<DescuentosMensualesRenglones> Descuentos)
        {
            List<LiquidacionesRenglones> Renglones = new List<LiquidacionesRenglones>();
            try
            {
                ValoresLiquidacionDTO ValoresLiquidacion = new ValoresLiquidacionDTO();
                if (persona.Persona.Categoria.Escalafon.Tipo.Militar == true)
                {
                    Renglones = LiquidaMilitar(persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion, conceptospersona, liquidacionanterior, tablaganancias,embargos,embargosadtivar,embargosactivos, tablasac,bloqueos, Fondos3ros,Descuentos);
                }
                if (persona.Persona.Categoria.Escalafon.Tipo.Docente == true)
                {
                    Renglones = LiquidaDocente(persona, liquidacion, conceptos, conceptospersona, escalas, ConceptosTotales, EscalasCategorias, EscalasAntiguedad, ValoresLiquidacion, liquidacionanterior, tablaganancias, embargos, embargosadtivar, embargosactivos, tablasac, bloqueos,Fondos3ros,Descuentos);
                }
                if (persona.Persona.Categoria.Escalafon.Tipo.Civil == true)
                {
                    Renglones = LiquidaCivil(persona, liquidacion, conceptos, conceptospersona, escalas, ConceptosTotales, EscalasCategorias, EscalasAntiguedad, ValoresLiquidacion, liquidacionanterior, tablaganancias, embargos, embargosadtivar, embargosactivos, tablasac,bloqueos, Fondos3ros,Descuentos);
                }
                if (persona.Persona.Categoria.Escalafon.Tipo.PCI == true)
                {
                    // Renglones = LiquidaPCI(persona, liquidacion,ValoresLiquidacion);
                }
            }
            catch (Exception err)
            {
                persona.Observaciones = err.Message;
                Context.LiquidacionesPersonas.Update(persona);
            }
            int moneda = 1;
            if (persona.Categoria.Oficial == true || persona.Categoria.Suboficial == true)
            {
                var exterior = Context.PersonasExterior.FirstOrDefault(x => x.Persona.Id == persona.Persona.Id && x.FinalizaHaberesMonedaExtranjera >= liquidacion.FechaPeriodoInicio && x.FechaBaja == null);
                if (exterior != null)
                {
                    moneda = 3;
                }
            }
            foreach (var renglon in Renglones)
            {
                if (renglon.Concepto.Exterior==true)
                {
                    renglon.Moneda = 3;
                }
                else
                {
                    renglon.Moneda = moneda;
                }
                if (renglon.Concepto.Codigo==34 || renglon.Concepto.Codigo==5034)
                {
                    renglon.ClasificadorGastos = Context.ClasificadorGastos.Find(857);
                }
            }
            return Renglones;
        }

        public void grabaerror(LiquidacionesPersonas persona,string error)
        {
            LiquidacionesErrores nuevoerror = new LiquidacionesErrores();
            nuevoerror.Liquidacion = persona.Liquidacion;
            nuevoerror.Personas = persona.Persona;
            nuevoerror.FechaHora = DateTime.Now;
            nuevoerror.Error = error;
            Context.LiquidacionesErrores.Add(nuevoerror);
        }

        public List<LiquidacionesRenglones> LiquidaMilitar(LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales,IQueryable<EscalasRenglones> EscalasCategorias,ValoresLiquidacionDTO ValoresLiquidacion, List<PersonasConceptos> conceptospersona,LiquidacionesMensuales liquidacionanterior, List<TablaGanancias> tablaganancias,List<PersonasEmbargos> embargos,PersonasEmbargos embargosactivar,PersonasEmbargos embargosactivos, List<liquidacionesPersonasSacDTO> tablasac, List<Bloqueos> bloqueos,IOrderedQueryable<DescuentosMensualesRenglones> Fondos3ros, IOrderedQueryable<DescuentosMensualesRenglones> Descuentos)
        {
            string error = null;
            var variables = Context.PersonasConceptos.Where(x => x.Persona.Id == persona.Persona.Id && (x.Desde <= liquidacion.FechaAperturaSubida || x.Desde==null)  && (x.Hasta >= liquidacion.FechaAperturaSubida || x.Hasta==null) && x.FechaBaja == null && x.Conceptos.Exterior==false).OrderBy(x => x.Conceptos.Signo).ThenBy(x => x.Conceptos.Codigo);
            List<LiquidacionesRenglones> Renglones = new List<LiquidacionesRenglones>();
            if (liquidacion.Tipo.SAC == true)
            {
                decimal maximo = 0;
                var maximoperiodo = tablasac.FirstOrDefault(x => x.PersonaId == persona.Persona.Id);
                if (maximoperiodo == null)
                {
                    return Renglones;
                }
                if (maximoperiodo.BrutoSAC>0 && persona.Persona.Baja!=null)
                {
                    return Renglones;
                }
                maximo = maximoperiodo.Bruto;
                CalculaMilitar010(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion, maximo,error);
                if (error != null)
                {
                    grabaerror(persona, error);
                }
                ProcesaBloqueos(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales, conceptospersona, liquidacionanterior, tablaganancias, error,bloqueos);
                CargaDescuentosDeLey(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales, conceptospersona, liquidacionanterior, tablaganancias,error);
                if (error != null)
                {
                    grabaerror(persona, error);
                }
                if (liquidacion.LiquidaEmbargos==true)
                {
                    if ((persona.LiquidaEmbargos == true || liquidacion.Tipo.Id != 2))
                    {
                        CalculaEmbargosMilitaresBruto(Renglones, persona, liquidacion, ValoresLiquidacion, embargos, embargosactivar, embargosactivos, error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                    }
                }
                CalculaConceptosFijosHaber(Renglones, persona, liquidacion, conceptospersona, ValoresLiquidacion, EscalasCategorias, error);
                if (error != null)
                {
                    grabaerror(persona, error);
                }
                if (liquidacion.LiquidaDescuentos==true && liquidacion.Tipo.Id!=2)
                {
                    CalculaConceptosFijosDescuento(Renglones, persona, liquidacion, conceptospersona, ValoresLiquidacion, EscalasCategorias, liquidacionanterior, ConceptosTotales, error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                    CargaDescuentos(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales, conceptospersona, false, error, Fondos3ros, Descuentos);
                }
                if (error != null)
                {
                    grabaerror(persona, error);
                }
                if (liquidacion.LiquidaEmbargos==true)
                {
                    if (persona.LiquidaEmbargos == true || liquidacion.Tipo.Id != 2)
                    {
                        CalculaEmbargosMilitaresNeto(Renglones, persona, liquidacion, ValoresLiquidacion, conceptospersona, error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                    }
                }
                if (persona.Categoria.Clero == true)
                {
                    CargaContribucionesPatronalesCiviles(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales, error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                }
                else
                {
                    CargaContribucionesPatronalesMilitares(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales,error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                }
            }
            else
            {
                if (persona.Persona.BajaReal != null && (persona.Persona.BajaReal>persona.Persona.FechaReincorporacion || persona.Persona.FechaReincorporacion==null) && (liquidacion.Tipo.Principal == true || persona.LiquidaHaberesComplementaria == true))
                {
                    if (persona.Persona.BajaReal<=liquidacion.FechaPeriodoFinal && (persona.Persona.FechaReincorporacion==null || persona.Persona.FechaReincorporacion<persona.Persona.BajaReal))
                    {
                            if ((conceptospersona.Count(x => (x.Liquidacion==null || x.Liquidacion.Tipo.Principal==true) && x.Hasta>=liquidacion.FechaPeriodoInicio.AddMonths(-2) && x.FechaBaja == null && x.Autorizado != null && x.Anulaconcepto == false && (x.Conceptos.Codigo == 10 && x.Conceptos.SubCodigo=="T")) == 0) || persona.Persona.PagarSACUltimaLiquidacion == true)
                            {
                                if (liquidacion.Tipo.Principal == true || persona.LiquidaHaberesComplementaria == true)
                            {
                                CalculaMilitar001(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion,error);
                                if (error != null)
                                {
                                    grabaerror(persona, error);
                                }
                                CalculaMilitar042(Renglones, persona, liquidacion, ConceptosTotales, ValoresLiquidacion,error);
                                if (error != null)
                                {
                                    grabaerror(persona, error);
                                }
                                CalculaMilitar043(Renglones, persona, liquidacion, ConceptosTotales, ValoresLiquidacion,error);
                                if (error != null)
                                {
                                    grabaerror(persona, error);
                                }
                                CalculaMilitar044(Renglones, persona, liquidacion, ConceptosTotales, ValoresLiquidacion,error);
                                if (error != null)
                                {
                                    grabaerror(persona, error);
                                }
                                CalculaMilitar034(Renglones, persona, liquidacion, ConceptosTotales, ValoresLiquidacion, error);
                                if (error != null)
                                {
                                    grabaerror(persona, error);
                                }
                                CalculaMilitar040(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion,error);
                                if (error != null)
                                {
                                    grabaerror(persona, error);
                                }
                                CalculaMilitar010Baja(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion,error);
                                if (error != null)
                                {
                                    grabaerror(persona, error);
                                }
                                if ((persona.Unidad.PorcentajeZonaMilitar > 0 || persona.Persona.PorcentajeZonaEspecifico > 0) && persona.Persona.CorrespondeZonaIntegrada==false)
                                {
                                    CalculaMilitar061(Renglones, persona, liquidacion, ConceptosTotales, ValoresLiquidacion, EscalasCategorias,error);
                                    if (error != null)
                                    {
                                        grabaerror(persona, error);
                                    }
                                }
                            }
                        }
                        CalculaConceptosFijosHaber(Renglones, persona, liquidacion, conceptospersona, ValoresLiquidacion, EscalasCategorias,error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                        AnulaConceptosHaber(Renglones, persona, liquidacion, conceptospersona, ValoresLiquidacion, EscalasCategorias,error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                        if (liquidacion.Tipo.Principal==true || persona.LiquidaDescuentosDeLey==true || persona.LiquidaHaberesComplementaria==true)
                        {
                            if (persona.Persona.SituacionEspecial==true && persona.Persona.TipoSituacionEspecial!=null)
                            {
                                CalculaSituacionEspecial(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales, conceptospersona, liquidacionanterior,error);
                                if (error != null)
                                {
                                    grabaerror(persona, error);
                                }
                            }
                            ProcesaBloqueos(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales, conceptospersona, liquidacionanterior, tablaganancias, error, bloqueos);
                            CargaDescuentosDeLey(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales, conceptospersona,liquidacionanterior,tablaganancias,error); if (error != null)
                            {
                                grabaerror(persona, error);
                            }
                        }
                        CalculaConceptosAscensos(Renglones, persona, liquidacion, conceptospersona, ValoresLiquidacion, EscalasCategorias, liquidacionanterior, ConceptosTotales,error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                        if(liquidacion.LiquidaEmbargos==true)
                        {
                            if (persona.LiquidaEmbargos == true || liquidacion.Tipo.Id != 2)
                            {
                                CalculaEmbargosMilitaresBruto(Renglones, persona, liquidacion, ValoresLiquidacion, embargos, embargosactivar, embargosactivos, error);
                                if (error != null)
                                {
                                    grabaerror(persona, error);
                                }
                            }
                        }
                        if (liquidacion.LiquidaDescuentos == true)
                        {
                            if ((liquidacion.Tipo.Principal == false && persona.LiquidaDescuentosEntidades == true) || (persona.Persona.BajaReal > liquidacion.FechaPeriodoInicio && liquidacion.Tipo.Principal == true))
                            {
                                CalculaConceptosFijosDescuento(Renglones, persona, liquidacion, conceptospersona, ValoresLiquidacion, EscalasCategorias, liquidacionanterior, ConceptosTotales, error);
                                if (error != null)
                                {
                                    grabaerror(persona, error);
                                }
                            }
                            else
                            {
                                CalculaConceptosFijosDescuentoBaja(Renglones, persona, liquidacion, conceptospersona, ValoresLiquidacion, EscalasCategorias, liquidacionanterior, ConceptosTotales, error);
                                if (error != null)
                                {
                                    grabaerror(persona, error);
                                }
                            }
                            AnulaConceptosDescuento(Renglones, persona, liquidacion, conceptospersona, ValoresLiquidacion, EscalasCategorias, error);
                            if (error != null)
                            {
                                grabaerror(persona, error);
                            }
                        }
                        if (liquidacion.LiquidaEmbargos==true)
                        {
                            if (persona.LiquidaEmbargos == true || liquidacion.Tipo.Id != 2)
                            {
                                CalculaEmbargosMilitaresNeto(Renglones, persona, liquidacion, ValoresLiquidacion, conceptospersona, error);
                                if (error != null)
                                {
                                    grabaerror(persona, error);
                                }
                            }
                        }
                        if (liquidacion.LiquidaDescuentos==true && liquidacion.Tipo.Id!=2)
                        {
                            CargaDescuentos(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales, conceptospersona, true, error, Fondos3ros, Descuentos);
                            if (error != null)
                            {
                                grabaerror(persona, error);
                            }
                        }
                        if (persona.Categoria.Clero==true)
                        {
                            CargaContribucionesPatronalesCiviles(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales,error);
                            if (error != null)
                            {
                                grabaerror(persona, error);
                            }
                        }
                        else
                        {
                            CargaContribucionesPatronalesMilitares(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales,error);
                            if (error != null)
                            {
                                grabaerror(persona, error);
                            }
                        }
                        return Renglones;
                    }
                }
                if (liquidacion.Tipo.Principal==true || persona.LiquidaHaberesComplementaria==true)
                {
                    CalculaMilitar001(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion,error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                    CalculaMilitar042(Renglones, persona, liquidacion, ConceptosTotales, ValoresLiquidacion,error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                    CalculaMilitar043(Renglones, persona, liquidacion, ConceptosTotales, ValoresLiquidacion,error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                    if (ValoresLiquidacion.Bruto < liquidacion.Escala.ValorSMVM && (persona.Categoria.Cadete == true || persona.Categoria.Aspirante == true))
                    {
                        CalculaMilitar075(Renglones, persona, liquidacion, ConceptosTotales, ValoresLiquidacion, EscalasCategorias,error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                    }
                    CalculaMilitar044(Renglones, persona, liquidacion, ConceptosTotales, ValoresLiquidacion,error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                    CalculaMilitar034(Renglones, persona, liquidacion, ConceptosTotales, ValoresLiquidacion, error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                    CalculaMilitar040(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion,error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                    if ((persona.Unidad.PorcentajeZonaMilitar == 0 && (persona.Persona.PorcentajeZonaEspecifico == 0 || persona.Persona.HastaZonaEspecifica<liquidacion.FechaPeriodoInicio) || persona.Unidad.PorcentajeRegfrigerioEspecifico>0) && (persona.Persona.PasivadDesde == null || persona.Persona.PasivadDesde > liquidacion.FechaPeriodoFinal) && (persona.Persona.PasivaHasta == null || persona.Persona.PasivaHasta < liquidacion.FechaPeriodoInicio)
                        && (persona.Persona.ComisionDesde == null || persona.Persona.ComisionDesde > liquidacion.FechaPeriodoFinal) && (persona.Persona.ComisionHasta == null || persona.Persona.ComisionHasta < liquidacion.FechaPeriodoInicio)
                        && (persona.Persona.DisponibilidadDesde == null || persona.Persona.DisponibilidadDesde > liquidacion.FechaPeriodoFinal) && (persona.Persona.DisponibidadHasta == null || persona.Persona.DisponibidadHasta < liquidacion.FechaPeriodoInicio)
                        && (persona.Persona.LicenciaDesde == null || persona.Persona.LicenciaDesde > liquidacion.FechaPeriodoFinal) && (persona.Persona.LicenciaHasta == null || persona.Persona.LicenciaHasta < liquidacion.FechaPeriodoInicio))
                    {
                        CalculaMilitar102(Renglones, persona, liquidacion, ConceptosTotales, ValoresLiquidacion, EscalasCategorias, error);
                    }
                }
                CalculaConceptosFijosHaber(Renglones, persona, liquidacion, conceptospersona, ValoresLiquidacion,EscalasCategorias,error);
                if (error != null)
                {
                    grabaerror(persona, error);
                }
                if (liquidacion.Tipo.Principal == true || persona.LiquidaHaberesComplementaria == true)
                {
                    if ((persona.Unidad.PorcentajeZonaMilitar > 0 || persona.Persona.PorcentajeZonaEspecifico > 0) && persona.Persona.CorrespondeZonaIntegrada == false)
                    {
                        CalculaMilitar061(Renglones, persona, liquidacion, ConceptosTotales, ValoresLiquidacion, EscalasCategorias,error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                    }
                }
                AnulaConceptosHaber(Renglones, persona, liquidacion, conceptospersona, ValoresLiquidacion, EscalasCategorias,error);
                if (error != null)
                {
                    grabaerror(persona, error);
                }
                if (persona.Persona.SituacionEspecial == true && persona.Persona.TipoSituacionEspecial!=null)
                {
                    CalculaSituacionEspecial(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales, conceptospersona, liquidacionanterior,error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                }
                if (liquidacion.Tipo.Principal==true || persona.LiquidaDescuentosDeLey==true || persona.LiquidaHaberesComplementaria==true)
                {
                    ProcesaBloqueos(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales, conceptospersona, liquidacionanterior, tablaganancias, error, bloqueos);
                    CargaDescuentosDeLey(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales, conceptospersona,liquidacionanterior,tablaganancias,error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                }
                CalculaConceptosAscensos(Renglones, persona, liquidacion, conceptospersona, ValoresLiquidacion, EscalasCategorias, liquidacionanterior, ConceptosTotales,error);
                if (error != null)
                {
                    grabaerror(persona, error);
                }
                if (liquidacion.LiquidaEmbargos==true)
                {
                    if (persona.LiquidaEmbargos == true || liquidacion.Tipo.Id != 2)
                    {
                        CalculaEmbargosMilitaresBruto(Renglones, persona, liquidacion, ValoresLiquidacion, embargos, embargosactivar, embargosactivos, error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                    }
                }
                if (liquidacion.LiquidaDescuentos==true)
                {
                    CalculaConceptosFijosDescuento(Renglones, persona, liquidacion, conceptospersona, ValoresLiquidacion, EscalasCategorias, liquidacionanterior, ConceptosTotales, error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                    if ((liquidacion.Tipo.Principal == true || persona.LiquidaDescuentosEntidades == true) && liquidacion.Tipo.Id!=2)
                    {
                        CargaDescuentos(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales, conceptospersona, false, error, Fondos3ros, Descuentos);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                    }
                    if ((liquidacion.Tipo.Principal == true || persona.LiquidaHaberesComplementaria == true) && (persona.Persona.QuiebraHasta == null || persona.Persona.QuiebraHasta < DateTime.Now))
                    {
                        CargaComisionesArmas(Renglones, persona, liquidacion, ValoresLiquidacion, EscalasCategorias, error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                    }
                }
            }
            AnulaConceptosDescuento(Renglones, persona, liquidacion, conceptospersona, ValoresLiquidacion, EscalasCategorias,error);
            if (error != null)
            {
                grabaerror(persona, error);
            }
            if (liquidacion.LiquidaEmbargos==true)
            {
                if (persona.LiquidaEmbargos == true || liquidacion.Tipo.Id != 2 && liquidacion.Tipo.Id != 3)
                {
                    CalculaEmbargosMilitaresNeto(Renglones, persona, liquidacion, ValoresLiquidacion, conceptospersona, error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                }
            }
            if (liquidacion.Tipo.Principal == true || persona.LiquidacionContribucionesPatronales == true || persona.LiquidaHaberesComplementaria==true)
            {
                if (persona.Categoria.Clero == true)
                {
                    CargaContribucionesPatronalesCiviles(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales,error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                }
                else
                {
                    CargaContribucionesPatronalesMilitares(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales,error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                }
            }
            if ((persona.Categoria.Oficial == true || persona.Categoria.Suboficial == true)  && liquidacion.Tipo.Principal==true)
            {
                var exterior = Context.PersonasExterior.FirstOrDefault(x => x.TipoPais!=null && x.Persona.Id == persona.Persona.Id && x.Hasta >= liquidacion.FechaPeriodoInicio && x.FechaBaja == null && x.Desde<=liquidacion.FechaPeriodoFinal);
                if (exterior != null)
                {
                    var escala = Context.PorcentajesCalde.FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id && x.TipoPais.Id == exterior.TipoPais.Id);
                    var embajador = Context.EmbajadoresRenglones.FirstOrDefault(x => x.Pais.Id == exterior.Pais.Id && x.Cabecera.Hasta >= liquidacion.FechaPeriodoInicio);
                    if (escala!=null && embajador!=null)
                    {
                        var variablesexterior = Context.PersonasConceptos.Where(x => x.Persona.Id == persona.Persona.Id && (x.Desde <= liquidacion.FechaPeriodoInicio || x.Desde == null) && (x.Hasta >= liquidacion.FechaPeriodoFinal || x.Hasta == null) && x.FechaBaja == null && x.Conceptos.Exterior == true).OrderBy(x => x.Conceptos.Signo).ThenBy(x => x.Conceptos.Codigo);
                        CalculaMilitar036(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion, exterior,error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                        CalculaMilitar048(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion, exterior, variablesexterior,error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                        CalculaMilitar054(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion, exterior, variablesexterior,error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                        CalculaMilitar053(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion, exterior, variablesexterior,error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                        CalculaMilitar201(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion, exterior, variablesexterior,error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                        CalculaMilitar202(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion, exterior, variablesexterior,error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                        CalculaMilitar203(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion, exterior, variablesexterior,error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                        CalculaMilitar204(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion, exterior, variablesexterior,error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                        CalculaMilitar205(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion, exterior, variablesexterior,error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                        CalculaMilitar206(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion, exterior, variablesexterior,error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                        CalculaMilitar207(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion, exterior, variablesexterior,error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                        CalculaMilitar208(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion, exterior, variablesexterior,error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                        CalculaMilitar209(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion, exterior, variablesexterior,error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                        CalculaMilitar210(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion, exterior, variablesexterior,error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                        CalculaMilitar211(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion, exterior, variablesexterior,error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                        CalculaMilitar212(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion, exterior, variablesexterior,error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                        CalculaTransitoriosExterior(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion, exterior, variablesexterior,error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                        foreach (var concepto in variablesexterior.Where(x => x.Anulaconcepto == true && x.FechaBaja==null))
                        {
                            var renglon = Renglones.FirstOrDefault(x => x.Concepto.Id == concepto.Conceptos.Id);
                            Renglones.Remove(renglon);
                        }
                    }
                }
            }
            return Renglones;
        }
        public List<LiquidacionesRenglones> LiquidaDocente(LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, List<ConceptosHaberes> conceptos, List<PersonasConceptos> conceptospersona, List<EscalasConceptos> escalas, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, List<EscalasAntiguedadDocentes> EscalasAntiguedad, ValoresLiquidacionDTO ValoresLiquidacion, LiquidacionesMensuales liquidacionanterior, List<TablaGanancias> tablaganancias, List<PersonasEmbargos> embargos, PersonasEmbargos embargosactivar, PersonasEmbargos embargosactivos, List<liquidacionesPersonasSacDTO> tablasac, List<Bloqueos> bloqueos, IOrderedQueryable<DescuentosMensualesRenglones> Fondos3ros, IOrderedQueryable<DescuentosMensualesRenglones> Descuentos)
        {
            string error = null;
            List<LiquidacionesRenglones> Renglones = new List<LiquidacionesRenglones>();
            if (liquidacion.Tipo.SAC == true)
            {
                decimal maximo = 0;
                var maximoperiodo = tablasac.FirstOrDefault(x => x.PersonaId == persona.Persona.Id);
                if (maximoperiodo == null)
                {
                    return Renglones;
                }
                if (maximoperiodo.BrutoSAC > 0)
                {
                    return Renglones;
                }
                maximo = maximoperiodo.Bruto;
                CalculaDocente010(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion, maximo,error);
                if (error != null)
                {
                    grabaerror(persona, error);
                }
                ProcesaBloqueos(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales, conceptospersona, liquidacionanterior, tablaganancias, error, bloqueos);
                CargaDescuentosDeLey(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales,conceptospersona,liquidacionanterior,tablaganancias,error);
                if (error != null)
                {
                    grabaerror(persona, error);
                }
                if (liquidacion.LiquidaEmbargos==true)
                {
                    if (persona.LiquidaEmbargos == true || liquidacion.Tipo.Id != 2)
                    {
                        CalculaEmbargosCiviles(Renglones, persona, liquidacion, ValoresLiquidacion, embargos, embargosactivar, embargosactivos, error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                    }
                }
                if (liquidacion.LiquidaDescuentos==true && liquidacion.Tipo.Id!=2)
                {
                    CargaDescuentos(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales, conceptospersona, false, error, Fondos3ros, Descuentos);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                }
            }
            else
            {
                if (persona.Persona.BajaReal == null || persona.Persona.BajaReal>=liquidacion.FechaPeriodoInicio )
                {
                            if ((liquidacion.Tipo.Principal == true || persona.LiquidaHaberesComplementaria == true))
                            {
                                CalculaDocente001(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion,error);
                                if (error != null)
                                {
                                    grabaerror(persona, error);
                                }
                                CalculaDocente088(Renglones, persona, liquidacion, ConceptosTotales, escalas, ValoresLiquidacion, error,escalas);
                                if (error != null)
                                {
                                    grabaerror(persona, error);
                                }
                                CalculaDocente026(Renglones, persona, liquidacion, ConceptosTotales, ValoresLiquidacion, conceptospersona,error);
                                if (error != null)
                                {
                                    grabaerror(persona, error);
                                }
                                CalculaDocente044(Renglones, persona, liquidacion, ConceptosTotales, EscalasAntiguedad, ValoresLiquidacion,error);
                                if (error != null)
                                {
                                    grabaerror(persona, error);
                                }
                                CalculaDocente065(Renglones, persona, liquidacion, ConceptosTotales, ValoresLiquidacion,error);
                                if (error != null)
                                {
                                    grabaerror(persona, error);
                                }
                                CalculaDocente064(Renglones, persona, liquidacion, conceptospersona, escalas, ValoresLiquidacion,error);
                                if (error != null)
                                {
                                    grabaerror(persona, error);
                                }
                                CalculaDocente068(Renglones, persona, liquidacion, conceptospersona, escalas, ValoresLiquidacion,error);
                                if (error != null)
                                {
                                    grabaerror(persona, error);
                                }
                                if (persona.Categoria.DtoSumaFija == true )
                                {
                                    CalculaDocente011(Renglones, persona, liquidacion, ConceptosTotales, escalas, ValoresLiquidacion, error);
                                    if (error != null)
                                    {
                                        grabaerror(persona, error);
                                    }
                                }
                    }
                }
                if (persona.Persona.Baja != null && persona.Persona.Baja <= liquidacion.FechaPeriodoFinal)
                {
                    if (liquidacion.FechaPeriodoInicio.Month != 6 && liquidacion.FechaPeriodoInicio.Month != 12)
                    {
                        CalculaCivil010Baja(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion,error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                    }
                }
                CalculaConceptosFijosHaber(Renglones, persona, liquidacion, conceptospersona, ValoresLiquidacion, EscalasCategorias,error);
                if (error != null)
                {
                    grabaerror(persona, error);
                }
                AnulaConceptosHaber(Renglones, persona, liquidacion, conceptospersona, ValoresLiquidacion, EscalasCategorias,error);
                if (error != null)
                {
                    grabaerror(persona, error);
                }
                if (liquidacion.Tipo.Principal == true || persona.LiquidaDescuentosDeLey == true || persona.LiquidaHaberesComplementaria==true)
                {
                    ProcesaBloqueos(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales, conceptospersona, liquidacionanterior, tablaganancias, error, bloqueos);
                    CargaDescuentosDeLey(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales, conceptospersona,liquidacionanterior,tablaganancias,error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                }
                if (liquidacion.LiquidaEmbargos==true)
                {
                    if (persona.LiquidaEmbargos == true || liquidacion.Tipo.Id != 2)
                    {
                        CalculaEmbargosCiviles(Renglones, persona, liquidacion, ValoresLiquidacion, embargos, embargosactivar, embargosactivos, error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                    }
                }
                if (liquidacion.Tipo.Principal == true)
                {
                    CalculaSeguros(Renglones, persona, liquidacion, conceptospersona, EscalasCategorias, ValoresLiquidacion,error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                    if(liquidacion.LiquidaDescuentos == true)
                    {
                        CalculaConceptosFijosDescuento(Renglones, persona, liquidacion, conceptospersona, ValoresLiquidacion, EscalasCategorias, liquidacionanterior, ConceptosTotales, error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                    }

                    bool baja = false;
                    if (persona.Persona.BajaReal!=null && persona.Persona.Baja!=null)
                    {
                        baja = true;
                    }
                    if (liquidacion.LiquidaDescuentos==true && liquidacion.Tipo.Id!=2)
                    {
                        CargaDescuentos(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales, conceptospersona, baja, error, Fondos3ros, Descuentos);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                    }
                }
                else
                {
                    if (liquidacion.LiquidaDescuentos==true)
                    {
                        CalculaConceptosFijosDescuento(Renglones, persona, liquidacion, conceptospersona, ValoresLiquidacion, EscalasCategorias, liquidacionanterior, ConceptosTotales, error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                        CargaDescuentosComplementaria(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales, conceptospersona, error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                    }
                }

            }
            AnulaConceptosDescuento(Renglones, persona, liquidacion, conceptospersona, ValoresLiquidacion, EscalasCategorias,error);
            if (error != null)
            {
                grabaerror(persona, error);
            }
            if (liquidacion.Tipo.Principal == true || persona.LiquidacionContribucionesPatronales == true || persona.LiquidaHaberesComplementaria==true || liquidacion.Tipo.SAC==true)
            {
                CargaContribucionesPatronalesCiviles(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales,error);
                if (error != null)
                {
                    grabaerror(persona, error);
                }
            }
            return Renglones;
        }
        public List<LiquidacionesRenglones> LiquidaCivil(LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, List<ConceptosHaberes> conceptos, List<PersonasConceptos> conceptospersona, List<EscalasConceptos> escalas, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, List<EscalasAntiguedadDocentes> EscalasAntiguedad, ValoresLiquidacionDTO ValoresLiquidacion, LiquidacionesMensuales liquidacionanterior, List<TablaGanancias> tablaganancias, List<PersonasEmbargos> embargos, PersonasEmbargos embargosactivar, PersonasEmbargos embargosactivos, List<liquidacionesPersonasSacDTO> tablasac, List<Bloqueos> bloqueos, IOrderedQueryable<DescuentosMensualesRenglones> Fondos3ros, IOrderedQueryable<DescuentosMensualesRenglones> Descuentos)
        {
            string error = null;
            List<LiquidacionesRenglones> Renglones = new List<LiquidacionesRenglones>();
            if (liquidacion.Tipo.SAC == true)
            {
                decimal maximo = 0;
                var maximoperiodo = tablasac.FirstOrDefault(x => x.PersonaId == persona.Persona.Id);
                if (maximoperiodo == null)
                {
                    return Renglones;
                }
                if (maximoperiodo.BrutoSAC > 0)
                {
                    return Renglones;
                }
                if (conceptospersona.Count(x=>x.Conceptos.Codigo==89 || x.Conceptos.Codigo==70) > 0)
                {
                    return Renglones;
                }
                maximo = maximoperiodo.Bruto;
                CalculaCivil010(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion, maximo,error);
                if (error != null)
                {
                    grabaerror(persona, error);
                }
                ProcesaBloqueos(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales, conceptospersona, liquidacionanterior, tablaganancias, error, bloqueos);
                CargaDescuentosDeLey(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales,conceptospersona,liquidacion,tablaganancias,error);
                if (error != null)
                {
                    grabaerror(persona, error);
                }
                if (liquidacion.LiquidaEmbargos==true)
                {
                    if (persona.LiquidaEmbargos == true || liquidacion.Tipo.Id != 2)
                    {
                        CalculaEmbargosCiviles(Renglones, persona, liquidacion, ValoresLiquidacion, embargos, embargosactivar, embargosactivos, error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                    }
                }
                if (liquidacion.LiquidaDescuentos==true && liquidacion.Tipo.Id!=2)
                {
                    CargaDescuentos(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales, conceptospersona, false, error, Fondos3ros, Descuentos);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                }
            }
            else
            {
                if (liquidacion.Tipo.Principal == true || persona.LiquidaHaberesComplementaria == true)
                {
                    CalculaCivil001(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion,error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                    CalculaCivil002(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion,error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                    CalculaCivil005(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion,error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                    CalculaCivil061(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion,error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                }
                CalculaConceptosFijosHaber(Renglones, persona, liquidacion, conceptospersona, ValoresLiquidacion, EscalasCategorias,error);
                if (error != null)
                {
                    grabaerror(persona, error);
                }
                if (persona.Persona.Baja != null && persona.Persona.Baja<=liquidacion.FechaPeriodoFinal)
                {
                    CalculaCivil010Baja(Renglones, persona, liquidacion, ConceptosTotales, EscalasCategorias, ValoresLiquidacion,error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                }
                AnulaConceptosHaber(Renglones, persona, liquidacion, conceptospersona, ValoresLiquidacion, EscalasCategorias,error);
                if (error != null)
                {
                    grabaerror(persona, error);
                }
                if (liquidacion.Tipo.Principal==true || persona.LiquidaDescuentosDeLey==true || persona.LiquidaHaberesComplementaria==true)
                {
                    ProcesaBloqueos(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales, conceptospersona, liquidacionanterior, tablaganancias, error, bloqueos);
                    CargaDescuentosDeLey(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales, conceptospersona,liquidacionanterior,tablaganancias,error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                }
                if (liquidacion.LiquidaEmbargos==true)
                {
                    if (persona.LiquidaEmbargos == true || liquidacion.Tipo.Id != 2)
                    {
                        CalculaEmbargosCiviles(Renglones, persona, liquidacion, ValoresLiquidacion, embargos, embargosactivar, embargosactivos, error); if (error != null)
                        {
                            grabaerror(persona, error);
                        }

                    }
                }
                if (liquidacion.LiquidaDescuentos==true)
                {
                    CalculaConceptosFijosDescuento(Renglones, persona, liquidacion, conceptospersona, ValoresLiquidacion, EscalasCategorias, liquidacionanterior, ConceptosTotales, error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                    if (liquidacion.Tipo.Principal == true && (persona.Persona.Baja > liquidacion.FechaPeriodoInicio || persona.Persona.Baja == null))
                    {
                        CargaDescuentos(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales, conceptospersona, false, error, Fondos3ros, Descuentos);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                    }
                }
                if (liquidacion.LiquidaEmbargos==true)
                {
                    if (persona.LiquidaEmbargos == true || liquidacion.Tipo.Id != 2)
                    {
                        CalculaEmbargosMilitaresNeto(Renglones, persona, liquidacion, ValoresLiquidacion, conceptospersona, error);
                        if (error != null)
                        {
                            grabaerror(persona, error);
                        }
                    }
                }
                if (liquidacion.Tipo.Principal == false && liquidacion.Tipo.SAC==false && (persona.Persona.Baja > liquidacion.FechaPeriodoInicio || persona.Persona.Baja == null))
                {
                    CargaDescuentosComplementaria(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales, conceptospersona,error);
                    if (error != null)
                    {
                        grabaerror(persona, error);
                    }
                }
            }
            AnulaConceptosDescuento(Renglones, persona, liquidacion, conceptospersona, ValoresLiquidacion, EscalasCategorias,error);
            if (error != null)
            {
                grabaerror(persona, error);
            }
            if (liquidacion.Tipo.Principal == true || persona.LiquidacionContribucionesPatronales == true || persona.LiquidaHaberesComplementaria==true || liquidacion.Tipo.SAC==true)
            {
                CargaContribucionesPatronalesCiviles(Renglones, persona, liquidacion, ValoresLiquidacion, ConceptosTotales,error);
                if (error != null)
                {
                    grabaerror(persona, error);
                }
            }
            return Renglones;
        }
        public List<LiquidacionesRenglones> LiquidaPCI(LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion,ValoresLiquidacionDTO ValoresLiquidacion)
        {
            var variables = Context.PersonasConceptos.Where(x => x.Persona.Id == persona.Persona.Id && x.Desde <= liquidacion.FechaAperturaSubida && x.Hasta >= liquidacion.FechaAperturaSubida && x.FechaBaja == null).OrderBy(x => x.Conceptos.Signo).ThenBy(x => x.Conceptos.Codigo);
            List<LiquidacionesRenglones> Renglones = new List<LiquidacionesRenglones>();
            if (liquidacion.Tipo.SAC==true)
            {
                if (persona.Persona.Baja==null || persona.Persona.Baja>=liquidacion.FechaPeriodoFinal)
                {
                    Renglones.Add(CalculaPCI002(Renglones, persona, liquidacion, ValoresLiquidacion,variables));
                    var fijos = Context.ConceptosHaberes.Where(x => x.Tipo.Obligatorio == true && x.SAC == true).OrderBy(x => x.Signo).ThenBy(x => x.Codigo);
                    foreach (var variable in variables.Where(x => x.Anulaconcepto == false && x.Conceptos.SAC &&x.Conceptos.Remunerativo==true && x.Conceptos.Signo==2))
                    {
                        var renglon = CalculaVariable(Renglones, persona, liquidacion, variable, ValoresLiquidacion);
                        if (renglon.Importe != 0)
                        {
                            Renglones.Add(renglon);
                        }
                    }
                    foreach (var fijo in fijos)
                    {
                        if (variables.Count(x => x.Conceptos.Codigo == fijo.Codigo && x.Anulaconcepto == true) == 0)
                        {
                            Renglones.Add(CalculaFijos(Renglones, persona, liquidacion, fijo, ValoresLiquidacion));
                        }
                    }
                    foreach (var variable in variables.Where(x => x.Anulaconcepto == false && x.Conceptos.SAC))
                    {
                        var renglon = CalculaVariable(Renglones, persona, liquidacion, variable, ValoresLiquidacion);
                        if (renglon.Importe != 0)
                        {
                            Renglones.Add(renglon);
                        }
                    }
                    Renglones.AddRange(CalculaEmbargosPCI(Renglones, persona, liquidacion, ValoresLiquidacion));

                }
            }
            else
            {

                if (variables.Count(x => x.Conceptos.Codigo == 1 && x.Anulaconcepto == true) == 0)
                {
                    Renglones.Add(CalculaPCI001(Renglones, persona, liquidacion, ValoresLiquidacion));
                }
                if (variables.Count(x => x.Conceptos.Codigo == 3 && x.Anulaconcepto == true) == 0)
                {
                    Renglones.Add(CalculaPCI003(Renglones, persona, liquidacion, ValoresLiquidacion));
                }
                foreach (var variable in variables.Where(x => x.Anulaconcepto == false))
                {
                    var renglon = CalculaVariable(Renglones, persona, liquidacion, variable, ValoresLiquidacion);
                    if (renglon.Importe != 0)
                    {
                        Renglones.Add(renglon);
                    }
                }
                var fijos = Context.ConceptosHaberes.Where(x => x.Tipo.Obligatorio == true).OrderBy(x => x.Signo).ThenBy(x => x.Codigo);
                foreach (var fijo in fijos)
                {
                    if (variables.Count(x => x.Conceptos.Codigo == fijo.Codigo && x.Anulaconcepto == true) == 0)
                    {
                        Renglones.Add(CalculaFijos(Renglones, persona, liquidacion, fijo, ValoresLiquidacion));
                    }
                }
                if (variables.Count(x => x.Conceptos.Codigo == 73 && x.Anulaconcepto == true) == 0)
                {
                    Renglones.Add(CalculaPCI073(Renglones, persona, liquidacion, ValoresLiquidacion));
                }
                Renglones.AddRange(CalculaEmbargosPCI(Renglones, persona, liquidacion, ValoresLiquidacion));
            }
            return Renglones;
        }
        public List<LiquidacionesRenglones> LiquidaIndividualCCD(LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion)
        {
            List<LiquidacionesRenglones> Renglones = new List<LiquidacionesRenglones>();
            int cantidadpersonas = persona.CantidadPersonasCCD;
            if (persona.CantidadPersonasCCDExcepcion > 0)
            {
                cantidadpersonas = persona.CantidadPersonasCCDExcepcion;
            }
            if (persona.PaseAntartico==false && persona.UnidadDestino.LocalidadCCD.Id!=131)
            {
                LiquidacionesRenglones concepto600 = Calcula600(Renglones, persona, liquidacion,cantidadpersonas);
                if (concepto600.Importe > 0)
                {
                    Renglones.Add(concepto600);
                }
            }
            LiquidacionesRenglones concepto603 = Calcula603(Renglones, persona, liquidacion, cantidadpersonas);
            if (concepto603.Importe > 0)
            {
                Renglones.Add(concepto603);
            }
            LiquidacionesRenglones concepto601 = Calcula601(Renglones, persona, liquidacion,cantidadpersonas);
            if (concepto601.Importe > 0)
            {
                Renglones.Add(concepto601);
            }
            LiquidacionesRenglones concepto602 = Calcula602(Renglones, persona, liquidacion,cantidadpersonas);
            if (concepto602.Importe > 0)
            {
                Renglones.Add(concepto602);
            }
            LiquidacionesRenglones concepto610 = Calcula610(Renglones, persona, liquidacion,cantidadpersonas);
            if (concepto610.Importe > 0)
            {
                Renglones.Add(concepto610);
            }
            if (persona.ImporteCargo>0)
            {
                LiquidacionesRenglones concepto611 = Calcula611(Renglones, persona, liquidacion, cantidadpersonas);
                Renglones.Add(concepto611);
            }
            return Renglones;
        }
        public List<LiquidacionesRenglones> LiquidaIndividual1305(LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion)
        {
            List<LiquidacionesRenglones> Renglones = new List<LiquidacionesRenglones>();
            var conceptos = Context.ConceptosHaberes.Where(x => x.Calculo1305);
            var periodos = Context.LiquidacionesPersonas.Where(x => x.Persona.Id == persona.Persona.Id && x.Liquidacion.Tipo.Id == 1);
            var interes = Context.Coeficientes1305.FirstOrDefault(x => x.Liquidacion.Periodo == liquidacion.Periodo);
            foreach (var periodo in periodos)
            {
                var coeficiente = Context.Coeficientes1305.FirstOrDefault(x => x.Liquidacion.Id == periodo.Liquidacion.Id);
                decimal total = 0;
                var renglon = new LiquidacionesRenglones();
                foreach (var concepto in conceptos)
                {
                    renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Concepto = concepto;
                    renglon.Persona = persona;
                    renglon.Observaciones = periodo.Liquidacion.Nombre;
                    renglon.Periodo = periodo.Liquidacion.Periodo;
                    var historico = Context.LiquidacionesRenglones.FirstOrDefault(x => x.Persona.Id == periodo.Id && x.Concepto == concepto);
                    if (historico != null)
                    {
                        renglon.Importe = Convert.ToDecimal(historico.Importe * Convert.ToDecimal(coeficiente.PorcentajeRegularizacion));
                        Renglones.Add(renglon);
                        total = total + renglon.Importe;
                    }
                }
                renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Concepto = Context.ConceptosHaberes.FirstOrDefault(x => x.Codigo == 9999);
                renglon.Persona = persona;
                renglon.Periodo = periodo.Liquidacion.Periodo;
                renglon.Observaciones = periodo.Liquidacion.Nombre;
                renglon.Importe = Convert.ToDecimal(total * Convert.ToDecimal((((interes.TasaPasiva + 100) / (coeficiente.TasaPasiva + 100)) - 1)));
                Renglones.Add(renglon);
            }
            return Renglones;
        }
        public LiquidacionesRenglones CalculaPCI001(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion,ValoresLiquidacionDTO valores)
        {
            LiquidacionesRenglones renglon = new LiquidacionesRenglones();
            renglon.Liquidacion = liquidacion;
            renglon.Persona = persona;
            renglon.Concepto = Context.ConceptosHaberes.Find(1);
            var escala = Context.EscalasRenglones.FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id && x.Cabecera.Id == liquidacion.Escala.Id);
            renglon.Importe = Convert.ToDecimal(escala.Haber);
            if (persona.Persona.FechaIngreso>liquidacion.FechaPeriodoInicio)
            {
                renglon.Importe = (renglon.Importe / 30) * (liquidacion.FechaPeriodoFinal.Day - persona.Persona.FechaIngreso.Day);
            }
            if (persona.Persona.Baja < liquidacion.FechaPeriodoFinal)
            {
                renglon.Importe = (renglon.Importe / 30) * (Convert.ToDateTime(persona.Persona.Baja).Day-1);
            }
            renglon.Importe=Math.Round(renglon.Importe, 2, MidpointRounding.AwayFromZero);
            valores.Bruto = valores.Bruto + renglon.Importe;
            valores.Neto = valores.Bruto + renglon.Importe;
            valores.Haber = renglon.Importe;
            valores.Remunerativos = valores.Remunerativos + renglon.Importe;
            return renglon;
        }
        public LiquidacionesRenglones CalculaPCI002(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ValoresLiquidacionDTO valores,IQueryable<PersonasConceptos> variables)
        {
            LiquidacionesRenglones renglon = new LiquidacionesRenglones();
            renglon.Liquidacion = liquidacion;
            renglon.Persona = persona;
            renglon.Concepto = Context.ConceptosHaberes.Find(2);
            DateTime fechainiciosac = liquidacion.FechaPeriodoInicio.AddMonths(-5);
            DateTime fechafinalsac = liquidacion.FechaPeriodoFinal;
            bool judicial = false;
            if (variables.Count(x=>x.Conceptos.Codigo==2 && x.Conceptos.SubCodigo=="J")>0)
            {
                judicial = true;
            }
            var sueldos = Context.LiquidacionesRenglones
                   .Where(x => x.Persona.Persona.Id == persona.Persona.Id && x.Liquidacion.FechaPeriodoInicio > fechainiciosac && x.Liquidacion.FechaPeriodoInicio <= fechafinalsac && x.Liquidacion.Tipo.Principal == true && (x.Concepto.RemunerativoGanancias == true || judicial==true) && x.Concepto.Signo == 1)
                   .GroupBy(x => x.Liquidacion.Id)
                   .Select(x => new { id = x.First().Liquidacion.Id, importe = x.Sum(d => d.Importe) }).OrderByDescending(x => x.importe);
            int dias = 180;
            if (persona.Persona.FechaIngreso>fechainiciosac)
            {
                dias = ((liquidacion.FechaPeriodoFinal.Month - persona.Persona.FechaIngreso.Month)*30)+(31-persona.Persona.FechaIngreso.Day);
            }
            renglon.Importe = (sueldos.FirstOrDefault().importe / 360) * dias;
            renglon.Importe = Math.Round(renglon.Importe, 2, MidpointRounding.AwayFromZero);
            valores.Bruto = valores.Bruto + renglon.Importe;
            valores.Neto = valores.Bruto + renglon.Importe;
            valores.Haber = renglon.Importe;
            valores.Remunerativos = valores.Remunerativos + renglon.Importe;
            return renglon;
        }
        public LiquidacionesRenglones CalculaPCI003(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion,ValoresLiquidacionDTO valores)
        {
            LiquidacionesRenglones renglon = new LiquidacionesRenglones();
            renglon.Liquidacion = liquidacion;
            renglon.Persona = persona;
            renglon.Concepto = Context.ConceptosHaberes.Find(3);
            renglon.Importe = valores.Haber * Convert.ToDecimal(0.02) * persona.Antiguedad;
            renglon.Importe = Math.Round(renglon.Importe, 2, MidpointRounding.AwayFromZero);
            valores.Bruto = valores.Bruto + renglon.Importe;
            valores.Neto = valores.Bruto + renglon.Importe;
            valores.Remunerativos = valores.Remunerativos + renglon.Importe;
            return renglon;
        }
        public LiquidacionesRenglones CalculaPCI073(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ValoresLiquidacionDTO valores)
        {
            LiquidacionesRenglones renglon = new LiquidacionesRenglones();
            renglon.Liquidacion = liquidacion;
            renglon.Persona = persona;
            renglon.Concepto = Context.ConceptosHaberes.Find(35);
            renglon.Importe = Convert.ToDecimal(valores.Haber) * Convert.ToDecimal( 25.00 * 0.0009);
            if (renglon.Importe > 900)
            {
                renglon.Importe = 900;
            }
            renglon.Importe = Math.Round(renglon.Importe, 2, MidpointRounding.AwayFromZero);
            valores.Neto = valores.Bruto - renglon.Importe;
            valores.Descuentos = renglon.Importe;
            return renglon;
        }
        public LiquidacionesRenglones CalculaVariable(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, PersonasConceptos Concepto,ValoresLiquidacionDTO valores)
        {
            LiquidacionesRenglones renglon = new LiquidacionesRenglones();
            renglon.Liquidacion = liquidacion;
            renglon.Persona = persona;
            renglon.Concepto = Concepto.Conceptos;
            if (Concepto.Conceptos.Tipo.PorcentajeEscala == true)
            {
                if (Concepto.Conceptos.CategoriaReferencia==null)
                {
                    renglon.Importe = Math.Round( valores.Haber * (Concepto.Valor / 100),2,MidpointRounding.AwayFromZero);
                }
                else
                {
                    var escala = Context.EscalasRenglones.FirstOrDefault(x => x.Categoria.Id == Concepto.Conceptos.CategoriaReferencia.Id && x.Cabecera.Id == liquidacion.Escala.Id);
                    renglon.Importe = Math.Round(Convert.ToDecimal(escala.Haber) * (Concepto.Valor / 100),2,MidpointRounding.AwayFromZero);
                }
            }
            if (Concepto.Conceptos.Tipo.SumaFija == true)
            {
                renglon.Importe = Concepto.Valor;
            }
            if (Concepto.Conceptos.CategoriaReferencia != null)
            {
                var escala = Context.EscalasRenglones.FirstOrDefault(x => x.Categoria.Id == Concepto.Conceptos.CategoriaReferencia.Id && x.Cabecera.Id == liquidacion.Escala.Id);
                renglon.Importe = Math.Round(Convert.ToDecimal(escala.Haber) * (Concepto.Valor / 100),2,MidpointRounding.AwayFromZero);
            }
            if (Concepto.Conceptos.Tipo.PorcentajeFijoBruto == true)
            {
                renglon.Importe = Math.Round(valores.Bruto * (Convert.ToDecimal(Concepto.Conceptos.PorcentajeFijo) / 100),2,MidpointRounding.AwayFromZero);
            }
            if (Concepto.Conceptos.Tipo.PorcentajeFijoRemunerativo == true)
            {
                renglon.Importe = Math.Round(Renglones.Where(x => x.Concepto.Signo == 1 && x.Concepto.Remunerativo == true).Sum(x => x.Importe) * (Convert.ToDecimal(Concepto.Conceptos.PorcentajeFijo) / 100),2,MidpointRounding.AwayFromZero);
            }
            if (Concepto.Conceptos.Tipo.SumaFijaConcepto == true)
            {
                renglon.Importe = Concepto.Conceptos.SumaFija;
            }
            if (Concepto.Conceptos.Tipo.PorcentajeFijoEscala == true)
            {
                renglon.Importe = Math.Round(valores.Haber * (Convert.ToDecimal(Concepto.Conceptos.PorcentajeFijo) / 100),2,MidpointRounding.AwayFromZero);
            }
            renglon.Importe = Math.Round(renglon.Importe, 2, MidpointRounding.AwayFromZero);
            if (Concepto.Conceptos.Signo==1)
            {
                valores.Bruto = valores.Bruto + renglon.Importe;
                if (Concepto.Conceptos.Remunerativo==true)
                {
                    valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                }
                else
                {
                    valores.NoRemunerativos = valores.NoRemunerativos + renglon.Importe;
                }
                valores.Neto = valores.Neto + renglon.Importe;
            }
            else
            {
                valores.Descuentos = valores.Descuentos + renglon.Importe;
                valores.Neto = valores.Neto - renglon.Importe;
                if (Concepto.Conceptos.DescuentoLey==true)
                {
                    valores.DescuentosLey = valores.DescuentosLey + renglon.Importe;
                }
                if (Concepto.Conceptos.Remunerativo==true)
                {
                    valores.Remunerativos = valores.Remunerativos - renglon.Importe;
                }
            }
            return renglon;
        }
        public LiquidacionesRenglones CalculaFijos(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberes Concepto,ValoresLiquidacionDTO valores)
        {
            LiquidacionesRenglones renglon = new LiquidacionesRenglones();
            renglon.Liquidacion = liquidacion;
            renglon.Persona = persona;
            renglon.Concepto = Concepto;
            if (Concepto.Tipo.SumaFijaConcepto == true)
            {
                renglon.Importe = Concepto.SumaFija;
            }
            if (Concepto.Tipo.PorcentajeFijoRemunerativo == true)
            {
                renglon.Importe = Math.Round(Renglones.Where(x =>  x.Concepto.Remunerativo == true).Sum(x => x.Importe*(x.Concepto.Signo==1?1:-1)) * (Convert.ToDecimal(Concepto.PorcentajeFijo) / 100),2,MidpointRounding.AwayFromZero);
            }
            renglon.Importe = Math.Round(renglon.Importe, 2, MidpointRounding.AwayFromZero);
            if (Concepto.Signo == 1)
            {
                valores.Bruto = valores.Bruto + renglon.Importe;
                if (Concepto.Remunerativo == true)
                {
                    valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                }
                else
                {
                    valores.NoRemunerativos = valores.NoRemunerativos + renglon.Importe;
                }
                valores.Neto = valores.Neto + renglon.Importe;
            }
            else
            {
                valores.Descuentos = valores.Descuentos + renglon.Importe;
                if (Concepto.DescuentoLey==true)
                {
                    valores.DescuentosLey = valores.DescuentosLey + renglon.Importe;
                }
                valores.Neto = valores.Neto - renglon.Importe;
            }
            return renglon;
        }
        public List<LiquidacionesRenglones> CalculaEmbargosPCI(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion,ValoresLiquidacionDTO valores)
        {
            List<LiquidacionesRenglones> renglones = new List<LiquidacionesRenglones>();
            var embargos = Context.PersonasEmbargos.Where(x => x.Persona.Id == persona.Persona.Id && x.FechaBaja == null && (x.Desde <= liquidacion.FechaPeriodoInicio || x.Desde == null) && (x.Hasta >= liquidacion.FechaPeriodoFinal || x.Hasta == null));
            foreach(var embargo in embargos)
            {
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                renglon.Concepto = embargo.Tipo.Concepto;
                if (embargo.PorcentajeBruto>0)
                {
                    if (liquidacion.Tipo.SAC==false)
                    {
                        renglon.Importe = (((valores.Bruto - valores.DescuentosLey) - embargo.ImporteAnterior) * (embargo.PorcentajeBruto / 100)) + embargo.ImporteAnterior;
                    }
                    else
                    {
                        renglon.Importe = (((valores.Bruto - valores.DescuentosLey)) * (embargo.PorcentajeBruto / 100)) ;
                    }
                }
                if (embargo.CuotaFija>0 && liquidacion.Tipo.Principal==true)
                {
                    renglon.Importe = renglon.Importe + embargo.CuotaFija;
                }
                if (embargo.MontoTotal > 0 && liquidacion.Tipo.SAC==false)
                {
                    var saldo = embargo.MontoTotal - Context.LiquidacionesRenglones.Where(x => x.Embargo.Id == embargo.Id && x.Liquidacion.Id != liquidacion.Id && (x.Liquidacion.Tipo.SAC == true || x.Liquidacion.Tipo.Principal == true)).Sum(x => x.Importe);
                    if (saldo<renglon.Importe)
                    {
                        renglon.Importe = saldo;
                    }
                }
                renglon.Importe = Math.Round(renglon.Importe, 2, MidpointRounding.AwayFromZero);
                valores.Descuentos = valores.Descuentos + renglon.Importe;
                valores.Neto = valores.Neto - renglon.Importe;
                renglon.Embargo = embargo;
                renglones.Add(renglon);
            }
            return renglones;
        }
        public void CalculaEmbargosCiviles(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ValoresLiquidacionDTO valores, List<PersonasEmbargos> embargos, PersonasEmbargos activar, PersonasEmbargos activos,string error)
        {
            try
            {
                var reintegrosembargos = Renglones.Where(x => x.Concepto.Codigo == 5921 || x.Concepto.Codigo == 5922 || x.Concepto.Codigo == 34 || x.Concepto.Codigo == 14 || x.Concepto.Codigo == 102).Sum(x => x.Importe);
                decimal valoraembargar = valores.Bruto - (reintegrosembargos + valores.DescuentosLey);
                //if (activos != null)
                //{
                //    var saldoactivo = activos.MontoTotal - Context.LiquidacionesRenglones.Where(x => x.Embargo.Id == activos.Id && x.Liquidacion.Id != liquidacion.Id && (x.Liquidacion.Tipo.Principal == true || x.Liquidacion.Tipo.SAC == true || x.Liquidacion.Tipo.Id==2)).Sum(x => x.Importe);
                //    if (saldoactivo <= 0)
                //    {
                //        var personaembargo = Context.PersonasEmbargos.Find(activos.Id);
                //        personaembargo.Hasta = liquidacion.FechaPeriodoInicio.AddDays(-1);
                //        Context.PersonasEmbargos.Update(personaembargo);
                //        activos = null;
                //    }
                //}
                //if (activar != null && activos == null)
                //{
                //    activar.Desde = liquidacion.FechaPeriodoInicio;
                //    activar.LiquidacionActivacion = liquidacion;
                //    Context.PersonasEmbargos.Update(activar);
                //    embargos.Add(activar);
                //}
                foreach (var embargo in embargos)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = embargo.Tipo.Concepto;
                    if (embargo.PorcentajeBruto > 0 && embargo.Tipo.Concepto01 == false && liquidacion.Tipo.SAC == false)
                    {
                        renglon.Importe = (((valoraembargar) - embargo.ImporteAnterior) * (embargo.PorcentajeBruto / 100)) + embargo.ImporteAnterior;
                    }
                    else if (embargo.PorcentajeSAC > 0 && liquidacion.Tipo.SAC == true && liquidacion.FechaPeriodoInicio.Month == 6)
                    {
                        if (embargo.Tipo.SMVM == true)
                        {
                            var smvm = Context.SMVM.FirstOrDefault(x => x.Hasta >= liquidacion.FechaPeriodoFinal && x.Desde <= liquidacion.FechaPeriodoInicio).Importe;
                            renglon.Importe = smvm * (embargo.PorcentajeSAC / 100);
                        }
                        else
                        {
                            renglon.Importe = (((valoraembargar)) * (embargo.PorcentajeSAC / 100));
                        }
                    }
                    else if (embargo.PorcentajeSAC2 > 0 && liquidacion.Tipo.SAC == true && liquidacion.FechaPeriodoInicio.Month == 12)
                    {
                        if (embargo.Tipo.SMVM == true)
                        {
                            var smvm = Context.SMVM.FirstOrDefault(x => x.Hasta >= liquidacion.FechaPeriodoFinal && x.Desde <= liquidacion.FechaPeriodoInicio).Importe;
                            renglon.Importe = smvm * (embargo.PorcentajeSAC2 / 100);
                        }
                        else
                        {
                            renglon.Importe = (((valoraembargar)) * (embargo.PorcentajeSAC2 / 100));
                        }
                    }
                    else if (embargo.Tipo.Concepto01 == true)
                    {
                        renglon.Importe = (((valores.Haber)) * (embargo.PorcentajeBruto / 100));
                    }
                    else if (embargo.CuotaFija > 0 && liquidacion.Tipo.Principal == true)
                    {
                        renglon.Importe = renglon.Importe + embargo.CuotaFija;
                    }
                    else if (embargo.CuotaFijaSAC > 0 && liquidacion.Tipo.SAC == true)
                    {
                        var smvm = Context.SMVM.FirstOrDefault(x => x.Hasta >= liquidacion.FechaPeriodoFinal && x.Desde <= liquidacion.FechaPeriodoInicio).Importe;
                        renglon.Importe = renglon.Importe + embargo.CuotaFija;
                    }
                    else if (renglon.Importe > valores.Neto)
                    {
                        renglon.Importe = valores.Neto - Convert.ToDecimal(3.81);
                    }
                    if (embargo.MontoTotal > 0 && liquidacion.Tipo.SAC == false)
                    {
                        var saldo = embargo.MontoTotal - Context.LiquidacionesRenglones.Where(x => x.Embargo.Id == embargo.Id && x.Persona.Id != persona.Id && (x.Liquidacion.Tipo.SAC == true || x.Liquidacion.Tipo.Principal == true || x.Liquidacion.Tipo.Id==2)).Sum(x => x.Importe);
                        saldo = saldo - Renglones.Where(x => x.Embargo!=null && x.Embargo.Id == embargo.Id).Sum(x => x.Importe);
                        if (saldo < renglon.Importe)
                        {
                            renglon.Importe = saldo;
                        }
                        embargo.Saldo = saldo - renglon.Importe;
                        Context.PersonasEmbargos.Update(embargo);
                    }
                    if (embargo.Tipo.SMVM == true && liquidacion.Tipo.Principal == true)
                    {
                        var smvm = Context.SMVM.FirstOrDefault(x => x.Hasta >= liquidacion.FechaPeriodoFinal && x.Desde <= liquidacion.FechaPeriodoInicio).Importe;
                        renglon.Importe = smvm * (embargo.PorcentajeBruto / 100);
                    }
                    if (renglon.Importe > 0)
                    {
                        if (renglon.Importe > valores.Neto)
                        {
                            renglon.Importe = valores.Neto;
                        }
                        valores.Descuentos = valores.Descuentos + renglon.Importe;
                        valores.Neto = valores.Neto - renglon.Importe;
                        renglon.Embargo = embargo;
                        Renglones.Add(renglon);
                    }
                }
            }
            catch
            {
                error = "CalculaEmbargosCiviles";
            }
        }
        public void CalculaEmbargosMilitaresBruto(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ValoresLiquidacionDTO valores,List<PersonasEmbargos> embargos,PersonasEmbargos activar,PersonasEmbargos activos,string error)
        {
            try
            {
                var reintegrosembargos = Renglones.Where(x => x.Concepto.Codigo == 5921 || x.Concepto.Codigo == 5922 || x.Concepto.Codigo == 34 || x.Concepto.Codigo == 14 || x.Concepto.Codigo == 102).Sum(x => x.Importe);
                decimal valoraembargar = valores.Bruto - (reintegrosembargos + valores.DescuentosLey);
                //if (activos != null)
                //{
                //    var saldoactivo = activos.MontoTotal - Context.LiquidacionesRenglones.Where(x => x.Embargo.Id == activos.Id && x.Liquidacion.Id != liquidacion.Id && (x.Liquidacion.Tipo.Principal == true || x.Liquidacion.Tipo.SAC == true || x.Liquidacion.Tipo.Id==2)).Sum(x => x.Importe);
                //    if (saldoactivo <= 0)
                //    {
                //        var personaembargo = Context.PersonasEmbargos.Find(activos.Id);
                //        personaembargo.Hasta = liquidacion.FechaPeriodoInicio.AddDays(-1);
                //        Context.PersonasEmbargos.Update(personaembargo);
                //        activos = null;
                //    }
                //}
                //if (activar != null && activos == null)
                //{
                //    activar.Desde = liquidacion.FechaPeriodoInicio;
                //    activar.LiquidacionActivacion = liquidacion;
                //    Context.PersonasEmbargos.Update(activar);
                //    embargos.Add(activar);
                //}
                foreach (var embargo in embargos)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = embargo.Tipo.Concepto;
                    if (embargo.Tipo.Id== 23)
                    {
                        var antartico = Renglones.Where(x => x.Concepto.Codigo == 73).Sum(x => x.Importe);
                        valoraembargar = valoraembargar - antartico;
                    }
                    if (embargo.Tipo.Id == 13)
                    {
                        valoraembargar = valores.Bruto - (reintegrosembargos);
                    }
                    if (embargo.Tipo.Id== 29)
                    {
                        var smvm = Context.SMVM.FirstOrDefault(x => x.Hasta >= liquidacion.FechaPeriodoFinal && x.Desde <= liquidacion.FechaPeriodoInicio).Importe;
                        valoraembargar = smvm - (smvm * Convert.ToDecimal(.17));
                    }
                    if (embargo.PorcentajeBruto > 0 && embargo.Tipo.Concepto01 == false && liquidacion.Tipo.SAC == false)
                    {
                        renglon.Importe = (((valoraembargar) - embargo.ImporteAnterior) * (embargo.PorcentajeBruto / 100)) + embargo.ImporteAnterior;
                    }
                    else if (embargo.Tipo.Concepto01 == true && liquidacion.Tipo.Principal == true)
                    {
                        renglon.Importe = (((valores.Haber)) * (embargo.PorcentajeBruto / 100));
                    }
                    else if (embargo.PorcentajeSAC > 0 && liquidacion.Tipo.SAC == true && liquidacion.FechaPeriodoInicio.Month == 6)
                    {
                        if (embargo.Tipo.SMVM == true)
                        {
                            var smvm = Context.SMVM.FirstOrDefault(x => x.Hasta >= liquidacion.FechaPeriodoFinal && x.Desde <= liquidacion.FechaPeriodoInicio).Importe;
                            renglon.Importe = smvm * (embargo.PorcentajeSAC / 100);
                        }
                        else
                        {
                            renglon.Importe = (((valoraembargar)) * (embargo.PorcentajeSAC / 100));
                        }
                    }
                    else if (embargo.PorcentajeSAC2 > 0 && liquidacion.Tipo.SAC == true && liquidacion.FechaPeriodoInicio.Month == 12)
                    {
                        if (embargo.Tipo.SMVM == true)
                        {
                            var smvm = Context.SMVM.FirstOrDefault(x => x.Hasta >= liquidacion.FechaPeriodoFinal && x.Desde <= liquidacion.FechaPeriodoInicio).Importe;
                            renglon.Importe = smvm * (embargo.PorcentajeSAC2 / 100);
                        }
                        else
                        {
                            renglon.Importe = (((valoraembargar)) * (embargo.PorcentajeSAC2 / 100));
                        }
                    }
                    else if (embargo.CuotaFija > 0 && liquidacion.Tipo.Principal == true)
                    {
                        renglon.Importe = renglon.Importe + embargo.CuotaFija;
                    }
                    else if (embargo.CuotaFijaSAC > 0 && liquidacion.Tipo.SAC == true)
                    {
                        renglon.Importe = renglon.Importe + embargo.CuotaFija;
                    }
                    else if (renglon.Importe > valores.Neto)
                    {
                        renglon.Importe = valores.Neto - Convert.ToDecimal(3.81);
                    }
                    if (embargo.MontoTotal > 0 && liquidacion.Tipo.SAC == false)
                    {
                        var saldo = embargo.MontoTotal - Context.LiquidacionesRenglones.Where(x => x.Embargo.Id == embargo.Id && x.Liquidacion.Id != liquidacion.Id && (x.Liquidacion.Tipo.Principal == true || x.Liquidacion.Tipo.SAC == true || x.Liquidacion.Tipo.Id==2)).Sum(x => x.Importe);
                        saldo = saldo - Renglones.Where(x => x.Embargo != null && x.Embargo.Id == embargo.Id).Sum(x => x.Importe);
                        if (saldo < renglon.Importe)
                        {
                            renglon.Importe = saldo;
                        }
                        if (saldo - renglon.Importe <= 0 && embargo.Saldo > 0)
                        {
                            if (embargo.Hasta == null)
                            {
                                embargo.Hasta = liquidacion.FechaPeriodoFinal;
                            }
                        }
                        embargo.Saldo = saldo - renglon.Importe;
                        Context.PersonasEmbargos.Update(embargo);
                    }
                    if (embargo.Tipo.SMVM == true && liquidacion.Tipo.Principal == true && embargo.MontoTotal == 0)
                    {
                        var smvm = Context.SMVM.FirstOrDefault(x => x.Hasta >= liquidacion.FechaPeriodoFinal && x.Desde <= liquidacion.FechaPeriodoInicio).Importe;
                        if (embargo.Tipo.SMVM == true && embargo.Tipo.PorcentajeTope < 10)
                        {
                            renglon.Importe = smvm * (embargo.Tipo.PorcentajeTope);
                        }
                        else
                        {
                            renglon.Importe = smvm * (embargo.PorcentajeBruto / 100);
                        }
                    }
                    if (renglon.Importe > 0)
                    {
                        var otrosrecibos = Renglones.Where(x => x.Concepto.ReciboAparte == true).Sum(x => x.Importe);
                        if (renglon.Importe > valores.Neto-otrosrecibos)
                        {
                            renglon.Importe = valores.Neto-otrosrecibos;
                        }
                        valores.Descuentos = valores.Descuentos + renglon.Importe;
                        valores.Neto = valores.Neto - renglon.Importe;
                        renglon.Embargo = embargo;
                        Renglones.Add(renglon);
                    }
                }
            }
            catch
            {
                error = "CalculaEmbargosMilitaresBruto";
            }
        }
        public void CalculaEmbargosMilitaresNeto(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ValoresLiquidacionDTO valores,List<PersonasConceptos> conceptospersona,string error)
        {
            try
            {
                var embargos = Context.PersonasEmbargos.Where(x => x.Tipo.NoDescuenta == false && x.Persona.DNI == persona.Persona.DNI && x.FechaBaja == null && (x.Desde <= liquidacion.FechaPeriodoInicio || x.Desde == null) && (x.Hasta >= liquidacion.FechaPeriodoFinal || x.Hasta == null) && x.Tipo.Neto == true);
                var reintegrosembargos = Renglones.Where(x => x.Concepto.Codigo == 5921 || x.Concepto.Codigo == 5922 || x.Concepto.Codigo == 14 || x.Concepto.Codigo == 34 || x.Concepto.Codigo == 102).Sum(x => x.Importe);
                decimal valoraembargar = valores.Neto - reintegrosembargos;
                foreach (var embargo in embargos)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = embargo.Tipo.Concepto;
                    if(embargo.Tipo.Id==32)
                    {
                        valoraembargar = valoraembargar + Renglones.Where(x => x.Concepto.Debe == true && x.Concepto.Entidad.PorcentajeDisponible == 0).Sum(x => x.Importe);
                        renglon.Importe = (((valores.Haber)) * (embargo.PorcentajeBruto / 100));

                    }
                    else if (embargo.PorcentajeBruto > 0 && embargo.Tipo.Concepto01 == false && liquidacion.Tipo.SAC == false)
                    {
                        renglon.Importe = (((valoraembargar) - embargo.ImporteAnterior) * (embargo.PorcentajeBruto / 100)) + embargo.ImporteAnterior;
                    }
                    else if (embargo.PorcentajeSAC > 0 && liquidacion.Tipo.SAC == true)
                    {
                        renglon.Importe = (((valoraembargar)) * (embargo.PorcentajeSAC / 100));
                    }
                    else if (embargo.Tipo.Concepto01 == true)
                    {
                        renglon.Importe = (((valores.Haber)) * (embargo.PorcentajeBruto / 100));
                    }
                    else if (embargo.CuotaFija > 0 && liquidacion.Tipo.Principal == true)
                    {
                        renglon.Importe = renglon.Importe + embargo.CuotaFija;
                    }
                    else if (embargo.CuotaFijaSAC > 0 && liquidacion.Tipo.SAC == true)
                    {
                        renglon.Importe = renglon.Importe + embargo.CuotaFija;
                    }
                    else if (renglon.Importe > valores.Neto)
                    {
                        renglon.Importe = valores.Neto - Convert.ToDecimal(3.81);
                    }
                    if (embargo.MontoTotal > 0 && liquidacion.Tipo.SAC == false)
                    {
                        var saldo = embargo.MontoTotal - Context.LiquidacionesRenglones.Where(x => x.Embargo.Id == embargo.Id && x.Liquidacion.Id != liquidacion.Id && (x.Liquidacion.Tipo.SAC == true || x.Liquidacion.Tipo.Principal == true || x.Liquidacion.Tipo.Id==2)).Sum(x => x.Importe);
                        saldo = saldo - Renglones.Where(x => x.Embargo != null && x.Embargo.Id == embargo.Id).Sum(x => x.Importe);
                        if (saldo < renglon.Importe)
                        {
                            renglon.Importe = saldo;
                        }
                        if (saldo - renglon.Importe <= 0 && embargo.Saldo > 0)
                        {
                            if (embargo.Hasta == null)
                            {
                                embargo.Hasta = liquidacion.FechaPeriodoFinal;
                            }
                        }
                        embargo.Saldo = saldo - renglon.Importe;
                        Context.PersonasEmbargos.Update(embargo);
                    }
                    if (renglon.Importe > 0)
                    {
                        if (renglon.Importe > valores.Neto)
                        {
                            renglon.Importe = valores.Neto;
                        }
                        valores.Descuentos = valores.Descuentos + renglon.Importe;
                        valores.Neto = valores.Neto - renglon.Importe;
                        renglon.Embargo = embargo;
                        Renglones.Add(renglon);
                    }
                }
                var conceptos = conceptospersona.Where(x => x.PorcentajeSaldo > 0 && x.Rechazado == null && x.Autorizado != null && x.FechaBaja == null && ((x.Desde <= liquidacion.FechaPeriodoFinal || x.Desde == null) && (x.Hasta >= liquidacion.FechaPeriodoInicio || x.Hasta == null)));
                foreach (var concepto in conceptos)
                {
                    var descontado = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id != liquidacion.Id && x.PersonaConceto.Id == concepto.Id && x.Liquidacion.Tipo.Principal==true).Sum(x => x.Importe);
                    decimal saldo = concepto.Valor - descontado;
                    if (concepto.Valor > descontado)
                    {
                        LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                        renglon.Liquidacion = liquidacion;
                        renglon.Persona = persona;
                        renglon.Concepto = concepto.Conceptos;
                        renglon.Importe = valores.Bruto * (concepto.PorcentajeSaldo / 100);
                        renglon.PersonaConceto = concepto;
                        if (renglon.Importe > saldo)
                        {
                            renglon.Importe = saldo;
                        }
                        var smvm = Context.SMVM.FirstOrDefault(x => x.Hasta >= liquidacion.FechaPeriodoFinal && x.Desde <= liquidacion.FechaPeriodoInicio).Importe;
                        if (valores.Neto-renglon.Importe<smvm)
                        {
                            renglon.Importe = valores.Neto - smvm;
                        }
                        if (renglon.Importe<=0)
                        {
                            return;
                        }
                        valores.Bruto = valores.Bruto - renglon.Importe;
                        valores.Neto = valores.Neto - renglon.Importe;
                        if (concepto.Conceptos.Remunerativo==true)
                        {
                            valores.Remunerativos = valores.Remunerativos - renglon.Importe;
                            valores.BrutoSindicato = valores.BrutoSindicato - renglon.Importe;
                            valores.RemunerativoOS = valores.RemunerativoOS - renglon.Importe;
                        }
                        Renglones.Add(renglon);
                    }
                }
            }
            catch
            {
                error = "CalculaEmbargosMilitaresNeto";
            }
        }
        public LiquidacionesRenglones Calcula600(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion,int cantidadpersonas)
        {
            LiquidacionesRenglones renglon = new LiquidacionesRenglones();
            renglon.Liquidacion = liquidacion;
            renglon.Persona = persona;
            renglon.Concepto = Context.ConceptosHaberes.Find(665);
            var escala = Context.EscalasRenglones.FirstOrDefault(x => x.Categoria.Id == 120 && x.Cabecera.Desde<=persona.FechaEscalaHaberes && x.Cabecera.Hasta>=persona.FechaEscalaHaberes && x.Cabecera.FechaBaja==null);
            var pasajes = Context.Pasajes.FirstOrDefault(x => x.KmDesde <= persona.KilometrosExtras + persona.DistanciaKm && x.KmHasta >= persona.KilometrosExtras + persona.DistanciaKm);
            if (pasajes != null)
            {
                if (persona.Matrimonio==true)
                {
                    renglon.Importe = Convert.ToDecimal(escala.Haber)*(cantidadpersonas-1)*(pasajes.Porcentaje/100);
                }
                else
                {
                    if (persona.Viuda==true)
                    {
                        if (cantidadpersonas==2)
                        {
                            renglon.Importe =  (Convert.ToDecimal(pasajes.Porcentaje) / 100) * Convert.ToDecimal(escala.Haber);
                        }
                        else
                        {
                            renglon.Importe = Convert.ToDecimal(cantidadpersonas- 1) * (Convert.ToDecimal(pasajes.Porcentaje) / 100) * Convert.ToDecimal(escala.Haber);
                        }
                    }
                    else
                    {
                        renglon.Importe = Convert.ToDecimal(cantidadpersonas) * (Convert.ToDecimal(pasajes.Porcentaje) / 100) * Convert.ToDecimal(escala.Haber);
                    }
                }
            }
            return renglon;
        }
        public LiquidacionesRenglones Calcula601(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion,int cantidadpersonasccd)
        {
            LiquidacionesRenglones renglon = new LiquidacionesRenglones();
            renglon.Liquidacion = liquidacion;
            renglon.Persona = persona;
            renglon.Concepto = Context.ConceptosHaberes.Find(667);
            var escala = Context.EscalasRenglones.FirstOrDefault(x => x.Categoria.Id == 120 && x.Cabecera.Desde <= persona.FechaEscalaHaberes && x.Cabecera.Hasta >= persona.FechaEscalaHaberes && x.Cabecera.FechaBaja==null);
            var traslados = Context.Traslados.FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id && x.KmDesde <= persona.KilometrosExtras + persona.DistanciaKm && x.KmHasta >= persona.KilometrosExtras + persona.DistanciaKm);
            if(persona.Categoria.Clero==true)
            {
                traslados = Context.Traslados.FirstOrDefault(x => x.Categoria.Id == 126 && x.KmDesde <= persona.KilometrosExtras + persona.DistanciaKm && x.KmHasta >= persona.KilometrosExtras + persona.DistanciaKm);
            }
            if (traslados != null && persona.Matrimonio==false)
            {
                decimal cantidadpersonas = 1;
                if (cantidadpersonasccd == 1)
                {
                    cantidadpersonas = Convert.ToDecimal(0.4);
                }
                if (persona.Viuda==true)
                {
                    if (cantidadpersonasccd==2)
                    {
                        cantidadpersonas = Convert.ToDecimal(.4);
                    }
                    else
                    {
                        cantidadpersonas = 1;
                    }
                }
                renglon.Importe = Convert.ToDecimal((Convert.ToDecimal(traslados.Porcentaje) / 100) * Convert.ToDecimal(escala.Haber) * cantidadpersonas); 
            }
            renglon.Importe = renglon.Importe + persona.ImporteTraslado;
            return renglon;
        }
        public LiquidacionesRenglones Calcula602(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion,int cantidadpersonasccd)
        {
            LiquidacionesRenglones renglon = new LiquidacionesRenglones();
            renglon.Liquidacion = liquidacion;
            renglon.Persona = persona;
            renglon.Concepto = Context.ConceptosHaberes.Find(669);
            var escala = Context.EscalasRenglones.FirstOrDefault(x => x.Categoria.Id == 120 && x.Cabecera.Desde <= persona.FechaEscalaHaberes && x.Cabecera.Hasta >= persona.FechaEscalaHaberes && x.Cabecera.FechaBaja == null);
            var importeviajes = Context.ImporteViajes.FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id);
            var cargas = Context.Cargas.FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id);
            if (persona.Categoria.Clero == true)
            {
                importeviajes = Context.ImporteViajes.FirstOrDefault(x => x.Categoria.Id == 126);
                cargas = Context.Cargas.FirstOrDefault(x => x.Categoria.Id ==126);
            }
            if (importeviajes.TopeKilometros > persona.DistanciaKm + persona.KilometrosExtras && persona.DistanciaKm + persona.KilometrosExtras > 20)
            {
                renglon.Importe = 0;
                return renglon;
            }
            decimal km = Convert.ToDecimal(persona.DistanciaKm + persona.KilometrosExtras) / Convert.ToDecimal(100);
            int distancia = persona.DistanciaKm + persona.KilometrosExtras;
            if (importeviajes != null)
            {
                if (distancia > importeviajes.TopeKilometros)
                {
                    double cantidad = cantidadpersonasccd;
                    if (persona.Matrimonio==true)
                    {
                        cantidad = cantidadpersonasccd - 1;
                    }
                    if (cantidadpersonasccd == 0)
                    {
                        cantidad = 1;
                    }
                    decimal ImporteFamilia = 0;
                    if (cantidad>1 || persona.Matrimonio==true)
                    {
                        if (persona.Viuda==true)
                        {
                            if (cantidad==2)
                            {
                                ImporteFamilia = Convert.ToDecimal((cargas.Familia / 100) * Convert.ToDecimal(escala.Haber) );
                            }
                            else
                            {
                                ImporteFamilia = Convert.ToDecimal((cargas.Familia / 100) * Convert.ToDecimal(escala.Haber) * Convert.ToDecimal(cantidad - 1));
                            }
                        }
                        else
                        {
                            ImporteFamilia = Convert.ToDecimal((cargas.Familia / 100) * Convert.ToDecimal(escala.Haber) * Convert.ToDecimal((cantidad==1?1:cantidad-1)));
                        }
                    }
                    decimal cantidadpersonas = 1;
                    if (cantidadpersonasccd == 1)
                    {
                        if (persona.PaseAntartico==true)
                        {
                            cantidadpersonas = Convert.ToDecimal(0.5);
                        }
                        else
                        {
                            cantidadpersonas = Convert.ToDecimal(0.4);
                        }
                    }
                    if (distancia>50)
                    {
                        if (common.Right(distancia.ToString().Trim(), 2) == "50")
                        {
                            distancia = distancia + 1;
                        }
                    }
                    decimal ImportePorcentaje = Convert.ToDecimal((cargas.Porcentaje / 100) * Convert.ToDecimal(escala.Haber));
                    decimal ImporteKm = (cargas.Kilometros / 100) * Convert.ToDecimal(escala.Haber)*(Math.Round(Convert.ToDecimal(distancia)/100,0));
                    renglon.Importe = (ImportePorcentaje + ImporteFamilia + ImporteKm)*cantidadpersonas;
                    if (persona.Viuda==true)
                    {
                        if (cantidad==2)
                        {
                            cantidadpersonas = Convert.ToDecimal(.4);
                        }
                        renglon.Importe = (ImporteFamilia + ImporteKm) * cantidadpersonas;
                    }
                    if (persona.Matrimonio==true)
                    {
                        renglon.Importe = ((ImporteFamilia*Convert.ToDecimal(cantidad))+ImporteKm)*Convert.ToDecimal(.4);
                    }
                }
            }
            return renglon;
        }
        public LiquidacionesRenglones Calcula610(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion,int cantidadpersonasccd)
        {
            LiquidacionesRenglones renglon = new LiquidacionesRenglones();
            if (persona.ModificaCCD!=null)
            {
                decimal importeanterior = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == persona.ModificaCCD.Id && x.Concepto.Haber==true && x.Concepto.Codigo!=610).Sum(x => x.Importe);
                decimal importenuevo = Renglones.Sum(x => x.Importe);
                //var modifica2 = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Id == persona.ModificaCCD.Id);
                //if (modifica2.ModificaCCD!=null)
                //{
                //    decimal importeanterior2 = Context.LiquidacionesRenglones.Where(x => x.Persona.Id == modifica2.ModificaCCD.Id && x.Concepto.Haber == true && x.Concepto.Codigo != 610).Sum(x => x.Importe);
                //    importeanterior = importeanterior + importeanterior2;
                //}
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                renglon.Concepto = Context.ConceptosHaberes.Find(666);
                renglon.Importe = importeanterior;
            }
            return renglon;
        }
        public LiquidacionesRenglones Calcula611(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, int cantidadpersonasccd)
        {
            LiquidacionesRenglones renglon = new LiquidacionesRenglones();
            renglon.Liquidacion = liquidacion;
            renglon.Persona = persona;
            renglon.Concepto = Context.ConceptosHaberes.Find(1198);
            renglon.Importe = persona.ImporteCargo;
            return renglon;
        }
        public LiquidacionesRenglones Calcula603(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion,int cantidadpersonasccd)
        {
            LiquidacionesRenglones renglon = new LiquidacionesRenglones();
            renglon.Liquidacion = liquidacion;
            renglon.Persona = persona;
            renglon.Concepto = Context.ConceptosHaberes.Find(668);
            var escala = Context.EscalasRenglones.FirstOrDefault(x => x.Categoria.Id == 120 && x.Cabecera.Desde <= persona.FechaEscalaHaberes && x.Cabecera.Hasta >= persona.FechaEscalaHaberes && x.Cabecera.FechaBaja == null);
            var importeviajes = Context.ImporteViajes.FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id);
            if (persona.Categoria.Clero == true)
            {
                importeviajes = Context.ImporteViajes.FirstOrDefault(x => x.Categoria.Id == 126);
            }
            int km = Convert.ToInt16(persona.DistanciaKm + persona.KilometrosExtras);
            int cantidad = cantidadpersonasccd;
            if (persona.Matrimonio==true)
            {
                renglon.Importe = 0;
                return renglon;
            }
            if (importeviajes.TopeKilometros < persona.DistanciaKm + persona.KilometrosExtras && persona.DistanciaKm + persona.KilometrosExtras < 600 && cantidad == 1)
            {
                renglon.Importe = 0;
                return renglon;
            }
            if (importeviajes.TopeKilometros > persona.DistanciaKm + persona.KilometrosExtras && persona.DistanciaKm + persona.KilometrosExtras >20)
            {
                renglon.Importe = 0;
                return renglon;
            }
            if (importeviajes != null)
            {
                if (importeviajes.TopeKilometros < persona.DistanciaKm + persona.KilometrosExtras)
                {
                    int dias = 0;
                    if (km < 601)
                    {
                        dias = 0;
                    }
                    else if (km < 1501)
                    {
                        dias = 1;
                    }
                    else if (km < 2501)
                    {
                        dias = 2;
                    }
                    else if (km < 3501)
                    {
                        dias = 3;
                    }
                    else
                    {
                        dias = 4;
                    }
                    persona.DiasDeViaje = dias;
                    Context.LiquidacionesPersonas.Update(persona);
                    if (cantidad == 1)
                    {
                        renglon.Importe = (Convert.ToDecimal(escala.Haber * persona.Categoria.PorcentajeViatico) / 100) ;
                    }
                    else
                    {
                        if (persona.Viuda==true)
                        {
                            if (cantidad==2)
                            {
                                renglon.Importe = (Convert.ToDecimal(escala.Haber * (persona.Categoria.PorcentajeViatico ))  / 100);
                            }
                            else
                            {
                                renglon.Importe = (Convert.ToDecimal(escala.Haber * (persona.Categoria.PorcentajeViatico / 2)) * (importeviajes.DiasAnteriores + importeviajes.DiasPosteriores + persona.DiasDeViaje + persona.DiasExtra) * (cantidad - 1)) / 100;
                            }
                        }
                        else
                        {
                            renglon.Importe = (Convert.ToDecimal(escala.Haber * (persona.Categoria.PorcentajeViatico / 2)) * (importeviajes.DiasAnteriores + importeviajes.DiasPosteriores + persona.DiasDeViaje) * cantidad) / 100;
                        }
                    }
                    if (persona.Categoria.Clero == true)
                    {
                        var categoria = Context.Categorias.Find(126);
                        if (cantidad == 1)
                        {
                            renglon.Importe = (Convert.ToDecimal(escala.Haber * categoria.PorcentajeViatico) / 100) * (dias);
                        }
                        else
                        {
                            renglon.Importe = (Convert.ToDecimal(escala.Haber * (categoria.PorcentajeViatico / 2)) * (importeviajes.DiasAnteriores + importeviajes.DiasPosteriores + persona.DiasDeViaje) * cantidad) / 100;
                        }
                    }
                }
            }
            return renglon;
        }
        public void CalculaCivil010(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores, decimal maximo,string error)
        {
            try
            {
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                renglon.Concepto = ConceptosTotales.Concepto10;
                int dias = 180;
                if (persona.Persona.FechaIngreso > ConceptosTotales.FechaInicial)
                {
                    dias = dias - (persona.Persona.FechaIngreso.Date - Convert.ToDateTime(ConceptosTotales.FechaInicial).Date).Days;
                }
                if (persona.Persona.BajaReal < ConceptosTotales.FechaFinal)
                {
                    dias = dias - (ConceptosTotales.FechaFinal.Date - Convert.ToDateTime(persona.Persona.BajaReal).Date).Days;
                }
                if (dias > 0)
                {
                    renglon.Importe = (maximo / 180) * dias / 2;
                }
                if (renglon.Importe != 0)
                {
                    Renglones.Add(renglon);
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                    valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                    valores.RemunerativoOS = valores.RemunerativoOS + renglon.Importe;
                    valores.BrutoSindicato = valores.BrutoSindicato + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaCivil010";
            }
        }
        public void CalculaDocente001(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores,string error)
        {
            try
            {
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                renglon.Concepto = ConceptosTotales.Concepto01A;
                var escala = EscalasCategorias.FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id);
                if (persona.Persona.CantidadHorasDocente > 0)
                {
                    renglon.Importe = Convert.ToDecimal(escala.HaberReferencia) * Convert.ToDecimal(liquidacion.UnidadRetributivaDocente) * persona.Persona.CantidadHorasDocente;
                }
                else
                {
                    renglon.Importe = Convert.ToDecimal(escala.Haber * liquidacion.UnidadRetributivaDocente);
                }
                if (renglon.Importe != 0)
                {
                    renglon.Importe = renglon.Importe * (persona.PorcentajeALiquidar / 100);
                    Renglones.Add(renglon);
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                    valores.BrutoSindicato = valores.BrutoSindicato + renglon.Importe;
                    valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                    valores.RemunerativoOS = valores.RemunerativoOS + renglon.Importe;
                    valores.AsignacionBasica = renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaDocente001";
            }
        }
        public void CalculaDocente010(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores, decimal maximo,string error)
        {
            try
            {
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                renglon.Concepto = ConceptosTotales.Concepto10;
                int dias = 180;
                if (persona.Persona.FechaIngreso > ConceptosTotales.FechaInicial)
                {
                    dias = dias - (persona.Persona.FechaIngreso.Date - Convert.ToDateTime(ConceptosTotales.FechaInicial).Date).Days;
                }
                if (persona.Persona.BajaReal < ConceptosTotales.FechaFinal)
                {
                    dias = dias - (ConceptosTotales.FechaFinal.Date - Convert.ToDateTime(persona.Persona.BajaReal).Date).Days;
                }
                if (dias > 0)
                {
                    renglon.Importe = (maximo / 180) * dias / 2;
                }
                if (renglon.Importe != 0)
                {
                    Renglones.Add(renglon);
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                    valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                    valores.RemunerativoOS = valores.RemunerativoOS + renglon.Importe;
                    valores.BrutoSindicato = valores.BrutoSindicato + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaDocente010";
            }
        }
        public void CalculaDocente026(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, ValoresLiquidacionDTO valores, List<PersonasConceptos> conceptospersona,string error)
        {
            try
            {
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                if (persona.Categoria.PorcentajeFuncionDiferenciadaDocente == 25)
                {
                    renglon.Concepto = ConceptosTotales.Concepto26A;
                }
                else
                {
                    renglon.Concepto = ConceptosTotales.Concepto26;
                }
                renglon.Importe = valores.Bruto * persona.Categoria.PorcentajeFuncionDiferenciadaDocente / 100;
                if (renglon.Importe > 0)
                {
                    Renglones.Add(renglon);
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                    valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                    valores.BrutoSindicato = valores.BrutoSindicato + renglon.Importe;
                    valores.RemunerativoOS = valores.RemunerativoOS + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaDocente026";
            }
        }
        public void CalculaDocente044(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, List<EscalasAntiguedadDocentes> EscalasAntiguedad, ValoresLiquidacionDTO valores,string error)
        {
            try
            {
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                renglon.Concepto = ConceptosTotales.Concepto44A;
                var porcentajeantiguedad = Context.AntiguedadesDocentes.FirstOrDefault(x => x.Desde <= persona.Antiguedad && x.Hasta >= persona.Antiguedad);
                if (porcentajeantiguedad != null)
                {
                    renglon.Importe = valores.Bruto * porcentajeantiguedad.Porcentaje / 100;
                }
                if (renglon.Importe != 0)
                {
                    Renglones.Add(renglon);
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                    valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                    valores.BrutoSindicato = valores.BrutoSindicato + renglon.Importe;
                    valores.RemunerativoOS = valores.RemunerativoOS + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaDocente044";
            }
        }
        public void CalculaDocente064(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, List<PersonasConceptos> conceptospersona, List<EscalasConceptos> escalas, ValoresLiquidacionDTO valores,string error)
        {
            try
            {
                var concepto = conceptospersona.FirstOrDefault(x => x.Conceptos.Codigo == 72 && x.Conceptos.SubCodigo != "T" && x.FechaBaja==null);
                if (concepto != null)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = concepto.Conceptos;
                    var escala = escalas.FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id && x.Concepto.Id == concepto.Conceptos.Id);
                    if (escala != null)
                    {
                        if (persona.CantidadHorasDocente > 0)
                        {
                            renglon.Importe = escala.ImporteHoras * persona.CantidadHorasDocente * (persona.PorcentajeALiquidar / 100);
                        }
                        else
                        {
                            renglon.Importe = escala.Importe * (persona.PorcentajeALiquidar / 100);
                        }
                        if (renglon.Importe != 0)
                        {
                            Renglones.Add(renglon);
                            valores.Bruto = valores.Bruto + renglon.Importe;
                            valores.Neto = valores.Neto + renglon.Importe;
                            valores.BrutoSindicato = valores.BrutoSindicato + renglon.Importe;
                            valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                        }
                    }
                }
            }
            catch
            {
                error = "CalculaDocente064";
            }
        }
        public void CalculaDocente065(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, ValoresLiquidacionDTO valores,string error)
        {
            try
            {
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                renglon.Concepto = ConceptosTotales.Concepto65;
                renglon.Importe = valores.AsignacionBasica * (persona.Unidad.PorcentajeZonaDocente / 100);
                if (renglon.Importe != 0)
                {
                    Renglones.Add(renglon);
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                    valores.BrutoSindicato = valores.BrutoSindicato + renglon.Importe;
                    valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                    valores.RemunerativoOS = valores.RemunerativoOS + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaDocente065";
            }
        }
        public void CalculaDocente068(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, List<PersonasConceptos> conceptospersona, List<EscalasConceptos> escalas, ValoresLiquidacionDTO valores,string error)
        {
            try
            {
                var concepto = conceptospersona.FirstOrDefault(x => x.Conceptos.Codigo == 69 && x.Conceptos.SubCodigo != "T" && x.FechaBaja==null);
                if (concepto != null)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = concepto.Conceptos;
                    var escala = escalas.FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id && x.Concepto.Id == concepto.Conceptos.Id);
                    if (escala != null)
                    {
                        if (escala.ImporteHoras > 0)
                        {
                            renglon.Importe = escala.ImporteHoras * persona.CantidadHorasDocente * (persona.PorcentajeALiquidar / 100);
                        }
                        else
                        {
                            renglon.Importe = escala.Importe * (persona.PorcentajeALiquidar / 100);
                        }
                        if (renglon.Importe != 0)
                        {
                            Renglones.Add(renglon);
                            valores.Bruto = valores.Bruto + renglon.Importe;
                            valores.Neto = valores.Neto + renglon.Importe;
                            valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                            valores.RemunerativoOS = valores.RemunerativoOS + renglon.Importe;
                            valores.BrutoSindicato = valores.BrutoSindicato + renglon.Importe;
                        }
                    }
                }
            }
            catch
            {
                error = "CalculaDocente068";
            }
        }
        public void CalculaDocente088(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, List<EscalasConceptos> conceptosescalas, ValoresLiquidacionDTO valores,string error, List<EscalasConceptos> escalas)
        {
            try
            {
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                renglon.Concepto = ConceptosTotales.Concepto88;
                int horas = persona.CantidadHorasDocente;
                if (horas == 0)
                {
                    horas = persona.Categoria.CantidadHorasCatedra;
                    if (horas > 48)
                    {
                        horas = 48;
                    }
                }
                else
                {
                    var cargo = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.CantidadHorasDocente == 0 && x.Persona.DNI == persona.Persona.DNI);
                    if (cargo.Count() > 0 && persona.CantidadHorasDocente==0)
                    {
                        horas = 24;
                    }
                    horas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.CantidadHorasDocente > 0 && x.Persona.DNI == persona.Persona.DNI && x.Persona.NOU <= persona.Persona.NOU).Sum(x => x.Persona.CantidadHorasDocente);
                    if (horas > 48)
                    {
                        horas = persona.CantidadHorasDocente - (horas - 48);
                    }
                    else
                    {
                        horas = persona.CantidadHorasDocente;
                    }
                }
                var escala = escalas.FirstOrDefault();
                renglon.Importe = Convert.ToDecimal(horas * escala.Cabecera.Valor88Hora * Convert.ToDouble( (persona.PorcentajeALiquidar / 100)));
                if (renglon.Importe > 0)
                {
                    Renglones.Add(renglon);
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                    valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                    valores.AsignacionBasica = valores.AsignacionBasica + renglon.Importe;
                    valores.RemunerativoOS = valores.RemunerativoOS + renglon.Importe;
                    valores.BrutoSindicato = valores.BrutoSindicato + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaDocente088";
            }
        }
        public void CalculaDocente011(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, List<EscalasConceptos> conceptosescalas, ValoresLiquidacionDTO valores, string error)
        {
            try
            {
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                renglon.Concepto = ConceptosTotales.Concepto11;
                int horas = 0;
                var cargos = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id==liquidacion.Id && x.Persona.DNI == persona.Persona.DNI && x.Persona.Baja == null && x.Persona.Categoria.Escalafon.Docente == true && x.Persona.Categoria.DtoSumaFija==true).OrderBy(x=>x.Persona.NOU);
                if (persona.Persona.Id==cargos.FirstOrDefault().Persona.Id)
                {
                    foreach (var cargo in cargos)
                    {
                        if (cargo.Persona.TipoDocenteCargo.Id==1)
                        {
                            if (cargo.Persona.CantidadHorasDocente > 0 && cargo.Persona.CantidadHorasDocente < cargo.Categoria.CantidadHorasCatedra)
                            {
                                horas = horas + cargo.Persona.CantidadHorasDocente;
                            }
                            else
                            {
                                horas = horas + cargo.Categoria.CantidadHorasCatedra;
                            }
                        }
                        else
                        {
                            if (cargo.Persona.CantidadHorasDocente > 0 )
                            {
                                horas = horas + cargo.Persona.CantidadHorasDocente;
                            }
                            else
                            {
                                horas = horas + cargo.Categoria.CantidadHorasCatedra;
                            }
                        }
                    }
                    if (horas > 24)
                    {
                        horas = 24;
                    }
                    renglon.Importe = Convert.ToDecimal(horas * renglon.Concepto.ValorHora * Convert.ToDouble((persona.PorcentajeALiquidar / 100)));
                    if (renglon.Importe > 0)
                    {
                        Renglones.Add(renglon);
                        valores.Bruto = valores.Bruto + renglon.Importe;
                        valores.Neto = valores.Neto + renglon.Importe;
                        valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                        valores.AsignacionBasica = valores.AsignacionBasica + renglon.Importe;
                        valores.RemunerativoOS = valores.RemunerativoOS + renglon.Importe;
                        valores.BrutoSindicato = valores.BrutoSindicato + renglon.Importe;
                    }
                }
            }
            catch
            {
                error = "CalculaDocente088";
            }
        }
        public void CalculaConceptosPorcentajeDocentes(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, List<ConceptosHaberes> conceptos, ValoresLiquidacionDTO valores,string error)
        {
            try
            {
                foreach (var concepto in conceptos.OrderBy(x => x.Signo).ThenBy(x => x.Codigo))
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = concepto;
                    if (concepto.SumaFija > 0)
                    {
                        renglon.Importe = concepto.SumaFija;
                    }
                    if (concepto.PorcentajeFijo > 0)
                    {
                        renglon.Importe = valores.Bruto * (Convert.ToDecimal(concepto.PorcentajeFijo) / 100);
                    }
                    Renglones.Add(renglon);
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                    valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                    valores.BrutoSindicato = valores.BrutoSindicato + renglon.Importe;
                    valores.RemunerativoOS = valores.RemunerativoOS + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaConceptosPorcentajeDocentes";
            }
        }
        public void CargaDescuentosDeLey(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ValoresLiquidacionDTO valores, ConceptosHaberesDTO ConceptosTotales, List<PersonasConceptos> conceptospersona,LiquidacionesMensuales liquidacionanterior, List<TablaGanancias> tablaganancias,string error)
        {
            try
            {
                decimal Remunerativos = valores.BrutoSindicato;
                if (persona.Categoria.Escalafon.Militar == true || persona.Categoria.Clero == true)
                {
                    Remunerativos = valores.Remunerativos;
                }
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                if (persona.Categoria.Escalafon.Militar == true && persona.Categoria.Clero == false)
                {
                    renglon.Concepto = ConceptosTotales.Concepto500;
                }
                else
                {
                    renglon.Concepto = ConceptosTotales.Concepto505;
                }
                if (conceptospersona.Count(x => (x.Conceptos.Codigo == 81 || x.Conceptos.Codigo == 82 || x.Conceptos.Codigo == 83) && x.Conceptos.SubCodigo!="T") == 0)
                {
                    renglon.Importe = Remunerativos * Convert.ToDecimal(0.11);
                }
                if (persona.Persona.SituacionEspecial == false)
                {
                    renglon.Importe = renglon.Importe - (Convert.ToDecimal(Renglones.Where(x => x.Concepto.Codigo == 90).Sum(x => x.Importe)) * Convert.ToDecimal(0.11));
                }
                else
                {
                    if (persona.Persona.TipoSituacionEspecial != null)
                    {
                        if (persona.Persona.TipoSituacionEspecial.CorrespondeIAF == false)
                        {
                            renglon.Importe = 0;
                        }
                    }
                }
                if (renglon.Importe > 0)
                {
                    Renglones.Add(renglon);
                }
                valores.Descuentos = valores.Descuentos + renglon.Importe;
                valores.DescuentosLey = valores.DescuentosLey + renglon.Importe;
                valores.Neto = valores.Neto - renglon.Importe;
                LiquidacionesRenglones renglon2 = new LiquidacionesRenglones();
                renglon2.Liquidacion = liquidacion;
                renglon2.Persona = persona;
                renglon2.Concepto = ConceptosTotales.Concepto940;
                renglon2.Importe = valores.RemunerativoOS * Convert.ToDecimal(0.06);
                if (renglon2.Importe > 0)
                {
                    Renglones.Add(renglon2);
                }
                valores.Descuentos = valores.Descuentos + renglon2.Importe;
                valores.DescuentosLey = valores.DescuentosLey + renglon2.Importe;
                valores.Neto = valores.Neto - renglon2.Importe;
                var nou = Context.LiquidacionesPersonas.OrderBy(x => x.Persona.NOU).FirstOrDefault(x => x.Persona.DNI == persona.Persona.DNI && x.Liquidacion.Id == liquidacion.Id).Persona.NOU;
                if (persona.Persona.EximeSeguros==false && persona.Persona.NOU == nou && ((persona.Persona.BajaReal == null || persona.Persona.BajaReal > liquidacion.FechaPeriodoInicio) || persona.Persona.Articulo62 == true) && (persona.LiquidaHaberesComplementaria == true || liquidacion.Tipo.Principal == true))
                {
                    LiquidacionesRenglones renglon3 = new LiquidacionesRenglones();
                    renglon3.Liquidacion = liquidacion;
                    renglon3.Persona = persona;
                    renglon3.Concepto = ConceptosTotales.Concepto85;
                    renglon3.Importe = renglon3.Concepto.SumaFija;
                    if (renglon3.Importe > 0)
                    {
                        Renglones.Add(renglon3);
                        valores.Descuentos = valores.Descuentos + renglon3.Importe;
                        valores.DescuentosLey = valores.DescuentosLey + renglon3.Importe;
                        valores.Neto = valores.Neto - renglon3.Importe;
                    }
                }
                if (persona.Categoria.Escalafon.Docente == true)
                {
                    LiquidacionesRenglones renglon4 = new LiquidacionesRenglones();
                    renglon4.Liquidacion = liquidacion;
                    renglon4.Persona = persona;
                    renglon4.Concepto = ConceptosTotales.Concepto505B;
                    renglon4.Importe = Remunerativos * Convert.ToDecimal(0.02);
                    if (renglon.Importe > 0)
                    {
                        Renglones.Add(renglon4);
                        valores.Descuentos = valores.Descuentos + renglon4.Importe;
                        valores.DescuentosLey = valores.DescuentosLey + renglon4.Importe;
                        valores.Neto = valores.Neto - renglon4.Importe;
                    }
                }
                if (conceptospersona.Count(x => x.FechaBaja == null && x.Autorizado != null && ((x.Conceptos.Codigo == 83 || x.Conceptos.Codigo == 81) && x.Conceptos.SubCodigo.Trim() == "")) > 0)
                {
                    LiquidacionesRenglones renglon8183 = new LiquidacionesRenglones();
                    renglon8183.Concepto = ConceptosTotales.Concepto500T;
                    renglon8183.Importe = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == liquidacionanterior.Id && x.Persona.Persona.Id == persona.Persona.Id && x.Concepto.Codigo == 500 && x.Concepto.SubCodigo == "").Sum(x => x.Importe);
                    renglon8183.Liquidacion = liquidacion;
                    renglon8183.Persona = persona;
                    if (renglon8183.Importe > 0)
                    {
                        Renglones.Add(renglon8183);
                        valores.DescuentosLey = valores.DescuentosLey + renglon8183.Importe;
                        valores.Neto = valores.Neto - renglon8183.Importe;
                    }
                }
            }
            catch 
            {
                error = "Carga Descuentos Ley";
            }


        }

        public void ProcesaBloqueos(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ValoresLiquidacionDTO valores, ConceptosHaberesDTO ConceptosTotales, List<PersonasConceptos> conceptospersona, LiquidacionesMensuales liquidacionanterior, List<TablaGanancias> tablaganancias, string error,List<Bloqueos> bloqueos)
        {
            try
            {
                var bloqueo = bloqueos.Where(x => x.Persona.Id == persona.Persona.Id);
                foreach(var concepto in bloqueo)
                {
                    for (int x=0;x<Renglones.Count();x++)
                    {
                        if (Renglones[x].Concepto.Codigo==concepto.Concepto.Codigo && Renglones[x].Concepto.SubCodigo == concepto.Concepto.SubCodigo)
                        {
                            if (Renglones[x].Importe >= concepto.Importe)
                            {
                                Renglones[x].Importe = Renglones[x].Importe - concepto.Importe;
                                valores.Bruto = valores.Bruto - concepto.Importe;
                                valores.Neto = valores.Neto - concepto.Importe;
                                if (concepto.Concepto.Remunerativo==true)
                                {
                                    valores.Remunerativos = valores.Remunerativos - concepto.Importe;
                                    valores.RemunerativoOS = valores.RemunerativoOS - concepto.Importe;
                                    valores.BrutoSindicato = valores.BrutoSindicato - concepto.Importe;
                                }
                                x = Renglones.Count();
                            }
                            else
                            {
                                error = "El importe del bloqueo es mayor al importe del concepto";
                            }
                        }
                    }
                }
            }
            catch
            {
                error = "Carga Descuentos Ley";
            }


        }
        public void CargaDescuentos(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ValoresLiquidacionDTO valores, ConceptosHaberesDTO ConceptosTotales, List<PersonasConceptos> conceptospersona,bool baja,string error,IOrderedQueryable<DescuentosMensualesRenglones> Fondos3rosGlobal, IOrderedQueryable<DescuentosMensualesRenglones> DescuentosGlobal)
        {
            try
            {
                decimal saldo30 = (valores.Bruto - valores.DescuentosLey) * Convert.ToDecimal(0.3);
                decimal saldo40 = (valores.Bruto - valores.DescuentosLey) * Convert.ToDecimal(0.4);
                bool grabar30 = true;
                bool grabar40 = true;
                if (baja == false)
                {
                    var Fondos3ros = Fondos3rosGlobal.Where(x => x.Persona.Id==persona.Persona.Id && x.Cabecera.FechaHoraAprobacion != null && x.Cabecera.Liquidacion.Periodo == persona.Liquidacion.Periodo && x.Persona.Id == persona.Persona.Id && (x.ConceptoDescuento.Entidad.Casino == true || x.ConceptoDescuento.Entidad.BBMM == true || x.ConceptoDescuento.ConceptoHaber.Signo==4 || x.ConceptoDescuento.Entidad.CentrosRecreativos==true) && (liquidacion.Tipo.SAC == false || x.ConceptoDescuento.ConceptoHaber.SAC == true)).OrderBy(x => x.ConceptoDescuento.ConceptoHaber.Prioridad);
                    foreach (var descuento in Fondos3ros)
                    {
                        if ((valores.Neto > liquidacion.Escala.ValorSMVM || persona.Categoria.Escalafon.Docente == true || persona.Categoria.Cadete == true) && ((persona.Persona.QuiebraHasta == null || persona.Persona.QuiebraHasta < DateTime.Now) || descuento.ConceptoDescuento.ConceptoHaber.Codigo == 921 || descuento.ConceptoDescuento.ConceptoHaber.Codigo == 922))
                        {
                            LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                            renglon.Liquidacion = liquidacion;
                            renglon.Persona = persona;
                            renglon.Concepto = descuento.ConceptoDescuento.ConceptoHaber;
                            renglon.Importe = descuento.ImporteCuota;
                            renglon.DescuentoRenglon = descuento;
                            if (renglon.Concepto.Entidad.BBMM == true)
                            {
                                valores.BBMM = valores.BBMM + renglon.Importe;
                            }
                            if (renglon.Concepto.Signo!=4 && liquidacion.Escala.ValorSMVM > (valores.Neto - renglon.Importe) && liquidacion.Tipo.SAC == false && persona.Categoria.Escalafon.Docente == false && persona.Categoria.Cadete == false)
                            {
                                renglon.Importe = (valores.Neto - liquidacion.Escala.ValorSMVM);
                                valores.Neto = liquidacion.Escala.ValorSMVM;
                            }
                            if (renglon.Concepto.Signo == 4)
                            {
                                renglon.Moneda = 1;
                                renglon.ClasificadorGastos = Context.ClasificadorGastos.Find(3);
                                renglon.Observaciones = "Convenio: " + descuento.Persona.Id;
                            }
                            Renglones.Add(renglon);
                            valores.Neto = valores.Neto - renglon.Importe;
                            valores.Descuentos = valores.Descuentos + renglon.Importe;
                        }
                    }
                    var descuentos = DescuentosGlobal.Where(x => x.Prestamo.Persona.Id == persona.Persona.Id && (liquidacion.Tipo.SAC == false || x.ConceptoDescuento.ConceptoHaber.SAC == true)).OrderBy(x => x.ConceptoDescuento.ConceptoHaber.Prioridad);
                    foreach (var descuento in descuentos.Where(x => x.ConceptoDescuento.ConceptoHaber.DescuentoLey == false && x.Prestamo.AprobadorUnidad == null))
                    {
                        if ((valores.Neto > liquidacion.Escala.ValorSMVM || persona.Categoria.Escalafon.Docente == true) && ((persona.Persona.QuiebraHasta == null || persona.Persona.QuiebraHasta < DateTime.Now) || descuento.ConceptoDescuento.ConceptoHaber.Codigo == 921 || descuento.ConceptoDescuento.ConceptoHaber.Codigo == 922))
                        {
                            LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                            renglon.Liquidacion = liquidacion;
                            renglon.Persona = persona;
                            if (descuento.Prestamo.LegajoId == 999999)
                            {
                                renglon.Concepto = descuento.ConceptoDescuento.ConceptoHaberCarga;
                            }
                            else
                            {
                                renglon.Concepto = descuento.ConceptoDescuento.ConceptoHaber;
                            }
                            renglon.Importe = descuento.ImporteCuota;
                            if (descuento.ConceptoDescuento.Entidad.PorcentajeDisponible == 30 && descuento.ImporteCuota > saldo30 && grabar30 == true && descuento.ConceptoDescuento.ConceptoHaber.Signo == 2)
                            {
                                renglon.Importe = saldo30;
                            }
                            if (descuento.ConceptoDescuento.Entidad.PorcentajeDisponible == 40 && descuento.ImporteCuota > saldo40 && grabar40 == true)
                            {
                                renglon.Importe = saldo40;
                            }
                            if (renglon.Importe == 0 && renglon.Concepto.PorcentajeFijo > 0)
                            {
                                if (renglon.Concepto.Entidad.Sindicato == true)
                                {
                                    renglon.Importe = valores.BrutoSindicato * (Convert.ToDecimal(renglon.Concepto.PorcentajeFijo) / 100);
                                }
                                else
                                {
                                    renglon.Importe = valores.Bruto * (Convert.ToDecimal(renglon.Concepto.PorcentajeFijo) / 100);
                                }
                            }
                            if (renglon.Concepto.PorcentajeAsignacionBasica > 0)
                            {
                                renglon.Importe = valores.AsignacionBasica * (Convert.ToDecimal(renglon.Concepto.PorcentajeFijo) / 100);
                            }
                            if (renglon.Concepto.PorcentajeRemunerativo > 0)
                            {
                                renglon.Importe = valores.Remunerativos * (Convert.ToDecimal(renglon.Concepto.PorcentajeRemunerativo) / 100);
                            }
                            if (descuento.ConceptoDescuento.Entidad.PorcentajeDisponible == 0 || (descuento.ConceptoDescuento.Entidad.PorcentajeDisponible == 30 && grabar30 == true) || (descuento.ConceptoDescuento.Entidad.PorcentajeDisponible == 40 && grabar40 == true))
                            {
                                if (renglon.Concepto.Signo == 2)
                                {
                                    valores.Neto = valores.Neto - renglon.Importe;
                                    if (liquidacion.Escala.ValorSMVM > valores.Neto && liquidacion.Tipo.SAC == false && persona.Categoria.Escalafon.Docente == false)
                                    {
                                        renglon.Importe = renglon.Importe - (liquidacion.Escala.ValorSMVM - valores.Neto);
                                        valores.Neto = liquidacion.Escala.ValorSMVM;
                                    }
                                }
                                renglon.DescuentoRenglon = descuento;
                                renglon.Observaciones = "Convenio: " + descuento.Prestamo.NumeroConvenioEntidad;
                                if (renglon.Concepto.Signo == 4)
                                {
                                    renglon.Moneda = 1;
                                    renglon.ClasificadorGastos = Context.ClasificadorGastos.Find(3);
                                }
                                Renglones.Add(renglon);
                                valores.Descuentos = valores.Descuentos + renglon.Importe;
                                if (renglon.Concepto.DescuentoLey == true)
                                {
                                    valores.DescuentosLey = valores.DescuentosLey + renglon.Importe;
                                }
                                if (renglon.Concepto.Entidad.BBMM == true)
                                {
                                    valores.BBMM = valores.BBMM + renglon.Importe;
                                }
                                if (renglon.Concepto.Codigo == 1090 && valores.BBMM == 0)
                                {
                                    valores.BBMM = valores.BBMM + renglon.Importe;
                                }
                            }
                            if (descuento.ConceptoDescuento.Entidad.PorcentajeDisponible == 30 && grabar30 == true && renglon.Concepto.Signo == 2)
                            {
                                saldo30 = saldo30 - renglon.Importe;
                            }
                            if (descuento.ConceptoDescuento.Entidad.PorcentajeDisponible == 40 && grabar40 == true && renglon.Concepto.Signo == 2)
                            {
                                saldo40 = saldo40 - renglon.Importe;
                            }
                            if (saldo30 <= 0)
                            {
                                grabar30 = false;
                            }
                            if (saldo40 <= 0)
                            {
                                grabar40 = false;
                            }
                        }
                    }

                    if (valores.BBMM > 0 && (persona.Persona.QuiebraHasta == null || persona.Persona.QuiebraHasta < DateTime.Now))
                    {
                        LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                        renglon.Liquidacion = liquidacion;
                        renglon.Persona = persona;
                        renglon.Concepto = ConceptosTotales.Concepto705;
                        renglon.Importe = Convert.ToDecimal(valores.Haber) * Convert.ToDecimal(0.02);
                        Renglones.Add(renglon);
                        valores.Descuentos = valores.Descuentos + renglon.Importe;
                        valores.Neto = valores.Neto - renglon.Importe;
                    }
                    //if (Renglones.Count(x => x.Concepto.Codigo == 941 || x.Concepto.Codigo == 942 || x.Concepto.Codigo == 943) == 0 && persona.Categoria.Escalafon.Civil == true && liquidacion.Tipo.SAC==false)
                    //{
                    //    decimal bruto = 0;
                    //    if (liquidacion.Tipo.SAC == true)
                    //    {
                    //        bruto = valores.Bruto;
                    //    }
                    //    else
                    //    {
                    //        bruto = Context.LiquidacionesRenglones.Where(x => x.NoPresupuestario == false && (x.Liquidacion.Tipo.Id == 2 || x.Liquidacion.Tipo.Principal == true) && x.Persona.Persona.Id == persona.Persona.Id && x.Liquidacion.FechaPeriodoInicio == liquidacion.FechaPeriodoInicio.AddMonths(-2) && x.Concepto.Haber == true).Sum(x => x.Importe);
                    //    }
                    //    LiquidacionesRenglones renglon4 = new LiquidacionesRenglones();
                    //    renglon4.Liquidacion = liquidacion;
                    //    renglon4.Persona = persona;
                    //    renglon4.Concepto = ConceptosTotales.Concepto944;
                    //    renglon4.Importe = Convert.ToDecimal(bruto) * Convert.ToDecimal(0.005 * 0.35);
                    //    Renglones.Add(renglon4);
                    //    valores.Descuentos = valores.Descuentos + renglon4.Importe;
                    //    valores.Neto = valores.Neto - renglon4.Importe;
                    //    LiquidacionesRenglones renglon6 = new LiquidacionesRenglones();
                    //    renglon6.Liquidacion = liquidacion;
                    //    renglon6.Persona = persona;
                    //    renglon6.Concepto = ConceptosTotales.Concepto944;
                    //    renglon6.Importe = Convert.ToDecimal(bruto) * Convert.ToDecimal(0.005 * 0.65);
                    //    Renglones.Add(renglon6);
                    //    valores.Descuentos = valores.Descuentos + renglon6.Importe;
                    //    valores.Neto = valores.Neto - renglon6.Importe;
                    //}
                    var comparativos = Context.ComparaRenglones.Where(x => x.Persona.Id == persona.Persona.Id);
                    foreach (var rengloncomparativo in comparativos)
                    {
                        var renglonborrar = Renglones.FirstOrDefault(x => x.Concepto.Id == rengloncomparativo.ConceptoOrigen.Id);
                        if (renglonborrar != null)
                        {
                            LiquidacionesRenglones renglon7 = new LiquidacionesRenglones();
                            if (rengloncomparativo.Porcentaje > 0)
                            {
                                renglon7.Importe = renglonborrar.Importe;
                                renglonborrar.Importe = renglonborrar.Importe * (rengloncomparativo.Porcentaje / 100);
                                renglon7.Importe = renglon7.Importe - renglonborrar.Importe;

                            }
                            else if (rengloncomparativo.Importe == 0)
                            {
                                renglon7.Importe = renglonborrar.Importe;
                                Renglones.Remove(renglonborrar);
                            }
                            else
                            {
                                renglon7.Importe = renglonborrar.Importe - rengloncomparativo.Importe;
                                renglonborrar.Importe = rengloncomparativo.Importe;
                            }
                            renglon7.Liquidacion = liquidacion;
                            renglon7.Persona = persona;
                            renglon7.Concepto = rengloncomparativo.ConceptoDestino;
                            renglon7.ClasificadorGastos = Context.ClasificadorGastos.Find(3);
                            renglon7.Moneda = 1;
                            Renglones.Add(renglon7);
                        }
                    }
                    foreach (var renglonagregar in descuentos.Where(x => x.Prestamo.AprobadorUnidad != null))
                    {
                        LiquidacionesRenglones renglon8 = new LiquidacionesRenglones();
                        renglon8.Importe = renglonagregar.ImporteCuota;
                        renglon8.Persona = persona;
                        renglon8.Liquidacion = liquidacion;
                        renglon8.Concepto = renglonagregar.ConceptoDescuento.ConceptoHaber;
                        renglon8.ClasificadorGastos = Context.ClasificadorGastos.Find(3);
                        renglon8.DescuentoRenglon = renglonagregar;
                        Renglones.Add(renglon8);
                    }
                }

            }
            catch
            {
                error = "Carga Descuentos";
            }
        }

        public void CalculaGanancias(string cuil,int PeriodoInicial,int PeriodoFinal,LiquidacionesMensuales liquidacion,List<TablaGanancias> tablaganancias, ConceptosHaberesDTO ConceptosTotales,decimal TopeDomestico,decimal MinimoImponible,int mes,ValoresGanancias valorganancia,List<ConceptosGananciasDTO> conceptos)
        {
            var PersonaCarga = Context.LiquidacionesPersonas.OrderByDescending(x => x.Bruto).FirstOrDefault(x => x.Persona.Cuil == cuil && x.Liquidacion.Id == liquidacion.Id);
            try
            {
                var periodos = Context.LiquidacionesPersonas.Where(x => x.Persona.Cuil == cuil && x.Liquidacion.Periodo >= PeriodoInicial && x.Liquidacion.Periodo <= liquidacion.Periodo && x.Liquidacion.Periodo <= PeriodoFinal && x.Liquidacion.Tipo.Id <= 3).GroupBy(x => 1)
                        .Select(z => new {
                            Bruto = z.Sum(x => (x.Unidad.ExcentoGanancias == true || x.ExentoGananciasAntartico == true || x.BrutoAntartico>0) ? 0 : (x.RemunerativoGanancias - x.Transitorios)),
                            Prorrateo = z.Sum(x => x.Prorrateables),
                            BrutoMes = z.Sum(x => (x.Unidad.ExcentoGanancias == false || x.ExentoGananciasAntartico == true) && x.Liquidacion.Id == liquidacion.Id ? (x.RemunerativoGanancias - x.Transitorios) : 0),
                            SacMes = z.Sum(x => x.Liquidacion.Id == liquidacion.Id ? x.SAC : 0),
                            TopeDescuento = z.Sum(x => x.Liquidacion.Id == liquidacion.Id ? x.Bruto : 0),
                            Transitorios = z.Sum(x => x.BrutoAntartico==0? (((x.Transitorios / (13 - (x.Liquidacion.Periodo - (Convert.ToDateTime(x.Liquidacion.FechaPeriodoInicio).Year * 100)))) * (((mes + 1) - (x.Liquidacion.Periodo - (Convert.ToDateTime(x.Liquidacion.FechaPeriodoInicio).Year * 100)))))):0),
                            Descontado = z.Sum(x => (x.Liquidacion.Periodo <= liquidacion.Periodo && x.Liquidacion.Id != liquidacion.Id && x.DescontadoGanancias > 0) ? x.DescontadoGanancias : 0),
                            Aportes = z.Sum(x => x.BrutoAntartico==0? x.Aportes:0),
                            ObraSocial = z.Sum(x => x.BrutoAntartico==0? x.OSocial:0),
                            Sindicatos = z.Sum(x => x.Sindicatos),
                            RemunerativoMes = z.Sum(x => x.Unidad.ExcentoGanancias == false && x.Liquidacion.Id == liquidacion.Id ? x.RemunerativoGanancias : 0),
                            Seguros = z.Sum(x => x.Seguros),
                            PagoACuentaArt8 = z.Sum(x => x.PagoACuentaArt8),
                            GananciaEA=z.Sum(x=>x.Liquidacion.Id==liquidacion.Id? x.GananciasEjercicioAnterior:0),
                            BrutoSAC = z.Sum(x => x.Liquidacion.Id == liquidacion.Id ? x.BrutoSAC : 0),
                            Reintegrado = z.Sum(x => (x.Liquidacion.Periodo <= liquidacion.Periodo && x.Liquidacion.Id != liquidacion.Id && Math.Abs(x.ReintegradoGanancias) > 0) ? Math.Abs(x.ReintegradoGanancias) : 0),
                            BrutoAntartico= z.Sum(x=>x.BrutoAntartico)
                        }).ToList();
                if (periodos.Count() == 0)
                {
                    return;
                }
                if (periodos.FirstOrDefault().Bruto / mes < liquidacion.MinimoGananciasSoltero && periodos.FirstOrDefault().Bruto / mes > 0)
                {
                    return;
                }
                var excencion = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Persona.Cuil == cuil && (x.Concepto.Codigo == 89 || (x.Concepto.Codigo == 10 && x.Concepto.SubCodigo == "A")));
                if (excencion.Count() > 0)
                {
                    return;
                }
                var excencion2 = Context.PersonasConceptos.Where(x => (x.Conceptos.Codigo == 300 || x.Conceptos.Codigo == 5300) && x.Anulaconcepto == true && x.Desde <= liquidacion.FechaPeriodoInicio && x.Hasta >= liquidacion.FechaPeriodoFinal && x.FechaBaja == null && x.Persona.Cuil == cuil);
                if (excencion2.Count() > 0)
                {
                    return;
                }
                if(periodos.FirstOrDefault().GananciaEA>=periodos.FirstOrDefault().BrutoMes*Convert.ToDecimal(.35))
                {
                    var renglon = Context.LiquidacionesRenglones.FirstOrDefault(x => x.Persona.Id == PersonaCarga.Id && x.Liquidacion.Id == liquidacion.Id && x.Concepto.Codigo == 300 && x.Concepto.SubCodigo == "T");
                    if(renglon!=null)
                    {
                        renglon.Importe = periodos.FirstOrDefault().BrutoMes * Convert.ToDecimal(.35);
                        Context.LiquidacionesRenglones.Update(renglon);
                        return;
                    }
                }
                bool nuevocertificado = false;
                var certificado = Context.CertificacionesGanancias.FirstOrDefault(x => x.Persona.Cuil == cuil && x.LiquidacionMensual.Id == liquidacion.Id);
                if (certificado == null)
                {
                    nuevocertificado = true;
                    certificado = new CertificacionesGanancias();
                }
                certificado.LiquidacionMensual = liquidacion;
                certificado.Desde = Convert.ToDateTime(liquidacion.FechaPeriodoInicio.Year.ToString() + "-01-01");
                certificado.Hasta = liquidacion.FechaPeriodoFinal;
                certificado.Haberes = periodos.FirstOrDefault().Bruto;
                decimal brutomes = periodos.FirstOrDefault().BrutoMes;
                decimal sacmes = periodos.FirstOrDefault().SacMes;
                certificado.Pagado = periodos.FirstOrDefault().Descontado;
                certificado.Reintegrado = periodos.FirstOrDefault().Reintegrado;
                decimal transitorios = periodos.FirstOrDefault().Transitorios;
                decimal topedescuento = periodos.FirstOrDefault().TopeDescuento;
                certificado.Aportes = periodos.FirstOrDefault().Aportes;
                certificado.Seguros = periodos.FirstOrDefault().Seguros;
                certificado.ObraSocial = periodos.FirstOrDefault().ObraSocial;
                certificado.Sindicato = periodos.FirstOrDefault().Sindicatos;
                certificado.PagoACuentaArt8 = periodos.FirstOrDefault().PagoACuentaArt8;
                certificado.PagoACuenta = 0;
                certificado.RetribucionesNoHabituales = transitorios;
                certificado.RemuneracionesOtrosEmpleos = 0;
                certificado.AportesOtrosEmpleos = 0;
                certificado.SindicatoOtrosEmpleos = 0;
                certificado.RetencionesOtrosEmpleos = 0;
                certificado.ProrrateoSAC = 0;
                certificado.SAC1 = 0;
                certificado.BrutoAntertico = periodos.FirstOrDefault().BrutoAntartico;
                certificado.ObraSocialOtrosEmpleos = 0;
                if (mes >= 6 )
                {
                    var periodossac = Context.LiquidacionesPersonas.Where(x => x.Persona.Cuil == cuil && x.Liquidacion.Periodo >= PeriodoInicial && x.Liquidacion.Periodo < PeriodoFinal + 5 && x.Liquidacion.FechaPeriodoFinal.Month<12 && (x.Liquidacion.Tipo.Id==1 || x.Liquidacion.Tipo.Id==3)).GroupBy(x => 1).Select(z => new { SAC = z.Sum(x => x.SAC), Aportes = z.Sum(x => x.Aportes), OSocial = z.Sum(x => x.OSocial) }).ToList();
                    if (periodossac.Count > 0)
                    {
                        certificado.SAC1 = periodossac.FirstOrDefault().SAC;
                    }
                }
                if (mes >= 12)
                {
                    var periodossac = Context.LiquidacionesPersonas.Where(x => x.Persona.Cuil == cuil && x.Liquidacion.Periodo == liquidacion.Periodo && x.Liquidacion.Tipo.SAC == true).GroupBy(x => 1).Select(z => new { SAC = z.Sum(x => x.SAC), Aportes = z.Sum(x => x.Aportes), OSocial = z.Sum(x => x.OSocial) }).ToList();
                    if (periodossac.Count > 0)
                    {
                        certificado.SAC2 = periodossac.FirstOrDefault().SAC;
                    }
                }
                else
                {
                    if (mes <= 6)
                    {
                        if (certificado.SAC1==0)
                        {
                            if (mes==6)
                            {
                                certificado.SAC1 = (periodos.FirstOrDefault().BrutoSAC / 12) * mes;
                                certificado.Aportes += certificado.ProrrateoSAC * Convert.ToDecimal(.11);
                                certificado.ObraSocial += certificado.ProrrateoSAC * Convert.ToDecimal(.06);
                            }
                            else
                            {
                                if (PersonaCarga.Persona.Baja == null || PersonaCarga.Persona.Baja>liquidacion.FechaPeriodoFinal)
                                {
                                    certificado.ProrrateoSAC = (periodos.FirstOrDefault().BrutoSAC / 12) * mes;
                                }
                                else
                                {

                                    certificado.SAC1 = Context.LiquidacionesRenglones.Where(x=>x.Persona.Id==PersonaCarga.Id && x.Concepto.Codigo==10 && x.Concepto.SubCodigo=="T").Sum(x=>x.Importe);
                                }
                                certificado.Aportes += certificado.ProrrateoSAC * Convert.ToDecimal(.11);
                                certificado.ObraSocial += certificado.ProrrateoSAC * Convert.ToDecimal(.06);
                            }
                        }
                    }
                    else
                    {
                        if (PersonaCarga.Persona.Baja==null)
                        {
                            certificado.ProrrateoSAC = (periodos.FirstOrDefault().BrutoSAC / 12) * (mes - 6);
                        }
                        certificado.Aportes += certificado.ProrrateoSAC * Convert.ToDecimal(.11);
                        certificado.ObraSocial += certificado.ProrrateoSAC * Convert.ToDecimal(.06);
                    }
                }
                if (periodos.Sum(x => x.Prorrateo) > 0 && brutomes > 0)
                {
                    var prorrateo = Context.LiquidacionesPersonas.Where(x => x.Persona.Cuil == cuil && x.Liquidacion.Periodo >= PeriodoInicial && x.Liquidacion.Periodo <= liquidacion.Periodo && x.Liquidacion.Periodo <= PeriodoFinal && x.Liquidacion.Tipo.Id <= 3 && x.Prorrateables > 0).Select(z => new { Mes = Convert.ToInt32(z.Liquidacion.Periodo.ToString().Substring(4, 2)), Prorrateo = z.Prorrateables }).ToList();
                    foreach (var registro in prorrateo)
                    {
                        certificado.RetribucionesNoHabituales += ((registro.Prorrateo / (13 - registro.Mes) * (1 + mes - registro.Mes)));
                    }
                }
                else
                {
                    var prorrateo = Context.LiquidacionesPersonas.Where(x => x.Persona.Cuil == cuil && x.Liquidacion.Periodo >= PeriodoInicial && x.Liquidacion.Periodo <= liquidacion.Periodo && x.Liquidacion.Periodo <= PeriodoFinal && x.Liquidacion.Tipo.Id <= 3 && x.Prorrateables > 0).Select(z => new { Mes = Convert.ToInt32(z.Liquidacion.Periodo.ToString().Substring(4, 2)), Prorrateo = z.Prorrateables }).ToList();
                    foreach (var registro in prorrateo)
                    {
                        certificado.RetribucionesNoHabituales += registro.Prorrateo;
                    }
                }
                int ejercicio = Convert.ToInt32(liquidacion.Periodo.ToString().Substring(0, 4));
                var cabecera = Context.PresentacionesGanancias.OrderByDescending(x => x.NumeroPresentacion).FirstOrDefault(x => x.Ejercicio == ejercicio && x.Persona.Cuil == cuil);
                if (cabecera != null)
                {
                    certificado.UltimaPresentacion = cabecera;
                    var agente = Context.PresentacionesGananciasEmpleadores.Where(x => x.Cabecera.Id == cabecera.Id && x.AgenteRetencion == true);
                    if (agente.Count() > 0)
                    {
                        return;
                    }
                    var otrosempleos = Context.PresentacionesGananciasEmpleadores.Where(x => x.Cabecera.Id == cabecera.Id);
                    certificado.EmpleadorAgenteRetencion = otrosempleos.FirstOrDefault();
                    foreach (var otro in otrosempleos)
                    {
                        if (otro.Mes <= mes)
                        {
                            certificado.RemuneracionesOtrosEmpleos += otro.GananciaBruta + otro.SAC+otro.RetribucionesNoHabituales+otro.Ajuste;
                            certificado.AportesOtrosEmpleos += otro.SeguridadSocial;
                            certificado.SindicatoOtrosEmpleos += otro.Sindicato;
                            certificado.RetencionesOtrosEmpleos += otro.RetencionesGanancias;
                            certificado.OtroEmpleadorCUIT = otro.CUIT.ToString();
                            certificado.OtroEmpleadorRazonSocial = otro.Denominacion;
                            certificado.ObraSocialOtrosEmpleos += otro.ObraSocial;
                        }
                    }
                    var deducciones = Context.PresentacionesGananciasDeducciones.Where(x => x.Cabecera.Id == cabecera.Id && x.Concepto.Habilitado == true && x.MesInicio <= mes);
                    certificado.HonorariosMedicos = 0;
                    certificado.Donaciones = 0;
                    certificado.Intereses = 0;
                    certificado.GastosSepelio = 0;
                    certificado.SegurosMixtos = 0;
                    certificado.SegurosRetiroPrivado = 0;
                    certificado.AportesAlCapitalSocial = 0;
                    certificado.MedicinaPrepaga = 0;
                    certificado.ServicioDomestico = 0;
                    certificado.Indumentaria = 0;
                    certificado.Alquileres = 0;
                    certificado.OtrasDeducciones = 0;
                    certificado.GastosEducacion = 0;
                    certificado.BeneficiosParaLocadores = 0;
                    //certificado.GananciaNoImponible = (valorganancia.GananciaNoImponible / 12) * mes;
                    certificado.GananciaNoImponible = valorganancia.GananciaNoImponible;
                    certificado.RemuneracionComputable = certificado.Haberes + certificado.RetribucionesNoHabituales + certificado.ProrrateoSAC + certificado.SAC1 + certificado.SAC2 + certificado.RemuneracionesOtrosEmpleos;
                    //certificado.DeduccionEspecial = (valorganancia.DeduccionEspecial / 12) * mes;
                    certificado.DeduccionEspecial = valorganancia.DeduccionEspecial;
                    certificado.Esposa = 0;
                    certificado.Hijos = 0;
                    var familiares = Context.PresentacionesGananciasFamiliares.Where(x => x.Cabecera.Id == cabecera.Id && x.Parentescos != null);
                    foreach (var familiar in familiares)
                    {
                        int cantidadmeses = mes;
                        int mesfinal = familiar.MesFinal;
                        if (mesfinal > mes)
                        {
                            mesfinal = mes;
                        }
                        if (familiar.MesInicio > 1)
                        {
                            cantidadmeses = cantidadmeses - (familiar.MesInicio - 1);
                        }
                        if (familiar.MesFinal < mes)
                        {
                            cantidadmeses = cantidadmeses - (mes - mesfinal);
                        }
                        if (cantidadmeses < 0)
                        {
                            cantidadmeses = 0;
                        }
                        if (familiar.Parentescos.Id == 1 || familiar.Parentescos.Id == 6)
                        {
                            //                            certificado.Esposa = certificado.Esposa + ((valorganancia.Esposa / Convert.ToDecimal(12)) * Convert.ToDecimal(cantidadmeses));
                            certificado.Esposa = certificado.Esposa + (((valorganancia.Esposa / mes) * Convert.ToDecimal(cantidadmeses))*(familiar.Porcentaje/100));
                        }
                        else
                        {
                            if (familiar.Parentescos.Id == 4 || familiar.Parentescos.Id == 5)
                            {
                                //                                certificado.Hijos = certificado.Hijos + ((valorganancia.HijoIncapacitado / Convert.ToDecimal(12)) * Convert.ToDecimal(cantidadmeses));
                                                                certificado.Hijos = certificado.Hijos + (((valorganancia.HijoIncapacitado /mes) * Convert.ToDecimal(cantidadmeses)) * (familiar.Porcentaje / 100));
                            }
                            else
                            {
                                //   certificado.Hijos = certificado.Hijos + ((valorganancia.Hijo / Convert.ToDecimal(12)) * Convert.ToDecimal(cantidadmeses));
                                   certificado.Hijos = certificado.Hijos + (((valorganancia.Hijo /mes) * Convert.ToDecimal(cantidadmeses)) * (familiar.Porcentaje / 100));
                            }
                        }
                    }
                    certificado.TotalDeduccionesEspeciales = certificado.GananciaNoImponible + certificado.DeduccionEspecial + certificado.Esposa + certificado.Hijos;
                    foreach (var deduccion in deducciones)
                    {
                        int mesinicio = deduccion.MesInicio;
                        int mesfinal = deduccion.MesFinal;
                        if (mesfinal > mes)
                        {
                            mesfinal = mes;
                        }
                        decimal Importe = deduccion.Importe * ((mesfinal - mesinicio) + 1);
                        switch (deduccion.Concepto.Id)
                        {
                            case 1:
                                certificado.HonorariosMedicos += Importe;
                                break;
                            case 2:
                                certificado.Seguros += Importe;
                                break;
                            case 3:
                                certificado.Donaciones += Importe;
                                break;
                            case 4:
                                certificado.Intereses += Importe;
                                break;
                            case 5:
                                certificado.GastosSepelio += Importe;
                                break;
                            case 6:
                                certificado.MedicinaPrepaga += Importe;
                                break;
                            case 7:
                                certificado.ServicioDomestico += Importe;
                                break;
                            case 9:
                                certificado.Indumentaria += Importe;
                                break;
                            case 10:
                                certificado.Alquileres += Importe;
                                break;
                            case 11:
                                certificado.SegurosMixtos += Importe;
                                break;
                            case 12:
                                certificado.SegurosRetiroPrivado += Importe;
                                break;
                            case 13:
                                certificado.AportesAlCapitalSocial += Importe;
                                break;
                            case 16:
                                certificado.OtrasDeducciones += Importe;
                                break;
                            case 33:
                                certificado.GastosEducacion += Importe;
                                break;
                            case 34:
                                certificado.OtrasDeducciones += Importe;
                                break;
                            case 35:
                                certificado.OtrasDeducciones += Importe;
                                break;
                            case 28:
                                certificado.PagoACuenta += Importe;
                                break;
                            case 29:
                                certificado.PagoACuenta += Importe;
                                break;
                            case 30:
                                certificado.PagoACuenta += Importe;
                                break;
                            case 31:
                                certificado.PagoACuenta += Importe;
                                break;
                            case 32:
                                certificado.PagoACuenta += Importe;
                                break;
                        }
                    }
                    if (brutomes == 0 && mes != 12)
                    {
                        certificado.PagoACuenta = 0;
                    }
                    var exterior = Context.PersonasExterior.FirstOrDefault(x => x.Persona.Cuil == cuil && Convert.ToDateTime(x.HastaGanancias).Year >= liquidacion.FechaPeriodoInicio.Year && x.FechaBaja == null);
                    if (exterior != null)
                    {

                        var concepto = conceptos.FirstOrDefault(x => x.Cuil == cuil);
                        if (concepto != null)
                        {
                            PeriodoInicial = Convert.ToInt32(Convert.ToDateTime(concepto.Desde).ToString("yyyyMM"));
                            if (Convert.ToDateTime(concepto.Hasta)<Convert.ToDateTime(liquidacion.FechaPeriodoInicio))
                            {
                                PeriodoFinal = Convert.ToInt32(Convert.ToDateTime(concepto.Desde).ToString("yyyyMM"));
                            }
                        }
                        decimal obrasocial = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Periodo <= PeriodoFinal && x.Liquidacion.Periodo >= PeriodoInicial && x.Persona.Persona.Cuil == cuil && (x.Concepto.Codigo == 54 || x.Concepto.Codigo == 47 || (x.Concepto.Codigo == 53 && (x.Concepto.SubCodigo == "T" || x.Concepto.SubCodigo == "Z")))).Sum(x => x.Importe - x.ImporteBloqueado);
                        decimal cargoobrasocial = Context.LiquidacionesRenglones.Where(x =>  x.Liquidacion.Periodo <= PeriodoFinal && x.Liquidacion.Periodo >= PeriodoInicial && x.Persona.Persona.Cuil == cuil && (x.Concepto.Codigo == 5054 || (x.Concepto.Codigo == 5047 && x.Periodo > 202512))).Sum(x => x.Importe - x.ImporteBloqueado);
                        obrasocial = obrasocial - cargoobrasocial;
                        if (obrasocial < 0)
                        {
                            obrasocial = 0;
                        }
                        certificado.ObraSocialOtrosEmpleos = certificado.ObraSocialOtrosEmpleos + (obrasocial);
                        decimal alquiler = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Periodo <= PeriodoFinal && x.Liquidacion.Periodo >= PeriodoInicial && x.Persona.Persona.Cuil == cuil && x.Concepto.Codigo == 53 && (x.Concepto.SubCodigo != "T" && x.Concepto.SubCodigo != "Z")).Sum(x => x.Importe - x.ImporteBloqueado);
                        decimal cargoalquiler = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Periodo <= PeriodoFinal && x.Liquidacion.Periodo >= PeriodoInicial && x.Persona.Persona.Cuil == cuil && x.Concepto.Codigo == 5053).Sum(x => x.Importe - x.ImporteBloqueado);
                        certificado.Alquileres = certificado.Alquileres + (alquiler - cargoalquiler);
                        decimal conceptossuma = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Periodo <= PeriodoFinal && x.Liquidacion.Periodo >= PeriodoInicial && x.Persona.Persona.Cuil == cuil && (x.Concepto.Codigo == 36 || x.Concepto.Codigo == 48 || x.Concepto.Codigo == 53 || x.Concepto.Codigo == 54 || (x.Concepto.Codigo == 47 && (x.Concepto.SubCodigo == "T" || x.Concepto.SubCodigo == "Z")))).Sum(x => x.Importe - x.ImporteBloqueado);
                        decimal conceptosresta = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Periodo <= PeriodoFinal && x.Liquidacion.Periodo >= PeriodoInicial && x.Persona.Persona.Cuil == cuil && (x.Concepto.Codigo == 5036 || x.Concepto.Codigo == 5048 || x.Concepto.Codigo == 5053 || x.Concepto.Codigo == 5054)).Sum(x => x.Importe - x.ImporteBloqueado);
                        certificado.RemuneracionesOtrosEmpleos = certificado.RemuneracionesOtrosEmpleos + (conceptossuma - conceptosresta);
                        certificado.Haberes = certificado.Haberes - (conceptossuma - conceptosresta);
                    }
                    certificado.Intereses = SeteaTopeDeduccion(certificado, Context.ConceptosDeducciones.Find(4), certificado.Intereses, mes);
                    certificado.Alquileres = SeteaTopeDeduccion(certificado, Context.ConceptosDeducciones.Find(10), certificado.Alquileres, mes);
                    certificado.GastosEducacion = SeteaTopeDeduccion(certificado, Context.ConceptosDeducciones.Find(33), certificado.GastosEducacion, mes);
                    certificado.Seguros = SeteaTopeDeduccion(certificado, Context.ConceptosDeducciones.Find(2), certificado.Seguros, mes);
                    certificado.SegurosMixtos = SeteaTopeDeduccion(certificado, Context.ConceptosDeducciones.Find(11), certificado.SegurosMixtos, mes);
                    certificado.SegurosRetiroPrivado = SeteaTopeDeduccion(certificado, Context.ConceptosDeducciones.Find(12), certificado.SegurosRetiroPrivado, mes);
                    certificado.GastosSepelio = SeteaTopeDeduccion(certificado, Context.ConceptosDeducciones.Find(5), certificado.GastosSepelio, mes);
                    certificado.HonorariosMedicos = SeteaTopeDeduccion(certificado, Context.ConceptosDeducciones.Find(1), certificado.HonorariosMedicos, mes);
                    certificado.Donaciones = SeteaTopeDeduccion(certificado, Context.ConceptosDeducciones.Find(3), certificado.Donaciones, mes);
                    certificado.MedicinaPrepaga = SeteaTopeDeduccion(certificado, Context.ConceptosDeducciones.Find(6), certificado.MedicinaPrepaga, mes);
                    certificado.ServicioDomestico = SeteaTopeDeduccion(certificado, Context.ConceptosDeducciones.Find(7), certificado.ServicioDomestico, mes);
                    certificado.AportesAlCapitalSocial = SeteaTopeDeduccion(certificado, Context.ConceptosDeducciones.Find(13), certificado.AportesAlCapitalSocial, mes);
                }
                else
                {
                    certificado.RetencionesOtrosEmpleos = 0;
                    certificado.AportesOtrosEmpleos = 0;
                    certificado.SindicatoOtrosEmpleos = 0;
                    certificado.RetencionesOtrosEmpleos = 0;
                    certificado.ObraSocialOtrosEmpleos = 0;
                    certificado.HonorariosMedicos = 0;
                    certificado.Donaciones = 0;
                    certificado.Intereses = 0;
                    certificado.GastosSepelio = 0;
                    certificado.SegurosMixtos = 0;
                    certificado.SegurosRetiroPrivado = 0;
                    certificado.AportesAlCapitalSocial = 0;
                    certificado.MedicinaPrepaga = 0;
                    certificado.ServicioDomestico = 0;
                    certificado.Indumentaria = 0;
                    certificado.Alquileres = 0;
                    certificado.OtrasDeducciones = 0;
                    certificado.GastosEducacion = 0;
                    certificado.BeneficiosParaLocadores = 0;
                    certificado.Seguros = SeteaTopeDeduccion(certificado, Context.ConceptosDeducciones.Find(2), certificado.Seguros, mes);
                    //certificado.GananciaNoImponible = (valorganancia.GananciaNoImponible / 12) * mes;
                    //certificado.DeduccionEspecial = (valorganancia.DeduccionEspecial / 12) * mes;
                    certificado.GananciaNoImponible = valorganancia.GananciaNoImponible;
                    certificado.DeduccionEspecial = valorganancia.DeduccionEspecial;
                    certificado.Esposa = 0;
                    certificado.Hijos = 0;
                    var exterior = Context.PersonasExterior.FirstOrDefault(x => x.Persona.Cuil == cuil && Convert.ToDateTime(x.HastaGanancias).Year >= liquidacion.FechaPeriodoInicio.Year && x.FechaBaja == null);
                    if (exterior != null)
                    {
                        var concepto = conceptos.FirstOrDefault(x => x.Cuil == cuil);
                        if (concepto != null)
                        {
                            PeriodoInicial = Convert.ToInt32(Convert.ToDateTime(concepto.Desde).ToString("yyyyMM"));
                        }
                        decimal obrasocial = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Periodo <= PeriodoFinal && x.Liquidacion.Periodo >= PeriodoInicial && x.Persona.Persona.Cuil == cuil && (x.Concepto.Codigo == 54 || x.Concepto.Codigo == 47 || (x.Concepto.Codigo == 53 && (x.Concepto.SubCodigo == "T" || x.Concepto.SubCodigo == "Z")))).Sum(x => x.Importe - x.ImporteBloqueado);
                        decimal cargoobrasocial = Context.LiquidacionesRenglones.Where(x => x.Periodo>=202512 && x.Liquidacion.Periodo <= PeriodoFinal && x.Liquidacion.Periodo >= PeriodoInicial && x.Persona.Persona.Cuil == cuil && (x.Concepto.Codigo == 5054 || x.Concepto.Codigo == 5047)).Sum(x => x.Importe - x.ImporteBloqueado);
                        obrasocial = obrasocial - cargoobrasocial;
                        if (obrasocial < 0)
                        {
                            obrasocial = 0;
                        }
                        certificado.ObraSocialOtrosEmpleos = certificado.ObraSocialOtrosEmpleos + (obrasocial);
                        decimal alquiler = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Periodo <= PeriodoFinal && x.Liquidacion.Periodo >= PeriodoInicial && x.Persona.Persona.Cuil == cuil && x.Concepto.Codigo == 53 && (x.Concepto.SubCodigo != "T" && x.Concepto.SubCodigo != "Z")).Sum(x => x.Importe - x.ImporteBloqueado);
                        decimal cargoalquiler = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Periodo <= PeriodoFinal && x.Liquidacion.Periodo >= PeriodoInicial && x.Persona.Persona.Cuil == cuil && x.Concepto.Codigo == 5053).Sum(x => x.Importe - x.ImporteBloqueado);
                        certificado.Alquileres = certificado.Alquileres + (alquiler - cargoalquiler);
                        decimal conceptossuma = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Periodo <= PeriodoFinal && x.Liquidacion.Periodo >= PeriodoInicial && x.Persona.Persona.Cuil == cuil && (x.Concepto.Codigo == 36 || x.Concepto.Codigo == 48 || x.Concepto.Codigo == 53 || x.Concepto.Codigo == 54 || (x.Concepto.Codigo == 47 && (x.Concepto.SubCodigo == "T" || x.Concepto.SubCodigo == "Z")))).Sum(x => x.Importe - x.ImporteBloqueado);
                        decimal conceptosresta = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Periodo <= PeriodoFinal && x.Liquidacion.Periodo >= PeriodoInicial && x.Persona.Persona.Cuil == cuil && (x.Concepto.Codigo == 5036  || x.Concepto.Codigo == 5048 || x.Concepto.Codigo == 5053 || x.Concepto.Codigo == 5054 || x.Concepto.Codigo==5047)).Sum(x => x.Importe - x.ImporteBloqueado);
                        certificado.RemuneracionesOtrosEmpleos = certificado.RemuneracionesOtrosEmpleos + (conceptossuma - conceptosresta);
                        certificado.Haberes = certificado.Haberes - (conceptossuma - conceptosresta);
                    }
                    certificado.RemuneracionComputable = certificado.Haberes + certificado.RetribucionesNoHabituales + certificado.ProrrateoSAC + certificado.SAC1 + certificado.SAC2 + certificado.RemuneracionesOtrosEmpleos;
                    certificado.Alquileres = SeteaTopeDeduccion(certificado, Context.ConceptosDeducciones.Find(10), certificado.Alquileres, mes);
                    certificado.TotalDeduccionesEspeciales = certificado.GananciaNoImponible + certificado.DeduccionEspecial + certificado.Esposa + certificado.Hijos;
                }
                if (certificado.Esposa > 0 && certificado.Hijos > 0 && (certificado.Haberes + certificado.RemuneracionesOtrosEmpleos) / mes < liquidacion.MinimoGananciasCasado)
                {
                    return;
                }
                certificado.TotalDeducciones = certificado.Aportes + certificado.ObraSocial + certificado.Sindicato + certificado.AportesOtrosEmpleos + certificado.ObraSocialOtrosEmpleos + certificado.SindicatoOtrosEmpleos + certificado.MedicinaPrepaga + certificado.Seguros + certificado.SegurosMixtos + certificado.SegurosRetiroPrivado + certificado.GastosSepelio + certificado.Donaciones + certificado.HonorariosMedicos + certificado.Intereses + certificado.ServicioDomestico + certificado.Alquileres + certificado.Indumentaria + certificado.Viaticos + certificado.GastosEducacion + certificado.OtrasDeducciones+certificado.AportesAlCapitalSocial;
                certificado.DoceAvaParteDeduccionAdicional = certificado.TotalDeduccionesEspeciales / 12;
                certificado.TotalDeduccionesEspeciales += certificado.DoceAvaParteDeduccionAdicional;
                certificado.GananciaNetaSujetaImpuesto = certificado.RemuneracionComputable - (certificado.TotalDeducciones + certificado.TotalDeduccionesEspeciales);
                var valortabla = tablaganancias.FirstOrDefault(x => x.Periodo == liquidacion.Periodo && x.Desde < certificado.GananciaNetaSujetaImpuesto && x.Hasta > certificado.GananciaNetaSujetaImpuesto);
                certificado.ImpuestoDeterminado = 0;
                certificado.Alicuota = 0;
                certificado.APagar = 0;
                certificado.AReintegrar = 0;
                if (valortabla != null)
                {
                    certificado.Alicuota = valortabla.Porcentaje;
                    certificado.ImpuestoDeterminado = valortabla.Monto + ((certificado.GananciaNetaSujetaImpuesto - valortabla.Excedente) * (valortabla.Porcentaje / 100));
                }
                certificado.ImpuestoRetenido = certificado.Pagado - certificado.Reintegrado;
                certificado.ImpuestoRetenido += certificado.RetencionesOtrosEmpleos;
                if (certificado.ImpuestoDeterminado > certificado.ImpuestoRetenido)
                {
                    certificado.APagar = certificado.ImpuestoDeterminado - (certificado.ImpuestoRetenido + certificado.PagoACuenta + certificado.PagoACuentaArt8);
                    if (certificado.APagar+periodos.FirstOrDefault().GananciaEA > brutomes * Convert.ToDecimal(.35) && brutomes > 0)
                    {
                        certificado.APagar = (brutomes * Convert.ToDecimal(.35))-periodos.FirstOrDefault().GananciaEA;
                    }
                }
                if ((certificado.ImpuestoRetenido) > certificado.ImpuestoDeterminado && PersonaCarga.Persona.Baja==null)
                {
                    certificado.AReintegrar = Math.Abs(certificado.ImpuestoDeterminado - (certificado.ImpuestoRetenido + certificado.PagoACuenta + certificado.PagoACuentaArt8));
                    if (certificado.AReintegrar > (certificado.ImpuestoRetenido))
                    {
                        certificado.AReintegrar = (certificado.ImpuestoRetenido);
                    }
                    certificado.APagar = certificado.AReintegrar * -1;
                }
                certificado.Persona = PersonaCarga.Persona;
                certificado.LiquidacionPersona = PersonaCarga;
                if (certificado.APagar > 0 || certificado.AReintegrar > 0)
                {
                    LiquidacionesRenglones renglon300 = new LiquidacionesRenglones();
                    renglon300.Liquidacion = liquidacion;
                    renglon300.Persona = PersonaCarga;
                    if (certificado.APagar > 0)
                    {
                        renglon300.Importe = certificado.APagar;
                        renglon300.Concepto = ConceptosTotales.Concepto300;
                        PersonaCarga.DescontadoGanancias = renglon300.Importe;
                        Context.LiquidacionesRenglones.Add(renglon300);
                    }
                    else
                    {
                        renglon300.Importe = certificado.AReintegrar;
                        if (renglon300.Importe > certificado.ImpuestoRetenido)
                        {
                            renglon300.Importe = certificado.ImpuestoRetenido;
                        }
                        renglon300.Concepto = ConceptosTotales.Concepto5300;
                        PersonaCarga.ReintegradoGanancias = renglon300.Importe * -1;
                        Context.LiquidacionesRenglones.Add(renglon300);
                    }
                    certificado.Persona = PersonaCarga.Persona;
                    Context.LiquidacionesPersonas.Update(PersonaCarga);
                }
                if (nuevocertificado == true)
                {
                    Context.CertificacionesGanancias.Add(certificado);
                }
                else
                {
                    Context.CertificacionesGanancias.Update(certificado);
                }

            }
            catch
            {
                    grabaerror(PersonaCarga, "Calcula Ganancias");
            }
         }
        public decimal SeteaTopeDeduccion(CertificacionesGanancias certificado,ConceptosDeducciones concepto,decimal importededuccion,int mes)
        {
            try
            {
                if (concepto.TopeImporte > 0 && importededuccion > concepto.TopeImporte / 12 * mes)
                {
                    importededuccion = concepto.TopeImporte / 12 * mes;
                }
                else if (concepto.TopePorcentajeGananciaNoImponible > 0 && importededuccion > ((certificado.GananciaNoImponible - (certificado.AportesOtrosEmpleos + certificado.ObraSocialOtrosEmpleos)) * (concepto.TopePorcentajeGananciaNoImponible / 100)))
                {
                    if (certificado.GananciaNoImponible > certificado.AportesOtrosEmpleos + certificado.ObraSocialOtrosEmpleos)
                    {
                        importededuccion = (certificado.GananciaNoImponible - (certificado.AportesOtrosEmpleos + certificado.ObraSocialOtrosEmpleos)) * (concepto.TopePorcentajeGananciaNoImponible / 100);
                    }
                    else
                    {
                        if (certificado.GananciaNoImponible < importededuccion)
                        {
                            importededuccion = certificado.GananciaNoImponible * (concepto.TopePorcentajeGananciaNoImponible / 100);
                        }
                    }
                }
                else if (concepto.TopePorcentajeGananciaNoImponibleSinAportes > 0 && importededuccion > ((certificado.GananciaNoImponible) * (concepto.TopePorcentajeGananciaNoImponibleSinAportes / 100)))
                {
                    importededuccion = (certificado.GananciaNoImponible) * (concepto.TopePorcentajeGananciaNoImponibleSinAportes / 100);
                }
                else if (concepto.TopePorcentajeGananciaNetaAcumulada > 0)
                {
                    decimal deducciones = certificado.Aportes + certificado.ObraSocial + certificado.Sindicato + certificado.Intereses + certificado.Alquileres + certificado.GastosEducacion + certificado.Seguros + certificado.GastosSepelio + certificado.ServicioDomestico + certificado.OtrasDeducciones + certificado.SegurosMixtos + certificado.SegurosRetiroPrivado + certificado.Indumentaria + certificado.AportesOtrosEmpleos + certificado.ObraSocialOtrosEmpleos + certificado.SindicatoOtrosEmpleos;
                    decimal topededuccion = (certificado.RemuneracionComputable - deducciones) * (concepto.TopePorcentajeGananciaNetaAcumulada / 100);
                    if (topededuccion < importededuccion && topededuccion > 0)
                    {
                        importededuccion = topededuccion;
                    }
                }
            }
            catch
            {

            }
            return importededuccion;
        }
        public void CalculaSituacionEspecial(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ValoresLiquidacionDTO valores, ConceptosHaberesDTO ConceptosTotales, List<PersonasConceptos> conceptospersona, LiquidacionesMensuales liquidacionanterior,string error)
        {
            try
            {
                if (persona.Persona.TipoSituacionEspecial.NoLiquida == true)
                {
                    while(Renglones.Count()>0)
                    {
                        Renglones.Remove(Renglones.FirstOrDefault());
                    }
                    valores.Descuentos = 0;
                    valores.Neto = 0;
                    valores.Bruto = 0;
                    valores.NoRemunerativos = 0;
                    valores.Remunerativos = 0;
                    valores.AsignacionBasica = 0;
                    valores.BrutoSindicato = 0;
                    valores.Haber = 0;
                    valores.RemunerativoOS = 0;
                    return;
                }
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                renglon.Concepto = ConceptosTotales.Concepto90;
                var importe1 = Renglones.Where(x => x.Concepto.Codigo != 1 && x.Concepto.Codigo != 34 && x.Concepto.Codigo != 10 && x.Concepto.Codigo != 31 && x.Concepto.Codigo != 42 && x.Concepto.Codigo != 43 && x.Concepto.Codigo != 44 && x.Concepto.Codigo != 71).Sum(x => x.Importe) * (persona.Persona.TipoSituacionEspecial.PorcentajeSuplementos / 100);
                var importe2 = (Renglones.Where(x => x.Concepto.Codigo == 34 || x.Concepto.Codigo == 31 || x.Concepto.Codigo == 42 || x.Concepto.Codigo == 43 || x.Concepto.Codigo == 44).Sum(x => x.Importe) * (persona.Persona.TipoSituacionEspecial.Porcentaje / 100));
                var importe3 = (Renglones.Where(x => x.Concepto.Codigo == 1 || x.Concepto.Codigo == 10).Sum(x => x.Importe) * (persona.Persona.TipoSituacionEspecial.PorcentajeHaber / 100));
                if (importe1 + importe2 +importe3 != 0 && persona.Persona.TipoSituacionEspecial.PorcentajeSuplementos > 0)
                {
                    renglon.Importe = importe1 + importe2+importe3;
                    valores.Descuentos = valores.Descuentos + renglon.Importe;
                    valores.Neto = valores.Neto - renglon.Importe;
                    valores.Bruto = valores.Bruto - renglon.Importe;
                    Renglones.Add(renglon);
                }
            }
            catch
            {
                error = "Calcula Situacion Especial";
            }
        }
        public void CargaContribucionesPatronalesMilitares(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ValoresLiquidacionDTO valores, ConceptosHaberesDTO ConceptosTotales,string error)
        {
            try
            {
                decimal seguro = ConceptosTotales.Concepto10004.SumaFija;
                if (valores.Bruto <= 0)
                {
                    seguro = 0;
                }
                var Brutoos=valores.Bruto-Renglones.Where(x=>x.Concepto.Codigo==34 || x.Concepto.Codigo==40 || x.Concepto.Codigo==102 || x.Concepto.Codigo==219 || x.Concepto.Codigo==742).Sum(x => x.Importe);
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                LiquidacionesRenglones renglonb = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglonb.Liquidacion = liquidacion;
                renglon.Persona = persona;
                renglonb.Persona = persona;
                renglon.Concepto = ConceptosTotales.Concepto10001;
                renglonb.Concepto = ConceptosTotales.Concepto10012;
                renglon.Importe = Brutoos * Convert.ToDecimal(0.08);
                renglonb.Importe = Brutoos * Convert.ToDecimal(0.02);
                renglon.ClasificadorGastos = ConceptosTotales.Concepto10001.ClasificadorGastos;
                renglonb.ClasificadorGastos = ConceptosTotales.Concepto10012.ClasificadorGastos;
                Renglones.Add(renglon);
                Renglones.Add(renglonb);
                LiquidacionesRenglones renglon2 = new LiquidacionesRenglones();
                renglon2.Liquidacion = liquidacion;
                renglon2.Persona = persona;
                renglon2.Concepto = ConceptosTotales.Concepto10002;
                decimal coeficienteiaf = 16;
                if (persona.Categoria.Oficial == true || persona.Categoria.Cadete == true)
                {
                    coeficienteiaf = 36;
                }
                else if (persona.Categoria.Soldado==true)
                {
                    coeficienteiaf = 16;
                }
                else
                {
                    coeficienteiaf = 27;
                }
                renglon2.Importe = valores.Remunerativos * (coeficienteiaf / 100);
                renglon2.ClasificadorGastos = ConceptosTotales.Concepto10002.ClasificadorGastos;
                Renglones.Add(renglon2);
                LiquidacionesRenglones renglon3 = new LiquidacionesRenglones();
                renglon3.Liquidacion = liquidacion;
                renglon3.Persona = persona;
                renglon3.Concepto = ConceptosTotales.Concepto10010;
                renglon3.Importe = valores.Bruto;
                renglon3.ClasificadorGastos = ConceptosTotales.Concepto10010.ClasificadorGastos;
                Renglones.Add(renglon3);
                if (seguro > 0)
                {
                    LiquidacionesRenglones renglon4 = new LiquidacionesRenglones();
                    renglon4.Liquidacion = liquidacion;
                    renglon4.Persona = persona;
                    renglon4.Concepto = ConceptosTotales.Concepto10004;
                    renglon4.Importe = seguro;
                    renglon4.ClasificadorGastos = ConceptosTotales.Concepto10004.ClasificadorGastos;
                    Renglones.Add(renglon4);
                }
            }
            catch
            {
                error = "Carga Contribuciones Patronales Militares";
            }
        }
        public void CargaContribucionesPatronalesCiviles(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ValoresLiquidacionDTO valores, ConceptosHaberesDTO ConceptosTotales,string error)
        {
            try
            {
                var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.DNI == persona.Persona.DNI).OrderBy(x => x.Persona.NOU);
                decimal seguro = ConceptosTotales.Concepto10004.SumaFija;
                decimal artfija = ConceptosTotales.Concepto10003.SumaFija;
                double artvariable = 1;
                if (personas.Count() > 1)
                {
                    if (persona.Persona.NOU != personas.FirstOrDefault().Persona.NOU)
                    {
                        seguro = 0;
                        artfija = 0;
                    }
                }
                if (Renglones.Count(x => x.Concepto.RemunerativoCivil == true || x.Concepto.RemunerativoDocente == true) == 0 && liquidacion.Tipo.Principal == false)
                {
                    seguro = 0;
                    artfija = 0;
                    artvariable = 0;
                }
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                renglon.Concepto = ConceptosTotales.Concepto10001;
                if (liquidacion.Tipo.SAC == true)
                {
                    renglon.ClasificadorGastos = ConceptosTotales.Concepto10010.ClasificadorGastosSAC;
                }
                else
                {
                    if (persona.Persona.Escalafon == 20)
                    {
                        renglon.ClasificadorGastos = ConceptosTotales.Concepto10010.ClasificadorGastosTemporario;
                    }
                    else
                    {
                        if (persona.Persona.Escalafon == 19)
                        {
                            renglon.ClasificadorGastos = ConceptosTotales.Concepto10010.ClasificadorGastosContratado;
                        }
                        else
                        {
                            renglon.ClasificadorGastos = ConceptosTotales.Concepto10010.ClasificadorGastos;
                        }
                    }
                }
                var Brutoos = valores.Bruto - Renglones.Where(x => x.Concepto.Codigo == 34 || x.Concepto.Codigo == 40 || x.Concepto.Codigo == 102 || x.Concepto.Codigo == 219 || x.Concepto.Codigo == 742).Sum(x => x.Importe);
                renglon.Importe = Brutoos * Convert.ToDecimal(0.08);
                Renglones.Add(renglon);
                LiquidacionesRenglones renglon2 = new LiquidacionesRenglones();
                renglon2.Liquidacion = liquidacion; 
                renglon2.Persona = persona;
                renglon2.Concepto = ConceptosTotales.Concepto10003;
                renglon2.Importe = Convert.ToDecimal(Convert.ToDouble(valores.Bruto) * Convert.ToDouble(ConceptosTotales.Concepto10003.PorcentajeFijo / 100 * artvariable) + Convert.ToDouble(artfija));
                if (liquidacion.Tipo.SAC == true)
                {
                    renglon2.ClasificadorGastos = ConceptosTotales.Concepto10003.ClasificadorGastosSAC;
                }
                else
                {
                    if (persona.Persona.Escalafon == 20)
                    {
                        renglon2.ClasificadorGastos = ConceptosTotales.Concepto10003.ClasificadorGastosTemporario;
                    }
                    else
                    {
                        if (persona.Persona.Escalafon == 19)
                        {
                            renglon2.ClasificadorGastos = ConceptosTotales.Concepto10003.ClasificadorGastosContratado;
                        }
                        else
                        {
                            renglon2.ClasificadorGastos = ConceptosTotales.Concepto10003.ClasificadorGastos;
                        }
                    }
                }
                Renglones.Add(renglon2);
                if (seguro > 0)
                {
                    LiquidacionesRenglones renglon4 = new LiquidacionesRenglones();
                    renglon4.Liquidacion = liquidacion;
                    renglon4.Persona = persona;
                    renglon4.Concepto = ConceptosTotales.Concepto10004;
                    renglon4.Importe = seguro;
                    if (liquidacion.Tipo.SAC == true)
                    {
                        renglon4.ClasificadorGastos = ConceptosTotales.Concepto10004.ClasificadorGastosSAC;
                    }
                    else
                    {
                        if (persona.Persona.Escalafon == 20)
                        {
                            renglon4.ClasificadorGastos = ConceptosTotales.Concepto10004.ClasificadorGastosTemporario;
                        }
                        else
                        {
                            if (persona.Persona.Escalafon == 19)
                            {
                                renglon4.ClasificadorGastos = ConceptosTotales.Concepto10004.ClasificadorGastosContratado;
                            }
                            else
                            {
                                renglon4.ClasificadorGastos = ConceptosTotales.Concepto10004.ClasificadorGastos;
                            }
                        }
                    }
                    Renglones.Add(renglon4);
                }
                LiquidacionesRenglones renglon5 = new LiquidacionesRenglones();
                renglon5.Liquidacion = liquidacion;
                renglon5.Persona = persona;
                renglon5.Concepto = ConceptosTotales.Concepto10005;
                renglon5.Importe = Convert.ToDecimal(Renglones.Where(x => x.Concepto.RemunerativoCivil == true || x.Concepto.RemunerativoClero == true || x.Concepto.RemunerativoDocente == true).Sum(x => x.Importe*(x.Concepto.Signo==1?1:-1))) * Convert.ToDecimal(ConceptosTotales.Concepto10005.PorcentajeFijo / 100);
                if (liquidacion.Tipo.SAC == true)
                {
                    renglon5.ClasificadorGastos = ConceptosTotales.Concepto10005.ClasificadorGastosSAC;
                }
                else
                {
                    if (persona.Persona.Escalafon == 20)
                    {
                        renglon5.ClasificadorGastos = ConceptosTotales.Concepto10005.ClasificadorGastosTemporario;
                    }
                    else
                    {
                        if (persona.Persona.Escalafon == 19)
                        {
                            renglon5.ClasificadorGastos = ConceptosTotales.Concepto10005.ClasificadorGastosContratado;
                        }
                        else
                        {
                            renglon5.ClasificadorGastos = ConceptosTotales.Concepto10005.ClasificadorGastos;
                        }
                    }
                }
                Renglones.Add(renglon5);
                LiquidacionesRenglones renglon6 = new LiquidacionesRenglones();
                renglon6.Liquidacion = liquidacion;
                renglon6.Persona = persona;
                renglon6.Concepto = ConceptosTotales.Concepto10007;
                renglon6.Importe = Convert.ToDecimal(Convert.ToDouble(valores.Bruto) * Convert.ToDouble(ConceptosTotales.Concepto10007.PorcentajeFijo / 100));
                if (liquidacion.Tipo.SAC == true)
                {
                    renglon6.ClasificadorGastos = ConceptosTotales.Concepto10007.ClasificadorGastosSAC;
                }
                else
                {
                    if (persona.Persona.Escalafon == 20)
                    {
                        renglon6.ClasificadorGastos = ConceptosTotales.Concepto10007.ClasificadorGastosTemporario;
                    }
                    else
                    {
                        if (persona.Persona.Escalafon == 19)
                        {
                            renglon6.ClasificadorGastos = ConceptosTotales.Concepto10007.ClasificadorGastosContratado;
                        }
                        else
                        {
                            renglon6.ClasificadorGastos = ConceptosTotales.Concepto10007.ClasificadorGastos;
                        }
                    }
                }
                Renglones.Add(renglon6);
                LiquidacionesRenglones renglon7 = new LiquidacionesRenglones();
                renglon7.Liquidacion = liquidacion;
                renglon7.Persona = persona;
                renglon7.Concepto = ConceptosTotales.Concepto10008;
                renglon7.Importe = Convert.ToDecimal(Convert.ToDouble(valores.Bruto) * Convert.ToDouble(ConceptosTotales.Concepto10008.PorcentajeFijo / 100));
                if (liquidacion.Tipo.SAC == true)
                {
                    renglon7.ClasificadorGastos = ConceptosTotales.Concepto10008.ClasificadorGastosSAC;
                }
                else
                {
                    if (persona.Persona.Escalafon == 20)
                    {
                        renglon7.ClasificadorGastos = ConceptosTotales.Concepto10008.ClasificadorGastosTemporario;
                    }
                    else
                    {
                        if (persona.Persona.Escalafon == 19)
                        {
                            renglon7.ClasificadorGastos = ConceptosTotales.Concepto10008.ClasificadorGastosContratado;
                        }
                        else
                        {
                            renglon7.ClasificadorGastos = ConceptosTotales.Concepto10008.ClasificadorGastos;
                        }
                    }
                }
                Renglones.Add(renglon7);
                LiquidacionesRenglones renglon8 = new LiquidacionesRenglones();
                renglon8.Liquidacion = liquidacion;
                renglon8.Persona = persona;
                renglon8.Concepto = ConceptosTotales.Concepto10009;
                renglon8.Importe = Convert.ToDecimal(Convert.ToDouble(valores.Bruto) * Convert.ToDouble(ConceptosTotales.Concepto10009.PorcentajeFijo / 100));
                if (liquidacion.Tipo.SAC == true)
                {
                    renglon8.ClasificadorGastos = ConceptosTotales.Concepto10009.ClasificadorGastosSAC;
                }
                else
                {
                    if (persona.Persona.Escalafon == 20)
                    {
                        renglon8.ClasificadorGastos = ConceptosTotales.Concepto10009.ClasificadorGastosTemporario;
                    }
                    else
                    {
                        if (persona.Persona.Escalafon == 19)
                        {
                            renglon8.ClasificadorGastos = ConceptosTotales.Concepto10009.ClasificadorGastosContratado;
                        }
                        else
                        {
                            renglon8.ClasificadorGastos = ConceptosTotales.Concepto10009.ClasificadorGastos;
                        }
                    }
                }
                Renglones.Add(renglon8);
                LiquidacionesRenglones renglon9 = new LiquidacionesRenglones();
                renglon9.Liquidacion = liquidacion;
                renglon9.Persona = persona;
                renglon9.Concepto = ConceptosTotales.Concepto10006;
                renglon9.Importe = Convert.ToDecimal(Convert.ToDouble(valores.Bruto) * Convert.ToDouble(ConceptosTotales.Concepto10006.PorcentajeFijo / 100));
                if (liquidacion.Tipo.SAC == true)
                {
                    renglon9.ClasificadorGastos = ConceptosTotales.Concepto10006.ClasificadorGastosSAC;
                }
                else
                {
                    if (persona.Persona.Escalafon == 20)
                    {
                        renglon9.ClasificadorGastos = ConceptosTotales.Concepto10006.ClasificadorGastosTemporario;
                    }
                    else
                    {
                        if (persona.Persona.Escalafon == 19)
                        {
                            renglon9.ClasificadorGastos = ConceptosTotales.Concepto10006.ClasificadorGastosContratado;
                        }
                        else
                        {
                            renglon9.ClasificadorGastos = ConceptosTotales.Concepto10006.ClasificadorGastos;
                        }
                    }
                }
                Renglones.Add(renglon9);
                LiquidacionesRenglones renglon10 = new LiquidacionesRenglones();
                renglon10.Liquidacion = liquidacion;
                renglon10.Persona = persona;
                renglon10.Concepto = ConceptosTotales.Concepto10011;
                renglon10.Importe = Renglones.Where(x => x.Concepto.Codigo == 505).Sum(x => x.Importe);
                if (liquidacion.Tipo.SAC == true)
                {
                    renglon10.ClasificadorGastos = ConceptosTotales.Concepto10011.ClasificadorGastosSAC;
                }
                else
                {
                    if (persona.Persona.Escalafon == 20)
                    {
                        renglon10.ClasificadorGastos = ConceptosTotales.Concepto10011.ClasificadorGastosTemporario;
                    }
                    else
                    {
                        if (persona.Persona.Escalafon == 19)
                        {
                            renglon10.ClasificadorGastos = ConceptosTotales.Concepto10011.ClasificadorGastosContratado;
                        }
                        else
                        {
                            renglon10.ClasificadorGastos = ConceptosTotales.Concepto10011.ClasificadorGastos;
                        }
                    }
                }
                Renglones.Add(renglon10);
                LiquidacionesRenglones renglon3 = new LiquidacionesRenglones();
                renglon3.Liquidacion = liquidacion;
                renglon3.Persona = persona;
                renglon3.Concepto = ConceptosTotales.Concepto10010;
                renglon3.Importe = valores.Bruto - renglon10.Importe;
                if (liquidacion.Tipo.SAC == true)
                {
                    renglon3.ClasificadorGastos = ConceptosTotales.Concepto10010.ClasificadorGastosSAC;
                }
                else
                {
                    if (persona.Persona.Escalafon == 20)
                    {
                        renglon3.ClasificadorGastos = ConceptosTotales.Concepto10010.ClasificadorGastosTemporario;
                    }
                    else
                    {
                        if (persona.Persona.Escalafon == 19)
                        {
                            renglon3.ClasificadorGastos = ConceptosTotales.Concepto10010.ClasificadorGastosContratado;
                        }
                        else
                        {
                            renglon3.ClasificadorGastos = ConceptosTotales.Concepto10010.ClasificadorGastos;
                        }
                    }
                }
                Renglones.Add(renglon3);
            }
            catch
            {
                error = "Carga Contribuciones Personales Civiles";
            }
        }

        public void CargaDescuentosComplementaria(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ValoresLiquidacionDTO valores, ConceptosHaberesDTO ConceptosTotales, List<PersonasConceptos> conceptospersona,string error)
        {
            try
            {
                var descuentos = Context.DescuentosMensualesRenglones.Where(x => x.Cabecera.Liquidacion.Periodo == persona.Liquidacion.Periodo && x.Prestamo.Persona.Id == persona.Persona.Id && (x.ConceptoDescuento.Codigo == 941 || x.ConceptoDescuento.Codigo == 942 || x.ConceptoDescuento.Codigo == 943 || x.ConceptoDescuento.Codigo ==930)).OrderBy(x => x.ConceptoDescuento.ConceptoHaber.Prioridad);
                foreach (var descuento in descuentos)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = descuento.ConceptoDescuento.ConceptoHaber;
                    if (renglon.Concepto.PorcentajeFijo == 0)
                    {
                        renglon.Importe = descuento.ImporteCuota;
                    }
                    if (renglon.Importe == 0 && renglon.Concepto.PorcentajeFijo > 0)
                    {
                        if (renglon.Concepto.Entidad.Sindicato == true)
                        {
                            renglon.Importe = valores.BrutoSindicato * (Convert.ToDecimal(renglon.Concepto.PorcentajeFijo) / 100);
                        }
                        else
                        {
                            renglon.Importe = valores.Bruto * (Convert.ToDecimal(renglon.Concepto.PorcentajeFijo) / 100);
                        }
                    }
                    if (renglon.Concepto.PorcentajeAsignacionBasica > 0)
                    {
                        renglon.Importe = valores.AsignacionBasica * (Convert.ToDecimal(renglon.Concepto.PorcentajeFijo) / 100);
                    }
                    if (renglon.Concepto.PorcentajeRemunerativo > 0)
                    {
                        renglon.Importe = valores.Remunerativos * (Convert.ToDecimal(renglon.Concepto.PorcentajeRemunerativo) / 100);
                    }
                    if (descuento.ConceptoDescuento.Entidad.PorcentajeDisponible == 0)
                    {
                        valores.Neto = valores.Neto - renglon.Importe;
                        renglon.DescuentoRenglon = descuento;
                        Renglones.Add(renglon);
                        valores.Descuentos = valores.Descuentos + renglon.Importe;
                    }
                }
                //if (Renglones.Count(x => x.Concepto.Codigo == 941 || x.Concepto.Codigo == 942 || x.Concepto.Codigo == 943) == 0 && persona.Categoria.Escalafon.Civil == true)
                //{
                //    decimal bruto = valores.Bruto;
                //    LiquidacionesRenglones renglon4 = new LiquidacionesRenglones();
                //    renglon4.Liquidacion = liquidacion;
                //    renglon4.Persona = persona;
                //    renglon4.Concepto = ConceptosTotales.Concepto944;
                //    renglon4.Importe = Convert.ToDecimal(bruto) * Convert.ToDecimal(0.005 * 0.35);
                //    Renglones.Add(renglon4);
                //    valores.Descuentos = valores.Descuentos + renglon4.Importe;
                //    valores.Neto = valores.Neto - renglon4.Importe;
                //    LiquidacionesRenglones renglon6 = new LiquidacionesRenglones();
                //    renglon6.Liquidacion = liquidacion;
                //    renglon6.Persona = persona;
                //    renglon6.Concepto = ConceptosTotales.Concepto944;
                //    renglon6.Importe = Convert.ToDecimal(bruto) * Convert.ToDecimal(0.005 * 0.65);
                //    Renglones.Add(renglon6);
                //    valores.Descuentos = valores.Descuentos + renglon6.Importe;
                //    valores.Neto = valores.Neto - renglon6.Importe;
                //}
            }
            catch
            {
                error = "Carga Descuentos Complementaria";
            }
        }
        public void CalculaConceptosFijosHaber(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, List<PersonasConceptos> conceptospersona, ValoresLiquidacionDTO valores, IQueryable<EscalasRenglones> EscalasCategorias,string error)
        {
            try
            {
                int ConceptosBaja = conceptospersona.Count(x => x.FechaBaja != null && ((x.Conceptos.Codigo == 10 && x.Conceptos.SubCodigo != "A") || (((x.Conceptos.Codigo == 1 || x.Conceptos.Codigo == 70) && x.Conceptos.SubCodigo == "T")) && ((x.Desde <= liquidacion.FechaPeriodoInicio || x.Desde == null) && (x.Hasta >= liquidacion.FechaPeriodoFinal || x.Hasta == null) && x.Anulaconcepto == false && x.FechaBaja==null)));
                int ConceptosAlta = Renglones.Count(x => x.Concepto.Codigo == 1 && x.Concepto.SubCodigo != "T" || (x.Concepto.Codigo == 10 && x.Concepto.SubCodigo == "A"));
                var escala = EscalasCategorias.FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id);
                var conceptos = conceptospersona.Where(x => x.PorcentajeSaldo == 0 && (x.Conceptos.Exterior == false || x.Conceptos.GIT==true || x.Conceptos.TransitoriosExterior==true) && x.Rechazado == null && x.FechaBaja == null && x.Conceptos.Haber == true && ((x.Desde <= liquidacion.FechaPeriodoInicio || x.Desde == null) && (x.Hasta >= liquidacion.FechaPeriodoInicio || x.Hasta == null)));
                decimal porcentaje = 100;
                if (liquidacion.Tipo.Principal == false && persona.LiquidaHaberesComplementaria == false)
                {
                    conceptos = conceptos.Where(x => x.Liquidacion != null);
                    conceptos = conceptos.Where(x => x.Liquidacion.Id == liquidacion.Id);
                }
                else
                {
                    if (liquidacion.Tipo.SAC==false)
                    {
                        conceptos = conceptos.Where(x =>
                            x.Liquidacion?.Tipo == null ||
                            x.Liquidacion?.Tipo?.SAC == false
                        );
                    }
                    porcentaje = persona.PorcentajeALiquidar;
                    if (persona.Persona.PorcentajeLiquidacion < 100)
                    {
                        porcentaje = persona.Persona.PorcentajeLiquidacion;
                    }
                    else if (persona.Categoria.PorcentajeConceptosHaber > 0)
                    {
                        porcentaje = persona.Categoria.PorcentajeConceptosHaber;
                    }
                }
                if (persona.Categoria.Escalafon.Docente == true)
                {
                    conceptos = conceptos.Where(x => x.Conceptos.Codigo != 72 && x.Conceptos.Codigo != 69 || x.Conceptos.SubCodigo == "T");
                }
                foreach (var concepto in conceptos)
                {
                    bool procesa = true;
                    var evento = Context.PersonasEventos.FirstOrDefault(x => x.ConceptoNuevo.Id == concepto.Id);
                    if (evento != null)
                    {
                        if (evento.Aprobado == null || evento.Rechazado != null || evento.FechaBaja != null)
                        {
                            procesa = false;
                        }
                    }
                    if (liquidacion.Tipo.Principal == true)
                    {
                        if (((ConceptosBaja > 0 && ConceptosAlta == 0) || persona.Persona.BajaReal < liquidacion.FechaPeriodoInicio) && (concepto.Conceptos.SubCodigo != "T" && concepto.Conceptos.SubCodigo != "A" && concepto.Conceptos.SubCodigo != "J" && concepto.Conceptos.SubCodigo != "B"))
                        {
                            procesa = false;
                        }
                    }
                    if (procesa == true)
                    {
                        LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                        renglon.Liquidacion = liquidacion;
                        renglon.Persona = persona;
                        renglon.Concepto = concepto.Conceptos;
                        renglon.PersonaConceto = concepto;
                        if (liquidacion.Tipo.Principal == true || persona.LiquidaHaberesComplementaria == true)
                        {
                            if (concepto.Conceptos.Codigo == 40 && concepto.Conceptos.SubCodigo != "T")
                            {
                                if (persona.Categoria.CodigoCGE > 2100 && persona.Categoria.CodigoCGE < 2110)
                                {
                                    var escala40 = EscalasCategorias.FirstOrDefault(x => x.Categoria.CodigoCGE == 2109);
                                    renglon.Importe = Convert.ToDecimal(escala40.Haber) * (Context.EscalasConceptos.FirstOrDefault(x => x.Concepto.Codigo == 40 && x.Categoria.Id == persona.Categoria.Id).Porcentaje / 100);
                                }
                                else
                                {
                                    var escala40 = EscalasCategorias.FirstOrDefault(x => x.Categoria.CodigoCGE == 2206);
                                    renglon.Importe = Convert.ToDecimal(escala40.Haber) * (Context.EscalasConceptos.FirstOrDefault(x => x.Concepto.Codigo == 40 && x.Categoria.Id == persona.Categoria.Id).Porcentaje / 100);
                                }
                            }
                            else if (concepto.Conceptos.Codigo == 22 && concepto.Conceptos.SubCodigo != "T")
                            {
                                var escala51 = EscalasCategorias.FirstOrDefault(x => x.Categoria.CodigoCGE == 2101);
                                renglon.Importe = Convert.ToDecimal(escala51.Haber) * (Convert.ToDecimal(concepto.Conceptos.PorcentajeFijo / 100));
                            }
                            else if (concepto.Conceptos.Codigo == 51 && concepto.Conceptos.SubCodigo != "T")
                            {
                                var escala51 = EscalasCategorias.FirstOrDefault(x => x.Categoria.CodigoCGE == 2110);
                                renglon.Importe = Convert.ToDecimal(escala51.Haber) * (Convert.ToDecimal(concepto.Conceptos.PorcentajeFijo / 100));
                            }
                            else if (concepto.Conceptos.Codigo == 52 && concepto.Conceptos.SubCodigo != "T")
                            {
                                var escala51 = EscalasCategorias.FirstOrDefault(x => x.Categoria.CodigoCGE == 2110);
                                renglon.Importe = Convert.ToDecimal(escala51.Haber) * (Convert.ToDecimal(concepto.Conceptos.PorcentajeFijo / 100));
                            }
                            else if (concepto.Conceptos.Codigo == 742 && concepto.Conceptos.SubCodigo != "T")
                            {
                                var escala51 = EscalasCategorias.FirstOrDefault(x => x.Categoria.CodigoCGE == 2101);
                                renglon.Importe = Convert.ToDecimal(escala51.Haber) * (Convert.ToDecimal(concepto.Conceptos.PorcentajeFijo / 100));
                            }
                            else if (concepto.Conceptos.Codigo == 37 && concepto.Conceptos.SubCodigo != "T")
                            {
                                var escala37 = EscalasCategorias.FirstOrDefault(x => x.Categoria.CodigoCGE == 2101).Haber;
                                renglon.Importe = Convert.ToDecimal(Convert.ToDouble(escala37) * concepto.Conceptos.PorcentajeFijo);
                                renglon.Importe = renglon.Importe + (Convert.ToDecimal(Convert.ToDouble(escala37) * concepto.Conceptos.PorcentajeAsignacionBasica) * (persona.CantidadHorasDocente - 1));
                                decimal tope = Convert.ToDecimal(Convert.ToDouble(escala37) * 0.0554);
                                if (renglon.Importe > tope)
                                {
                                    renglon.Importe = tope;
                                }
                            }
                            else if (concepto.Conceptos.PorcentajeFijo > 0)
                            {
                                renglon.Importe = valores.Haber * (Convert.ToDecimal(concepto.Conceptos.PorcentajeFijo / 100));
                            }
                            else if (concepto.Conceptos.PorcentajeAsignacionBasica > 0)
                            {
                                renglon.Importe = valores.AsignacionBasica * (Convert.ToDecimal(concepto.Conceptos.PorcentajeAsignacionBasica / 100));
                            }
                            else if (concepto.Conceptos.SumaFija > 0)
                            {
                                renglon.Importe = concepto.Conceptos.SumaFija;
                            }
                            else
                            {
                                renglon.Importe = concepto.Valor;
                            }
                        }
                        else
                        {
                            renglon.Importe = concepto.Valor;
                        }
                        if (concepto.DesdeOrigen != null && concepto.HastaOrigen != null && concepto.Conceptos.SubCodigo == "T")
                        {
                            int meses = common.DiferenciaEnMeses(Convert.ToDateTime(concepto.DesdeOrigen), Convert.ToDateTime(concepto.HastaOrigen)) + 1;
                            if (meses > 1)
                            {
                                renglon.Importe = renglon.Importe * meses;
                            }
                        }
                        if (concepto.Conceptos.Tope > 0 && renglon.Importe > concepto.Conceptos.Tope)
                        {
                            renglon.Importe = concepto.Conceptos.Tope;
                        }
                        if (renglon.Concepto.NoProporcionalBaja == false)
                        {
                            renglon.Importe = renglon.Importe * (Convert.ToDecimal(porcentaje) / Convert.ToDecimal(100));
                        }
                        if (renglon.Importe != 0)
                        {
                            Renglones.Add(renglon);
                        }
                        decimal importe = renglon.Importe;
                        if (concepto.Conceptos.Signo == 2)
                        {
                            importe = importe * -1;
                        }
                        if (concepto.Conceptos.GIT==true || concepto.Conceptos.TransitoriosExterior==true)
                        {
                            renglon.ImporteMonedaExtranjera = renglon.Importe;
                            renglon.Importe = renglon.Importe*liquidacion.CambioDolar;
                            renglon.Observaciones = "Cotizacion del Dolar: " + liquidacion.CambioDolar.ToString("C2") + " - U$S: " + renglon.ImporteMonedaExtranjera.ToString("F2");
                        }
                        valores.Bruto = valores.Bruto + importe;
                        valores.Neto = valores.Neto + importe;
                        if (concepto.Conceptos.Remunerativo == true)
                        {
                            valores.Remunerativos = valores.Remunerativos + importe;
                        }
                        else if (concepto.Conceptos.RemunerativoClero == true && persona.Categoria.Clero == true)
                        {
                            valores.Remunerativos = valores.Remunerativos + importe;
                        }
                        if (concepto.Conceptos.RemunerativoSindicatos == true)
                        {
                            valores.BrutoSindicato = valores.BrutoSindicato + importe;
                        }
                        if ((concepto.Conceptos.RemunerativoOSCivil == true && persona.Categoria.Escalafon.Civil == true) || (concepto.Conceptos.RemunerativoOSDocente == true && persona.Categoria.Escalafon.Docente == true) || (concepto.Conceptos.RemunerativoOSMilitar == true && persona.Categoria.Escalafon.Militar == true) || (concepto.Conceptos.RemunerativoOSClero == true && persona.Categoria.Clero == true))
                        {
                            valores.RemunerativoOS = valores.RemunerativoOS + importe;
                        }
                    }
                }
            }
            catch
            {
                error = "CalculaConceptosFijosHaber";
            }
        }
        public void AnulaConceptosHaber(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, List<PersonasConceptos> conceptospersona, ValoresLiquidacionDTO valores, IQueryable<EscalasRenglones> EscalasCategorias,string error)
        {
            try
            {
                var conceptos = conceptospersona.Where(x => x.Autorizado != null && x.Anulaconcepto == true && x.Rechazado == null && x.FechaBaja == null && x.Conceptos.Haber == true && ((x.Desde <= liquidacion.FechaPeriodoInicio || x.Desde == null) && (x.Hasta >= liquidacion.FechaPeriodoInicio || x.Hasta == null)));
                foreach (var concepto in conceptos)
                {
                    var conceptosanular = Renglones.Where(x => x.Concepto.Codigo == concepto.Conceptos.Codigo && x.Concepto.SubCodigo.Trim() == concepto.Conceptos.SubCodigo.Trim());
                    foreach (var conceptosanula in conceptosanular)
                    {
                        valores.Bruto = valores.Bruto - conceptosanula.Importe;
                        valores.Neto = valores.Neto - conceptosanula.Importe;
                    }
                    Renglones.RemoveAll(x => x.Concepto.Codigo == concepto.Conceptos.Codigo && x.Concepto.SubCodigo.Trim() == concepto.Conceptos.SubCodigo.Trim());
                }
                if (persona.Categoria.Clero == false)
                {
                    valores.RemunerativoOS = 0;
                    valores.Remunerativos = 0;
                    valores.BrutoSindicato = 0;
                    foreach (var renglon in Renglones)
                    {
                        decimal importe = renglon.Importe;
                        if (renglon.Concepto.Signo == 2)
                        {
                            importe = importe * -1;
                        }
                        if (renglon.Concepto.Remunerativo == true)
                        {
                            valores.Remunerativos = valores.Remunerativos + importe;
                            valores.BrutoSindicato = valores.BrutoSindicato + importe;
                        }
                        if (renglon.Concepto.RemunerativoOSCivil==true || renglon.Concepto.RemunerativoOSClero==true || renglon.Concepto.RemunerativoOSDocente==true || renglon.Concepto.RemunerativoOSMilitar==true)
                        {
                            valores.RemunerativoOS = valores.RemunerativoOS + importe;
                        }
                    }
                }
                if (persona.Categoria.Escalafon.Docente == true)
                {
                    valores.RemunerativoOS = 0;
                    valores.Remunerativos = 0;
                    valores.BrutoSindicato = 0;
                    foreach (var renglon in Renglones)
                    {
                        if (renglon.Concepto.RemunerativoDocente == true)
                        {
                            decimal importe = renglon.Importe;
                            if (renglon.Concepto.Signo == 2)
                            {
                                importe = importe * -1;
                            }
                            valores.RemunerativoOS = valores.RemunerativoOS + importe;
                            valores.Remunerativos = valores.Remunerativos + importe;
                            valores.BrutoSindicato = valores.BrutoSindicato + importe;
                        }
                    }
                }
                if (persona.Categoria.Escalafon.Civil == true)
                {
                    valores.RemunerativoOS = 0;
                    valores.Remunerativos = 0;
                    valores.BrutoSindicato = 0;
                    foreach (var renglon in Renglones)
                    {
                        decimal importe = renglon.Importe;
                        if (renglon.Concepto.Signo == 2)
                        {
                            importe = importe * -1;
                        }
                        if (renglon.Concepto.RemunerativoCivil == true)
                        {
                            valores.Remunerativos = valores.Remunerativos + importe;
                            valores.BrutoSindicato = valores.BrutoSindicato + importe;
                        }
                        if (renglon.Concepto.RemunerativoOSCivil == true || renglon.Concepto.RemunerativoOSClero == true || renglon.Concepto.RemunerativoOSDocente == true || renglon.Concepto.RemunerativoOSMilitar == true)
                        {
                            valores.RemunerativoOS = valores.RemunerativoOS + importe;
                        }
                    }
                }
            }
            catch
            {
                error = "AnulaConceptosHaber";
            }
        }
        public void AnulaConceptosDescuento(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, List<PersonasConceptos> conceptospersona, ValoresLiquidacionDTO valores, IQueryable<EscalasRenglones> EscalasCategorias,string error)
        {
            try
            {
                var conceptos = conceptospersona.Where(x => x.Autorizado != null && x.Anulaconcepto == true && x.Rechazado == null && x.FechaBaja == null && x.Conceptos.Debe == true && ((x.Desde <= liquidacion.FechaPeriodoInicio || x.Desde == null) && (x.Hasta >= liquidacion.FechaPeriodoInicio || x.Hasta == null)));
                foreach (var concepto in conceptos)
                {
                    var conceptosanula = Renglones.FirstOrDefault(x => x.Concepto.Id == concepto.Conceptos.Id);
                    if (conceptosanula != null)
                    {
                        Renglones.Remove(conceptosanula);
                    }
                }
            }
            catch
            {
                error = "AnulaConceptosDescuento";
            }
        }
        public void CalculaConceptosFijosDescuento(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, List<PersonasConceptos> conceptospersona, ValoresLiquidacionDTO valores, IQueryable<EscalasRenglones> EscalasCategorias,LiquidacionesMensuales liquidacionanterior, ConceptosHaberesDTO ConceptosTotales,string error)
        {
            try
            {
                var escala = EscalasCategorias.FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id);
                var conceptos = conceptospersona.OrderBy(x => x.Conceptos.Signo).Where(x => x.Rechazado == null && x.FechaBaja == null && x.Conceptos.Debe == true && ((x.Desde <= liquidacion.FechaPeriodoInicio || x.Desde == null) && (x.Hasta >= liquidacion.FechaPeriodoFinal || x.Hasta == null) && x.Anulaconcepto == false));
                if (liquidacion.Tipo.Principal == false)
                {
                    conceptos = conceptos.Where(x => x.Liquidacion != null);
                    conceptos = conceptos.Where(x => x.Liquidacion.Id == liquidacion.Id);
                }
                else
                {
                    conceptos = conceptos.Where(x => ((x.Conceptos.Codigo != 81 && x.Conceptos.Codigo != 82 && x.Conceptos.Codigo != 83) || x.Conceptos.SubCodigo == "T") );
                }
                foreach (var concepto in conceptos)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = concepto.Conceptos;
                    if (concepto.Conceptos.Codigo == 921 || concepto.Conceptos.Codigo == 922 || (liquidacion.Tipo.Principal == false && persona.LiquidaHaberesComplementaria == false))
                    {
                        renglon.Importe = concepto.Valor;
                    }
                    else if (concepto.Conceptos.Codigo == 1079)
                    {
                        renglon.Importe = valores.Bruto * Convert.ToDecimal(concepto.Conceptos.PorcentajeFijo / 100);
                    }
                    else if (concepto.Conceptos.PorcentajeFijo > 0)
                    {
                        renglon.Importe = Convert.ToDecimal(escala.Haber) * Convert.ToDecimal(liquidacion.UnidadRetributivaCivil) * (Convert.ToDecimal(concepto.Conceptos.PorcentajeFijo / 100));
                    }
                    else if (concepto.Conceptos.PorcentajeAsignacionBasica > 0)
                    {
                        renglon.Importe = valores.AsignacionBasica * (Convert.ToDecimal(concepto.Conceptos.PorcentajeAsignacionBasica / 100));
                    }
                    else if (concepto.Conceptos.Codigo == 81 && concepto.Conceptos.SubCodigo.Trim() == "")
                    {
                        renglon.Importe = Renglones.Where(x => x.Concepto.SubCodigo != "T" && (x.Concepto.Codigo == 1 || x.Concepto.Codigo == 19 || x.Concepto.Codigo == 10 || x.Concepto.Codigo == 32 || x.Concepto.Codigo == 36 || x.Concepto.Codigo == 42 || x.Concepto.Codigo == 43 || x.Concepto.Codigo == 44 || x.Concepto.Codigo == 49)).Sum(x => x.Importe) * Convert.ToDecimal(0.13);
                        valores.DescuentosLey = valores.DescuentosLey + renglon.Importe;
                    }
                    else if (concepto.Conceptos.Codigo == 82 && concepto.Conceptos.SubCodigo.Trim() == "")
                    {
                        renglon.Importe = Renglones.Where(x => x.Concepto.SubCodigo != "T" && (x.Concepto.Codigo == 1 || x.Concepto.Codigo == 19 || x.Concepto.Codigo == 10 || x.Concepto.Codigo == 32 || x.Concepto.Codigo == 36 || x.Concepto.Codigo == 42 || x.Concepto.Codigo == 43 || x.Concepto.Codigo == 44 || x.Concepto.Codigo == 49)).Sum(x => x.Importe) * Convert.ToDecimal(0.5);
                        valores.DescuentosLey = valores.DescuentosLey + renglon.Importe;
                    }
                    else if (concepto.Conceptos.Codigo == 83 && concepto.Conceptos.SubCodigo.Trim() == "")
                    {
                        var anterior = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == liquidacionanterior.Id && x.Persona.Persona.Id == persona.Persona.Id && x.Concepto.SubCodigo != "T" && (x.Concepto.Codigo == 1 || x.Concepto.Codigo == 42 || x.Concepto.Codigo == 44)).Sum(x => x.Importe);
                        var actual = Renglones.Where(x => x.Concepto.SubCodigo != "T" && (x.Concepto.Codigo == 1 || x.Concepto.Codigo == 19 || x.Concepto.Codigo == 10 || x.Concepto.Codigo == 32 || x.Concepto.Codigo == 36 || x.Concepto.Codigo == 42 || x.Concepto.Codigo == 43 || x.Concepto.Codigo == 44 || x.Concepto.Codigo == 49)).Sum(x => x.Importe);
                        renglon.Importe = actual - anterior;
                        if (renglon.Importe < 0)
                        {
                            renglon.Importe = 0;
                            valores.DescuentosLey = valores.DescuentosLey + renglon.Importe;
                        }
                    }
                    else
                    {
                        renglon.Importe = concepto.Valor;
                    }
                    decimal importe = renglon.Importe;
                    if (concepto.Conceptos.Signo == 1)
                    {
                        importe = importe * -1;
                    }
                    if ((valores.Neto + renglon.Importe > liquidacion.Escala.ValorSMVM || liquidacion.Tipo.Principal == false || (liquidacion.Tipo.Principal == false && persona.LiquidaDescuentosDeLey == false) || concepto.Conceptos.Codigo == 921 || concepto.Conceptos.Codigo == 922 || concepto.Conceptos.Codigo == 923) && renglon.Importe != 0)
                    {
                        if ((renglon.Importe > valores.Neto && renglon.Concepto.Signo == 2 && renglon.Concepto.Codigo!=300))
                        {
                            renglon.Importe = valores.Neto;
                        }
                        if (renglon.Importe != 0)
                        {
                            Renglones.Add(renglon);
                            valores.Descuentos = valores.Descuentos + importe;
                            valores.Neto = valores.Neto - importe;
                        }
                    }
                }
            }
            catch
            {
                error = "CalculaConceptosFijosDescuento";
            }
        }
        public void CalculaConceptosFijosDescuentoBaja(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, List<PersonasConceptos> conceptospersona, ValoresLiquidacionDTO valores, IQueryable<EscalasRenglones> EscalasCategorias, LiquidacionesMensuales liquidacionanterior, ConceptosHaberesDTO ConceptosTotales,string error)
        {
            try
            {
                var escala = EscalasCategorias.FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id);
                var conceptos = conceptospersona.OrderBy(x => x.Conceptos.Signo).Where(x => x.Conceptos.SubCodigo == "T" && x.Rechazado == null && x.FechaBaja == null && x.Conceptos.Debe == true && ((x.Desde <= liquidacion.FechaPeriodoInicio || x.Desde == null) && (x.Hasta >= liquidacion.FechaPeriodoFinal || x.Hasta == null) && x.Anulaconcepto == false));
                if (liquidacion.Tipo.Principal == false)
                {
                    conceptos = conceptos.Where(x => x.Liquidacion != null);
                    conceptos = conceptos.Where(x => x.Liquidacion.Id == liquidacion.Id);
                }
                else
                {
                    conceptos = conceptos.Where(x => x.Conceptos.Codigo != 81 && x.Conceptos.Codigo != 82 && x.Conceptos.Codigo != 83);
                }
                foreach (var concepto in conceptos)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = concepto.Conceptos;
                    if (concepto.Conceptos.Codigo == 921 || concepto.Conceptos.Codigo == 922 || (liquidacion.Tipo.Principal == false && persona.LiquidaHaberesComplementaria == false))
                    {
                        renglon.Importe = concepto.Valor;
                    }
                    else if (concepto.Conceptos.Codigo == 1079)
                    {
                        renglon.Importe = valores.Bruto * Convert.ToDecimal(concepto.Conceptos.PorcentajeFijo / 100);
                    }
                    else if (concepto.Conceptos.PorcentajeFijo > 0)
                    {
                        renglon.Importe = Convert.ToDecimal(escala.Haber) * Convert.ToDecimal(liquidacion.UnidadRetributivaCivil) * (Convert.ToDecimal(concepto.Conceptos.PorcentajeFijo / 100));
                    }
                    else if (concepto.Conceptos.PorcentajeAsignacionBasica > 0)
                    {
                        renglon.Importe = valores.AsignacionBasica * (Convert.ToDecimal(concepto.Conceptos.PorcentajeAsignacionBasica / 100));
                    }
                    else if (concepto.Conceptos.Codigo == 81 && concepto.Conceptos.SubCodigo.Trim() == "")
                    {
                        renglon.Importe = Renglones.Where(x => x.Concepto.SubCodigo != "T" && (x.Concepto.Codigo == 1 || x.Concepto.Codigo == 19 || x.Concepto.Codigo == 10 || x.Concepto.Codigo == 32 || x.Concepto.Codigo == 36 || x.Concepto.Codigo == 42 || x.Concepto.Codigo == 43 || x.Concepto.Codigo == 44 || x.Concepto.Codigo == 49)).Sum(x => x.Importe) * Convert.ToDecimal(0.5);
                        valores.DescuentosLey = valores.DescuentosLey + renglon.Importe;
                    }
                    else if (concepto.Conceptos.Codigo == 82 && concepto.Conceptos.SubCodigo.Trim() == "")
                    {
                        renglon.Importe = Renglones.Where(x => x.Concepto.SubCodigo != "T" && (x.Concepto.Codigo == 1 || x.Concepto.Codigo == 19 || x.Concepto.Codigo == 10 || x.Concepto.Codigo == 32 || x.Concepto.Codigo == 36 || x.Concepto.Codigo == 42 || x.Concepto.Codigo == 43 || x.Concepto.Codigo == 44 || x.Concepto.Codigo == 49)).Sum(x => x.Importe) * Convert.ToDecimal(0.5);
                        valores.DescuentosLey = valores.DescuentosLey + renglon.Importe;
                    }
                    else if (concepto.Conceptos.Codigo == 83 && concepto.Conceptos.SubCodigo.Trim() == "")
                    {
                        var anterior = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == liquidacionanterior.Id && x.Persona.Persona.Id == persona.Persona.Id && x.Concepto.SubCodigo != "T" && (x.Concepto.Codigo == 1 || x.Concepto.Codigo == 42 || x.Concepto.Codigo == 44)).Sum(x => x.Importe);
                        var actual = Renglones.Where(x => x.Concepto.SubCodigo != "T" && (x.Concepto.Codigo == 1 || x.Concepto.Codigo == 19 || x.Concepto.Codigo == 10 || x.Concepto.Codigo == 32 || x.Concepto.Codigo == 36 || x.Concepto.Codigo == 42 || x.Concepto.Codigo == 43 || x.Concepto.Codigo == 44 || x.Concepto.Codigo == 49)).Sum(x => x.Importe);
                        renglon.Importe = actual - anterior;
                        if (renglon.Importe < 0)
                        {
                            renglon.Importe = 0;
                            valores.DescuentosLey = valores.DescuentosLey + renglon.Importe;
                        }
                    }
                    else
                    {
                        renglon.Importe = concepto.Valor;
                    }
                    decimal importe = renglon.Importe;
                    if (concepto.Conceptos.Signo == 1)
                    {
                        importe = importe * -1;
                    }
                    if (persona.Persona.Baja != null || ((valores.Neto + renglon.Importe > liquidacion.Escala.ValorSMVM || liquidacion.Tipo.Principal == false || (liquidacion.Tipo.Principal == false && persona.LiquidaDescuentosDeLey == false) || concepto.Conceptos.Codigo == 921 || concepto.Conceptos.Codigo == 922 || concepto.Conceptos.Codigo == 923) && renglon.Importe != 0))
                    {
                        if ((renglon.Importe > valores.Neto && renglon.Concepto.Signo == 2))
                        {
                            renglon.Importe = valores.Neto;
                        }
                        if (renglon.Importe != 0)
                        {
                            Renglones.Add(renglon);
                            valores.Descuentos = valores.Descuentos + importe;
                            valores.Neto = valores.Neto - importe;
                        }
                    }
                }
            }
            catch
            {
                error = "CalculaConceptosFijosDescuentoBaja";
            }
        }
        public void CalculaConceptosAscensos(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, List<PersonasConceptos> conceptospersona, ValoresLiquidacionDTO valores, IQueryable<EscalasRenglones> EscalasCategorias, LiquidacionesMensuales liquidacionanterior, ConceptosHaberesDTO ConceptosTotales,string error)
        {
            try
            {
                var escala = EscalasCategorias.FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id);
                var conceptos = conceptospersona.OrderBy(x => x.Conceptos.Signo).Where(x => x.Rechazado == null && x.FechaBaja == null && x.Conceptos.Debe == true && ((x.Desde <= liquidacion.FechaPeriodoInicio || x.Desde == null) && (x.Hasta >= liquidacion.FechaPeriodoFinal || x.Hasta == null) && x.Anulaconcepto == false));
                conceptos = conceptos.Where(x => x.Conceptos.Codigo == 81 || x.Conceptos.Codigo == 82 || x.Conceptos.Codigo == 83);
                foreach (var concepto in conceptos)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = concepto.Conceptos;
                    if (concepto.Conceptos.Codigo == 81 && concepto.Conceptos.SubCodigo.Trim() == "")
                    {
                        renglon.Importe = Renglones.Where(x => x.Concepto.SubCodigo != "T" && (x.Concepto.Codigo == 1 || x.Concepto.Codigo == 19 || x.Concepto.Codigo == 10 || x.Concepto.Codigo == 32 || x.Concepto.Codigo == 36 || x.Concepto.Codigo == 42 || x.Concepto.Codigo == 43 || x.Concepto.Codigo == 44 || x.Concepto.Codigo == 49)).Sum(x => x.Importe) * Convert.ToDecimal(0.13);
                        valores.DescuentosLey = valores.DescuentosLey + renglon.Importe;
                    }
                    else if (concepto.Conceptos.Codigo == 82 && concepto.Conceptos.SubCodigo.Trim() == "")
                    {
                        renglon.Importe = Renglones.Where(x => x.Concepto.SubCodigo != "T" && (x.Concepto.Codigo == 1 || x.Concepto.Codigo == 19 || x.Concepto.Codigo == 10 || x.Concepto.Codigo == 32 || x.Concepto.Codigo == 36 || x.Concepto.Codigo == 42 || x.Concepto.Codigo == 43 || x.Concepto.Codigo == 44 || x.Concepto.Codigo == 49)).Sum(x => x.Importe) * Convert.ToDecimal(0.5);
                        valores.DescuentosLey = valores.DescuentosLey + renglon.Importe;
                    }
                    else if (concepto.Conceptos.Codigo == 83 && concepto.Conceptos.SubCodigo.Trim() == "")
                    {
                        var anterior = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Id == liquidacionanterior.Id && x.Persona.Persona.Id == persona.Persona.Id && x.Concepto.SubCodigo != "T" && (x.Concepto.Codigo == 1 || x.Concepto.Codigo == 42 || x.Concepto.Codigo == 44)).Sum(x => x.Importe);
                        var actual = Renglones.Where(x => x.Concepto.SubCodigo != "T" && (x.Concepto.Codigo == 1 || x.Concepto.Codigo == 19 || x.Concepto.Codigo == 10 || x.Concepto.Codigo == 32 || x.Concepto.Codigo == 36 || x.Concepto.Codigo == 42 || x.Concepto.Codigo == 43 || x.Concepto.Codigo == 44 || x.Concepto.Codigo == 49)).Sum(x => x.Importe);
                        renglon.Importe = actual - anterior;
                        if (renglon.Importe < 0)
                        {
                            renglon.Importe = 0;
                        }
                        valores.DescuentosLey = valores.DescuentosLey + renglon.Importe;
                    }
                    else
                    {
                        renglon.Importe = 0;
                    }
                    decimal importe = renglon.Importe;
                    if ((valores.Neto + renglon.Importe > liquidacion.Escala.ValorSMVM || liquidacion.Tipo.Principal == true || (liquidacion.Tipo.Principal == false && persona.LiquidaDescuentosDeLey == false) || concepto.Conceptos.Codigo == 921 || concepto.Conceptos.Codigo == 922 || concepto.Conceptos.Codigo == 923) && renglon.Importe != 0)
                    {
                        if ((renglon.Importe > valores.Neto && renglon.Concepto.Signo == 2))
                        {
                            renglon.Importe = valores.Neto;
                        }
                        if (renglon.Importe != 0)
                        {
                            Renglones.Add(renglon);
                            valores.Descuentos = valores.Descuentos + importe;
                            valores.Neto = valores.Neto - importe;
                        }
                    }
                }
            }
            catch
            {
                error = "CalculaConceptosAscensos";
            }
        }
        public void CalculaSeguros(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, List<PersonasConceptos> conceptospersona,IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores,string error)
        {
            try
            {
                var concepto1 = conceptospersona.FirstOrDefault(x => x.Conceptos.Id == 476);
                var concepto2 = conceptospersona.FirstOrDefault(x => x.Conceptos.Id == 314);
                var concepto3 = conceptospersona.FirstOrDefault(x => x.Conceptos.Id == 315);
                if (concepto1 != null || concepto2 != null || concepto3 != null)
                {
                    var edad = (int)((DateTime.Now - persona.Persona.FechaNacimiento).TotalDays / 365.242199);
                    var escala = EscalasCategorias.FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id);
                    decimal porcentaje1 = 100;
                    decimal porcentaje2 = 100;
                    decimal prima1 = Convert.ToDecimal(0.35);
                    decimal prima2 = Convert.ToDecimal(0.5);
                    if (edad <= 55)
                    {
                        prima2 = Convert.ToDecimal(1.74);
                    }
                    else if (edad <= 59)
                    {
                        porcentaje1 = Convert.ToDecimal(62.50);
                        porcentaje2 = 50;
                        prima2 = Convert.ToDecimal(2.45);
                    }
                    else if (edad <= 64)
                    {
                        porcentaje1 = Convert.ToDecimal(62.50);
                        porcentaje2 = 50;
                        prima2 = Convert.ToDecimal(2.45);
                    }
                    else if (edad <= 69)
                    {
                        porcentaje1 = Convert.ToDecimal(23.49);
                        porcentaje2 = 50;
                        prima2 = Convert.ToDecimal(2.45);
                    }
                    else if (edad <= 79)
                    {
                        porcentaje1 = Convert.ToDecimal(15.62);
                        porcentaje2 = 50;
                        prima2 = Convert.ToDecimal(2.45);
                    }
                    if (concepto1 != null)
                    {
                        LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                        renglon.Liquidacion = liquidacion;
                        renglon.Persona = persona;
                        renglon.Concepto = concepto1.Conceptos;
                        renglon.Importe = escala.Poliza932 * porcentaje1 / 100 / 1000 * prima1;
                        Renglones.Add(renglon);
                        valores.Descuentos = valores.Descuentos + renglon.Importe;
                        valores.Neto = valores.Neto - renglon.Importe;
                    }
                    if (concepto2 != null)
                    {
                        LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                        renglon.Liquidacion = liquidacion;
                        renglon.Persona = persona;
                        renglon.Concepto = concepto2.Conceptos;
                        renglon.Importe = porcentaje1 / 100 / 1000 * prima1;
                        Renglones.Add(renglon);
                        valores.Descuentos = valores.Descuentos + renglon.Importe;
                        valores.Neto = valores.Neto - renglon.Importe;
                    }
                    if (concepto3 != null)
                    {
                        LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                        renglon.Liquidacion = liquidacion;
                        renglon.Persona = persona;
                        renglon.Concepto = concepto3.Conceptos;
                        renglon.Importe = escala.Poliza935 * porcentaje2 / 100 / 1000 * prima2;
                        Renglones.Add(renglon);
                        valores.Descuentos = valores.Descuentos + renglon.Importe;
                        valores.Neto = valores.Neto - renglon.Importe;
                    }
                }
            }
            catch
            {
                error = "CalculaSeguros";
            }
        }
        public void CalculaMilitar001(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores,string error)
        {
            try
            {
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                renglon.Concepto = ConceptosTotales.Concepto01;
                var escala = EscalasCategorias.Select(x => new { CategoriaId = x.Categoria.Id, Haber = x.Haber }).FirstOrDefault(x => x.CategoriaId == persona.Categoria.Id);
                if (escala != null)
                {
                    renglon.Importe = Convert.ToDecimal(escala.Haber) * (persona.PorcentajeALiquidar / 100);
                    if (renglon.Importe != 0)
                    {
                        Renglones.Add(renglon);
                        valores.Haber = valores.Haber + renglon.Importe;
                        valores.Bruto = valores.Bruto + renglon.Importe;
                        valores.Neto = valores.Neto + renglon.Importe;
                        valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                        valores.RemunerativoOS = valores.RemunerativoOS + renglon.Importe;
                        valores.AsignacionBasica = renglon.Importe;
                    }
                    if (persona.Persona.CorrespondeZonaIntegrada == true)
                    {
                        LiquidacionesRenglones renglon2 = new LiquidacionesRenglones();
                        renglon2.Liquidacion = liquidacion;
                        renglon2.Persona = persona;
                        renglon2.Concepto = ConceptosTotales.Concepto01Z;
                        if (persona.Persona.PorcentajeZonaIntegrada == 0)
                        {
                            renglon2.Importe += renglon.Importe * (persona.Unidad.PorcentajeZonaMilitar / 100);
                        }
                        else
                        {
                            renglon2.Importe += renglon.Importe * (persona.Persona.PorcentajeZonaIntegrada / 100);
                        }
                        Renglones.Add(renglon2);
                        valores.Haber = valores.Haber + renglon2.Importe;
                        valores.Bruto = valores.Bruto + renglon2.Importe;
                        valores.Neto = valores.Neto + renglon2.Importe;
                        valores.Remunerativos = valores.Remunerativos + renglon2.Importe;
                        valores.RemunerativoOS = valores.RemunerativoOS + renglon2.Importe;
                        valores.AsignacionBasica = renglon2.Importe;
                    }
                }
            }
            catch
            {
                error = "CalculaMilitar001";
            }
        }
        public void CalculaMilitar010(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores,decimal maximo,string error)
        {
            try
            {
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                if (persona.Persona.BajaReal != null)
                {
                    var c10T = Context.LiquidacionesRenglones.FirstOrDefault(x => x.Liquidacion.Periodo == liquidacion.Periodo && x.Persona.Persona.Id == persona.Persona.Id && x.Concepto.Codigo == 10 && x.Concepto.SubCodigo == "T");
                    var c5010T = Context.LiquidacionesRenglones.FirstOrDefault(x => x.Liquidacion.Periodo == liquidacion.Periodo && x.Persona.Persona.Id == persona.Persona.Id && x.Concepto.Codigo == 5010 && x.Concepto.SubCodigo == "T");
                    if (c10T != null && c5010T == null)
                    {
                        return;
                    }
                    var c10bajaT = Context.LiquidacionesRenglones.FirstOrDefault(x => x.Liquidacion.FechaPeriodoInicio <= persona.Persona.BajaReal && x.Liquidacion.FechaPeriodoFinal>=persona.Persona.BajaReal && x.Persona.Persona.Id == persona.Persona.Id && x.Concepto.Codigo == 10 && x.Concepto.SubCodigo == "T");
                    if (c10bajaT != null)
                    {
                        return;
                    }
                }
                if (persona.Categoria.Cadete == true || persona.Categoria.Aspirante == true && persona.Categoria.AspiranteCadeteSAC==false)
                {
                    return;
                }
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                renglon.Concepto = ConceptosTotales.Concepto10;
                int dias = 180;
                if (persona.Persona.FechaIngreso > ConceptosTotales.FechaInicial)
                {
                    dias = dias - (common.CantidadDias(ConceptosTotales.FechaInicial, persona.Persona.FechaIngreso) - 1);
                }
                if (persona.Persona.BajaReal < ConceptosTotales.FechaFinal && persona.Persona.BajaReal != null)
                {
                    dias = dias - (ConceptosTotales.FechaFinal.Date - Convert.ToDateTime(persona.Persona.BajaReal).Date).Days;
                }
                if (dias < 0)
                {
                    dias = 0;
                }
                if (dias > 0)
                {
                    renglon.Importe = (maximo / 180) * dias / 2;
                }
                if (renglon.Importe != 0 && (renglon.Persona.Persona.BajaReal >= liquidacion.FechaPeriodoInicio.AddDays(-30) || liquidacion.Tipo.SAC == true))
                {
                    Renglones.Add(renglon);
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                    valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                    valores.RemunerativoOS = valores.RemunerativoOS + renglon.Importe;
                }
            }
            catch
            {
                error = "Concepto 10 Militar";
            }
        }
        public void CalculaMilitar010Baja(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores,string error)
        {
            try
            {
                decimal bruto = valores.Remunerativos;
                if(persona.PorcentajeALiquidar<100 && persona.PorcentajeALiquidar>0)
                {
                    bruto = bruto + ((bruto * (Convert.ToDecimal( 100)-persona.PorcentajeALiquidar)/persona.PorcentajeALiquidar));
                }
                var liquidacionanterior = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).Where(x => x.Tipo.Principal == true && x.Periodo < liquidacion.Periodo).FirstOrDefault();
                int bloqueos = Context.Bloqueos.Count(x => x.Rechazado == null && x.Aprobado != null && x.Liquidacion.Id == liquidacionanterior.Id && x.Persona.Id == persona.Persona.Id && x.FechaBaja == null);
                if (persona.Persona.BajaReal < liquidacion.FechaPeriodoInicio.AddMonths(-1) || (bloqueos == 0 && persona.Persona.BajaReal < liquidacion.FechaPeriodoInicio))
                {
                    Renglones.Clear();
                    valores.Bruto = 0;
                    valores.Neto = 0;
                    valores.Remunerativos = 0;
                    valores.RemunerativoOS = 0;
                }
                if (persona.Categoria.Cadete == true || persona.Categoria.Aspirante == true && persona.Categoria.AspiranteCadeteSAC==false)
                {
                    return;
                }
                if (liquidacion.FechaPeriodoInicio.Month != 6 && liquidacion.FechaPeriodoInicio.Month != 12 || ((liquidacion.FechaPeriodoInicio.Month == 7 || liquidacion.FechaPeriodoInicio.Month != 12) && Convert.ToDateTime(persona.Persona.BajaReal).Day > 1))
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = ConceptosTotales.Concepto10T;
                    DateTime fehainicio = Convert.ToDateTime(Convert.ToDateTime(persona.Persona.BajaReal).Year.ToString() + "-01-01");
                    decimal dias = (Convert.ToDateTime(persona.Persona.BajaReal).Month - 1) * 30 + Convert.ToDateTime(persona.Persona.BajaReal).Day - 1;
                    if (Convert.ToDateTime(persona.Persona.BajaReal).Month > 6)
                    {
                        dias = (Convert.ToDateTime(persona.Persona.BajaReal).Month - 7) * 30 + Convert.ToDateTime(persona.Persona.BajaReal).Day - 1;
                        fehainicio = Convert.ToDateTime(Convert.ToDateTime(persona.Persona.BajaReal).Year.ToString() + "-07-01");
                    }
                    if (persona.Persona.FechaIngreso > fehainicio)
                    {
                        dias = (dias - Convert.ToInt32((persona.Persona.FechaIngreso - fehainicio).TotalDays))+1;
                    }
                    decimal maximo = bruto;
                    var maximocalculo = Context.LiquidacionesPersonas.Where(x=>x.Liquidacion.Periodo>liquidacion.Periodo-6 && x.Liquidacion.Periodo<liquidacion.Periodo).OrderByDescending(x => x.BrutoSAC).Select(x => new { BrutoSAC = x.BrutoSAC, PersonaId = x.Persona.Id, Periodo = x.Liquidacion.Periodo, Tipo = x.Liquidacion.Tipo }).FirstOrDefault(x => x.PersonaId == persona.Persona.Id && x.Periodo >= ConceptosTotales.PeriodoInicial && x.Periodo <= ConceptosTotales.PeriodoFinal && x.Tipo.Principal == true);
                    if (maximocalculo != null)
                    {
                        maximo = maximocalculo.BrutoSAC;
                    }
                    renglon.Importe = dias * (maximo / Convert.ToDecimal(360));
                    if (renglon.Importe > 0 && persona.Persona.BajaReal >= liquidacion.FechaPeriodoInicio.AddMonths(-1))
                    {
                        Renglones.Add(renglon);
                        valores.Bruto += renglon.Importe;
                        valores.Neto += renglon.Importe;
                        valores.Remunerativos += renglon.Importe;
                        valores.RemunerativoOS += renglon.Importe;
                    }
                }
            }
            catch
            {
                error = "CalculaMilitar010Baja";
            }
        }
        public void CalculaCivil010Baja(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores,string error)
        {
            try
            {
                decimal bruto = valores.Bruto;
                if (bruto==0)
                {
                    bruto = Context.LiquidacionesPersonas.Where(x => x.Persona.Id == persona.Persona.Id).OrderByDescending(x => x.Bruto).FirstOrDefault().Bruto;
                }
                var liquidacionanterior = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).Where(x => x.Tipo.Principal == true && x.Periodo < liquidacion.Periodo).FirstOrDefault();
                int bloqueos = Context.Bloqueos.Count(x => x.Liquidacion.Id == liquidacionanterior.Id && x.Persona.Id == persona.Id && x.FechaBaja == null);
                var concepto89 = Renglones.FirstOrDefault(x => x.Concepto.Codigo == 89);
                var concepto70 = Renglones.Where(x => x.Concepto.Codigo == 70).ToList();
                var concepto1J = Renglones.FirstOrDefault(x => x.Concepto.Codigo == 1 && x.Concepto.SubCodigo == "J");
                var concepto96 = Renglones.FirstOrDefault(x => x.Concepto.Codigo == 96);
                var conceptot = Renglones.Where(x => x.Concepto.SubCodigo == "T" && x.Concepto.Codigo != 70 && x.Concepto.Codigo != 89).ToList();
                var concepto10b = Renglones.FirstOrDefault(x => x.Concepto.Codigo == 10 && x.Concepto.SubCodigo == "B");
                var concepto12A = Renglones.FirstOrDefault(x => x.Concepto.Codigo == 12 && x.Concepto.SubCodigo == "A");
                var concepto50A = Renglones.FirstOrDefault(x => x.Concepto.Codigo == 50 && x.Concepto.SubCodigo == "A");
                if (persona.Persona.BajaReal <= liquidacion.FechaPeriodoInicio.AddMonths(-1) || (bloqueos == 0 && persona.Persona.BajaReal <= liquidacion.FechaPeriodoInicio))
                {
                    Renglones.Clear();
                    valores.Bruto = 0;
                    valores.Neto = 0;
                    valores.Remunerativos = 0;
                    valores.RemunerativoOS = 0;
                    valores.BrutoSindicato = 0;
                    if (concepto89 != null)
                    {
                        valores.Bruto = concepto89.Importe;
                        valores.Neto = concepto89.Importe;
                        bruto = bruto - concepto89.Importe;
                        Renglones.Add(concepto89);
                    }
                    if (concepto12A != null)
                    {
                        valores.Bruto = concepto12A.Importe;
                        valores.Neto = concepto12A.Importe;
                        bruto = bruto - concepto12A.Importe;
                        Renglones.Add(concepto12A);
                    }
                    if (concepto50A != null)
                    {
                        valores.Bruto = concepto50A.Importe;
                        valores.Neto = concepto50A.Importe;
                        bruto = bruto - concepto50A.Importe;
                        Renglones.Add(concepto50A);
                    }
                    int cantidad = concepto70.Count();
                    if (concepto70.Count() > 0 && concepto1J == null)
                    {
                        foreach (var ren70 in concepto70)
                        {
                            valores.Neto = ren70.Importe;
                            valores.Bruto = ren70.Importe;
                            bruto = bruto - ren70.Importe;
                            Renglones.Add(ren70);
                        }
                    }
                    if (conceptot.Count() > 0)
                    {
                        foreach (var rent in conceptot)
                        {
                            valores.Neto += rent.Importe;
                            valores.Bruto += rent.Importe;
                            if (rent.Concepto.Remunerativo == true)
                            {
                                valores.BrutoSindicato = valores.Bruto;
                            }
                            if (rent.Concepto.RemunerativoOSCivil==true || rent.Concepto.RemunerativoOSClero==true || rent.Concepto.RemunerativoOSDocente==true || rent.Concepto.RemunerativoMilitar==true)
                            {
                                valores.RemunerativoOS += rent.Importe;
                            }
                            Renglones.Add(rent);
                        }
                    }
                    if (concepto1J != null)
                    {
                        valores.Bruto = concepto1J.Importe;
                        valores.Neto = concepto1J.Importe;
                        valores.Remunerativos = valores.Bruto;
                        valores.BrutoSindicato = valores.Bruto;
                        valores.RemunerativoOS = valores.Bruto;
                        Renglones.Add(concepto1J);
                    }
                    if (concepto10b != null)
                    {
                        valores.Bruto += concepto10b.Importe;
                        valores.Neto += concepto10b.Importe;
                        Renglones.Add(concepto10b);
                    }
                    if (concepto96 != null)
                    {
                        valores.Bruto = concepto96.Importe;
                        valores.Neto = concepto96.Importe;
                        Renglones.Add(concepto96);
                    }
                }
                //else
                //{
                //    if (persona.Persona.BajaReal > liquidacion.FechaPeriodoInicio)
                //    {
                //        valores.Bruto = 0;
                //        valores.Neto = 0;
                //        valores.Remunerativos = 0;
                //        valores.RemunerativoOS = 0;
                //        foreach (var renglonupdate in Renglones)
                //        {
                //            if (renglonupdate.Concepto.NoProporcionalBaja == false)
                //            {
                //                renglonupdate.Importe = renglonupdate.Importe / 30 * Convert.ToDateTime(persona.Persona.BajaReal).Day;
                //                valores.Bruto = valores.Bruto + renglonupdate.Importe;
                //                valores.Neto = valores.Neto + renglonupdate.Importe;
                //                valores.Remunerativos = valores.Remunerativos + renglonupdate.Importe;
                //                valores.RemunerativoOS = valores.RemunerativoOS + renglonupdate.Importe;
                //            }
                //        }
                //    }
                //}
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                if (liquidacion.FechaPeriodoInicio.Month!=6 && liquidacion.FechaPeriodoInicio.Month!=12)
                {
                    if (persona.Persona.BajaReal < liquidacion.FechaPeriodoInicio)
                    {
                        renglon.Concepto = ConceptosTotales.Concepto10A;
                        DateTime fehainicio = Convert.ToDateTime(Convert.ToDateTime(persona.Persona.BajaReal).Year.ToString() + "-01-01");
                        decimal dias = (Convert.ToDateTime(persona.Persona.BajaReal).Month - 1) * 30 + Convert.ToDateTime(persona.Persona.BajaReal).Day - 1;
                        if (Convert.ToDateTime(persona.Persona.BajaReal).Month > 6)
                        {
                            dias = (Convert.ToDateTime(persona.Persona.BajaReal).Month - 7) * 30 + Convert.ToDateTime(persona.Persona.BajaReal).Day - 1;
                            fehainicio = Convert.ToDateTime(Convert.ToDateTime(persona.Persona.BajaReal).Year.ToString() + "-07-01");
                        }
                        if (persona.Persona.FechaIngreso > fehainicio)
                        {
                            dias = dias - Convert.ToInt32((persona.Persona.FechaIngreso - fehainicio).TotalDays);
                        }
                        renglon.Importe = dias * (bruto / Convert.ToDecimal(360));
                        if (renglon.Importe > 0 && concepto1J == null && Convert.ToDateTime(persona.Persona.BajaReal).AddDays(30) >= liquidacion.FechaPeriodoInicio && persona.Persona.TipoBaja.Calcula10A == true)
                        {
                            Renglones.Add(renglon);
                            valores.Bruto += renglon.Importe;
                            valores.Neto += renglon.Importe;
                        }
                    }
                    else
                    {
                        renglon.Concepto = ConceptosTotales.Concepto10;
                        DateTime fehainicio = Convert.ToDateTime(Convert.ToDateTime(persona.Persona.BajaReal).Year.ToString() + "-01-01");
                        decimal dias = (Convert.ToDateTime(persona.Persona.BajaReal).Month - 1) * 30 + Convert.ToDateTime(persona.Persona.BajaReal).Day - 1;
                        if (Convert.ToDateTime(persona.Persona.BajaReal).Month > 6)
                        {
                            dias = (Convert.ToDateTime(persona.Persona.BajaReal).Month - 7) * 30 + Convert.ToDateTime(persona.Persona.BajaReal).Day - 1;
                            fehainicio = Convert.ToDateTime(Convert.ToDateTime(persona.Persona.BajaReal).Year.ToString() + "-07-01");
                        }
                        if (persona.Persona.FechaIngreso > fehainicio)
                        {
                            dias = dias - Convert.ToInt32((persona.Persona.FechaIngreso - fehainicio).TotalDays);
                        }
                        decimal maximo = 0;
                        var maximocalculo = Context.LiquidacionesPersonas.OrderByDescending(x => x.BrutoSAC).Select(x => new { BrutoSAC = x.BrutoSAC, PersonaId = x.Persona.Id, Periodo = x.Liquidacion.Periodo, Tipo = x.Liquidacion.Tipo }).FirstOrDefault(x => x.PersonaId == persona.Persona.Id && x.Periodo >= ConceptosTotales.PeriodoInicial && x.Periodo <= ConceptosTotales.PeriodoFinal && x.Tipo.Principal == true);
                        if (maximocalculo != null)
                        {
                            maximo = maximocalculo.BrutoSAC;
                        }
                        renglon.Importe = dias * (maximo / Convert.ToDecimal(360));
                        if (renglon.Importe > 0 && concepto1J == null && Convert.ToDateTime(persona.Persona.BajaReal).AddDays(30) >= liquidacion.FechaPeriodoInicio && persona.Persona.TipoBaja.Calcula10A == true)
                        {
                            Renglones.Add(renglon);
                            valores.Bruto += renglon.Importe;
                            valores.Neto += renglon.Importe;
                        }
                    }
                }
            }
            catch
            {
                error = "CalculaCivil010Baja";
            }
        }
        public void CalculaMilitar036(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores,PersonasExterior exterior,string error)
        {
            try
            {
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                renglon.Concepto = ConceptosTotales.Concepto36;
                var escala = Context.PorcentajesCalde.FirstOrDefault(x => x.Categoria.Id == exterior.CategoriaExterior.Id && x.TipoPais.Id == exterior.TipoPais.Id);
                var embajador = Context.EmbajadoresRenglones.FirstOrDefault(x => x.Pais.Id == exterior.Pais.Id && x.Cabecera.Hasta >= liquidacion.FechaPeriodoInicio);
                if (escala != null && embajador != null && exterior.NoLiquidaCALDE == false && exterior.NoLiquidaExterior == false)
                {
                    decimal porcentajeexterior = 100;
                    if (exterior.Hasta < liquidacion.FechaPeriodoFinal)
                    {
                        porcentajeexterior = (Convert.ToDateTime(exterior.Hasta).Day) / Convert.ToDecimal(0.3);
                    }
                    if (exterior.Desde > liquidacion.FechaPeriodoInicio)
                    {
                        porcentajeexterior = (31 - (Convert.ToDateTime(exterior.Desde).Day)) / Convert.ToDecimal(0.3);
                    }
                    renglon.ImporteMonedaExtranjera = Convert.ToDecimal(escala.Porcentaje / 100) * (embajador.Importe) * (porcentajeexterior / 100);
                    renglon.Importe = renglon.ImporteMonedaExtranjera * liquidacion.CambioDolar;
                    renglon.Observaciones = "Cotizacion del Dolar: " + liquidacion.CambioDolar.ToString("C2") + " - U$S: " + renglon.ImporteMonedaExtranjera.ToString("F2");
                    if (renglon.Importe != 0)
                    {
                        Renglones.Add(renglon);
                        valores.Haber = valores.Haber + renglon.Importe;
                        valores.Bruto = valores.Bruto + renglon.Importe;
                        valores.Neto = valores.Neto + renglon.Importe;
                    }
                }
            }
            catch
            {
                error = "CalculaMilitar036";
            }
        }
        public void CalculaMilitar048(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores, PersonasExterior exterior, IQueryable<PersonasConceptos> conceptosexxterior,string error)
        {
            try
            {
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                renglon.Concepto = ConceptosTotales.Concepto48;
                var escala = Context.PorcentajesCalde.FirstOrDefault(x => x.Categoria.Id == exterior.CategoriaExterior.Id && x.TipoPais.Id == exterior.TipoPais.Id);
                var embajador = Context.EmbajadoresRenglones.FirstOrDefault(x => x.Pais.Id == exterior.Pais.Id && x.Cabecera.Hasta >= liquidacion.FechaPeriodoInicio);
                if (exterior.GastosRepresentacion!=null)
                {
                    if (escala != null && embajador != null && exterior.NoLiquidaCALDE == false && exterior.NoLiquidaExterior == false && exterior.GastosRepresentacion.Id>1)
                    {
                        decimal porcentajeexterior = 100;
                        renglon.Importe = renglon.ImporteMonedaExtranjera * liquidacion.CambioDolar;
                        renglon.ImporteMonedaExtranjera = (Convert.ToDecimal(escala.Porcentaje / 100) * (embajador.Importe) * (porcentajeexterior / 100)) * Convert.ToDecimal(0.1); ;
                        if (exterior.GastosRepresentacion.Id > 2)
                        {
                            renglon.ImporteMonedaExtranjera = renglon.ImporteMonedaExtranjera + (renglon.ImporteMonedaExtranjera * Convert.ToDecimal(0.05) * (exterior.GastosRepresentacion.Id - 2));
                        }
                        renglon.Importe = renglon.ImporteMonedaExtranjera * liquidacion.CambioDolar;
                        renglon.Observaciones = "Cotizacion del Dolar: " + liquidacion.CambioDolar.ToString("C2") + " - U$S: " + renglon.ImporteMonedaExtranjera.ToString("F2");
                        if (renglon.Importe != 0)
                        {
                            Renglones.Add(renglon);
                            valores.Haber = valores.Haber + renglon.Importe;
                            valores.Bruto = valores.Bruto + renglon.Importe;
                            valores.Neto = valores.Neto + renglon.Importe;
                        }
                    }
                }
            }
            catch
            {
                error = "CalculaMilitar048";
            }
        }
        public void CalculaMilitar054(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores, PersonasExterior exterior,IQueryable<PersonasConceptos> conceptosexxterior,string error)
        {
            try
            {
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                renglon.Concepto = ConceptosTotales.Concepto54;
                var concepto54 = conceptosexxterior.FirstOrDefault(x => x.Conceptos.Codigo == 54 && x.Conceptos.SubCodigo == "E");
                if (concepto54 != null && exterior.NoLiquidaExterior == false)
                {
                    renglon.ImporteMonedaExtranjera = concepto54.Valor;
                    renglon.Importe = renglon.ImporteMonedaExtranjera * liquidacion.CambioDolar;
                    renglon.Observaciones = "Cotizacion del Dolar: " + liquidacion.CambioDolar.ToString("C2") + " - U$S: " + renglon.ImporteMonedaExtranjera.ToString("F2");
                    if (renglon.Importe != 0)
                    {
                        Renglones.Add(renglon);
                        valores.Haber = valores.Haber + renglon.Importe;
                        valores.Bruto = valores.Bruto + renglon.Importe;
                        valores.Neto = valores.Neto + renglon.Importe;
                    }
                }
            }
            catch
            {
                error = "CalculaMilitar054";
            }
        }
        public void CalculaMilitar053(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores, PersonasExterior exterior, IQueryable<PersonasConceptos> conceptosexxterior,string error)
        {
            try
            {
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                renglon.Concepto = ConceptosTotales.Concepto53;
                var concepto53 = conceptosexxterior.FirstOrDefault(x => x.Conceptos.Codigo == 53 && x.Conceptos.SubCodigo == "E");
                if (concepto53 != null && exterior.NoLiquidaExterior == false)
                {
                    var escala = Context.PorcentajesCalde.FirstOrDefault(x => x.Categoria.Id == exterior.CategoriaExterior.Id && x.TipoPais.Id == exterior.TipoPais.Id);
                    var embajador = Context.EmbajadoresRenglones.FirstOrDefault(x => x.Pais.Id == exterior.Pais.Id && x.Cabecera.Hasta >= liquidacion.FechaPeriodoInicio);
                    decimal calde = Convert.ToDecimal(escala.Porcentaje / 100) * (embajador.Importe);
                    var renglonsalud = Renglones.FirstOrDefault(x => x.Concepto.Codigo == 54 && x.Concepto.SubCodigo == "E");
                    decimal salud = 0;
                    if (renglonsalud != null)
                    {
                        salud = renglonsalud.ImporteMonedaExtranjera;
                    }
                    if (calde * Convert.ToDecimal(.25) > salud)
                    {
                        renglon.ImporteMonedaExtranjera = (calde * Convert.ToDecimal(.25)) - salud;
                        renglon.Importe = renglon.ImporteMonedaExtranjera * liquidacion.CambioDolar;
                        renglon.Observaciones = "Cotizacion del Dolar: " + liquidacion.CambioDolar.ToString("C2") + " - U$S: " + renglon.ImporteMonedaExtranjera.ToString("F2");
                        if (renglon.Importe != 0)
                        {
                            Renglones.Add(renglon);
                            valores.Haber = valores.Haber + renglon.Importe;
                            valores.Bruto = valores.Bruto + renglon.Importe;
                            valores.Neto = valores.Neto + renglon.Importe;
                        }

                    }
                }
            }
            catch
            {
                error = "CalculaMilitar053";
            }
        }
        public void CalculaMilitar201(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores, PersonasExterior exterior, IQueryable<PersonasConceptos> conceptosexxterior,string error)
        {
            try
            {
                if (exterior.Conyuge > 0 && exterior.NoLiquidaExterior == false && exterior.Destino!=null)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = ConceptosTotales.Concepto201;
                    var salario = Context.DestinosSalariosFamiliaresRenglones.FirstOrDefault(x => x.Destino.Id == exterior.Destino.Id && x.Cabecera.Hasta >= liquidacion.FechaPeriodoInicio);
                    renglon.ImporteMonedaExtranjera = salario.Conyuge * exterior.Conyuge;
                    renglon.Importe = renglon.ImporteMonedaExtranjera * liquidacion.CambioDolar;
                    renglon.Observaciones = "Cotizacion del Dolar: " + liquidacion.CambioDolar.ToString("C2") + " - U$S: " + renglon.ImporteMonedaExtranjera.ToString("F2");
                    Renglones.Add(renglon);
                    valores.Haber = valores.Haber + renglon.Importe;
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                }            }
            catch
            {
                error = "CalculaMilitar201";
            }
        }
        public void CalculaMilitar202(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores, PersonasExterior exterior, IQueryable<PersonasConceptos> conceptosexxterior,string error)
        {
            try
            {
                if (exterior.Hijo > 0 && exterior.NoLiquidaExterior == false && exterior.Destino != null)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = ConceptosTotales.Concepto202;
                    var salario = Context.DestinosSalariosFamiliaresRenglones.FirstOrDefault(x => x.Destino.Id == exterior.Destino.Id && x.Cabecera.Hasta >= liquidacion.FechaPeriodoInicio);
                    renglon.ImporteMonedaExtranjera = salario.Hijo * exterior.Hijo;
                    renglon.Importe = renglon.ImporteMonedaExtranjera * liquidacion.CambioDolar;
                    renglon.Observaciones = "Cotizacion del Dolar: " + liquidacion.CambioDolar.ToString("C2") + " - U$S: " + renglon.ImporteMonedaExtranjera.ToString("F2");
                    Renglones.Add(renglon);
                    valores.Haber = valores.Haber + renglon.Importe;
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaMilitar202";
            }
        }
        public void CalculaMilitar203(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores, PersonasExterior exterior, IQueryable<PersonasConceptos> conceptosexxterior,string error)
        {
            try
            {
                if (exterior.HijoDiscapacitado > 0 && exterior.NoLiquidaExterior == false && exterior.Destino != null)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = ConceptosTotales.Concepto203;
                    var salario = Context.DestinosSalariosFamiliaresRenglones.FirstOrDefault(x => x.Destino.Id == exterior.Destino.Id && x.Cabecera.Hasta >= liquidacion.FechaPeriodoInicio);
                    renglon.ImporteMonedaExtranjera = salario.HijoDiscapacitado * exterior.HijoDiscapacitado;
                    renglon.Importe = renglon.ImporteMonedaExtranjera * liquidacion.CambioDolar;
                    renglon.Observaciones = "Cotizacion del Dolar: " + liquidacion.CambioDolar.ToString("C2") + " - U$S: " + renglon.ImporteMonedaExtranjera.ToString("F2");
                    Renglones.Add(renglon);
                    valores.Haber = valores.Haber + renglon.Importe;
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaMilitar203";
            }
        }
        public void CalculaMilitar204(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores, PersonasExterior exterior, IQueryable<PersonasConceptos> conceptosexxterior,string error)
        {
            try
            {
                if (exterior.EscolaridadPreliminar > 0 && exterior.NoLiquidaExterior == false && exterior.Destino != null)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = ConceptosTotales.Concepto204;
                    var salario = Context.DestinosSalariosFamiliaresRenglones.FirstOrDefault(x => x.Destino.Id == exterior.Destino.Id && x.Cabecera.Hasta >= liquidacion.FechaPeriodoInicio);
                    renglon.ImporteMonedaExtranjera = salario.EscolaridadPreliminar * exterior.EscolaridadPreliminar;
                    renglon.Importe = renglon.ImporteMonedaExtranjera * liquidacion.CambioDolar;
                    renglon.Observaciones = "Cotizacion del Dolar: " + liquidacion.CambioDolar.ToString("C2") + " - U$S: " + renglon.ImporteMonedaExtranjera.ToString("F2");
                    Renglones.Add(renglon);
                    valores.Haber = valores.Haber + renglon.Importe;
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaMilitar204";
            }
        }
        public void CalculaMilitar205(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores, PersonasExterior exterior, IQueryable<PersonasConceptos> conceptosexxterior,string error)
        {
            try
            {
                if (exterior.EscolaridadPrimaria > 0 && exterior.NoLiquidaExterior == false && exterior.Destino != null)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = ConceptosTotales.Concepto205;
                    var salario = Context.DestinosSalariosFamiliaresRenglones.FirstOrDefault(x => x.Destino.Id == exterior.Destino.Id && x.Cabecera.Hasta >= liquidacion.FechaPeriodoInicio);
                    renglon.ImporteMonedaExtranjera = salario.EscolaridadPrimaria * exterior.EscolaridadPrimaria;
                    renglon.Importe = renglon.ImporteMonedaExtranjera * liquidacion.CambioDolar;
                    renglon.Observaciones = "Cotizacion del Dolar: " + liquidacion.CambioDolar.ToString("C2") + " - U$S: " + renglon.ImporteMonedaExtranjera.ToString("F2");
                    Renglones.Add(renglon);
                    valores.Haber = valores.Haber + renglon.Importe;
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaMilitar205";
            }
        }
        public void CalculaMilitar206(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores, PersonasExterior exterior, IQueryable<PersonasConceptos> conceptosexxterior,string error)
        {
            try
            {
                if (exterior.EscolaridadMediaSuperior > 0 && exterior.NoLiquidaExterior == false && exterior.Destino != null)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = ConceptosTotales.Concepto206;
                    var salario = Context.DestinosSalariosFamiliaresRenglones.FirstOrDefault(x => x.Destino.Id == exterior.Destino.Id && x.Cabecera.Hasta >= liquidacion.FechaPeriodoInicio);
                    renglon.ImporteMonedaExtranjera = salario.EscolaridadMediaSuperior * exterior.EscolaridadMediaSuperior;
                    renglon.Importe = renglon.ImporteMonedaExtranjera * liquidacion.CambioDolar;
                    renglon.Observaciones = "Cotizacion del Dolar: " + liquidacion.CambioDolar.ToString("C2") + " - U$S: " + renglon.ImporteMonedaExtranjera.ToString("F2");
                    Renglones.Add(renglon);
                    valores.Haber = valores.Haber + renglon.Importe;
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaMilitar206";
            }
        }
        public void CalculaMilitar207(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores, PersonasExterior exterior, IQueryable<PersonasConceptos> conceptosexxterior,string error)
        {
            try
            {
                if (exterior.Hijo > 2 && exterior.NoLiquidaExterior == false && exterior.Destino != null)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = ConceptosTotales.Concepto207;
                    var salario = Context.DestinosSalariosFamiliaresRenglones.FirstOrDefault(x => x.Destino.Id == exterior.Destino.Id && x.Cabecera.Hasta >= liquidacion.FechaPeriodoInicio);
                    renglon.ImporteMonedaExtranjera = salario.FamiliaNumerosa;
                    renglon.Importe = renglon.ImporteMonedaExtranjera * liquidacion.CambioDolar;
                    renglon.Observaciones = "Cotizacion del Dolar: " + liquidacion.CambioDolar.ToString("C2") + " - U$S: " + renglon.ImporteMonedaExtranjera.ToString("F2");
                    Renglones.Add(renglon);
                    valores.Haber = valores.Haber + renglon.Importe;
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaMilitar207";
            }
        }
        public void CalculaMilitar208(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores, PersonasExterior exterior, IQueryable<PersonasConceptos> conceptosexxterior,string error)
        {
            try
            {
                if (exterior.Matrimonio > 0 && exterior.NoLiquidaExterior == false && exterior.Destino != null)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = ConceptosTotales.Concepto208;
                    var salario = Context.DestinosSalariosFamiliaresRenglones.FirstOrDefault(x => x.Destino.Id == exterior.Destino.Id && x.Cabecera.Hasta >= liquidacion.FechaPeriodoInicio);
                    renglon.ImporteMonedaExtranjera = salario.Matrimonio * exterior.Matrimonio;
                    renglon.Importe = renglon.ImporteMonedaExtranjera * liquidacion.CambioDolar;
                    renglon.Observaciones = "Cotizacion del Dolar: " + liquidacion.CambioDolar.ToString("C2") + " - U$S: " + renglon.ImporteMonedaExtranjera.ToString("F2");
                    Renglones.Add(renglon);
                    valores.Haber = valores.Haber + renglon.Importe;
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaMilitar208";
            }
        }
        public void CalculaMilitar209(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores, PersonasExterior exterior, IQueryable<PersonasConceptos> conceptosexxterior,string error)
        {
            try
            {
                if (exterior.Adopcion > 0 && exterior.NoLiquidaExterior == false && exterior.Destino != null)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = ConceptosTotales.Concepto209;
                    var salario = Context.DestinosSalariosFamiliaresRenglones.FirstOrDefault(x => x.Destino.Id == exterior.Destino.Id && x.Cabecera.Hasta >= liquidacion.FechaPeriodoInicio);
                    renglon.ImporteMonedaExtranjera = salario.Adopcion * exterior.Adopcion;
                    renglon.Importe = renglon.ImporteMonedaExtranjera * liquidacion.CambioDolar;
                    renglon.Observaciones = "Cotizacion del Dolar: " + liquidacion.CambioDolar.ToString("C2") + " - U$S: " + renglon.ImporteMonedaExtranjera.ToString("F2");
                    Renglones.Add(renglon);
                    valores.Haber = valores.Haber + renglon.Importe;
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaMilitar209";
            }
        }
        public void CalculaMilitar210(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores, PersonasExterior exterior, IQueryable<PersonasConceptos> conceptosexxterior,string error)
        {
            try
            {
                if (exterior.Nacimiento > 0 && exterior.NoLiquidaExterior == false && exterior.Destino != null)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = ConceptosTotales.Concepto210;
                    var salario = Context.DestinosSalariosFamiliaresRenglones.FirstOrDefault(x => x.Destino.Id == exterior.Destino.Id && x.Cabecera.Hasta >= liquidacion.FechaPeriodoInicio);
                    renglon.ImporteMonedaExtranjera = salario.Nacimiento * exterior.Nacimiento;
                    renglon.Importe = renglon.ImporteMonedaExtranjera * liquidacion.CambioDolar;
                    renglon.Observaciones = "Cotizacion del Dolar: " + liquidacion.CambioDolar.ToString("C2") + " - U$S: " + renglon.ImporteMonedaExtranjera.ToString("F2");
                    Renglones.Add(renglon);
                    valores.Haber = valores.Haber + renglon.Importe;
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaMilitar210";
            }
        }
        public void CalculaMilitar211(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores, PersonasExterior exterior, IQueryable<PersonasConceptos> conceptosexxterior,string error)
        {
            try
            {
                if (exterior.Prenatal > 0 && exterior.NoLiquidaExterior == false && exterior.Destino != null)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = ConceptosTotales.Concepto211;
                    var salario = Context.DestinosSalariosFamiliaresRenglones.FirstOrDefault(x => x.Destino.Id == exterior.Destino.Id && x.Cabecera.Hasta >= liquidacion.FechaPeriodoInicio);
                    renglon.ImporteMonedaExtranjera = salario.Prenatal * exterior.Prenatal;
                    renglon.Importe = renglon.ImporteMonedaExtranjera * liquidacion.CambioDolar;
                    renglon.Observaciones = "Cotizacion del Dolar: " + liquidacion.CambioDolar.ToString("C2") + " - U$S: " + renglon.ImporteMonedaExtranjera.ToString("F2");
                    Renglones.Add(renglon);
                    valores.Haber = valores.Haber + renglon.Importe;
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaMilitar211";
            }
        }
        public void CalculaMilitar212(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores, PersonasExterior exterior, IQueryable<PersonasConceptos> conceptosexxterior,string error)
        {
            try
            {
                if (exterior.AyudaEscolar > 0 && liquidacion.FechaPeriodoInicio.Month == 3 && exterior.NoLiquidaExterior == false && exterior.Destino != null)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = ConceptosTotales.Concepto212;
                    var salario = Context.DestinosSalariosFamiliaresRenglones.FirstOrDefault(x => x.Destino.Id == exterior.Destino.Id && x.Cabecera.Hasta >= liquidacion.FechaPeriodoInicio);
                    renglon.ImporteMonedaExtranjera = salario.AyudaEscolar * exterior.AyudaEscolar;
                    renglon.Importe = renglon.ImporteMonedaExtranjera * liquidacion.CambioDolar;
                    renglon.Observaciones = "Cotizacion del Dolar: " + liquidacion.CambioDolar.ToString("C2") + " - U$S: " + renglon.ImporteMonedaExtranjera.ToString("F2");
                    Renglones.Add(renglon);
                    valores.Haber = valores.Haber + renglon.Importe;
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaMilitar212";
            }
        }
        public void CalculaTransitoriosExterior(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores, PersonasExterior exterior, IQueryable<PersonasConceptos> conceptosexxterior,string error)
        {
            try
            {
                foreach (var transitorio in conceptosexxterior.Where(x => x.Conceptos.SubCodigo == "T" && x.Conceptos.GIT==false))
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = transitorio.Conceptos;
                    renglon.ImporteMonedaExtranjera = transitorio.Valor;
                    renglon.Importe = renglon.ImporteMonedaExtranjera * liquidacion.CambioDolar;
                    renglon.Observaciones = "Cotizacion del Dolar: " + liquidacion.CambioDolar.ToString("C2") + " - U$S: " + renglon.ImporteMonedaExtranjera.ToString("F2");
                    Renglones.Add(renglon);
                    valores.Haber = valores.Haber + renglon.Importe;
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaTransitoriosExterior";
            }
        }
        public void CalculaMilitar042(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales,  ValoresLiquidacionDTO valores,string error)
        {
            try
            {
                DateTime fecha = Convert.ToDateTime(persona.Persona.FechaIngreso);
                if (persona.Persona.FechaUltimoAscenso != null)
                {
                    fecha = Convert.ToDateTime(persona.Persona.FechaUltimoAscenso);
                }
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                if (persona.Persona.ArmaEspecialidad == null)
                {
                    var tiempo = Context.TiempoMinimoGradoMaximo.FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id && x.MesesTiempoMinimoCuerpoComando > 0);
                    if (tiempo == null)
                    {
                        tiempo = Context.TiempoMinimoGradoMaximo.OrderByDescending(x => x.MesesTiempoMinimoCuerpoComando).FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id);
                    }
                    if (tiempo != null)
                    {
                        if (tiempo.MesesTiempoMinimoCuerpoComando > 0)
                        {
                            if (fecha.AddMonths(tiempo.MesesTiempoMinimoCuerpoComando) <= liquidacion.FechaPeriodoInicio)
                            {
                                renglon.Concepto = ConceptosTotales.Concepto42;
                                renglon.Importe = Convert.ToDecimal(valores.Bruto * Convert.ToDecimal(0.1));
                                if (renglon.Importe != 0)
                                {
                                    Renglones.Add(renglon);
                                    valores.Bruto = valores.Bruto + renglon.Importe;
                                    valores.Neto = valores.Neto + renglon.Importe;
                                    valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                                    valores.RemunerativoOS = valores.RemunerativoOS + renglon.Importe;
                                }
                            }

                        }

                    }
                }
                else if (persona.Persona.ArmaEspecialidad.CuerpoComando == true)
                {
                    var tiempo = Context.TiempoMinimoGradoMaximo.OrderByDescending(x => x.MesesTiempoMinimoCuerpoComando).FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id && x.Arma.Id == persona.Persona.ArmaEspecialidad.Id && x.MesesTiempoMinimoCuerpoComando > 0);
                    if (tiempo == null)
                    {
                        tiempo = Context.TiempoMinimoGradoMaximo.OrderByDescending(x => x.MesesTiempoMinimoCuerpoComando).FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id && x.MesesTiempoMinimoCuerpoComando > 0 && x.Arma == null);
                    }
                    if (tiempo != null)
                    {
                        if (fecha.AddMonths(tiempo.MesesTiempoMinimoCuerpoComando) <= liquidacion.FechaPeriodoInicio)
                        {
                            renglon.Concepto = ConceptosTotales.Concepto42;
                            renglon.Importe = Convert.ToDecimal(valores.Bruto * Convert.ToDecimal(0.1));
                            if (renglon.Importe != 0)
                            {
                                Renglones.Add(renglon);
                                valores.Bruto = valores.Bruto + renglon.Importe;
                                valores.Neto = valores.Neto + renglon.Importe;
                                valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                                valores.RemunerativoOS = valores.RemunerativoOS + renglon.Importe;
                            }
                        }
                    }
                }
                else if (persona.Persona.ArmaEspecialidad.CuerpoProfesional == true)
                {
                    var tiempo = Context.TiempoMinimoGradoMaximo.FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id && x.Arma.Id == persona.Persona.ArmaEspecialidad.Id && x.MesesTiempoMinimoCuerpoProfesional > 0);
                    if (tiempo == null)
                    {
                        tiempo = Context.TiempoMinimoGradoMaximo.OrderByDescending(x => x.MesesTiempoMinimoCuerpoProfesional).FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id);
                    }
                    if (tiempo != null)
                    {
                        if (tiempo.MesesTiempoMinimoCuerpoComando > 0)
                        {
                            if (Convert.ToDateTime(fecha).AddMonths(tiempo.MesesTiempoMinimoCuerpoProfesional) <= liquidacion.FechaPeriodoInicio)
                            {
                                renglon.Concepto = ConceptosTotales.Concepto42;
                                renglon.Importe = Convert.ToDecimal(valores.Bruto * Convert.ToDecimal(0.1));
                                if (renglon.Importe != 0)
                                {
                                    Renglones.Add(renglon);
                                    valores.Bruto = valores.Bruto + renglon.Importe;
                                    valores.Neto = valores.Neto + renglon.Importe;
                                    valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                                    valores.RemunerativoOS = valores.RemunerativoOS + renglon.Importe;
                                }
                            }

                        }
                    }
                }
            }
            catch
            {
                error = "CalculaMilitar042";
            }
        }
        public void CalculaMilitar043(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, ValoresLiquidacionDTO valores,string error)
        {
            try
            {
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                if (persona.Persona.ArmaEspecialidad != null)
                {
                    var tiempo = Context.TiempoMinimoGradoMaximo.FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id && x.Arma.Id == persona.Persona.ArmaEspecialidad.Id);
                    if (tiempo == null)
                    {
                        tiempo = Context.TiempoMinimoGradoMaximo.FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id);
                    }
                    if (tiempo != null)
                    {
                        if (tiempo.GradoMaximoCuerpoProfesional == true && persona.Persona.ArmaEspecialidad.CuerpoProfesional == true && Convert.ToDateTime(persona.Persona.FechaUltimoAscenso).AddMonths(tiempo.MesesTiempoMinimoCuerpoProfesional) <= liquidacion.FechaPeriodoInicio)
                        {
                            var c42 = Renglones.FirstOrDefault(x => x.Concepto.Codigo == 42);
                            if (c42 != null)
                            {
                                valores.Bruto = valores.Bruto - c42.Importe;
                                valores.Neto = valores.Neto - c42.Importe;
                                valores.Remunerativos = valores.Remunerativos - c42.Importe;
                                valores.RemunerativoOS = valores.RemunerativoOS - c42.Importe;
                                Renglones.Remove(c42);
                            }
                            renglon.Concepto = ConceptosTotales.Concepto43;
                            renglon.Importe = Convert.ToDecimal(valores.Bruto * Convert.ToDecimal(0.1));
                            if (renglon.Importe != 0)
                            {
                                Renglones.Add(renglon);
                                valores.Bruto = valores.Bruto + renglon.Importe;
                                valores.Neto = valores.Neto + renglon.Importe;
                                valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                                valores.RemunerativoOS = valores.RemunerativoOS + renglon.Importe;
                            }
                        }
                    }
                }
            }
            catch
            {
                error = "CalculaMilitar043";
            }
        }
        public void CalculaMilitar034(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, ValoresLiquidacionDTO valores, string error)
        {
            try
            {
                var recibos = Context.RecibosAlquiler
                    .Where(x => (x.Contrato.Persona.Id == persona.Persona.Id) && x.Baja==null && x.Contrato.Autorizado != null && x.Contrato.Cancelado == null && (x.Pagado == null || x.Pagado.Id == liquidacion.Id)
                            && Context.PersonasConceptos.Count(z => z.Persona.Id == x.Contrato.Persona.Id && z.Conceptos.Codigo == 34 && x.ImporteComprobante>0 && z.Conceptos.SubCodigo == "T" && z.HastaOrigen <= x.Periodo.FechaPeriodoFinal && z.DesdeOrigen >= x.Periodo.FechaPeriodoInicio && z.Anulaconcepto == false && z.FechaBaja == null && z.Autorizado != null) == 0);
                foreach (var recibo in recibos)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = ConceptosTotales.Concepto34;

                    var escala = Context.EscalasAlquileres.FirstOrDefault(x => x.Nivel.Id == recibo.Nivel.Id && x.Zona.Id == recibo.Unidad.Zona.Id && x.Desde<=recibo.Periodo.Periodo && x.Hasta>=recibo.Periodo.Periodo );
                    if (escala != null)
                    {
                        recibo.ImporteMaximo = escala.ImporteTope;
                        if (recibo.ImporteComprobante > recibo.ImporteMaximo)
                        {
                            recibo.Importe = recibo.ImporteMaximo;
                        }
                        else
                        {
                            recibo.Importe = recibo.ImporteComprobante;
                        }
                    }
                    renglon.Importe = recibo.Importe;
                    renglon.ReciboAlquiler = recibo;
                    renglon.Observaciones = "Comprobante N°: " + recibo.NumeroComprobante + " - Correspondiente a: " + recibo.Periodo.FechaPeriodoInicio.ToString("MMMM", new CultureInfo("es-AR")).ToUpper() + " " + recibo.Periodo.FechaPeriodoInicio.ToString("yyyy");
                    if (renglon.Importe!=0)
                    {
                        Renglones.Add(renglon);
                        valores.Bruto = valores.Bruto + renglon.Importe;
                        valores.Neto = valores.Neto + renglon.Importe;
                    }
                }
            }
            catch
            {
                error = "CalculaMilitar043";
            }
        }
        public void CalculaMilitar034Legacy(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, ValoresLiquidacionDTO valores, string error, List<EscalasAlquileres> escalasAlquileres)
        {
            try
            {
                var recibos = Context.RecibosAlquiler.Where(x => x.Contrato.Persona.Id == persona.Persona.Id && x.Contrato.Autorizado != null && x.Contrato.Cancelado == null && (x.Pagado == null || x.Pagado.Id == liquidacion.Id));
                foreach (var recibo in recibos)
                {
                    var existe = Context.PersonasConceptos.Where(x => x.Persona.Id == persona.Persona.Id && x.Conceptos.Codigo == 34 && x.Conceptos.SubCodigo == "T" && x.HastaOrigen <= recibo.Periodo.FechaPeriodoFinal && x.DesdeOrigen >= recibo.Periodo.FechaPeriodoInicio && x.Anulaconcepto == false && x.FechaBaja == null && x.Autorizado != null).FirstOrDefault();
                    if (existe == null)
                    {
                        LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                        renglon.Liquidacion = liquidacion;
                        renglon.Persona = persona;
                        renglon.Concepto = ConceptosTotales.Concepto34;

                        var escala = escalasAlquileres.FirstOrDefault(x => x.Nivel.Id == recibo.Nivel.Id && x.Zona.Id == recibo.Unidad.Zona.Id);
                        if (escala != null)
                        {
                            recibo.ImporteMaximo = escala.ImporteTope;
                            if (recibo.ImporteComprobante > recibo.ImporteMaximo)
                            {
                                recibo.Importe = recibo.ImporteMaximo;
                            }
                            else
                            {
                                recibo.Importe = recibo.ImporteComprobante;
                            }
                        }
                        renglon.Importe = recibo.Importe;
                        renglon.Observaciones = "Comprobante N°: " + recibo.NumeroComprobante + " - Correspondiente a: " + recibo.Periodo.FechaPeriodoInicio.ToString("MMMM", new CultureInfo("es-AR")).ToUpper() + " " + recibo.Periodo.FechaPeriodoInicio.ToString("yyyy");
                        Renglones.Add(renglon);
                        recibo.Pagado = liquidacion;
                        Context.RecibosAlquiler.Update(recibo);
                        valores.Bruto = valores.Bruto + renglon.Importe;
                        valores.Neto = valores.Neto + renglon.Importe;
                    }
                }
            }
            catch
            {
                error = "CalculaMilitar043";
            }
        }
        public void CalculaMilitar040(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores,string error)
        {
            try
            {
                if (persona.Persona.Articulo62 == true)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = ConceptosTotales.Concepto40;
                    var escala = EscalasCategorias.FirstOrDefault(x => x.Categoria.CodigoCGE == 2109);
                    if (persona.Categoria.Suboficial == true)
                    {
                        escala = EscalasCategorias.FirstOrDefault(x => x.Categoria.CodigoCGE == 2206);
                    }
                    renglon.Importe = Convert.ToDecimal(escala.Haber * (Convert.ToDouble(persona.Categoria.PorcentajeArt62 / 100)));
                    Renglones.Add(renglon);
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaMilitar040";
            }
        }
        public void CalculaMilitar044(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, ValoresLiquidacionDTO valores,string error)
        {
            try
            {
                if ((persona.Categoria.Cadete == false && persona.Categoria.Aspirante == false) || persona.Categoria.AspiranteCadeteSAC==true)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = ConceptosTotales.Concepto44;
                    if (persona.Persona.Articulo62 == true)
                    {
                        var anulaciones=Context.PersonasConceptos.Where(x=>x.Persona.Id==persona.Id && (x.Conceptos.Codigo == 1 || x.Conceptos.Codigo == 42 || x.Conceptos.Codigo == 43) && x.Hasta>=liquidacion.FechaPeriodoFinal && x.Anulaconcepto==true && x.FechaBaja==null).ToList();
                        foreach (var anulacion in anulaciones)
                        {
                           var anular=Renglones.Where(x=>x.Concepto.Codigo==anulacion.Conceptos.Codigo && x.Persona.Id==persona.Id).FirstOrDefault();
                            if (anular != null)
                            {
                                valores.Bruto = valores.Bruto - renglon.Importe;
                                valores.Neto = valores.Neto - renglon.Importe;
                                valores.Remunerativos = valores.Remunerativos - renglon.Importe;
                                valores.RemunerativoOS = valores.RemunerativoOS - renglon.Importe;
                                Renglones.Remove(renglon);
                            }
                        }
                        renglon.Importe = Convert.ToDecimal(Renglones.Where(x=>x.Concepto.Codigo==1 || x.Concepto.Codigo==42 || x.Concepto.Codigo==43).Sum(x=>x.Importe) * ((((persona.Antiguedad > 40) ? 40 : persona.Antiguedad)) * Convert.ToDecimal(0.02)));
                    }
                    else
                    {
                        renglon.Importe = Convert.ToDecimal(valores.Bruto * ((((persona.Antiguedad > 40) ? 40 : persona.Antiguedad)) * Convert.ToDecimal(0.02)));
                    }
                    if (renglon.Importe != 0)
                    {
                        Renglones.Add(renglon);
                        valores.Bruto = valores.Bruto + renglon.Importe;
                        valores.Neto = valores.Neto + renglon.Importe;
                        valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                        valores.RemunerativoOS = valores.RemunerativoOS + renglon.Importe;
                    }
                }
            }
            catch
            {
                error = "CalculaMilitar044";
            }
        }
        public void CargaComisionesArmas(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ValoresLiquidacionDTO valores, IQueryable<EscalasRenglones> EscalasCategorias,string error)
        {
            try
            {
                if (persona.Categoria.Soldado == false && persona.Persona.ArmaEspecialidad != null && persona.Categoria.Aspirante == false && persona.Categoria.Cadete == false && persona.Categoria.Clero == false && persona.Persona.ArmaEspecialidad.ComisionArma != null)
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    renglon.Concepto = persona.Persona.ArmaEspecialidad.ComisionArma;
                    var escala = EscalasCategorias.FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id);
                    if (persona.Unidad.ComisionDescuento != null)
                    {
                        renglon.Importe = Convert.ToDecimal(escala.Haber) * Convert.ToDecimal(0.002);
                    }
                    else
                    {
                        renglon.Importe = Convert.ToDecimal(escala.Haber) * Convert.ToDecimal(0.004);
                    }
                    if (valores.Neto - renglon.Importe > liquidacion.Escala.ValorSMVM)
                    {
                        Renglones.Add(renglon);
                        valores.Descuentos = valores.Descuentos + renglon.Importe;
                        valores.Neto = valores.Neto - renglon.Importe;
                        if (persona.Unidad.ComisionDescuento != null)
                        {
                            LiquidacionesRenglones renglon2 = new LiquidacionesRenglones();
                            renglon2.Liquidacion = liquidacion;
                            renglon2.Persona = persona;
                            renglon2.Concepto = persona.Unidad.ComisionDescuento;
                            renglon2.Importe = Convert.ToDecimal(escala.Haber) * Convert.ToDecimal(0.002);
                            Renglones.Add(renglon2);
                            valores.Descuentos = valores.Descuentos + renglon2.Importe;
                            valores.Neto = valores.Neto - renglon2.Importe;
                        }
                    }
                }
            }
            catch
            {
                error = "CargaComisionesArmas";
            }
        }
        public void CalculaMilitar061(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, ValoresLiquidacionDTO valores, IQueryable<EscalasRenglones> EscalasCategorias,string error)
        {
            try
            {
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                if (Renglones.Count(x => x.Concepto.Codigo == 1) == 0)
                {
                    return;
                }
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                renglon.Concepto = ConceptosTotales.Concepto61;
                var escala = EscalasCategorias.FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id);
                if (persona.Persona.PorcentajeZonaEspecifico > 0)
                {
                    if (persona.Persona.HastaZonaEspecifica>=liquidacion.FechaPeriodoInicio && persona.Persona.DesdeZonaEspecifica<=liquidacion.FechaPeriodoInicio )
                    {
                        renglon.Importe = valores.Haber * (persona.Persona.PorcentajeZonaEspecifico / Convert.ToDecimal(100.00));
                    }
                    else
                    {
                        renglon.Importe = valores.Haber * (persona.Unidad.PorcentajeZonaMilitar / Convert.ToDecimal(100.00));
                    }
                }
                else
                {
                    renglon.Importe = valores.Haber * (persona.Unidad.PorcentajeZonaMilitar / Convert.ToDecimal(100.00));
                }
                if (renglon.Importe != 0)
                {
                    Renglones.Add(renglon);
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                }
                if (persona.Categoria.Clero == true)
                {
                    valores.BrutoSindicato = valores.BrutoSindicato + renglon.Importe;
                    valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaMilitar061";
            }
        }
        public void CalculaMilitar075(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, ValoresLiquidacionDTO valores, IQueryable<EscalasRenglones> EscalasCategorias,string error)
        {
            try
            {
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                renglon.Concepto = ConceptosTotales.Concepto75;
                renglon.Importe = (liquidacion.Escala.ValorSMVM - valores.Haber) * (persona.PorcentajeALiquidar / 100);

                if (renglon.Importe > 0)
                {
                    Renglones.Add(renglon);
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                    valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                    valores.RemunerativoOS = valores.RemunerativoOS + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaMilitar075";
            }
        }
        public void CalculaMilitar102(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, ValoresLiquidacionDTO valores, IQueryable<EscalasRenglones> EscalasCategorias, string error)
        {
            try
            {
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                if (Renglones.Count(x => x.Concepto.Codigo == 1) == 0)
                {
                    return;
                }
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                renglon.Concepto = ConceptosTotales.Concepto102;
                var escala = EscalasCategorias.FirstOrDefault(x => x.Categoria.Id == 120);
                if (persona.Unidad.RefrigerioProporcional==true)
                {
                    renglon.Importe = (Convert.ToDecimal(escala.Haber) * (Convert.ToDecimal(0.35) * Convert.ToDecimal(persona.Categoria.DiasRefrigerios)))/Convert.ToDecimal(100);
                }
                else if (persona.Unidad.PorcentajeRegfrigerioEspecifico>0)
                {
                    renglon.Importe = Convert.ToDecimal(escala.Haber) * (Convert.ToDecimal(persona.Unidad.PorcentajeRegfrigerioEspecifico) / Convert.ToDecimal(100));
                }
                else
                {
                    renglon.Importe = Convert.ToDecimal(escala.Haber) * (Convert.ToDecimal(renglon.Concepto.PorcentajeFijo) / Convert.ToDecimal(100));
                }
                if (renglon.Importe != 0)
                {
                    Renglones.Add(renglon);
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaMilitar102";
            }
        }
        public void CalculaCivil001(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores,string error)
        {
            try
            {
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                renglon.Concepto = ConceptosTotales.Concepto01B;
                var escala = EscalasCategorias.FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id);
                renglon.Importe = Convert.ToDecimal(escala.Haber * liquidacion.UnidadRetributivaCivil) * (persona.Persona.PorcentajeLiquidacion / 100) * Convert.ToDecimal(0.38) * (persona.PorcentajeALiquidar / 100);
                if (renglon.Importe != 0)
                {
                    Renglones.Add(renglon);
                    valores.Haber = Convert.ToDecimal(escala.Haber * liquidacion.UnidadRetributivaCivil);
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.BrutoSindicato = valores.BrutoSindicato + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                    valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                    valores.AsignacionBasica = valores.AsignacionBasica + renglon.Importe;
                    valores.RemunerativoOS = valores.RemunerativoOS + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaCivil001";
            }
        }
        public void CalculaCivil002(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores,string error)
        {
            try
            {
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                renglon.Concepto = ConceptosTotales.Concepto02;
                var escala = EscalasCategorias.FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id);
                renglon.Importe = Convert.ToDecimal(Convert.ToDouble(escala.AsignacionGrado) * liquidacion.UnidadRetributivaCivil) * (persona.Persona.PorcentajeLiquidacion / 100) * (persona.PorcentajeALiquidar / 100);
                if (renglon.Importe != 0)
                {
                    Renglones.Add(renglon);
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                    valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                    valores.BrutoSindicato = valores.BrutoSindicato + renglon.Importe;
                    valores.RemunerativoOS = valores.RemunerativoOS + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaCivil002";
            }
        }
        public void CalculaCivil005(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores,string error)
        {
            try
            {
                LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                renglon.Liquidacion = liquidacion;
                renglon.Persona = persona;
                renglon.Concepto = ConceptosTotales.Concepto05;
                var escala = EscalasCategorias.FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id);
                renglon.Importe = Convert.ToDecimal(escala.Haber * liquidacion.UnidadRetributivaCivil) * (persona.Persona.PorcentajeLiquidacion / 100) * Convert.ToDecimal(0.62) * (persona.PorcentajeALiquidar / 100);
                if (renglon.Importe != 0)
                {
                    Renglones.Add(renglon);
                    valores.Bruto = valores.Bruto + renglon.Importe;
                    valores.Neto = valores.Neto + renglon.Importe;
                    valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                    valores.AsignacionBasica = valores.AsignacionBasica + renglon.Importe;
                    valores.BrutoSindicato = valores.BrutoSindicato + renglon.Importe;
                    valores.RemunerativoOS = valores.RemunerativoOS + renglon.Importe;
                }
            }
            catch
            {
                error = "CalculaCivil005";
            }
        }
        public void CalculaCivil061(List<LiquidacionesRenglones> Renglones, LiquidacionesPersonas persona, LiquidacionesMensuales liquidacion, ConceptosHaberesDTO ConceptosTotales, IQueryable<EscalasRenglones> EscalasCategorias, ValoresLiquidacionDTO valores, string error)
        {
            try
            {
                if (persona.Unidad.PorcentajeZonaCivil > 0 || (persona.Persona.PorcentajeZonaEspecifico>0 && persona.Persona.DesdeZonaEspecifica<=liquidacion.FechaPeriodoInicio && persona.Persona.HastaZonaEspecifica>=liquidacion.FechaPeriodoInicio))
                {
                    LiquidacionesRenglones renglon = new LiquidacionesRenglones();
                    renglon.Liquidacion = liquidacion;
                    renglon.Persona = persona;
                    if (persona.Categoria.Escalafon.Civil==true)
                    {
                        renglon.Concepto = ConceptosTotales.Concepto61B;
                    }
                    {
                        renglon.Concepto = ConceptosTotales.Concepto61A;
                    }
                    var escala = EscalasCategorias.FirstOrDefault(x => x.Categoria.Id == persona.Categoria.Id);
                    decimal porcentaje = persona.Unidad.PorcentajeZonaCivil;
                    if (persona.Persona.PorcentajeZonaEspecifico > 0)
                    {
                        porcentaje = persona.Persona.PorcentajeZonaEspecifico;
                    }
                    renglon.Importe = Convert.ToDecimal(escala.Haber * liquidacion.UnidadRetributivaCivil) * (porcentaje / 100) * (persona.PorcentajeALiquidar / 100);
                    if (renglon.Importe != 0)
                    {
                        Renglones.Add(renglon);
                        valores.Bruto = valores.Bruto + renglon.Importe;
                        valores.Neto = valores.Neto + renglon.Importe;
                        valores.Remunerativos = valores.Remunerativos + renglon.Importe;
                        valores.BrutoSindicato = valores.BrutoSindicato + renglon.Importe;
                        valores.RemunerativoOS = valores.RemunerativoOS + renglon.Importe;
                    }
                }
            }
            catch
            {
                error = "CalculaCivil061";
            }
        }
    }
    public class ConceptosHaberesDTO
    {
        public virtual ConceptosHaberes Concepto01 { get; set; }
        public virtual ConceptosHaberes Concepto11 { get; set; }
        public virtual ConceptosHaberes Concepto01A { get; set; }
        public virtual ConceptosHaberes Concepto01B { get; set; }
        public virtual ConceptosHaberes Concepto01Z { get; set; }
        public virtual ConceptosHaberes Concepto02 { get; set; }
        public virtual ConceptosHaberes Concepto05 { get; set; }
        public virtual ConceptosHaberes Concepto10 { get; set; }
        public virtual ConceptosHaberes Concepto10A { get; set; }
        public virtual ConceptosHaberes Concepto10T { get; set; }
        public virtual ConceptosHaberes Concepto26 { get; set; }
        public virtual ConceptosHaberes Concepto26A { get; set; }
        public virtual ConceptosHaberes Concepto31 { get; set; }
        public virtual ConceptosHaberes Concepto34 { get; set; }
        public virtual ConceptosHaberes Concepto36 { get; set; }
        public virtual ConceptosHaberes Concepto48 { get; set; }
        public virtual ConceptosHaberes Concepto53 { get; set; }
        public virtual ConceptosHaberes Concepto40 { get; set; }
        public virtual ConceptosHaberes Concepto54 { get; set; }
        public virtual ConceptosHaberes Concepto42 { get; set; }
        public virtual ConceptosHaberes Concepto43 { get; set; }
        public virtual ConceptosHaberes Concepto44 { get; set; }
        public virtual ConceptosHaberes Concepto44A { get; set; }
        public virtual ConceptosHaberes Concepto61 { get; set; }
        public virtual ConceptosHaberes Concepto61A { get; set; }
        public virtual ConceptosHaberes Concepto61B { get; set; }
        public virtual ConceptosHaberes Concepto65 { get; set; }
        public virtual ConceptosHaberes Concepto74D { get; set; }
        public virtual ConceptosHaberes Concepto74G { get; set; }
        public virtual ConceptosHaberes Concepto75 { get; set; }
        public virtual ConceptosHaberes Concepto88 { get; set; }
        public virtual ConceptosHaberes Concepto85 { get; set; }
        public virtual ConceptosHaberes Concepto90 { get; set; }
        public virtual ConceptosHaberes Concepto102 { get; set; }
        public virtual ConceptosHaberes Concepto201 { get; set; }
        public virtual ConceptosHaberes Concepto202 { get; set; }
        public virtual ConceptosHaberes Concepto203 { get; set; }
        public virtual ConceptosHaberes Concepto204 { get; set; }
        public virtual ConceptosHaberes Concepto205 { get; set; }
        public virtual ConceptosHaberes Concepto206 { get; set; }
        public virtual ConceptosHaberes Concepto207 { get; set; }
        public virtual ConceptosHaberes Concepto208 { get; set; }
        public virtual ConceptosHaberes Concepto209 { get; set; }
        public virtual ConceptosHaberes Concepto210 { get; set; }
        public virtual ConceptosHaberes Concepto211 { get; set; }
        public virtual ConceptosHaberes Concepto212 { get; set; }
        public virtual ConceptosHaberes Concepto300 { get; set; }
        public virtual ConceptosHaberes Concepto500 { get; set; }
        public virtual ConceptosHaberes Concepto500T { get; set; }
        public virtual ConceptosHaberes Concepto505 { get; set; }
        public virtual ConceptosHaberes Concepto505B { get; set; }
        public virtual ConceptosHaberes Concepto705 { get; set; }
        public virtual ConceptosHaberes Concepto940 { get; set; }
        public virtual ConceptosHaberes Concepto944 { get; set; }
        public virtual ConceptosHaberes Concepto946 { get; set; }
        public virtual ConceptosHaberes Concepto5300 { get; set; }
        public virtual ConceptosHaberes Concepto10001 { get; set; }
        public virtual ConceptosHaberes Concepto10002 { get; set; }
        public virtual ConceptosHaberes Concepto10003 { get; set; }
        public virtual ConceptosHaberes Concepto10004 { get; set; }
        public virtual ConceptosHaberes Concepto10005 { get; set; }
        public virtual ConceptosHaberes Concepto10006 { get; set; }
        public virtual ConceptosHaberes Concepto10007 { get; set; }
        public virtual ConceptosHaberes Concepto10008 { get; set; }
        public virtual ConceptosHaberes Concepto10009 { get; set; }
        public virtual ConceptosHaberes Concepto10010 { get; set; }
        public virtual ConceptosHaberes Concepto10011 { get; set; }
        public virtual ConceptosHaberes Concepto10012 { get; set; }
        public int PeriodoInicial { get; set; }
        public int PeriodoFinal { get; set; }
        public DateTime FechaInicial { get; set; }
        public DateTime FechaFinal { get; set; }
    }
}