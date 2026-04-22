using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MicPersonas20.Services
{
    public class FiltrarPerfilesAttribute : TypeFilterAttribute
    {
        public FiltrarPerfilesAttribute() : base(typeof(RouteClaimFilter))
        {
        }
    }

    public class RouteClaimFilter : IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            throw new System.NotImplementedException();
        }
    }
}
