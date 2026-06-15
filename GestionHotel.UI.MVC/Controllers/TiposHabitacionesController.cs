using GestionHotel.Compartidos.Constants;
using GestionHotel.Compartidos.Exceptions;
using GestionHotel.Negocio.Dtos;
using GestionHotel.Negocio.Servicios.Interfaces;
using GestionHotel.UI.MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionHotel.UI.MVC.Controllers
{
    [Authorize(Roles = Roles.Administrador)]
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
            var tiposHabitacionesViewModel = tiposHabitacionesDTO.Select(th => new TipoHabitacionViewModel
            {
                Id = th.Id,
                Descripcion = th.Descripcion,
                Nombre = th.Nombre,
                Precio = th.Precio
            }).ToList();
            return View(tiposHabitacionesViewModel);
        }
        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Crear(TipoHabitacionCreacionViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }
            try
            {
                var tipoHabitacionDTO = new TipoHabitacionCreacionDTO
                {
                    Nombre = modelo.Nombre,
                    Descripcion = modelo.Descripcion,
                    Precio = modelo.Precio
                };
                await _tipoHabitacionService.InsertarAsync(tipoHabitacionDTO);
                return RedirectToAction("Index");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(modelo.Nombre), ex.Message);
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
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            try
            {
                var tipoHabitacionDTO = await _tipoHabitacionService.ObtenerPorIdAsync(id);
                var modelo = new TipoHabitacionEdicionViewModel
                { 
                    Id = tipoHabitacionDTO.Id, 
                    Nombre = tipoHabitacionDTO.Nombre,
                    Descripcion = tipoHabitacionDTO.Descripcion,
                    Precio = tipoHabitacionDTO.Precio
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
        public async Task<IActionResult> Editar(TipoHabitacionEdicionViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }
            try
            {
                var tipoHabitacionDTO = new TipoHabitacionEdicionDTO
                {
                    Id = modelo.Id,
                    Nombre = modelo.Nombre,
                    Descripcion = modelo.Descripcion,
                    Precio = modelo.Precio
                };
                await _tipoHabitacionService.EditarAsync(tipoHabitacionDTO);
                return RedirectToAction("Index");
            }catch(InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(modelo.Nombre), ex.Message);
                return View(modelo);
            }catch(EntityNotFoundException ex)
            {
                return RedirectToAction("RecursoNoEncontrado", "Error", new { Mensaje = ex.Message });
            }
            catch (Exception)
            {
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
                var tipoHabitacionDTO = await _tipoHabitacionService.ObtenerPorIdAsync(id);
                var modelo = new TipoHabitacionEliminacionViewModel 
                {
                    Id =  tipoHabitacionDTO.Id,
                    Nombre = tipoHabitacionDTO.Nombre 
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
        public async Task<IActionResult> BorrarTipoHabitacion(int id)
        {
            try
            {
                await _tipoHabitacionService.EliminarAsync(id);
                return RedirectToAction("Index");
            }
            catch(EntityNotFoundException ex)
            {
                return RedirectToAction("RecursoNoEncontrado", "Error", new { Mensaje = ex.Message });

            }
            catch (Exception)
            {
                return RedirectToAction("ErrorGeneral", "Error");
            }
        }
    }
}
