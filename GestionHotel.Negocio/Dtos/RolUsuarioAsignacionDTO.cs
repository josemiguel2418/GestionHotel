using System;
using System.Collections.Generic;
using System.Text;

namespace GestionHotel.Negocio.Dtos
{
    public class RolUsuarioAsignacionDTO
    {
        public required string RolId { get; set; }
        public required string UsuarioId { get; set; }
        public required string UsuarioAsignacionId { get; set; }
    }
}
