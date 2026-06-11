using GestionHotel.Negocio.Servicios.Interfaces;
using GestionHotel.UI.MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestionHotel.UI.MVC.Controllers
{
    public class HabitacionesController : Controller
    {
        private readonly IHabitacionService _habitacionService;

        public HabitacionesController(IHabitacionService habitacionService)
        {
            _habitacionService = habitacionService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var habitacionesDTO = await _habitacionService.ObtenerTodosAsync();
            var habitacionesViewModel = habitacionesDTO.Select(h => new HabitacionViewModel
            {
                Id = h.Id,
                NumeroHabitacion = h.NumeroHabitacion,
                TipoHabitacion = h.TipoHabitacion,
                NumeroPiso = h.NumeroPiso
            }).ToList();
            
            return View(habitacionesViewModel);
        }
    }
}
