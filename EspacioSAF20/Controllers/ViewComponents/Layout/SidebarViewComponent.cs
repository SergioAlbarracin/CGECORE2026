using Commons.Helpers;
using Commons.Models;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Hosting;
using System;
using Microsoft.AspNetCore.Http;

namespace Commons.Controllers.ViewComponents.Layout
{
    public class SidebarViewComponent : ViewComponent
    {
        public MicPersonas20Context Context;
        private readonly IHostingEnvironment env;
        public SidebarViewComponent(IHostingEnvironment env, MicPersonas20Context context)
        {
            if (env == null)
                throw new ArgumentNullException(nameof(env));

            this.env = env;
            Context = context;
        }
        public IViewComponentResult Invoke(string filter)
        {
            var usuario = Context.Personas.FirstOrDefault(x => x.DNI == Convert.ToInt32(User.Identity.Name));
            var sidebars = new List<SidebarMenu>();
            sidebars.Add(MenuHelpers.AddHeader("Menú Principal"));
            var perfil = Context.PerfilesPersonas.FirstOrDefault(x => x.Persona.Id == usuario.Id && x.Perfil.Sistema.Id == 2);
            if (perfil!=null)
            {
                var submenues = Context.PerfilesOpcionesMenu.Where(x => x.Perfil.Id == perfil.Perfil.Id).Select(z => new SubMenues { Id = z.OpcionMenu.SubMenu.Id, Icono = z.OpcionMenu.SubMenu.Icono, Nombre = z.OpcionMenu.SubMenu.Nombre, Orden=z.OpcionMenu.SubMenu.Orden }).Distinct().ToList();
                if (submenues.Count() > 0)
                {
                    foreach (var submenu in submenues.OrderBy(x=>x.Orden))
                    {
                        var agregasubmenu = MenuHelpers.AddTree(submenu.Nombre, submenu.Icono);
                        var opciones = Context.PerfilesOpcionesMenu.Where(x => x.Perfil.Id == perfil.Perfil.Id && x.OpcionMenu.SubMenu.Id == submenu.Id);
                        var agregaopciones = new List<SidebarMenu>();
                        foreach (var opcion in opciones)
                        {
                            agregaopciones.Add(MenuHelpers.AddModule(opcion.OpcionMenu.Nombre, opcion.OpcionMenu.Metodo, opcion.OpcionMenu.Icono));
                        }
                        agregasubmenu.TreeChild = agregaopciones;
                        sidebars.Add(agregasubmenu);
                    }
                }
            }
            var sesion = MenuHelpers.AddTree("Sesion", "fa fa-power-off");
            sesion.TreeChild = new List<SidebarMenu>()
                    {
                        MenuHelpers.AddModule("Cierra Sesion", "/Identity/Account/Logout", "fa fa-sign-out"),
                    };
            sidebars.Add(sesion);
            return View("LayoutSidebar", sidebars);
        }
    }
}