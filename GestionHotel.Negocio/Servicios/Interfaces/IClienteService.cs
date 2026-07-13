using GestionHotel.Negocio.Dtos;

namespace GestionHotel.Negocio.Servicios.Interfaces
{
    public interface IClienteService
    {
        Task<List<ClienteDetalleDTO>> ObtenerTodosAsync();
        Task<ClienteDTO> ObtenerPorIdAsync(int id);
        Task<ClienteDTO> ObtenerPorIdentificacionAsync(string identificacion);
        Task InsertarAsync(ClienteCreacionDTO modeloCreacionDTO, string usuarioCreacionId);
        Task EditarAsync(ClienteEdicionDTO modeloEdicionDTO, string usuarioEdicionId);
        Task EliminarAsync(int id, string usuarioDesactivacionId);
    }
}
