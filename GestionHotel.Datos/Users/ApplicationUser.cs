using Microsoft.AspNetCore.Identity;

namespace GestionHotel.Datos.Users
{
    public class ApplicationUser : IdentityUser
    {
        public bool Activo { get; set; }

        public DateTime FechaCreacion { get; set; }

        public string? UsuarioCreacionId { get; set; }

        public DateTime? FechaModificacion { get; set; }

        public string? UsuarioModificacionId { get; set; }

        public DateTime? FechaDesactivacion { get; set; }

        public string? UsuarioDesactivacionId { get; set; }
        public bool DebeCambiarPassword { get; set; }
    }
}
