namespace GestionHotel.UI.MVC.Models
{
    public class HabitacionViewModel
    {
        public int Id { get; set; }
        public int NumeroHabitacion { get; set; }
        public required string TipoHabitacion { get; set; }
        public int NumeroPiso { get; set; }
    }
}
