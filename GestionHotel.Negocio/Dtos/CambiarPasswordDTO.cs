using System;
using System.Collections.Generic;
using System.Text;

namespace GestionHotel.Negocio.Dtos
{
    public class CambiarPasswordDTO
    {
        public required string PasswordActual { get; set; }
        public required string NuevoPassword { get; set; }

    }
}
