using GestionHotel.Datos.DataContext;
using GestionHotel.Datos.Repositorios.Interfaces;
using GestionHotel.Entidades.Habitaciones;
using Microsoft.EntityFrameworkCore;

namespace GestionHotel.Datos.Repositorios
{
    public class TipoHabitacionRepository : ITipoHabitacionRepository
    {
        private readonly ApplicationDbContext _context;

        public TipoHabitacionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<TipoHabitacion>> ObtenerTodosAsync()
        {
            return await _context.TiposHabitaciones.ToListAsync();
        }

        public async Task<TipoHabitacion?> ObtenerPorIdAsync(int id)
        {
            return await _context.TiposHabitaciones.FirstOrDefaultAsync(th => th.Id == id);
        }
        public async Task InsertarAsync(TipoHabitacion tipoHabitacion)
        {
            _context.TiposHabitaciones.Add(tipoHabitacion);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> EditarAsync(TipoHabitacion tipoHabitacion)
        {
            var tipoHabitacionBD = await _context.TiposHabitaciones.FirstOrDefaultAsync(th => th.Id == tipoHabitacion.Id);
            if(tipoHabitacionBD is null)
            {
                return false;
            }
            tipoHabitacionBD.Nombre = tipoHabitacion.Nombre;
            tipoHabitacionBD.Descripcion = tipoHabitacion.Descripcion;
            tipoHabitacionBD.Precio = tipoHabitacion.Precio;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var tipoHabitacionBD = await _context.TiposHabitaciones.FirstOrDefaultAsync(th => th.Id == id);
            if (tipoHabitacionBD is null)
            {
                return false;
            }
            _context.TiposHabitaciones.Remove(tipoHabitacionBD);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExisteAsync(int id)
        {
            return await _context.TiposHabitaciones.AnyAsync(th => th.Id == id);
        }
        public async Task<bool> ExisteNombreAsync(string nombre)
        {
            return await _context.TiposHabitaciones.AnyAsync(th => th.Nombre == nombre);
        }

        public async Task<bool> ExisteNombreAsync(int id, string nombre)
        {
            return await _context.TiposHabitaciones
                .AnyAsync(th => th.Id != id && th.Nombre == nombre);
        }
    }
}
