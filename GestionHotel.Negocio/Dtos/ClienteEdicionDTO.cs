namespace GestionHotel.Negocio.Dtos
{
    public class ClienteEdicionDTO
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public required string Apellido { get; set; }
        public required string Identificacion { get; set; }
    }
}
