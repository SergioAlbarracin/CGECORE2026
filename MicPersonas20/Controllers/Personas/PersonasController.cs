using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class PersonasController : BaseController
    {
        public PersonasController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            Personas persona = Context.Personas.FirstOrDefault(x=>x.DNI==Convert.ToInt32(User.Identity.Name) && x.FechaAltaProvisoria == null);
            return View("DatosPersona",persona);
        }

        [ValidarPermisos]
        [HttpPost]
        public async System.Threading.Tasks.Task<ActionResult> Update(Personas persona)
        {
            var personas = Context.Personas.Where(x => x.DNI == Convert.ToInt32(User.Identity.Name));
            foreach (var d in personas)
            {
                if (d.Celular != persona.Celular)
                {
                    d.InicioMateo = null;
                }
                d.Celular = persona.Celular;
                d.Whatsapp= common.Right(common.sin_simbolos(d.Celular), 8);
                d.Telefono = persona.Telefono;
                d.Email = persona.Email;
                Context.Personas.Update(d);
            }
            Context.SaveChanges();
            return Redirect("/");
        }
    }
}