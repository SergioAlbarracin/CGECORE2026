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
using System.IO;
using QRCoder;
using System.Drawing;

namespace MicPersonas20
{
    public class EnrolamientosService
    {
        public BaseDataAccess db = new BaseDataAccess();

        public IEnumerable<Enrolamientos> TraeEnrolamientos(string mailusuario,string mailpersona)
        {
            string sql = "";
            sql += "select enb_fecha,teb_nombre,enb_observaciones,leg_apellido,leg_nombres,leg_dni,enb_id,teb_id,usu_fullname,ese_nombre ";
            sql += "       from iaf_haberes..enrolamientos_biometricos ";
            sql += "            inner join tipos_enrolamientos_biometricos on enb_teb_id=teb_id ";
            sql += "            inner join legajos on enb_leg_id=leg_id ";
            sql += "            inner join iaf_sce..usuarios_global on enb_usu_id=usu_codigo ";
            sql += "            inner join estados_enrolamientos on enb_ese_id=ese_id ";
            sql += "       where usu_mail=@mailusuario or leg_mail=@mailpersona ";
            sql += "       order by enb_fecha desc ";
            DataTable dtEnb = db.GetDataTable(sql, db.GetParameter("mailusuario", mailusuario,"mailpersona",mailpersona));
            List<Enrolamientos> ListaEnb = new List<Enrolamientos>();
            foreach (DataRow drEnb in dtEnb.Rows)
            {
                var enrolamiento = new Enrolamientos();
                enrolamiento.FechaHora =Convert.ToDateTime(drEnb["enb_fecha"]);
                enrolamiento.Id = Convert.ToInt64(drEnb["enb_id"]);
                enrolamiento.Observaciones = Convert.ToString(drEnb["enb_observaciones"]);
                enrolamiento.Apellido = Convert.ToString(drEnb["leg_apellido"]);
                enrolamiento.Nombres = Convert.ToString(drEnb["leg_nombres"]);
                enrolamiento.FullName = Convert.ToString(drEnb["usu_fullname"]);
                enrolamiento.DNI = Convert.ToInt32(drEnb["leg_dni"]);
                enrolamiento.TipoNombre = Convert.ToString(drEnb["teb_nombre"]);
                enrolamiento.TipoId = Convert.ToInt32(drEnb["teb_id"]);
                enrolamiento.EstadoEnrolamiento = Convert.ToString(drEnb["ese_nombre"]);
                ListaEnb.Add(enrolamiento);
            }
            return ListaEnb;
        }
        public IEnumerable<TiposEnrolamientos> TraeTiposEnrolamientos()
        {
            var tiposenrolamientos = new List<TiposEnrolamientos>();
            string sql = "";
            sql += "select teb_id,teb_nombre ";
            sql += "       from tipos_enrolamientos_biometricos ";
            sql += "       order by teb_id ";
            DataTable dtTeb = db.GetDataTable(sql, null);
            foreach (DataRow drTeb in dtTeb.Rows)
            {
                var tipoenrolamiento = new TiposEnrolamientos();
                tipoenrolamiento.Id = Convert.ToInt32(drTeb["teb_id"]);
                tipoenrolamiento.Nombre = Convert.ToString(drTeb["teb_nombre"]);
                tiposenrolamientos.Add(tipoenrolamiento);
            }
            return tiposenrolamientos;
        }
        public Enrolamientos TraeEnrolamiento(int id)
        {
            string sql = "";
            sql += "select enb_fecha,teb_nombre,enb_observaciones,leg_apellido,leg_nombres,leg_dni,enb_id,teb_id,usu_fullname,leg_id,leg_foto ";
            sql += "       from iaf_haberes..enrolamientos_biometricos ";
            sql += "            inner join tipos_enrolamientos_biometricos on enb_teb_id=teb_id ";
            sql += "            inner join legajos on enb_leg_id=leg_id ";
            sql += "            inner join iaf_sce..usuarios_global on enb_usu_id=usu_codigo ";
            sql += "       where enb_id=@id ";
            DataTable dtEnb = db.GetDataTable(sql, db.GetParameter("id", id));
            var enrolamiento = new Enrolamientos();
            enrolamiento.FechaHora = Convert.ToDateTime(dtEnb.Rows[0]["enb_fecha"]);
            enrolamiento.Id = Convert.ToInt64(dtEnb.Rows[0]["enb_id"]);
            enrolamiento.Observaciones = Convert.ToString(dtEnb.Rows[0]["enb_observaciones"]);
            enrolamiento.Apellido = Convert.ToString(dtEnb.Rows[0]["leg_apellido"]);
            enrolamiento.Nombres = Convert.ToString(dtEnb.Rows[0]["leg_nombres"]);
            enrolamiento.FullName = Convert.ToString(dtEnb.Rows[0]["usu_fullname"]);
            enrolamiento.DNI = Convert.ToInt32(dtEnb.Rows[0]["leg_dni"]);
            enrolamiento.TipoNombre = Convert.ToString(dtEnb.Rows[0]["teb_nombre"]);
            enrolamiento.TipoId = Convert.ToInt32(dtEnb.Rows[0]["teb_id"]);
            enrolamiento.PersonaId= Convert.ToInt64(dtEnb.Rows[0]["leg_id"]);
            if (dtEnb.Rows[0]["leg_foto"] != DBNull.Value)
            {
                enrolamiento.Foto = (byte[])dtEnb.Rows[0]["leg_foto"];
            }
            return enrolamiento;
        }
        public bool InsertaEnrolamiento(Enrolamientos enrolamiento, string leg_mail)
        {
            string sql = "";
            sql += "select usu_codigo ";
            sql += "       from iaf_sce..usuarios_global ";
            sql += "       where usu_mail=@mail ";
            DataTable dtUsu = db.GetDataTable(sql, db.GetParameter("mail", leg_mail));
            sql = "select leg_id,leg_biometrico_actual ";
            sql += "       from iaf_haberes..legajos ";
            sql += "       where leg_id=@id ";
            DataTable dtLeg = db.GetDataTable(sql, db.GetParameter("id", enrolamiento.PersonaId));
            if (dtLeg.Rows.Count==0)
            {
                return false;
            }
            string HashQR = enrolamiento.Id.ToString() + DateTime.Now.ToString();
            var stream = new MemoryStream();
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(HashQR, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);
            qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
            byte[] qr = stream.ToArray();
            sql = "insert into iaf_haberes..enrolamientos_biometricos (enb_usu_id,enb_leg_id,enb_fecha,enb_teb_id,enb_observaciones,enb_hash,enb_ese_id,enb_qr) values (@usu_id,@leg_id,getdate(),@teb_id,@observaciones,@hash,1,@qr)";
            db.ExecuteNonQuery(sql, db.GetParameter("usu_id", dtUsu.Rows[0]["usu_codigo"], "leg_id", dtLeg.Rows[0]["leg_id"], "teb_id", enrolamiento.TipoId,"observaciones",enrolamiento.Observaciones,"hash",dtLeg.Rows[0]["leg_biometrico_actual"],"qr",qr));
            if (enrolamiento.TipoId==3)
            {
                db.ExecuteNonQuery("update legajos set leg_permite_enrolamiento=1,leg_permite_supervivencia=0 where leg_id=@leg_id", db.GetParameter("leg_id", dtLeg.Rows[0]["leg_id"]));
            }
            else
            {
                db.ExecuteNonQuery("update legajos set leg_permite_enrolamiento_biometrico=1,leg_permite_supervivencia_biometrica=0 where leg_id=@leg_id", db.GetParameter("leg_id", dtLeg.Rows[0]["leg_id"]));
            }
            return true;
        }
        public bool ActualizaEnrolamiento(Enrolamientos enrolamiento)
        {
            string sql = "";
            sql += "update iaf_haberes..enrolamientos_biometricos set enb_teb_id=@teb_id,enb_observaciones=@observaciones where enb_id=@id";
            db.ExecuteNonQuery(sql, db.GetParameter("teb_id", enrolamiento.TipoId, "observaciones", enrolamiento.Observaciones, "id", enrolamiento.Id));
            return true;
        }
        public bool EliminaEnrolamiento(int Id)
        {
            string sql = "";
            sql += "delete from iaf_haberes..enrolamientos_biometricos where enb_id=@id";
            db.ExecuteNonQuery(sql, db.GetParameter("id", Id));
            return true;
        }
    }
}