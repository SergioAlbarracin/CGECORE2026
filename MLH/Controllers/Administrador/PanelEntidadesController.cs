using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.IO;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using MicPersonas20.Services;

namespace MicPersonas20.Controllers
{
    public class PanelEntidadesController : BaseController
    {
        ApiIntranetEA api = new ApiIntranetEA();
        public PanelEntidadesController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index(int LiquidacionId)
        {
            return View();
        }

        [ValidarPermisos]
        public IActionResult PanelEntidadesDataTable(int liquidacionId)
        {
            var entidades = Context.Entidades
                .OrderBy(x => x.CodigoCGE)
                .Select(x => new PanelEntidadesDTO { Id = x.Id, Codigo=x.CodigoCGE,Nombre=x.Nombre,CodigoSLU=x.CodigoSLU,EstadoConvenio=x.ActivaDisponible==true?"Activa":"Inactiva",EstadoConvenioId=x.ActivaDisponible==true?1:0, Estado = x.Activa == true ? "Activa" : "Inactiva", EstadoId = x.Activa == true ? 1 : 0 }) ;
            return DataTable(entidades);
        }
        [ValidarPermisos]
        public IActionResult _Edit(int Id)
        {
            var entidad = Context.Entidades.Find(Id);
            return PartialView(entidad);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult _Edit(Entidades entidad)
        {
            var d = Context.Entidades.Find(entidad.Id);
            d.ActivaDisponible = entidad.ActivaDisponible;
            d.TopeCuotaSocial = entidad.TopeCuotaSocial;
            d.Activa = entidad.Activa;
            d.FechaHoraModificacion = DateTime.Now;
            Context.Entidades.Update(d);
            Context.SaveChanges();
            AddPageAlerts(PageAlertType.Success, "Se Actualizo Correctamente la Entidad");
            return RedirectToAction("Index");
        }
    }
}