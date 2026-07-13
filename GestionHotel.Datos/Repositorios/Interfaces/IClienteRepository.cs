using GestionHotel.Entidades.Clientes;

namespace GestionHotel.Datos.Repositorios.Interfaces
{
    public interface IClienteRepository
    {
        Task<List<Cliente>> ObtenerTodosAsync();
        Task<Cliente?> ObtenerPorIdAsync(int id);
        Task<Cliente?> ObtenerPorIdentificacionAsync(string identificacion);
        Task InsertarAsync(Cliente cliente);
        Task<bool> EditarAsync(Cliente cliente);
        Task<bool> EliminarAsync(int id, string usuarioDesactivacionId, DateTime fechaDesactivacion);
        Task<bool> ExistePorIdentificacionAsync(string identificacion);
        Task<bool> ExistePorIdentificacionAsync(int id, string identificacion);

    }
}
