using GestionHotel.Compartidos.Constants;
using GestionHotel.Compartidos.Exceptions;
using GestionHotel.Datos.DataContext;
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
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IApplicationUserRepository _applicationUserRepository;
        private readonly ApplicationDbContext _context;

        public UsuarioService(UserManager<ApplicationUser> userManager, IApplicationUserRepository applicationUserRepository, RoleManager<IdentityRole> roleManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _applicationUserRepository = applicationUserRepository;
            _context = context;
        }

        public async Task<List<UsuarioDetalleDTO>> ObtenerTodosAsync()
        {
            var usuarios = await _userManager.Users.Where(u => u.Activo).ToListAsync();
            var listaUsuariosDTO = new List<UsuarioDetalleDTO>();
            foreach (var usuario in usuarios)
            {
                var roles = await _userManager.GetRolesAsync(usuario);
                listaUsuariosDTO.Add(new UsuarioDetalleDTO { Id = usuario.Id, Email = usuario.Email!, Roles = roles.ToList() });
            }
            return listaUsuariosDTO;
        }
        public async Task<UsuarioDTO> ObtenerPorIdAsync(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario is null)
            {
                throw new EntityNotFoundException($"No se encontró el usuario con Id {id} para eliminar.");

            }
            var rol = (await _userManager.GetRolesAsync(usuario)).FirstOrDefault() ?? "";

            return new UsuarioDTO { Email = usuario.Email!, Id = usuario.Id, Rol = rol };
        }

        public async Task Registrar(UsuarioCreacionDTO modeloCreacionDTO, string usuarioCreacionId)
        {
            var usuario = new ApplicationUser { Email = modeloCreacionDTO.Email, UserName = modeloCreacionDTO.UserName, Activo = true, FechaCreacion = DateTime.UtcNow, DebeCambiarPassword = true, UsuarioCreacionId = usuarioCreacionId };
            var resultado = await _userManager.CreateAsync(usuario, modeloCreacionDTO.Password);
            if (!resultado.Succeeded)
            {
                var errores = resultado.Errors.Select(e => e.Description);
                throw new ValidationException(errores);
            }
        }

        public async Task EditarAsync(UsuarioEdicionDTO modeloEdicionDTO, string usuarioEdicionId)
        {
            var usuarioDB = await _userManager.FindByIdAsync(modeloEdicionDTO.Id);
            if (usuarioDB is null)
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
        public async Task BorrarAsync(string id, string usuarioDesactivacionId)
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

        public async Task<List<RolDTO>> ObtenerRolesAsync()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            var listaRolesDTO = roles.Select(r => new RolDTO { Id = r.Id, Nombre = r.Name! }).ToList();
            return listaRolesDTO;
        }

        public async Task<string?> ObtenerRolUsuarioIdAsync(string usuarioId)
        {
            var usuarioDB = await _userManager.FindByIdAsync(usuarioId);
            if (usuarioDB is null)
            {
                throw new EntityNotFoundException($"No se encontró el usuario con Id {usuarioId}.");
            }
            var nombreRolUsuario = (await _userManager.GetRolesAsync(usuarioDB)).FirstOrDefault();
            if (nombreRolUsuario is null)
            {
                return null;
            }

            var rolDB = (await _roleManager.FindByNameAsync(nombreRolUsuario));
            return rolDB!.Id;

        }

        public async Task CambiarPassword(CambiarPasswordDTO cambiarPasswordDTO, string usuarioId)
        {
            var usuarioDB = await _userManager.FindByIdAsync(usuarioId);
            if (usuarioDB is null)
            {
                throw new EntityNotFoundException($"No se encontró el usuario con Id {usuarioId}.");
            }
            var resultado = await _userManager.ChangePasswordAsync(usuarioDB, cambiarPasswordDTO.PasswordActual, cambiarPasswordDTO.NuevoPassword);
            if (!resultado.Succeeded)
            {
                var errores = resultado.Errors.Select(e => e.Description);
                throw new ValidationException(errores);
            }
        }

        public async Task ResetearPasswordDTO(ResetearPasswordDTO resetearPasswordDTO)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {


                var usuarioDB = await _userManager.FindByIdAsync(resetearPasswordDTO.UsuarioId);

                if (usuarioDB is null)
                {
                    throw new EntityNotFoundException(
                        $"No se encontró el usuario con Id {resetearPasswordDTO.UsuarioId}.");
                }
                var token = await _userManager.GeneratePasswordResetTokenAsync(usuarioDB);
                var resultado = await _userManager.ResetPasswordAsync(usuarioDB, token, resetearPasswordDTO.NuevoPassword);
                if (!resultado.Succeeded)
                {
                    var errores = resultado.Errors
                        .Select(x => x.Description);

                    throw new ValidationException(errores);
                }
                usuarioDB.UsuarioModificacionId = resetearPasswordDTO.UsuarioModificacionId;
                usuarioDB.FechaModificacion = DateTime.UtcNow;
                
                var resultadoActualizacion = await _userManager.UpdateAsync(usuarioDB);

                if (!resultadoActualizacion.Succeeded)
                {
                    throw new ValidationException(
                        resultadoActualizacion.Errors.Select(x => x.Description));
                }
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task CambiarRol(RolUsuarioAsignacionDTO modelo)
        {

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {

                var usuarioDB = await _userManager.FindByIdAsync(modelo.UsuarioId);
                if (usuarioDB is null)
                {
                    throw new EntityNotFoundException($"No se encontró el usuario con Id {modelo.UsuarioId}.");
                }

                var rolDB = await _roleManager.FindByIdAsync(modelo.RolId);
                if (rolDB is null)
                {
                    throw new EntityNotFoundException($"No se encontró el rol con Id {modelo.RolId}.");

                }

                var rolUsuario = (await _userManager.GetRolesAsync(usuarioDB)).FirstOrDefault();

                if (rolUsuario == rolDB.Name)
                {
                    throw new ValidationException(new[] { $"El usuario {usuarioDB.Email} ya posee el rol {rolDB.Name}." });
                }

                if (rolUsuario == Roles.Administrador)
                {
                    var administradores =
                        await _userManager.GetUsersInRoleAsync(Roles.Administrador);

                    if (administradores.Count == 1)
                    {
                        throw new ValidationException(new[] { "El sistema debe tener al menos un administrador." });
                    }
                }

                if (rolUsuario is not null)
                {
                    var resultadoEliminar = await _userManager.RemoveFromRoleAsync(usuarioDB, rolUsuario);

                    if (!resultadoEliminar.Succeeded)
                    {
                        throw new ValidationException(resultadoEliminar.Errors.Select(e => e.Description));
                    }

                }
                var resultadoAgregar = await _userManager.AddToRoleAsync(usuarioDB, rolDB.Name!);
                if (!resultadoAgregar.Succeeded)
                {
                    throw new ValidationException(resultadoAgregar.Errors.Select(e => e.Description));
                }

                usuarioDB.UsuarioModificacionId = modelo.UsuarioAsignacionId;
                usuarioDB.FechaModificacion = DateTime.UtcNow;

                var resultadoActualizar =
                    await _userManager.UpdateAsync(usuarioDB);

                if (!resultadoActualizar.Succeeded)
                {
                    throw new ValidationException(resultadoActualizar.Errors.Select(e => e.Description));
                }
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

        }
    }
}
