using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class JuiciosController : BaseController
    {
        JuiciosService servicio = new JuiciosService();
        public JuiciosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }

        [ValidarPermisos]
        public IActionResult JuiciosDataTable()
        {
            var liquidaciones = servicio.TraeJuicios(User.Identity.Name).OrderByDescending(x => x.Fecha).AsQueryable();
            return DataTable(liquidaciones);
        }

        [ValidarPermisos]
        public async Task<IActionResult> _ListadoEventos(int Id)
        {
            IEnumerable<Eventos> eventos = servicio.TraeEventos(Id);
            @ViewBag.JuicioId = Id;
            return PartialView("_ListadoEventos", eventos);
        }
    }
}