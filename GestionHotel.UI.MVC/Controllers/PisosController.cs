using GestionHotel.Negocio.Dtos;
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

        [HttpGet]
        public IActionResult Crear() 
        { 
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Crear(PisoCreacionViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }
            try
            {
                var pisoDTO = new PisoCreacionDTO { Numero = modelo.Numero };
                await pisoService.InsertarAsync(pisoDTO);
                return RedirectToAction("Index");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                ModelState.AddModelError(nameof(modelo.Numero), ex.Message);
                return View(modelo);

            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(modelo.Numero), ex.Message);
                return View(modelo);
            }
            catch (Exception)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Ha ocurrido un error inesperado.");

                return View(modelo);
            }
        }
    }
}
