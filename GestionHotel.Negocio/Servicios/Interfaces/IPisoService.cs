using GestionHotel.Negocio.Dtos;

namespace GestionHotel.Negocio.Servicios.Interfaces
{
    public interface IPisoService
    {
        Task<List<PisoDTO>> ObtenerTodosAsync();
        Task<PisoDTO> ObtenerPorIdAsync(int id);
        Task InsertarAsync(PisoCreacionDTO pisoCreacionDTO);
        Task EditarAsync(PisoEdicionDTO pisoEdicionDTO);
        Task EliminarAsync(int id);
        Task<List<OpcionDTO>> ObtenerOpcionesAsync();
    }
}
