using GestionHotel.Compartidos.Exceptions;
using GestionHotel.Negocio.Dtos;
using GestionHotel.Negocio.Servicios.Interfaces;
using GestionHotel.UI.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GestionHotel.UI.MVC.Controllers
{
    public class ClientesController : Controller
    {
        private readonly IClienteService _clienteService;

        public ClientesController(IClienteService clienteService)
        {
            _clienteService= clienteService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var clientesDTO = await _clienteService.ObtenerTodosAsync();
            var modelo = clientesDTO.Select(c => new ClienteDetalleViewModel
            {
                Id = c.Id,
                NombreCompleto = $"{c.Nombre} {c.Apellido}"
            }).ToList();
            return View(modelo);
        }

        [HttpGet]
        public async Task<ActionResult<ClienteDTO>> ObtenerPorIdentificacion(string identificacion)
        {

            if (string.IsNullOrWhiteSpace(identificacion))
            {
                return BadRequest("El campo Identificación es requerido.");
            }

            try
            {
                var clienteDTO = await _clienteService.ObtenerPorIdentificacionAsync(identificacion);
                return Ok(clienteDTO);
            }catch(EntityNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Ha ocurrido un error interno.");
            }

        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Crear(ClienteCreacionViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }
            try
            {
                var usuarioAutenticadoId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var clienteDTO = new ClienteCreacionDTO 
                { 
                    Nombre = modelo.Nombre,
                    Apellido = modelo.Apellido,
                    Identificacion = modelo.Identificacion 
                };
                await _clienteService.InsertarAsync(clienteDTO,usuarioAutenticadoId);
                return RedirectToAction("Index");

            }catch(InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(modelo.Identificacion), ex.Message);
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
                var clienteDTO = await _clienteService.ObtenerPorIdAsync(id);
                var modelo = new ClienteEdicionViewModel
                {
                    Id = id,
                    Nombre = clienteDTO.Nombre,
                    Apellido = clienteDTO.Apellido,
                    Identificacion = clienteDTO.Identificacion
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
        public async Task<IActionResult> Editar(ClienteEdicionViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }
            try
            {
                var usuarioAutenticadoId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var clienteDTO = new ClienteEdicionDTO
                {
                    Id = modelo.Id,
                    Nombre = modelo.Nombre,
                    Apellido = modelo.Apellido,
                    Identificacion = modelo.Identificacion
                };
                await _clienteService.EditarAsync(clienteDTO,usuarioAutenticadoId);
                return RedirectToAction("Index");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(modelo.Identificacion), ex.Message);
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
                var clienteDTO = await _clienteService.ObtenerPorIdAsync(id);
                var modelo = new ClienteEliminacionViewModel
                {
                    Id = clienteDTO.Id,
                    NombreCompleto =$"{clienteDTO.Nombre} {clienteDTO.Apellido}",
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
        public async Task<IActionResult> BorrarCliente(int id)
        {
            try
            {
                var usuarioAutenticadoId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                await _clienteService.EliminarAsync(id,usuarioAutenticadoId);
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
