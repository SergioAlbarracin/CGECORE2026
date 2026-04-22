using System;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using DAL.Models;
using DAL.Data;
using System.Data;
using System.Data.SqlClient;
using System.Data.Common;
using System.Collections.Generic;

namespace MicPersonas20
{
    public class MicPersonas20Service
    {
        BaseDataAccess db = new BaseDataAccess();

        public Services.ApiEA.UserModel ValidaApiEA(string UAT)
        {
            Services.ApiEA apiEA = new Services.ApiEA();
            Services.ApiEA.UserModel Usuario = apiEA.GetUserEA(UAT);
            if (Usuario.status==500)
            {
                return Usuario;
            }
            string sql = "";
            sql += "select distinct b.leg_id,b.leg_dni ";
            sql += "       from personal_civil..legajos_cabecera as a ";
            sql += "            inner join legajos as b on a.leg_nro_legajo=b.leg_nou ";
            sql += "       where a.leg_nro_documento=@leg_dni and (a.leg_fec_baja is null) ";
            sql += " union all ";
            sql += "select distinct leg_id,leg_dni ";
            sql += "       from legajos ";
            sql += "       where leg_dni=@leg_dni and (leg_fec_baja is null) ";
            DataTable dtLiq = db.GetDataTable(sql, db.GetParameter("leg_dni", Usuario.DNI));
            if (dtLiq.Rows.Count==0)
            {
                Usuario.status = 500;
                Usuario.mensaje = "Legajo No Encontrado";
                return Usuario;
            }
            Usuario.Id = Convert.ToInt32(dtLiq.Rows[0]["leg_id"]);
            Usuario.status = 200;
            Usuario.DNI = Convert.ToInt32(dtLiq.Rows[0]["leg_dni"]);
            return Usuario;
        }
        public IEnumerable<Liquidaciones> TraeLiquidaciones(int LegajoId)
        {
            var liquidaciones = new List<Liquidaciones>();
            string sql = "";
            sql += "select top 12 liq_id,liq_nombre,liq_periodo,liq_fecha_emision from (";
            sql += "select liq_id,liq_nombre,liq_periodo,liq_fecha_emision ";
            sql += "       from liquidaciones ";
            sql += "            inner join liquidaciones_personal on liq_id=lip_liq_id ";
            sql += "            inner join legajos on lip_leg_id=leg_id ";
            sql += "       where leg_id=@leg_id and liq_mostrar_recibo=1 and leg_organi_anterior in (1,2) ";
            sql += "union all ";
            sql += "select a.liq_id,a.liq_nombre,a.liq_periodo,a.liq_fecha_emision ";
            sql += "       from liquidaciones as a ";
            sql += "            inner join personal_civil..liquidaciones as b on a.liq_til_id=b.liq_til_id and a.liq_periodo=b.liq_periodo ";
            sql += "            inner join personal_civil..liquidaciones_personal on b.liq_id=lip_liq_id ";
            sql += "            inner join personal_civil..legajos_cabecera as c on lip_leg_id=c.leg_id ";
            sql += "            inner join legajos as d on c.leg_nro_legajo=d.leg_nou ";
            sql += "       where d.leg_id=@leg_id and a.liq_mostrar_recibo=1 ) as lip ";
            sql += "       order by liq_periodo desc ";
            DataTable dtLiq = db.GetDataTable(sql, db.GetParameter("leg_id", LegajoId));
            foreach (DataRow drLiq in dtLiq.Rows)
            {
                var liquidacion = new Liquidaciones();
                liquidacion.Descripcion = (string)drLiq["liq_nombre"];
                if (drLiq["liq_fecha_emision"] != DBNull.Value)
                {
                    liquidacion.Fecha = (DateTime)drLiq["liq_fecha_emision"];
                }
                liquidacion.Id = (int)drLiq["liq_id"];
                liquidaciones.Add(liquidacion);
            }
            return liquidaciones;
        }
        public Cabecera_Recibo TraeCabeceraRecibo(int LegajoId,int LiquidacionId)
        {
            var liquidaciones = new List<Liquidaciones>();
            string sql = "";
            sql += "select liq_nombre,leg_apellido,leg_nombres,leg_dni,cat_abrev,uni_abrev,isnull(liq_texto_recibo,'') as liq_texto_recibo,sum(case when lir_signo=1 then lir_importe else 0 end) as bruto,sum(case when lir_signo=2 then lir_importe else 0 end) as descuentos,sum(case when lir_signo=1 then lir_importe else lir_importe*-1 end) as neto ";
            sql += "       from liquidaciones ";
            sql += "            inner join liquidaciones_personal on liq_id=lip_liq_id ";
            sql += "            inner join legajos on lip_leg_id=leg_id ";
            sql += "            inner join categorias on lip_cat_id=cat_id ";
            sql += "            inner join unidades on lip_uni_id=uni_id ";
            sql += "            inner join liquidaciones_renglones on lip_leg_id=lir_leg_id and lip_liq_id=lir_liq_id ";
            sql += "       where leg_id=@leg_id and liq_id=@liq_id and lir_importe>isnull(lir_importe_bloqueo,0) ";
            sql += "       group by liq_nombre,leg_apellido,leg_nombres,leg_dni,cat_abrev,uni_abrev,liq_texto_recibo ";
            sql += "union all ";
            sql += "select a.liq_nombre,d.leg_apellido,d.leg_nombres,c.leg_nro_documento as leg_dni,cat_nombre collate DATABASE_DEFAULT as cat_abrev,uni_abrev collate DATABASE_DEFAULT,isnull(a.liq_texto_recibo,'') as liq_texto_recibo,sum(case when con_signo=1 then lir_importe else 0 end) as bruto,sum(case when con_signo=2 then lir_importe else 0 end) as descuentos,sum(case when con_signo=1 then lir_importe else lir_importe*-1 end) as neto ";
            sql += "       from liquidaciones as a ";
            sql += "            inner join personal_civil..liquidaciones as b on a.liq_til_id=b.liq_til_id and a.liq_periodo=b.liq_periodo ";
            sql += "            inner join personal_civil..liquidaciones_personal on b.liq_id=lip_liq_id ";
            sql += "            inner join personal_civil..legajos_cabecera as c on lip_leg_id=c.leg_id ";
            sql += "            inner join legajos as d on c.leg_nro_legajo=d.leg_nou ";
            sql += "            inner join personal_civil..categorias on lip_cat_id=cat_id ";
            sql += "            inner join personal_civil..unidades on lip_uni_id=uni_id ";
            sql += "            inner join personal_civil..liquidaciones_renglones on lip_leg_id=lir_leg_id and lip_liq_id=lir_liq_id ";
            sql += "            inner join personal_civil..conceptos on lir_con_id=con_id ";
            sql += "       where d.leg_id=@leg_id and a.liq_id=@liq_id ";
            sql += "       group by a.liq_nombre,d.leg_apellido,d.leg_nombres,c.leg_nro_documento,cat_nombre collate DATABASE_DEFAULT,uni_abrev collate DATABASE_DEFAULT,a.liq_texto_recibo ";
            DataRow drLiq = db.GetDataTable(sql, db.GetParameter("leg_id", LegajoId,"liq_id",LiquidacionId)).Rows[0];
            Cabecera_Recibo cabecera = new Cabecera_Recibo();
            cabecera.Liq_Nombre= (string)drLiq["liq_nombre"];
            cabecera.Leg_Apellido = (string)drLiq["leg_apellido"];
            cabecera.Uni_Nombre = (string)drLiq["uni_abrev"];
            cabecera.Leg_DNI = (Int32)drLiq["leg_dni"];
            cabecera.Cat_Abrev = (string)drLiq["cat_abrev"];
            cabecera.Leg_Nombres = (string)drLiq["leg_nombres"];
            cabecera.Liq_Observaciones=(string)drLiq["liq_texto_recibo"];
            cabecera.Total_Descuentos=(decimal)drLiq["descuentos"];
            cabecera.Total_Haber = (decimal)drLiq["bruto"];
            cabecera.Total_Neto = (decimal)drLiq["neto"];
            sql = "";
            sql += "select leg_foto ";
            sql += "       from legajos ";
            sql += "       where leg_id=@leg_id ";
            DataRow drLeg = db.GetDataTable(sql, db.GetParameter("leg_id", LegajoId)).Rows[0];
            if (drLeg["leg_foto"] != DBNull.Value)
            {
                cabecera.Leg_Foto = (byte[])drLeg["leg_foto"];
            }
            return cabecera;
        }
        public IEnumerable<Renglon_Recibo> TraeRenglonesRecibo(int LegajoId, int LiquidacionId)
        {
            var renglones = new List<Renglon_Recibo>();
            string sql = "";
            sql += "select con_codigo_anterior,con_estado_anterior,con_nombre,case when lir_signo=1 then lir_importe else 0 end as haber,case when lir_signo=2 then lir_importe else 0 end as descuento ";
            sql += "       from liquidaciones_renglones ";
            sql += "            inner join conceptos on lir_con_id=con_id ";
            sql += "       where lir_leg_id=@leg_id and lir_liq_id=@liq_id and lir_importe>isnull(lir_importe_bloqueo,0) ";
            sql += "union all ";
            sql += "select con_codigo as con_codigo_anterior,con_estado collate DATABASE_DEFAULT as con_estado_anterior,con_nombre collate DATABASE_DEFAULT,case when con_signo=1 then lir_importe else 0 end as haber,case when con_signo=2 then lir_importe else 0 end as descuento ";
            sql += "       from personal_civil..liquidaciones_renglones ";
            sql += "            inner join personal_civil..conceptos on lir_con_id=con_id ";
            sql += "            inner join personal_civil..liquidaciones as a on lir_liq_id=a.liq_id ";
            sql += "            inner join liquidaciones as b on a.liq_til_id=b.liq_til_id and a.liq_periodo=b.liq_periodo ";
            sql += "            inner join personal_civil..legajos_cabecera as c on lir_leg_id=c.leg_id ";
            sql += "            inner join legajos as d on c.leg_nro_legajo=d.leg_nou ";
            sql += "       where d.leg_id=@leg_id and b.liq_id=@liq_id ";
            sql += "       order by con_codigo_anterior,con_estado_anterior ";
            DataTable dtRen = db.GetDataTable(sql, db.GetParameter("leg_id", LegajoId,"liq_id",LiquidacionId));
            foreach (DataRow drRen in dtRen.Rows)
            {
                Renglon_Recibo renglon = new Renglon_Recibo();
                renglon.Con_Codigo= (string)drRen["con_codigo_anterior"].ToString().Trim()+(string)drRen["con_estado_anterior"].ToString().Trim();
                renglon.Con_Nombre=(string)drRen["con_nombre"];
                renglon.Renglon_Descuento = (decimal)drRen["descuento"];
                renglon.Renglon_Haber = (decimal)drRen["haber"];
                renglones.Add(renglon);
            }
            return renglones;
        }
        public List<TraePersona> TraeDatosPersona(Int64 DNI,string apellido,string nombres)
        {
            var lista = new List<TraePersona>();
            string sql = "";
            sql += "select top 50 leg_id,leg_apellido,leg_nombres,leg_nro_documento as leg_dni,'Civil - '+cat_nombre as cat_abrev,uni_abrev,isnull(uni_telefono,'') as uni_telefono,isnull(leg_celular,'') as leg_celular,isnull(leg_mail,'') as leg_mail,leg_fecha_nacimiento as leg_fec_nac,leg_foto ";
            sql += "       from personal_civil..legajos_cabecera ";
            sql += "            inner join personal_civil..categorias on leg_cat_id=cat_id ";
            sql += "            inner join personal_civil..unidades on leg_uni_id=uni_id ";
            sql += "       where (leg_fec_baja is null) ";
            if (DNI > 0)
            {
                sql += " and leg_nro_documento=@dni ";
            }
            if (apellido != null)
            {
                sql += " and leg_apellido=@apellido ";
            }
            if (DNI == 0 && apellido == null)
            {
                sql += " and leg_id=0 ";
            }
            DataTable dtLeg = db.GetDataTable(sql, db.GetParameter("dni", DNI, "apellido", apellido));
            foreach (DataRow drLeg in dtLeg.Rows)
            {
                var persona = new TraePersona();
                persona.Apellido = (string)drLeg["leg_apellido"];
//                persona.Celular = (string)drLeg["leg_celular"];
                persona.Destino = (string)drLeg["uni_abrev"];
                persona.DNI = (Int32)drLeg["leg_dni"];
//                persona.Email = (string)drLeg["leg_mail"];
                persona.FechaNacimiento = (DateTime)drLeg["leg_fec_nac"];
                persona.Grado = (string)drLeg["cat_abrev"];
                persona.Id = (int)drLeg["leg_id"];
                persona.Nombres = (string)drLeg["leg_nombres"];
 //               persona.Telefono = (string)drLeg["uni_telefono"];
                persona.Escalafon = 3;
                //if (drLeg["leg_foto"] != DBNull.Value)
                //{
                //    persona.Foto = (byte[])drLeg["leg_foto"];
                //}
                lista.Add(persona);
            }
            sql = "select top 50 leg_id,leg_apellido,leg_nombres,leg_dni,cat_abrev,uni_abrev,isnull(uni_telefono,'') as uni_telefono,isnull(leg_celular,'') as leg_celular,isnull(leg_mail,'') as leg_mail,leg_fec_nac,leg_foto,leg_organi_anterior ";
            sql += "       from legajos ";
            sql += "            inner join categorias on leg_cat_id=cat_id ";
            sql += "            inner join unidades on leg_uni_id=uni_id ";
            sql += "       where (leg_fec_baja is null) ";
            if (DNI>0)
            {
                sql += " and leg_dni=@dni "; 
            }
            if (apellido!=null)
            {
                sql += " and leg_apellido=@apellido ";
            }
            if (DNI==0 && apellido==null)
            {
                sql += " and leg_id=0 ";
            }
            dtLeg = db.GetDataTable(sql, db.GetParameter("dni", DNI,"apellido",apellido));
            foreach (DataRow drLeg in dtLeg.Rows)
            {
                var persona = new TraePersona();
                persona.Apellido = (string)drLeg["leg_apellido"];
                //persona.Celular = (string)drLeg["leg_celular"];
                persona.Destino = (string)drLeg["uni_abrev"];
                persona.DNI = (Int32)drLeg["leg_dni"];
                //persona.Email = (string)drLeg["leg_mail"];
                persona.FechaNacimiento = (DateTime)drLeg["leg_fec_nac"];
                persona.Grado = (string)drLeg["cat_abrev"];
                persona.Id = (int)drLeg["leg_id"];
                persona.Nombres = (string)drLeg["leg_nombres"];
                //persona.Telefono = (string)drLeg["uni_telefono"];
                //if (drLeg["leg_foto"] != DBNull.Value)
                //{
                //    persona.Foto = (byte[])drLeg["leg_foto"];
                //}
                persona.Escalafon= (Int32)drLeg["leg_organi_anterior"];
                lista.Add(persona);
            }
            return lista;
        }
    }
}