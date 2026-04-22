using System;
using System.Collections.Generic;
using System.Data;
using DAL;
using DAL.Models;

namespace EspacioSAF20
{
    public class UsuariosService
    {
        public BaseDataAccess db = new BaseDataAccess();

        public Usuarios TraeUsuario(int DNI)
        {
            Usuarios usuario = new Usuarios();
            string sql = "";
            sql += "select top 1 leg_id as id,leg_perfil_mic20 as Perfil,leg_apellido+', '+leg_nombres as fullname,isnull(leg_mail,'') as mail,isnull(leg_alta_micpersonas20,convert(bit,0)) as enmic20,leg_password as password,leg_organi_anterior as escalafon ";
            sql += "       from haberes..legajos ";
            sql += "       where leg_dni = @dni ";
            DataTable dtUsu = db.GetDataTable(sql, db.GetParameter("dni", DNI));
            if (dtUsu.Rows.Count>0)
            {
                usuario.Id = Convert.ToInt32(dtUsu.Rows[0]["id"]);
                usuario.FullName = (string)dtUsu.Rows[0]["fullname"];
                usuario.Mail = (string)dtUsu.Rows[0]["mail"];
                usuario.Perfil = Convert.ToInt32(dtUsu.Rows[0]["perfil"]);
                usuario.EnMicPersonas20 = (bool)dtUsu.Rows[0]["enmic20"];
                usuario.Password = (string)dtUsu.Rows[0]["password"];
                usuario.Escalafon = Convert.ToInt32(dtUsu.Rows[0]["escalafon"]);
            }
            else
            {
                usuario.Id = 0;
                usuario.EnMicPersonas20 = false;
                usuario.Password = "";
            }
            return usuario;
        }
        public bool UpdateEstado(Usuarios usuario)
        {
            string sql = "";
            sql += "update haberes..legajos set leg_alta_micpersonas20=@alta,leg_password=@password where leg_id=@id";
            db.ExecuteNonQuery(sql, db.GetParameter("id", usuario.Id, "alta", usuario.EnMicPersonas20,"password",usuario.Password));
            return true;
        }
        public IEnumerable<Grados> TraeGrados()
        {
            var grados = new List<Grados>();
            string sql = "";
            sql += "select cat_id as id,fue_nombre + ' - '+ cat_nombre as nombre,fue_id ";
            sql += "       from categorias ";
            sql += "            inner join Destinos on cat_fue_id=fue_id ";
            sql += "       where fue_id in (1,2,3) ";
            sql += "       order by fue_id,cat_id ";
            DataTable dtGra = db.GetDataTable(sql, null);
            foreach (DataRow drgra in dtGra.Rows)
            {
                var grado = new Grados();
                grado.Id = Convert.ToInt32(drgra["id"]);
                grado.Nombre = Convert.ToString(drgra["nombre"]);
                grados.Add(grado);
            }
            return grados;
        }
    }
}