using GestionHotel.Datos.Repositorios.Interfaces;
using GestionHotel.Negocio.Servicios.Interfaces;

namespace GestionHotel.Negocio.Servicios
{
    public class ReservaService : IReservaService
    {
        private readonly IReservaRepository _reservaRepository;

        public ReservaService(IReservaRepository reservaRepository)
        {
            _reservaRepository = reservaRepository;
        }
    }
}
