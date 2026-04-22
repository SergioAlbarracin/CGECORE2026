using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using DAL.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Linq;
using DAL.Models;
using Microsoft.AspNetCore.Http;

namespace MicPersonas20.Areas.Identity.Pages.Account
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
            [RegularExpression("([1-9][0-9]*)", ErrorMessage = "Debe Ingresar su DNI sin puntos ni simbolos")]
            public string Email { get; set; }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                Personas persona = new Personas();
                try
                {
                   persona = Context.Personas.FirstOrDefault(x => x.DNI == Convert.ToInt32(Input.Email) && x.Email!=null);
                }
                catch
                {
                    this.HttpContext.Session.SetString("Casilla", "");
                }
                if (persona == null)
                {
                    this.HttpContext.Session.SetString("Casilla", "");
                    return RedirectToPage("./ForgotPasswordConfirmation");
                }
                var user = await _userManager.FindByEmailAsync(persona.DNI.ToString());
                if (user==null)
                {
                    var newuser = new User() { UserName = persona.DNI.ToString(), Email = persona.DNI.ToString() };
                    var result1 = await _userManager.CreateAsync(newuser, "sinclave2020");
                    persona.EnMicPersonas20 = true;
                    persona.Password = "sinclave2020";
                    Context.Personas.Update(persona);
                    Context.SaveChanges();
                    user = await _userManager.FindByEmailAsync(persona.DNI.ToString());
                }
                var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                var callbackUrl = Url.Page(
                    "/Account/ResetPassword",
                    pageHandler: null,
                    values: new { code },
                    protocol: Request.Scheme);
                string sHTML = "";
                string asteriscos = "***********************************************************************";
                string[] correoinicial = persona.Email.Split("@");
                if (correoinicial.Length<2)
                {
                    this.HttpContext.Session.SetString("Casilla", "");
                    return RedirectToPage("./ForgotPasswordConfirmation");
                }
                string correo = persona.Email.Substring(0, 2) + asteriscos.Substring(0, correoinicial[0].Length - 2) + "@" + correoinicial[1];
                sHTML +=  $"Estimado: {persona.Apellido},{persona.Nombres}, para Poder Recuperar Su Contraseña <a href = '{HtmlEncoder.Default.Encode(callbackUrl)}'> Haga Click Aqui</a>.";
                sHTML = sHTML + "</br></br><b> Recuerde Ingresar una Password de al menos 8 caracteres, al menos una mayuscula, al menos una minuscula y al menos un numero</b> ";
                common.EnviarMail(persona.Email, "Ejercito Argentino - Contaduria General - Haberes 2.0 - Recuperacion de Contraseña", sHTML, "");
                this.HttpContext.Session.SetString("Casilla",correo);
                return RedirectToPage("./ForgotPasswordConfirmation");
            }
            return Page();
        }
    }
}