using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using Microsoft.AspNetCore.Cors;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authorization;
using System.Text.RegularExpressions;
using System.Net;
using System.Net.Http;
using System.IO;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    [Route("api/[controller]")]
    public class TablasController : BaseController
    {
        BaseDataAccess db = new BaseDataAccess();
        public TablasController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }

        [HttpPost]
        [Route("GetLiquidaciones")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public IActionResult GetLiquidaciones([FromBody] TraeLiquidaciones liquidaciones)
        {
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == liquidaciones.UAT);
            if (uat == null)
            {
                liquidaciones.mensaje = "Error de Autenticacion!!!";
                liquidaciones.status = 500;
                return Json(liquidaciones);
            }
            string sql = "";
            sql += "select liq_id,liq_nombre,liq_periodo from liquidaciones where liq_til_id=1 order by liq_periodo desc";
            DataTable dtLiq = db.GetDataTable(sql,null);
            List<ListaLiquidaciones> listaliquidaciones = new List<ListaLiquidaciones>();
            foreach (DataRow drLiq in dtLiq.Rows)
            {
                var liquidacion = new ListaLiquidaciones();
                liquidacion.Descripcion = (string)drLiq["liq_nombre"];
                liquidacion.Id = (int)drLiq["liq_id"];
                liquidacion.Periodo = (int)drLiq["liq_periodo"];
                listaliquidaciones.Add(liquidacion);
            }
            liquidaciones.Liquidaciones = listaliquidaciones;            
            liquidaciones.mensaje = "Consulta Realizada Con Exito!!!";
            liquidaciones.status = 200;
            return Json(liquidaciones);
        }

        [HttpPost]
        [Route("GetCostoUnidad")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public IActionResult GetCostoUnidad([FromBody] TraeCostoUnidad costo)
        {
            UAT uat = Context.UAT.FirstOrDefault(x => x.Token == costo.UAT);
            if (uat == null)
            {
                costo.mensaje = "Error de Autenticacion!!!";
                costo.status = 500;
                return Json(costo);
            }
            string sql = "";
            sql += "select cat_co_abreviatura,count(distinct lir_leg_id) as cantidad,sum(case when lir_signo=1 then lir_importe else 0 end*CASE WHEN leg_cat_id in (119,120,121,122,123,124,125,126,127,128,129) then 1.35 else 1.44 end) as total,sum(case when lir_signo=1 then lir_importe else 0 end) as bruto,sum(case when lir_signo=1 then lir_importe else 0 end*CASE WHEN leg_cat_id in (119,120,121,122,123,124,125,126,127,128,129) then 0.35 else 0.44 end) as contribuciones,uni_codigo ";
            sql += "       from liquidaciones_renglones ";
            sql += "            inner join legajos on lir_leg_id = leg_id ";
            sql += "            inner join categorias on leg_cat_id = cat_id ";
            sql += "            inner join unidades on leg_uni_id=uni_id ";
            sql += "       where lir_liq_id = @liq_id and leg_organi_anterior = 1 ";
            sql += "       group by cat_co_abreviatura,uni_codigo ";

            DataTable dtGra = db.GetDataTable(sql, db.GetParameter("liq_id",costo.LiquidacionId));
            List<ListaGrados> listagrados = new List<ListaGrados>();
            foreach (DataRow drGra in dtGra.Rows)
            {
                var grado = new ListaGrados();
                grado.Abreviatura = (string)drGra["cat_co_abreviatura"];
                grado.Bruto = (decimal)drGra["bruto"];
                grado.Cantidad = (int)drGra["cantidad"];
                grado.Contribuciones= (decimal)drGra["contribuciones"];
                grado.Total= (decimal)drGra["total"];
                grado.CodigoUnidad = Convert.ToInt32(drGra["uni_codigo"].ToString().Substring(1, 4));
                listagrados.Add(grado);
            }
            costo.CostoGrados = listagrados;
            costo.mensaje = "Consulta Realizada Con Exito!!!";
            costo.status = 200;
            return Json(costo);
        }
        [HttpGet]
        [Route("UltimoVideoYoutube")]
        [EnableCors("CorsPolicy")]
        [AllowAnonymous]
        public IActionResult UltimoVideoYoutube()
        {
            var texto = new StreamReader("https://www.youtube.com/feeds/videos.xml?channel_id=UC26-8MfW_FZxAoEI-J3RMeQ");
            string linea = "";
            while (!linea.ToUpper().Contains("</TITLE>"))
            {
                linea = texto.ReadLine();
            }
            linea = texto.ReadLine();
            string[] direcciones = linea.Split("\"");
            string direccion=direcciones[3];
            return Redirect(direccion);
        }

    }
}