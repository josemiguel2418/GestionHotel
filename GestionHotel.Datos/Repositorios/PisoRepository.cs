using GestionHotel.Datos.DataContext;
using GestionHotel.Datos.Repositorios.Interfaces;
using GestionHotel.Entidades.Habitaciones;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GestionHotel.Datos.Repositorios
{
    public class PisoRepository : IPisoRepository
    {
        private readonly ApplicationDbContext _context;

        public PisoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Piso>> ObtenerTodosAsync()
        {
            return await _context.Pisos.OrderBy(p => p.Numero).ToListAsync();
        }

        public async Task<Piso?> ObtenerPorIdAsync(int id)
        {
            return await _context.Pisos.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task InsertarAsync(Piso piso)
        {
            _context.Pisos.Add(piso);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> EditarAsync(Piso piso)
        {
            var pisoExistente = await _context.Pisos.FirstOrDefaultAsync(p => p.Id == piso.Id);
            if (pisoExistente is null)
            {
                return false;
            }
            pisoExistente.Numero = piso.Numero;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> EliminarAsync(int id)
        {
            var piso = await _context.Pisos.FirstOrDefaultAsync(p => p.Id == id);
            if(piso is null)
            {
                return false;
            }
            _context.Pisos.Remove(piso);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExisteAsync(int id)
        {
            return await _context.Pisos.AnyAsync(p => p.Id == id);
        }
        public async Task<bool> ExisteNumeroAsync(int numero)
        {
            return await _context.Pisos.AnyAsync(p => p.Numero == numero);
        }
    }
}
