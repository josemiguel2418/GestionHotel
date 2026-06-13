using GestionHotel.Compartidos.Exceptions;
using GestionHotel.Datos.Users;
using GestionHotel.Negocio.Dtos;
using GestionHotel.Negocio.Servicios.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GestionHotel.Negocio.Servicios
{
    public class UsuarioService : IUsuarioService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UsuarioService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<List<UsuarioDetalleDTO>> ObtenerTodosAsync()
        {
            var usuarios = await _userManager.Users.ToListAsync();
            var listaUsuariosDTO = new List<UsuarioDetalleDTO>();
            foreach (var usuario in usuarios)
            {
                var roles = await _userManager.GetRolesAsync(usuario);
                listaUsuariosDTO.Add(new UsuarioDetalleDTO { Id = usuario.Id,Email = usuario.Email!,Roles = roles.ToList()});
            }
            return listaUsuariosDTO;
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
