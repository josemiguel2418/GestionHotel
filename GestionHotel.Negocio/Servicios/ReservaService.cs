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
        public async Task<ReservaDTO> ObtenerPorIdAsync(int id)
        {
            var reservaBD = await _reservaRepository.ObtenerPorIdAsync(id);
            if(reservaBD is null)
            {
                throw new EntityNotFoundException($"No existe una reserva con Id {id}");
            }
            return new ReservaDTO
            {
                NombreCliente = reservaBD.Cliente!.Nombre,
                ApellidoCliente = reservaBD.Cliente!.Apellido,
                IdentificacionCliente = reservaBD.Cliente.Identificacion,
                NumeroHabitacion = reservaBD.Habitacion!.NumeroHabitacion,
                DescripcionHabitacion = reservaBD.Habitacion.TipoHabitacion.Descripcion,
                TipoHabitacion = reservaBD.Habitacion.TipoHabitacion.Nombre,
                NumeroPiso = reservaBD.Habitacion.Piso.Numero,
                PrecioReserva = reservaBD.Precio,
                ReservaId = reservaBD.Id,
                FechaEntrada = TimeZoneInfo.ConvertTimeFromUtc(reservaBD.FechaEntrada, _zonaHotel),
                FechaSalida = TimeZoneInfo.ConvertTimeFromUtc(reservaBD.FechaSalida, _zonaHotel)
            };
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
        public async Task EditarAsync(ReservaEdicionDTO modeloEdicionDTO,string usuarioEdicionId)
        {
            if(modeloEdicionDTO.FechaSalida.Date < DateTime.Today)
            {
                throw new ArgumentException("La fecha de salida debe ser mayor o igual al día de hoy.");
            }
            var fechaEntrada = await _reservaRepository.ObtenerFechaEntradaAsync(modeloEdicionDTO.Id);
            if(fechaEntrada == DateTime.MinValue)
            {
                throw new EntityNotFoundException($"No se encontró la reserva con Id {modeloEdicionDTO.Id} para editar.");

            }
            var precioHabitacion = await _reservaRepository.ObtenerPrecioHabitacionAsync(modeloEdicionDTO.Id);
            int dias = (modeloEdicionDTO.FechaSalida.Date - fechaEntrada.Date).Days;

            modeloEdicionDTO.FechaSalida = modeloEdicionDTO.FechaSalida.Date.AddHours(12);
            modeloEdicionDTO.FechaSalida = TimeZoneInfo.ConvertTimeToUtc(modeloEdicionDTO.FechaSalida, _zonaHotel);


            var reserva = new Reserva
            {
                Id = modeloEdicionDTO.Id,
                FechaSalida = modeloEdicionDTO.FechaSalida,
                UsuarioModificacionId = usuarioEdicionId,
                FechaModificacion = DateTime.UtcNow,
                Precio = precioHabitacion * dias
            };
            var resultado = await _reservaRepository.EditarAsync(reserva);
            if (!resultado)
            {
                throw new EntityNotFoundException($"No se encontró la reserva con Id {modeloEdicionDTO.Id} para editar.");
            }
        }
        public async Task RegistrarSalida(ReservaRegistroSalidaDTO modeloRegistroSalidaDTO,string usuarioModificacionId)
        {
            

            var reserva = new Reserva
            {
                Id=modeloRegistroSalidaDTO.Id,
                EstadoReservaId = (int)EstadoReservaEnum.Finalizada,
                UsuarioModificacionId = usuarioModificacionId,
                FechaModificacion = DateTime.UtcNow
            };
            var resultado = await _reservaRepository.RegistrarSalidaAsync(reserva);
            if (!resultado)
            {
                throw new EntityNotFoundException($"No se encontró la reserva con Id {modeloRegistroSalidaDTO.Id} para registrar la salida.");
            }
        }
        public async Task<Dictionary<int, int>> ObtenerIdsHabitacionYReservaAsync()
        {
            return await _reservaRepository.ObtenerIdsHabitacionYReservaAsync();
        }
    }
}
