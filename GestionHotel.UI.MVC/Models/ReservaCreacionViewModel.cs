using System.ComponentModel.DataAnnotations;

namespace GestionHotel.UI.MVC.Models
{
    public class ReservaCreacionViewModel
    {
        public int HabitacionId { get; set; }
        public int NumeroHabitacion { get; set; }
        public string TipoHabitacion { get; set; } = null!;
        public string DescripcionHabitacion { get; set; } = null!;
        public int Piso { get; set; }
        [Display(Name = "Precio")]
        public decimal PrecioReserva { get; set; }
        [Display(Name = "Nombre")]
        [Required(ErrorMessage = "El campo {0} es requerido")]
        public string NombreCliente { get; set; } = null!;
        [Display(Name = "Apellido")]
        [Required(ErrorMessage = "El campo {0} es requerido")]
        public string ApellidoCliente { get; set; } = null!;
        [Display(Name = "Identificación")]
        [Required(ErrorMessage = "El campo {0} es requerido")]
        public string IdentificacionCliente { get; set; } = null!;
        [Display(Name = "Fecha de entrada")]
        [DataType(DataType.Date)]
        public DateTime FechaEntrada { get; set; } = DateTime.Now;
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [Display(Name = "Fecha de salida")]
        [DataType(DataType.Date)]
        public DateTime FechaSalida { get; set; } = DateTime.Now.AddDays(1);

    }
}
