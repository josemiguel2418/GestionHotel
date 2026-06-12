using GestionHotel.Compartidos.Exceptions;
using GestionHotel.Datos.Repositorios.Interfaces;
using GestionHotel.Entidades.Habitaciones;
using GestionHotel.Negocio.Dtos;
using GestionHotel.Negocio.Servicios.Interfaces;

namespace GestionHotel.Negocio.Servicios
{
    public class PisoService : IPisoService
    {
        private readonly IPisoRepository _pisoRepository;

        public PisoService(IPisoRepository pisoRepository)
        {
            _pisoRepository = pisoRepository;
        }
        public async Task<List<PisoDTO>> ObtenerTodosAsync()
        {
            var pisos = await _pisoRepository.ObtenerTodosAsync();
            return pisos.Select(p => new PisoDTO{Id = p.Id,Numero=p.Numero}).ToList();
        }

        public async Task<PisoDTO> ObtenerPorIdAsync(int id)
        {
            var piso = await _pisoRepository.ObtenerPorIdAsync(id);
            if(piso is null)
            {
                throw new EntityNotFoundException($"No existe un piso con Id {id}");
            }
            return new PisoDTO { Id = piso.Id,Numero=piso.Numero};
        }

        public async Task InsertarAsync(PisoCreacionDTO pisoCreacionDTO)
        {

            var existePiso = await _pisoRepository.ExisteNumeroAsync(pisoCreacionDTO.Numero);
            if (existePiso)
            {
                throw new InvalidOperationException("Ya existe un piso con ese número.");
            }
            var piso = new Piso
            {
                Numero = pisoCreacionDTO.Numero
            };
            await _pisoRepository.InsertarAsync(piso);
        }
        public async Task EditarAsync(PisoEdicionDTO pisoEdicionDTO)
        {
            var existePiso = await _pisoRepository.ExisteNumeroAsync(pisoEdicionDTO.Numero);
            if (existePiso)
            {
                throw new InvalidOperationException("Ya existe un piso con ese número.");
            }

            var piso = new Piso
            {
                Id = pisoEdicionDTO.Id,
                Numero = pisoEdicionDTO.Numero
            };
            var resultado = await _pisoRepository.EditarAsync(piso);
            if (!resultado)
            {
                throw new EntityNotFoundException($"No se encontró el piso con Id {pisoEdicionDTO.Id} para editar.");
            }
        }
        public async Task EliminarAsync(int id)
        {
            var resultado = await _pisoRepository.EliminarAsync(id);
            if (!resultado)
            {
                throw new EntityNotFoundException($"No se encontró el piso con Id {id} para eliminar.");
            }

        }

        public async Task<List<OpcionDTO>> ObtenerOpcionesAsync()
        {
            var pisos = await _pisoRepository.ObtenerTodosAsync();

            return pisos.Select(p => new OpcionDTO
            {
                Id = p.Id,
                Nombre = $"Piso {p.Numero}"
            }).ToList();
        }

    }
}
