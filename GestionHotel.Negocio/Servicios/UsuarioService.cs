using GestionHotel.Compartidos.Exceptions;
using GestionHotel.Datos.Repositorios.Interfaces;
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
        private readonly IApplicationUserRepository _applicationUserRepository;

        public UsuarioService(UserManager<ApplicationUser> userManager,IApplicationUserRepository applicationUserRepository)
        {
            _userManager = userManager;
            _applicationUserRepository = applicationUserRepository;
        }

        public async Task<List<UsuarioDetalleDTO>> ObtenerTodosAsync()
        {
            var usuarios = await _userManager.Users.Where(u=>u.Activo).ToListAsync();
            var listaUsuariosDTO = new List<UsuarioDetalleDTO>();
            foreach (var usuario in usuarios)
            {
                var roles = await _userManager.GetRolesAsync(usuario);
                listaUsuariosDTO.Add(new UsuarioDetalleDTO { Id = usuario.Id,Email = usuario.Email!,Roles = roles.ToList()});
            }
            return listaUsuariosDTO;
        }
        public async Task<UsuarioDTO> ObtenerPorIdAsync(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);
            if(usuario is null)
            {
                throw new EntityNotFoundException($"No se encontró el usuario con Id {id} para eliminar.");

            }
            return new UsuarioDTO { Email = usuario.Email!, Id = usuario.Id };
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

        public async Task EditarAsync(UsuarioEdicionDTO modeloEdicionDTO,string usuarioEdicionId)
        {
            var usuarioDB = await _userManager.FindByIdAsync(modeloEdicionDTO.Id);
            if(usuarioDB is null)
            {
                throw new EntityNotFoundException($"No se encontró el usuario con Id {modeloEdicionDTO.Id} para eliminar.");
            }
            usuarioDB.Email = modeloEdicionDTO.Email;
            usuarioDB.NormalizedEmail = _userManager.NormalizeEmail(modeloEdicionDTO.Email);
            usuarioDB.UserName = modeloEdicionDTO.Email;
            usuarioDB.NormalizedUserName = _userManager.NormalizeName(modeloEdicionDTO.Email);
            usuarioDB.UsuarioModificacionId = usuarioEdicionId;
            usuarioDB.FechaModificacion = DateTime.UtcNow;

            var resultado = await _userManager.UpdateAsync(usuarioDB);

            if (!resultado.Succeeded)
            {
                var errores = resultado.Errors.Select(e => e.Description);
                throw new ValidationException(errores);
            }

        }
        public async Task BorrarAsync(string id,string usuarioDesactivacionId)
        {
            var resultado = await _applicationUserRepository.DesactivarUsuarioAsync(id, usuarioDesactivacionId);
            if (!resultado)
            {
                throw new EntityNotFoundException($"No se encontró el usuario con Id {id} para eliminar.");
            }
        }
        public async Task<bool> PuedeIniciarSesion(string email)
        {
            var usuarioDB = await _userManager.FindByEmailAsync(email);
            return usuarioDB is not null && usuarioDB.Activo;
        }
    }
}
