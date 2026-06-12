using System;
using System.Collections.Generic;
using System.Text;

namespace GestionHotel.Negocio.Dtos
{
    public class HabitacionEdicionDTO
    {
        public int Id { get; set; }
        public int NumeroHabitacion { get; set; }
        public int TipoHabitacionId { get; set; }
        public int PisoId { get; set; }
    }
}
