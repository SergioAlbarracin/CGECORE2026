using System;
using System.Data;
using DAL.Models;
using System.Collections.Generic;

namespace MicPersonas20
{
    public class FamiliaresService
    {
        public BaseDataAccess db = new BaseDataAccess();

        public IEnumerable<FamiliaresDTO> TraeFamiliares(string leg_dni)
        {
            List<FamiliaresDTO> familiares = new List<FamiliaresDTO>();
            string sql = "";
            sql += "select fam_id,fam_apellido,fam_nombres,fam_cuil,case when fam_discapacitado=1 then 'SI' else 'NO' end as discapacitado,fam_fec_casamiento,fam_fec_nacimiento,prt_nombre,fam_dni ";
            sql += "       from legajos_familiares ";
            sql += "            inner join legajos on fam_leg_id=leg_id ";
            sql += "            inner join tipos_parentescos on fam_prt_id=prt_id ";
            sql += "       where leg_dni = @dni ";
            DataTable dtFam = db.GetDataTable(sql, db.GetParameter("dni",Convert.ToInt32(leg_dni)));
            foreach (DataRow drFam in dtFam.Rows)
            {
                FamiliaresDTO familiar = new FamiliaresDTO();
                familiar.Apellido = Convert.ToString(drFam["fam_apellido"]);
                familiar.Cuil = Convert.ToString(drFam["fam_cuil"]);
                familiar.Discapacidad = Convert.ToString(drFam["discapacitado"]);
                if (drFam["fam_fec_casamiento"] != DBNull.Value)
                {
                    familiar.FechaCasamiento = Convert.ToDateTime(drFam["fam_fec_casamiento"]).ToString("dd/MM/yyyy");
                }
                else
                {
                    familiar.FechaCasamiento = "";
                }
                if (drFam["fam_fec_nacimiento"] != DBNull.Value)
                {
                    familiar.FechaNacimiento = Convert.ToDateTime(drFam["fam_fec_nacimiento"]).ToString("dd/MM/yyyy");
                }
                else
                {
                    familiar.FechaNacimiento = "";
                }
                familiar.Id = Convert.ToInt32(drFam["fam_id"]);
                familiar.Nombres = Convert.ToString(drFam["fam_nombres"]);
                familiar.NumeroDocumento = Convert.ToInt32(drFam["fam_dni"]);
                familiar.Parentesco = Convert.ToString(drFam["prt_nombre"]);
                familiares.Add(familiar);
            }
            return familiares;
        }
    }
}
