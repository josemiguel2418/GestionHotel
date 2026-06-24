using GestionHotel.Entidades.Clientes;
using GestionHotel.Entidades.Habitaciones;

namespace GestionHotel.Entidades.Reservas
{
    public class Reserva
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }
        public DateTime FechaEntrada { get; set; }
        public DateTime FechaSalida { get; set; }
        public int EstadoReservaId { get; set; }
        public decimal Precio { get; set; }
        public int HabitacionId { get; set; }
        public Habitacion? Habitacion { get; set; }
        public string UsuarioCreacionId { get; set; } = null!;
        public DateTime FechaCreacion { get; set; }
        public string? UsuarioModificacionId { get; set; }
        public DateTime? FechaModificacion { get; set; }

    }
}
