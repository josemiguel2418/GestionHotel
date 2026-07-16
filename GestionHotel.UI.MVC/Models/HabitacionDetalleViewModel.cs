using GestionHotel.Compartidos.Enums;

namespace GestionHotel.UI.MVC.Models
{
    public class HabitacionDetalleViewModel
    {
        public int Id { get; set; }
        public int? ReservaId { get; set; }
        public int NumeroHabitacion { get; set; }
        public required string TipoHabitacion { get; set; }
        public int NumeroPiso { get; set; }
        public int EstadoHabitacionId { get; set; }
        public required string EstadoHabitacion { get; set; }
        private (string Borde, string EstadoCss, string Icono,string Controlador,string UrlAccion, object? ValoresRuta) ConfiguracionLink => ((EstadoHabitacionEnum)EstadoHabitacionId) switch
        {
            EstadoHabitacionEnum.Disponible => ("border-success", "bg-success text-white", "bi bi-door-open-fill", "Reservas","Crear", new { habitacionId = Id }),
            EstadoHabitacionEnum.Ocupada => ("border-danger", "bg-danger text-white", "bi bi-lock-fill","Reservas","RegistrarSalida", new { id = ReservaId, urlRetorno = "/Recepcion" }),
            EstadoHabitacionEnum.Mantenimiento => ("border-warning", "bg-warning text-black", "bi bi-wrench-adjustable","Habitaciones","MarcarDisponible", new { id = Id }),
            EstadoHabitacionEnum.Limpieza => ("border-info", "bg-info text-black", "bi bi-bucket-fill", "Habitaciones", "MarcarDisponible", new { id = Id }),
            _ => ("border-secondary", "bg-secondary text-white", "bi bi-question","","",null)
        };

        public string BordesClass => $"border {ConfiguracionLink.Borde}";
        public string EstadoClass => ConfiguracionLink.EstadoCss;
        public string IconoClass => ConfiguracionLink.Icono;
        public string Controlador => ConfiguracionLink.Controlador;
        public string Accion => ConfiguracionLink.UrlAccion;
        public object? ValoresRuta => ConfiguracionLink.ValoresRuta;
    }
}

