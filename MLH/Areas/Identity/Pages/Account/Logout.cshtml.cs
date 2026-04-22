using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Commons.Identity.Services;
using DAL.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace MicPersonas20.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LogoutModel : PageModel
    {
        private readonly SignInService<User> _signInService;
        private readonly ILogger<LogoutModel> _logger;

        public LogoutModel(SignInService<User> signInService, ILogger<LogoutModel> logger)
        {
            _signInService = signInService;
            _logger = logger;
        }

        public async Task<IActionResult> OnGet()
        {
            await _signInService.SignOutAsync();
            _logger.LogInformation("User logged out.");
            return LocalRedirect("/identity/account/login");
        }

        public async Task<IActionResult> OnPost(string returnUrl = null)
        {
            await _signInService.SignOutAsync();
            _logger.LogInformation("User logged out.");
            return LocalRedirect("/identity/account/login");
            if (returnUrl != null)
            {
                return LocalRedirect(returnUrl);
            }
            else
            {
                return Page();
            }
        }
    }
}