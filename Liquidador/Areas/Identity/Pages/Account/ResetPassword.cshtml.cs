using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using DAL.Data;
using Microsoft.AspNetCore.Identity;
using MicPersonas20.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DAL.Models;

namespace MicPersonas20.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class ResetPasswordModel : PageModel
    {
        private readonly UserManager<User> _userManager;
        public MicPersonas20Context Context;

        public ResetPasswordModel(UserManager<User> userManager, MicPersonas20Context context)
        {
            _userManager = userManager;
            Context = context;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required]
            [Display(Name = "DNI:")]
            public string Email { get; set; }

            [Required]
            [StringLength(100, ErrorMessage = "La {0} Debe Ser al menos de {2} y como maximo {1} caracteres long.", MinimumLength = 8)]
            [Display(Name = "Contraseña")]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [DataType(DataType.Password)]
            [Display(Name = "Confirma Contraseña")]
            [Compare("Password", ErrorMessage = "La Contraseña y la Confirmacion Deben Coincidir")]
            public string ConfirmPassword { get; set; }

            public string Code { get; set; }
        }

        public IActionResult OnGet(string code = null)
        {
            if (code == null)
            {
                return BadRequest("A code must be supplied for password reset.");
            }
            else
            {
                Input = new InputModel
                {
                    Code = code
                };
                return Page();
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userManager.FindByEmailAsync(Input.Email);
            if (user == null)
            {
                // Don't reveal that the user does not exist
                return RedirectToPage("./ResetPasswordConfirmation");
            }
            var result = await _userManager.ResetPasswordAsync(user, Input.Code, Input.Password);
            if (result.Succeeded)
            {
                var personas = Context.Personas.Where(x => x.DNI == Convert.ToInt32(user.UserName) && x.FechaAltaProvisoria==null);
                var IntranetAPI = new ApiEA();
                foreach (var persona in personas)
                {
                    if (persona.TipoLogin==null)
                    {
                        persona.TipoLogin = Context.TiposLogin.Find(2);
                        Context.Personas.Update(persona);
                    }
                    if (persona.TipoLogin.Id == 1)
                    {
                        var resultado = IntranetAPI.ChangePassApiEA(user.UserName, Input.Password);
                        if (resultado.Status==500)
                        {
                            ModelState.AddModelError(string.Empty, "Error de EMGE: "+resultado.Mensaje);
                            return Page();
                        }
                    }
                    persona.Password = Input.Password;
                    persona.EnMicPersonas20 = true; 
                    Context.Personas.Update(persona);
                }
                Context.SaveChanges();
                return RedirectToPage("./ResetPasswordConfirmation");
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return Page();

        }
    }
}
