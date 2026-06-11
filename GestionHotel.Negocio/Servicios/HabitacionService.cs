using GestionHotel.Datos.Repositorios.Interfaces;
using GestionHotel.Negocio.Dtos;
using GestionHotel.Negocio.Servicios.Interfaces;

namespace GestionHotel.Negocio.Servicios
{
    public class HabitacionService : IHabitacionService
    {
        private readonly IHabitacionRepository _habitacionRepository;

        public HabitacionService(IHabitacionRepository habitacionRepository)
        {
            _habitacionRepository = habitacionRepository;
        }
        public async Task<List<HabitacionDTO>> ObtenerTodosAsync()
        {
            var habitacionBD = await _habitacionRepository.ObtenerTodosAsync();
            return habitacionBD.Select(h => new HabitacionDTO
            {
                Id = h.Id,
                NumeroHabitacion = h.NumeroHabitacion,
                NumeroPiso = h.Piso.Numero,
                TipoHabitacion = h.TipoHabitacion.Nombre
            }).ToList();
        }
    }
}
