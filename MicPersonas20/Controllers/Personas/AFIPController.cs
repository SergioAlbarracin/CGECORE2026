using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System;
using DAL.Security;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class AFIPController : BaseController
    {
        PersonasService personal = new PersonasService();
        public AFIPController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult AFIPDataTable()
        {
            AFIPService servicio = new AFIPService(Context);
            var liquidaciones = servicio.TraeEventosAFIP(User.Identity.Name, _common.TraePersona().EsAdministrador.ToString()).OrderByDescending(x => x.Fecha).AsQueryable();
            return DataTable(liquidaciones);
        }
        [ValidarPermisos]
        public IActionResult Formulario572(int Id)
        {
            AFIPService servicio = new AFIPService(Context);
            var valida = servicio.TraeEventosAFIP(User.Identity.Name, _common.TraePersona().EsAdministrador.ToString()).OrderByDescending(x => x.Fecha).Where(x=>x.Id==Id);
            if (valida.Count()==0)
            {
                AddPageAlerts(PageAlertType.Error, "Esta Queriendo Consultar Datos Ajenos esta Accion Ha Sido Registrada!!!");
                return PartialView();
            }
            var persona = _common.TraePersona();
            var formulario = new Formulario();
            formulario.FormularioPDF = "data:application/pdf;base64," + servicio.Trae572(Id);
            return PartialView(formulario);
        }
        [ValidarPermisos]
        public IActionResult Formulario57220(int Id)
        {
            AFIPService servicio = new AFIPService(Context);
            var presentacion = Context.PresentacionesGanancias.Find(Id);
            if (_common.TraePersona().EsAdministrador==false)
            {
                if (presentacion.Persona.DNI.ToString() != User.Identity.Name)
                {
                    AddPageAlerts(PageAlertType.Error, "Esta Queriendo Consultar Datos Ajenos esta Accion Ha Sido Registrada!!!");
                    return PartialView();
                }
            }
            var formulario = new Formulario();
            formulario.FormularioPDF = "data:application/pdf;base64," + Convert.ToBase64String(presentacion.PDF);
            return PartialView(formulario);
        }
        [ValidarPermisos]
        public IActionResult Formulario649(int Id,string Token)
        {
            AFIPService servicio = new AFIPService(Context);
            var valida = servicio.TraeEventosAFIP(User.Identity.Name, _common.TraePersona().EsAdministrador.ToString()).OrderByDescending(x => x.Fecha).Where(x => x.Id == Id);
            if (valida.Count() == 0)
            {
                AddPageAlerts(PageAlertType.Error, "Esta Queriendo Consultar Datos Ajenos esta Accion Ha Sido Registrada!!!");
                return PartialView();
            }
            int ejercicio = Context.CertificacionesGanancias.Find(Id).Ejercicio;
            string parametros = "&id=" + Id.ToString();
            var formulario = new Formulario();
            if (ejercicio<2023)
            {
                formulario.FormularioPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("hab_formulario_ganancias_2020", parametros, "PDF", Context));
            }
            else if (ejercicio==2023)
            {
                formulario.FormularioPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("formulario13572023", parametros, "PDF", Context));
            }
            else
            {
                var certificacion = Context.CertificacionesGanancias.Find(Id);
                if (certificacion.Binario!=null)
                {
                    formulario.FormularioPDF= "data:application/pdf;base64," + Convert.ToBase64String(certificacion.Binario);
                }
                else
                {
                    formulario.FormularioPDF = "data:application/pdf;base64," + Convert.ToBase64String(common.Reporting("formulario13592024", parametros, "PDF", Context));
                }
            }
            return PartialView(formulario);
        }
        [ValidarPermisos]
        public IActionResult Formulario1357Explicado(int Id)
        {
            var formulario = new Formulario();
            return PartialView();
        }
    }
}