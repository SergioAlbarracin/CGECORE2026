using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Commons.Extensions;
using Commons.Identity.Attributes;
using Commons.Identity.Extensions;
using Microsoft.AspNetCore.Authorization;
using Commons.Identity.Services;
using DAL.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace DAL.Security
{
    public class ValidarPermisosAttribute : TypeFilterAttribute
    {
        public ValidarPermisosAttribute() : base(typeof(ValidarPermisosFilter))
        {
            Order = 2;
        }
    }

    public class ValidarPermisosFilter : IAuthorizationFilter
    {
        private readonly MicPersonas20Context _dbContext;

        public ValidarPermisosFilter(MicPersonas20Context dbContext)
        {
            _dbContext = dbContext;
        }
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            
            // Esto es por si tiene el filtro de no validar permisos. No borrar.
            //if (context.ActionDescriptor.FilterDescriptors.Any(x => x.Filter.GetType() == typeof(NoValidarPermisosAttribute))) return;

            // Esto lee si es administrador de la commons. Borrar si es necesario.
            //var isAdmin = context.HttpContext.User.IsAdmin();
            //if (isAdmin) return;
            
            // Esto lee si es administrador del workspace, de la commons. Borrar si es necesario. 
            //var isWorkSpaceAdmin = context.HttpContext.User.IsWorkSpaceAdmin(context.HttpContext.User.GetWorkSpaceId());
            //if (isWorkSpaceAdmin) return;


            // Variables de accion, controlador y area que está solicitando. Y la identidad de usuario.

            //string area = context.RouteData.Values["area"]?.ToString();
            string controller = context.RouteData.Values["controller"].ToString();
            //string action = context.RouteData.Values["action"].ToString();

            //var userIdentity = context.HttpContext.User;
            //var userName = userIdentity.Identity.Name;


            ////////////////////////////////////
            // Acá va la logica de permisos. La base de datos es _dbContext
            ////////////////////////////////////
            var usuario = common.TraeUsuario(context.HttpContext.User.Identity.Name,_dbContext);
            if (usuario==null)
            {
                context.Result = new ForbidResult();
                return;
            }
            var proyecto = System.Reflection.Assembly.GetEntryAssembly().GetName().Name;
            if (usuario.EsAdministrador==false)
            {
                var opcionmenu = _dbContext.OpcionesMenu.FirstOrDefault(x => x.Metodo == controller && x.SubMenu.Modulo.Nombre==proyecto);
                var permitido = true;
                var persona = _dbContext.Personas.FirstOrDefault(x => x.DNI == Convert.ToInt64(usuario.UserName) && x.Baja == null && x.NOU>0 && x.FechaAltaProvisoria==null);
                if (persona == null)
                {
                    persona = _dbContext.Personas.FirstOrDefault(x => x.DNI == Convert.ToInt64(usuario.UserName));
                }
                var permiso = _dbContext.PerfilesPersonas.FirstOrDefault(x => x.Persona.Id == persona.Id && x.Perfil.Sistema.Id == opcionmenu.SubMenu.Modulo.Id);
                if (permiso == null)
                {
                    permitido = false;
                }
                var opcion = _dbContext.PerfilesOpcionesMenu.FirstOrDefault(x => x.Perfil.Id == permiso.Perfil.Id && x.OpcionMenu.Metodo == controller);
                if (opcion == null)
                {
                    permitido = false;
                }
                if (!permitido)
                {
                    context.Result = new ForbidResult();
                }
            }
        }
    }
}
