using GestionHotel.Negocio.Servicios;
using GestionHotel.Negocio.Servicios.Interfaces;
using GestionHotel.UI.MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestionHotel.UI.MVC.Controllers
{
    public class ClientesController : Controller
    {
        private readonly IClienteService _clienteService;

        public ClientesController(IClienteService clienteService)
        {
            _clienteService= clienteService;
        }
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
    }
}
