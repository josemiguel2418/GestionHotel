using GestionHotel.Compartidos.Exceptions;
using GestionHotel.Datos.Repositorios;
using GestionHotel.Datos.Repositorios.Interfaces;
using GestionHotel.Entidades.Cliente;
using GestionHotel.Negocio.Dtos;

namespace GestionHotel.Negocio.Servicios
{
    public class ClienteService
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
        public async Task InsertarAsync(ClienteCreacionDTO modeloCreacionDTO,string usuarioCreacionId)
        {
            // agregar validacion de existencia por identificación
            var cliente = new Cliente
            {
                Nombre = modeloCreacionDTO.Nombre,
                Apellido = modeloCreacionDTO.Apellido,
                Identificacion = modeloCreacionDTO.Identificacion,
                UsuarioCreacionId = usuarioCreacionId
            };
            await _clienteRepository.InsertarAsync(cliente);
        }

        
    }
}
