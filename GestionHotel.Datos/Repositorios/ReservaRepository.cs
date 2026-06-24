using GestionHotel.Datos.DataContext;
using GestionHotel.Datos.Repositorios.Interfaces;

namespace GestionHotel.Datos.Repositorios
{
    public class ReservaRepository : IReservaRepository
    {
        private readonly ApplicationDbContext _context;

        public ReservaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

    }
}
