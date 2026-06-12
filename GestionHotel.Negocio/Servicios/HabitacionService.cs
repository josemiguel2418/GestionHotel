using GestionHotel.Datos.Repositorios;
using GestionHotel.Datos.Repositorios.Interfaces;
using GestionHotel.Entidades.Habitaciones;
using GestionHotel.Negocio.Dtos;
using GestionHotel.Negocio.Servicios.Interfaces;
using GestionHotel.Compartidos.Exceptions;

namespace GestionHotel.Negocio.Servicios
{
    public class HabitacionService : IHabitacionService
    {
        private readonly IHabitacionRepository _habitacionRepository;
        private readonly IPisoRepository _pisoRepository;
        private readonly ITipoHabitacionRepository _tipoHabitacionRepository;

        public HabitacionService(IHabitacionRepository habitacionRepository,IPisoRepository pisoRepository,ITipoHabitacionRepository tipoHabitacionRepository)
        {
            _habitacionRepository = habitacionRepository;
            _pisoRepository = pisoRepository;
            _tipoHabitacionRepository = tipoHabitacionRepository;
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
            // refactorizar

            if (!await _pisoRepository.ExisteAsync(modeloCreacionDTO.PisoId))
            {
                throw new EntityNotFoundException(nameof(modeloCreacionDTO.PisoId), "El piso seleccionado no existe");
            }

            if (!await _tipoHabitacionRepository.ExisteAsync(modeloCreacionDTO.TipoHabitacionId))
            {
                throw new EntityNotFoundException(nameof(modeloCreacionDTO.TipoHabitacionId), "El tipo de habitación seleccionado no existe");
            }

            var habitacion = new Habitacion 
            { 
                NumeroHabitacion = modeloCreacionDTO.NumeroHabitacion,
                EstadoHabitacionId = 1,//disponible
                PisoId = modeloCreacionDTO.PisoId,
                TipoHabitacionId = modeloCreacionDTO.TipoHabitacionId
            };
            await _habitacionRepository.InsertarAsync(habitacion);

        }
    }
}
