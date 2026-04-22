using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Linq;
using DAL.Data;

namespace EspacioSAF20.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class ForgotPasswordModel : PageModel
    {
        private readonly UserManager<User> _userManager;
        private readonly IEmailSender _emailSender;
        public MicPersonas20Context Context;

        public ForgotPasswordModel(UserManager<User> userManager, IEmailSender emailSender, MicPersonas20Context context)
        {
            _userManager = userManager;
            _emailSender = emailSender;
            Context = context;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                var persona = Context.Personas.FirstOrDefault(x => x.Email == Input.Email);
                if (persona == null)
                {
                    return RedirectToPage("./ForgotPasswordConfirmation");
                }
                var user = await _userManager.FindByEmailAsync(persona.DNI.ToString());
                var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                var callbackUrl = Url.Page(
                    "/Account/ResetPassword",
                    pageHandler: null,
                    values: new { code },
                    protocol: Request.Scheme);
                string sHTML = "";
                sHTML +=  $"Para Poder Recuperar Su Contraseña <a href = '{HtmlEncoder.Default.Encode(callbackUrl)}'> Haga Click Aqui</a>.";
                common.EnviarMail(Input.Email, "Ejercito Argentino - Contaduria General - Espacio SAF 2.0 - Recuperacion de Contraseña", sHTML, "");
                return RedirectToPage("./ForgotPasswordConfirmation");
            }

            return Page();
        }
    }
}
