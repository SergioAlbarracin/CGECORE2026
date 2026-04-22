using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System;
using System.IO;
using OfficeOpenXml;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class CambioSucursalesBNACGEController : BaseController
    {
        CreditosService servicio = new CreditosService();
        public CambioSucursalesBNACGEController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult CambioSucursalCGEDataTable()
        {
            var envios = Context.EnviosBNA.Where(x => x.Tipo.CambioSucursal==true && x.FechaBaja==null && (x.BinarioAltas!=null || x.BinarioBajas!=null)).OrderByDescending(x => x.Fecha).Select(x => new EnviosBNADTO { Id = x.Id, Denominacion=x.Denominacion,Fecha=x.Fecha,Altas=x.BinarioAltas!=null,Bajas=x.BinarioBajas!=null });
            return DataTable(envios);
        }
        [ValidarPermisos]
        public IActionResult _ConfirmaPendientes()
        {
            var pendientes = Context.PersonasCuentasBancarias.Where(x => x.EnvioBNA == null && x.FechaBaja==null && x.AutorizadaULH!=null && x.Sucursal!=null).OrderBy(x => x.Persona.Apellido).ThenBy(x => x.Persona.Nombres).Select(x => new CuentasBancariasDTO {Id=x.Id,Apellido=x.Persona.Apellido,Nombres=x.Persona.Nombres,DNI=x.Persona.DNI.ToString(),Grado=x.Persona.Categoria.Nombre,Sucursal=x.Sucursal.Nombre,Seleccionada=true }).ToList();
            var confirma = new PersonasCuentasBancariasDTO();
            confirma.Lista = pendientes;
            return PartialView(confirma);
        }

        [ValidarPermisos]
        [HttpPost]
        public IActionResult _ConfirmaPendientes(PersonasCuentasBancariasDTO solicitudes)
        {
            var persona = _common.TraePersona();
            EnviosBNA envio = new EnviosBNA();
            envio.Denominacion = "Cambios de Sucursal";
            envio.Tipo = Context.TiposEnvios.FirstOrDefault(x => x.CambioSucursal == true);
            envio.Fecha = DateTime.Now;
            Context.EnviosBNA.Add(envio);
            Context.SaveChanges();
            StringBuilder str = new StringBuilder();
            var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes("c:/inetpub/www.cge20.com.ar/wwwroot/Plantillas/PlantillaCambioSucursal.xlsx"));
            int renglonexcel = 2;
            var bna = Context.DatosBNA.FirstOrDefault();
            using (var package = new ExcelPackage(memoryStream))
            {
                var workSheet = package.Workbook.Worksheets[1];
                foreach (var solicitud in solicitudes.Lista)
                {
                    if (solicitud.Seleccionada==true)
                    {
                        var personacuenta = Context.PersonasCuentasBancarias.Find(solicitud.Id);
                        personacuenta.EnvioBNA = envio;
                        personacuenta.EjecutadaCGE = persona;
                        personacuenta.FechaCGE = DateTime.Now;
                        Context.PersonasCuentasBancarias.Update(personacuenta);
                        EnviosBNARenglones renglon = new EnviosBNARenglones();
                        renglon.Cabecera = envio;
                        renglon.CBU = personacuenta.Persona.CBU;
                        renglon.Importe = 0;
                        renglon.Persona = personacuenta.Persona;
                        renglon.Sucursal = personacuenta.Sucursal;
                        Context.EnviosBNARenglones.Add(renglon);
                        workSheet.Cells[renglonexcel, 1].Value = personacuenta.Persona.Unidad.Codigo;
                        workSheet.Cells[renglonexcel, 2].Value = personacuenta.Persona.TipoDocumento.CodigoBNA;
                        workSheet.Cells[renglonexcel, 3].Value = personacuenta.Persona.DNI;
                        workSheet.Cells[renglonexcel, 4].Value = personacuenta.Persona.Cuil;
                        workSheet.Cells[renglonexcel, 5].Value = personacuenta.Persona.CuentaBNA;
                        workSheet.Cells[renglonexcel, 6].Value = personacuenta.Persona.CBU;
                        workSheet.Cells[renglonexcel, 7].Value = personacuenta.Persona.Apellido;
                        workSheet.Cells[renglonexcel, 8].Value = personacuenta.Persona.Nombres;
                        workSheet.Cells[renglonexcel, 9].Value = Convert.ToInt32(personacuenta.Sucursal.CodigoBNA);
                        workSheet.Cells[renglonexcel, 10].Value = personacuenta.Sucursal.Codigo;
                        workSheet.Cells[renglonexcel, 11].Value = personacuenta.Persona.NOU;
                        workSheet.Cells[renglonexcel, 12].Value = "SOLICITUD NUEVA SUCURSAL";
                        renglonexcel = renglonexcel + 1;
                        string sucursal = personacuenta.Sucursal.Codigo.PadLeft(4, '0');
                        string nou = personacuenta.Persona.NOU.ToString().PadLeft(20, '0');
                        string apellido = common.sin_simbolos(personacuenta.Persona.Apellido).PadRight(40, ' ').Substring(0, 40);
                        string nombres = common.sin_simbolos(personacuenta.Persona.Nombres).PadRight(40, ' ').Substring(0, 40);
                        if (personacuenta.Persona.TipoDocumento == null)
                        {
                            AddPageAlerts(PageAlertType.Error, "Debe Seleccionar el Tipo de Documento de " + apellido + ", " + nombres + "!!!!");
                            return RedirectToAction("Index");
                        }
                        string tipodocumento = personacuenta.Persona.TipoDocumento.CodigoBNA.PadRight(2, ' ').Substring(0, 2);
                        string dni = personacuenta.Persona.DNI.ToString().PadLeft(8, '0');
                        if (personacuenta.Persona.Cuil==null)
                        {
                            AddPageAlerts(PageAlertType.Error, "Debe Completar el CUIL de " + apellido + ", " + nombres + "!!!!");
                            return RedirectToAction("Index");
                        }
                        string cuil = personacuenta.Persona.Cuil.ToString().PadLeft(11, '0');
                        string fechanacimiento = personacuenta.Persona.FechaNacimiento.ToString("yyyyMMdd");
                        string sexo = personacuenta.Persona.Sexo.CodigoBNA;
                        if (personacuenta.Persona.EstadoCivil==null)
                        {
                            AddPageAlerts(PageAlertType.Error, "Debe Seleccionar el Estado Civil de " + apellido + ", " + nombres + "!!!!");
                            return RedirectToAction("Index");
                        }
                        string estadocivil = personacuenta.Persona.EstadoCivil.CodigoBNA;
                        string calle = common.sin_simbolos(personacuenta.Persona.Unidad.Calle).PadRight(30, ' ').Substring(0, 30);
                        string numero = common.sin_simbolos( personacuenta.Persona.Unidad.Numero).Trim().PadLeft(6, '0').Substring(0, 6);
                        string espacio1 = "".PadRight(7, ' ');
                        string codigopostal = common.sin_simbolos( personacuenta.Persona.Unidad.CodigoPostal).PadLeft(5, '0').Substring(0, 5);
                        string localidad = common.sin_simbolos( personacuenta.Persona.Unidad.Localidad).PadRight(20, ' ').Substring(0, 20);
                        string provincia = personacuenta.Persona.Unidad.Provincia.CodigoBNA.Substring(0, 2);
                        string telefono = common.sin_simbolos(personacuenta.Persona.Unidad.Telefono).PadRight(15, ' ').Substring(0, 15);
                        string fax = common.sin_simbolos( personacuenta.Persona.Unidad.FAX).PadRight(15, ' ').Substring(0, 15);
                        string domicilio = calle + numero + espacio1 + codigopostal + localidad + provincia + telefono + fax;
                        string calle2 = common.sin_simbolos( personacuenta.Persona.Unidad.Calle).PadRight(30, ' ').Substring(0, 30);
                        string numero2 = common.sin_simbolos(personacuenta.Persona.Unidad.Numero).Trim().PadLeft(6, '0').Substring(0, 6);
                        string codigopostal2 = common.sin_simbolos( personacuenta.Persona.Unidad.CodigoPostal).PadLeft(5, '0').Substring(0, 5);
                        string localidad2 = common.sin_simbolos( personacuenta.Persona.Unidad.Localidad).PadRight(20, ' ').Substring(0, 20);
                        string provincia2 = personacuenta.Persona.Unidad.Provincia.CodigoBNA.Substring(0, 2);
                        string telefono2 = common.sin_simbolos( personacuenta.Persona.Unidad.Telefono).PadRight(15, ' ').Substring(0, 15);
                        string fax2 = common.sin_simbolos( personacuenta.Persona.Unidad.FAX).PadRight(15, ' ').Substring(0, 15);
                        string domicilio2 = calle2 + numero2 + espacio1 + codigopostal2 + localidad2 + provincia2 + telefono2 + fax2;
                        str.AppendLine("AH" + bna.Sigla + sucursal + nou + "P" + "SF" + "06" + "F" + apellido + nombres + tipodocumento + dni + "CFI2" + cuil + fechanacimiento + "AR" + sexo + estadocivil + domicilio + domicilio2 );
                    }
                }
                envio.BinarioBajas = package.GetAsByteArray();
                envio.BinarioAltas = Encoding.UTF8.GetBytes(str.ToString());
                Context.EnviosBNA.Update(envio);
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Envio Generado Correctamente!!!!");
            return RedirectToAction("Index");
        }
        [ValidarPermisos]
        public IActionResult _EnviaBNABajas(int Id)
        {
            var envio = Context.EnviosBNA.Find(Id);
            return File(envio.BinarioBajas, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "BajasBNA.xlsx");
        }
        [ValidarPermisos]
        public IActionResult _EnviaBNAAltas(int Id)
        {
            var envio = Context.EnviosBNA.Find(Id);
            return File(envio.BinarioAltas, "APPLICATION/octet-stream", "AltasBNA.txt");
        }
        [ValidarPermisos]
        public IActionResult _AnulaEnvio(int Id)
        {
            var envio = Context.EnviosBNA.Find(Id);
            envio.FechaBaja = DateTime.Now;
            Context.EnviosBNA.Update(envio);
            var renglones = Context.PersonasCuentasBancarias.Where(x => x.EnvioBNA.Id == Id);
            foreach (var renglon in renglones)
            {
                renglon.FechaCGE = null;
                renglon.EnvioBNA = null;
                renglon.EjecutadaCGE = null;
                Context.PersonasCuentasBancarias.Update(renglon);
            }
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Envio Anulado Correctamente!!!!");
            return RedirectToAction("Index");
        }

    }
}