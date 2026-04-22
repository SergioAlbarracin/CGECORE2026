using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System;

namespace MicPersonas20.Controllers
{
    public class ConsultaEmbargosController : BaseController
    {
        JuiciosService servicio = new JuiciosService();
        public ConsultaEmbargosController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }

        [ValidarPermisos]
        public IActionResult EmbargosDataTable()
        {
            var persona = _common.TraePersona();
            var liquidaciones = Context.PersonasEmbargos.Where(x => x.Persona.DNI==persona.DNI && x.FechaBaja == null && x.Hasta > System.DateTime.Today).OrderBy(x => x.Desde).Select(x => new CnsultaEmbargosDTO
            {
                Autos = x.Autos,
                Juzgado = x.Juzgado,
                Localidad = x.LocalidadJuzgado,
                Desde = Convert.ToDateTime(x.Desde).ToString("dd/MM/yyyy"),
                CuotaFija = x.CuotaFija.ToString("C2"),
                Expediente = x.Expediente,
                MontoTotal = x.MontoTotal.ToString("C2"),
                Tipo=x.Tipo.Nombre,
                Id = x.Id,
                Porcentaje = x.PorcentajeBruto.ToString()
            }
            );
            return DataTable(liquidaciones);
        }
    }
}