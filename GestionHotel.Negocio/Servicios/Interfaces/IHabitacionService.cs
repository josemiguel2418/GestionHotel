using GestionHotel.Negocio.Dtos;

namespace GestionHotel.Negocio.Servicios.Interfaces
{
    public interface IHabitacionService
    {
        Task<List<HabitacionDetalleDTO>> ObtenerTodosAsync();
        Task<HabitacionDTO> ObtenerPorIdAsync(int id);
        Task<HabitacionReservaDTO> ObtenerDetallePorId(int id);
        Task InsertarAsync(HabitacionCreacionDTO modeloCreacionDTO);
        Task EditarAsync(HabitacionEdicionDTO modeloEdicionDTO);
        Task EliminarAsync(int id);
        Task CambiarEstadoHabitacionAsync(int habitacionId, int estadoHabitacionId);
    }
}
