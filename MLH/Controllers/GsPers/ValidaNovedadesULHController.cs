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

namespace MicPersonas20.Controllers
{
    public class ValidaNovedadesULHController : BaseController
    {
        ApiMicPersonas20 api = new ApiMicPersonas20();
        public ValidaNovedadesULHController(MicPersonas20Context context, SignInManager<User> signInManager) : base(context, signInManager)
        {
        }
        [ValidarPermisos]
        public ActionResult Index()
        {
            ViewBag.Liquidaciones = Context.LiquidacionesMensuales.Where(x => x.Tipo.Principal == true).OrderByDescending(x => x.Periodo).Select(g => new SelectListItem() { Text = g.Nombre, Value = g.Id.ToString() });
            ViewBag.Unidades = Context.Unidades.Where(x=>x.Codigo!=null).OrderBy(x => x.Codigo).Select(g => new SelectListItem() { Text = g.Codigo+" - "+g.Nombre, Value = g.Id.ToString() });
            ViewBag.Estados = new List<SelectListItem> { new SelectListItem() { Text = "Pendientes", Value = "1" }, new SelectListItem() { Text = "Autorizadas", Value = "2" }, new SelectListItem() { Text = "Rechazadas", Value = "3" }, new SelectListItem() { Text = "Todas", Value = "4" } };
            return View();
        }
        [ValidarPermisos]
        public IActionResult ValidaNovedadesULHDataTable(int LiquidacionId,int UnidadId,int EstadoId)
        {
            var persona = _common.TraePersona();
            var novedades = Context.PersonasEventos.Where(x => x.Autorizable==true && (x.Liquidacion.Id == LiquidacionId || LiquidacionId == 0) && x.ConceptoNuevo!=null && (x.Persona.Unidad.Id == UnidadId || UnidadId==0) && (EstadoId==4 || (EstadoId==1 && x.Aprobado==null && x.Rechazado==null) || (EstadoId==2 && x.Aprobado!=null) || (EstadoId==3 && x.Rechazado!=null))).OrderByDescending(x => x.FechaHora).Select(x=> new NovedadesPersonasDTO { Unidad = x.Persona.Unidad.Codigo + " - " + x.Persona.Unidad.Abreviatura, Id =x.Id,Apellido=x.Persona.Apellido+", "+x.Persona.Nombres,Concepto=x.ConceptoNuevo.Conceptos.Codigo.ToString()+x.ConceptoNuevo.Conceptos.SubCodigo+" - "+x.ConceptoNuevo.Conceptos.Nombre,Desde=Convert.ToDateTime(x.ConceptoNuevo.Desde).ToString("dd/MM/yyy"), Hasta = Convert.ToDateTime(x.ConceptoNuevo.Hasta).ToString("dd/MM/yyy"),DNI=x.Persona.DNI.ToString(),Liquidacion=x.Liquidacion.Nombre,Valor=x.ConceptoNuevo.Valor,Estado=(x.Aprobado==null && x.Rechazado==null)?"Pendiente":x.Aprobado!=null?"Autorizado":"Rechazado: "+x.MotivoRechazo,EstadoId = (x.Aprobado == null && x.Rechazado == null) ? 1 : x.Aprobado != null ? 2 : 3,ConDocumentacion=x.DocumentoRespaldatorio==null?false:true });
            return DataTable(novedades);
        }

        [ValidarPermisos]
        public IActionResult Autorizar(int Id)
        {
            var persona = _common.TraePersona();
            var evento = Context.PersonasEventos.Find(Id);
            evento.Aprobado = DateTime.Now;
            evento.UsuarioAprobador = persona;
            Context.PersonasEventos.Update(evento);
            var novedad = Context.PersonasConceptos.Find(evento.ConceptoNuevo.Id);
            novedad.Autorizado = DateTime.Now;
            novedad.UsuarioAutorizador = persona;
            Context.PersonasConceptos.Update(novedad);
            Context.SaveChanges();
            return RedirectToAction("index");
        }
        [ValidarPermisos]
        public IActionResult Rechaza(int Id)
        {
            var novedad = Context.PersonasConceptos.Find(Id);
            var concepto = Context.PersonasConceptos.Find(Id);
            return PartialView(concepto);
        }
        [ValidarPermisos]
        [HttpPost]
        public IActionResult Rechaza(PersonasEventos concepto)
        {
            var persona = _common.TraePersona();
            var evento = Context.PersonasEventos.Find(concepto.Id);
            evento.UsuarioAprobador = persona;
            evento.Rechazado = DateTime.Now;
            evento.MotivoRechazo = concepto.MotivoRechazo;
            Context.PersonasEventos.Update(evento);
            var conceptoactualiza = Context.PersonasConceptos.Find(evento.ConceptoNuevo.Id);
            conceptoactualiza.UsuarioAutorizador= persona;
            conceptoactualiza.Rechazado=DateTime.Now;
            conceptoactualiza.ObservacionesRechazo = concepto.MotivoRechazo;
            Context.PersonasConceptos.Update(conceptoactualiza);
            Context.SaveChanges();
            return RedirectToAction("index");
        }


        [ValidarPermisos]
        public ActionResult BajaDocumento(int Id)
        {
            @ViewBag.documentacion = "data:application/pdf;base64," + Convert.ToBase64String(Context.PersonasEventos.Find(Id).ConceptoNuevo.DocumentacionRespaldatoria);
            return PartialView();
        }
    }
}