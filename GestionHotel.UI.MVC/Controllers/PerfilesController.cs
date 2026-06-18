using GestionHotel.Negocio.Servicios.Interfaces;
using GestionHotel.UI.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GestionHotel.UI.MVC.Controllers
{
    public class PerfilesController : Controller
    {
        private readonly IUsuarioService _usuarioService;

        public PerfilesController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }
        public async Task<IActionResult> Index()
        {
            var usuarioAutenticadoId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var perfilDTO = await _usuarioService.ObtenerPorIdAsync(usuarioAutenticadoId);
            var modelo = new PerfilViewModel { Email = perfilDTO.Email, Rol = perfilDTO.Rol };
            return View(modelo);
        }
    }
}
