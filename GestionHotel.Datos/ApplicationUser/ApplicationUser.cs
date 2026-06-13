using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestionHotel.Datos.ApplicationUser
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
    }
}
