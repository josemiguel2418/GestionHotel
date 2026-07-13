namespace GestionHotel.UI.MVC.Models
{
    public class ReservasDetalleViewModel
    {
        public int ReservaId { get; set; }
        public required string NombreCompleto { get; set; }
        public required string Identificacion { get; set; }
        public int NumeroHabitacion { get; set; }
        public DateTime FechaEntrada { get; set; }
        public DateTime FechaSalida { get; set; }
    }
}
