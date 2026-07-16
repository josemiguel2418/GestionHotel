using GestionHotel.Compartidos.Constants;
using GestionHotel.Compartidos.Enums;
using GestionHotel.Compartidos.Exceptions;
using GestionHotel.Negocio.Dtos;
using GestionHotel.Negocio.Servicios.Interfaces;
using GestionHotel.UI.MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestionHotel.UI.MVC.Controllers
{
    [Authorize(Roles = Roles.Administrador)]
    public class HabitacionesController : Controller
    {
        private readonly IHabitacionService _habitacionService;
        private readonly ITipoHabitacionService _tipoHabitacionService;
        private readonly IPisoService _pisoService;

        public HabitacionesController(IHabitacionService habitacionService,ITipoHabitacionService tipoHabitacionService,IPisoService pisoService)
        {
            _habitacionService = habitacionService;
            _tipoHabitacionService = tipoHabitacionService;
            _pisoService = pisoService;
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
        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            var modelo = new HabitacionCreacionViewModel();
            await CargarOpcionesAsync(modelo);
            return View(modelo);
        }
        [HttpPost]
        public async Task<IActionResult> Crear(HabitacionCreacionViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                await CargarOpcionesAsync(modelo);
                return View(modelo);
            }
            try
            {
                var habitacionDTO = new HabitacionCreacionDTO
                {
                    NumeroHabitacion = modelo.NumeroHabitacion,
                    PisoId = modelo.PisoId,
                    TipoHabitacionId = modelo.TipoHabitacionId
                };
                await _habitacionService.InsertarAsync(habitacionDTO);
                return RedirectToAction("Index");
            }
            catch (InvalidOperationException ex)
            {
                await CargarOpcionesAsync(modelo);

                ModelState.AddModelError(nameof(modelo.NumeroHabitacion), ex.Message);
                return View(modelo);
            }
            catch(EntityNotFoundException ex)
            {
                await CargarOpcionesAsync(modelo);
                ModelState.AddModelError(ex.NombrePropiedad!, ex.Message);
                return View(modelo);
            }
            catch (Exception)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Ha ocurrido un error inesperado.");

                await CargarOpcionesAsync(modelo);

                return View(modelo);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            try
            {
                var habitacionDTO = await _habitacionService.ObtenerPorIdAsync(id);
                var modelo = new HabitacionEdicionViewModel
                {
                    Id = habitacionDTO.Id,
                    NumeroHabitacion = habitacionDTO.NumeroHabitacion,
                    PisoId = habitacionDTO.PisoId,
                    TipoHabitacionId = habitacionDTO.TipoHabitacionId,

                };

                await CargarOpcionesAsync(modelo);
                return View(modelo);
            }
            catch (EntityNotFoundException ex)
            {
                return RedirectToAction("RecursoNoEncontrado", "Error", new { Mensaje = ex.Message });
            }
            catch (Exception)
            {
                return RedirectToAction("ErrorGeneral", "Error");
            }
        }
        [HttpPost]
        public async Task<IActionResult> Editar(HabitacionEdicionViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                await CargarOpcionesAsync(modelo);
                return View(modelo);
            }
            try
            {
                var habitacionDTO = new HabitacionEdicionDTO
                {
                    Id = modelo.Id,
                    PisoId = modelo.PisoId,
                    TipoHabitacionId = modelo.TipoHabitacionId,
                    NumeroHabitacion = modelo.NumeroHabitacion
                };
                await _habitacionService.EditarAsync(habitacionDTO);
                return RedirectToAction("Index");
            }
            catch (InvalidOperationException ex)
            {
                await CargarOpcionesAsync(modelo);
                ModelState.AddModelError(nameof(modelo.NumeroHabitacion), ex.Message);
                return View(modelo);
            }
            catch (EntityNotFoundException ex)
            {
                return RedirectToAction("RecursoNoEncontrado", "Error", new { Mensaje = ex.Message });
            }
            catch (Exception)
            {
                await CargarOpcionesAsync(modelo);
                ModelState.AddModelError(
                   string.Empty,
                   "Ha ocurrido un error inesperado.");

                return View(modelo);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Borrar(int id)
        {
            try
            {
                var habitacionDTO = await _habitacionService.ObtenerPorIdAsync(id);
                var modelo = new HabitacionEliminacionViewModel
                {
                    Id = habitacionDTO.Id,
                    NumeroHabitacion = habitacionDTO.NumeroHabitacion
                };
                return View(modelo);
            }
            catch (EntityNotFoundException ex)
            {
                return RedirectToAction("RecursoNoEncontrado", "Error", new { Mensaje = ex.Message });
            }
            catch (Exception)
            {
                return RedirectToAction("ErrorGeneral", "Error");
            }
        }
        [HttpPost]
        public async Task<IActionResult> BorrarHabitacion(int id)
        {
            try
            {
                await _habitacionService.EliminarAsync(id);
                return RedirectToAction("Index");
            }
            catch (EntityNotFoundException ex)
            {
                return RedirectToAction("RecursoNoEncontrado", "Error", new { Mensaje = ex.Message });

            }
            catch (Exception)
            {
                return RedirectToAction("ErrorGeneral", "Error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> MarcarDisponible(int id)
        {
            try
            {
                await _habitacionService.CambiarEstadoHabitacionAsync(id, (int)EstadoHabitacionEnum.Disponible);
                return Ok("Acción realizada correctamente");
            }
            catch (EntityNotFoundException ex)
            {
                return NotFound(ex.Message);

            }
            catch (Exception)
            {
                return StatusCode(500, "Ha ocurrido un error inesperado.");
            }
        }
        private async Task CargarOpcionesAsync(ISeleccionHabitacionViewModel modelo)
        {
            var pisos = await _pisoService.ObtenerOpcionesAsync();
            var tiposHabitaciones = await _tipoHabitacionService.ObtenerOpcionesAsync();

            modelo.Pisos = pisos.Select(p => new SelectListItem { Text = p.Nombre, Value = p.Id.ToString() });
            modelo.TiposHabitaciones = tiposHabitaciones.Select(th => new SelectListItem { Text = th.Nombre, Value = th.Id.ToString() });
        }
    }
}
