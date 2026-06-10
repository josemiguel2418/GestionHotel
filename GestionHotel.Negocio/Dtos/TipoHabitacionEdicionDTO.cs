namespace GestionHotel.Negocio.Dtos
{
    public class TipoHabitacionEdicionDTO
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public required string Descripcion { get; set; }
        public decimal Precio { get; set; }
    }
}
