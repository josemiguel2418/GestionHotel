using GestionHotel.Compartidos.Enums;
using GestionHotel.Compartidos.Exceptions;
using GestionHotel.Datos.DataContext;
using GestionHotel.Datos.Repositorios.Interfaces;
using GestionHotel.Entidades.Clientes;
using GestionHotel.Entidades.Reservas;
using GestionHotel.Negocio.Dtos;
using GestionHotel.Negocio.Servicios.Interfaces;

namespace GestionHotel.Negocio.Servicios
{
    public class ReservaService : IReservaService
    {
        private readonly IReservaRepository _reservaRepository;
        private readonly IClienteRepository _clienteRepository;
        private readonly IHabitacionRepository _habitacionRepository;
        private readonly ApplicationDbContext _context;
        private readonly TimeZoneInfo _zonaHotel = TimeZoneInfo.FindSystemTimeZoneById("America/Santo_Domingo");

        public ReservaService(IReservaRepository reservaRepository, IClienteRepository clienteRepository, ApplicationDbContext context, IHabitacionRepository habitacionRepository)
        {
            _reservaRepository = reservaRepository;
            _clienteRepository = clienteRepository;
            _habitacionRepository = habitacionRepository;
            _context = context;
        }
        public async Task<List<ReservaDetalleDTO>> ObtenerAsync()
        {
           
            var reservas = await _reservaRepository.ObtenerAsync();
            return reservas.Select(r => new ReservaDetalleDTO
            {
                Identificacion = r.Cliente!.Identificacion,
                NombreCompleto = $"{r.Cliente!.Nombre} {r.Cliente!.Apellido}",
                FechaEntrada = TimeZoneInfo.ConvertTimeFromUtc(r.FechaEntrada, _zonaHotel),
                FechaSalida = TimeZoneInfo.ConvertTimeFromUtc(r.FechaSalida,_zonaHotel),
                NumeroHabitacion = r.Habitacion!.NumeroHabitacion,
                ReservaId = r.Id
            }).ToList();
        }
        public async Task CrearAsync(ReservaCreacionDTO modeloCreacionDTO, string usuarioCreacionId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {

                if (modeloCreacionDTO.FechaEntrada.Date != DateTime.Today)
                {
                    throw new ArgumentException("La fecha de entrada debe ser el día de hoy.");
                }

                if (modeloCreacionDTO.FechaSalida.Date <= modeloCreacionDTO.FechaEntrada.Date)
                {
                    throw new ArgumentException("La fecha de salida debe ser posterior a la fecha de entrada.");
                }

                if (!await _habitacionRepository.ExisteHabitacionPorIdAsync(modeloCreacionDTO.HabitacionId))
                {
                    throw new EntityNotFoundException($"No se encontró la habitación con Id {modeloCreacionDTO.HabitacionId}.");

                }
                var estadoHabitacionId = await _habitacionRepository.ObtenerEstadoHabitacionId(modeloCreacionDTO.HabitacionId);
                if (estadoHabitacionId != (int)EstadoHabitacionEnum.Disponible)
                {
                    throw new InvalidOperationException("La habitación no está disponible para ser alquilada. Por favor escoja otra.");
                }

                int clienteId;

                var cliente =
                    await _clienteRepository
                        .ObtenerPorIdentificacionAsync(modeloCreacionDTO.IdentificacionCliente);

                if (cliente is null)
                {
                    cliente = new Cliente
                    {
                        Nombre = modeloCreacionDTO.NombreCliente,
                        Apellido = modeloCreacionDTO.ApellidoCliente,
                        Identificacion = modeloCreacionDTO.IdentificacionCliente,
                        UsuarioCreacionId = usuarioCreacionId,
                        FechaCreacion = DateTime.UtcNow,
                        Activo = true
                    };

                    await _clienteRepository.InsertarAsync(cliente);

                    clienteId = cliente.Id;
                }
                else
                {
                    clienteId = cliente.Id;
                }

                var precioHabitacion = await _habitacionRepository.ObtenerPrecioAsync(modeloCreacionDTO.HabitacionId);
                int dias = (modeloCreacionDTO.FechaSalida.Date - modeloCreacionDTO.FechaEntrada.Date).Days;

                modeloCreacionDTO.FechaEntrada = DateTime.UtcNow;
                modeloCreacionDTO.FechaSalida = modeloCreacionDTO.FechaSalida.Date.AddHours(12);

                modeloCreacionDTO.FechaSalida = TimeZoneInfo.ConvertTimeToUtc(modeloCreacionDTO.FechaSalida, _zonaHotel);

                var reserva = new Reserva
                {
                    ClienteId = clienteId,
                    HabitacionId = modeloCreacionDTO.HabitacionId,
                    FechaEntrada = modeloCreacionDTO.FechaEntrada,
                    FechaSalida = modeloCreacionDTO.FechaSalida,
                    EstadoReservaId = (int)EstadoReservaEnum.EnCurso,
                    Precio = precioHabitacion * dias,
                    UsuarioCreacionId = usuarioCreacionId,
                    FechaCreacion = DateTime.UtcNow
                };

                await _reservaRepository.InsertarAsync(reserva);
                await _habitacionRepository.CambiarEstadoHabitacionAsync(modeloCreacionDTO.HabitacionId, (int)EstadoHabitacionEnum.Ocupada);

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
