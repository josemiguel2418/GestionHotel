using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace GestionHotel.UI.MVC.Models
{
    public class RolUsuarioViewModel
    {
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [Display(Name = "Roles")]
        public required string RolId { get; set; }
        public IEnumerable<SelectListItem> Roles { get; set; } = [];
        public required string UsuarioId { get; set; }
        public required string Email { get; set; }
    }
}
