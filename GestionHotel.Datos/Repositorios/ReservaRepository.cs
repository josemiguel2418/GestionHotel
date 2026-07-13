using GestionHotel.Compartidos.Enums;
using GestionHotel.Datos.DataContext;
using GestionHotel.Datos.Repositorios.Interfaces;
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
                OrderBy(r=>r.FechaSalida).
                Where(r=>r.EstadoReservaId == (int)EstadoReservaEnum.EnCurso).
                ToListAsync();
                
        }

        public async Task InsertarAsync(Reserva reserva)
        {
            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();
        }

    }
}
