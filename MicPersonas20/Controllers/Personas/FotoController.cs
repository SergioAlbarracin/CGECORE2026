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
    public class FotoController : BaseController
    {
        PersonasService servicio = new PersonasService();
        public FotoController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            var persona = _common.TraePersona();
            return View("CambiaFoto",persona);
        }

        [ValidarPermisos]
        [HttpPost]
        public async System.Threading.Tasks.Task<ActionResult> Update(IFormFile file, int id)
        {
            if (!file.FileName.ToUpper().Contains(".JPG") && !file.FileName.ToUpper().Contains(".PNG") && !file.FileName.ToUpper().Contains(".JPEG"))
            {
                AddPageAlerts(PageAlertType.Error, "Debe Seleccionar una Foto En Formato Grafico JPG o PNG");
                return Redirect("/");
            }
            var personas = Context.Personas.Where(x=>x.DNI==Convert.ToInt32(User.Identity.Name));
            
            if (file!=null)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await file.CopyToAsync(memoryStream);
                    foreach (var persona in personas)
                    {
                        persona.Foto=common.imageaByte(common.resizeImage(common.ByteaImage(memoryStream.ToArray()), new Size(300, 300)));
                        Context.Personas.Update(persona);
                    }
                }
            }
            Context.SaveChanges();
            return Redirect("/");
        }
    }
}