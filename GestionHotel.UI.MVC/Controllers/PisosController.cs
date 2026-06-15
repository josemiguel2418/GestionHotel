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
    public class PisosController : Controller
    {
        private readonly IPisoService _pisoService;

        public PisosController(IPisoService pisoService)
        {
            _pisoService = pisoService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var pisosDTO = await _pisoService.ObtenerTodosAsync();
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
                await _pisoService.InsertarAsync(pisoDTO);
                return RedirectToAction("Index");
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
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            try
            {
                var pisoDTO = await _pisoService.ObtenerPorIdAsync(id);
                var modelo = new PisoEdicionViewModel { Id = pisoDTO.Id, Numero = pisoDTO.Numero };
                return View(modelo);
            }
            catch (EntityNotFoundException ex)
            {
                return RedirectToAction("RecursoNoEncontrado", "Error", new {Mensaje=ex.Message});
            }
            catch(Exception)
            {
                return RedirectToAction("ErrorGeneral", "Error");
            }
        }
        [HttpPost]
        public async Task<IActionResult> Editar(PisoEdicionViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }
            try
            {
                var pisoDTO = new PisoEdicionDTO { Id = modelo.Id, Numero = modelo.Numero };
                await _pisoService.EditarAsync(pisoDTO);
                return RedirectToAction("Index");
            }
            catch(InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(modelo.Numero), ex.Message);
                return View(modelo);
            }
            catch (EntityNotFoundException ex)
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
                var pisoDTO = await _pisoService.ObtenerPorIdAsync(id);
                var modelo = new PisoEliminacionViewModel { Id = pisoDTO.Id,Numero= pisoDTO.Numero };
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
        public async Task<IActionResult> BorrarPiso(int id)
        {
            try
            {
                await _pisoService.EliminarAsync(id);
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
    }
}
