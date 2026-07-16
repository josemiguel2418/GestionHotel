using GestionHotel.Negocio.Servicios.Interfaces;
using GestionHotel.UI.MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestionHotel.UI.MVC.Controllers
{
    public class RecepcionController : Controller
    {
        private readonly IHabitacionService _habitacionService;
        private readonly IReservaService _reservaService;

        public RecepcionController(IHabitacionService habitacionService, IReservaService reservaService)
        {
            _habitacionService = habitacionService;
            _reservaService = reservaService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var habitacionesBD = await _habitacionService.ObtenerTodosAsync();
            var idsHabitacionYReservas = await _reservaService.ObtenerIdsHabitacionYReservaAsync();
            var modelo = habitacionesBD.Select(h => new HabitacionDetalleViewModel
            {
                Id = h.Id,
                NumeroHabitacion = h.NumeroHabitacion,
                NumeroPiso = h.NumeroPiso,
                TipoHabitacion = h.TipoHabitacion,
                EstadoHabitacion = h.EstadoHabitacion,
                EstadoHabitacionId = h.EstadoHabitacionId,
                ReservaId = idsHabitacionYReservas.TryGetValue(h.Id, out int reservaId)
                            ? reservaId
                            : null
            }).ToList();


            return View(modelo);
        }

    }
}
