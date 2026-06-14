using System;
using System.Collections.Generic;
using System.Text;

namespace GestionHotel.Negocio.Dtos
{
    public class UsuarioDTO
    {
        public required string Id { get; set; }
        public required string Email {  get; set; }
    }
}
