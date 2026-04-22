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
    public class ConsultasService
    {
        BaseDataAccess db = new BaseDataAccess();

        public IEnumerable<Consultas> TraeConsultas(string leg_mail)
        {
            var consultas = new List<Consultas>();
            string sql = "";
            sql += "select sic_id,sic_texto,sic_fecha_hora,tic_nombre,esc_nombre,sic_respuesta_texto,sic_respuesta_fecha_hora,sic_leg_id,sic_tic_id,sic_respuesta_usu_id,usu_fullname ";
            sql += "       from consultas_cabecera ";
            sql += "            inner join estados_consultas on sic_esc_id=esc_id ";
            sql += "            inner join tipos_consultas on sic_tic_id=tic_id ";
            sql += "            inner join legajos on sic_leg_id=leg_id ";
            sql += "            left outer join sce..usuarios_global on sic_usu_id=usu_codigo ";
            sql += "       where leg_dni=@dni ";
            sql += "       order by sic_fecha_hora ";
            DataTable dtCon = db.GetDataTable(sql, db.GetParameter("dni", Convert.ToInt32(leg_mail)));
            foreach (DataRow drCon in dtCon.Rows)
            {
                var consulta = new Consultas();
                consulta.Id = Convert.ToInt32(drCon["sic_id"]);
                consulta.FechaHora = Convert.ToDateTime(drCon["sic_fecha_hora"]);
                consulta.LegajoId = Convert.ToInt32(drCon["sic_leg_id"]);
                consulta.Motivo = Convert.ToString(drCon["tic_nombre"]);
                consulta.MotivoId = Convert.ToInt32(drCon["sic_tic_id"]);
                consulta.Texto = Convert.ToString(drCon["sic_texto"]);
                consulta.Estado = "Pendiente";
                consulta.EstadoId = 1;
                if (drCon["sic_respuesta_fecha_hora"] != DBNull.Value)
                {
                    consulta.RespuestaFechaHora = Convert.ToDateTime(drCon["sic_respuesta_fecha_hora"]).ToString("dd/MM/yyyy HH:mm");
                    consulta.TextoRespuesta = Convert.ToString(drCon["sic_respuesta_texto"]);
                    consulta.Usuario = Convert.ToString(drCon["usu_fullname"]);
                    consulta.UsuarioId = Convert.ToInt32(drCon["sic_respuesta_usu_id"]);
                    consulta.Estado = "Respondida";
                    consulta.EstadoId = 2;
                }
                consultas.Add(consulta);
            }
            return consultas;
        }
        public IEnumerable<MotivosConsultas> TraeMotivosConsultas()
        {
            var motivosconsultas = new List<MotivosConsultas>();
            string sql = "";
            sql += "select tic_id,tic_nombre ";
            sql += "       from tipos_consultas ";
            sql += "       order by tic_id ";
            DataTable dtTic = db.GetDataTable(sql,null);
            foreach (DataRow drTic in dtTic.Rows)
            {
                var motivoconsulta = new MotivosConsultas();
                motivoconsulta.Id = Convert.ToInt32(drTic["tic_id"]);
                motivoconsulta.Nombre = Convert.ToString(drTic["tic_nombre"]);
                motivosconsultas.Add(motivoconsulta);
            }
            return motivosconsultas;
        }

        public Consultas TraeConsulta (int Id)
        {
            Consultas consulta = new Consultas();
            var consultas = new List<Consultas>();
            string sql = "";
            sql += "select sic_id,sic_texto,sic_fecha_hora,tic_nombre,esc_nombre,sic_respuesta_texto,sic_respuesta_fecha_hora,sic_leg_id,sic_tic_id,sic_usu_id,usu_fullname ";
            sql += "       from consultas_cabecera ";
            sql += "            inner join estados_consultas on sic_esc_id=esc_id ";
            sql += "            inner join tipos_consultas on sic_tic_id=tic_id ";
            sql += "            inner join legajos on sic_leg_id=leg_id ";
            sql += "            left outer join sce..usuarios_global on sic_usu_id=usu_codigo ";
            sql += "       where sic_id=@id ";
            DataRow drCon = db.GetDataTable(sql, db.GetParameter("id", Id)).Rows[0];
            consulta.Id = Convert.ToInt32(drCon["sic_id"]);
            consulta.FechaHora = Convert.ToDateTime(drCon["sic_fecha_hora"]); 
            consulta.LegajoId = Convert.ToInt32(drCon["sic_leg_id"]);
            consulta.Motivo = Convert.ToString(drCon["tic_nombre"]);
            consulta.MotivoId = Convert.ToInt32(drCon["sic_tic_id"]);
            consulta.Texto = Convert.ToString(drCon["sic_texto"]);
            return consulta;
        }
        public bool InsertaConsulta(Consultas consulta, string leg_dni)
        {
            string sql = "";
            sql += "select leg_id ";
            sql += "       from legajos ";
            sql += "       where leg_dni=@dni ";
            DataTable dtLeg = db.GetDataTable(sql, db.GetParameter("dni", Convert.ToInt32(leg_dni)));
            sql = "insert into consultas_cabecera (sic_texto,sic_fecha_hora,sic_tic_id,sic_esc_id,sic_leg_id) values (@texto,getdate(),@tic_id,1,@leg_id)";
            db.ExecuteNonQuery(sql, db.GetParameter("texto",consulta.Texto,"tic_id",consulta.MotivoId,"leg_id",dtLeg.Rows[0]["leg_id"]));
            return true;
        }
        public bool ActualizaConsulta(Consultas consulta)
        {
            string sql = "";
            sql += "update consultas_cabecera set sic_texto=@texto,sic_tic_id=@tic_id where sic_id=@id";
            db.ExecuteNonQuery(sql, db.GetParameter("texto", consulta.Texto, "tic_id", consulta.MotivoId, "id", consulta.Id));
            return true;
        }
        public bool EliminaConsulta(int Id)
        {
            string sql = "";
            sql += "delete from consultas_cabecera where sic_id=@id";
            db.ExecuteNonQuery(sql, db.GetParameter("id", Id));
            return true;
        }

    }
}
