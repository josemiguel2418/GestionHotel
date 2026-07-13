namespace GestionHotel.Negocio.Dtos
{
    public class HabitacionReservaDTO
    {
         public int NumeroHabitacion { get; set; }
         public required string TipoHabitacion { get; set; }
         public required string Descripcion { get; set; }
         public int Piso { get; set; }
         public decimal Precio { get; set; }

    }
}
