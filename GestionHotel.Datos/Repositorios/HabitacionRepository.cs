using GestionHotel.Datos.DataContext;
using GestionHotel.Datos.Repositorios.Interfaces;
using GestionHotel.Entidades.Habitaciones;
using Microsoft.EntityFrameworkCore;

namespace GestionHotel.Datos.Repositorios
{
    public class HabitacionRepository : IHabitacionRepository
    {
        private readonly ApplicationDbContext _context;

        public HabitacionRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<Habitacion>> ObtenerTodosAsync()
        {
            return await _context.
                Habitaciones.
                Include(h=>h.Piso).
                Include(h=>h.EstadoHabitacion).
                Include(h=>h.TipoHabitacion).
                OrderBy(h=>h.NumeroHabitacion).
                ToListAsync();
        }
        public async Task<Habitacion?> ObtenerPorIdAsync(int id)
        {
            return await _context.Habitaciones.FirstOrDefaultAsync(h => h.Id == id);
        }
        public async Task InsertarAsync(Habitacion habitacion)
        {
            _context.Habitaciones.Add(habitacion);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> EditarAsync(Habitacion habitacion)
        {
            var habitacionBD = await _context.Habitaciones.FirstOrDefaultAsync(h=>h.Id == habitacion.Id);
            if(habitacionBD is null)
            {
                return false;
            }
            habitacionBD.TipoHabitacionId = habitacion.TipoHabitacionId;
            habitacionBD.NumeroHabitacion = habitacion.NumeroHabitacion;
            habitacionBD.PisoId = habitacion.PisoId;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var habitacionBD = await _context.Habitaciones.FirstOrDefaultAsync(h=>h.Id == id);
            if (habitacionBD is null)
            {
                return false;
            }
            _context.Habitaciones.Remove(habitacionBD);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> ExisteNumeroHabitacionAsync(int numeroHabitacion)
        {
            return await _context.Habitaciones.AnyAsync(h => h.NumeroHabitacion == numeroHabitacion);
        }
        public async Task<bool> ExisteNumeroHabitacionAsync(int id,int numeroHabitacion)
        {
            return await _context.Habitaciones.AnyAsync(h => h.Id != id && h.NumeroHabitacion == numeroHabitacion);
        }
    }
}
