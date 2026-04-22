using System;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using DAL.Models;
using DAL.Data;
using System.Data.SqlClient;
using System.Data.Common;
using System.Collections.Generic;
using Excel.FinancialFunctions;

namespace MicPersonas20
{
    public class CreditosService
    {
        BaseDataAccess db = new BaseDataAccess();

        public IEnumerable<Creditos> TraeCreditos(string leg_dni)
        {
            var creditos = new List<Creditos>();
            string sql = "";
            sql = "select top 1 liq_id,liq_periodo from liquidaciones inner join liquidaciones_personal on lip_liq_id=liq_id inner join legajos on lip_leg_id=leg_id where liq_til_id=1 and leg_dni=@dni order by liq_periodo desc";
            int LiqudacionId = Convert.ToInt32(db.GetDataTable(sql, db.GetParameter("dni", Convert.ToInt32(leg_dni))).Rows[0][0]);
            sql = "select min(lcd_id) as lcd_id,ent_id,ent_nombre,lcd_convenio,min(liq_fecha_emision) as desde,max(liq_fecha_emision) as hasta,sum(case when lcd_liq_id=@liq_id then lcd_importe_cuota else 0 end) as valor_cuota,ent_con_anterior,sum(lcd_importe_cuota) as descontado,count(*) as cuotas ";
            sql += "       from mice.dbo.entidades ";
            sql += "            inner join liquidaciones_carga_descuentos on lcd_ent_id=ent_id ";
            sql += "            inner join liquidaciones on lcd_liq_id=liq_id ";
            sql += "            inner join legajos on lcd_leg_id=leg_id ";
            sql += "       where leg_dni=@dni and ent_crediticia=1 ";
            sql += "       group by ent_id,ent_nombre,lcd_convenio,ent_con_anterior ";
            sql += "       order by desde ";
            DataTable dtPrc = db.GetDataTable(sql, db.GetParameter("dni", Convert.ToInt32(leg_dni),"liq_id",LiqudacionId));
            foreach (DataRow drPrc in dtPrc.Rows)
            {
                var credito = new Creditos();
                credito.Entidad = Convert.ToString(drPrc["ent_nombre"]);
                credito.Numero = Convert.ToInt32(drPrc["lcd_convenio"]);
                if (Convert.ToDecimal(drPrc["valor_cuota"])==0)
                {
                    credito.Estado = "Finalizado";
                    credito.ValorCuota = 0;
                }
                else
                {
                    credito.Estado = "Vigente";
                    credito.ValorCuota = Convert.ToDouble(drPrc["valor_cuota"]);
                }
                credito.Id = Convert.ToInt32(drPrc["lcd_id"]);
                credito.Cuotas = Convert.ToInt32(drPrc["cuotas"]);
                credito.Hasta = Convert.ToDateTime(drPrc["hasta"]);
                credito.Desde = Convert.ToDateTime(drPrc["desde"]);
                credito.Descontado = Convert.ToDouble(drPrc["descontado"]);
                credito.ValorCuota = Convert.ToDouble(drPrc["valor_cuota"]);
                credito.Numero = Convert.ToInt64(drPrc["lcd_convenio"]);
                creditos.Add(credito);
            }
            return creditos;
        }
        public IEnumerable<LineasPrestamos> TraeEntidades()
        {
            var lineas = new List<LineasPrestamos>();
            string sql = "";
            sql += "select lpc_id,lpc_nombre,lpc_abreviatura ";
            sql += "       from lineas_prestamos_cabecera ";
            sql += "       where lpc_autogestion=1 ";
            sql += "       order by lpc_abreviatura ";
            DataTable dtLpc = db.GetDataTable(sql, null);
            foreach (DataRow drLpc in dtLpc.Rows)
            {
                var linea = new LineasPrestamos();
                linea.Id = Convert.ToInt16(drLpc["lpc_id"]);
                linea.Abreviatura = Convert.ToString(drLpc["lpc_abreviatura"]);
                linea.Nombre = Convert.ToString(drLpc["lpc_nombre"]);
                lineas.Add(linea);
            }
            return lineas;
        }

        public DatosPrestamo TraeCredito(int lcd_id)
        {
            DatosPrestamo datos = new DatosPrestamo();
            string sql = "";
            sql = "select lcd_ent_id,lcd_leg_id,lcd_convenio from liquidaciones_carga_descuentos where lcd_id=@lcd_id";
            DataTable dtCre = db.GetDataTable(sql, db.GetParameter("lcd_id", lcd_id));
            datos.EntidadId = Convert.ToInt32(dtCre.Rows[0]["lcd_ent_id"]);
            datos.LegajoId = Convert.ToInt32(dtCre.Rows[0]["lcd_leg_id"]);
            datos.Numero = Convert.ToInt32(dtCre.Rows[0]["lcd_convenio"]);
            return datos;
        }

    }

}