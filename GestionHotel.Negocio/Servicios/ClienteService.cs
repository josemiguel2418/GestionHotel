using GestionHotel.Compartidos.Exceptions;
using GestionHotel.Datos.Repositorios.Interfaces;
using GestionHotel.Entidades.Clientes;
using GestionHotel.Negocio.Dtos;
using GestionHotel.Negocio.Servicios.Interfaces;

namespace GestionHotel.Negocio.Servicios
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _clienteRepository;

        public ClienteService(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }
        public async Task<List<ClienteDetalleDTO>> ObtenerTodosAsync()
        {
            var clientesBD = await _clienteRepository.ObtenerTodosAsync();
            return clientesBD.Select(c => new ClienteDetalleDTO
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Apellido = c.Apellido
            }).ToList();
        }
        public async Task<ClienteDTO> ObtenerPorIdAsync(int id)
        {
            var clienteBD = await _clienteRepository.ObtenerPorIdAsync(id);
            if(clienteBD is null)
            {
                throw new EntityNotFoundException($"No existe un cliente con Id {id}");

            }
            return new ClienteDTO
            {
                Id = clienteBD.Id,
                Nombre = clienteBD.Nombre,
                Apellido = clienteBD.Apellido,
                Identificacion = clienteBD.Identificacion
            };
        }

        public async Task<ClienteDTO> ObtenerPorIdentificacionAsync(string identificacion)
        {
            var clienteBD = await _clienteRepository.ObtenerPorIdentificacionAsync(identificacion);
            if (clienteBD is null)
            {
                throw new EntityNotFoundException($"No existe un cliente con identificación {identificacion}");

            }
            return new ClienteDTO
            {
                Id = clienteBD.Id,
                Nombre = clienteBD.Nombre,
                Apellido = clienteBD.Apellido,
                Identificacion = clienteBD.Identificacion
            };
        }
        public async Task InsertarAsync(ClienteCreacionDTO modeloCreacionDTO,string usuarioCreacionId)
        {
            if(await _clienteRepository.ExistePorIdentificacionAsync(modeloCreacionDTO.Identificacion))
            {
                throw new InvalidOperationException("Ya existe un cliente con esa identificación");
            }
            var cliente = new Cliente
            {
                Nombre = modeloCreacionDTO.Nombre,
                Apellido = modeloCreacionDTO.Apellido,
                Identificacion = modeloCreacionDTO.Identificacion,
                UsuarioCreacionId = usuarioCreacionId,
                FechaCreacion = DateTime.UtcNow,
                Activo = true
            };
            await _clienteRepository.InsertarAsync(cliente);
        }

        public async Task EditarAsync(ClienteEdicionDTO modeloEdicionDTO,string usuarioEdicionId)
        {
            if (await _clienteRepository.ExistePorIdentificacionAsync(modeloEdicionDTO.Id,modeloEdicionDTO.Identificacion))
            {
                throw new InvalidOperationException("Ya existe un cliente con esa identificación");
            }

            var cliente = new Cliente
            {
                Id = modeloEdicionDTO.Id,
                Nombre = modeloEdicionDTO.Nombre,
                Apellido = modeloEdicionDTO.Apellido,
                Identificacion = modeloEdicionDTO.Identificacion,
                UsuarioModificacionId = usuarioEdicionId,
                FechaModificacion = DateTime.UtcNow
            };
           var resultado =  await _clienteRepository.EditarAsync(cliente);
            if (!resultado)
            {
                throw new EntityNotFoundException($"No se encontró el cliente con Id {modeloEdicionDTO.Id} para editar.");
            }
        }
        public async Task EliminarAsync(int id, string usuarioDesactivacionId)
        {
            var resultado = await _clienteRepository.EliminarAsync(id, usuarioDesactivacionId, DateTime.UtcNow);
            if (!resultado)
            {
                throw new EntityNotFoundException($"No se encontró el cliente con Id {id} para eliminar.");
            }
        }
    }
}
