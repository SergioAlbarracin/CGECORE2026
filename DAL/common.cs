using System;
using System.Data;
using System.Net;
using System.Data.SqlClient;
using System.Data.Common;
using System.Collections.Generic;
using System.Net.Mail;
using System.IO;
using DAL.Data;
using System.Linq;

namespace DAL
{
    public class common
    {
        public static int DiasDelMes(int mes)
        {
            switch (mes)
            {
                case 1:
                case 3:
                case 5:
                case 7:
                case 8:
                case 10:
                case 12:
                    return 31;
                case 2:
                    return 28;
                default:
                    return 30;
            }
        }
        public static bool EnviarMail(string destinatario, string titulo, string texto, string cliente, byte[] Adjunto = null, string NombreArchivo = null)
        {
            string origen = "cgenoreply1@gmail.com";
            string host = "smtp.gmail.com";
            int puerto = 587;
            bool ssl = true;

            System.Net.NetworkCredential oNetCred = new System.Net.NetworkCredential();
            oNetCred.UserName = "cgenoreply1@gmail.com";
            oNetCred.Password = "C0ntr4S3n14";
            MailMessage correo = new MailMessage(origen, destinatario, titulo, cuerpoHTML(titulo, texto, cliente));
            correo.IsBodyHtml = true;
            if (Adjunto != null)
            {
                Attachment data = new Attachment(new MemoryStream(Adjunto), NombreArchivo);
                correo.Attachments.Add(data);
            }
            SmtpClient servicio = new SmtpClient(host, puerto);
            servicio.UseDefaultCredentials = true;
            servicio.Credentials = oNetCred;
            servicio.EnableSsl = ssl;
            try
            {
                servicio.Send(correo);
            }
            catch
            {
                return false;
            }
            return true;
        }
        public static string cuerpoHTML(string titulo, string texto, string cliente)
        {
            string sHTML = "";
            sHTML += "<html>";
            sHTML += "<meta charset='UTF-8'>";
            sHTML += "<body>";
            sHTML += "<img src=https://www.cge.mil.ar/cgewebsite/images/bannercge.png><br/>";
            sHTML += "<div id='TituloNombre' style='font-size: 14px; color: #14456b; font-weight: bold; border-style: solid; border-top: 0px; border-left: 0px; border-right: 0px; margin-bottom: 10px;'>";
            sHTML += titulo;
            sHTML += "</div>";
            sHTML += "<div id='cuerpoMail' style='font-size:12px; margin-bottom:20px; color:#14456b;'>";
            sHTML += texto;
            sHTML += "</div>";
            sHTML += "<div id='footerMail' style='font-size:10px; text-align:left;'>";
            sHTML += "<p style='margin-top:0px; margin-bottom:0px;'><b>Contaduria General del Ejército.</b></p>";
            sHTML += "<p style='margin-top:0px; margin-bottom:0px;'><b>Somos el Ejército.</b></p>";
            sHTML += "<p style='margin-top:0px; margin-bottom:0px;'><a href='https://www.cge.mil.ar'></a></p>";
            sHTML += "</div>";
            sHTML += "</body>";
            sHTML += "</html>";
            return sHTML;
        }
        public class UserData
        {
            public Int64 Id { get; set; }
            public string UserName { get; set; }
            public string Apellido { get; set; }
            public string Nombres { get; set; }
            public int NOU { get; set; }
            public string Token { get; set; }
            public string UAT { get; set; }
            public bool EsAdministrador { get; set; }
        }

        public static UserData TraeUsuario(string username, MicPersonas20Context Context)
        {
            var persona = Context.Personas.OrderByDescending(x => x.FechaIngreso).FirstOrDefault(x => x.DNI == Convert.ToInt64(username) && x.FechaAltaProvisoria == null);
            UserData usuario = new UserData();
            usuario.Apellido = persona.Apellido;
            usuario.Nombres = persona.Nombres;
            usuario.Id = persona.Id;
            usuario.NOU = persona.NOU;
            usuario.UserName = username;
            usuario.EsAdministrador = persona.EsAdministrador;
            var uat = Context.UAT.Where(x => x.Persona.DNI == persona.DNI).OrderByDescending(x => x.FechaHora).FirstOrDefault();
            if (uat!=null)
            {
                usuario.UAT = uat.Token;
                usuario.Token = uat.TokenPersona;
            }
            return usuario;
        }
        public static byte[] ConvertFromBase64String(string input)
        {
            if (String.IsNullOrWhiteSpace(input)) return null;
            try
            {
                string working = input.Replace('-', '+').Replace('_', '/'); ;
                while (working.Length % 4 != 0)
                {
                    working += '=';
                }
                return Convert.FromBase64String(working);
            }
            catch (Exception)
            {
                return null;
            }
        }
        public static byte[] Reporting(string reporte, string parametros, string formato)
        {
            System.Net.NetworkCredential credencial = new System.Net.NetworkCredential("administrador", "R1M1S2p2");
            WebClient client = new WebClient();
            client.Credentials = credencial;
            string reportURL = "http://yoda/ReportServer/Pages/ReportViewer.aspx?%2fReports%2f" + reporte + "&rs:Command=Render" + parametros + "&rs:Format=" + formato;
            return client.DownloadData(reportURL);
        }
    }
    public class BaseDataAccess
    {
        protected string ConnectionString { get; set; }

        public BaseDataAccess()
        {
        }

        public BaseDataAccess(string connectionString)
        {
            if (connectionString == null)
            {
                this.ConnectionString = "Server=172.16.1.40;Database=haberes;Trusted_Connection=True;MultipleActiveResultSets=true";
            }
            else
            {
                this.ConnectionString = connectionString;
            }
        }

        private SqlConnection GetConnection()
        {
            SqlConnection connection = new SqlConnection(this.ConnectionString);
            if (connection.State != ConnectionState.Open)
                connection.Open();
            return connection;
        }

        protected DbCommand GetCommand(DbConnection connection, string commandText, CommandType commandType)
        {
            SqlCommand command = new SqlCommand(commandText, connection as SqlConnection);
            command.CommandType = commandType;
            return command;
        }

        public Array GetParameter(string parameter1 = null, object value1 = null, string parameter2 = null, object value2 = null, string parameter3 = null, object value3 = null, string parameter4 = null, object value4 = null, string parameter5 = null, object value5 = null, string parameter6 = null, object value6 = null)
        {
            if (parameter1 == null)
                return null;
            else if (parameter2 == null)
            {
                SqlParameter[] parametros = new SqlParameter[1];
                SqlParameter parametro1 = new SqlParameter(parameter1, value1 != null ? value1 : DBNull.Value);
                parametro1.Direction = ParameterDirection.Input;
                parametros[0] = parametro1;
                return parametros;
            }
            else if (parameter3 == null)
            {
                SqlParameter[] parametros = new SqlParameter[2];
                SqlParameter parametro1 = new SqlParameter(parameter1, value1 != null ? value1 : DBNull.Value);
                parametro1.Direction = ParameterDirection.Input;
                parametros[0] = parametro1;
                SqlParameter parametro2 = new SqlParameter(parameter2, value2 != null ? value2 : DBNull.Value);
                parametro2.Direction = ParameterDirection.Input;
                parametros[1] = parametro2;
                return parametros;
            }
            else if (parameter4 == null)
            {
                SqlParameter[] parametros = new SqlParameter[3];
                SqlParameter parametro1 = new SqlParameter(parameter1, value1 != null ? value1 : DBNull.Value);
                parametro1.Direction = ParameterDirection.Input;
                parametros[0] = parametro1;
                SqlParameter parametro2 = new SqlParameter(parameter2, value2 != null ? value2 : DBNull.Value);
                parametro2.Direction = ParameterDirection.Input;
                parametros[1] = parametro2;
                SqlParameter parametro3 = new SqlParameter(parameter3, value3 != null ? value3 : DBNull.Value);
                parametro3.Direction = ParameterDirection.Input;
                parametros[2] = parametro3;
                return parametros;
            }
            else if (parameter5 == null)
            {
                SqlParameter[] parametros = new SqlParameter[4];
                SqlParameter parametro1 = new SqlParameter(parameter1, value1 != null ? value1 : DBNull.Value);
                parametro1.Direction = ParameterDirection.Input;
                parametros[0] = parametro1;
                SqlParameter parametro2 = new SqlParameter(parameter2, value2 != null ? value2 : DBNull.Value);
                parametro2.Direction = ParameterDirection.Input;
                parametros[1] = parametro2;
                SqlParameter parametro3 = new SqlParameter(parameter3, value3 != null ? value3 : DBNull.Value);
                parametro3.Direction = ParameterDirection.Input;
                parametros[2] = parametro3;
                SqlParameter parametro4 = new SqlParameter(parameter4, value4 != null ? value4 : DBNull.Value);
                parametro4.Direction = ParameterDirection.Input;
                parametros[3] = parametro4;
                return parametros;
            }
            else if (parameter6 == null)
            {
                SqlParameter[] parametros = new SqlParameter[5];
                SqlParameter parametro1 = new SqlParameter(parameter1, value1 != null ? value1 : DBNull.Value);
                parametro1.Direction = ParameterDirection.Input;
                parametros[0] = parametro1;
                SqlParameter parametro2 = new SqlParameter(parameter2, value2 != null ? value2 : DBNull.Value);
                parametro2.Direction = ParameterDirection.Input;
                parametros[1] = parametro2;
                SqlParameter parametro3 = new SqlParameter(parameter3, value3 != null ? value3 : DBNull.Value);
                parametro3.Direction = ParameterDirection.Input;
                parametros[2] = parametro3;
                SqlParameter parametro4 = new SqlParameter(parameter4, value4 != null ? value4 : DBNull.Value);
                parametro4.Direction = ParameterDirection.Input;
                parametros[3] = parametro4;
                SqlParameter parametro5 = new SqlParameter(parameter5, value5 != null ? value5 : DBNull.Value);
                parametro5.Direction = ParameterDirection.Input;
                parametros[4] = parametro5;
                return parametros;
            }
            else
            {
                SqlParameter[] parametros = new SqlParameter[6];
                SqlParameter parametro1 = new SqlParameter(parameter1, value1 != null ? value1 : DBNull.Value);
                parametro1.Direction = ParameterDirection.Input;
                parametros[0] = parametro1;
                SqlParameter parametro2 = new SqlParameter(parameter2, value2 != null ? value2 : DBNull.Value);
                parametro2.Direction = ParameterDirection.Input;
                parametros[1] = parametro2;
                SqlParameter parametro3 = new SqlParameter(parameter3, value3 != null ? value3 : DBNull.Value);
                parametro3.Direction = ParameterDirection.Input;
                parametros[2] = parametro3;
                SqlParameter parametro4 = new SqlParameter(parameter4, value4 != null ? value4 : DBNull.Value);
                parametro4.Direction = ParameterDirection.Input;
                parametros[3] = parametro4;
                SqlParameter parametro5 = new SqlParameter(parameter5, value5 != null ? value5 : DBNull.Value);
                parametro5.Direction = ParameterDirection.Input;
                parametros[4] = parametro5;
                SqlParameter parametro6 = new SqlParameter(parameter6, value5 != null ? value6 : DBNull.Value);
                parametro6.Direction = ParameterDirection.Input;
                parametros[5] = parametro6;
                return parametros;
            }
        }
        protected SqlParameter GetParameterOut(string parameter, SqlDbType type, object value = null, ParameterDirection parameterDirection = ParameterDirection.InputOutput)
        {
            SqlParameter parameterObject = new SqlParameter(parameter, type); ;

            if (type == SqlDbType.NVarChar || type == SqlDbType.VarChar || type == SqlDbType.NText || type == SqlDbType.Text)
            {
                parameterObject.Size = -1;
            }

            parameterObject.Direction = parameterDirection;

            if (value != null)
            {
                parameterObject.Value = value;
            }
            else
            {
                parameterObject.Value = DBNull.Value;
            }

            return parameterObject;
        }


        protected object ExecuteScalar(string procedureName, List<SqlParameter> parameters)
        {
            object returnValue = null;

            try
            {
                using (DbConnection connection = this.GetConnection())
                {
                    DbCommand cmd = this.GetCommand(connection, procedureName, CommandType.StoredProcedure);

                    if (parameters != null && parameters.Count > 0)
                    {
                        cmd.Parameters.AddRange(parameters.ToArray());
                    }

                    returnValue = cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                //LogException("Failed to ExecuteScalar for " + procedureName, ex, parameters);
                throw;
            }

            return returnValue;
        }

        public DataTable GetDataTable(string procedureName, Array parameters)
        {
            DataSet ds = new DataSet();
            SqlConnection connection = new SqlConnection("Server=172.16.1.40;Database=haberes;user=sa;password=Cofranjalud1406;MultipleActiveResultSets=true");
            {
                connection.Open();
                SqlDataAdapter sqa = new SqlDataAdapter(procedureName, connection);
                if (parameters != null)
                {
                    sqa.SelectCommand.Parameters.AddRange(parameters);
                }
                sqa.Fill(ds);
                connection.Close();
            }
            return ds.Tables[0];
        }
        public int ExecuteNonQuery(string procedureName, Array parameters)
        {
            int returnValue = -1;
            SqlConnection connection = new SqlConnection("Server=172.16.1.40;Database=haberes;user=sa;password=Cofranjalud1406;MultipleActiveResultSets=true");
            {
                connection.Open();
                SqlCommand command = new SqlCommand(procedureName, connection);
                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }
                returnValue = command.ExecuteNonQuery();
                connection.Close();
            }
            return returnValue;
        }

    }
    public class TablaDescuentos
    {
        public int Id { get; set; }
        public decimal RetribucionBruta { get; set; }
        public decimal DescuentosLey { get; set; }
        public decimal MontoAutorizado40 { get; set; }
        public decimal MontoAutorizado30 { get; set; }
        public decimal ConceptosAfectaddos30 { get; set; }
        public decimal ConceptosAfectaddos40 { get; set; }
        public decimal OtrosConceptosAfectaddos { get; set; }
        public decimal CuotaMaximoa30 { get; set; }
        public decimal CuotaMaximoa40 { get; set; }
        public string Control30 { get; set; }
        public string Control40 { get; set; }
        public decimal smvm { get; set; }
        public decimal RetribucionMensual { get; set; }
        public decimal Haberes { get; set; }
    }

    public class Negocio
    {
        public TablaDescuentos Disponible(long LegajoId)
        {
            TablaDescuentos tabla = new TablaDescuentos();
            BaseDataAccess db = new BaseDataAccess();
            DataRow DrLiq = db.GetDataTable("select top 1 liq_id,liq_periodo,liq_mes,liq_ano from liquidaciones where liq_til_id=1 and liq_mostrar=1 order by liq_periodo desc", null).Rows[0];
            DataTable dt_691 = db.GetDataTable("select li6_hab,li6_dto,li6_haber_decreto from liquidaciones_691 where li6_leg_id=@leg_id and li6_liq_id=@liq_id", db.GetParameter("leg_id", LegajoId, "liq_id", DrLiq["liq_id"]));
            tabla.smvm = Convert.ToDecimal(db.GetDataTable("select top 1 smv_importe as org_smvm from smvm where smv_periodo_inicio<=@periodo and smv_periodo_final>=@periodo order by smv_periodo_final", db.GetParameter("periodo", DrLiq["liq_periodo"])).Rows[0][0]);
            if (dt_691.Rows.Count == 0)
            {
                dt_691 = db.GetDataTable("select sum(case when con_tic_id=1 then lir_importe else 0 end) as li6_haber_decreto,sum(case when con_tic_id=1 then lir_importe else case when con_codigo in (500,940,300) then lir_importe*-1 else 0 end end) as li6_hab from personal_civil.dbo.liquidaciones_renglones inner join personal_civil.dbo.conceptos on lir_con_id=con_id inner join personal_civil.dbo.liquidaciones as a on lir_liq_id=a.liq_id inner join haberes.dbo.liquidaciones as b on a.liq_periodo=b.liq_periodo and a.liq_til_id=b.liq_til_id inner join personal_civil.dbo.legajos_cabecera as c on lir_leg_id=c.leg_id inner join haberes.dbo.legajos as d on c.leg_nro_legajo=d.leg_nou where d.leg_id=@leg_id and b.liq_id=@liq_id", db.GetParameter("leg_id", LegajoId, "liq_id", DrLiq["liq_id"]));
            }
            if (dt_691.Rows.Count == 0)
            {
                return tabla;
            }
            if (dt_691.Rows[0]["li6_hab"] == DBNull.Value)
            {
                tabla.RetribucionBruta = 0;
                tabla.Haberes = 0;
            }
            else
            {
                tabla.RetribucionBruta = Convert.ToDecimal(dt_691.Rows[0]["li6_haber_decreto"]);
                tabla.DescuentosLey = Convert.ToDecimal(dt_691.Rows[0]["li6_haber_decreto"]) - Convert.ToDecimal(dt_691.Rows[0]["li6_hab"]);
            }
            DataTable dt_con_30 = db.GetDataTable("Select sum(con_cuota) As cuota from convenios inner join certificados On con_cer_id=cer_id inner join mice.dbo.entidades On con_ent_id=ent_id where cer_leg_id=@leg_id And con_saldo>0 And con_vencimiento>=getdate() and ent_dec_id=1 and cer_fecha_con_fin>=getdate()", db.GetParameter("leg_id", LegajoId));
            DataTable dt_con_40 = db.GetDataTable("select sum(con_cuota) as cuota from convenios inner join certificados on con_cer_id=cer_id inner join mice.dbo.entidades on con_ent_id=ent_id where cer_leg_id=@leg_id and con_saldo>0 and con_vencimiento>=getdate() and ent_dec_id=2 and cer_fecha_con_fin>=getdate()", db.GetParameter("leg_id", LegajoId));
            DataTable dt_con_30_nue = db.GetDataTable("Select sum(case when a.estadoactualid in (6,7) then montocuota else MontoDisponible end) As cuota from micpersonas20..prestamos as a inner join micpersonas20..entidades as b on a.entidadid=b.id where a.anulado is null and a.EstadoActualId not in (8,9,10) and a.legajoid=@leg_id and b.porcentajedisponible=30", db.GetParameter("leg_id", LegajoId));
            DataTable dt_con_40_nue = db.GetDataTable("Select sum(case when a.estadoactualid in (6,7) then montocuota else MontoDisponible end) As cuota from micpersonas20..prestamos as a inner join micpersonas20..entidades as b on a.entidadid=b.id where a.anulado is null and a.EstadoActualId not in (8,9,10) and a.legajoid=@leg_id and b.porcentajedisponible=40", db.GetParameter("leg_id", LegajoId));
            DataTable dt_con_otros = db.GetDataTable("Select sum(lir_importe) As importe from liquidaciones_renglones inner join conceptos on lir_con_id=con_id where lir_leg_id=@leg_id And lir_liq_id=@liq_id and con_codigo_anterior in (921,922,923)", db.GetParameter("leg_id", LegajoId, "liq_id", DrLiq["liq_id"]));
            if (dt_con_otros.Rows[0]["importe"] != DBNull.Value)
            {
                tabla.OtrosConceptosAfectaddos = Convert.ToDecimal(dt_con_otros.Rows[0]["importe"]);
                tabla.ConceptosAfectaddos30 = tabla.OtrosConceptosAfectaddos;
                tabla.ConceptosAfectaddos40 = tabla.OtrosConceptosAfectaddos;
            }
            if (dt_con_30.Rows[0]["cuota"] != DBNull.Value)
            {
                tabla.ConceptosAfectaddos30 = Convert.ToDecimal(dt_con_30.Rows[0]["cuota"]) ;
            }
            if (dt_con_30_nue.Rows[0]["cuota"] != DBNull.Value)
            {
                tabla.ConceptosAfectaddos30 += Convert.ToDecimal(dt_con_30_nue.Rows[0]["cuota"]) ;
            }
            tabla.ConceptosAfectaddos30 += tabla.OtrosConceptosAfectaddos;
            if (dt_con_40.Rows[0]["cuota"] != DBNull.Value)
            {
                tabla.ConceptosAfectaddos40 = Convert.ToDecimal(dt_con_40.Rows[0]["cuota"]) ;
            }
            if (dt_con_40_nue.Rows[0]["cuota"] != DBNull.Value)
            {
                tabla.ConceptosAfectaddos40 += Convert.ToDecimal(dt_con_40_nue.Rows[0]["cuota"]) ;
            }
            tabla.ConceptosAfectaddos40 += tabla.OtrosConceptosAfectaddos;
            tabla.RetribucionMensual = Convert.ToDecimal(dt_691.Rows[0]["li6_hab"]);
            tabla.MontoAutorizado30 = Decimal.Round(tabla.RetribucionMensual * Convert.ToDecimal(.30), 2);
            tabla.MontoAutorizado40 = Decimal.Round(tabla.RetribucionMensual * Convert.ToDecimal(.40), 2);
            if (tabla.MontoAutorizado30 - tabla.ConceptosAfectaddos30 > 0)
            {
                decimal haber_neto_30 = tabla.RetribucionMensual - (tabla.MontoAutorizado30 + tabla.ConceptosAfectaddos30);
                decimal control_30 = haber_neto_30 - tabla.smvm;
                if (control_30 < 0)
                {
                    tabla.CuotaMaximoa30 = (tabla.RetribucionMensual - tabla.ConceptosAfectaddos30) - tabla.smvm;
                    tabla.Control30 = "Ajuste: " + Math.Round((tabla.MontoAutorizado30 - tabla.ConceptosAfectaddos30) - ((tabla.RetribucionMensual - tabla.ConceptosAfectaddos30) - tabla.smvm), 2).ToString();
                }
                else
                {
                    tabla.CuotaMaximoa30 = tabla.MontoAutorizado30 - tabla.ConceptosAfectaddos30;
                    tabla.Control30 = "Sin Novedad";
                }
            }
            else
            {
                tabla.CuotaMaximoa30 = tabla.MontoAutorizado30 - tabla.ConceptosAfectaddos30;
                tabla.Control30 = "Sin Disponible";
            }
            if (tabla.MontoAutorizado40 - tabla.ConceptosAfectaddos40 > 0)
            {
                decimal haber_neto_40 = tabla.RetribucionMensual - (tabla.MontoAutorizado40 + tabla.ConceptosAfectaddos40);
                decimal control_40 = haber_neto_40 - tabla.smvm;
                if (control_40 < 0)
                {
                    tabla.CuotaMaximoa40 = (tabla.RetribucionMensual - tabla.ConceptosAfectaddos40) - tabla.smvm;
                    tabla.Control40 = "Ajuste: " + Math.Round((tabla.MontoAutorizado40 - tabla.ConceptosAfectaddos40) - ((tabla.RetribucionMensual - tabla.ConceptosAfectaddos40) - tabla.smvm), 2).ToString();
                }
                else
                {
                    tabla.CuotaMaximoa40 = tabla.MontoAutorizado40 - tabla.ConceptosAfectaddos40;
                    tabla.Control40 = "Sin Novedad";
                }
            }
            else
            {
                tabla.CuotaMaximoa40 = tabla.MontoAutorizado40 - tabla.ConceptosAfectaddos40;
                tabla.Control40 = "Sin Disponible";
            }
            return tabla;
        }
    }
}