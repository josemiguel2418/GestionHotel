using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace GestionHotel.UI.MVC.Models
{
    public class HabitacionEdicionViewModel : ISeleccionHabitacionViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [Display(Name = "Número Habitación")]
        [Range(1, int.MaxValue, ErrorMessage = "El número del piso debe ser mayor que cero.")]
        public int NumeroHabitacion { get; set; }
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [Display(Name = "Tipo Habitación")]
        public int TipoHabitacionId { get; set; }
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [Display(Name = "Piso")]
        public int PisoId { get; set; }
        public IEnumerable<SelectListItem> TiposHabitaciones { get; set; } = [];
        public IEnumerable<SelectListItem> Pisos { get; set; } = [];
    }
}
