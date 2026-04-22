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
    public class PersonasService
    {
        public BaseDataAccess db = new BaseDataAccess();

        public Personas TraePersonas(string leg_dni)
        {
            Personas persona = new Personas();
            string sql = "";
            sql += "select top 1 id,isnull(b.leg_id,0) as milid,isnull(c.leg_id,0) as civid,b.leg_apellido,b.leg_nombres,b.leg_fec_nac,uni_nombre,cat_nombre,b.leg_foto,cat_abrev,isnull(b.leg_telefono,'') as leg_telefono,isnull(b.leg_celular,'') as leg_celular,isnull(b.leg_mail,'') as leg_mail,isnull(a.geo_latitud,0) as geo_latitud,isnull(a.geo_longitud,0) as geo_longitud,b.leg_password,isnull(b.leg_alta_MicPersonas20,convert(bit,0)) as leg_alta_MicPersonas20,case when b.leg_organi_anterior=1 then 'Militar' else case when b.leg_organi_anterior=2 then 'Docente' else 'Civil' end end as tip_nombre,isnull(sub_nombre,'') as sub_nombre,isnull(sub_domicilio,'') as sub_domicilio,b.leg_dni ";
            sql += "       from legajos as b ";
            sql += "            inner join unidades on b.leg_uni_id=uni_id ";
            sql += "            inner join categorias on b.leg_cat_id=cat_id ";
            sql += "            inner join micpersonas20..personas on b.leg_dni=dni ";
            sql += "			left outer join Sucursales_BNA on convert(int,substring(b.leg_cuenta_bna,1,4))=sub_codigo ";
            sql += "            left outer join geo_localidades as a on sub_codigo_postal=a.geo_codigo_postal ";
            sql += "            left outer join personal_civil..legajos_cabecera as c on b.leg_nou=c.leg_nro_legajo ";
            sql += "       where b.leg_dni = @dni ";
            DataTable dtPer = db.GetDataTable(sql, db.GetParameter("dni",Convert.ToInt32(leg_dni)));
            if (dtPer.Rows.Count>0)
            {
                persona.Id = Convert.ToInt32(dtPer.Rows[0]["id"]);
                persona.LegajoId= Convert.ToInt32(dtPer.Rows[0]["milid"]);
                persona.CivilId = Convert.ToInt32(dtPer.Rows[0]["civid"]);
                persona.Nombres = (string)dtPer.Rows[0]["leg_nombres"];
                persona.Apellido = (string)dtPer.Rows[0]["leg_apellido"];
                persona.FechaNacimiento = (DateTime)dtPer.Rows[0]["leg_fec_nac"];
                persona.Destino = (string)dtPer.Rows[0]["uni_nombre"];
                persona.DNI = Convert.ToInt32(dtPer.Rows[0]["leg_dni"]);
                persona.Grado = (string)dtPer.Rows[0]["cat_nombre"];
                persona.GradoAbreviatura = (string)dtPer.Rows[0]["cat_abrev"];
                persona.TipoPersonal = (string)dtPer.Rows[0]["tip_nombre"];
                persona.Celular = (string)dtPer.Rows[0]["leg_celular"];
                persona.Telefono = (string)dtPer.Rows[0]["leg_telefono"];
                persona.Email = (string)dtPer.Rows[0]["leg_mail"];
                persona.LatitudCobro = (string)dtPer.Rows[0]["geo_latitud"];
                persona.LongitudCobro = (string)dtPer.Rows[0]["geo_longitud"];
                persona.Password = (string)dtPer.Rows[0]["leg_password"];
                persona.EnMicPersonas20 = (bool)dtPer.Rows[0]["leg_alta_MicPersonas20"];
                persona.LugarCobro = (string)dtPer.Rows[0]["sub_nombre"] + " - " + (string)dtPer.Rows[0]["sub_domicilio"];
                if (dtPer.Rows[0]["leg_foto"] != DBNull.Value)
                {
                    persona.Foto = (byte[])dtPer.Rows[0]["leg_foto"];
                }
            }
            else
            {
                persona.Id = 0;
            }
            
            return persona;
        }
        public bool ExisteUser20(string leg_mail)
        {
            string sql = "";
            sql += "select count(*) as cantidad from MicPersonas20..aspnetusers where username=@mail";
            DataTable dtPer = db.GetDataTable(sql, db.GetParameter("mail", leg_mail));
            if (Convert.ToInt32(dtPer.Rows[0]["cantidad"])==0)
            {
                return false;
            }
            return true;
        }

        public Personas ValidaRegistro(string leg_mail,Int64 leg_cuil,DateTime leg_fecha_nacimiento,int leg_cat_id)
        {
            Personas persona = new Personas();
            string sql = "";
            sql += "select top 1 leg_id,leg_apellido,leg_nombres,leg_fec_nac,fue_nombre,tip_nombre,cat_nombre,leg_mail,leg_password,isnull(leg_alta_MicPersonas20,convert(bit,0)) as leg_alta_MicPersonas20 ";
            sql += "       from legajos ";
            sql += "            inner join Destinos on leg_fue_id=fue_id ";
            sql += "            inner join tipos_personal on leg_tip_id=tip_id ";
            sql += "            inner join categorias on leg_cat_id=cat_id ";
            sql += "       where leg_cuil=@leg_cuil and convert(date,leg_fec_nac)=convert(date,@leg_fec_nac) and leg_cat_id=@cat_id ";
            DataTable dtPer = db.GetDataTable(sql, db.GetParameter("leg_mail", leg_mail,"leg_cuil",leg_cuil,"leg_fec_nac",leg_fecha_nacimiento,"cat_id",leg_cat_id));
            if (dtPer.Rows.Count > 0)
            {
                persona.Id = Convert.ToInt32(dtPer.Rows[0]["leg_id"]);
                persona.Nombres = (string)dtPer.Rows[0]["leg_nombres"];
                persona.Apellido = (string)dtPer.Rows[0]["leg_apellido"];
                persona.FechaNacimiento = (DateTime)dtPer.Rows[0]["leg_fec_nac"];
                persona.Destino = (string)dtPer.Rows[0]["fue_nombre"];
                persona.Grado = (string)dtPer.Rows[0]["cat_nombre"];
                persona.TipoPersonal = (string)dtPer.Rows[0]["tip_nombre"];
                persona.Email = (string)dtPer.Rows[0]["leg_mail"];
                persona.Password = (string)dtPer.Rows[0]["leg_password"];
                persona.EnMicPersonas20 = (bool)dtPer.Rows[0]["leg_alta_MicPersonas20"];
            }
            else
            {
                persona.Id = 0;
            }
            return persona;
        }
        public Personas TraePersonaId(Int64 LegajoId)
        {
            Personas persona = new Personas();
            string sql = "";
            sql += "select top 1 leg_id,leg_apellido,leg_nombres,leg_fec_nac,fue_nombre,tip_nombre,cat_nombre,leg_foto,cat_abrev,leg_telefono,isnull(leg_celular,'') as leg_celular,leg_mail,res_nombre,isnull(a.geo_latitud,isnull(b.geo_latitud,0)) as geo_latitud,isnull(a.geo_longitud,isnull(b.geo_longitud,0)) as geo_longitud,res_domicilio,leg_password,isnull(leg_alta_MicPersonas20,convert(bit,0)) as leg_alta_MicPersonas20 ";
            sql += "       from legajos ";
            sql += "            inner join Destinos on leg_fue_id=fue_id ";
            sql += "            inner join tipos_personal on leg_tip_id=tip_id ";
            sql += "            inner join categorias on leg_cat_id=cat_id ";
            sql += "            inner join destinos_pagos on leg_zon_id=res_id ";
            sql += "			left outer join sce..Sucursales_BNA on leg_zon_id=sub_zon_id ";
            sql += "            left outer join geo_localidades as a on sub_codigo_postal=a.geo_codigo_postal ";
            sql += "			left outer join geo_localidades as b on res_codigo_postal=b.geo_codigo_postal ";
            sql += "       where leg_id = @id ";
            DataTable dtPer = db.GetDataTable(sql, db.GetParameter("id", LegajoId));
            if (dtPer.Rows.Count > 0)
            {
                persona.Id = Convert.ToInt32(dtPer.Rows[0]["leg_id"]);
                persona.Nombres = (string)dtPer.Rows[0]["leg_nombres"];
                persona.Apellido = (string)dtPer.Rows[0]["leg_apellido"];
                persona.FechaNacimiento = (DateTime)dtPer.Rows[0]["leg_fec_nac"];
                persona.Destino = (string)dtPer.Rows[0]["fue_nombre"];
                persona.Grado = (string)dtPer.Rows[0]["cat_nombre"];
                persona.GradoAbreviatura = (string)dtPer.Rows[0]["cat_abrev"];
                persona.TipoPersonal = (string)dtPer.Rows[0]["tip_nombre"];
                persona.Celular = (string)dtPer.Rows[0]["leg_celular"];
                persona.Telefono = (string)dtPer.Rows[0]["leg_telefono"];
                persona.Email = (string)dtPer.Rows[0]["leg_mail"];
                persona.LatitudCobro = (string)dtPer.Rows[0]["geo_latitud"];
                persona.LongitudCobro = (string)dtPer.Rows[0]["geo_longitud"];
                persona.Password = (string)dtPer.Rows[0]["leg_password"];
                persona.EnMicPersonas20 = (bool)dtPer.Rows[0]["leg_alta_MicPersonas20"];
                persona.LugarCobro = (string)dtPer.Rows[0]["res_nombre"] + " - " + (string)dtPer.Rows[0]["res_domicilio"];
                if (dtPer.Rows[0]["leg_foto"] != DBNull.Value)
                {
                    persona.Foto = (byte[])dtPer.Rows[0]["leg_foto"];
                }
            }
            else
            {
                persona.Id = 0;
            }
            return persona;
        }
        public bool UpdatePersonas(Personas persona)
        {
            string sql = "";
            sql += "update legajos set leg_mail=@mail,leg_celular=@celular,leg_telefono=@telefono where leg_id=@id";
            db.ExecuteNonQuery(sql, db.GetParameter("mail", persona.Email, "celular", persona.Celular, "telefono", persona.Telefono, "id", persona.LegajoId));
            if (persona.Foto!=null)
            {
                sql += "update legajos set leg_foto=@foto where leg_id=@id";
                db.ExecuteNonQuery(sql, db.GetParameter("foto", persona.Foto, "id", persona.LegajoId));
            }
            return true;
        }
        public bool UpdateEstado(Personas persona)
        {
            string sql = "";
            sql += "update legajos set leg_alta_MicPersonas20=@alta where leg_id=@id";
            db.ExecuteNonQuery(sql, db.GetParameter( "id", persona.LegajoId, "alta", persona.EnMicPersonas20));
            return true;
        }
        public bool UpdateFoto(Personas persona)
        {
            string sql = "";
            sql += "update legajos set leg_foto=@foto where leg_id=@id";
            db.ExecuteNonQuery(sql, db.GetParameter("foto", persona.Foto, "id", persona.LegajoId));
            return true;
        }
        public bool UpdateUsuario(Personas persona,string username)
        {
            string sql = "";
            sql += "update MicPersonas20..aspnetusers set username=@mail,normalizedusername=@mail,email=@mail,normalizedemail=@mail where username=@username";
            db.ExecuteNonQuery(sql, db.GetParameter("mail",persona.Email, "username", username));
            return true;
        }
        public IEnumerable<Personas> FiltraPersonas(string busqueda)
        {
            List<Personas> personas = new List<Personas>();
            if (busqueda==null)
            {
                return personas;
            }
            if (busqueda.Length==0)
            {
                return personas;
            }
            string apellido="", nombres="";
            Int64 dni = 0;
            if (Int64.TryParse(busqueda, out dni)==false)
            {
                if (busqueda.Split(",").Length>1)
                {
                    apellido = "%"+busqueda.Split(",")[0].Trim()+"%";
                    nombres = "%"+busqueda.Split(",")[1].Trim()+"%";
                }
                else
                {
                    apellido = "%" + busqueda.Trim() + "%";
                    nombres = "zzz";
                }
            }
            if (dni==0)
            {
                if (busqueda.Split(",").Length > 1)
                {
                    apellido = "%" + busqueda.Split(",")[0].Trim() + "%";
                    nombres = "%" + busqueda.Split(",")[1].Trim() + "%";
                }
                else
                {
                    apellido = "%balla%";
                    nombres = "zzz";
                }
            }
            string sql = "";
            sql += "select leg_id,isnull(leg_apellido,'') as leg_apellido,isnull(leg_nombres,'') as leg_nombres,isnull(fue_nombre,'') as fue_nombre,isnull(tip_nombre,'') as tip_nombre,isnull(cat_nombre,'') as cat_nombre,leg_dni ";
            sql += "       from legajos ";
            sql += "            inner join Destinos on leg_fue_id=fue_id ";
            sql += "            inner join tipos_personal on leg_tip_id=tip_id";
            sql += "            inner join categorias on leg_cat_id=cat_id ";
            sql += "       where (leg_dni = @dni or @dni=0) and (@dni>0 or (leg_apellido like @apellido and (leg_nombres like @nombres or @nombres='zzz')))";
            sql += "       order by leg_apellido,leg_nombres ";
            DataTable dtPer = db.GetDataTable(sql, db.GetParameter("dni", dni,"apellido",apellido,"nombres",nombres));
            foreach (DataRow drPer in dtPer.Rows)
            {
                Personas persona = new Personas();
                persona.Id = (Int64)drPer["leg_id"];
                persona.Nombres = (string)drPer["leg_nombres"];
                persona.Apellido = (string)drPer["leg_apellido"];
                persona.Destino = (string)drPer["fue_nombre"];
                persona.DNI = (Int64)drPer["leg_dni"];
                persona.Grado = (string)drPer["cat_nombre"];
                persona.TipoPersonal = (string)drPer["tip_nombre"];
                personas.Add(persona);
            }
            return personas;
        }
    }
}
