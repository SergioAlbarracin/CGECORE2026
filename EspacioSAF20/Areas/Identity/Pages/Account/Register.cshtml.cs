using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Commons.Identity.Services;
using DAL.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;

namespace EspacioSAF20.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class RegisterModel : PageModel
    {
        private readonly SignInService<User> _signInManager;
        private readonly UserService<User> _userManager;
        private readonly ILogger<RegisterModel> _logger;
        private readonly IEmailSender _emailSender;
        public MicPersonas20Context Context;

        public RegisterModel(
            UserService<User> userManager,
            SignInService<User> signInManager,
            ILogger<RegisterModel> logger,
            IEmailSender emailSender, MicPersonas20Context context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _emailSender = emailSender;
            Context = context;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            [Display(Name = "Email")]
            public string Email { get; set; }

            [Required]
            [Display(Name = "Fecha de Nacimiento")]
            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
            public DateTime FechaNacimiento { get; set; }

            [Required]
            [Display(Name = "Destino y Grado")]
            public int GradoId { get; set; }

            [Required]
            [Display(Name = "CUIL")]
            [StringLength(11, ErrorMessage = "El {0} debe contener {2} caracteres.", MinimumLength = 11)]
            public string CUIL { get; set; }

            [Required]
            [StringLength(100, ErrorMessage = "El {0} debe contener al menos {2} y como maximo {1} caracteres.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string Password { get; set; }

            [DataType(DataType.Password)]
            [Display(Name = "Confirma Contraseña")]
            [Compare("Password", ErrorMessage = "La Contraseña y Confirmacion No Coincidden")]
            public string ConfirmPassword { get; set; }
        }

        public void OnGet(string returnUrl = null)
        {
            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl = returnUrl ?? Url.Content("~/");
            if (ModelState.IsValid)
            {
               
                var usuario = Context.Personas.FirstOrDefault(x=> x.Email==Input.Email && x.Cuil==Input.CUIL && x.FechaNacimiento==Input.FechaNacimiento && x.Categoria.Id==Input.GradoId);
                if (usuario.Id==0)
                {
                    ModelState.AddModelError(string.Empty, "Datos del Usuario Invalidos!!!");
                    return Page();
                }
                if (usuario.EnMicPersonas20 == true)
                {
                    ModelState.AddModelError(string.Empty, "Usuario Ya Existente Intente Recuperar Contrasena!!!");
                    return Page();
                }
                var user = new User() { UserName = Input.Email, Email = Input.Email };
                var result = await _userManager.CreateAsync(user, Input.Password);
                if (result.Succeeded)
                {
                    _logger.LogInformation("Usuario Creado Exitosamente!!!");
                    usuario.EnMicPersonas20 = true;
                    usuario.Email = Input.Email;
                    Context.Personas.Update(usuario);
                    Context.SaveChanges();

                    var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    var callbackUrl = Url.Page(
                        "/Account/ConfirmEmail",
                        pageHandler: null,
                        values: new { userId = user.Id, code = code },
                        protocol: Request.Scheme);
                    string sHTML = "";
                    sHTML += $"Para Confirmar Su Registro <a href = '{HtmlEncoder.Default.Encode(callbackUrl)}'> Haga Click Aqui</a>.";
                    common.EnviarMail(Input.Email, "CGE - MicPersonas 2.0 - Registro de Usuario", sHTML, "");
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return LocalRedirect(returnUrl);
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return Page();
        }
    }
}
