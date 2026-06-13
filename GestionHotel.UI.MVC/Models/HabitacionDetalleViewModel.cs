using GestionHotel.Compartidos.Enums;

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
        private (string Borde, string EstadoCss, string Icono) EstilosVisuales => ((EstadoHabitacionEnum)EstadoHabitacionId) switch
        {
            EstadoHabitacionEnum.Disponible => ("border-success", "bg-success text-white", "bi bi-door-open-fill"),
            EstadoHabitacionEnum.Ocupada => ("border-danger", "bg-danger text-white", "bi bi-lock-fill"),
            EstadoHabitacionEnum.Mantenimiento => ("border-warning", "bg-warning text-black", "bi bi-wrench-adjustable"),
            EstadoHabitacionEnum.Limpieza => ("border-info", "bg-info text-black", "bi bi-bucket-fill"),
            _ => ("border-secondary", "bg-secondary text-white", "bi bi-question")
        };

        public string BordesClass => $"border {EstilosVisuales.Borde}";
        public string EstadoClass => EstilosVisuales.EstadoCss;
        public string IconoClass => EstilosVisuales.Icono;
    }
}

