using GestionHotel.Negocio.Servicios.Interfaces;
using GestionHotel.UI.MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestionHotel.UI.MVC.Controllers
{
    public class TiposHabitacionesController : Controller
    {
        private readonly ITipoHabitacionService _tipoHabitacionService;

        public TiposHabitacionesController(ITipoHabitacionService tipoHabitacionService)
        {
            _tipoHabitacionService = tipoHabitacionService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var tiposHabitacionesDTO = await _tipoHabitacionService.ObtenerTodosAsync();
            var tiposHabitacionesViewModel = tiposHabitacionesDTO.Select(th=>new TipoHabitacionViewModel
            {
                Id = th.Id,
                Descripcion = th.Descripcion,
                Nombre = th.Nombre,
                Precio = th.Precio
            }).ToList();
            return View(tiposHabitacionesViewModel);
        }
    }
}
