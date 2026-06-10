using System;
using System.Collections.Generic;
using System.Text;

namespace GestionHotel.Entidades.Habitaciones
{
    public class TipoHabitacion
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public required string Descripcion { get; set; }
        public decimal Precio { get; set; }
    }
}
