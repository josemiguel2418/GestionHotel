using System.ComponentModel.DataAnnotations;

namespace GestionHotel.UI.MVC.Models
{
    public class UsuarioEdicionViewModel
    {
        public required string Id { get; set; }
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [EmailAddress(ErrorMessage = "El campo debe tener un email válido")]
        public required string Email { get; set; }
    }
}
