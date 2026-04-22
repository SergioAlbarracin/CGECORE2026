using System;
using System.Data;
using DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace MicPersonas20
{
    public class HaberesService
    {
        BaseDataAccess db = new BaseDataAccess();

        public IQueryable<LegajosDTO> TraePersonas(int LiquidacionId,string CodigoULH)
        {
            var personas = new List<LegajosDTO>();
            
            string sql = "";
            sql += "            select lip_id,cat_abrev,leg_apellido,leg_nombres,leg_dni,leg_nou,a.uni_abrev,leg_fec_ing,a.uni_codigo ";
            sql += "             from liquidaciones_personal ";
            sql += "                  inner join categorias on lip_cat_id=cat_id ";
            sql += "                  inner join legajos on lip_leg_id=leg_id ";
            sql += "                  inner join unidades as a on lip_uni_id=a.uni_id ";
            sql += "                  inner join unidades as b on a.uni_dep_uni_id=b.uni_id ";
            sql += "             where lip_liq_id=@liq_id and b.uni_codigo=@uni_codigo ";
            sql += "             union all ";
            sql += "            select lip_id,cat_nombre COLLATE DATABASE_DEFAULT as cat_abrev,leg_apellido COLLATE DATABASE_DEFAULT,leg_nombres COLLATE DATABASE_DEFAULT,leg_nro_documento as leg_dni,leg_nro_legajo as leg_nou,a.uni_abrev,leg_fec_ing,a.uni_codigo ";
            sql += "             from personal_civil..liquidaciones_personal ";
            sql += "                  inner join personal_civil..categorias on lip_cat_id=cat_id ";
            sql += "                  inner join personal_civil..legajos_cabecera on lip_leg_id=leg_id ";
            sql += "                  inner join personal_civil..unidades as c on lip_uni_id=c.uni_id ";
            sql += "                  inner join unidades as a on c.uni_codigo=a.uni_codigo COLLATE DATABASE_DEFAULT ";
            sql += "                  inner join unidades as b on a.uni_dep_uni_id=b.uni_id ";
            sql += "                  inner join personal_civil..liquidaciones as d on lip_liq_id=liq_id ";
            sql += "                  inner join liquidaciones as e on d.liq_periodo=e.liq_periodo and d.liq_til_id=e.liq_til_id ";
            sql += "             where e.liq_id=@liq_id and b.uni_codigo=@uni_codigo ";
            sql += "             order by leg_apellido,leg_nombres ";
            DataTable dtLiq = db.GetDataTable(sql, db.GetParameter("liq_id", LiquidacionId, "uni_codigo", CodigoULH));
            foreach (DataRow drLiq in dtLiq.Rows)
            {
                var persona = new LegajosDTO();
                persona.Apellido= drLiq["leg_apellido"].ToString();
                persona.Nombres= drLiq["leg_nombres"].ToString();
                persona.Categoria= drLiq["cat_abrev"].ToString();
                persona.DNI = drLiq["leg_dni"].ToString();
                persona.NOU= drLiq["leg_nou"].ToString();
                persona.Unidad= drLiq["uni_codigo"].ToString()+" - "+ drLiq["uni_abrev"].ToString();
                persona.Id= (int)drLiq["lip_id"];
                personas.Add(persona);
            }
            return personas.AsQueryable();
        }
            public IEnumerable<Haberes> TraeHaberes(string leg_dni,bool Administrador)
        {
            var liquidaciones = new List<Haberes>();
            string sql = "";
            sql += "select distinct liq_id,liq_nombre,liq_periodo,liq_fecha_emision,case when liq_ano<2018 then liq_fecha_emision else env_fecha_bna end as lip_pagado_fecha,1 as tipo";
            sql += "       from liquidaciones ";
            sql += "            inner join liquidaciones_personal on liq_id=lip_liq_id ";
            sql += "            inner join legajos on lip_leg_id=leg_id ";
            sql += "            left outer join envios_bna on env_tie_id=1 and env_mov_id=liq_id and env_fecha_anulacion is null ";
            sql += "       where leg_dni=@dni and (liq_mostrar_recibo=1 and lip_pagar=1 or @Administrador=1) and liq_til_id in (1,2,3)";
            sql += "union all ";
            sql += "select distinct b.liq_id,b.liq_nombre,b.liq_periodo,b.liq_fecha_emision,env_fecha_bna as lip_pagado_fecha,2 as tipo";
            sql += "       from personal_civil..liquidaciones as a ";
            sql += "            inner join personal_civil..liquidaciones_personal as e on liq_id=lip_liq_id ";
            sql += "            inner join personal_civil..legajos_cabecera as c on lip_leg_id=c.leg_id ";
            sql += "            inner join haberes..liquidaciones as b on a.liq_til_id=b.liq_til_id and a.liq_periodo=b.liq_periodo ";
            sql += "            left outer join envios_bna on env_tie_id=1 and env_mov_id=b.liq_id and env_fecha_anulacion is null ";
            sql += "       where c.leg_nro_documento=@dni and (b.liq_mostrar_recibo=1 or @Administrador=1) and b.liq_til_id in (1,2,3) ";
            sql += "            and not exists (select leg_id from haberes..legajos as d inner join haberes..liquidaciones_personal as e on d.leg_id=e.lip_leg_id where c.leg_nro_documento=d.leg_dni and e.lip_liq_id=b.liq_id) ";
            sql += "union all ";
            sql += "select distinct b.liq_id,'Exterior - '+b.liq_nombre as liq_nombre,b.liq_periodo,b.liq_fecha_emision,b.liq_fecha_emision as lip_pagado_fecha,3 as tipo";
            sql += "       from haberes_exterior..liquidaciones as a ";
            sql += "            inner join haberes_exterior..liquidaciones_personal on a.liq_id=lip_liq_id ";
            sql += "            inner join haberes_exterior..legajos on lip_leg_id=leg_id ";
            sql += "            inner join haberes..liquidaciones as b on a.liq_til_id=b.liq_til_id and a.liq_periodo=b.liq_periodo ";
            sql += "       where leg_dni=@dni and b.liq_mostrar=1 and b.liq_til_id in (1,2,3) ";
            sql += "       order by liq_periodo desc ";
            DataTable dtLiq = db.GetDataTable(sql, db.GetParameter("dni", Convert.ToInt32(leg_dni),"administrador",Administrador));
            foreach (DataRow drLiq in dtLiq.Rows)
            {
                var liquidacion = new Haberes();
                liquidacion.Descripcion = (string)drLiq["liq_nombre"];
                liquidacion.Fecha = (DateTime)drLiq["liq_fecha_emision"];
                liquidacion.Id = (int)drLiq["liq_id"];
                liquidacion.EstadoPago = "Pendiente Envio a BNA";
                liquidacion.EstadoPagoId = 1;
                liquidacion.EstadoCertificado = "Certificacion Manual";
                liquidacion.EstadoCertificadoId = 3;
                liquidacion.Tipo = (int)drLiq["tipo"];
                if (drLiq["lip_pagado_fecha"] != DBNull.Value)
                {
                    liquidacion.EstadoPago = "Enviado a BNA: " + Convert.ToDateTime(drLiq["lip_pagado_fecha"]).ToString("dd/MM/yyyy");
                    liquidacion.EstadoPagoId = 2;
                }
                liquidaciones.Add(liquidacion);
            }
            return liquidaciones;
        }

        public Haberes TraeUltimoRecibo(string leg_dni, bool Administrador)
        {
            var liquidacion = new Haberes();
            string sql = "";
            sql += "select top 1 liq_id,liq_nombre,liq_periodo,liq_fecha_emision,case when liq_ano<2018 then liq_fecha_emision else env_fecha_bna end as lip_pagado_fecha,1 as tipo";
            sql += "       from liquidaciones ";
            sql += "            inner join liquidaciones_personal on liq_id=lip_liq_id ";
            sql += "            inner join legajos on lip_leg_id=leg_id ";
            sql += "            left outer join envios_bna on env_tie_id=1 and env_mov_id=liq_id and env_fecha_anulacion is null ";
            sql += "       where leg_dni=@dni and (liq_mostrar_recibo=1) and liq_til_id in (1)";
            sql += "order by liq_periodo desc ";
            DataTable dtLiq = db.GetDataTable(sql, db.GetParameter("dni", Convert.ToInt32(leg_dni), "administrador", Administrador));
            if (dtLiq.Rows.Count==1)
            {
                DataRow drLiq = dtLiq.Rows[0];
                liquidacion.Id = (int)drLiq["liq_id"];
                liquidacion.Tipo = (int)drLiq["tipo"];
            }
            sql = "select top 1 b.liq_id,b.liq_nombre,b.liq_periodo,b.liq_fecha_emision,env_fecha_bna as lip_pagado_fecha,2 as tipo";
            sql += "       from personal_civil..liquidaciones as a ";
            sql += "            inner join personal_civil..liquidaciones_personal as e on liq_id=lip_liq_id ";
            sql += "            inner join personal_civil..legajos_cabecera as c on lip_leg_id=c.leg_id ";
            sql += "            inner join haberes..liquidaciones as b on a.liq_til_id=b.liq_til_id and a.liq_periodo=b.liq_periodo ";
            sql += "            left outer join envios_bna on env_tie_id=1 and env_mov_id=b.liq_id and env_fecha_anulacion is null ";
            sql += "       where c.leg_nro_documento=@dni and (b.liq_mostrar_recibo=1) and b.liq_til_id in (1,2,3) ";
            sql += "            and not exists (select leg_id from haberes..legajos as d inner join haberes..liquidaciones_personal as e on d.leg_id=e.lip_leg_id where c.leg_nro_documento=d.leg_dni and e.lip_liq_id=b.liq_id) ";
            sql += "order by liq_periodo desc ";
            dtLiq = db.GetDataTable(sql, db.GetParameter("dni", Convert.ToInt32(leg_dni), "administrador", Administrador));
            if (dtLiq.Rows.Count == 1)
            {
                DataRow drLiq = dtLiq.Rows[0];
                liquidacion.Id = (int)drLiq["liq_id"];
                liquidacion.Tipo = (int)drLiq["tipo"];
            }
            return liquidacion;
        }
    }
}
