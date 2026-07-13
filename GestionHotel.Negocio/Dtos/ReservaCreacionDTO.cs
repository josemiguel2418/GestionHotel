namespace GestionHotel.Negocio.Dtos
{
    public class ReservaCreacionDTO
    {
        public int HabitacionId { get; set; }
        public required string NombreCliente { get; set; }
        public required string ApellidoCliente { get; set; }
        public required string IdentificacionCliente { get; set; }
        public DateTime FechaEntrada { get; set; }
        public DateTime FechaSalida { get; set; }


    }
}
