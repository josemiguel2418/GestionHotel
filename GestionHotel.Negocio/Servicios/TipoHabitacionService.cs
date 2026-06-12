using GestionHotel.Compartidos.Exceptions;
using GestionHotel.Datos.Repositorios.Interfaces;
using GestionHotel.Entidades.Habitaciones;
using GestionHotel.Negocio.Dtos;
using GestionHotel.Negocio.Servicios.Interfaces;

namespace GestionHotel.Negocio.Servicios
{
    public class TipoHabitacionService : ITipoHabitacionService
    {
        private readonly ITipoHabitacionRepository _tipoHabitacionRepository;

        public TipoHabitacionService(ITipoHabitacionRepository tipoHabitacionRepository)
        {
            _tipoHabitacionRepository = tipoHabitacionRepository;
        }
        public async Task<List<TipoHabitacionDTO>> ObtenerTodosAsync()
        {
            var tiposHabitacionesBD = await _tipoHabitacionRepository.ObtenerTodosAsync();
            return tiposHabitacionesBD.Select(th => new TipoHabitacionDTO
            {
                Id = th.Id,
                Nombre = th.Nombre,
                Descripcion = th.Descripcion,
                Precio = th.Precio
            }).ToList();
        }
        public async Task<TipoHabitacionDTO> ObtenerPorIdAsync(int id)
        {
            var tipoHabitacionBD = await _tipoHabitacionRepository.ObtenerPorIdAsync(id);
            if (tipoHabitacionBD is null)
            {
                throw new EntityNotFoundException($"No existe un tipo de habitación con Id {id}");
            }
            return new TipoHabitacionDTO
            {
                Id = tipoHabitacionBD.Id,
                Nombre = tipoHabitacionBD.Nombre,
                Descripcion = tipoHabitacionBD.Descripcion,
                Precio = tipoHabitacionBD.Precio
            };
        }
        public async Task InsertarAsync(TipoHabitacionCreacionDTO modeloCreacionDTO)
        {
            var existeTipoHabitacion = await _tipoHabitacionRepository.ExisteNombreAsync(modeloCreacionDTO.Nombre);
            if (existeTipoHabitacion)
            {
                throw new InvalidOperationException("Ya existe un tipo de habitación con ese nombre.");
            }
            var tipoHabitacion = new TipoHabitacion
            {
                Nombre = modeloCreacionDTO.Nombre,
                Descripcion = modeloCreacionDTO.Descripcion,
                Precio = modeloCreacionDTO.Precio
            };
            await _tipoHabitacionRepository.InsertarAsync(tipoHabitacion);
        }
        public async Task EditarAsync(TipoHabitacionEdicionDTO modeloEdicionDTO)
        {
            var existeTipoHabitacion = await _tipoHabitacionRepository.ExisteNombreAsync(modeloEdicionDTO.Id,modeloEdicionDTO.Nombre);
            if (existeTipoHabitacion)
            {
                throw new InvalidOperationException("Ya existe un tipo de habitación con ese nombre.");
            }
            var tipoHabitacion = new TipoHabitacion 
            {
                Id = modeloEdicionDTO.Id,
                Nombre = modeloEdicionDTO.Nombre,
                Descripcion = modeloEdicionDTO.Descripcion,
                Precio = modeloEdicionDTO.Precio
            };
            var resultado = await _tipoHabitacionRepository.EditarAsync(tipoHabitacion);
            if (!resultado)
            {
                throw new EntityNotFoundException($"No se encontró el tipo de habitación con Id {modeloEdicionDTO.Id} para editar.");
            }
        }
        public async Task EliminarAsync(int id)
        {
            var resultado = await _tipoHabitacionRepository.EliminarAsync(id);
            if (!resultado)
            {
                throw new EntityNotFoundException($"No se encontró el tipo de habitación con Id {id} para eliminar.");
            }
        }
        public async Task<List<OpcionDTO>> ObtenerOpcionesAsync()
        {
            var tiposHabitacionesBD = await _tipoHabitacionRepository.ObtenerTodosAsync();

            return tiposHabitacionesBD.Select(t => new OpcionDTO
            {
                Id = t.Id,
                Nombre = t.Nombre
            }).ToList();
        }
    }
}
