using GestionHotel.Compartidos.Enums;
using GestionHotel.Datos.DataContext;
using GestionHotel.Datos.Repositorios.Interfaces;
using GestionHotel.Entidades.Clientes;
using GestionHotel.Entidades.Reservas;
using Microsoft.EntityFrameworkCore;

namespace GestionHotel.Datos.Repositorios
{
    public class ReservaRepository : IReservaRepository
    {
        private readonly ApplicationDbContext _context;

        public ReservaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Reserva>> ObtenerAsync()
        {
            return await _context.
                Reservas.
                Include(r => r.Habitacion).
                Include(r => r.Cliente).
                OrderBy(r => r.FechaSalida).
                Where(r => r.EstadoReservaId == (int)EstadoReservaEnum.EnCurso).
                ToListAsync();

        }

        public async Task<Reserva?> ObtenerPorIdAsync(int id)
        {
            return await _context.
                Reservas.
                Where(r => r.Id == id).
                Include(r => r.Cliente).
                Include(r => r.Habitacion).
                Include(r => r.Habitacion!.TipoHabitacion).
                Include(r => r.Habitacion!.Piso).
                FirstOrDefaultAsync();

        }
        public async Task<DateTime> ObtenerFechaEntradaAsync(int id)
        {
            return await _context.
                Reservas.
                Where(r=>r.Id==id).
                Select(r=>r.FechaEntrada)
                .FirstOrDefaultAsync();
        }

        public async Task<Decimal> ObtenerPrecioHabitacionAsync(int id)
        {
            return await _context.
                Reservas.
                Where(r => r.Id == id).
                Select(r => r.Habitacion!.TipoHabitacion.Precio)
                .FirstOrDefaultAsync();
                
        }
        public async Task<Dictionary<int, int>> ObtenerIdsHabitacionYReservaAsync()
        {
            return await _context.Reservas
                .Where(r => r.EstadoReservaId == (int)EstadoReservaEnum.EnCurso)
                .ToDictionaryAsync(
                    r => r.HabitacionId,
                    r => r.Id
                );
        }
        public async Task InsertarAsync(Reserva reserva)
        {
            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> EditarAsync(Reserva reserva)
        {
            var reservaDB = await _context.Reservas.FirstOrDefaultAsync(r => r.Id == reserva.Id);
            if (reservaDB is null)
            {
                return false;
            }
            reservaDB.FechaSalida = reserva.FechaSalida;
            reservaDB.UsuarioModificacionId = reserva.UsuarioModificacionId;
            reservaDB.FechaModificacion = reserva.FechaModificacion;
            reservaDB.Precio = reserva.Precio;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> RegistrarSalidaAsync(Reserva reserva)
        {
            var reservaDB = await _context.Reservas.Include(r=>r.Habitacion).FirstOrDefaultAsync(r => r.Id == reserva.Id);
            if(reservaDB is null)
            {
                return false;
            }
            reservaDB.EstadoReservaId = reserva.EstadoReservaId;
            reservaDB.UsuarioModificacionId = reserva.UsuarioModificacionId;
            reservaDB.FechaModificacion =reserva.FechaModificacion;
            reservaDB.Habitacion!.EstadoHabitacionId = (int)EstadoHabitacionEnum.Limpieza;
            await _context.SaveChangesAsync();
            return true;
        }
        
    }
}
