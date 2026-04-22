using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System.IO;
using System;
using System.Drawing;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class FirmaJSAFController : BaseController
    {
        public FirmaJSAFController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var persona = _common.TraePersona();
            var ulh = persona.Unidad.ULH;
            ViewBag.Apellido = persona.Apellido;
            ViewBag.Nombres = persona.Nombres;
            return View("CambiaFirma",ulh);
        }

        [ValidarPermisos]
        [HttpPost]
        public async System.Threading.Tasks.Task<ActionResult> Update(IFormFile file, int id)
        {
            if (!file.FileName.ToUpper().Contains(".JPG") && !file.FileName.ToUpper().Contains(".PNG") && !file.FileName.ToUpper().Contains(".JPEG"))
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar una Firma En Formato Grafico JPG o PNG");
                return Redirect("/");
            }
            var ulh = _common.TraePersona().Unidad.ULH;
            var persona = _common.TraePersona();

            if (file!=null)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await file.CopyToAsync(memoryStream);
                    ulh.FirmaJefeULH= common.imageaByte(common.resizeImage(common.ByteaImage(memoryStream.ToArray()), new Size(300, 300)));
                    Context.ULH.Update(ulh);
                }
            }
            Context.SaveChanges();
            return Redirect("/");
        }
    }
}