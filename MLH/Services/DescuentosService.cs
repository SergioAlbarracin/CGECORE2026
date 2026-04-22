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
    public class DescuentosService
    {
        BaseDataAccess db = new BaseDataAccess();

        public IEnumerable<ListaDescuentos> TraeDescuentos(string leg_mail)
        {
            var listaDescuentos = new List<ListaDescuentos>();
            string sql = "";
            sql += "select b.liq_mes,b.liq_ano,b.liq_periodo,lis_id,con_codigo,con_nombre,lis_registros,lis_importe_solicitado,lis_importe_descontado,lis_importe_rechazado,lis_aprobada_fecha,usu_fullname,lis_con_id,lis_liq_id,case when lis_binario_nota is null then 'Sin Nota' else case when lis_aprobada_fecha is null then 'Con Nota' else case when lis_importe_descontado is null then 'Procesado IAF' else 'Liquidado IAF' end end end as estado,b.liq_nombre,b.liq_id ";
            sql += "       from liquidaciones_subidas ";
            sql += " inner join liquidaciones as a with (nolock) on lis_liq_id=a.liq_id ";
            sql += " inner join liquidaciones as b with (nolock) on a.liq_ano=b.liq_ano and a.liq_mes=b.liq_mes and b.liq_til_id in(1,141,142) ";
            sql += " inner join iaf_sce.dbo.usuarios_global as a On usu_con_id=lis_con_id ";
            sql += " inner join conceptos on lis_con_id=con_id ";
            sql += " left outer join iaf_sce.dbo.usuarios_global On lis_aprobada_usu_id=usu_codigo ";
            sql += " where usu_mail=@leg_mail ((con_id=@con_id) Or (con_con_id=@con_con_id and @con_id=0)) ";
            sql += " order by liq_periodo desc,con_codigo ";
            DataTable dtLiq = db.GetDataTable(sql, db.GetParameter("leg_mail", leg_mail));
            foreach (DataRow drLiq in dtLiq.Rows)
            {
                var lista = new ListaDescuentos();
                lista.NombreLiquidacion = (string)drLiq["liq_nombre"];
                lista.CantidadRegistros = (int)drLiq["lis_registros"];
                lista.CodigoConcepto = (int)drLiq["con_codigo"];
                listaDescuentos.Add(lista);
            }
            return listaDescuentos;
        }
    }
}
