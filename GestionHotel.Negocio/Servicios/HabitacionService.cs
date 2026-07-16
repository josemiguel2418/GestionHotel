using GestionHotel.Datos.Repositorios;
using GestionHotel.Datos.Repositorios.Interfaces;
using GestionHotel.Entidades.Habitaciones;
using GestionHotel.Negocio.Dtos;
using GestionHotel.Negocio.Servicios.Interfaces;
using GestionHotel.Compartidos.Exceptions;
using GestionHotel.Compartidos.Enums;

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
        public async Task<List<HabitacionDetalleDTO>> ObtenerTodosAsync()
        {
            var habitacionBD = await _habitacionRepository.ObtenerTodosAsync();
            return habitacionBD.Select(h => new HabitacionDetalleDTO
            {
                Id = h.Id,
                NumeroHabitacion = h.NumeroHabitacion,
                NumeroPiso = h.Piso.Numero,
                TipoHabitacion = h.TipoHabitacion.Nombre,
                EstadoHabitacion = h.EstadoHabitacion.Nombre,
                EstadoHabitacionId = h.EstadoHabitacionId,
            }).ToList();
        }
        
        public async Task<HabitacionDTO> ObtenerPorIdAsync(int id)
        {
            var habitacionBD = await _habitacionRepository.ObtenerPorIdAsync(id);
            if(habitacionBD is null)
            {
                throw new EntityNotFoundException($"No existe una habitación con Id {id}");
            }
            return new HabitacionDTO
            {
                Id = habitacionBD.Id,
                NumeroHabitacion = habitacionBD.NumeroHabitacion,
                PisoId = habitacionBD.PisoId,
                TipoHabitacionId = habitacionBD.TipoHabitacionId
            };
        }

        public async Task<HabitacionReservaDTO> ObtenerDetallePorId(int id)
        {
            var habitacionBD = await _habitacionRepository.ObtenerDetallePorId(id);
            if (habitacionBD is null)
            {
                throw new EntityNotFoundException($"No existe una habitación con Id {id}");
            }
            return new HabitacionReservaDTO
            {
                NumeroHabitacion = habitacionBD.NumeroHabitacion,
                Descripcion = habitacionBD.TipoHabitacion.Descripcion,
                TipoHabitacion = habitacionBD.TipoHabitacion.Nombre,
                Precio = habitacionBD.TipoHabitacion.Precio,
                Piso = habitacionBD.Piso.Numero
            };
        }
        
        public async Task InsertarAsync(HabitacionCreacionDTO modeloCreacionDTO)
        {
            if(await _habitacionRepository.ExisteNumeroHabitacionAsync(modeloCreacionDTO.NumeroHabitacion))
            {
                throw new InvalidOperationException("Ya existe una habitación con ese número.");
            }
            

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
                EstadoHabitacionId = (int)EstadoHabitacionEnum.Disponible,
                PisoId = modeloCreacionDTO.PisoId,
                TipoHabitacionId = modeloCreacionDTO.TipoHabitacionId
            };
            await _habitacionRepository.InsertarAsync(habitacion);

        }
        public async Task EditarAsync(HabitacionEdicionDTO modeloEdicionDTO)
        {
            var existeHabitacion = await _habitacionRepository.ExisteNumeroHabitacionAsync(modeloEdicionDTO.Id, modeloEdicionDTO.NumeroHabitacion);
            if (existeHabitacion)
            {
                throw new InvalidOperationException("Ya existe una habitación con ese número.");
            }
            if (!await _pisoRepository.ExisteAsync(modeloEdicionDTO.PisoId))
            {
                throw new EntityNotFoundException(nameof(modeloEdicionDTO.PisoId), "El piso seleccionado no existe");
            }

            if (!await _tipoHabitacionRepository.ExisteAsync(modeloEdicionDTO.TipoHabitacionId))
            {
                throw new EntityNotFoundException(nameof(modeloEdicionDTO.TipoHabitacionId), "El tipo de habitación seleccionado no existe");
            }
            var habitacion = new Habitacion
            {
                Id = modeloEdicionDTO.Id,
                NumeroHabitacion = modeloEdicionDTO.NumeroHabitacion,
                PisoId = modeloEdicionDTO.PisoId,
                TipoHabitacionId = modeloEdicionDTO.TipoHabitacionId
            };
            var resultado = await _habitacionRepository.EditarAsync(habitacion);
            if (!resultado)
            {
                throw new EntityNotFoundException($"No se encontró la habitación con Id {modeloEdicionDTO.Id} para editar.");
            }
        }
        public async Task EliminarAsync(int id)
        {
            var resultado = await _habitacionRepository.EliminarAsync(id);
            if (!resultado)
            {
                throw new EntityNotFoundException($"No se encontró la habitación con Id {id} para eliminar.");
            }
        }
        public async Task CambiarEstadoHabitacionAsync(int habitacionId, int estadoHabitacionId)
        {
            if(!await _habitacionRepository.ExisteHabitacionPorIdAsync(habitacionId))
            {
                throw new EntityNotFoundException($"No se encontró la habitación con Id {habitacionId}.");
            }
            await _habitacionRepository.CambiarEstadoHabitacionAsync(habitacionId,estadoHabitacionId);
        }
    }
}
