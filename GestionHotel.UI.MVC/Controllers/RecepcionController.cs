using GestionHotel.Negocio.Servicios.Interfaces;
using GestionHotel.UI.MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionHotel.UI.MVC.Controllers
{
    [Authorize]
    public class RecepcionController : Controller
    {
        private readonly IHabitacionService _habitacionService;

        public RecepcionController(IHabitacionService habitacionService)
        {
            _habitacionService = habitacionService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var habitacionesBD = await _habitacionService.ObtenerTodosAsync();
            var modelo = habitacionesBD.Select(h => new HabitacionDetalleViewModel
            {
                Id = h.Id,
                NumeroHabitacion = h.NumeroHabitacion,
                NumeroPiso = h.NumeroPiso,
                TipoHabitacion = h.TipoHabitacion,
                EstadoHabitacion = h.EstadoHabitacion,
                EstadoHabitacionId = h.EstadoHabitacionId
            }).ToList();
            return View(modelo);
        }
        
    }
}
