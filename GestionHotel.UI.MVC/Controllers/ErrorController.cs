using GestionHotel.UI.MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestionHotel.UI.MVC.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult RecursoNoEncontrado(string? mensaje)
        {
            var modelo = new RecursoNoEncontradoViewModel
            {
                Mensaje = mensaje
            };
            return View(modelo);
        }
        public IActionResult AccesoDenegado()
        {
            return View();
        }
        public IActionResult ErrorGeneral()
        {
            return View();
        }
    }
}
