using Microsoft.AspNetCore.Identity;
using DAL.Data;
using DAL.Models;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MicPersonas20.Services
{
    public static class PrincipalExtensions
    {
        public static string Id(this ClaimsPrincipal claimsPrincipal)
        {
            string perfil = claimsPrincipal.FindFirstValue("UserId");

            return perfil;
        }
    }

    public class ClaimsService
    {
        private MicPersonas20Context Context;
        private readonly UserManager<User> _user;

        public ClaimsService(MicPersonas20Context context, UserManager<User> user)
        {
            Context = context;
            _user = user;
        }


        public async Task LoadClaims(User user)
        {
            List<string> claims = new List<string>()
            {
                "Perfil",
                "UserId"
            };

            foreach (string claimName in claims)
            {
                var claim = _user.GetClaimsAsync(user).Result.FirstOrDefault(c => c.Type == claimName);

                if (claim != null) await _user.RemoveClaimAsync(user, claim);
            }


            await _user.AddClaimAsync(user, new Claim("UserId", user.Id.ToString() ?? "0"));

        }


    }
}
