namespace GestionHotel.Entidades.Habitaciones
{
    public class Habitacion
    {
        public int Id { get; set; }
        public int NumeroHabitacion { get; set; }
        public int EstadoHabitacionId { get; set; }
        public EstadoHabitacion EstadoHabitacion { get; set; } = null!;
        public int TipoHabitacionId { get; set; }
        public TipoHabitacion TipoHabitacion { get; set; } = null!;
        public int PisoId { get; set; }
        public Piso Piso { get; set; } = null!;
    }
}
