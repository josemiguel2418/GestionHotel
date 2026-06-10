namespace GestionHotel.Negocio.Dtos
{
    public class TipoHabitacionCreacionDTO
    {
        public required string Nombre { get; set; }
        public required string Descripcion { get; set; }
        public decimal Precio { get; set; }
    }
}
