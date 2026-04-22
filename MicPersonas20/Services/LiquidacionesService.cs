using System;
using System.Data;
using DAL.Models;
using System.Collections.Generic;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Logical;

namespace MicPersonas20
{
    public class LiquidacionesService
    {
        BaseDataAccess db = new BaseDataAccess();

        public IEnumerable<Liquidaciones> TraeLiquidaciones(string leg_dni,bool Administrador)
        {
            var liquidaciones = new List<Liquidaciones>();
            string sql = "";
            sql += "select distinct lip_id as liq_id,liq_nombre collate DATABASE_DEFAULT as liq_nombre,liq_periodo,liq_fecha_emision,case when liq_ano<2018 then liq_fecha_emision else env_fecha_bna end as lip_pagado_fecha,1 as tipo,leg_id as personaid ";
            sql += "       from liquidaciones ";
            sql += "            inner join liquidaciones_personal on liq_id=lip_liq_id ";
            sql += "            inner join legajos on lip_leg_id=leg_id ";
            sql += "            left outer join (select env_mov_id,env_fecha_bna,enr_leg_id from envios_bna inner join envios_bna_renglones on enr_env_id=env_id inner join legajos on enr_leg_id=leg_id where env_tie_id in (1,3) and env_fecha_anulacion is null and leg_dni=@dni and env_fecha_anulacion is null) as enr on env_mov_id=liq_id and enr_leg_id=leg_id ";
            sql += "       where leg_dni=@dni and liq_mostrar_recibo=1 and liq_til_id in (5,6,7) ";
            sql += "union all ";
            sql += "select distinct via_id as liq_id,'Viatico - '+isnull(via_destino,'') collate DATABASE_DEFAULT as liq_nombre,convert(int,format(via_fecha,'yyyyMM')) as liq_periodo,via_fecha as liq_fecha_emision,env_fecha_bna as lip_pagado_fecha,2 as tipo,leg_id as personaid  ";
            sql += "       from sce..viaticos_pais ";
            sql += "            inner join sce..rendiciones_viaticos on via_rev_id=rev_id ";
            sql += "            inner join legajos on via_per_id=leg_id ";
            sql += "            left outer join (select env_mov_id,env_fecha_bna,enr_leg_id,env_id from envios_bna inner join envios_bna_renglones on enr_env_id=env_id inner join legajos on enr_leg_id=leg_id where env_tie_id in (2,6) and env_fecha_anulacion is null and leg_dni=@dni and env_fecha_anulacion is null) as enr on env_mov_id=rev_id and enr_leg_id=leg_id ";
            sql += "       where leg_dni=@dni and (rev_nro_sidif is not null or env_id is not null) ";
            sql += "union all ";
            sql += "select distinct via_id as liq_id,'Viatico - '+isnull(via_destino,'') collate DATABASE_DEFAULT as liq_nombre,convert(int,format(via_fecha,'yyyyMM')) as liq_periodo,via_fecha as liq_fecha_emision,env_fecha_bna as lip_pagado_fecha,2 as tipo,enr_leg_id as PersonaId ";
            sql += "       from sce..viaticos_pais ";
            sql += "            inner join sce..rendiciones_viaticos on via_rev_id=rev_id ";
            sql += "            inner join personal_civil..legajos_cabecera on via_per_id=leg_id ";
            sql += "            left outer join (select env_mov_id,env_fecha_bna,enr_leg_id,env_id from envios_bna inner join envios_bna_renglones on enr_env_id=env_id inner join personal_civil..legajos_cabecera on enr_leg_id=leg_id where env_tie_id in (2,6) and env_fecha_anulacion is null and leg_nro_documento=@dni and env_fecha_anulacion is null) as enr on env_mov_id=rev_id and enr_leg_id=leg_id ";
            sql += "       where leg_nro_documento=@dni and (rev_nro_sidif is not null or env_id is not null) ";
            sql += "union all ";
            sql += "select distinct gcc_id as liq_id,tig_nombre+' - '+gcc_descripcion collate DATABASE_DEFAULT as liq_nombre,convert(int,format(gcc_fecha,'yyyyMM')) as liq_periodo,gcc_fecha as liq_fecha_emision,env_fecha_bna as lip_pagado_fecha,3 as tipo,leg_id as personaid  ";
            sql += "       from sce..comidas_calefaccion ";
            sql += "            inner join sce..rendiciones_comidas on gcc_reg_id=reg_id ";
            sql += "            inner join sce..tipos_gastos_comida on gcc_tig_id=tig_id ";
            sql += "            inner join legajos on gcc_per_id=leg_id ";
            sql += "            left outer join (select env_mov_id,env_fecha_bna,enr_leg_id from envios_bna inner join envios_bna_renglones on enr_env_id=env_id inner join legajos on enr_leg_id=leg_id where env_tie_id in (2,6) and env_fecha_anulacion is null and leg_dni=@dni and env_fecha_anulacion is null) as enr on env_mov_id=reg_id and enr_leg_id=leg_id ";
            sql += "       where leg_dni=@dni and reg_nro_sidif is not null and gcc_fecha is not null ";
            sql += "union all ";
            sql += "select distinct lip_id as liq_id,con_nombre+' - '+liq_nombre collate DATABASE_DEFAULT as liq_nombre,liq_periodo,liq_fecha_emision,case when liq_ano<2018 then liq_fecha_emision else a.fechapago end as lip_pagado_fecha,con_recibo_id as tipo,leg_id as personaid  ";
            sql += "       from liquidaciones ";
            sql += "            inner join liquidaciones_personal on liq_id=lip_liq_id ";
            sql += "            inner join legajos on lip_leg_id=leg_id ";
            sql += "            inner join liquidaciones_renglones on lir_leg_id=lip_leg_id and lir_liq_id=lip_liq_id ";
            sql += "            inner join conceptos on lir_con_id=con_id ";
            sql += "            inner join micpersonas20..liquidacionesmensuales as a on liq_periodo=a.periodo and liq_til_id=a.tipoid ";
            sql += "       where leg_dni=@dni and (liq_mostrar_recibo=1 or @Administrador=1) and liq_til_id in (1,2,3) and con_recibo_id is not null and periodo<202310";
            sql += "union all ";
            sql += "select distinct lm.id as liq_id,co.Nombre+' - '+lm.nombre as liq_nombre,lm.periodo as liq_periodo,lm.FechaEmisionRecibo as liq_fecha_emision,lm.FechaPago as lip_pagado_fecha,10 as tipo,lr.id as personaid ";
            sql += "    from micpersonas20..liquidacionesmensuales lm ";
            sql += "        inner join micpersonas20..liquidacionespersonas lp on lm.id=lp.LiquidacionId ";
            sql += "        inner join micpersonas20..personas pe on lp.PersonaId=pe.id ";
            sql += "        inner join MicPersonas20..LiquidacionesRenglones lr on lr.PersonaId=lp.id ";
            sql += "        inner join MicPersonas20..ConceptosHaberes co on lr.ConceptoId=co.id ";
            sql += "    where pe.dni=@dni and (lm.FechaEmisionRecibo is not null or @Administrador=1) and ((lm.TipoId in (1,2,3) and (co.ReciboAparte>0 and co.PeriodoInicioReciboAparte<=lm.periodo))) and lm.periodo>202309 ";
            sql += "union all ";
            sql += "select distinct lm.id as liq_id,lm.nombre as liq_nombre,lm.periodo as liq_periodo,lm.FechaEmisionRecibo as liq_fecha_emision,lm.FechaPago as lip_pagado_fecha,11 as tipo,lp.id as personaid ";
            sql += "    from micpersonas20..liquidacionesmensuales lm ";
            sql += "        inner join micpersonas20..liquidacionespersonas lp on lm.id=lp.LiquidacionId ";
            sql += "        inner join micpersonas20..personas pe on lp.PersonaId=pe.id ";
            sql += "    where pe.dni=@dni and (lm.Fechapublicacionulh is not null or @Administrador=1) and ((lm.TipoId in (5)) ) and lm.periodo>202309 ";
            sql += "union all ";
            sql += "select distinct lm.id as liq_id,'GIT - '+lm.nombre as liq_nombre,lm.periodo as liq_periodo,lm.FechaEmisionRecibo as liq_fecha_emision,lm.FechaPago as lip_pagado_fecha,12 as tipo,lr.id as personaid ";
            sql += "    from micpersonas20..liquidacionesmensuales lm ";
            sql += "        inner join micpersonas20..liquidacionespersonas lp on lm.id=lp.LiquidacionId ";
            sql += "        inner join micpersonas20..personas pe on lp.PersonaId=pe.id ";
            sql += "        inner join MicPersonas20..LiquidacionesRenglones lr on lr.PersonaId=lp.id ";
            sql += "        inner join MicPersonas20..ConceptosHaberes co on lr.ConceptoId=co.id ";
            sql += "    where pe.dni=@dni and (lm.FechaEmisionRecibo is not null or @Administrador=1) and ((lm.TipoId in (1,2,3) and (co.GIT=1))) ";
            sql += "       order by liq_periodo desc ";
            DataTable dtLiq = db.GetDataTable(sql, db.GetParameter("dni", Convert.ToInt32(leg_dni),"administrador",Administrador));
            foreach (DataRow drLiq in dtLiq.Rows)
            {
                if (drLiq["PersonaId"]!=DBNull.Value)
                {
                    var liquidacion = new Liquidaciones();
                    liquidacion.Descripcion = (string)drLiq["liq_nombre"];
                    if (drLiq["liq_fecha_emision"] != DBNull.Value)
                    {
                        liquidacion.Fecha = (DateTime)drLiq["liq_fecha_emision"];
                    }
                    liquidacion.Estado = "Pendiente Envio a BNA";
                    liquidacion.EstadoId = 1;
                    liquidacion.Tipo = (int)drLiq["tipo"];
                    if (liquidacion.Tipo<4)
                    {
                        liquidacion.Id = Convert.ToInt32(drLiq["liq_id"]);
                    }
                    else
                    {
                        liquidacion.Id = Convert.ToInt32(drLiq["PersonaId"]);
                    }
                    liquidacion.PersonaId = Convert.ToInt32(drLiq["PersonaId"]);
                    if (drLiq["lip_pagado_fecha"] != DBNull.Value)
                    {
                        liquidacion.Estado = "Enviado a BNA: " + Convert.ToDateTime(drLiq["lip_pagado_fecha"]).ToString("dd/MM/yyyy");
                        liquidacion.EstadoId = 2;
                    }
                    liquidaciones.Add(liquidacion);
                }
            }
            return liquidaciones;
        }
        public IEnumerable<Liquidaciones> TraeLiquidacionesViaticos(string leg_dni, bool Administrador)
        {
            var liquidaciones = new List<Liquidaciones>();
            string sql = "";
            sql += "select distinct via_id as liq_id,'Viatico - '+isnull(via_destino,'') collate DATABASE_DEFAULT as liq_nombre,convert(int,format(via_fecha,'yyyyMM')) as liq_periodo,via_fecha as liq_fecha_emision,env_fecha_bna as lip_pagado_fecha,2 as tipo,leg_id as personaid  ";
            sql += "       from sce..viaticos_pais ";
            sql += "            inner join sce..rendiciones_viaticos on via_rev_id=rev_id ";
            sql += "            inner join legajos on via_per_id=leg_id ";
            sql += "            left outer join (select env_mov_id,env_fecha_bna,enr_leg_id,env_id from envios_bna inner join envios_bna_renglones on enr_env_id=env_id inner join legajos on enr_leg_id=leg_id where env_tie_id in (2,6) and env_fecha_anulacion is null and leg_dni=@dni and env_fecha_anulacion is null) as enr on env_mov_id=rev_id and enr_leg_id=leg_id ";
            sql += "       where leg_dni=@dni and (rev_nro_sidif is not null or env_id is not null) ";
            sql += "       order by liq_periodo desc ";
            DataTable dtLiq = db.GetDataTable(sql, db.GetParameter("dni", Convert.ToInt32(leg_dni), "administrador", Administrador));
            foreach (DataRow drLiq in dtLiq.Rows)
            {
                if (drLiq["PersonaId"] != DBNull.Value)
                {
                    var liquidacion = new Liquidaciones();
                    liquidacion.Descripcion = (string)drLiq["liq_nombre"];
                    if (drLiq["liq_fecha_emision"] != DBNull.Value)
                    {
                        liquidacion.Fecha = (DateTime)drLiq["liq_fecha_emision"];
                    }
                    liquidacion.Id = (int)drLiq["liq_id"];
                    liquidacion.Estado = "Pendiente Envio a BNA";
                    liquidacion.EstadoId = 1;
                    liquidacion.Tipo = (int)drLiq["tipo"];
                    liquidacion.PersonaId = Convert.ToInt32(drLiq["PersonaId"]);
                    if (drLiq["lip_pagado_fecha"] != DBNull.Value)
                    {
                        liquidacion.Estado = "Enviado a BNA: " + Convert.ToDateTime(drLiq["lip_pagado_fecha"]).ToString("dd/MM/yyyy");
                        liquidacion.EstadoId = 2;
                    }
                    liquidaciones.Add(liquidacion);
                }
            }
            return liquidaciones;
        }
        public IEnumerable<Liquidaciones> TraeLiquidacionesULH(string leg_dni, bool Administrador)
        {
            var liquidaciones = new List<Liquidaciones>();
            string sql = "";
            sql += "select distinct lip_id as liq_id,liq_nombre collate DATABASE_DEFAULT as liq_nombre,liq_periodo,liq_fecha_emision,case when liq_ano<2018 then liq_fecha_emision else env_fecha_bna end as lip_pagado_fecha,1 as tipo,leg_id as personaid ";
            sql += "       from liquidaciones ";
            sql += "            inner join liquidaciones_personal on liq_id=lip_liq_id ";
            sql += "            inner join legajos on lip_leg_id=leg_id ";
            sql += "            left outer join (select env_mov_id,env_fecha_bna,enr_leg_id from envios_bna inner join envios_bna_renglones on enr_env_id=env_id inner join legajos on enr_leg_id=leg_id where env_tie_id in (1,3) and env_fecha_anulacion is null and leg_dni=@dni and env_fecha_anulacion is null) as enr on env_mov_id=liq_id and enr_leg_id=leg_id ";
            sql += "       where leg_dni=@dni and liq_mostrar_recibo=1 and liq_til_id in (5,6,7) ";
            sql += "union all ";
            sql += "select distinct via_id as liq_id,'Viatico - '+isnull(via_destino,'') collate DATABASE_DEFAULT as liq_nombre,convert(int,format(via_fecha,'yyyyMM')) as liq_periodo,via_fecha as liq_fecha_emision,env_fecha_bna as lip_pagado_fecha,2 as tipo,leg_id as personaid  ";
            sql += "       from sce..viaticos_pais ";
            sql += "            inner join sce..rendiciones_viaticos on via_rev_id=rev_id ";
            sql += "            inner join legajos on via_per_id=leg_id ";
            sql += "            left outer join (select env_mov_id,env_fecha_bna,enr_leg_id,env_id from envios_bna inner join envios_bna_renglones on enr_env_id=env_id inner join legajos on enr_leg_id=leg_id where env_tie_id in (2,6) and env_fecha_anulacion is null and leg_dni=@dni and env_fecha_anulacion is null) as enr on env_mov_id=rev_id and enr_leg_id=leg_id ";
            sql += "       where leg_dni=@dni and (rev_nro_sidif is not null or env_id is not null) ";
            sql += "union all ";
            sql += "select distinct via_id as liq_id,'Viatico - '+isnull(via_destino,'') collate DATABASE_DEFAULT as liq_nombre,convert(int,format(via_fecha,'yyyyMM')) as liq_periodo,via_fecha as liq_fecha_emision,env_fecha_bna as lip_pagado_fecha,2 as tipo,enr_leg_id as PersonaId ";
            sql += "       from sce..viaticos_pais ";
            sql += "            inner join sce..rendiciones_viaticos on via_rev_id=rev_id ";
            sql += "            inner join personal_civil..legajos_cabecera on via_per_id=leg_id ";
            sql += "            left outer join (select env_mov_id,env_fecha_bna,enr_leg_id,env_id from envios_bna inner join envios_bna_renglones on enr_env_id=env_id inner join personal_civil..legajos_cabecera on enr_leg_id=leg_id where env_tie_id in (2,6) and env_fecha_anulacion is null and leg_nro_documento=@dni and env_fecha_anulacion is null) as enr on env_mov_id=rev_id and enr_leg_id=leg_id ";
            sql += "       where leg_nro_documento=@dni and (rev_nro_sidif is not null or env_id is not null) ";
            sql += "union all ";
            sql += "select distinct gcc_id as liq_id,tig_nombre+' - '+gcc_descripcion collate DATABASE_DEFAULT as liq_nombre,convert(int,format(gcc_fecha,'yyyyMM')) as liq_periodo,gcc_fecha as liq_fecha_emision,env_fecha_bna as lip_pagado_fecha,3 as tipo,leg_id as personaid  ";
            sql += "       from sce..comidas_calefaccion ";
            sql += "            inner join sce..rendiciones_comidas on gcc_reg_id=reg_id ";
            sql += "            inner join sce..tipos_gastos_comida on gcc_tig_id=tig_id ";
            sql += "            inner join legajos on gcc_per_id=leg_id ";
            sql += "            left outer join (select env_mov_id,env_fecha_bna,enr_leg_id from envios_bna inner join envios_bna_renglones on enr_env_id=env_id inner join legajos on enr_leg_id=leg_id where env_tie_id in (2,6) and env_fecha_anulacion is null and leg_dni=@dni and env_fecha_anulacion is null) as enr on env_mov_id=reg_id and enr_leg_id=leg_id ";
            sql += "       where leg_dni=@dni and reg_nro_sidif is not null and gcc_fecha is not null ";
            sql += "union all ";
            sql += "select distinct lip_id as liq_id,con_nombre+' - '+liq_nombre collate DATABASE_DEFAULT as liq_nombre,liq_periodo,liq_fecha_emision,case when liq_ano<2018 then liq_fecha_emision else a.fechapago end as lip_pagado_fecha,con_recibo_id as tipo,leg_id as personaid  ";
            sql += "       from liquidaciones ";
            sql += "            inner join liquidaciones_personal on liq_id=lip_liq_id ";
            sql += "            inner join legajos on lip_leg_id=leg_id ";
            sql += "            inner join liquidaciones_renglones on lir_leg_id=lip_leg_id and lir_liq_id=lip_liq_id ";
            sql += "            inner join conceptos on lir_con_id=con_id ";
            sql += "            inner join micpersonas20..liquidacionesmensuales as a on liq_periodo=a.periodo and liq_til_id=a.tipoid ";
            sql += "       where leg_dni=@dni and (a.fechapublicacionulh is not null or @Administrador=1) and liq_til_id in (1,2,3) and con_recibo_id is not null and liq_periodo<202310 ";
            sql += "union all ";
            sql += "select distinct lm.id as liq_id,co.Nombre+' - '+lm.nombre as liq_nombre,lm.periodo as liq_periodo,lm.FechaEmisionRecibo as liq_fecha_emision,lm.FechaPago as lip_pagado_fecha,10 as tipo,lr.id as personaid ";
            sql += "    from micpersonas20..liquidacionesmensuales lm ";
            sql += "        inner join micpersonas20..liquidacionespersonas lp on lm.id=lp.LiquidacionId ";
            sql += "        inner join micpersonas20..personas pe on lp.PersonaId=pe.id ";
            sql += "        inner join MicPersonas20..LiquidacionesRenglones lr on lr.PersonaId=lp.id ";
            sql += "        inner join MicPersonas20..ConceptosHaberes co on lr.ConceptoId=co.id ";
            sql += "    where pe.dni=@dni and (lm.Fechapublicacionulh is not null or @Administrador=1) and ((lm.TipoId in (1,2,3) and co.ReciboAparte>0) ) and lm.periodo>202309 and lm.fechaemisionrecibo is not null  ";
            sql += "union all ";
            sql += "select distinct lm.id as liq_id,lm.nombre as liq_nombre,lm.periodo as liq_periodo,lm.FechaEmisionRecibo as liq_fecha_emision,lm.FechaPago as lip_pagado_fecha,10 as tipo,lr.id as personaid ";
            sql += "    from micpersonas20..liquidacionesmensuales lm ";
            sql += "        inner join micpersonas20..liquidacionespersonas lp on lm.id=lp.LiquidacionId ";
            sql += "        inner join micpersonas20..personas pe on lp.PersonaId=pe.id ";
            sql += "        inner join MicPersonas20..LiquidacionesRenglones lr on lr.PersonaId=lp.id ";
            sql += "        inner join MicPersonas20..ConceptosHaberes co on lr.ConceptoId=co.id ";
            sql += "    where pe.dni=@dni and (lm.Fechapublicacionulh is not null or @Administrador=1) and ((lm.TipoId in (5)) ) and lm.periodo>202309 and  lm.fechaemisionrecibo is not null  ";
            sql += "       order by liq_periodo desc ";
            DataTable dtLiq = db.GetDataTable(sql, db.GetParameter("dni", Convert.ToInt32(leg_dni), "administrador", Administrador));
            foreach (DataRow drLiq in dtLiq.Rows)
            {
                if (drLiq["PersonaId"] != DBNull.Value)
                {
                    var liquidacion = new Liquidaciones();
                    liquidacion.Descripcion = (string)drLiq["liq_nombre"];
                    if (drLiq["liq_fecha_emision"] != DBNull.Value)
                    {
                        liquidacion.Fecha = (DateTime)drLiq["liq_fecha_emision"];
                    }
                    liquidacion.Id = (int)drLiq["liq_id"];
                    liquidacion.Estado = "Pendiente Envio a BNA";
                    liquidacion.EstadoId = 1;
                    liquidacion.Tipo = (int)drLiq["tipo"];
                    liquidacion.PersonaId = Convert.ToInt32(drLiq["PersonaId"]);
                    if (drLiq["lip_pagado_fecha"] != DBNull.Value)
                    {
                        liquidacion.Estado = "Enviado a BNA: " + Convert.ToDateTime(drLiq["lip_pagado_fecha"]).ToString("dd/MM/yyyy");
                        liquidacion.EstadoId = 2;
                    }
                    liquidaciones.Add(liquidacion);
                }
            }
            return liquidaciones;
        }
    }
}
