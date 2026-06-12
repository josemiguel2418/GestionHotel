using GestionHotel.Entidades.Habitaciones;

namespace GestionHotel.Datos.Repositorios.Interfaces
{
    public interface ITipoHabitacionRepository
    {
        Task<List<TipoHabitacion>> ObtenerTodosAsync();
        Task<TipoHabitacion?> ObtenerPorIdAsync(int id);
        Task InsertarAsync(TipoHabitacion tipoHabitacion);
        Task<bool> EditarAsync(TipoHabitacion tipoHabitacion);
        Task<bool> EliminarAsync(int id);
        Task<bool> ExisteAsync(int id);
        Task<bool> ExisteNombreAsync(string nombre);
        Task<bool> ExisteNombreAsync(int id, string nombre);
    }
}
