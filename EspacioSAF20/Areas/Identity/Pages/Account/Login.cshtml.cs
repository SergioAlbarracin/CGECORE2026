using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;
using Commons.Identity.Services;
using EspacioSAF20.Services;
using Microsoft.AspNetCore.Http;
using DAL.Data;
using DAL.Models;
using Commons.Controllers;

namespace EspacioSAF20.Areas.Identity.Pages.Account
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
                // This doesn't count login failures towards account lockout
                // To enable password failures to trigger account lockout, set lockoutOnFailure: true

                MD5 md5hash = MD5.Create();
                byte[] data = md5hash.ComputeHash(Encoding.UTF8.GetBytes(Input.Password));
                StringBuilder sBuilder = new StringBuilder();
                for (int i = 0; i < data.Length; i++)
                {
                    sBuilder.Append(data[i].ToString("x2"));
                }
                var persona = Context.Personas.FirstOrDefault(x => x.DNI == Convert.ToInt32(Input.Email) && x.TipoLogin!=null && x.Baja==null && x.FechaAltaProvisoria==null);
                if (persona==null)
                {
                    ModelState.AddModelError(string.Empty, "Usuario o Password Incorrectos");
                    return Page();
                }
                if (persona.TipoLogin.Id==1)
                {
                    var IntranetAPI = new ApiEA();
                    try
                    {
                        ApiEA.UATModel uatAPI = IntranetAPI.LoginApiEA(Input.Email, Input.Password, 1);
                        if (uatAPI.status == 500)
                        {
                            ModelState.AddModelError(string.Empty, "Usuario o Password Incorrectos");
                            return Page();
                        }
                        HttpContext.Session.SetString("UATEMGE", uatAPI.UAT);
                    }
                    catch
                    {
                        BaseController controlador = new BaseController();
                        controlador.AddPageAlerts(BaseController.PageAlertType.Error, "Error en el Servicio de Autenticacion de EMGE - Por favor Contactar al B Com 602 o CPS!!!");
                    }
                    if (persona.EnMicPersonas20 == false)
                    {
                        var user = new User() { UserName = Input.Email, Email = Input.Email };
                        var result1 = await _userManager.CreateAsync(user, Input.Password);
                        persona.EnMicPersonas20 = true;
                        persona.Password = Input.Password;
                        Context.Personas.Update(persona);
                        Context.SaveChanges();
                    }
                    else
                    {
                        var usuario = await _userManager.FindByEmailAsync(Input.Email);
                        var code = await _userManager.GeneratePasswordResetTokenAsync(usuario);
                        var result2 = await _userManager.ResetPasswordAsync(usuario, code, Input.Password);
                    }
                }
                else
                {
                    if (persona.Password.Trim() == Input.Password.Trim())
                        {
                            if (persona.EnMicPersonas20 == false)
                            {
                                var user = new User() { UserName = Input.Email, Email = Input.Email };
                                var result1 = await _userManager.CreateAsync(user, Input.Password);
                                persona.EnMicPersonas20 = true;
                                persona.Password = Input.Password;
                                Context.Personas.Update(persona);
                                Context.SaveChanges();
                            }
                        }
                        else
                        {
                            ModelState.AddModelError(string.Empty, "Usuario o Password Incorrectos");
                            return Page();
                        }
                }
                var result = await _signInManager.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: true);
                if (result.Succeeded)
                {
                    ApiIntranetEA api = new ApiIntranetEA();
                    ApiIntranetEA.LoginIntranetEAModel login = new ApiIntranetEA.LoginIntranetEAModel();
                    _logger.LogInformation("User logged in.");
                    HttpContext.Session.SetString("UATEMGE", "");
                    HttpContext.Session.SetString("PersonaId", persona.Id.ToString());
                    HttpContext.Session.SetString("PersonaDNI", persona.DNI.ToString());
                    HttpContext.Session.SetString("EsAdministrador", persona.EsAdministrador.ToString());
                    HttpContext.Session.SetString("Password", Input.Password);
                    UAT uat = new UAT();
                    uat.Persona = persona;
                    var user = await _userManager.FindByEmailAsync(Input.Email);
                    uat.Token = common.Encrypt(user.Id + DateTime.Now.ToString("yyyyMMddHHmmssffff"), "Personas");
                    HttpContext.Session.SetString("UAT", uat.Token);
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

            // If we got this far, something failed, redisplay form
            return Page();
        }
    }
}
