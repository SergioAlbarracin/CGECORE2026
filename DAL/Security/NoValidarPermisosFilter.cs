using System;
using System.Collections.Generic;
using System.Text;
using Commons.Identity.Attributes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DAL.Security
{
    public class NoValidarPermisosAttribute : TypeFilterAttribute
    {
        public NoValidarPermisosAttribute() : base(typeof(NoValidarPermisosFilter))
        {
            Order = 1;
        }
    }

    public class NoValidarPermisosFilter : IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
        }
    }
}
