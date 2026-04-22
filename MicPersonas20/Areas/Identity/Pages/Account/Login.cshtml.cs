using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using DAL.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;
using Commons.Identity.Services;
using MicPersonas20.Services;
using Microsoft.AspNetCore.Http;
using DAL.Models;
using Commons.Controllers;

namespace MicPersonas20.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private readonly SignInManager<User> _signInManager;
        private readonly UserService<User> _userManager;
        private readonly ILogger<LoginModel> _logger;
        public MicPersonas20Context Context;

        public LoginModel(SignInManager<User> signInManager, ILogger<LoginModel> logger, UserService<User> userManager,MicPersonas20Context context)
        {
            _signInManager = signInManager;
            _logger = logger;
            _userManager = userManager;
            Context = context;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public string ReturnUrl { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public class InputModel
        {
            [Required]
            [RegularExpression("([1-9][0-9]*)", ErrorMessage = "Debe Ingresar su DNI sin puntos ni simbolos")]
            public string Email { get; set; }

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [Display(Name = "Remember me?")]
            public bool RememberMe { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }

            returnUrl = returnUrl ?? Url.Content("~/");

            // Clear the existing external cookie to ensure a clean login process
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl = returnUrl ?? Url.Content("~/");

            if (ModelState.IsValid)
            {
                var Persona=new Personas();
                Persona = Context.Personas.FirstOrDefault(x => x.Baja == null && x.DNI == Convert.ToInt32(Input.Email) && x.FechaAltaProvisoria == null);
                try
                {
                    Persona = Context.Personas.FirstOrDefault(x => x.Baja==null && x.DNI == Convert.ToInt32(Input.Email) && x.FechaAltaProvisoria==null);
                    if (Persona==null)
                    {
                        Persona = Context.Personas.FirstOrDefault(x => x.DNI == Convert.ToInt32(Input.Email));
                    }
                }
                catch
                {
                    ModelState.AddModelError(string.Empty, "Debe Ingresar Un DNI");
                    return Page();
                }
                if (Persona==null)
                {
                    ModelState.AddModelError(string.Empty, "Usuario o Password Incorrectos (501)");
                    return Page();
                }
                if(Persona.TipoLogin == null && Persona.Categoria.Escalafon.Militar==true)
                {
                    Persona.TipoLogin = Context.TiposLogin.Find(1);
                }
                if (Persona.TipoLogin == null && Persona.Categoria.Escalafon.Militar == false)
                {
                    Persona.TipoLogin = Context.TiposLogin.Find(2);
                }
                Context.Personas.Update(Persona);
                Context.SaveChanges();
                if (Persona.TipoLogin.Id == 1)
                {
                    var IntranetAPI = new ApiEA();
                    ApiEA.UATModel uatAPI = IntranetAPI.LoginApiEA(Input.Email, Input.Password, 1);
                    if (uatAPI.status == 500)
                    {
                        if (uatAPI.mensaje.Contains("apicps"))
                        {
                            return Redirect("https://recuperacion.ejercito.mil.ar");
                        }
                        else
                        {
                            ModelState.AddModelError(string.Empty, uatAPI.mensaje);
                            return Page();
                        }
                    }
                    var user = await _userManager.FindByEmailAsync(Input.Email);
                    if (user==null)
                    {
                        var newuser = new User() { UserName = Input.Email, Email = Input.Email };
                        var result1 = await _userManager.CreateAsync(newuser, Input.Password);
                        user = await _userManager.FindByEmailAsync(Input.Email);
                    }
                    else
                    {
                        var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                        var result2 = await _userManager.ResetPasswordAsync(user, code, Input.Password);
                    }
                    if (Persona.EnMicPersonas20==false || Persona.Password!=Input.Password)
                    {
                        Persona.EnMicPersonas20 = true;
                        Persona.Password = Input.Password;
                        Context.Personas.Update(Persona);
                        Context.SaveChanges();
                    }
                }
                else
                {
                    if (Persona.Password.Trim() == Input.Password.Trim())
                    {
                        var user = await _userManager.FindByEmailAsync(Input.Email);
                        if (user == null)
                        {
                            var newuser = new User() { UserName = Input.Email, Email = Input.Email };
                            var result1 = await _userManager.CreateAsync(newuser, Input.Password);
                            user = await _userManager.FindByEmailAsync(Input.Email);
                        }
                        else
                        {
                            var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                            var result2 = await _userManager.ResetPasswordAsync(user, code, Input.Password);
                        }
                        if (Persona.EnMicPersonas20 == false || Persona.Password != Input.Password)
                        {
                            Persona.EnMicPersonas20 = true;
                            Persona.Password = Input.Password;
                            Context.Personas.Update(Persona);
                            Context.SaveChanges();
                        }
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Usuario o Password Incorrectos (503)");
                        return Page();
                    }
                }
                var result = await _signInManager.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: true);
                if (result.Succeeded)
                {
                    _logger.LogInformation("User logged in.");
                    var persona20 = Context.Personas.FirstOrDefault(x => x.Baja==null && x.DNI == Convert.ToInt32(Input.Email));
                    if (persona20 == null)
                    {
                        persona20 = Context.Personas.FirstOrDefault(x =>x.DNI == Convert.ToInt32(Input.Email));
                    }
                    var user = await _userManager.FindByEmailAsync(Input.Email);
                    UAT uat = new UAT();
                    uat.TokenPersona = user.Id;
                    uat.Persona = persona20;
                    uat.IPAddress = HttpContext.Connection.RemoteIpAddress.MapToIPv4().ToString();
                    uat.Token = common.Encrypt(user.Id + DateTime.Now.ToString("yyyyMMddHHmmssffff"),"Personas");
                    uat.FechaHora = DateTime.Now;
                    Context.UAT.Add(uat);
                    Context.SaveChanges();
                    return LocalRedirect(returnUrl);
                }
                if (result.RequiresTwoFactor)
                {
                    return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, RememberMe = Input.RememberMe });
                }
                if (result.IsLockedOut)
                {
                    _logger.LogWarning("User account locked out.");
                    return RedirectToPage("./Lockout");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    return Page();
                }
            }
            return Page();
        }
    }
}
