using DAL.Security;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using System;
using QRCoder;
using System.Drawing;
using System.Text;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;

namespace MicPersonas20.Controllers
{
    public class EntidadesController : BaseController
    {
        public EntidadesController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }
        [ValidarPermisos]
        public IActionResult EntidadesDataTable()
        {
            var entidades = Context.Entidades.OrderBy(x => x.Nombre);
            return DataTable(entidades);
        }
        [ValidarPermisos]
        public ActionResult _Create()
        {
            return PartialView();
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Create(Entidades Entidad)
        {
            try
            {
                ModelState.Remove("CodigoCGE");
                ModelState.Remove("CodigoSLU");
                ModelState.Remove("Id");
                if (ModelState.IsValid)
                {
                    Context.Entidades.Add(Entidad);
                    Context.SaveChanges();
                    var QRHash = Encrypt(Entidad.Id.ToString() + DateTime.Now.ToString(), "MIC");
                    var stream = new MemoryStream();
                    QRCodeGenerator qrGenerator = new QRCodeGenerator();
                    QRCodeData qrCodeData = qrGenerator.CreateQrCode(QRHash, QRCodeGenerator.ECCLevel.Q);
                    QRCode qrCode = new QRCode(qrCodeData);
                    Bitmap qrCodeImage = qrCode.GetGraphic(20);
                    qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                    Entidad.QR = stream.ToArray();
                    Entidad.Token = QRHash;
                    Context.Entidades.Update(Entidad);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se cargo correctamente la Entidad");
                    return RedirectToAction("Index", "Entidades");
                }
                else
                {
                    return PartialView(Entidad);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al cargar la Entidad. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "Entidades");
            }
        }
        [ValidarPermisos]
        public IActionResult Delete(int id)
        {
            try
            {
                Entidades entidad = Context.Entidades.Where(s => s.Id == id).First();
                Context.Entidades.Remove(entidad);
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception)
            {
                return RedirectToAction("_Update", id);
            }
        }
        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            return PartialView(Context.Entidades.Where(s => s.Id == id).First());
        }
        [ValidarPermisos]
        [HttpPost]
        public async Task<ActionResult> _Edit(Entidades entidad)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var d = Context.Entidades.Find(entidad.Id);
                    d.Activa = entidad.Activa;
                    d.CodigoCGE = entidad.CodigoCGE;
                    d.CodigoSLU = entidad.CodigoSLU;
                    d.Email = entidad.Email;
                    d.Localizacion = entidad.Localizacion;
                    d.Nombre = entidad.Nombre;
                    d.Online = entidad.Online;
                    d.Telefono = entidad.Telefono;
                    Context.Entidades.Update(d);
                    Context.SaveChanges();
                    AddPageAlerts(PageAlertType.Success, "Se modifico corretamente la Entidad.");
                    return RedirectToAction("Index", "Entidades");
                }
                else
                {
                    return PartialView(entidad);
                }
            }
            catch (System.Exception)
            {
                AddPageAlerts(PageAlertType.Error, "Hubo un error al modificar la Entidad. Intentelo nuevamente mas tarde.");
                return RedirectToAction("Index", "Entidades");
            }
        }

        public string Encrypt(string toEncrypt, string secretKey)
        {
            byte[] keyArray;
            byte[] toEncryptArray = UTF8Encoding.UTF8.GetBytes(toEncrypt);
            var md5Serv = System.Security.Cryptography.MD5.Create();
            keyArray = md5Serv.ComputeHash(UTF8Encoding.UTF8.GetBytes(secretKey));
            md5Serv.Dispose();
            var tdes = System.Security.Cryptography.TripleDES.Create();
            tdes.Key = keyArray;
            tdes.Mode = CipherMode.ECB;
            tdes.Padding = PaddingMode.PKCS7;
            ICryptoTransform cTransform = tdes.CreateEncryptor();
            byte[] resultArray =
              cTransform.TransformFinalBlock(toEncryptArray, 0,
              toEncryptArray.Length);
            tdes.Dispose();
            return sin_simbolos(Convert.ToBase64String(resultArray, 0, resultArray.Length));
        }

        string sin_simbolos(String cadena)
        {
            try
            {
                return Regex.Replace(cadena, @"[^a-zA-Z0-9 ñÑ]", "",
                                     RegexOptions.None, TimeSpan.FromSeconds(1.5));
            }
            catch (RegexMatchTimeoutException)
            {
                return String.Empty;
            }
        }

        [ValidarPermisos]
        [HttpGet]
        public async Task<ActionResult> _VerMapa(int id)
        {
            var entidad = Context.Entidades.Find(id);
            ViewBag.Series = "[['" + entidad.Nombre + "'," + entidad.Localizacion + ",1]]";
            ViewBag.Centro = "lat: "+ entidad.Localizacion.Split(",")[0] + ", lng: " + entidad.Localizacion.Split(",")[1];
            ViewBag.Telefono = entidad.Telefono;
            ViewBag.Domicilio = entidad.Direccion;
            ViewBag.Nombre = entidad.Nombre;
            return PartialView();
        }
        [ValidarPermisos]
        public ActionResult _ActivaEntidad(int id)
        {
            var Entidad = Context.Entidades.Find(id);
            Entidad.Activa = true;
            Context.Entidades.Update(Entidad);
            Context.SaveChanges();
            return RedirectToAction("Index", "Entidades");
        }
        [ValidarPermisos]
        public ActionResult _DesactivaEntidad(int id)
        {
            var Entidad = Context.Entidades.Find(id);
            Entidad.Activa = false;
            Context.Entidades.Update(Entidad);
            Context.SaveChanges();
            return RedirectToAction("Index", "Entidades");
        }
    }
}