using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System;
using DAL.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.OData;
using DAL.Services;

namespace MicPersonas20.Controllers
{  
    public class AlquilerController : BaseController
    {
        public AlquilerController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            ViewBag.Token=_common.TraeUsuarioUAT();
            return View();
        }
    }
}