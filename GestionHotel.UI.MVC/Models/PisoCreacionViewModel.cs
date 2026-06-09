using System.ComponentModel.DataAnnotations;

namespace GestionHotel.UI.MVC.Models
{
    public class PisoCreacionViewModel
    {
        [Required(ErrorMessage ="El campo {0} es requerido")]
        public int Numero { get; set; }
    }
}
