using GestionHotel.Negocio.Servicios.Interfaces;
using GestionHotel.UI.MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestionHotel.UI.MVC.Controllers
{
    public class PisosController : Controller
    {
        private readonly IPisoService pisoService;

        public PisosController(IPisoService pisoService)
        {
            this.pisoService = pisoService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var pisosDTO = await pisoService.ObtenerTodosAsync();
            var pisosViewModel = pisosDTO.Select(p => new PisoViewModel { Id = p.Id, Numero = p.Numero }).ToList();
            return View(pisosViewModel);
        }
    }
}
