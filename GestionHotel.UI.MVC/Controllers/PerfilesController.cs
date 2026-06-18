using GestionHotel.Compartidos.Exceptions;
using GestionHotel.Datos.Users;
using GestionHotel.Negocio.Dtos;
using GestionHotel.Negocio.Servicios.Interfaces;
using GestionHotel.UI.MVC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GestionHotel.UI.MVC.Controllers
{
    public class PerfilesController : Controller
    {
        private readonly IUsuarioService _usuarioService;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public PerfilesController(IUsuarioService usuarioService,SignInManager<ApplicationUser> signInManager,UserManager<ApplicationUser> userManager)
        {
            _usuarioService = usuarioService;
            _signInManager = signInManager;
            _userManager = userManager;
        }
        public async Task<IActionResult> Index()
        {
            var usuarioAutenticadoId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var perfilDTO = await _usuarioService.ObtenerPorIdAsync(usuarioAutenticadoId);
            var modelo = new PerfilViewModel { Email = perfilDTO.Email, Rol = perfilDTO.Rol };
            return View(modelo);
        }

        [HttpGet]
        public async Task<IActionResult> Editar()
        {
            try
            {
                var usuarioAutenticadoId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var usuarioDTO = await _usuarioService.ObtenerPorIdAsync(usuarioAutenticadoId!);
                var modelo = new PerfilEdicionViewModel { Email = usuarioDTO.Email };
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
        public async Task<IActionResult> Editar(PerfilEdicionViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }
            try
            {
                var usuarioAutenticadoId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var usuarioDTO = new UsuarioEdicionDTO { Email = modelo.Email, Id = usuarioAutenticadoId };
                await _usuarioService.EditarAsync(usuarioDTO, usuarioAutenticadoId);
                return RedirectToAction("Index");
            }
            catch (EntityNotFoundException ex)
            {
                return RedirectToAction("RecursoNoEncontrado", "Error", new { Mensaje = ex.Message });
            }
            catch (ValidationException ex)
            {
                foreach (var error in ex.Errores)
                {
                    ModelState.AddModelError(string.Empty, error);
                }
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
        public IActionResult CambiarPassword()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CambiarPassword(CambiarPasswordViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }
            try
            {
                var usuarioAutenticadoId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var usuario = await _userManager.GetUserAsync(User);
                var cambiarPasswordDTO = new CambiarPasswordDTO { PasswordActual = modelo.PasswordActual, NuevoPassword = modelo.NuevoPassword };

                await _usuarioService.CambiarPassword(cambiarPasswordDTO, usuarioAutenticadoId);
                await _signInManager.RefreshSignInAsync(usuario!);
                return RedirectToAction("Index");
            }
            catch (EntityNotFoundException ex)
            {
                return RedirectToAction("RecursoNoEncontrado", "Error", new { Mensaje = ex.Message });
            }
            catch (ValidationException ex)
            {
                foreach (var error in ex.Errores)
                {
                    ModelState.AddModelError(string.Empty, error);
                }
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
