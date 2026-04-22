using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Filters;
using DAL.Data;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    [Authorize]
    public class BaseController : Commons.Controllers.BaseController
    {
        public MicPersonas20Context Context;
        public common _common;
        private readonly SignInManager<User> _signInManager;
        private IHostingEnvironment _env;

        public BaseController(MicPersonas20Context context, IHostingEnvironment env)
        {
            Context = context;
            _env = env;
        }

        public BaseController(MicPersonas20Context context, SignInManager<User> signInManager)
        {
            Context = context;
            System.Security.Claims.ClaimsPrincipal _user = new System.Security.Claims.ClaimsPrincipal();
            _signInManager = signInManager;
            _common = new common(Context, _signInManager.Context.User);
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
        }
    }
}