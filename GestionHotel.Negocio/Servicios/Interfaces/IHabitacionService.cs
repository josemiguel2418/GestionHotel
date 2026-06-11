using GestionHotel.Negocio.Dtos;

namespace GestionHotel.Negocio.Servicios.Interfaces
{
    public interface IHabitacionService
    {
        Task<List<HabitacionDTO>> ObtenerTodosAsync();
        Task InsertarAsync(HabitacionCreacionDTO modeloCreacionDTO);
    }
}
