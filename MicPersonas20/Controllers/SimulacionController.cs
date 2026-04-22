using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Security;
using System.Linq;
using System;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class SimulacionController : BaseController
    {
        public SimulacionController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public IActionResult Imprime(decimal importe,decimal cuota,int cuotas)
        {
            var legajo = Context.Personas.FirstOrDefault(x=>x.DNI==Convert.ToInt32(User.Identity.Name));
            string parametros = "&leg_id="+legajo.Id.ToString();
            parametros += "&importe=" + importe.ToString();
            parametros += "&cuota=" + cuota.ToString();
            parametros += "&cuotas=" + cuotas.ToString();
            @ViewBag.Resumen = "data:application/pdf;base64,"+ Convert.ToBase64String(common.Reporting("cre_simula_prestamo",parametros,"PDF",Context));
            return PartialView();
        }
    }
}