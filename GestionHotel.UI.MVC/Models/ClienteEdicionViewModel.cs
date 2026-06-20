using System.ComponentModel.DataAnnotations;

namespace GestionHotel.UI.MVC.Models
{
    public class ClienteEdicionViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(60, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres")]
        public required string Nombre { get; set; }
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(60, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres")]
        public required string Apellido { get; set; }
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [Display(Name = "Identificación")]
        [StringLength(11, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres")]
        public required string Identificacion { get; set; }
    }
}
