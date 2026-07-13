using GestionHotel.Datos.DataContext;
using GestionHotel.Datos.Repositorios.Interfaces;
using GestionHotel.Entidades.Clientes;
using Microsoft.EntityFrameworkCore;

namespace GestionHotel.Datos.Repositorios
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly ApplicationDbContext _context;

        public ClienteRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<Cliente>> ObtenerTodosAsync()
        {
            return await _context.Clientes.Where(c=>c.FechaDesactivacion == null).OrderBy(c=>c.Nombre).ToListAsync();
        }
        public async Task<Cliente?> ObtenerPorIdAsync(int id)
        {
            return await _context.Clientes.FirstOrDefaultAsync(c => c.Id == id);
        }
        public async Task<Cliente?> ObtenerPorIdentificacionAsync(string identificacion)
        {
            return await _context.Clientes.FirstOrDefaultAsync(c => c.Identificacion == identificacion);
        }
        public async Task InsertarAsync(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> EditarAsync(Cliente cliente)
        {
            var clienteBD = await _context.Clientes.FirstOrDefaultAsync(c => c.Id == cliente.Id);
            if(clienteBD is null)
            {
                return false;
            }
            clienteBD.Nombre = cliente.Nombre;
            clienteBD.Apellido = cliente.Apellido;
            clienteBD.Identificacion = cliente.Identificacion;
            clienteBD.FechaModificacion = cliente.FechaModificacion;
            clienteBD.UsuarioModificacionId = cliente.UsuarioModificacionId;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> EliminarAsync(int id,string usuarioDesactivacionId,DateTime fechaDesactivacion)
        {
            var clienteBD = await _context.Clientes.FirstOrDefaultAsync(c => c.Id == id);
            if (clienteBD is null)
            {
                return false;
            }
            clienteBD.UsuarioDesactivacionId = usuarioDesactivacionId;
            clienteBD.FechaDesactivacion = fechaDesactivacion;
            clienteBD.Activo = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistePorIdentificacionAsync(string identificacion)
        {
            return await _context.Clientes
                .AnyAsync(c => c.Identificacion == identificacion);
        }

        public async Task<bool> ExistePorIdentificacionAsync(
            int id,
            string identificacion)
        {
            return await _context.Clientes
                .AnyAsync(c =>
                    c.Id != id &&
                    c.Identificacion == identificacion);
        }
    }
}
