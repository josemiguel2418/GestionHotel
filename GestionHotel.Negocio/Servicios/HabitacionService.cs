using GestionHotel.Datos.Repositorios;
using GestionHotel.Datos.Repositorios.Interfaces;
using GestionHotel.Entidades.Habitaciones;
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
        public async Task InsertarAsync(HabitacionCreacionDTO modeloCreacionDTO)
        {
            if(await _habitacionRepository.ExisteNumeroHabitacionAsync(modeloCreacionDTO.NumeroHabitacion))
            {
                throw new InvalidOperationException("Ya existe una habitación con ese número.");
            }
            // refactorizar y agregar validaciones
            var habitacion = new Habitacion 
            { 
                NumeroHabitacion = modeloCreacionDTO.NumeroHabitacion,
                EstadoHabitacionId = 1,
                PisoId = modeloCreacionDTO.PisoId,
                TipoHabitacionId = modeloCreacionDTO.TipoHabitacionId
            };
            await _habitacionRepository.InsertarAsync(habitacion);

        }
    }
}
