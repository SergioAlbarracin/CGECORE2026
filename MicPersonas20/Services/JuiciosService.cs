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
    public class JuiciosService
    {
        BaseDataAccess db = new BaseDataAccess();

        public IEnumerable<Juicios> TraeJuicios(string leg_dni)
        {
            var juicios = new List<Juicios>();
            string sql = "";
            sql += "select ofi_id,ofi_autos,ofi_nro,isnull(juz_nombre,'') as juz_nombre,isnull(abo_nombre,'') as abo_nombre,isnull(jur_nombre,'') as jur_nombre,ofi_fecha ";
            sql += "       from oficios ";
            sql += "            inner join cautelares on cau_ofi_id=ofi_id ";
            sql += "            inner join legajos on cau_leg_id=leg_id ";
            sql += "            left outer join juzgados on ofi_juz_id=juz_id ";
            sql += "            left outer join abogados on ofi_abo_id=abo_id ";
            sql += "            left outer join jurisdicciones on ofi_jur_id=jur_id ";
            sql += "       where leg_dni=@dni ";
            sql += "       order by ofi_fecha desc ";
            DataTable dtJui = db.GetDataTable(sql, db.GetParameter("dni", Convert.ToInt32(leg_dni)));
            foreach (DataRow drJui in dtJui.Rows)
            {
                var juicio = new Juicios();
                juicio.Autos = (string)drJui["ofi_autos"];
                juicio.Expediente = (string)drJui["ofi_nro"];
                juicio.Id = (int)drJui["ofi_id"];
                juicio.Juzgado = (string)drJui["juz_nombre"];
                juicio.Abogado = (string)drJui["abo_nombre"];
                if (drJui["ofi_fecha"] != DBNull.Value)
                {
                    juicio.Fecha = Convert.ToDateTime(drJui["ofi_fecha"]).ToString("dd/MM/yyyy");
                }
                juicio.Jurisdiccion= (string)drJui["jur_nombre"];
                sql = "select top 1 ofe_fecha,ofe_id,eso_nombre,ofe_observaciones from oficios_estados inner join estados_oficios on ofe_eso_id=eso_id where ofe_ofi_id=@ofi_id order by ofe_fecha desc,ofe_id desc";
                DataTable dtOfe = db.GetDataTable(sql, db.GetParameter("ofi_id", Convert.ToInt32((int)drJui["ofi_id"])));
                if (dtOfe.Rows.Count>0)
                {
                    if (dtOfe.Rows[0]["ofe_fecha"] != DBNull.Value)
                    {
                        juicio.Fecha = Convert.ToDateTime(dtOfe.Rows[0]["ofe_fecha"]).ToString("dd/MM/yyyy");
                    }
                    juicio.EstadoActual = dtOfe.Rows[0]["eso_nombre"] + " - " + dtOfe.Rows[0]["ofe_observaciones"];
                }
                juicios.Add(juicio);
            }
            return juicios;
        }
        public IEnumerable<Eventos> TraeEventos(int JuicioId)
        {
            var eventos = new List<Eventos>();
            string sql = "";
            sql += "select eso_nombre,ofe_fecha,ofe_observaciones,ofe_id ";
            sql += "       from oficios_estados ";           
            sql += "            inner join estados_oficios on ofe_eso_id=eso_id ";
            sql += "       where ofe_ofi_id=@ofi_id ";
            sql += "       order by ofe_fecha desc ";
            DataTable dtJue = db.GetDataTable(sql, db.GetParameter("ofi_id", JuicioId));
            foreach (DataRow drJue in dtJue.Rows)
            {
                var evento = new Eventos();
                if (drJue["ofe_fecha"] != DBNull.Value)
                {
                    evento.Fecha = Convert.ToDateTime(drJue["ofe_fecha"]).ToString("dd/MM/yyyy");
                }
                evento.Id = (int)drJue["ofe_id"];
                evento.Observaciones = (string)drJue["ofe_observaciones"];
                evento.TipoEvento = (string)drJue["eso_nombre"];
                eventos.Add(evento);
            }
            return eventos;
        }
    }
}