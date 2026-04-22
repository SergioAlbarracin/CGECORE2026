using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using MicPersonas20.Services;
using System.Linq;
using System;
using Microsoft.AspNetCore.Http;
using System.Drawing;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using System.IO;
using OfficeOpenXml;

namespace MicPersonas20.Controllers
{
    public class MateoController : BaseController
    {
        ApiMicPersonas20 api = new ApiMicPersonas20();
        public MateoController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        public ActionResult Index()
        {
            return Redirect("https://chatgpt.com/g/g-kolvhNH8T-mateo-asistente-ai/c/428ff9e3-a7c5-4c31-8c78-de849ac4721d");
            //return View();
        }
    }
}
