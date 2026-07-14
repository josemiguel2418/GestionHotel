using GestionHotel.Entidades.Reservas;

namespace GestionHotel.Datos.Repositorios.Interfaces
{
    public interface IReservaRepository
    {
        Task InsertarAsync(Reserva reserva);
        Task<List<Reserva>> ObtenerAsync();
        Task<Reserva?> ObtenerPorIdAsync(int id);
        Task<bool> EditarAsync(Reserva reserva);
        Task<DateTime> ObtenerFechaEntradaAsync(int id);
        Task<Decimal> ObtenerPrecioHabitacionAsync(int id);

    }
}
