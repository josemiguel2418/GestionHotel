namespace GestionHotel.Negocio.Dtos
{
    public class HabitacionDetalleDTO
    {
        public int Id { get; set; }
        public int NumeroHabitacion { get; set; }
        public required string TipoHabitacion { get; set; }
        public int NumeroPiso { get; set; }
        public int EstadoHabitacionId { get; set; }
        public required string EstadoHabitacion { get; set; }
    }
}
