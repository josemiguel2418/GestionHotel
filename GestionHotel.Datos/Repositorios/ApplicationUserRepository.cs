using GestionHotel.Datos.DataContext;
using GestionHotel.Datos.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GestionHotel.Datos.Repositorios
{
    public class ApplicationUserRepository : IApplicationUserRepository
    {
        private readonly ApplicationDbContext _context;

        public ApplicationUserRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<bool> DesactivarUsuarioAsync(string id,string usuarioDesactivacionId)
        {
            var usuarioDB = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
            if(usuarioDB is null)
            {
                return false;
            }
            usuarioDB.Activo = false;
            usuarioDB.FechaDesactivacion = DateTime.UtcNow;
            usuarioDB.UsuarioDesactivacionId = usuarioDesactivacionId;
            await _context.SaveChangesAsync();
            return true;

        }
    }
}
