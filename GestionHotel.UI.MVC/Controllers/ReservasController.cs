using GestionHotel.Compartidos.Exceptions;
using GestionHotel.Negocio.Dtos;
using GestionHotel.Negocio.Servicios.Interfaces;
using GestionHotel.UI.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GestionHotel.UI.MVC.Controllers
{
    public class ReservasController : Controller
    {
        private readonly IReservaService _reservaService;
        private readonly IHabitacionService _habitacionService;
        public ReservasController(IReservaService reservaService, IHabitacionService habitacionService)
        {
            _reservaService = reservaService;
            _habitacionService = habitacionService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var reservasDetalleDTO = await _reservaService.ObtenerAsync();
            var modelo = reservasDetalleDTO.Select(r => new ReservasDetalleViewModel
            {
                Identificacion = r.Identificacion,
                NombreCompleto = r.NombreCompleto,
                FechaEntrada = r.FechaEntrada,
                FechaSalida = r.FechaSalida,
                NumeroHabitacion = r.NumeroHabitacion,
                ReservaId = r.ReservaId,
            }).ToList();
            return View(modelo);
        }
        public async Task<IActionResult> Crear(int habitacionId)
        {
            var habitacion = await _habitacionService.ObtenerDetallePorId(habitacionId);
            var modelo = new ReservaCreacionViewModel
            {
                HabitacionId = habitacionId,
                NumeroHabitacion = habitacion.NumeroHabitacion,
                TipoHabitacion = habitacion.TipoHabitacion,
                DescripcionHabitacion = habitacion.Descripcion,
                Piso = habitacion.Piso,
                PrecioReserva = habitacion.Precio
            };
            return View(modelo);
        }
        [HttpPost]
        public async Task<IActionResult> Crear(ReservaCreacionViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }
            try
            {
                var usuarioAutenticadoId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var reservaDTO = new ReservaCreacionDTO
                {
                    HabitacionId = modelo.HabitacionId,
                    NombreCliente = modelo.NombreCliente,
                    ApellidoCliente = modelo.ApellidoCliente,
                    IdentificacionCliente = modelo.IdentificacionCliente,
                    FechaEntrada = modelo.FechaEntrada,
                    FechaSalida = modelo.FechaSalida
                };
                await _reservaService.CrearAsync(reservaDTO, usuarioAutenticadoId);
                return RedirectToAction("Index", "Recepcion");
            }
            catch (EntityNotFoundException ex)
            {
                return RedirectToAction("RecursoNoEncontrado", "Error", new { Mensaje = ex.Message });
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(modelo);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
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
                var reservaDTO = await _reservaService.ObtenerPorIdAsync(id);
                var modelo = new ReservaEdicionViewModel
                {
                    NombreCliente = reservaDTO.NombreCliente,
                    ApellidoCliente = reservaDTO.ApellidoCliente,
                    IdentificacionCliente = reservaDTO.IdentificacionCliente,
                    NumeroHabitacion = reservaDTO.NumeroHabitacion,
                    DescripcionHabitacion = reservaDTO.DescripcionHabitacion,
                    NumeroPiso = reservaDTO.NumeroPiso,
                    TipoHabitacion = reservaDTO.TipoHabitacion,
                    FechaEntrada = reservaDTO.FechaEntrada,
                    FechaSalida = reservaDTO.FechaSalida,
                    PrecioReserva = reservaDTO.PrecioReserva,
                    ReservaId = reservaDTO.ReservaId,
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
        public async Task<IActionResult> Editar(ReservaEdicionViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }
            try
            {
                var usuarioAutenticadoId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var reservaDTO = new ReservaEdicionDTO { Id = modelo.ReservaId, FechaSalida = modelo.FechaSalida };
                await _reservaService.EditarAsync(reservaDTO, usuarioAutenticadoId);
                return RedirectToAction("Index");
            }
            catch (EntityNotFoundException ex)
            {
                return RedirectToAction("RecursoNoEncontrado", "Error", new { Mensaje = ex.Message });
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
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
        public async Task<IActionResult> RegistrarSalida(int id, string urlRetorno)
        {
            try
            {
                var reservaDTO = await _reservaService.ObtenerPorIdAsync(id);
                var modelo = new ReservaRegistroSalidaViewModel
                {
                    NombreCliente = reservaDTO.NombreCliente,
                    ApellidoCliente = reservaDTO.ApellidoCliente,
                    IdentificacionCliente = reservaDTO.IdentificacionCliente,
                    NumeroHabitacion = reservaDTO.NumeroHabitacion,
                    DescripcionHabitacion = reservaDTO.DescripcionHabitacion,
                    NumeroPiso = reservaDTO.NumeroPiso,
                    TipoHabitacion = reservaDTO.TipoHabitacion,
                    FechaEntrada = reservaDTO.FechaEntrada,
                    FechaSalida = reservaDTO.FechaSalida,
                    PrecioReserva = reservaDTO.PrecioReserva,
                    ReservaId = reservaDTO.ReservaId,
                    UrlRetorno = urlRetorno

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
        public async Task<IActionResult> RegistrarSalida(ReservaRegistroSalidaViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }
            try
            {
                var usuarioAutenticadoId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var reservaDTO = new ReservaRegistroSalidaDTO { Id = modelo.ReservaId };
                await _reservaService.RegistrarSalida(reservaDTO, usuarioAutenticadoId);
                if (!string.IsNullOrWhiteSpace(modelo.UrlRetorno) && Url.IsLocalUrl(modelo.UrlRetorno))
                {
                    return Redirect(modelo.UrlRetorno);
                }
                return RedirectToAction("Index");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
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
    }
}
