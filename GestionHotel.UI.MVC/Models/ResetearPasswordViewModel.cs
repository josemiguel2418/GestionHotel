using System.ComponentModel.DataAnnotations;

namespace GestionHotel.UI.MVC.Models
{
    public class ResetearPasswordViewModel
    {
        public string UsuarioId { get; set; } = string.Empty;
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [DataType(DataType.Password)]
        [Display(Name = "Nueva Contraseña")]
        public string NuevoPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo {0} es requerido")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar Contraseña")]
        [Compare(nameof(NuevoPassword),
    ErrorMessage = "La confirmación de contraseña no coincide.")]
        public string ConfirmarPassword { get; set; } = string.Empty;
    }
}
