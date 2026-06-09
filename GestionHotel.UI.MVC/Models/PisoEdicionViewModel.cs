using System.ComponentModel.DataAnnotations;

namespace GestionHotel.UI.MVC.Models
{
    public class PisoEdicionViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [Range(1, int.MaxValue, ErrorMessage = "El número del piso debe ser mayor que cero.")]
        public int Numero { get; set; }
    }
}
