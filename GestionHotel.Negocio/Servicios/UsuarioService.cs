using GestionHotel.Compartidos.Exceptions;
using GestionHotel.Datos.Users;
using GestionHotel.Negocio.Dtos;
using GestionHotel.Negocio.Servicios.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace GestionHotel.Negocio.Servicios
{
    public class UsuarioService : IUsuarioService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UsuarioService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public async Task Registrar(UsuarioCreacionDTO modeloCreacionDTO,string usuarioCreacionId)
        {
            var usuario = new ApplicationUser { Email = modeloCreacionDTO.Email, UserName = modeloCreacionDTO.UserName, Activo = true, FechaCreacion = DateTime.UtcNow, DebeCambiarPassword = true, UsuarioCreacionId = usuarioCreacionId };
            var resultado = await _userManager.CreateAsync(usuario, modeloCreacionDTO.Password);
            if (!resultado.Succeeded)
            {
                var errores = resultado.Errors.Select(e => e.Description);
                throw new ValidationException(errores);
            }
        }
    }
}
