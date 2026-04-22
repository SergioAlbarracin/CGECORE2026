using Commons.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DAL.Data;
using DAL.Models;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using QRCoder;
using System;
using System.Drawing;
using Microsoft.AspNetCore.Mvc.Rendering;
using DAL.Security;

namespace MicPersonas20.Controllers
{
    public class PuestosController : BaseController
    {
        public PuestosController(MicPersonas20Context context, IHostingEnvironment env) : base(context, env)
        {
        }

        [ValidarPermisos]
        public ActionResult Index()
        {
            return View();
        }

        [ValidarPermisos]
        public IActionResult PuestosDataTable()
        {
            Personas persona = _common.TraePersona();
            return DataTable(Context.Puestos.Where(x => x.Unidad.Id == persona.Unidad.Id && x.FechaBaja==null).Select(x => new PuestosDTO {Id=x.Id,Nombre=x.Nombre,Tipo=x.Tipo.Nombre }).AsQueryable());
        }

        [ValidarPermisos]
        [HttpGet]
        public ActionResult _Create()
        {
            @ViewBag.TiposPuesto = Context.TipoPuesto.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView();
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Create(Puestos Puesto)
        {
            Personas persona = _common.TraePersona();
            var tipo = Context.TipoPuesto.Find(Puesto.Tipo.Id);
            Puesto.Tipo = tipo;
            Puesto.Unidad = persona.Unidad;
            Context.Puestos.Add(Puesto);
            Context.SaveChanges();
            return RedirectToAction("Index");
        }

        [ValidarPermisos]
        public IActionResult Delete(int id)
        {
            var puesto = Context.Puestos.Find(id);
            puesto.FechaBaja = DateTime.Now;
            Context.Puestos.Update(puesto);
            Context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [ValidarPermisos]
        public ActionResult _Edit(int id)
        {
            @ViewBag.TiposPuesto = Context.TipoPuesto.OrderBy(x => x.Nombre).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            return PartialView(Context.Puestos.Find(id));
        }

        [ValidarPermisos]
        [HttpPost]
        public ActionResult _Edit(Puestos Puesto)
        {
            Puestos m = Context.Puestos.Find(Puesto.Id);
            var tipo = Context.TipoPuesto.Find(Puesto.Tipo.Id);
            m.Tipo = tipo;
            m.Nombre = Puesto.Nombre;
            m.Coordenadas = Puesto.Coordenadas;
            Context.SaveChanges();
            return RedirectToAction("Index");
        }

        [ValidarPermisos]
        [HttpGet]
        public async Task<IActionResult> _GenerarQR(int id)
        {
            var UltimoCodigo = Context.PuestosCodigos.Where(x => x.Puesto.Id == id).OrderByDescending(x => x.ValidoHasta).FirstOrDefault();
            if (UltimoCodigo==null)
            {
                var Puesto = Context.Puestos.Find(id);
                var PuestoCodigo = new PuestosCodigos();
                PuestoCodigo.Puesto = Puesto;
                return PartialView(PuestoCodigo);
            }
            else
            {
                var PuestoCodigo = await Context.PuestosCodigos.FindAsync(UltimoCodigo.Id);
                return PartialView(PuestoCodigo);
            }
        }

        [ValidarPermisos]
        [HttpGet]
        public async Task<IActionResult> _Afiche(int id)
        {
            var UltimoCodigo = Context.PuestosCodigos.Where(x => x.Puesto.Id == id).OrderByDescending(x => x.ValidoHasta).FirstOrDefault();
            if (UltimoCodigo == null)
            {
                var Puesto = Context.Puestos.Find(id);
                var PuestoCodigo = new PuestosCodigos();
                PuestoCodigo.Puesto = Puesto;
                return View(PuestoCodigo);
            }
            else
            {
                var PuestoCodigo = await Context.PuestosCodigos.FindAsync(UltimoCodigo.Id);
                return View(PuestoCodigo);
            }
        }

        [ValidarPermisos]
        [HttpPost]
        public async Task<IActionResult> _GrabarQR(int Id)
        {
            var Puesto = await Context.Puestos.FindAsync(Id);
            var PuestoCodigo = new PuestosCodigos();
            PuestoCodigo.Puesto = Puesto;
            PuestoCodigo.ValidoDesde = DateTime.Now;
            PuestoCodigo.ValidoHasta = DateTime.Now.AddMonths(1);
            PuestoCodigo.HashQR = common.Encrypt(Puesto.Id.ToString() + DateTime.Now.ToString(), "Personas20");
            var stream = new MemoryStream();
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(PuestoCodigo.HashQR, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);
            qrCodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
            PuestoCodigo.Imagen = stream.ToArray();
            Context.PuestosCodigos.Add(PuestoCodigo);
            Context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}