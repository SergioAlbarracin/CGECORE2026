using Commons.Models;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using DAL.Security;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class FamiliaresController : BaseController
    {
        FamiliaresService servicio = new FamiliaresService();
        public FamiliaresController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult ObtenerFamiliares(Page<FamiliaresDTO> page)
        {
            var persona = _common.TraePersona();
            LiquidaHaberesService servicio = new LiquidaHaberesService(Context);
            servicio.ActualizaFamiliares(persona);
            IEnumerable<FamiliaresDTO> familiares = Context.Familiares.Where(x=>x.Persona.Id==persona.Id && x.FechaBaja==null).Select(x=> new FamiliaresDTO {Apellido=x.Apellido,Cuil=x.Cuil,Discapacidad=x.Discapacidad==true?"SI":"NO",FechaCasamiento=Convert.ToDateTime(x.FechaCasamiento).ToString("dd/MM/yyyy"),Id=x.Id,FechaNacimiento=Convert.ToDateTime(x.FechaNacimiento).ToString("dd/MM/yyyy"),Nombres=x.Nombres,NumeroDocumento=x.NumeroDocumento,Parentesco=x.Parentesco.Nombre,Convive=x.Convive==true?"SI":"NO",NivelEstudios=x.NielEscolaridad.Nombre });
            page.SelectPage("/Creditos/ObtenerFamiliares",
                familiares.Where(x=>x.Apellido.Contains(page.SearchText) || x.NumeroDocumento==Convert.ToInt16(page.SearchText)),familiares.Count()
                );

            return PartialView("_ListadoFamiliares", page);
        }
    }
}