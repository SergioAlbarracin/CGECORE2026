using System;
using System.Data;
using System.Linq;
using DAL.Models;
using DAL.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MicPersonas20
{
    public class AFIPService
    {
        public MicPersonas20Context Context;
        BaseDataAccess db = new BaseDataAccess();
        public AFIPService(MicPersonas20Context context)
        {
            Context = context;
        }

        public IEnumerable<EventosAFIP> TraeEventosAFIP(string leg_dni, string esadministrador)
        {
            var eventos = new List<EventosAFIP>();
            string sql = "";
            sql += "select 1 as tipo,gan_id as id,'Presentacion Formulario 572' as nombre,'Presentacion Numero '+str(gan_numero_presentacion) as detalle,gan_fecha_presentacion as fecha,isnull(gan_ejercicio,0) as ejercicio,case when gab_id is null then 0 else 1 end as conBinario ";
            sql += "       from presentacion_ganancias_cabecera ";
            sql += "            inner join legajos on gan_leg_id=leg_id ";
            sql += "            left outer join presentacion_ganancias_binarios on gan_id=gab_gan_id ";
            sql += "       where leg_dni=@dni and gan_ejercicio<2020 ";
            DataTable dtLiq = db.GetDataTable(sql, db.GetParameter("dni", Convert.ToInt32(leg_dni)));
            foreach (DataRow drEve in dtLiq.Rows)
            {
                var evento = new EventosAFIP();
                evento.Nombre = (string)drEve["nombre"];
                evento.Detalle = (string)drEve["detalle"];
                evento.Fecha = Convert.ToDateTime(drEve["fecha"]);
                evento.Id = (int)drEve["id"];
                evento.Tipo = (int)drEve["tipo"];
                evento.Ejercicio = (int)drEve["ejercicio"];
                if (Convert.ToInt16(drEve["ConBinario"]) == 1)
                {
                    evento.ConBinario = true;
                }
                else
                {
                    evento.ConBinario = false;
                }
                eventos.Add(evento);
            }
            var f572 = Context.PresentacionesGanancias.Where(x => x.Persona.DNI == Convert.ToInt32(leg_dni) && x.Ejercicio>2019);
            foreach(var presentacion in f572)
            {
                var evento = new EventosAFIP();
                evento.Nombre = "Presentacion Formulario F572";
                evento.Detalle = "Presentacion Numero "+presentacion.NumeroPresentacion.ToString();
                evento.Fecha = presentacion.FechaPresentacion;
                evento.Id = presentacion.Id;
                evento.Tipo = 4;
                evento.Ejercicio = presentacion.Ejercicio;
                if (presentacion.PDF != null)
                {
                    evento.ConBinario = true;
                }
                else
                {
                    evento.ConBinario = false;
                }
                eventos.Add(evento);
            }
            var f649 = Context.CertificacionesGanancias.Where(x => x.Persona.DNI == Convert.ToInt32(leg_dni) && x.Fechabaja==null && (x.LiquidacionId > 0 || x.APagar == 0 || x.Ejercicio==2024 || esadministrador == "True") && x.Ejercicio>0 && x.Ejercicio<=2024);
            foreach (var certificado in f649)
            {
                var evento = new EventosAFIP();
                evento.Fecha = certificado.Hasta;
                evento.Id = certificado.Id;
                evento.Ejercicio = certificado.Ejercicio; ;
                evento.ConBinario = true;
                evento.Nombre = certificado.Descripcion;
                if (certificado.LiquidacionId > 0)
                {
                    evento.Tipo = 2;
                    evento.Detalle = "Formulario F1357 Parcial";
                }
                else if (evento.Ejercicio<2024)
                {
                    evento.Tipo = 3;
                    evento.Detalle = "Formulario F1357 Anual";
                    eventos.Add(evento);
                }
                else
                {
                    evento.Tipo = 3;
                    evento.Detalle = "Formulario F1359 Anual";
                    evento.Nombre = "Ejercicio 2024";
                    eventos.Add(evento);
                }
            }
            return eventos;
        }
        public EventosAFIP Evento(int tipo, int Id)
        {
            string sql = "";
            switch (tipo)
            {
                case 1:
                    sql += "select 1 as tipo,gan_id as id,'Presentacion Formulario 572' as nombre,'Presentacion Numero '+str(gan_numero_presentacion) as detalle,gan_fecha_presentacion as fecha,isnull(gan_ejercicio,0) as ejercicio ";
                    sql += "       from presentacion_ganancias_cabecera ";
                    sql += "            inner join legajos on gan_leg_id=leg_id ";
                    sql += "       where gan_id=@id ";
                    break;
            }
            DataRow drEve = db.GetDataTable(sql, db.GetParameter("id", Id)).Rows[0];
            var evento = new EventosAFIP();
            evento.Nombre = (string)drEve["nombre"];
            evento.Detalle = (string)drEve["detalle"];
            evento.Fecha = Convert.ToDateTime(drEve["fecha"]);
            evento.Id = (int)drEve["id"];
            evento.Tipo = (int)drEve["tipo"];
            evento.Ejercicio = (int)drEve["ejercicio"];
            return evento;
        }
        public string Trae572(int Id)
        {
            string sql = "";
            sql += "select gab_binario ";
            sql += "       from presentacion_ganancias_binarios ";
            sql += "       where gab_gan_id=@gan_id ";
            DataTable dtGan = db.GetDataTable(sql, db.GetParameter("gan_id", Id));
            return Convert.ToBase64String((byte[])dtGan.Rows[0]["gab_binario"]);
        }
        public bool ActualizaAFIPMes(string leg_dni)
        {
            string sql = "";
            sql = "select top 1 liq_ano,liq_periodo,liq_id,leg_id,liq_mes,liq_nombre,liq_fecha_emision from liquidaciones,legajos where liq_til_id=1 and liq_mostrar_recibo=1 and leg_dni=@dni order by liq_periodo desc";
            DataRow drLiq = db.GetDataTable(sql, db.GetParameter("dni", leg_dni)).Rows[0];
            sql = "select top 1 gan_id,gan_numero_presentacion from presentacion_ganancias_cabecera where gan_ejercicio=@ejercicio and gan_leg_id=@leg_id order by gan_numero_presentacion desc";
            DataRow drGan = db.GetDataTable(sql, db.GetParameter("ejercicio", drLiq["liq_ano"], "leg_id", drLiq["leg_id"])).Rows[0];
            sql = "select top 1 vag_ganancia_no_imponible,vag_esposa,vag_hijo,vag_deduccion_especial from personal_civil..valores_ganancias where @periodo between vag_periodo_ini and vag_periodo_fin";
            DataRow drVag = db.GetDataTable(sql, db.GetParameter("periodo", drLiq["liq_periodo"])).Rows[0];
            int liq_id = Convert.ToInt32(drLiq["liq_id"]);
            int gan_id = Convert.ToInt32(drGan["gan_id"]);
            int leg_id = Convert.ToInt32(drLiq["leg_id"]);
            sql = "select sum(case when lir_signo=1 and con_remunerativo_ganancias=1 and con_estado_anterior<>'T' then lir_importe else 0 end) as caf_haberes,sum(case when con_codigo_anterior=500 then lir_importe else 0 end) as caf_aportes,sum(case when con_codigo_anterior=85 then lir_importe else 0 end) as caf_seguros,isnull(sum(case when con_codigo_anterior=940 then lir_importe else 0 end),0) as caf_obra_social,isnull(sum(case when con_codigo_anterior=300 then lir_importe else 0 end)) as caf_pagado,sum(case when con_codigo_anterior=5300 then lir_importe else 0 end) as caf_reintegrado,sum(case when con_codigo_anterior=10 and liq_mes=6 then lir_importe else 0 end) as sac1,sum(case when lir_signo=1 and con_remunerativo_ganancias=1 and liq_mes=@mes and con_estado_anterior<>'T' and con_prorrateo_sac=1 then lir_importe else 0 end) as caf_haberes_mes,sum(case when con_codigo_anterior=940 and liq_mes=@mes then lir_importe else 0 end) as caf_obra_social_mes,sum(case when con_codigo_anterior=500 and liq_mes=@mes and con_estado_anterior<>'T' then lir_importe else 0 end) as caf_aportes_mes,sum(case when lir_signo=1 and con_estado_anterior='T' and con_remunerativo_ganancias=1 then lir_importe/(13-liq_mes)*((@mes-(liq_mes-1))) else 0 end) as caf_no_habituales ";
            sql += "  from liquidaciones ";
            sql += "       inner join liquidaciones_renglones on liq_id=lir_liq_id ";
            sql += "       inner join conceptos on lir_con_id=con_id ";
            sql += "       inner join legajos on lir_leg_id=leg_id ";
            sql += "  where liq_ano=@ejercicio and leg_dni=@dni and liq_til_id in (1,2,3) and liq_mostrar_recibo=1 ";
            DataRow drCaf = db.GetDataTable(sql, db.GetParameter("ejercicio", drLiq["liq_ano"], "dni", leg_dni, "mes", drLiq["liq_mes"])).Rows[0];
            decimal deduccion_especial = Convert.ToDecimal(drVag["vag_deduccion_especial"]) * Convert.ToDecimal(drLiq["liq_mes"]);
            decimal prorrateosac = (Convert.ToDecimal(drCaf["caf_haberes_mes"]) / Convert.ToDecimal(12)) * Convert.ToDecimal(drLiq["liq_mes"]);
            decimal prorrateoossac = (Convert.ToDecimal(drCaf["caf_obra_social_mes"]) / Convert.ToDecimal(12)) * Convert.ToDecimal(drLiq["liq_mes"]);
            decimal prorrateoaportesssac = (Convert.ToDecimal(drCaf["caf_aportes_mes"]) / Convert.ToDecimal(12)) * Convert.ToDecimal(drLiq["liq_mes"]);
            decimal prorrateonohabituales = Convert.ToDecimal(drCaf["caf_no_habituales"]);
            sql = "select isnull(sum(case when gad_tig_id=5 then gad_monto else 0 end),0) as donaciones,isnull(sum(case when gad_tig_id=9 then gad_monto else 0 end),0) as intereses,isnull(sum(case when gad_tig_id=14 then gad_monto else 0 end),0) as otras_deducciones,isnull(sum(case when gad_tig_id=2 then gad_monto else 0 end),0) as medicina_prepaga,isnull(sum(case when gad_tig_id=12 then gad_monto else 0 end),0) as servicio_domestico,isnull(sum(case when gad_tig_id=25 then gad_monto else 0 end),0) as viaticos, ";
            sql += "      isnull(sum(case when gad_tig_id=4 then gad_monto else 0 end),0) as gastos_sepelio,isnull(sum(case when gad_tig_id=10 then gad_monto else 0 end),0) as honorarios_medicos,isnull(sum(case when gad_tig_id=24 then gad_monto else 0 end),0) as alquileres ";
            sql += "  from presentacion_ganancias_deducciones ";
            sql += "  where gad_gan_id=@gan_id ";
            DataRow drGad = db.GetDataTable(sql, db.GetParameter("gan_id", gan_id)).Rows[0];
            sql = "select isnull(sum(gap_ganancia_bruta),0) as remuneraciones_otros_empleadores,isnull(sum(gap_seg_soc),0) as aportes_otros_empleadores,isnull(sum(gap_obra_social),0) as obra_social_otros_empleadores,isnull(sum(gap_retenciones_ganancias),0) as retenciones_otros_empleadores,isnull(sum(gap_sindicato),0) as sindicato_otros_empleadores,max(gae_cuit) as gae_cuit,max(gae_denominacion) as gae_denominacion ";
            sql += "  from presentacion_ganancias_empleadores_aportes ";
            sql += "       inner join presentacion_ganancias_empleadores on gae_id=gap_gae_id ";
            sql += "  where gap_gan_id=@gan_id ";
            DataRow drGap = db.GetDataTable(sql, db.GetParameter("gan_id", gan_id)).Rows[0];
            sql = "select isnull(sum(case when gaf_prt_id in (1,2) then 1+(case when gaf_mes_final>@mes then @mes else gaf_mes_final end-gaf_mes_inicio) else 0 end),0) as esposa,isnull(sum(case when gaf_prt_id in (5,6,15,27) then (1+(case when gaf_mes_final>@mes then @mes else gaf_mes_final end-gaf_mes_inicio))*(gaf_porcentaje/100.00) else 0 end),0) as hijos ";
            sql += "  from presentacion_ganancias_familiares ";
            sql += "  where gaf_gan_id=@gan_id ";
            DataRow drFam = db.GetDataTable(sql, db.GetParameter("gan_id", gan_id, "mes", drLiq["liq_mes"])).Rows[0];
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == Convert.ToInt32(leg_dni));
            var certificado = Context.CertificacionesGanancias.FirstOrDefault(x => x.LegajoId == leg_id && x.LiquidacionId == liq_id);
            if (certificado == null)
            {
                certificado = new CertificacionesGanancias();
            }
            certificado.Desde = Convert.ToDateTime("01/01/" + drLiq["liq_ano"].ToString());
            certificado.Hasta = Convert.ToDateTime(drLiq["liq_fecha_emision"]);
            certificado.Descripcion = Convert.ToString(drLiq["liq_nombre"]);
            certificado.Alquileres = Convert.ToDecimal(drGad["alquileres"]);
            certificado.Aportes = Convert.ToDecimal(drCaf["caf_aportes"]) + prorrateoaportesssac;
            certificado.AportesOtrosEmpleos = Convert.ToDecimal(drGap["aportes_otros_empleadores"]);
            certificado.DeduccionEspecial = deduccion_especial;
            certificado.DeduccionEspecifica = 0;
            certificado.Donaciones = Convert.ToDecimal(drGad["donaciones"]);
            certificado.Ejercicio = Convert.ToInt32(drLiq["liq_ano"]);
            certificado.Esposa = Convert.ToDecimal(drFam["esposa"]) * Convert.ToDecimal(drVag["vag_esposa"]);
            certificado.GastosSepelio = Convert.ToDecimal(drGad["gastos_sepelio"]);
            certificado.Haberes = Convert.ToDecimal(drCaf["caf_haberes"]);
            certificado.Hijos = Convert.ToDecimal(drFam["hijos"]) * Convert.ToDecimal(drVag["vag_hijo"]);
            certificado.HonorariosMedicos = Convert.ToDecimal(drGad["honorarios_medicos"]);
            certificado.Intereses = Convert.ToDecimal(drGad["intereses"]);
            certificado.LegajoId = leg_id;
            certificado.LiquidacionId = liq_id;
            certificado.MedicinaPrepaga = Convert.ToDecimal(drGad["medicina_prepaga"]);
            certificado.ObraSocial = Convert.ToDecimal(drCaf["caf_obra_social"]) + prorrateoossac;
            certificado.ObraSocialOtrosEmpleos = Convert.ToDecimal(drGap["obra_social_otros_empleadores"]);
            certificado.OtrasDeducciones = Convert.ToDecimal(drGad["otras_deducciones"]);
            certificado.OtroEmpleadorCUIT = Convert.ToString(drGap["gae_cuit"]);
            certificado.OtroEmpleadorRazonSocial = Convert.ToString(drGap["gae_denominacion"]);
            certificado.Pagado = Convert.ToDecimal(drCaf["caf_pagado"]);
            certificado.Persona = persona;
            certificado.ProrrateoSAC = prorrateosac;
            certificado.Reintegrado = Convert.ToDecimal(drCaf["caf_reintegrado"]);
            certificado.RemuneracionesOtrosEmpleos = Convert.ToDecimal(drGap["remuneraciones_otros_empleadores"]);
            certificado.RetencionesOtrosEmpleos = Convert.ToDecimal(drGap["retenciones_otros_empleadores"]);
            certificado.RetribucionesNoHabituales = prorrateonohabituales;
            certificado.SAC1 = Convert.ToDecimal(drCaf["sac1"]);
            certificado.Seguros = Convert.ToDecimal(drCaf["caf_seguros"]);
            certificado.ServicioDomestico = Convert.ToDecimal(drGad["servicio_domestico"]);
            certificado.Sindicato = 0;
            certificado.SindicatoOtrosEmpleos = Convert.ToDecimal(drGap["sindicato_otros_empleadores"]);
            certificado.Viaticos = Convert.ToDecimal(drGad["viaticos"]);
            certificado.RemuneracionComputable = certificado.Haberes + certificado.RetribucionesNoHabituales + certificado.ProrrateoSAC + certificado.SAC1 + certificado.RemuneracionesOtrosEmpleos;
            certificado.TotalDeducciones = certificado.Aportes + certificado.ObraSocial + certificado.Sindicato + certificado.AportesOtrosEmpleos + certificado.ObraSocialOtrosEmpleos + certificado.SindicatoOtrosEmpleos + certificado.MedicinaPrepaga + certificado.Seguros + certificado.GastosSepelio + certificado.HonorariosMedicos + certificado.Intereses + certificado.ServicioDomestico + certificado.Alquileres + certificado.Viaticos + certificado.OtrasDeducciones;
            certificado.GananciaNoImponible = Convert.ToDecimal(drVag["vag_ganancia_no_imponible"]) * Convert.ToDecimal(drLiq["liq_mes"]);
            certificado.TotalDeduccionesEspeciales = certificado.DeduccionEspecial + certificado.GananciaNoImponible + certificado.Esposa + certificado.Hijos;
            certificado.GananciaNetaSujetaImpuesto = certificado.RemuneracionComputable - (certificado.TotalDeducciones + certificado.TotalDeduccionesEspeciales);
            if (certificado.GananciaNetaSujetaImpuesto > 0)
            {
                DataRow drTab = db.GetDataTable("select img_periodo_ini,img_periodo_fin,img_monto,img_excedente,img_porcentaje from personal_civil..tabla_ganancias where @periodo between img_periodo_ini and img_periodo_fin and @monto between img_valor_minimo and img_valor_maximo", db.GetParameter("periodo", drLiq["liq_periodo"], "monto", certificado.GananciaNetaSujetaImpuesto)).Rows[0];
                certificado.Alicuota = Convert.ToDecimal(drTab["img_porcentaje"]);
                certificado.GananciaNetaSobreExcedente = certificado.GananciaNetaSujetaImpuesto - Convert.ToDecimal(drTab["img_excedente"]);
                certificado.ValorEscala = certificado.GananciaNetaSobreExcedente * (certificado.Alicuota / Convert.ToDecimal(100));
                certificado.ImpuestoDeterminado = certificado.ValorEscala + Convert.ToDecimal(drTab["img_monto"]);
                if (certificado.Pagado < certificado.ImpuestoDeterminado)
                {
                    certificado.APagar = certificado.ImpuestoDeterminado - certificado.Pagado;
                    certificado.AReintegrar = 0;
                }
                else
                {
                    certificado.AReintegrar = certificado.Pagado - certificado.ImpuestoDeterminado;
                    certificado.APagar = 0;
                }
            }
            if (certificado.Id == 0)
            {
                Context.CertificacionesGanancias.Add(certificado);
            }
            else
            {
                Context.CertificacionesGanancias.Update(certificado);
            }
            Context.SaveChanges();
            return true;
        }
        public bool ActualizaAFIPAnualMilitares(string leg_dni)
        {
            string sql = "";
            sql = "select top 1 liq_ano,liq_periodo,liq_id,leg_id,liq_mes,liq_nombre,liq_fecha_emision from liquidaciones,legajos where liq_til_id=1 and liq_mostrar_recibo=1 and leg_dni=@dni and liq_ano=year(getdate())-1 order by liq_periodo desc";
            DataRow drLiq = db.GetDataTable(sql, db.GetParameter("dni", leg_dni)).Rows[0];
            sql = "select top 1 gan_id,gan_numero_presentacion from presentacion_ganancias_cabecera where gan_ejercicio=@ejercicio and gan_leg_id=@leg_id order by gan_numero_presentacion desc";
            DataTable dTGan = db.GetDataTable(sql, db.GetParameter("ejercicio", drLiq["liq_ano"], "leg_id", drLiq["leg_id"]));
            sql = "select top 1 vag_ganancia_no_imponible,vag_esposa,vag_hijo,vag_deduccion_especial from personal_civil..valores_ganancias where @periodo between vag_periodo_ini and vag_periodo_fin";
            DataRow drVag = db.GetDataTable(sql, db.GetParameter("periodo", drLiq["liq_periodo"])).Rows[0];
            int liq_id = Convert.ToInt32(drLiq["liq_id"]);
            int leg_id = Convert.ToInt32(drLiq["leg_id"]);
            decimal alicuota = 1;
            var certificado = Context.CertificacionesGanancias.FirstOrDefault(x => x.LegajoId == leg_id && x.LiquidacionId == 0 && x.Ejercicio == Convert.ToInt32(drLiq["liq_ano"]));
            if (certificado == null)
            {
                certificado = new CertificacionesGanancias();
            }
            if (dTGan.Rows.Count > 0)
            {
                DataRow drGan = dTGan.Rows[0];
                int gan_id = Convert.ToInt32(drGan["gan_id"]);
                sql = "select isnull(sum(case when gad_tig_id=5 then gad_monto else 0 end),0) as donaciones,";
                sql += "       isnull(sum(case when gad_tig_id=9 then gad_monto else 0 end),0) as intereses,";
                sql += "        isnull(sum(case when gad_tig_id=14 then gad_monto else 0 end),0) as otras_deducciones,";
                sql += "        isnull(sum(case when gad_tig_id=2 then gad_monto else 0 end),0) as medicina_prepaga,";
                sql += "        isnull(sum(case when gad_tig_id=12 then gad_monto else 0 end),0) as servicio_domestico,";
                sql += "        isnull(sum(case when gad_tig_id=25 then gad_monto else 0 end),0) as viaticos, ";
                sql += "        isnull(sum(case when gad_tig_id=4 then gad_monto else 0 end),0) as gastos_sepelio,";
                sql += "        isnull(sum(case when gad_tig_id=10 then gad_monto else 0 end),0) as honorarios_medicos,";
                sql += "        isnull(sum(case when gad_tig_id=24 then gad_monto else 0 end),0) as alquileres,";
                sql += "        isnull(sum(case when gad_tig_id=13 then gad_monto else 0 end),0) as pagocuenta,";
                sql += "        isnull(sum(case when gad_tig_id=3 then gad_monto else 0 end),0) as seguros,";
                sql += "        isnull(sum(case when gad_tig_id=31 then gad_monto else 0 end),0) as segurosmixtos,";
                sql += "        isnull(sum(case when gad_tig_id=32 then gad_monto else 0 end),0) as segurosretiroprivado,";
                sql += "        isnull(sum(case when gad_tig_id=26 then gad_monto else 0 end),0) as indumentaria ";
                sql += "  from presentacion_ganancias_deducciones ";
                sql += "  where gad_gan_id=@gan_id ";
                DataRow drGad = db.GetDataTable(sql, db.GetParameter("gan_id", gan_id)).Rows[0];
                sql = "select isnull(sum(gap_ganancia_bruta),0) as remuneraciones_otros_empleadores,isnull(sum(gap_seg_soc),0) as aportes_otros_empleadores,isnull(sum(gap_obra_social),0) as obra_social_otros_empleadores,isnull(sum(gap_retenciones_ganancias),0) as retenciones_otros_empleadores,isnull(sum(gap_sindicato),0) as sindicato_otros_empleadores,max(gae_cuit) as gae_cuit,max(gae_denominacion) as gae_denominacion,isnull(sum(gap_sac),0) as sac ";
                sql += "  from presentacion_ganancias_empleadores_aportes ";
                sql += "       inner join presentacion_ganancias_empleadores on gae_id=gap_gae_id ";
                sql += "  where gap_gan_id=@gan_id ";
                DataRow drGap = db.GetDataTable(sql, db.GetParameter("gan_id", gan_id)).Rows[0];
                sql = "select isnull(sum(case when gaf_prt_id in (1,2) then 1+(case when gaf_mes_final>@mes then @mes else gaf_mes_final end-gaf_mes_inicio) else 0 end),0) as esposa,isnull(sum(case when gaf_prt_id in (3,5,6,15,27) then (1+(case when gaf_mes_final>@mes then @mes else gaf_mes_final end-gaf_mes_inicio))*(gaf_porcentaje/100.00) else 0 end),0) as hijos ";
                sql += "  from presentacion_ganancias_familiares ";
                sql += "  where gaf_gan_id=@gan_id ";
                DataRow drFam = db.GetDataTable(sql, db.GetParameter("gan_id", gan_id, "mes", drLiq["liq_mes"])).Rows[0];
                sql = "select isnull(sum(1+gam_mes_fin-gam_mes_ini),0) as patagonica ";
                sql += "  from presentacion_ganancias_deducciones ";
                sql += "       inner join presentacion_ganancias_deducciones_periodos on gad_id=gam_gad_id ";
                sql += "  where gad_gan_id=@gan_id and gad_tig_id=30";
                DataRow drPat = db.GetDataTable(sql, db.GetParameter("gan_id", gan_id)).Rows[0];
                if (Convert.ToDecimal(drPat["patagonica"]) >= 6)
                {
                    alicuota = Convert.ToDecimal(1.22);
                }
                certificado.Alquileres = Convert.ToDecimal(drGad["alquileres"]);
                certificado.AportesOtrosEmpleos = Convert.ToDecimal(drGap["aportes_otros_empleadores"]);
                certificado.Donaciones = Convert.ToDecimal(drGad["donaciones"]);
                certificado.Esposa = Convert.ToDecimal(drFam["esposa"]) * Convert.ToDecimal(drVag["vag_esposa"]) * alicuota;
                certificado.GastosSepelio = Convert.ToDecimal(drGad["gastos_sepelio"]);
                certificado.Hijos = Convert.ToDecimal(drFam["hijos"]) * Convert.ToDecimal(drVag["vag_hijo"]) * alicuota;
                certificado.HonorariosMedicos = Convert.ToDecimal(drGad["honorarios_medicos"]);
                certificado.Intereses = Convert.ToDecimal(drGad["intereses"]);
                certificado.MedicinaPrepaga = Convert.ToDecimal(drGad["medicina_prepaga"]);
                certificado.ObraSocialOtrosEmpleos = Convert.ToDecimal(drGap["obra_social_otros_empleadores"]);
                certificado.OtrasDeducciones = Convert.ToDecimal(drGad["otras_deducciones"]);
                certificado.Indumentaria = Convert.ToDecimal(drGad["indumentaria"]);
                certificado.OtroEmpleadorCUIT = Convert.ToString(drGap["gae_cuit"]);
                certificado.OtroEmpleadorRazonSocial = Convert.ToString(drGap["gae_denominacion"]);
                certificado.PagoACuenta = Convert.ToDecimal(drGad["pagocuenta"]);
                certificado.RemuneracionesOtrosEmpleos = Convert.ToDecimal(drGap["remuneraciones_otros_empleadores"]) + Convert.ToDecimal(drGap["sac"]);
                certificado.RetencionesOtrosEmpleos = Convert.ToDecimal(drGap["retenciones_otros_empleadores"]);
                certificado.SegurosMixtos = Convert.ToDecimal(drGad["segurosmixtos"]);
                certificado.SegurosRetiroPrivado = Convert.ToDecimal(drGad["segurosretiroprivado"]);
                certificado.ServicioDomestico = Convert.ToDecimal(drGad["servicio_domestico"]);
                certificado.SindicatoOtrosEmpleos = Convert.ToDecimal(drGap["sindicato_otros_empleadores"]);
                certificado.Viaticos = Convert.ToDecimal(drGad["viaticos"]);
                certificado.Seguros = Convert.ToDecimal(drGad["seguros"]);
            }
            else
            {
                certificado.Alquileres = 0;
                certificado.AportesOtrosEmpleos = 0;
                certificado.Donaciones = 0;
                certificado.Esposa = 0;
                certificado.GastosSepelio = 0;
                certificado.Hijos = 0;
                certificado.HonorariosMedicos = 0;
                certificado.Intereses = 0;
                certificado.MedicinaPrepaga = 0;
                certificado.ObraSocialOtrosEmpleos = 0;
                certificado.OtrasDeducciones = 0;
                certificado.Indumentaria = 0;
                certificado.OtroEmpleadorCUIT = "";
                certificado.OtroEmpleadorRazonSocial = "";
                certificado.PagoACuenta = 0;
                certificado.RemuneracionesOtrosEmpleos = 0;
                certificado.RetencionesOtrosEmpleos = 0;
                certificado.SegurosMixtos = 0;
                certificado.SegurosRetiroPrivado = 0;
                certificado.ServicioDomestico = 0;
                certificado.SindicatoOtrosEmpleos = 0;
                certificado.Viaticos = 0;
                certificado.Seguros = 0;
            }
            sql = "select sum(tog_intereses_hipotecarios) as intereses,sum(tog_seguros) as seguros,sum(tog_alquileres) as alquileres,sum(tog_personal_domestico) as domestico,sum(tog_porcentaje_iaf/100.0000) as porcentajeiaf,sum(tog_donaciones/100.0000) as donaciones,sum(tog_gastos_medicos/100.0000) as medicos from personal_civil..topes_ganancias where tog_periodo between @desde and @hasta";
            DataRow drTop = db.GetDataTable(sql, db.GetParameter("desde", Convert.ToInt32(drLiq["liq_ano"].ToString() + "01"), "hasta", Convert.ToInt32(drLiq["liq_ano"].ToString() + "12"))).Rows[0];
            sql = "select sum(case when (lir_signo=1 and con_remunerativo_ganancias=1) or (con_signo=2 and con_cargo_ganancias=1) then case when con_signo=1 then lir_importe else lir_importe*-1 end else 0 end) as caf_haberes,";
            sql += "       sum(case when con_codigo_anterior in (500,83) then lir_importe else 0 end) as caf_aportes,";
            sql += "       sum(case when con_codigo_anterior=85 then lir_importe else 0 end) as caf_seguros,";
            sql += "       sum(case when con_codigo_anterior=940 then lir_importe else 0 end) as caf_obra_social,";
            sql += "       isnull(sum(case when con_codigo_anterior=300 and con_estado_anterior='' then lir_importe else 0 end),0) as caf_pagado,";
            sql += "       sum(case when con_codigo_anterior=5300 and con_estado_anterior='' then lir_importe else 0 end) as caf_reintegrado,";
            sql += "       sum(case when con_codigo_anterior=10 and con_estado_anterior='' and liq_mes=6 then lir_importe else 0 end) as sac1,";
            sql += "       sum(case when con_codigo_anterior=10 and con_estado_anterior='' and liq_mes=12 then lir_importe else 0 end) as sac2,";
            sql += "       sum(case when lir_signo=1 and con_prorrateo_sac=1 and liq_mes=@mes and con_estado_anterior<>'T' then lir_importe else 0 end) as caf_haberes_mes,";
            sql += "       sum(case when con_codigo_anterior=940 and liq_mes=@mes then lir_importe else 0 end) as caf_obra_social_mes,";
            sql += "       sum(case when con_codigo_anterior=500 and liq_mes=@mes and con_estado_anterior<>'T' then lir_importe else 0 end) as caf_aportes_mes,";
            sql += "       sum(case when lir_signo=1 and con_estado_anterior='T' and con_remunerativo_ganancias=1 then lir_importe/(13-liq_mes)*((@mes-(liq_mes-1))) else 0 end) as caf_no_habituales, ";
            sql += "       isnull(sum(case when con_codigo_anterior=73 then lir_importe else 0 end),0) as antartico ";
            sql += "  from liquidaciones ";
            sql += "       inner join liquidaciones_renglones on liq_id=lir_liq_id ";
            sql += "       inner join conceptos on lir_con_id=con_id ";
            sql += "       inner join legajos on lir_leg_id=leg_id ";
            sql += "  where liq_ano=@ejercicio and leg_dni=@dni and liq_til_id in (1,2,3) and liq_mostrar_recibo=1 ";
            DataRow drCaf = db.GetDataTable(sql, db.GetParameter("ejercicio", drLiq["liq_ano"], "dni", leg_dni, "mes", drLiq["liq_mes"])).Rows[0];
            sql = "select isnull(sum(case when con_codigo_anterior=300 then lir_importe else 0 end),0) as caf_pagado,isnull(sum(case when con_codigo_anterior=5300 then lir_importe else 0 end),0) as caf_reintegrado ";
            sql += "  from liquidaciones ";
            sql += "       inner join liquidaciones_renglones on liq_id=lir_liq_id ";
            sql += "       inner join conceptos on lir_con_id=con_id ";
            sql += "       inner join legajos on lir_leg_id=leg_id ";
            sql += "  where liq_ano=@ejercicio+1 and leg_dni=@dni and liq_til_id in (1,2,3) and liq_mostrar_recibo=1 and con_codigo_anterior in (300,5300) and con_estado_anterior='T' ";
            DataRow drEje = db.GetDataTable(sql, db.GetParameter("ejercicio", drLiq["liq_ano"], "dni", leg_dni, "mes", drLiq["liq_mes"])).Rows[0];
            decimal deduccion_especial = Convert.ToDecimal(drVag["vag_deduccion_especial"]) * Convert.ToDecimal(drLiq["liq_mes"]);
            decimal prorrateosac = 0;
            decimal prorrateoossac = 0;
            decimal prorrateoaportesssac = 0;
            decimal prorrateonohabituales = 0;
            var persona = Context.Personas.FirstOrDefault(x => x.DNI == Convert.ToInt32(leg_dni));
            certificado.Seguros = certificado.Seguros + Convert.ToDecimal(drCaf["caf_seguros"]);
            certificado.Desde = Convert.ToDateTime("01/01/" + drLiq["liq_ano"].ToString());
            certificado.Hasta = Convert.ToDateTime("12/31/" + drLiq["liq_ano"].ToString());
            certificado.Descripcion = "Ejercicio " + drLiq["liq_ano"].ToString();
            certificado.Aportes = Convert.ToDecimal(drCaf["caf_aportes"]) + prorrateoaportesssac;
            certificado.DeduccionEspecial = deduccion_especial * alicuota;
            certificado.DeduccionEspecifica = 0;
            certificado.Ejercicio = Convert.ToInt32(drLiq["liq_ano"]);
            certificado.Haberes = Convert.ToDecimal(drCaf["caf_haberes"]);
            certificado.LegajoId = leg_id;
            certificado.LiquidacionId = 0;
            certificado.ObraSocial = Convert.ToDecimal(drCaf["caf_obra_social"]) + prorrateoossac;
            certificado.Pagado = Convert.ToDecimal(drCaf["caf_pagado"]) + Convert.ToDecimal(drEje["caf_pagado"]);
            certificado.Persona = persona;
            certificado.ProrrateoSAC = prorrateosac;
            certificado.Reintegrado = Convert.ToDecimal(drCaf["caf_reintegrado"]) + Convert.ToDecimal(drEje["caf_reintegrado"]);
            certificado.RetribucionesNoHabituales = prorrateonohabituales;
            certificado.SAC1 = Convert.ToDecimal(drCaf["sac1"]);
            certificado.SAC2 = Convert.ToDecimal(drCaf["sac2"]);
            certificado.Sindicato = 0;
            certificado.RemuneracionComputable = certificado.Haberes + certificado.RetribucionesNoHabituales + certificado.ProrrateoSAC + certificado.SAC1 + certificado.SAC2 + certificado.RemuneracionesOtrosEmpleos;
            if (certificado.Intereses > Convert.ToDecimal(drTop["intereses"]))
            {
                certificado.Intereses = Convert.ToDecimal(drTop["intereses"]);
            }
            if (certificado.Seguros > Convert.ToDecimal(drTop["seguros"]))
            {
                certificado.Seguros = Convert.ToDecimal(drTop["seguros"]);
            }
            if (certificado.SegurosMixtos > Convert.ToDecimal(drTop["seguros"]))
            {
                certificado.SegurosMixtos = Convert.ToDecimal(drTop["seguros"]);
            }
            if (certificado.SegurosRetiroPrivado > Convert.ToDecimal(drTop["seguros"]))
            {
                certificado.SegurosRetiroPrivado = Convert.ToDecimal(drTop["seguros"]);
            }
            if (certificado.Alquileres > Convert.ToDecimal(drTop["alquileres"]))
            {
                certificado.Alquileres = Convert.ToDecimal(drTop["alquileres"]);
            }
            if (certificado.ServicioDomestico > Convert.ToDecimal(drTop["domestico"]))
            {
                certificado.ServicioDomestico = Convert.ToDecimal(drTop["domestico"]);
            }
            certificado.Subtotal = certificado.Haberes + certificado.RetribucionesNoHabituales + certificado.SAC1 + certificado.SAC2 + certificado.RemuneracionesOtrosEmpleos - (certificado.Indumentaria + certificado.Aportes + certificado.ObraSocial + certificado.Seguros + certificado.SegurosMixtos + certificado.SegurosRetiroPrivado + certificado.Intereses + certificado.ServicioDomestico + certificado.Viaticos + certificado.Alquileres + certificado.OtrasDeducciones + certificado.AportesOtrosEmpleos + certificado.ObraSocialOtrosEmpleos + certificado.SindicatoOtrosEmpleos);
            if (certificado.Donaciones > certificado.Subtotal * Convert.ToDecimal(drTop["donaciones"]))
            {
                certificado.Donaciones = certificado.Subtotal * Convert.ToDecimal(drTop["donaciones"]);
            }
            if (certificado.MedicinaPrepaga > certificado.Subtotal * Convert.ToDecimal(drTop["medicos"]));
            {
                certificado.MedicinaPrepaga = certificado.Subtotal * Convert.ToDecimal(drTop["medicos"]);
            }
            if (certificado.HonorariosMedicos > certificado.Subtotal * Convert.ToDecimal(drTop["medicos"]))
            {
                certificado.HonorariosMedicos = certificado.Subtotal * Convert.ToDecimal(drTop["medicos"]);
            }
            certificado.TotalDeducciones = certificado.Aportes + certificado.ObraSocial + certificado.Sindicato + certificado.AportesOtrosEmpleos + certificado.ObraSocialOtrosEmpleos + certificado.SindicatoOtrosEmpleos + certificado.MedicinaPrepaga + certificado.Seguros + certificado.SegurosMixtos + certificado.SegurosRetiroPrivado + certificado.GastosSepelio + certificado.HonorariosMedicos + certificado.Intereses + certificado.ServicioDomestico + certificado.Alquileres + certificado.Viaticos + certificado.OtrasDeducciones + certificado.Indumentaria + certificado.Donaciones;
            certificado.GananciaNoImponible = Convert.ToDecimal(drVag["vag_ganancia_no_imponible"]) * Convert.ToDecimal(drLiq["liq_mes"]) * alicuota;
            certificado.TotalDeduccionesEspeciales = certificado.DeduccionEspecial + certificado.GananciaNoImponible + certificado.Esposa + certificado.Hijos;
            certificado.GananciaNetaSujetaImpuesto = certificado.RemuneracionComputable - (certificado.TotalDeducciones + certificado.TotalDeduccionesEspeciales);
            if (certificado.GananciaNetaSujetaImpuesto > 0)
            {
                DataRow drTab = db.GetDataTable("select img_periodo_ini,img_periodo_fin,img_monto,img_excedente,img_porcentaje from personal_civil..tabla_ganancias where @periodo between img_periodo_ini and img_periodo_fin and @monto between img_valor_minimo and img_valor_maximo", db.GetParameter("periodo", drLiq["liq_periodo"], "monto", certificado.GananciaNetaSujetaImpuesto)).Rows[0];
                certificado.Alicuota = Convert.ToDecimal(drTab["img_porcentaje"]);
                certificado.GananciaNetaSobreExcedente = certificado.GananciaNetaSujetaImpuesto - Convert.ToDecimal(drTab["img_excedente"]);
                certificado.ValorEscala = certificado.GananciaNetaSobreExcedente * (certificado.Alicuota / Convert.ToDecimal(100));
                certificado.ImpuestoDeterminado = certificado.ValorEscala + Convert.ToDecimal(drTab["img_monto"]);
                certificado.ImpuestoRetenido = (certificado.Pagado - certificado.Reintegrado) + certificado.RetencionesOtrosEmpleos;
                if (certificado.PagoACuenta > certificado.ImpuestoDeterminado)
                {
                    certificado.PagoACuenta = certificado.ImpuestoDeterminado;
                }
                decimal saldo = certificado.ImpuestoDeterminado - (certificado.ImpuestoRetenido + certificado.PagoACuenta);
                if (saldo != 0 && Convert.ToDecimal(drCaf["antartico"]) > 0)
                {
                    certificado.RemuneracionComputable = certificado.RemuneracionComputable - saldo;
                    certificado.ImpuestoDeterminado = certificado.ImpuestoDeterminado - saldo;
                    certificado.GananciaNetaSujetaImpuesto = certificado.GananciaNetaSujetaImpuesto - saldo;
                    certificado.GananciaNetaSobreExcedente = certificado.GananciaNetaSobreExcedente - saldo;
                    saldo = 0;
                }
                if (saldo > -1 && saldo < 1)
                {
                    certificado.ImpuestoRetenido = certificado.ImpuestoRetenido + saldo;
                    saldo = 0;
                }
                if (saldo > -500 && saldo < 500 && saldo != 0)
                {
                    certificado.ObraSocial = certificado.ObraSocial + 40;
                    certificado.TotalDeducciones = certificado.TotalDeducciones + 40;
                    certificado.ImpuestoDeterminado = certificado.ImpuestoDeterminado - saldo;
                    saldo = 0;
                }
                certificado.APagar = saldo;
                if (saldo > 0)
                {
                    certificado.AReintegrar = 0;
                }
                else
                {
                    certificado.AReintegrar = saldo * -1;
                }
            }
            else
            {
                certificado.Alicuota = 0;
                certificado.GananciaNetaSobreExcedente = 0;
                certificado.ValorEscala = 0;
                certificado.ImpuestoDeterminado = 0;
                certificado.ImpuestoRetenido = 0;
                certificado.APagar = 0;
                certificado.AReintegrar = 0;
            }
            if (certificado.Id == 0)
            {
                Context.CertificacionesGanancias.Add(certificado);
            }
            else
            {
                Context.CertificacionesGanancias.Update(certificado);
            }
            Context.SaveChanges();
            return true;
        }
        public bool ActualizaAFIPAnualCiviles(string leg_dni)
        {
            string sql = "";
            sql = "select top 1 liq_ano,liq_periodo,liq_id,leg_id,liq_mes,liq_nombre,liq_fecha_emision from liquidaciones,legajos where liq_til_id=1 and liq_mostrar_recibo=1 and leg_dni=@dni and liq_ano=year(getdate())-1 order by liq_periodo desc";
            DataRow drLiq = db.GetDataTable(sql, db.GetParameter("dni", leg_dni)).Rows[0];
            sql = "select caf_id, caf_haberes, caf_aportes, caf_seguros, caf_obra_social, caf_subtotal, caf_donaciones, caf_impuesto_determinado, caf_pagado, caf_a_pagar, caf_a_reintegrar, caf_deduccion_especial, ";
            sql += "             caf_deduccion_especifica, caf_esposa, caf_ganancia_neta, caf_ganancia_neta_sobre_excedente, caf_ganancia_neta_sujeta_impuestos, caf_ganancia_no_imponible, caf_hijos, caf_intereses, ";
            sql += "             caf_medicina_prepaga, caf_otras_deducciones, caf_reintegrado, caf_servicio_domestico, caf_total_deducciones, caf_valor_escala, caf_viaticos, caf_liq_id, caf_leg_id, caf_cau_id, ";
            sql += "             caf_total_deducciones_especiales, caf_lih_id, caf_honorarios_medicos, caf_remuneraciones_otros_empleos, caf_aportes_otros_empleos, caf_obra_social_otros_empleos, caf_ejercicio, caf_pago_a_cuenta, ";
            sql += "             caf_otras_cargas, caf_gastos_sepelio, caf_cuil, caf_sac_1, caf_remuneracion_computable, caf_prorrateo_SAC, caf_porcentaje, caf_sindicato_otros_empleos, caf_alquileres, caf_exento_otros_empleos, ";
            sql += "             caf_retenciones_otros_empleos, caf_tipo, isnull(caf_agente_retencion_cuit,'') as caf_agente_retencion_cuit, isnull(caf_agente_retencion_denominacion,'') as caf_agente_retencion_denominacion, caf_a_descontar, caf_doc_id, caf_dni, caf_bruto_mes, caf_deduccion_patagonica, caf_sac_2, ";
            sql += "             caf_sindicato, caf_retribuciones_no_habituales, caf_indumentaria ";
            sql += " from personal_civil..certificados_ganancias_afip ";
            sql += "      inner join personal_civil..legajos_cabecera on caf_leg_id=leg_id ";
            sql += "  where caf_ejercicio=@ejercicio and caf_liq_id=0 and leg_nro_documento=@dni ";
            DataTable dtCaf = db.GetDataTable(sql, db.GetParameter("ejercicio", drLiq["liq_ano"], "dni", leg_dni, "mes", drLiq["liq_mes"]));
            if (dtCaf.Rows.Count > 0)
            {
                DataRow drCaf = dtCaf.Rows[0];
                sql = "select sum(case when liq_mes=6 then lir_importe else 0 end) as sac_1,sum(case when liq_mes=12 then lir_importe else 0 end) as sac_2 from personal_civil..liquidaciones_renglones inner join personal_civil..legajos_cabecera on lir_leg_id=leg_id inner join personal_civil..liquidaciones on lir_liq_id=liq_id where liq_ano=@ejercicio and liq_mes in (6,12) and liq_til_id=3 and lir_signo=1 and leg_nro_documento=@dni";
                DataRow drSac = db.GetDataTable(sql, db.GetParameter("ejercicio", drLiq["liq_ano"], "dni", leg_dni, "mes", drLiq["liq_mes"])).Rows[0];
                sql = "select isnull(sum(case when con_codigo=300 then lir_importe else 0 end),0) as con300,isnull(sum(case when con_codigo=5300 then lir_importe else 0 end),0) as con5300 from personal_civil..liquidaciones_renglones inner join personal_civil..legajos_cabecera on lir_leg_id=leg_id inner join personal_civil..liquidaciones on lir_liq_id=liq_id inner join personal_civil..conceptos on lir_con_id=con_id where liq_ano=@ejercicio+1 and liq_mes=5 and liq_til_id=1 and con_codigo in (5300,300) and con_estado='T' and leg_nro_documento=@dni";
                DataRow drMay = db.GetDataTable(sql, db.GetParameter("ejercicio", drLiq["liq_ano"], "dni", leg_dni, "mes", drLiq["liq_mes"])).Rows[0];
                int leg_id = Convert.ToInt32(drLiq["leg_id"]);
                var certificado = Context.CertificacionesGanancias.FirstOrDefault(x => x.Persona.DNI == Convert.ToInt64(leg_dni) && x.LiquidacionId == 0 && x.Ejercicio == Convert.ToInt32(drLiq["liq_ano"]));
                if (certificado == null)
                {
                    certificado = new CertificacionesGanancias();
                }
                certificado.Desde = Convert.ToDateTime("01/01/" + drLiq["liq_ano"].ToString());
                certificado.Hasta = Convert.ToDateTime("12/31/" + drLiq["liq_ano"].ToString());
                certificado.Descripcion = "Ejercicio " + drLiq["liq_ano"].ToString();
                certificado.Alquileres = Convert.ToDecimal(drCaf["caf_alquileres"]);
                certificado.Aportes = Convert.ToDecimal(drCaf["caf_aportes"]);
                certificado.AportesOtrosEmpleos = Convert.ToDecimal(drCaf["caf_aportes_otros_empleos"]);
                certificado.DeduccionEspecial = Convert.ToDecimal(drCaf["caf_deduccion_especial"]);
                certificado.DeduccionEspecifica = 0;
                certificado.Donaciones = Convert.ToDecimal(drCaf["caf_donaciones"]);
                certificado.Ejercicio = Convert.ToInt32(drLiq["liq_ano"]);
                certificado.Esposa = Convert.ToDecimal(drCaf["caf_esposa"]);
                certificado.GastosSepelio = Convert.ToDecimal(drCaf["caf_gastos_sepelio"]);
                certificado.Haberes = Convert.ToDecimal(drCaf["caf_haberes"]);
                certificado.Hijos = Convert.ToDecimal(drCaf["caf_hijos"]);
                certificado.HonorariosMedicos = Convert.ToDecimal(drCaf["caf_honorarios_medicos"]);
                certificado.Intereses = Convert.ToDecimal(drCaf["caf_intereses"]);
                certificado.LegajoId = leg_id;
                certificado.LiquidacionId = 0;
                certificado.MedicinaPrepaga = Convert.ToDecimal(drCaf["caf_medicina_prepaga"]);
                certificado.ObraSocial = Convert.ToDecimal(drCaf["caf_obra_social"]);
                certificado.ObraSocialOtrosEmpleos = Convert.ToDecimal(drCaf["caf_obra_social_otros_empleos"]);
                certificado.OtrasDeducciones = Convert.ToDecimal(drCaf["caf_otras_deducciones"]);
                certificado.OtroEmpleadorCUIT = Convert.ToString(drCaf["caf_agente_retencion_cuit"]);
                certificado.OtroEmpleadorRazonSocial = Convert.ToString(drCaf["caf_agente_retencion_denominacion"]);
                certificado.PagoACuenta = Convert.ToDecimal(drCaf["caf_pago_a_cuenta"]);
                certificado.Pagado = Convert.ToDecimal(drCaf["caf_pagado"]) + Convert.ToDecimal(drMay["con300"]);
                var persona = Context.Personas.FirstOrDefault(x => x.DNI == Convert.ToInt32(leg_dni));
                certificado.Persona = persona;
                certificado.ProrrateoSAC = 0;
                certificado.Reintegrado = Convert.ToDecimal(drCaf["caf_reintegrado"]) - Convert.ToDecimal(drMay["con5300"]);
                certificado.RemuneracionesOtrosEmpleos = Convert.ToDecimal(drCaf["caf_remuneraciones_otros_empleos"]);
                certificado.RetencionesOtrosEmpleos = Convert.ToDecimal(drCaf["caf_retenciones_otros_empleos"]);
                certificado.RetribucionesNoHabituales = Convert.ToDecimal(drCaf["caf_retribuciones_no_habituales"]);
                certificado.SAC1 = Convert.ToDecimal(drSac["sac_1"]);
                certificado.SAC2 = Convert.ToDecimal(drSac["sac_2"]);
                certificado.Seguros = Convert.ToDecimal(drCaf["caf_seguros"]);
                certificado.ServicioDomestico = Convert.ToDecimal(drCaf["caf_servicio_domestico"]);
                certificado.Sindicato = Convert.ToDecimal(drCaf["caf_sindicato"]);
                certificado.SindicatoOtrosEmpleos = Convert.ToDecimal(drCaf["caf_sindicato_otros_empleos"]);
                certificado.Viaticos = Convert.ToDecimal(drCaf["caf_viaticos"]);
                certificado.RemuneracionComputable = certificado.Haberes + certificado.RetribucionesNoHabituales + certificado.ProrrateoSAC + certificado.SAC1 + certificado.SAC2 + certificado.RemuneracionesOtrosEmpleos;
                certificado.TotalDeducciones = certificado.Aportes + certificado.ObraSocial + certificado.Sindicato + certificado.AportesOtrosEmpleos + certificado.ObraSocialOtrosEmpleos + certificado.SindicatoOtrosEmpleos + certificado.MedicinaPrepaga + certificado.Seguros + certificado.GastosSepelio + certificado.HonorariosMedicos + certificado.Intereses + certificado.ServicioDomestico + certificado.Alquileres + certificado.Viaticos + certificado.OtrasDeducciones;
                certificado.GananciaNoImponible = Convert.ToDecimal(drCaf["caf_ganancia_no_imponible"]);
                certificado.TotalDeduccionesEspeciales = certificado.DeduccionEspecial + certificado.GananciaNoImponible + certificado.Esposa + certificado.Hijos;
                certificado.GananciaNetaSujetaImpuesto = certificado.RemuneracionComputable - (certificado.TotalDeducciones + certificado.TotalDeduccionesEspeciales);
                certificado.Alicuota = Convert.ToDecimal(drCaf["caf_porcentaje"]);
                certificado.GananciaNetaSobreExcedente = Convert.ToDecimal(drCaf["caf_ganancia_neta_sobre_excedente"]);
                certificado.ValorEscala = Convert.ToDecimal(drCaf["caf_valor_escala"]);
                certificado.ImpuestoDeterminado = Convert.ToDecimal(drCaf["caf_impuesto_determinado"]);
                certificado.ImpuestoRetenido = certificado.Pagado - certificado.Reintegrado;
                if (certificado.PagoACuenta > certificado.ImpuestoDeterminado)
                {
                    certificado.PagoACuenta = certificado.ImpuestoDeterminado;
                }
                decimal saldo = certificado.ImpuestoDeterminado - (certificado.ImpuestoRetenido + certificado.PagoACuenta);
                if (saldo > 0)
                {
                    certificado.APagar = saldo;
                    certificado.AReintegrar = 0;
                }
                else
                {
                    certificado.AReintegrar = saldo * -1;
                    certificado.APagar = 0;
                }
                if (saldo > -1 && saldo < 1)
                {
                    certificado.ImpuestoRetenido = certificado.ImpuestoRetenido + saldo;
                    saldo = 0;
                }
                if (certificado.Id == 0)
                {
                    Context.CertificacionesGanancias.Add(certificado);
                }
                else
                {
                    Context.CertificacionesGanancias.Update(certificado);
                }
                Context.SaveChanges();
            }
            return true;
        }
        public CertificacionesGanancias CalculaGanancias4taCategoria(int dni, int periodo, LiquidacionesMensuales liquidacion, int ejercicio, int mes, int periodoinicial, int periodosac1, int periodosac2, ValoresGanancias valores, TopesGanancias tope, List<TablaGanancias> tablames,bool anual,List<LiquidacionesRenglones> deduccionesespeciales)
        {
            var presentacion = Context.PresentacionesGanancias.OrderByDescending(x => x.NumeroPresentacion).FirstOrDefault(x => x.Persona.DNI == dni && x.Ejercicio == ejercicio);
            decimal alicuota = 1;
            var certificado = new CertificacionesGanancias();
            if (presentacion != null)
            {
                var deducciones = Context.PresentacionesGananciasDeducciones.Where(x => x.Cabecera.Id == presentacion.Id);
                if (deducciones.Count() > 0)
                {
                    certificado.Donaciones = deducciones.Where(x => x.Concepto.Id == 3).Sum(x => x.Importe);
                    certificado.Intereses = deducciones.Where(x => x.Concepto.Id == 4).Sum(x => x.Importe);
                    certificado.OtrasDeducciones = deducciones.Where(x => x.Concepto.Id == 16).Sum(x => x.Importe);
                    certificado.MedicinaPrepaga = deducciones.Where(x => x.Concepto.Id == 1).Sum(x => x.Importe);
                    certificado.ServicioDomestico = deducciones.Where(x => x.Concepto.Id == 7).Sum(x => x.Importe);
                    certificado.Viaticos = deducciones.Where(x => x.Concepto.Id == 8).Sum(x => x.Importe);
                    certificado.GastosSepelio = deducciones.Where(x => x.Concepto.Id == 5).Sum(x => x.Importe);
                    certificado.HonorariosMedicos = deducciones.Where(x => x.Concepto.Id == 6).Sum(x => x.Importe);
                    certificado.Alquileres = deducciones.Where(x => x.Concepto.Id == 10).Sum(x => x.Importe);
                    certificado.PagoACuenta = deducciones.Where(x => x.Concepto.Id==17 || (x.Concepto.Id >= 18 && x.Concepto.Id <= 32)).Sum(x => x.Importe);
                    certificado.Seguros = deducciones.Where(x => x.Concepto.Id == 2).Sum(x => x.Importe);
                    certificado.SegurosMixtos = deducciones.Where(x => x.Concepto.Id == 11).Sum(x => x.Importe);
                    certificado.SegurosRetiroPrivado = deducciones.Where(x => x.Concepto.Id == 12).Sum(x => x.Importe);
                    certificado.Indumentaria = deducciones.Where(x => x.Concepto.Id == 9).Sum(x => x.Importe);
                }
                var otrosempleos = Context.PresentacionesGananciasEmpleadores.Where(x => x.Cabecera.Id == presentacion.Id);
                if (otrosempleos.Count() > 0)
                {
                    certificado.RemuneracionesOtrosEmpleos = otrosempleos.Sum(x => x.GananciaBruta) + otrosempleos.Sum(x => x.SAC);
                    certificado.AportesOtrosEmpleos = otrosempleos.Sum(x => x.SeguridadSocial);
                    certificado.ObraSocialOtrosEmpleos = otrosempleos.Sum(x => x.ObraSocial);
                    certificado.RetencionesOtrosEmpleos = otrosempleos.Sum(x => x.RetencionesGanancias);
                    certificado.SindicatoOtrosEmpleos = otrosempleos.Sum(x => x.Sindicato);
                }
                if (presentacion.MesesPatagonica >= 6)
                {
                    alicuota = Convert.ToDecimal(1.22);
                }
                var familiares = Context.PresentacionesGananciasFamiliares.Where(x => x.Cabecera.Id == presentacion.Id);
                if (familiares.Count() > 0)
                {
                    certificado.Esposa = familiares.Where(x => x.Parentescos.Id == 1).Sum(x => (((x.MesFinal > mes ? mes : x.MesFinal) - x.MesInicio) + 1) * (x.Porcentaje / 100)) * valores.Esposa * alicuota;
                    certificado.Hijos = familiares.Where(x => x.Parentescos.Id < 4).Sum(x => (((x.MesFinal > mes ? mes : x.MesFinal) - x.MesInicio) + 1) * (x.Porcentaje / 100)) * valores.Hijo * alicuota;
                    certificado.Hijos += familiares.Where(x => x.Parentescos.Id > 3).Sum(x => (((x.MesFinal > mes ? mes : x.MesFinal) - x.MesInicio) + 1) * (x.Porcentaje / 100)) * (valores.Hijo*2) * alicuota;
                }
            }
            var renglones = Context.LiquidacionesRenglones.Where(x => x.Persona.Persona.DNI == dni && x.Persona.Liquidacion.Periodo <= periodo && x.Persona.Liquidacion.Periodo >= periodoinicial);
            certificado.Haberes = renglones.Where(x => x.Concepto.CargoGanancias == true || x.Concepto.RemunerativoGanancias == true).Sum(x => x.Importe * (x.Concepto.Signo == 1 ? 1 : -1));
            certificado.Aportes = renglones.Where(x => x.Concepto.Codigo == 500 || x.Concepto.Codigo == 83).Sum(x => x.Importe);
            certificado.Seguros = certificado.Seguros + renglones.Where(x => x.Concepto.Codigo == 85).Sum(x => x.Importe);
            certificado.ObraSocial = renglones.Where(x => x.Concepto.Codigo == 940).Sum(x => x.Importe);
            certificado.Pagado = renglones.Where(x => x.Concepto.DescuentoAFIP==true && x.Concepto.SubCodigo == "").Sum(x => x.Importe);
            certificado.SAC1 = renglones.Where(x => x.Concepto.SACAFIP==true && x.Liquidacion.Periodo >= periodosac1 && x.Liquidacion.Periodo<periodosac2).Sum(x => x.Importe);
            certificado.SAC2 = renglones.Where(x => x.Concepto.SACAFIP==true && x.Liquidacion.Periodo == periodosac2).Sum(x => x.Importe);
            certificado.Sindicato = renglones.Where(x => x.Concepto.Codigo == 941 || x.Concepto.Codigo == 942 || x.Concepto.Codigo == 943).Sum(x => x.Importe);
            certificado.Reintegrado = renglones.Where(x => x.Concepto.ReintegroAFIP==true && x.Concepto.SubCodigo == "").Sum(x => x.Importe);
            decimal antartico = renglones.Where(x => x.Concepto.Codigo == 73).Sum(x => x.Importe);
            if (mes == 12)
            {
                var renglonesejercicio = Context.LiquidacionesRenglones.Where(x => x.Persona.Persona.DNI == dni && x.Persona.Liquidacion.Periodo > periodo && (x.Concepto.Codigo == 300 || x.Concepto.Codigo == 5300) && x.Concepto.SubCodigo == "T");
                certificado.Pagado = certificado.Pagado + renglonesejercicio.Where(x => x.Concepto.Codigo == 300).Sum(x => x.Importe);
                certificado.Reintegrado = certificado.Reintegrado + renglonesejercicio.Where(x => x.Concepto.Codigo == 5300).Sum(x => x.Importe);
            }
            var deduccionespecialtable = deduccionesespeciales.FirstOrDefault(x => x.Persona.Persona.DNI == dni);
            if (deduccionespecialtable!=null)
            {
                certificado.DeduccionEspecial = deduccionespecialtable.Importe;
            }
            else
            {
                certificado.DeduccionEspecial = valores.DeduccionEspecial * mes * alicuota;
            }
            certificado.Desde = Convert.ToDateTime("01/01/" + ejercicio.ToString());
            certificado.Hasta = Convert.ToDateTime("12/31/" + ejercicio.ToString());
            certificado.Descripcion = "Ejercicio " + ejercicio.ToString();
            if (anual==true)
            {
                certificado.Ejercicio = ejercicio;
            }
            else
            {
                certificado.LiquidacionMensual = liquidacion;
            }
            certificado.Ejercicio = ejercicio;
            certificado.Persona = Context.Personas.FirstOrDefault(x => x.DNI == dni);
            certificado.LiquidacionId = 0;
            certificado.RemuneracionComputable = certificado.Haberes + certificado.RetribucionesNoHabituales + certificado.ProrrateoSAC + certificado.SAC1 + certificado.SAC2 + certificado.RemuneracionesOtrosEmpleos;
            if (certificado.Intereses > tope.InteresesHipotecarios)
            {
                certificado.Intereses = tope.InteresesHipotecarios;
            }
            decimal saldoseguros = tope.Seguros;
            if (certificado.Seguros > saldoseguros)
            {
                certificado.Seguros = saldoseguros;
               
            }
            if (certificado.Alquileres > tope.Alquileres)
            {
                certificado.Alquileres = tope.Alquileres;
            }
            if (certificado.ServicioDomestico > tope.PersonalDomestico)
            {
                certificado.ServicioDomestico = tope.PersonalDomestico;
            }
            certificado.Subtotal = certificado.Haberes + certificado.RetribucionesNoHabituales + certificado.SAC1 + certificado.SAC2 + certificado.RemuneracionesOtrosEmpleos - (certificado.Indumentaria + certificado.Aportes + certificado.ObraSocial + certificado.Seguros + certificado.SegurosMixtos + certificado.SegurosRetiroPrivado + certificado.Intereses + certificado.ServicioDomestico + certificado.Viaticos + certificado.Alquileres + certificado.OtrasDeducciones + certificado.AportesOtrosEmpleos + certificado.ObraSocialOtrosEmpleos + certificado.SindicatoOtrosEmpleos);
            if (certificado.Donaciones > certificado.Subtotal * tope.Donaciones)
            {
                certificado.Donaciones = certificado.Subtotal * tope.Donaciones;
            }
            if (certificado.MedicinaPrepaga > certificado.Subtotal * tope.GastosMedicos)
            {
                certificado.MedicinaPrepaga = certificado.Subtotal * tope.GastosMedicos;
            }
            if (certificado.HonorariosMedicos > certificado.Subtotal * tope.GastosMedicos)
            {
                certificado.HonorariosMedicos = certificado.Subtotal * tope.GastosMedicos;
            }
            certificado.TotalDeducciones = certificado.Aportes + certificado.ObraSocial + certificado.Sindicato + certificado.AportesOtrosEmpleos + certificado.ObraSocialOtrosEmpleos + certificado.SindicatoOtrosEmpleos + certificado.MedicinaPrepaga + certificado.Seguros + certificado.SegurosMixtos + certificado.SegurosRetiroPrivado + certificado.GastosSepelio + certificado.HonorariosMedicos + certificado.Intereses + certificado.ServicioDomestico + certificado.Alquileres + certificado.Viaticos + certificado.OtrasDeducciones + certificado.Indumentaria + certificado.Donaciones;
            certificado.GananciaNoImponible = valores.GananciaNoImponible * mes * alicuota;
            certificado.TotalDeduccionesEspeciales = certificado.DeduccionEspecial + certificado.GananciaNoImponible + certificado.Esposa + certificado.Hijos;
            certificado.GananciaNetaSujetaImpuesto = certificado.RemuneracionComputable - (certificado.TotalDeducciones + certificado.TotalDeduccionesEspeciales);
            if (certificado.Haberes / 12 < 150000 && certificado.GananciaNetaSujetaImpuesto>0)
            {
                certificado.DeduccionEspecial = certificado.DeduccionEspecial + certificado.GananciaNetaSujetaImpuesto;
                certificado.GananciaNetaSujetaImpuesto = 0;
            }
            if (certificado.GananciaNetaSujetaImpuesto > 0)
            {
                var tabla = tablames.FirstOrDefault(x => x.Desde <= certificado.GananciaNetaSujetaImpuesto && x.Hasta >= certificado.GananciaNetaSujetaImpuesto);
                certificado.Alicuota = tabla.Porcentaje;
                certificado.GananciaNetaSobreExcedente = certificado.GananciaNetaSujetaImpuesto - tabla.Excedente;
                certificado.ValorEscala = certificado.GananciaNetaSobreExcedente * (certificado.Alicuota / Convert.ToDecimal(100));
                certificado.ImpuestoDeterminado = certificado.ValorEscala + tabla.Monto;
                certificado.ImpuestoRetenido = (certificado.Pagado - certificado.Reintegrado) + certificado.RetencionesOtrosEmpleos;
                if (certificado.PagoACuenta > certificado.ImpuestoDeterminado-certificado.ImpuestoRetenido)
                {
                    certificado.PagoACuenta = certificado.ImpuestoDeterminado-certificado.ImpuestoRetenido;
                    if (certificado.PagoACuenta>-1 && certificado.PagoACuenta<1)
                    {
                        certificado.PagoACuenta = 0;
                    }
                }
                decimal saldo = certificado.ImpuestoDeterminado - (certificado.ImpuestoRetenido + certificado.PagoACuenta);
                if (saldo != 0 && antartico > 0)
                {
                    certificado.RemuneracionComputable = certificado.RemuneracionComputable - saldo;
                    certificado.ImpuestoDeterminado = certificado.ImpuestoDeterminado - saldo;
                    certificado.GananciaNetaSujetaImpuesto = certificado.GananciaNetaSujetaImpuesto - saldo;
                    certificado.GananciaNetaSobreExcedente = certificado.GananciaNetaSobreExcedente - saldo;
                    saldo = 0;
                }
                if (saldo > -1 && saldo < 1)
                {
                    certificado.ImpuestoRetenido = certificado.ImpuestoRetenido + saldo;
                    saldo = 0;
                }
                if (saldo > -500 && saldo < 500 && saldo != 0)
                {
                    certificado.ObraSocial = certificado.ObraSocial + 40;
                    certificado.TotalDeducciones = certificado.TotalDeducciones + 40;
                    certificado.ImpuestoDeterminado = certificado.ImpuestoDeterminado - saldo;
                    saldo = 0;
                }
                if (saldo>0)
                {
                    certificado.APagar = saldo;
                    certificado.AReintegrar = 0;
                }
                else
                {
                    certificado.AReintegrar = saldo * -1;
                }
            }
            else
            {
                certificado.Alicuota = 0;
                certificado.GananciaNetaSobreExcedente = 0;
                certificado.ValorEscala = 0;
                certificado.ImpuestoDeterminado = 0;
                certificado.ImpuestoRetenido = 0;
                certificado.APagar = 0;
                certificado.AReintegrar = 0;
            }
            return certificado;
        }
        public Formulario1357DTO GenerarF137Anual(Formulario1357DTO formulario)
        {
            var arranca = DateTime.Now;
            Context.CertificacionesGanancias.RemoveRange(Context.CertificacionesGanancias.Where(x => x.LiquidacionMensual == null && x.Ejercicio==formulario.Ejercicio && x.Pagado>0 && (x.Persona.DNI==formulario.DNI|| formulario.DNI==0)));
            Context.SaveChanges();
            var liquidacion = Context.LiquidacionesMensuales.OrderByDescending(x=>x.Periodo).FirstOrDefault(x=>x.Tipo.Principal==true && x.Periodo.ToString().Substring(0,4)==formulario.Ejercicio.ToString());
            int periodo = liquidacion.Periodo;
            var ejercicio = Convert.ToInt32(periodo.ToString().Substring(0, 4));
            var mes = Convert.ToInt32(periodo.ToString().Substring(4, 2));
            int periodoinicial = Convert.ToInt32(periodo.ToString().Substring(0, 4) + "01");
            int periodosac1 = Convert.ToInt32(periodo.ToString().Substring(0, 4) + "06");
            int periodosac2 = Convert.ToInt32(periodo.ToString().Substring(0, 4) + "12");
            var valores = Context.ValoresGanancias.FirstOrDefault(x => x.Desde <= periodo && x.Hasta >= periodo);
            var topes = Context.TopesGanancias.Where(x => x.Periodo >= periodoinicial && x.Periodo <= periodo);
            var tabla = Context.TablaGanancias.Where(x => x.Periodo == periodo).ToList();
            TopesGanancias tope = new TopesGanancias();
            tope.Alquileres = topes.Sum(x => x.Alquileres);
            tope.Donaciones = topes.Sum(x => x.Donaciones) / 100;
            tope.GastosMedicos = topes.Sum(x => x.GastosMedicos) / 100;
            tope.InteresesHipotecarios = topes.Sum(x => x.InteresesHipotecarios);
            tope.PersonalDomestico = topes.Sum(x => x.PersonalDomestico);
            tope.Seguros = topes.Sum(x => x.Seguros);
            tope.Sepelios = topes.Sum(x => x.Sepelios);
            var deducionesespeciales = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Periodo == periodo && x.Concepto.Id == 879 && (x.Persona.Persona.DNI == formulario.DNI || formulario.DNI == 0)).ToList();
            var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id && (x.Persona.DNI == formulario.DNI || formulario.DNI == 0)).Select(x => new { DNI = x.Persona.DNI, Militar = x.Categoria.Escalafon.Tipo.Militar, Civil = x.Categoria.Escalafon.Tipo.Civil, Docente = x.Categoria.Escalafon.Tipo.Docente, Bruto = Context.LiquidacionesRenglones.Where(z => z.Liquidacion.Id == liquidacion.Id && z.Persona.Id == x.Id && z.Concepto.Signo == 1).Sum(y => y.Importe) }).Where(x => x.Bruto > valores.GananciaNoImponible).Distinct();
            foreach (var persona in personas)
            {
                var certificado = Context.CertificacionesGanancias.FirstOrDefault(x => x.LiquidacionMensual == null && x.Ejercicio == formulario.Ejercicio && x.Persona.DNI == persona.DNI);
                if (certificado==null)
                {
                    certificado = CalculaGanancias4taCategoria(Convert.ToInt32(persona.DNI), periodo, liquidacion, ejercicio, mes, periodoinicial, periodosac1, periodosac2, valores, tope, tabla, true,deducionesespeciales);
                    if (certificado.ImpuestoDeterminado > 0)
                    {
                        Context.CertificacionesGanancias.Add(certificado);
                    }
                    else
                    {
                        Context.CertificacionesGanancias.Add(certificado);
                    }
                }
            }
            Context.SaveChanges();
            formulario.CantidadMilitares = personas.Count(x => x.Militar == true);
            formulario.CantidadCiviles = personas.Count(x => x.Civil == true);
            formulario.CantidadDocentes = personas.Count(x => x.Docente == true);
            formulario.Minutos = Convert.ToInt32((DateTime.Now - arranca).TotalMinutes);
            formulario.Descripcion = "Ejercicio " + ejercicio.ToString();
            return formulario;
        }
        public Formulario1357DTO GenerarF137Mensual(Formulario1357DTO formulario)
        {
            Context.CertificacionesGanancias.RemoveRange(Context.CertificacionesGanancias.Where(x => x.LiquidacionMensual.Id == formulario.Id));
            Context.SaveChanges();
            var arranca = DateTime.Now;
            var liquidacion = Context.LiquidacionesMensuales.Find(formulario.Id);
            int periodo = liquidacion.Periodo;
            var ejercicio = Convert.ToInt32(periodo.ToString().Substring(0, 4));
            var mes = Convert.ToInt32(periodo.ToString().Substring(4, 2));
            int periodoinicial = Convert.ToInt32(periodo.ToString().Substring(0, 4) + "01");
            int periodosac1 = Convert.ToInt32(periodo.ToString().Substring(0, 4) + "06");
            int periodosac2 = Convert.ToInt32(periodo.ToString().Substring(0, 4) + "12");
            var valores = Context.ValoresGanancias.FirstOrDefault(x => x.Desde <= periodo && x.Hasta <= periodo);
            var topes = Context.TopesGanancias.Where(x => x.Periodo >= periodoinicial && x.Periodo <= periodo);
            var tabla = Context.TablaGanancias.Where(x => x.Periodo == periodo).ToList();
            TopesGanancias tope = new TopesGanancias();
            tope.Alquileres = topes.Sum(x => x.Alquileres);
            tope.Donaciones = topes.Sum(x => x.Donaciones) / 100;
            tope.GastosMedicos = topes.Sum(x => x.GastosMedicos) / 100;
            tope.InteresesHipotecarios = topes.Sum(x => x.InteresesHipotecarios);
            tope.PersonalDomestico = topes.Sum(x => x.PersonalDomestico);
            tope.Seguros = topes.Sum(x => x.Seguros);
            tope.Sepelios = topes.Sum(x => x.Sepelios);
            var personas = Context.LiquidacionesPersonas.Where(x => x.Liquidacion.Id == liquidacion.Id).Select(x => new { DNI = x.Persona.DNI,Militar=x.Categoria.Escalafon.Tipo.Militar,Civil=x.Categoria.Escalafon.Tipo.Civil,Docente=x.Categoria.Escalafon.Tipo.Docente, Bruto = Context.LiquidacionesRenglones.Where(z => z.Liquidacion.Id == liquidacion.Id && z.Persona.Id == x.Id && z.Concepto.Signo == 1).Sum(y => y.Importe) }).Where(x => x.Bruto > valores.GananciaNoImponible).Distinct();
            var deducionesespeciales = Context.LiquidacionesRenglones.Where(x => x.Liquidacion.Periodo == periodo && x.Concepto.Id == 879 && (x.Persona.Persona.DNI==formulario.DNI || formulario.DNI==0)).ToList();
            foreach (var persona in personas)
            {
                var certificado = CalculaGanancias4taCategoria(Convert.ToInt32(persona.DNI), periodo, liquidacion, ejercicio, mes, periodoinicial, periodosac1, periodosac2, valores, tope, tabla, false,deducionesespeciales);
                if (certificado.ImpuestoDeterminado > 0)
                {
                    Context.CertificacionesGanancias.Add(certificado);
                }
            }
            Context.SaveChanges();
            formulario.CantidadMilitares = personas.Count(x => x.Militar == true);
            formulario.CantidadCiviles = personas.Count(x => x.Civil == true);
            formulario.CantidadDocentes = personas.Count(x => x.Docente == true);
            formulario.Minutos = Convert.ToInt32((DateTime.Now - arranca).TotalMinutes);
            formulario.Descripcion = liquidacion.Nombre;
            return formulario;
        }
    }
}