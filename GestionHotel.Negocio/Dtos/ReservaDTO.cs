namespace GestionHotel.Negocio.Dtos
{
    public class ReservaDTO
    {
        public int ReservaId { get; set; }
        public required string NombreCliente { get; set; }
        public required string ApellidoCliente { get; set; }
        public required string IdentificacionCliente { get; set; }
        public int NumeroHabitacion { get; set; }
        public required string TipoHabitacion { get; set; }
        public required string DescripcionHabitacion { get; set; }
        public int NumeroPiso { get; set; }
        public DateTime FechaEntrada { get; set; }
        public DateTime FechaSalida { get; set; }
        public decimal PrecioReserva { get; set; }

    }
}
