using GestionHotel.Entidades.Reservas;

namespace GestionHotel.Datos.Repositorios.Interfaces
{
    public interface IReservaRepository
    {
        Task InsertarAsync(Reserva reserva);
        Task<List<Reserva>> ObtenerAsync();
    }
}
