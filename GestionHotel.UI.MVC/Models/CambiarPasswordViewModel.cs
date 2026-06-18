using System.ComponentModel.DataAnnotations;

namespace GestionHotel.UI.MVC.Models
{
    public class CambiarPasswordViewModel
    {
        [Required(ErrorMessage ="El campo {0} es requerido")]
        [DataType(DataType.Password)]
        [Display(Name ="Contraseña actual")]
        public required string PasswordActual { get; set; }
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [DataType(DataType.Password)]
        [Display(Name = "Nueva Contraseña")]
        public required string NuevoPassword { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar Contraseña")]
        [Compare(nameof(NuevoPassword),
    ErrorMessage = "La confirmación de contraseña no coincide.")]
        public required string ConfirmarPassword { get; set; }
    }
}
