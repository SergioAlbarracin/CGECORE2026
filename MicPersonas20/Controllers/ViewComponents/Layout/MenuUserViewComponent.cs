using Microsoft.AspNetCore.Mvc;
using DAL.Models;
using MicPersonas20.Services;
using MicPersonas20;
using System.Linq;
using System;
using DAL.Data;

namespace Commons.Controllers.ViewComponents.Layout
{
    public class MenuUserViewComponent : ViewComponent
    {
        public MicPersonas20Context Context;
        PersonasService servicio = new PersonasService();

        public MenuUserViewComponent(MicPersonas20Context context)
        {
            Context = context;
        }

        public IViewComponentResult Invoke(string filter)
        {
            Personas persona = Context.Personas.Find(common.TraeUsuario(User.Identity.Name,Context).Id);
            if (persona.Foto!=null)
            {
                @ViewBag.Foto = "data:image/jpeg;base64," + Convert.ToBase64String(persona.Foto);
            }
            else
            {
                @ViewBag.Foto = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTRxQ-XnyKmKP11SQacp2IutD8Njt89ze2EIIN9AAtrEP5g83jI";

            }
            string categoria = "";
            if (persona.Categoria !=  null)
            {
                categoria = persona.Categoria.Nombre;
            }
            @ViewBag.Grado = categoria;
            @ViewBag.Apellido = persona.Apellido;
            @ViewBag.Nombres = persona.Nombres;
            @ViewBag.Tipo = persona.TipoPersonal;
            @ViewBag.NombreCompleto =categoria + " " + persona.Nombres + " " + persona.Apellido;
            @ViewBag.EsAdministrador = persona.EsAdministrador;
            return View("LayoutMenuUser");
        }
    }
}