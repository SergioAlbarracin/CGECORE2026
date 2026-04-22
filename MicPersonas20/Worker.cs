using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using DAL.Data;
using DAL.Models;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MicPersonas20
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        public MicPersonas20Context Context;

        public Worker(ILogger<Worker> logger, MicPersonas20Context context)
        {
            Context = context;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var ultimafecha = DateTime.Today.AddDays(-1);
            while (!stoppingToken.IsCancellationRequested)
            {
                var log = Context.LogDiario.FirstOrDefault(x => x.FechaHora.Date == DateTime.Today);
                if (log==null)
                {
                    LogDiario lognuevo = new LogDiario();
                    lognuevo.FechaHora = DateTime.Now;
                    Context.LogDiario.Add(lognuevo);
                    Context.SaveChanges();
                    //ActualizaDisponibles();
                    //ActualizaBajas();
                    //SaludosCumple();
                    //EnviaMailCET();
                    EnviaWPAutorizacionesVencidas();
                    //var envio = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Persona.Id == 25432 && x.Liquidacion.Id == 1686);
                    //var liquidacion = Context.LiquidacionesMensuales.FirstOrDefault(x => x.FechaBaja == null && x.Tipo.Principal == true && x.Periodo==202410);
                    //string html = "";
                    //html = "<br/>Estimado: " + envio.Persona.Apellido + ", " + envio.Persona.Nombres + "<br/><br/>";
                    //html += "De los registros obrantes en el Módulo de Liquidaciones de Haberes (MLH), se puede verificar que no se realizó la Certificación de Efectivización de Traslado (CET) del PROCESO CCD " + envio.Liquidacion.NumeroCCD.ToString() + " dentro del término ordenado según MM CGE (DPTO GS PERS) NRO 32/GS PERS/24. En tal sentido, se procederá de acuerdo a lo prescripto en 3. g. de la CIRCULAR CGE 01/24 a partir de los haberes del mes de " + liquidacion.Nombre + ", hasta el máximo legal permitido.<br/><br/>";
                    //html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
                    //common.EnviarMail("albarracin_sergio@hotmail.com", "CONTADURÍA GENERAL DEL EJÉRCITO - Cargo sobre Haberes del Personal", html, null, null);
                }
                ProcesaRelojes();
                await Task.Delay(3600000, stoppingToken);
            }
        }
        private void EnviaMailCET()
        {
            var envios = Context.LiquidacionesPersonas.Where(x => x.Persona.CadenaMandos==false && x.Persona.Email!=null && x.Liquidacion.FechaVencimientoRendicionCET != null && x.Liquidacion.FechaVencimientoRendicionCET < DateTime.Today && Context.CertificadoEfectivizacionTraslado.Count(z => z.Liquidacion.Id == x.Id && z.FechaBaja == null && z.EnviadoCGE != null && z.Rechazado==null) == 0 && Context.LiquidacionesRenglones.Where(z=>z.Persona.Id==x.Id).Sum(z=>z.Importe*(z.Concepto.Signo==1?1:-1))>0);
            foreach (var envio in envios)
            {
                var liquidacion = Context.LiquidacionesMensuales.FirstOrDefault(x => x.FechaBaja==null && x.Tipo.Principal == true && x.Periodo.ToString() == Convert.ToDateTime(envio.Liquidacion.FechaVencimientoRendicionCET).ToString("yyyyMM"));
                string html = "";
                html = "<br/>Estimado: " + envio.Persona.Apellido+", "+envio.Persona.Nombres + "<br/><br/>";
                html += "De los registros obrantes en el Módulo de Liquidaciones de Haberes (MLH), se puede verificar que no se realizó la Certificación de Efectivización de Traslado (CET) del Importe liquidado en Concepto de COMPENSACIÓN POR CAMBIO DE DESTINO en el PROCESO CCD " + envio.Liquidacion.NumeroCCD.ToString()+ " dentro del término ordenado según MM CGE (DPTO GS PERS) NRO 32/GS PERS/24. En tal sentido se solicita tener a bien comunicarse con el Órgano de Personal de su Elemento de Revista ó con la Unidad Liquidadora de Haberes (ULH) de su Guarnición.<br/><br/>";
                html += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
                common.EnviarMail(envio.Persona.Email, "CONTADURÍA GENERAL DEL EJÉRCITO - Cargo sobre Haberes del Personal", html, null, null);
                if (envio.Persona.Unidad.ULH.eMail!=null)
                {
                    string html2 = "";
                    html2 += "<br/>Estimado Enc ULH: <br/><br/>";
                    html2 += "El Causante: " + envio.Persona.Apellido + ", " + envio.Persona.Nombres + "<br/><br/>";
                    html2 += "De los registros obrantes en el Módulo de Liquidaciones de Haberes (MLH), se puede verificar que no se realizó la Certificación de Efectivización de Traslado (CET) del Importe liquidado en Concepto de COMPENSACIÓN POR CAMBIO DE DESTINO en el PROCESO CCD " + envio.Liquidacion.NumeroCCD.ToString() + " dentro del término ordenado según MM CGE (DPTO GS PERS) NRO 32/GS PERS/24. En tal sentido se solicita tener a bien comunicarse con el Órgano de Personal de su Elemento de Revista ó con la Unidad Liquidadora de Haberes (ULH) de su Guarnición.<br/><br/>";
                    html2 += "Sin Otro Particular Saludamos a Ud. Muy Atentamente<br/><br/>";
                    common.EnviarMail(envio.Persona.Unidad.ULH.eMail, "CONTADURÍA GENERAL DEL EJÉRCITO - Cargo sobre Haberes del Personal: " + envio.Persona.Apellido + ", " + envio.Persona.Nombres, html2, null, null);
                }
            }
        }
        private void EnviaWPAutorizacionesVencidas()
        {
            if (DateTime.Today.DayOfWeek == DayOfWeek.Sunday || DateTime.Today.DayOfWeek == DayOfWeek.Saturday)
            {
                return;
            }
            var ulhs = Context.ULH.Where(x => x.Whatsapp1 != null && x.Whatsapp2 != null);
            var datos = Context.DatosBNA.FirstOrDefault();
            foreach (var ulh in ulhs)
            {
                var envios = Context.Prestamos.Where(x => x.Persona.Baja==null && x.Anulado == null && x.EstadoActual.Id == 3 && x.FechaHoraSolicitaAutorizacionULH!=null && Convert.ToDateTime(x.FechaHoraSolicitaAutorizacionULH).AddHours(24) < DateTime.Now && x.Persona.Unidad.ULH.Id==ulh.Id);
                if (envios.Count()>0)
                {
                    string texto = "Ud. Adeuda la autorizacion de los siguientes certificados de haberes: ";
                    foreach (var envio in envios)
                    {
                        texto = texto + envio.Persona.DNI.ToString() + " - " + envio.Persona.Apellido + ", " + envio.Persona.Nombres + ", ";
                    }
                    common.EnviaWhatsApp(ulh.Whatsapp1, datos.LineaWP, datos.TokenWP, texto, null, null, "", null);
                    common.EnviaWhatsApp(ulh.Whatsapp2, datos.LineaWP, datos.TokenWP, texto, null, null, "", null);
                }
            }
        }
        private void ActualizaDisponibles()
        {
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.FechaEmisionRecibo != null && x.Tipo.Principal == true);
            var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Periodo == liquidacion.Periodo && x.Liquidacion.Tipo.Principal == true);
            List<ListaDisponiblesDTO> lista = new List<ListaDisponiblesDTO>();
            Negocio negocio = new Negocio();
            foreach (var persona in personas)
            {
                var renglon = new ListaDisponiblesDTO();
                renglon.Id = persona.Id;
                renglon.DNI = Convert.ToInt32(persona.Persona.DNI);
                lista.Add(renglon);
            }
            var resultado=negocio.MultiplesDisponiblesExcel(lista,Context);
            foreach (var renglon in resultado)
            {
                if (renglon.Id>0)
                {
                    var persona = Context.LiquidacionesPersonas.Find(renglon.Id);
                    persona.Disponible = renglon.Disponible;
                    Context.LiquidacionesPersonas.Update(persona);
                }
            }
            Context.SaveChanges();
            BaseDataAccess db = new BaseDataAccess();
            liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x => x.Periodo).FirstOrDefault(x => x.FechaEmisionRecibo != null && x.Tipo.Principal == true && Context.LiquidacionesRenglones.Count(z=>z.Liquidacion.Id==x.Id && (z.Concepto.Id==865 || z.Concepto.Id==866))>0);
            string sql = "select a.id as liqperid,c.id as renglonid,a.disponible,c.importe,b.dni,c.DescuentoRenglonId,c.ConceptoId,d.id as descuentoid,e.id as prestamoid from LiquidacionesPersonas as a inner join personas as b on a.personaid=b.id inner join liquidacionesrenglones as c on a.id=c.PersonaId inner join DescuentosMensualesRenglones as d on c.DescuentoRenglonId=d.id inner join prestamos as e on d.PrestamoId=e.id where a.liquidacionid=423 and c.ConceptoId in (865,866) and c.importe>a.disponible";
            DataTable dtLiq = db.GetDataTable(sql, db.GetParameter("liquidacionid", liquidacion.Id));
            foreach (DataRow renglon in dtLiq.Rows)
            {
                var prestamoactualiza = Context.Prestamos.Find(Convert.ToInt32(renglon["prestamoid"]));
                var descuentoactualiza = Context.DescuentosMensualesRenglones.Find(Convert.ToInt32(renglon["descuentoid"]));
                var persona = Context.LiquidacionesPersonas.FirstOrDefault(x => x.Liquidacion.Id == liquidacion.Id && x.Persona.Categoria.Id>=132 && x.Persona.Categoria.Id<=142 && x.Disponible > Convert.ToDecimal(renglon["importe"]));
            }
        }
        private void ActualizaBajas()
        {
            BaseDataAccess db = new BaseDataAccess();
            var coneccion = common.abreodbc("c:/temp");
            System.IO.File.Copy(@"\\120.20.30.102\hbs_act\hbs\bases374\legcon-h.dbf", "c:/temp/legcon-h.dbf", true);
            System.IO.File.Copy(@"\\120.20.30.102\hbs_act\hbs\bases374\legcon-h.cdx", "c:/temp/legcon-h.cdx", true);
            System.IO.File.Copy(@"\\120.20.30.102\hbs_act\hbs\bases374\legmae-h.dbf", "c:/temp/legmae-h.dbf", true);
            System.IO.File.Copy(@"\\120.20.30.102\hbs_act\hbs\bases374\legmae-h.cdx", "c:/temp/legmae-h.cdx", true);
            var tabla = common.leeodbc("select motbaj,nou,fecbaj,reabaj from [legmae-h] where fecbaj is null or year(fecbaj)>=" + (DateTime.Today.Year - 1).ToString() + " or year(reabaj)>=" + (DateTime.Today.Year - 1).ToString(), coneccion);
            foreach (DataRow renglon in tabla.Rows)
            {
                var personabaja = Context.Personas.FirstOrDefault(x => x.NOU == Convert.ToInt32(renglon["nou"]));
                if (personabaja != null)
                {
                    if (renglon["fecbaj"] == DBNull.Value)
                    {
                        if (personabaja.Baja != null)
                        {
                            personabaja.Baja = null;
                            personabaja.BajaReal = null;
                            personabaja.TipoBaja = null;
                            Context.Personas.Update(personabaja);
                        }
                    }
                    else
                    {
                        if (personabaja.Baja == null)
                        {
                            personabaja.Baja = Convert.ToDateTime(renglon["fecbaj"]);
                            personabaja.BajaReal = Convert.ToDateTime(renglon["reabaj"]);
                            personabaja.TipoBaja = Context.TiposBajas.Find(Convert.ToInt32(renglon["motbaj"]));
                            Context.Personas.Update(personabaja);
                            if (Context.Prestamos.Count(x => x.Persona.Id == personabaja.Id && x.Entidad.Id == 3) > 0)
                            {
                                common.EnviarMail("cobranza.amma@gmail.com", "Persona de Baja", "Causante: DNI " + personabaja.DNI.ToString() + " - " + personabaja.Apellido + ", " + personabaja.Nombres + " - Fecha: " + Convert.ToDateTime(personabaja.Baja).ToString("dd/MM/yyyy"), "");
                            }
                        }
                    }
                }
            }
            string sql = "";
            sql += "select leg_nro_legajo,leg_mob_id,leg_fec_baja from personal_civil..legajos_cabecera where leg_nro_legajo is not null and (leg_fec_baja is null or year(leg_fec_baja)>year(getdate())-1)";
            DataTable tablaciviles = db.GetDataTable(sql, null);
            foreach (DataRow renglon in tablaciviles.Rows)
            {
                var personabaja = Context.Personas.FirstOrDefault(x => x.NOU == Convert.ToInt32(renglon["leg_nro_legajo"]));
                if (personabaja != null)
                {
                    if (renglon["leg_fec_baja"] == DBNull.Value)
                    {
                        if (personabaja.Baja != null)
                        {
                            personabaja.Baja = null;
                            personabaja.BajaReal = null;
                            personabaja.TipoBaja = null;
                            Context.Personas.Update(personabaja);
                        }
                    }
                    else
                    {
                        if (personabaja.Baja == null)
                        {
                            personabaja.Baja = Convert.ToDateTime(renglon["leg_fec_baja"]);
                            personabaja.BajaReal = Convert.ToDateTime(renglon["leg_fec_baja"]);
                            personabaja.TipoBaja = Context.TiposBajas.Find(Convert.ToInt32(renglon["leg_mob_id"]));
                            Context.Personas.Update(personabaja);
                            if (Context.Prestamos.Count(x => x.Persona.Id == personabaja.Id && x.Entidad.Id == 3) > 0)
                            {
                                common.EnviarMail("cobranza.amma@gmail.com", "Persona de Baja", "Causante: DNI " + personabaja.DNI.ToString() + " - " + personabaja.Apellido + ", " + personabaja.Nombres + " - Fecha: " + Convert.ToDateTime(personabaja.Baja).ToString("dd/MM/yyyy"), "");
                            }
                        }
                    }
                }
            }
            var tablasituacion = common.leeodbc("SELECT a.nou from [legcon-h] as b inner JOIN [legmae-h] as a ON a.cuil01=b.cuil01 where b.codcon=90 AND (b.fecdde<=date() or b.fecdde is null) AND (b.fechta is null OR b.fechta>date())", coneccion);
            foreach (DataRow renglon in tablasituacion.Rows)
            {
                var personasituacion = Context.Personas.FirstOrDefault(x => x.NOU == Convert.ToInt32(renglon["nou"]));
                if (personasituacion != null)
                {
                    personasituacion.SituacionEspecial = true;
                    Context.Personas.Update(personasituacion);
                }
            }
            Context.SaveChanges();
            return;
        }
        private void SaludosCumple()
        {
            var cumples = Context.Personas.Where(x => x.FechaNacimiento!=null && Convert.ToDateTime(x.FechaNacimiento).Month==DateTime.Today.Month && Convert.ToDateTime(x.FechaNacimiento).Day==DateTime.Today.Day && x.Baja==null && x.Device!=null);
            foreach (var cumple in cumples)
            {
                List<String> lista = new List<string>();
                lista.Add(cumple.Device);
                Envia_Push(lista, "Estimado/a "+cumple.Categoria.Nombre+" "+cumple.Apellido+", "+cumple.Nombres, "En el dia de la fecha, la CGE lo saluda con motivo de celebrarse un aniversario mas de su natalicio.");
            }
        }
        public string Envia_Push(List<string> id, string subtitulo, string texto)
        {
            var httpClient = new HttpClient();
            DAL.Models.Push push = new DAL.Models.Push();
            push.app_id = "9c14eb1e-7d5a-4020-adce-c5f50f747897";
            push.include_player_ids = id;
            DAL.Models.Idiomas idiomaheading = new DAL.Models.Idiomas();
            idiomaheading.en = subtitulo;
            idiomaheading.es = subtitulo;
            push.headings = idiomaheading;
            DAL.Models.Idiomas idiomacontent = new DAL.Models.Idiomas();
            idiomacontent.en = texto;
            idiomacontent.es = texto;
            push.contents = idiomacontent;
            push.android_group = id[0];
            HttpResponseMessage result = httpClient.PostAsync("https://onesignal.com/api/v1/notifications", push.AsJson()).Result;
            string test = result.Headers.ToString();
            return test;
        }
        public void ProcesaRelojes()
        {
            string[] archivos = System.IO.Directory.GetFiles("c:/disco_d/transcge/relojes");
            if (archivos.Length > 0)
            {
                BaseDataAccess db = new BaseDataAccess();
                foreach (string archivo in archivos)
                {
                    StreamReader r = new StreamReader(archivo);
                    string linea = r.ReadLine();
                    while (linea !=null)
                    {
                       DataTable dtLeg =db.GetDataTable("select leg_id,leg_dep_id from haberes..legajos where leg_dni=@dni and leg_organi_anterior<>3 and not exists (select leg_id from personal_civil..legajos_cabecera where leg_nro_documento=@dni)", db.GetParameter("dni", linea.Substring(0, 8)));
                       if (dtLeg.Rows.Count==0)
                        {
                            dtLeg = db.GetDataTable("select leg_id,leg_dep_id from personal_civil..legajos_cabecera where leg_nro_documento=@dni", db.GetParameter("dni", linea.Substring(0, 8)));
                        }
                        if (dtLeg.Rows.Count>0)
                        {
                            DataTable dtCta = db.GetDataTable("select * from haberes..control_tiempo where cta_leg_id = @legid and cta_fecha = @fecha",db.GetParameter("legid",dtLeg.Rows[0]["leg_id"],"fecha",linea.Substring(15, 4) + "-" + linea.Substring(12, 2) + "-" + linea.Substring(9, 2)));
                            if (dtCta.Rows.Count==0)
                            {
                                db.ExecuteNonQuery("insert into haberes..control_tiempo (cta_leg_id,cta_fecha,cta_usu_id,cta_uni_id,cta_raciona,cta_tin_id,cta_dep_id,cta_hor_ini_1,cta_hor_fin_1,cta_hor_ini_2,cta_hor_fin_2,cta_observacion) values (@cta_leg_id,@cta_fecha,0,233,0,28,@cta_dep_id,@cta_hor_ini_1,'__:__','__:__','__:__','')", db.GetParameter("cta_leg_id", dtLeg.Rows[0]["leg_id"], "cta_fecha", linea.Substring(15, 4) + "-" + linea.Substring(12, 2) + "-" + linea.Substring(9, 2), "cta_dep_id", dtLeg.Rows[0]["leg_dep_id"], "cta_hor_ini_1", linea.Substring(20, 5)));

                            }
                            else
                            {
                                if (dtCta.Rows[0]["cta_usu_id"]==DBNull.Value)
                                {
                                    dtCta.Rows[0]["cta_usu_id"] = 0;
                                }
                                if (Convert.ToInt32(dtCta.Rows[0]["cta_usu_id"])>0)
                                {
                                    db.ExecuteNonQuery("update haberes..control_tiempo set cta_hor_ini_1=@hora,cta_usu_id=0 where cta_id=@id", db.GetParameter("hora", linea.Substring(20, 5), "id", dtCta.Rows[0]["cta_id"]));
                                }
                                else if (dtCta.Rows[0]["cta_hor_ini_1"].ToString()=="__:__")
                                {
                                    db.ExecuteNonQuery("update haberes..control_tiempo set cta_hor_ini_1=@hora,cta_usu_id=0 where cta_id=@id", db.GetParameter("hora", linea.Substring(20, 5), "id", dtCta.Rows[0]["cta_id"]));
                                }
                                else if (dtCta.Rows[0]["cta_hor_fin_1"].ToString() == "__:__")
                                {
                                    db.ExecuteNonQuery("update haberes..control_tiempo set cta_hor_fin_1=@hora,cta_usu_id=0 where cta_id=@id", db.GetParameter("hora", linea.Substring(20, 5), "id", dtCta.Rows[0]["cta_id"]));
                                }
                                else if (dtCta.Rows[0]["cta_hor_ini_2"].ToString() == "__:__")
                                {
                                    db.ExecuteNonQuery("update haberes..control_tiempo set cta_hor_ini_2=@hora,cta_usu_id=0 where cta_id=@id", db.GetParameter("hora", linea.Substring(20, 5), "id", dtCta.Rows[0]["cta_id"]));
                                }
                                else if (dtCta.Rows[0]["cta_hor_fin_2"].ToString() == "__:__")
                                {
                                    db.ExecuteNonQuery("update haberes..control_tiempo set cta_hor_fin_2=@hora,cta_usu_id=0 where cta_id=@id", db.GetParameter("hora", linea.Substring(20, 5), "id", dtCta.Rows[0]["cta_id"]));
                                }
                            }
                        }
                       else
                        {
                            DataTable dtCta = db.GetDataTable("select * from sce..control_tiempo_sinLegajos where cts_dni = @dni and cts_fecha = @fecha", db.GetParameter("dni", linea.Substring(0, 8), "fecha", linea.Substring(15, 4) + "-" + linea.Substring(12, 2) + "-" + linea.Substring(9, 2)));
                            if (dtCta.Rows.Count == 0)
                            {
                                db.ExecuteNonQuery("insert into sce..control_tiempo_sinLegajos (cts_dni,cts_fecha,cts_hor_ini_1,cts_hor_fin_1,cts_hor_ini_2,cts_hor_fin_2) values (@cts_dni,@cts_fecha,@cts_hor_ini_1,'__:__','__:__','__:__')", db.GetParameter("cts_dni", linea.Substring(0, 8), "cts_fecha", linea.Substring(15, 4) + "-" + linea.Substring(12, 2) + "-" + linea.Substring(9, 2),  "cts_hor_ini_1", linea.Substring(20, 5)));
                            }
                            else
                            {
                                if (dtCta.Rows[0]["cts_hor_ini_1"].ToString() == "__:__")
                                {
                                    db.ExecuteNonQuery("update sce..control_tiempo_sinLegajos set cts_hor_ini_1=@hora where cts_id=@id", db.GetParameter("hora", linea.Substring(20, 5), "id", dtCta.Rows[0]["cts_id"]));
                                }
                                else if (dtCta.Rows[0]["cts_hor_fin_1"].ToString() == "__:__")
                                {
                                    db.ExecuteNonQuery("update sce..control_tiempo_sinLegajos set cts_hor_fin_1=@hora where cts_id=@id", db.GetParameter("hora", linea.Substring(20, 5), "id", dtCta.Rows[0]["cts_id"]));
                                }
                                else if (dtCta.Rows[0]["cts_hor_ini_2"].ToString() == "__:__")
                                {
                                    db.ExecuteNonQuery("update sce..control_tiempo_sinLegajos set cts_hor_ini_2=@hora where cts_id=@id", db.GetParameter("hora", linea.Substring(20, 5), "id", dtCta.Rows[0]["cts_id"]));
                                }
                                else if (dtCta.Rows[0]["cts_hor_fin_2"].ToString() == "__:__")
                                {
                                    db.ExecuteNonQuery("update sce..control_tiempo_sinLegajos set cts_hor_fin_2=@hora where cts_id=@id", db.GetParameter("hora", linea.Substring(20, 5), "id", dtCta.Rows[0]["cts_id"]));
                                }
                            }
                        }
                        linea = r.ReadLine();
                    }
                    r.Close();
                    r.Dispose();
                    System.IO.File.Delete(archivo);
                }
            }
            return;
        }
    }
}