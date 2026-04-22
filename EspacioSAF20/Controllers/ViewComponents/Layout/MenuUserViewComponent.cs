using Microsoft.AspNetCore.Mvc;
using DAL.Models;
using DAL.Services;
using EspacioSAF20;
using System.Linq;
using System;
using DAL.Data;

namespace Commons.Controllers.ViewComponents.Layout
{
    public class MenuUserViewComponent : ViewComponent
    {
        public MicPersonas20Context Context;

        public MenuUserViewComponent(MicPersonas20Context context)
        {
            Context = context;
        }

        public IViewComponentResult Invoke(string filter)
        {
            Personas persona = Context.Personas.FirstOrDefault(x=>x.DNI==Convert.ToInt32(User.Identity.Name));
            if (persona.Foto!=null)
            {
                @ViewBag.Foto = "data:image/jpeg;base64," + Convert.ToBase64String(persona.Foto);
            }
            else
            {
                @ViewBag.Foto = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTRxQ-XnyKmKP11SQacp2IutD8Njt89ze2EIIN9AAtrEP5g83jI";

            }
            @ViewBag.Grado = persona.Grado;
            @ViewBag.Apellido = persona.Apellido;
            @ViewBag.Nombres = persona.Nombres;
            @ViewBag.Tipo = persona.TipoPersonal;
            if (persona.Categoria != null)
            {
                @ViewBag.NombreCompleto = persona.Categoria.Abreviatura + " " + persona.Nombres + " " + persona.Apellido;
            }
            else
            {
                @ViewBag.NombreCompleto =  persona.Nombres + " " + persona.Apellido;
            }
            @ViewBag.EsAdministrador = persona.EsAdministrador;
            return View("LayoutMenuUser");
        }
    }
}