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
            IEnumerable<FamiliaresDTO> familiares = servicio.TraeFamiliares(User.Identity.Name);
            page.SelectPage("/Creditos/ObtenerFamiliares",
                familiares.Where(x=>x.Apellido.Contains(page.SearchText) || x.NumeroDocumento==Convert.ToInt16(page.SearchText)),familiares.Count()
                );

            return PartialView("_ListadoFamiliares", page);
        }
    }
}