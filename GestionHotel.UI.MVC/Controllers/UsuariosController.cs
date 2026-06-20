using GestionHotel.Compartidos.Constants;
using GestionHotel.Compartidos.Exceptions;
using GestionHotel.Datos.Users;
using GestionHotel.Negocio.Dtos;
using GestionHotel.Negocio.Servicios.Interfaces;
using GestionHotel.UI.MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace GestionHotel.UI.MVC.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly IUsuarioService _usuarioService;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public UsuariosController(IUsuarioService usuarioService, SignInManager<ApplicationUser> signInManager)
        {
            _usuarioService = usuarioService;
            _signInManager = signInManager;
        }
        [HttpGet]
        [Authorize(Roles = Roles.Administrador)]
        public async Task<IActionResult> Index()
        {
            var usuarios = await _usuarioService.ObtenerTodosAsync();
            var usuariosViewModel = usuarios.Select(u => new UsuarioDetalleViewModel
            {
                Email = u.Email,
                Id = u.Id,
                Roles = u.Roles,
            }).ToList();
            return View(usuariosViewModel);
        }

        [HttpGet]
        [Authorize(Roles = Roles.Administrador)]
        public IActionResult Registro()
        {
            return View();
        }
        [HttpPost]
        [Authorize(Roles = Roles.Administrador)]
        public async Task<IActionResult> Registro(UsuarioCreacionViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }
            try
            {
                var usuarioDTO = new UsuarioCreacionDTO
                {
                    Email = modelo.Email,
                    Password = modelo.Password,
                    UserName = modelo.Email
                };
                var usuarioAutenticadoId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                await _usuarioService.Registrar(usuarioDTO, usuarioAutenticadoId!);
                return RedirectToAction("Index");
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
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }
            if (!await _usuarioService.PuedeIniciarSesion(modelo.Email))
            {
                ModelState.AddModelError(string.Empty, "Email o password incorrecto.");
                return View(modelo);
            }
            var resultado = await _signInManager.PasswordSignInAsync(modelo.Email,
                           modelo.Password, modelo.Recuerdame, lockoutOnFailure: false);
            if (resultado.Succeeded)
            {
                return RedirectToAction("Index", "Recepcion");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Email o password incorrecto.");
                return View(modelo);
            }
        }

        [HttpGet]
        [Authorize(Roles = Roles.Administrador)]
        public async Task<IActionResult> Editar(string id)
        {
            try
            {
                var usuarioDTO = await _usuarioService.ObtenerPorIdAsync(id);
                var modelo = new UsuarioEdicionViewModel { Email = usuarioDTO.Email, Id = usuarioDTO.Id };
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
        [Authorize(Roles = Roles.Administrador)]
        public async Task<IActionResult> Editar(UsuarioEdicionViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }
            try
            {
                var usuarioDTO = new UsuarioEdicionDTO { Email = modelo.Email, Id = modelo.Id };
                var usuarioAutenticadoId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                await _usuarioService.EditarAsync(usuarioDTO, usuarioAutenticadoId!);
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
        [Authorize(Roles = Roles.Administrador)]
        public async Task<IActionResult> Borrar(string id)
        {
            try
            {
                var usuarioDTO = await _usuarioService.ObtenerPorIdAsync(id);
                var modelo = new UsuarioEliminacionViewModel { Email = usuarioDTO.Email, Id = usuarioDTO.Id };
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
        [Authorize(Roles = Roles.Administrador)]
        public async Task<IActionResult> BorrarUsuario(string id)
        {
            try
            {
                var usuarioAutenticadoId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                await _usuarioService.BorrarAsync(id, usuarioAutenticadoId!);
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

        [HttpGet]
        [Authorize(Roles = Roles.Administrador)]
        public IActionResult ResetearPassword(string id)
        {
            var modelo = new ResetearPasswordViewModel { UsuarioId = id };
            return View(modelo);
        }

        [HttpPost]
        [Authorize(Roles = Roles.Administrador)]
        public async Task<IActionResult> ResetearPassword(ResetearPasswordViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }
            try
            {
                var usuarioAutenticadoId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var modeloDTO = new ResetearPasswordDTO { NuevoPassword = modelo.NuevoPassword, UsuarioId = modelo.UsuarioId, UsuarioModificacionId = usuarioAutenticadoId };
                await _usuarioService.ResetearPasswordDTO(modeloDTO);
                TempData["MensajeExito"] = "La contraseña fue actualizada correctamente";
                return RedirectToAction("Index");

            }
            catch (EntityNotFoundException ex)
            {
                return RedirectToAction(
                    "RecursoNoEncontrado",
                    "Error",
                    new { Mensaje = ex.Message });
            }
            catch (ValidationException ex)
            {
                foreach (var error in ex.Errores)
                {
                    ModelState.AddModelError(string.Empty, error);
                }

                return View(modelo);
            }

            catch(Exception)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Ha ocurrido un error inesperado.");
                return View(modelo);
            }
        }

        [HttpGet]
        [Authorize(Roles = Roles.Administrador)]
        public async Task<IActionResult> AsignarRol(string id)
        {
            try
            {
                var usuarioDTO = await _usuarioService.ObtenerPorIdAsync(id);
                var rolesDTO = await _usuarioService.ObtenerRolesAsync();
                var rolUsuarioId = await _usuarioService.ObtenerRolUsuarioIdAsync(id);
                var rolesViewModel = rolesDTO.Select(r=>new SelectListItem { Text=r.Nombre,Value=r.Id}).ToList();

                var modelo = new RolUsuarioViewModel { Email = usuarioDTO.Email, UsuarioId = usuarioDTO.Id,RolId=rolUsuarioId ?? ""};
                modelo.Roles = rolesViewModel;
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
        [Authorize(Roles = Roles.Administrador)]
        public async Task<IActionResult> AsignarRol(RolUsuarioViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                await CargarRolesAsync(modelo);
                return View(modelo);
            }

            try
            {
                var usuarioAsignacionId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var modeloDTO = new RolUsuarioAsignacionDTO { RolId = modelo.RolId, UsuarioAsignacionId = usuarioAsignacionId, UsuarioId = modelo.UsuarioId };
                await _usuarioService.CambiarRol(modeloDTO);
                return RedirectToAction("Index");
            }
            catch (ValidationException ex)
            {
                await CargarRolesAsync(modelo);
                foreach (var error in ex.Errores) 
                { 
                    ModelState.AddModelError(string.Empty, error); 
                }
                return View(modelo);
            }
            catch (EntityNotFoundException ex)
            {
                return RedirectToAction("RecursoNoEncontrado", "Error", new { Mensaje = ex.Message });
            }
            catch (Exception)
            {
                await CargarRolesAsync(modelo);
                ModelState.AddModelError(
                    string.Empty,
                    "Ha ocurrido un error inesperado.");
                return View(modelo);

            }
        }

        private async Task CargarRolesAsync(RolUsuarioViewModel modelo)
        {
            modelo.Roles = (await _usuarioService.ObtenerRolesAsync())
                .Select(r => new SelectListItem
                {
                    Text = r.Nombre,
                    Value = r.Id
                });
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Usuarios");
        }

    }
}
