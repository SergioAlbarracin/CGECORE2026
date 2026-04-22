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
using Microsoft.AspNetCore.Rewrite.Internal.UrlActions;

namespace Commons.Controllers.ViewComponents.Layout
{
    public class SidebarViewComponent : ViewComponent
    {
        private readonly IHostingEnvironment env;
        public MicPersonas20Context Context;
        public SidebarViewComponent(IHostingEnvironment env, MicPersonas20Context context)
        {
            if (env == null)
                throw new ArgumentNullException(nameof(env));
            Context = context;

            this.env = env;
        }
        public IViewComponentResult Invoke(string filter)
        {
            var usuario = Context.Personas.FirstOrDefault(x => x.DNI == Convert.ToInt32(User.Identity.Name) && x.FechaAltaProvisoria==null && x.Baja==null);
            if (usuario==null)
            {
                usuario = Context.Personas.FirstOrDefault(x => x.DNI == Convert.ToInt32(User.Identity.Name) && x.FechaAltaProvisoria == null);
            }
            var sidebars = new List<SidebarMenu>();
            sidebars.Add(MenuHelpers.AddHeader("Menú Principal"));
            var perfil = Context.PerfilesPersonas.FirstOrDefault(x => x.Persona.Id == usuario.Id && x.Perfil.Sistema.Id==4);
            if (perfil==null && usuario.Unidad!=null && usuario.Baja==null && usuario.FechaAltaProvisoria==null)
            {
                PerfilesPersonas perfilnuevo = new PerfilesPersonas();
                perfilnuevo.Persona = usuario;
                perfilnuevo.Perfil = Context.Perfiles.Find(2);
                Context.PerfilesPersonas.Add(perfilnuevo);
                Context.SaveChanges();
                perfil = Context.PerfilesPersonas.FirstOrDefault(x => x.Persona.Id == usuario.Id && x.Perfil.Sistema.Id == 4);
            }
            var submenues = Context.PerfilesOpcionesMenu.Where(x => x.Perfil.Id == perfil.Perfil.Id).Select(z => new SubMenuesDTO { Id = z.OpcionMenu.SubMenu.Id, Icono = z.OpcionMenu.SubMenu.Icono, Nombre = z.OpcionMenu.SubMenu.Nombre,Orden=z.OpcionMenu.SubMenu.Orden }).Distinct();
            if (submenues!=null)
            {
                foreach (var submenu in submenues.OrderBy(x=>x.Orden))
                {
                    var agregasubmenu = MenuHelpers.AddTree(submenu.Nombre, submenu.Icono);
                    var opciones = Context.PerfilesOpcionesMenu.Where(x => x.Perfil.Id == perfil.Perfil.Id && x.OpcionMenu.SubMenu.Id == submenu.Id);
                    var agregaopciones = new List<SidebarMenu>();
                    foreach (var opcion in opciones)
                    {
                        agregaopciones.Add(MenuHelpers.AddModule(opcion.OpcionMenu.Nombre, "/"+opcion.OpcionMenu.Metodo+opcion.OpcionMenu.Parametros, opcion.OpcionMenu.Icono));
                    }
                    agregasubmenu.TreeChild = agregaopciones;
                    sidebars.Add(agregasubmenu);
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