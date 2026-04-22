using DAL.Data;
using DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Threading.Tasks;

namespace MicPersonas20
{
    public class TokenAuthMiddleware
    {
        private readonly ILogger<LoginModel> _logger;
        private readonly RequestDelegate _next;
        public TokenAuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var token = context.Request.Query["token"].FirstOrDefault();

            if (!string.IsNullOrEmpty(token))
            {
                var scope = context.RequestServices.CreateScope();
                var Context = scope.ServiceProvider.GetRequiredService<MicPersonas20Context>();
                var _userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
                var _signInManager = scope.ServiceProvider.GetRequiredService<SignInManager<User>>();
                var persona20 = Context.UAT.FirstOrDefault(x => x.Token == token);
                if (persona20!=null)
                {
                    var user = await _userManager.FindByEmailAsync(persona20.Persona.DNI.ToString());
                    var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var result2 = await _userManager.ResetPasswordAsync(user, code, persona20.Id.ToString());
                    var result = await _signInManager.PasswordSignInAsync(persona20.Persona.DNI.ToString(), persona20.Id.ToString(), false, lockoutOnFailure: true);
                    context.Response.Redirect(context.Request.Path);
                    return;
                }
            }
            await _next(context);

        }
    }
}
