using GestionHotel.Negocio.Dtos;

namespace GestionHotel.Negocio.Servicios.Interfaces
{
    public interface IHabitacionService
    {
        Task<List<HabitacionDTO>> ObtenerTodosAsync();
        Task InsertarAsync(HabitacionCreacionDTO modeloCreacionDTO);
        Task<HabitacionEdicionDTO> ObtenerPorIdParaEdicionAsync(int id);
        Task EditarAsync(HabitacionEdicionDTO modeloEdicionDTO);
    }
}
