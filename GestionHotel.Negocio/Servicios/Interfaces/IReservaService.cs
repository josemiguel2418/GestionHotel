using GestionHotel.Negocio.Dtos;

namespace GestionHotel.Negocio.Servicios.Interfaces
{
    public interface IReservaService
    {
        Task CrearAsync(ReservaCreacionDTO modeloCreacionDTO, string usuarioCreacionId);
        Task<List<ReservaDetalleDTO>> ObtenerAsync();
        Task<ReservaDTO> ObtenerPorIdAsync(int id);
        Task EditarAsync(ReservaEdicionDTO modeloEdicionDTO, string usuarioEdicionId);
    }
}
