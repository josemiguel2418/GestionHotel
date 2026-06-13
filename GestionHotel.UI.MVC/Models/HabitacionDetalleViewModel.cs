namespace GestionHotel.UI.MVC.Models
{
    public class HabitacionDetalleViewModel
    {
        public int Id { get; set; }
        public int NumeroHabitacion { get; set; }
        public required string TipoHabitacion { get; set; }
        public int NumeroPiso { get; set; }
        public int EstadoHabitacionId { get; set; }
        public required string EstadoHabitacion { get; set; }
        private (string Borde, string EstadoCss, string Icono) EstilosVisuales => EstadoHabitacionId switch
        {
            1 => ("border-success", "bg-success text-white", "bi bi-door-open-fill"),
            2 => ("border-danger", "bg-danger text-white", "bi bi-lock-fill"),
            3 => ("border-warning", "bg-warning text-black", "bi bi-wrench-adjustable"),
            4 => ("border-info", "bg-info text-black", "bi bi-bucket-fill"),
            _ => ("border-secondary", "bg-secondary text-white", "bi bi-question")
        };

        public string BordesClass => $"border {EstilosVisuales.Borde}";
        public string EstadoClass => EstilosVisuales.EstadoCss;
        public string IconoClass => EstilosVisuales.Icono;
    }
}

