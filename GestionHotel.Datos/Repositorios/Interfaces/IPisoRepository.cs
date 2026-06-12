using GestionHotel.Entidades.Habitaciones;

namespace GestionHotel.Datos.Repositorios.Interfaces
{
    public interface IPisoRepository
    {
        Task<List<Piso>> ObtenerTodosAsync();
        Task<Piso?> ObtenerPorIdAsync(int id);
        Task InsertarAsync(Piso piso);
        Task<bool> EditarAsync(Piso piso);
        Task<bool> EliminarAsync(int id);
        Task<bool> ExisteAsync(int id);
        Task<bool> ExisteNumeroAsync(int numero);
    }
}
